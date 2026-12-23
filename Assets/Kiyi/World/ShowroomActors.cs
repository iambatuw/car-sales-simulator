using System.Collections.Generic;
using UnityEngine;

namespace Kiyi
{
    public sealed class DisplayCar
    {
        public Car car;
        public VehicleView model;
        public BoxCollider box;
        public Vector3 bay;
        public float heading;
        public int slot;
        public Transform Transform => model.transform;
        public bool Away => (Transform.position-bay).sqrMagnitude>3;
        public void Park()
        {
            Transform.SetPositionAndRotation(bay,Quaternion.Euler(0,heading,0));
            box.enabled=true;
        }
    }

    public sealed class Shopper
    {
        public CitizenView model;
        public int id;
        public Buyer buyer;
        public Car car;
        public bool front;
        internal bool nearby;
        public Vector3 goal, facing;
        public bool Seller => buyer==null;
        public Transform Transform => model.transform;
    }

    public sealed class ShowroomActors
    {
        readonly Transform parent;
        readonly Business game;
        public readonly List<DisplayCar> vehicles = new List<DisplayCar>();
        public readonly List<Shopper> people = new List<Shopper>();
        readonly Dictionary<int,int> bays = new Dictionary<int,int>();
        int shop;
        public DisplayCar Vehicle(int id) => vehicles.Find(v=>v.car.id==id);
        public Shopper Person(int id) => people.Find(p=>p.id==id);

        public ShowroomActors(Transform parent,Business game)
        {
            this.parent=parent;
            this.game=game;
            shop=game.activeShop;
            Refresh(true);
        }

        public void Clear()
        {
            foreach(var item in vehicles) Remove(item.model.gameObject);
            foreach(var person in people) Remove(person.model.gameObject);
            vehicles.Clear(); people.Clear();
        }

        static void Remove(GameObject obj)
        {
            obj.SetActive(false);
            Object.Destroy(obj);
        }

        public void Refresh(bool instant=false)
        {
            if(shop!=game.activeShop) { bays.Clear(); shop=game.activeShop; instant=true; }
            var previous = new Dictionary<int,(Vector3 pos, Quaternion rot)>();
            if(!instant)
                foreach(var item in vehicles)
                    if(item.car.source==Source.Stock && item.Away)
                        previous.Add(item.car.id,(item.Transform.position,item.Transform.rotation));
            foreach(var item in vehicles) Remove(item.model.gameObject);
            vehicles.Clear();
            var taken=new HashSet<int>();
            foreach(var item in game.cars)
                if(bays.TryGetValue(item.id,out int index)) taken.Add(index);
            var current=new Dictionary<int,int>();
            foreach(var c in game.cars)
            {
                if(!bays.TryGetValue(c.id,out int index))
                {
                    index=0;
                    while(taken.Contains(index)) index++;
                    taken.Add(index);
                }
                current.Add(c.id,index);
                var item=Display(c,index,TownMap.Slot(shop,index),TownMap.Heading(shop,index));
                if(previous.TryGetValue(c.id,out var pose)) item.Transform.SetPositionAndRotation(pose.pos,pose.rot);
            }
            bays.Clear();
            foreach(var pair in current) bays.Add(pair.Key,pair.Value);
            int marketSlot=0;
            foreach(var c in game.offers)
            {
                if(c.source==Source.Market && game.MarketOpen)
                {
                    Display(c,marketSlot,TownMap.Slot(TownMap.Market,marketSlot),TownMap.Heading(TownMap.Market,marketSlot));
                    marketSlot++;
                }
                if(c.source==Source.Visitor) Display(c,-1,TownMap.VisitorCar(shop),185);
            }
            Queue(instant);
            Physics.SyncTransforms();
        }

