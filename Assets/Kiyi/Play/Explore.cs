using UnityEngine;
using Key = Kiyi.InputBindings.Button;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        enum ActionPoint { None, Computer, Buyer, Seller, Vehicle, Property, Wash, Service, Race, Market }
        ActionPoint action;
        Shopper focus;
        DisplayCar closeCar;
        string prompt="",promptKey="E",nearbyKeys="";
        bool atComputer;
        float lastHit, driftTime;
        int place;
        Vector2 Look(float dt) => ignoreLook>0?Vector2.zero:keys.look*sensitivity+keys.gamepadLook*(dt*147);
        void FootCamera()
        {
            View.transform.SetPositionAndRotation(foot+Eye+Vector3.up*(Mathf.Sin(walkTime)*.022f),
                Quaternion.Euler(pitch,yaw,0));
            View.fieldOfView=66;
        }

        void Walk(float dt)
        {
            var look=Look(dt);
            yaw+=Mathf.Clamp(look.x,-55,55);
            pitch=Mathf.Clamp(pitch-Mathf.Clamp(look.y,-33,33),-76,76);
            Vector3 move=Quaternion.Euler(0,yaw,0)*new Vector3(keys.move.x,0,keys.move.y);
            var prev=foot;
            foot=CarMotion.Walk(foot,Vector3.ClampMagnitude(move,1)*(dt*(keys.sprint?7.3f:4.32f)));
            float length=(foot-prev).magnitude;
            walkTime+=length*3.5f;
            stepMeter+=length;
            if(stepMeter>1.79f){stepMeter=0;sound.Play("step");}
            FootCamera();
            PickAction();
            if(keys.Hit(Key.Use)||keys.Hit(Key.Snap)) Interact();
            else if(keys.Hit(Key.Car)&&closeCar!=null && closeCar.car.source==Source.Stock) EnterCar(closeCar.car.id);
            else if(keys.Hit(Key.Photo)&&closeCar!=null && closeCar.car.source==Source.Stock) StartPhoto(closeCar.car.id);
            else if(keys.Hit(Key.Reset)) { Travel(Game.activeShop);Notify("Galeri girişine döndün."); }
        }

        float Rating(Vector3 point,float range)
        {
            Vector3 delta=point-Position;
            float d=delta.magnitude;
            if(d>range) return 99;
            if(d<.05f||Driving) return d;
            float cosine=Vector3.Dot(delta/d,Quaternion.Euler(0,yaw,0)*Vector3.forward);
            if(cosine<-.28f&&d>1.6f) return 99;
            return d+2.6f*(1-cosine);
        }

        void PickAction()
        {
            prompt=nearbyKeys="";
            promptKey="E";
            action=ActionPoint.None;
            focus=null;
            closeCar=null;
            int shop=Game.activeShop;
            float best=99;
            if(!Driving)
            {
                foreach(var p in Actors.people)
                {
                    if(!p.front) continue;
                    float n=Rating(p.Transform.position,3.65f);
                    if(n>=best)continue;
                    best=n;
                    action=p.Seller?ActionPoint.Seller:ActionPoint.Buyer;
                    focus=p;
                }
                if(focus!=null) prompt=focus.Seller ? "Satıcıyla konuş  •  "+focus.car.Owner : "Pazarlık yap  •  "+focus.buyer.Name;
                float machine=Rating(TownMap.Desk(shop),3.85f);
                if(machine<best)
                {
                    best=machine;
                    action=ActionPoint.Computer;
                    prompt="Bilgisayara otur";
                    nearbyKeys=Position.z>TownMap.Desk(shop).z ? "Ekrana sol tıklayabilirsin" : "";
                }
                float closest=99;
                foreach(var item in Actors.vehicles)
                {
                    var p=item.Transform.position;
                    float score=Rating(p,4.65f);
                    if(score<closest)
                    {
                        closest=score;
                        closeCar=item;
                    }
                }
                if(closeCar!=null)
                {
                    var car=closeCar.car;
                    if(closest+.53f<best)
                    {
                        best=closest;
                        action=ActionPoint.Vehicle;
                        prompt=car.source==Source.Stock?"Aracı incele  •  "+car.Name:"Satın alma teklifi  •  "+car.Name;
                    }
                    if(car.source==Source.Stock) nearbyKeys="F  Bin      P  Fotoğraf";
                }
            }

            if(race!=null) return;
            for(int i=0;i<TownMap.Places.Length;i++)
            {
                if(i==shop) continue;
                var local=Position-TownMap.Centre(i);
                if(Mathf.Abs(local.x)>21||Mathf.Abs(local.z)>23) continue;
                place=i;
                if(i<5)
                {
                    if(!Driving&&local.z<=4&&best>=9)
                    {
                        action=ActionPoint.Property;
                        prompt=(Game.Owns(i)?"Mülküm  •  ":"Mülkü incele  •  ")+TownMap.Places[i];
                    }
                }
                else if(i==TownMap.Market)
                {
                    if(!Game.MarketOpen) { action=ActionPoint.Market; prompt="Pazar takvimi  •  Cumartesi"; }
                    else if(!Driving&&best>=9) { action=ActionPoint.Market; prompt="Pazardaki araçlara göz at"; }
                }
                else if(Mathf.Abs(local.x)<14 && local.z<10)
                {
                    if(i==TownMap.Wash) { action=ActionPoint.Wash; prompt=TownMap.Places[i]; }
                    else if(i==TownMap.Service) { action=ActionPoint.Service; prompt=TownMap.Places[i]; }
                    else {action=ActionPoint.Race; prompt="Liman yarışı"; }
                }
                break;
            }
            if(Driving)
            {
                nearbyKeys="F  İn      B  Korna      L  Far";
                if(action!=ActionPoint.None && Mathf.Abs(speed)>2) prompt="İşlem için dur";
                else if((TownMap.Centre(shop)-Position).sqrMagnitude<425 && action==ActionPoint.None)
                {prompt="Galeride park et";promptKey="R";}
            }
        }

        public void Interact()
        {
            if(!OnRoad||race!=null||(Driving&&Mathf.Abs(speed)>2))return;
            switch(action)
            {
                case ActionPoint.Computer: OpenOffice(Page.Desktop); break;
                case ActionPoint.Seller: Inspect(focus.car,Page.Walk,false); break;
                case ActionPoint.Buyer:
                    partner=focus;
                    selected=partner.car;
                    price=partner.buyer.cash;
                    reply="";
                    atComputer=false;
                    FaceCustomer();
                    Show(Page.Customer);break;
                case ActionPoint.Vehicle: Inspect(closeCar.car,Page.Walk,false);break;
                case ActionPoint.Property: PreviewProperty(place,Page.Walk); break;
                case ActionPoint.Market:
                    if(!Game.MarketOpen) Notify("Oto pazarı sadece cumartesi açık. Ofis takviminden günü ilerletebilirsin.");
                    else if(!Driving) {OpenOffice(Page.Office,true);}
                    break;
                case ActionPoint.Service: case ActionPoint.Wash: case ActionPoint.Race:
                    site=place;
                    if(Game.cars.Count==0) {Notify("Önce bir araç satın al.",true);break;}
                    speed=0;
                    selected=driving?.car??Game.cars[0];
                    selectedIndex=Game.cars.IndexOf(selected);
                    paint=selected.color;
                    Show(action==ActionPoint.Race?Page.Race:Page.Service);
                    break;
            }
        }

        void FaceCustomer()
        {
            Vector3 p=partner.Transform.position;
            Vector3 delta=Vector3.ProjectOnPlane(foot-p,Vector3.up);
            if(delta.sqrMagnitude<.1f)delta=Vector3.back;
            partner.Transform.rotation=Quaternion.LookRotation(delta);
            var head=p+Vector3.up*1.47f;
            View.transform.position=head+delta.normalized*2.45f+Vector3.up*.12f;
            View.transform.LookAt(head);
            View.fieldOfView=48;
        }

        void Inspect(Car c,Page src,bool pc)
        {
            selected=c; price=c.ask; parentPage=src; atComputer=pc; reply="";
            Show(c.source==Source.Stock ? Page.Car : Page.Buy);
        }

        void TravelToOffice()
        {
            if(Driving || race!=null) return;
            var desk=TownMap.Desk(Game.activeShop);
            var arrival=desk+new Vector3(1.28f,0,2.3f);
            if(!CarMotion.Walkable(arrival)) { Travel(Game.activeShop);return; }
            route=-1;
            foot=arrival;
            yaw=Quaternion.LookRotation(desk-foot).eulerAngles.y;
            pitch=4;
            Show(Page.Walk);
            PickAction();
        }

        public void Travel(int destination)
        {
            if(destination<0||destination>=TownMap.Places.Length||race!=null) return;
            route=-1;
            speed=steer=0; pitch=4; yaw=0;
            if(Driving)
            {
                var p=TownMap.Entry(destination);
                if(destination==TownMap.Wash || destination==TownMap.Service)
                    p=TownMap.Centre(destination)+Vector3.back*9;
                p.y=CarMotion.Ground(p);
                driving.Transform.SetPositionAndRotation(p,Quaternion.identity);
                driveYaw=0;
            }
            else
            {
                foot=TownMap.TravelPoint(destination);
                if(destination>=3 && destination<=TownMap.Market || destination==TownMap.Race) pitch=destination==4?-12:-7;
                if(destination<3&&destination!=Game.activeShop)foot=TownMap.Entry(destination)+Vector3.forward*5;
                if(!CarMotion.Walkable(foot))foot=TownMap.Entry(destination);
            }
            Show(Page.Walk);
            PickAction();
            Notify(TownMap.Places[destination]+" • "+Game.Weekday);
        }

        public void EnterCar(int id)
        {
            var v=Actors.Vehicle(id);
            if(v==null||v.car.source!=Source.Stock||Driving) return;
            driving=v;
            driving.box.enabled=false;
            driving.car.buyers.Clear();
            Actors.Queue(false,id);
            speed=steer=0;
            driveYaw=v.Transform.eulerAngles.y;drivePitch=16;reversingCam=false;
            sound.Play("door");sound.Play("start");
            Show(Page.Walk);
            PickAction();
            Notify("W / S   Gaz ve fren     •     A / D   Yön     •     R   Galeriye park et");
        }

        void ExitCar(bool park)
        {
            if(!Driving||race!=null)return;
            if(!park&&Mathf.Abs(speed)>2.5f) {Notify("İnmek için önce dur.",true);return;}
            var v=driving;
            var t=v.Transform;
            if(park||!v.Away) v.Park();
            else v.box.enabled=true;
            Physics.SyncTransforms();
            var p=CarMotion.SafeExit(t.position,t.rotation,v.model.Width,v.model.Length);
            if(float.IsNaN(p.x)) {v.box.enabled=false;Notify("Kapılar kapalı. R ile galeriye dönebilirsin.",true);return;}
            speed=steer=0;
            foot=p;
            yaw=Quaternion.LookRotation(t.position-p).eulerAngles.y;
            pitch=9;
            driving=null;
            Actors.Queue();
            sound.Play("door");
            bool saved=Save(); Show(Page.Walk);
            PickAction();
            if(saved&&park) Notify("Araç galerideki yerine park edildi.");
        }

        void Drive(float dt)
        {
            if(race==null)
            {
                PickAction();
                if((keys.Hit(Key.Use)||keys.Hit(Key.Snap))&&action!=ActionPoint.None){Interact();if(!OnRoad)return;}
                if(keys.Hit(Key.Car)||keys.Hit(Key.Reset)){ExitCar(keys.Hit(Key.Reset));return;}
                if(keys.Hit(Key.Photo)&&Mathf.Abs(speed)<1) {StartPhoto(driving.car.id);return;}
            }
            else if(keys.Hit(Key.Reset)) ResetRaceCar();
            if(keys.Hit(Key.Flip))reversingCam=!reversingCam;
            if(keys.Hit(Key.Horn))sound.Play("horn");
            if(keys.Hit(Key.Torch))lights=!lights;
            bool ready=race==null||countdown<=0;
            float oldSpeed=speed;
            steer=Mathf.MoveTowards(steer,keys.move.x,dt*(keys.move.x==0?6.5f:4.2f));
            speed=ready?CarMotion.Accelerate(driving.car,speed,keys.move.y,keys.brake,dt):0;
            if(Mathf.Abs(speed)>.01f&&!CarMotion.Roll(driving,speed,steer,keys.brake,dt))
            {
                if(Mathf.Abs(oldSpeed)>5 && StepTime-lastHit>1)
                {
                    lastHit=StepTime;sound.Play("skid");
                    driving.car.dirt=Mathf.Min(100,driving.car.dirt+4);
                    driving.model.SetDirt(driving.car.dirt*.01f);
                }
                speed=0;
            }
            if(keys.brake&&Mathf.Abs(oldSpeed)>9&&driftTime<=0){sound.Play("skid");driftTime=1.35f;}
            driftTime-=dt;
            distanceDriven+=Mathf.Abs(speed)*dt;
            if(distanceDriven>=1000)
            {
                distanceDriven-=1000;
                driving.car.km++;
                driving.car.dirt=Mathf.Min(100,driving.car.dirt+3);
                driving.model.SetDirt(driving.car.dirt*.01f);
            }
            driving.model.Drive(speed,steer,keys.brake||oldSpeed>speed+.1f,Sun.IsNight||lights,dt);
            Follow(dt);
            if(race!=null) RaceTick(dt);
        }

        void Follow(float dt)
        {
            var t=driving.Transform;
            float ideal=t.eulerAngles.y+(reversingCam?180:0);
            driveYaw=Mathf.LerpAngle(driveYaw,ideal,1-Mathf.Exp(-dt*10));
            drivePitch=Mathf.Clamp(drivePitch-Look(dt).y*.44f,8,37);
            var rot=Quaternion.Euler(drivePitch,driveYaw,0);
            float distance=driving.model.Length+2.68f+Mathf.Min(1.25f,Mathf.Abs(speed)*.034f);
            var aim=t.position+Vector3.up*(driving.model.Height*.73f+.22f);
            var dir=rot*Vector3.back;
            if(Physics.SphereCast(aim,.21f,dir,out var hit,distance,WorldMask,QueryTriggerInteraction.Ignore))
            {
                distance=Mathf.Max(1,hit.distance-.18f);
                if(distance<3.5f) { aim+=Vector3.up*.6f; distance=Mathf.Min(distance,2.5f); }
            }
            View.transform.SetPositionAndRotation(aim+dir*distance,rot*Quaternion.Euler(-6,0,0));
            View.fieldOfView=58+Mathf.Min(12,Mathf.Abs(speed)*.36f);
        }

        void TitleCamera()
        {
            var center=TownMap.Slot(Game.activeShop,1);
            if(Actors.vehicles.Count>0)
                center=Actors.vehicles[Mathf.Min(1,Actors.vehicles.Count-1)].Transform.position;
            float a=Mathf.Sin(atmosphere*.115f);
            var cam=center+new Vector3(-4.85f+a*.51f,1.12f+a*.14f,-4.85f-a*.45f);
            View.transform.position=cam;
            View.transform.LookAt(center+Vector3.up*1.13f);
            View.transform.rotation*=Quaternion.Euler(0,-14,0);
            View.fieldOfView=42.5f;
        }
    }
}
