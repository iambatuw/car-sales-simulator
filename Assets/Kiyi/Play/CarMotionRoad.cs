using UnityEngine;

namespace Kiyi
{
    public static class CarMotion
    {
        public static float Turn(float speed,float steer,bool handbrake,float dt)
        {
            if(Mathf.Abs(speed)<.01f) return 0;
            // Steering lock falls as road speed increases. Travel direction controls the yaw sign.
            float angular=Mathf.Min(Mathf.Abs(speed)*11.2f,108f);
            angular*=Mathf.Lerp(1,.5f,Mathf.InverseLerp(12,42,Mathf.Abs(speed)));
            return Mathf.Sign(speed)*angular*steer*dt*(handbrake?1.26f:1);
        }

        public static float Accelerate(Car car,float speed,float throttle,bool brake,float dt)
        {
            if(brake) return Mathf.MoveTowards(speed,0,22*dt);
            if(Mathf.Abs(throttle)<.06f) return Mathf.MoveTowards(speed,0,(2+speed*speed*.0028f)*dt);
            if(speed*throttle<0) return Mathf.MoveTowards(speed,0,16*dt);
            float limit=throttle<0?8:car.TopSpeed/3.6f;
            float engine=throttle<0?4.4f:36.7f/car.Sprint+1.45f;
            float acceleration=engine*(1-.91f*Mathf.Pow(Mathf.Abs(speed)/limit,1.32f));
            return Mathf.MoveTowards(speed,Mathf.Sign(throttle)*limit,Mathf.Abs(throttle)*Mathf.Max(.3f,acceleration)*dt);
        }

        // The outer lanes run through +/-210. Only the visible quay and parapets
        // should stop a vehicle. Keep a final footprint guard beyond those walls.
        public static bool InsideTown(Vector3 p,Vector3 half,Quaternion rotation)
        {
            var x=rotation*Vector3.right*half.x;
            var z=rotation*Vector3.forward*half.z;
            float depth=Mathf.Abs(x.z)+Mathf.Abs(z.z);
            return Mathf.Abs(p.x)+Mathf.Abs(x.x)+Mathf.Abs(z.x)<=220 &&
                   p.z+depth<=220 && p.z-depth>=-219;
        }

        public static bool Walkable(Vector3 p)
        {
            return InsideTown(p,new Vector3(.315f,0,.315f),Quaternion.identity) &&
                !Physics.CheckCapsule(p+Vector3.up*.39f,p+Vector3.up*1.53f,.315f,(1<<8)|1,QueryTriggerInteraction.Ignore);
        }

        public static Vector3 SafeExit(Vector3 pos,Quaternion rot,float width,float length)
        {
            float w=width*.5f+.78f, l=length*.5f+.85f;
            Vector3[] choices={Vector3.left*w, Vector3.right*w, Vector3.back*l,Vector3.forward*l,
                new(-w,0,l),new(w,0,l),new(-w,0,-l),new(w,0,-l)};
            foreach(var dir in choices)
            {
                var p=pos+rot*dir;
                p.y=0;
                if(Walkable(p)) return p;
            }
            return new Vector3(float.NaN,0,0);
        }

        public static Vector3 Walk(Vector3 from,Vector3 delta)
        {
            int n=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.23f));
            delta/=n;
            for(int i=0;i<n;i++)
            {
                var p=from+Vector3.right*delta.x;
                if(Walkable(p)) from=p;
                p=from+Vector3.forward*delta.z;
                if(Walkable(p)) from=p;
            }
            return from;
        }

        public static float Ground(Vector3 p)
        {
            float x=Mathf.Abs(Mathf.Repeat(p.x+30f,60f)-30f);
            float z=Mathf.Abs(Mathf.Repeat(p.z+30f,60f)-30f);
            float local=Mathf.Max(x,z);
            if(local>24) return .007f;
            if(local>19) return .03f;
            return .073f;
        }

        public static bool Roll(DisplayCar car,float speed,float steer,bool brake,float dt)
        {
            Physics.SyncTransforms();
            var transform=car.Transform;
            Vector3 pos=transform.position;
            Quaternion dir=transform.rotation;
            int count=Mathf.Max(1,Mathf.CeilToInt(Mathf.Abs(speed)*dt/.35f));
            float turn=Turn(speed,steer,brake,dt)/count;
            float step=speed*dt/count;
            var size=new Vector3(car.model.Width*.47f,.58f,car.model.Length*.5f);
            bool hit=false;
            for(int i=0;i<count;i++)
            {
                var rot=dir*Quaternion.Euler(0,turn,0);
                var p=pos+rot*Vector3.forward*step;
                p.y=Ground(p);
                if(!InsideTown(p,size,rot) ||
                    Physics.CheckBox(p+Vector3.up*.76f,size,rot,(1<<8)|1,QueryTriggerInteraction.Ignore))
                {
                    hit=true;
                    break;
                }
                pos=p;
                dir=rot;
            }
            transform.SetPositionAndRotation(pos,dir);
            return !hit;
        }
    }

    public sealed class Circuit
    {
        public static readonly Vector3 Start = new(2.5f,0,-152.4f);
        public static readonly Vector3[] Gates = {
            new(30,0,-150),new(90,0,-150),new(150,0,-150),
            new(150,0,-90),new(150,0,-30),new(150,0,30),new(150,0,90),
            new(90,0,90),new(30,0,90),new(-30,0,90),new(-90,0,90),new(-150,0,90),
            new(-150,0,30),new(-150,0,-30),new(-90,0,-30),new(-90,0,-90),
            new(-90,0,-150),new(-30,0,-150),new(2.5f,0,-150)
        };
        public int gate { get; private set; }
        public int rivalGate { get; private set; }
        public float elapsed { get; private set; }
        public Vector3 opponent {get;private set;}=Start+Vector3.forward*4.8f;
        public Quaternion rotation {get;private set;}=Quaternion.Euler(0,90,0);
        public float speed {get;private set;}
        public bool Finished {get;private set;}
        public bool Won {get;private set;}
        public void Step(Vector3 pos,float dt,float pace)
        {
            if(Finished) return;
            elapsed+=dt;
            if((pos-Gates[gate]).sqrMagnitude<9.2f*9.2f)
            {
                gate++;
                if(gate==Gates.Length) {Won=Finished=true;return;}
            }
            var delta=Gates[rivalGate]-opponent;
            var next=Gates[Mathf.Min(rivalGate+1,Gates.Length-1)]-Gates[rivalGate];
            bool corner=Vector3.Angle(delta,next)>34;
            float target=corner&&delta.magnitude<24?11.2f:20.8f;
            speed=Mathf.MoveTowards(speed,pace*target,dt*(speed>target?11:4.7f));
            rotation=Quaternion.RotateTowards(rotation,Quaternion.LookRotation(delta),dt*119);
            opponent=Vector3.MoveTowards(opponent,Gates[rivalGate],speed*dt);
            if((opponent-Gates[rivalGate]).sqrMagnitude<(corner?18:1.8f))
            {
                rivalGate++;
                if(rivalGate==Gates.Length) Finished=true;
            }
        }
    }
}