        DisplayCar Display(Car car,int slot,Vector3 pos,float heading)
        {
            pos.y=car.source==Source.Market?.089f:.073f;
            var model=VehicleArt.Create(parent,car.model,Palette.Hex(Catalog.Colors[car.color]),car.tune,car.id);
            model.SetDirt(car.dirt/100f);
            model.gameObject.layer=8;
            var box=model.gameObject.AddComponent<BoxCollider>();
            box.size=new Vector3(model.Width,model.Height,model.Length);
            box.center=Vector3.up*(model.Height*.5f);
            var v=new DisplayCar{ car=car,model=model,slot=slot,box=box,bay=pos,heading=heading };
            v.Park();
            vehicles.Add(v);
            return v;
        }

        public void Queue(bool instant=false,int driving=0)
        {
            var keep=new HashSet<int>();
            foreach(var item in vehicles)
            {
                var c=item.car;
                if(c.id==driving) continue;
                if(c.source==Source.Visitor)
                {
                    Vector3 p=TownMap.Visitor(shop);
                    Position(keep,c,null,0,p,p+Vector3.back*3+Vector3.left, true);
                }
                else if(c.source==Source.Market)
                {
                    Vector3 p=TownMap.MarketSeller(item.slot);
                    Position(keep,c,null,0,p,p+Vector3.back,true);
                }
                else if(!item.Away)
                {
                    for(int j=0;j<c.buyers.Count;j++)
                    {
                        var spot=TownMap.BuyerAt(shop,item.slot,j);
                        Position(keep,c,c.buyers[j],j,spot,item.Transform.position+Vector3.back,instant);
                    }
                }
            }
            for(int i=people.Count-1;i>=0;i--)
                if(!keep.Contains(people[i].id)) { Remove(people[i].model.gameObject); people.RemoveAt(i); }
        }

        void Position(HashSet<int> keep,Car car,Buyer buyer,int index,Vector3 goal,Vector3 face,bool instant)
        {
            int id=buyer?.id??car.id;
            keep.Add(id);
            goal.y=car.source==Source.Market?.05f:.06f;
            var p=Person(id);
            if(p==null)
            {
                p=new Shopper{id=id,car=car,buyer=buyer,model=CitizenArt.Create(parent,id,Catalog.Female(id))};
                people.Add(p);
                p.Transform.position=instant ? goal : car.source==Source.Visitor
                    ? TownMap.Centre(shop)+new Vector3(0,.06f,5.3f)
                    : goal+Vector3.back*(6.8f+index*1.18f);
            }
            p.goal=goal;
            p.facing=face;
            p.front=index==0;
            p.model.ShowroomPose(buyer,p.front,p.nearby);
            if(instant)
            {
                p.Transform.position=goal;
                p.Transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(face-goal,Vector3.up));
            }
        }

        public void Tick(float dt,Vector3 viewer,int talker,bool night,int driving)
        {
            foreach(var p in people)
            {
                var t=p.Transform;
                float range=(viewer-t.position).sqrMagnitude;
                bool active=range<12544;
                if(active!=p.model.gameObject.activeSelf) p.model.gameObject.SetActive(active);
                var before=t.position;
                float pace=1.32f+.05f*(p.car.id%7);
                t.position=Vector3.MoveTowards(before,p.goal,pace*dt);
                if(!active) continue;
                float speed=dt>0 ? (t.position-before).magnitude/dt : 0;
                bool talk=p.id==talker;
                // Finish walking before turning to greet. Hysteresis prevents repeated waves at the edge.
                p.nearby=talk || (driving==0 && speed<.1f &&
                    range<(p.nearby ? 16f : p.front ? 15.8f : 3f));
                p.model.ShowroomPose(p.buyer,p.front,p.nearby);
                var aim=p.nearby ? viewer : speed>.1f ? p.goal : p.facing;
                var dir=Vector3.ProjectOnPlane(aim-t.position,Vector3.up);
                if(dir.sqrMagnitude>.0001f)
                    t.rotation=Quaternion.Slerp(t.rotation,Quaternion.LookRotation(dir),1-Mathf.Exp(-8*dt));
                p.model.Animate(speed,talk,dt);
            }
            foreach(var v in vehicles)
                if(v.car.id!=driving) v.model.Drive(0,0,false,night,dt);
        }
    }
}
