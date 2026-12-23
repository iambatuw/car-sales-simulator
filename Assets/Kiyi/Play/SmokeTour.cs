#if DEBUG
using System.Collections;
using System.IO;
using UnityEngine;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        // Opt-in standalone smoke tour. Never load or overwrite the player's campaign.
        IEnumerator Start()
        {
            if (!Debug.isDebugBuild || !System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-kiyi-tour")) yield break;
            Application.runInBackground=true;
            string dir=Path.Combine(Application.temporaryCachePath,"KiyiTour",System.Guid.NewGuid().ToString());
            Directory.CreateDirectory(dir);
            Debug.Log("TOUR "+dir);
            store=new GameStore(dir);
            album=new Album(View,store,city);
            ReadSave();
            IEnumerator Shot(string name)
            {
                Debug.Log("TOUR "+name+" "+ScreenMode+" "+Game.cash+" "+Game.cars.Count);
                yield return null;
                yield return new WaitForEndOfFrame();
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                if(frame){File.WriteAllBytes(Path.Combine(dir,name+".png"),frame.EncodeToPNG());Destroy(frame);}
                yield return null;
            }
            void Check(bool ok,string test)
            {
                if(!ok) throw new System.Exception("TOUR "+test+" "+Game.message);
            }
            yield return Shot("title");
            Begin(false);
            Check(Game.cars.Count==0,"empty start");
            yield return Shot("start");
            foot=new Vector3(13,0,-22);yaw=27;pitch=-14;
            Show(Page.Walk);
            yield return Shot("sign");
            Physics.SyncTransforms();
            int blocked=0;
            for(int lane=-210;lane<=210;lane+=60)
            for(int side=-1;side<=1;side+=2)
            for(int p=-213;p<=213;p++)
            for(int axis=0;axis<2;axis++)
            {
                float s=lane+side*2.64f;
                var at=new Vector3(axis==0?s:p,.77f,axis==0?p:s);
                if(Physics.CheckBox(at,new Vector3(1,.58f,2.35f),Quaternion.Euler(0,90*axis,0),1,QueryTriggerInteraction.Ignore))
                    if(++blocked<=10) Debug.Log("TOUR obstacle "+at);
            }
            Debug.Log("TOUR road obstructions "+blocked);
            foot=TownMap.Desk(0)+Vector3.forward*1.9f;
            yaw=180;
            PickAction();Interact();
            Check(ScreenMode==Page.Desktop,"desk");
            yield return Shot("desktop");
            controls[0].onClick.Invoke();
            var c=Game.offers.Find(x=>x.source==Source.Web && x.ask<=Game.cash);
            Inspect(c,Page.Office,true);
            yield return Shot("offer");
            TradeBuy(c);
            Check(ScreenMode==Page.Delivery,"purchase");
            yield return Shot("delivery");
            FinishDelivery();
            EnterCar(c.id);
            Check(Driving,"drive");
            // Drive into a real, active traffic vehicle in a single simulation step,
            // check the original instance survives its next tick, then back away.
            bool tested=false;
            Physics.SyncTransforms();
            foreach(var body in city.GetComponentsInChildren<BoxCollider>())
            {
                if(body.transform.parent.name!="Cadde yaşamı" || body.size.z<2) continue;
                var t=body.transform;
                var from=t.position-t.forward*8;
                if(Physics.CheckBox(from+Vector3.up*.76f,new Vector3(1,.58f,2.5f),t.rotation,257))continue;
                driving.Transform.SetPositionAndRotation(from,t.rotation);
                driveYaw=t.eulerAngles.y;
                bool clear=CarMotion.Roll(driving,25,0,false,.32f);
                Check(!clear && Vector3.Distance(t.position,Position)>3,"contact");
                traffic.Tick(.015f,Position,driving,false,false);
                Check(t.gameObject.activeInHierarchy,"traffic vanished");
                Follow(1);
                yield return Shot("contact");
                Check(CarMotion.Roll(driving,-5,0,false,.08f),"separation");
                tested=true;
                break;
            }
            Check(tested,"traffic sample");
            Travel(6);Interact();
            yield return Shot("wash");
            if(c.dirt>0) PayGarage(Job.Wash);
            Travel(7);Interact();
            yield return Shot("service");
            if(c.motor<100||c.body<100||c.tires<100) PayGarage(Job.Repair);
            Show(Page.Walk);
            driving.Transform.SetPositionAndRotation(new Vector3(-212.64f,.01f,192),Quaternion.identity);
            driveYaw=0;
            for(int i=0;i<20;i++) CarMotion.Roll(driving,13,0,false,.05f);
            Follow(1);
            yield return Shot("corner");
            for(int i=0;i<20;i++) CarMotion.Roll(driving,17,0,false,.05f);
            Check(Position.z+driving.model.Length*.5f<=220 && Position.z>213,"edge "+Position);
            Check(CarMotion.Roll(driving,-6,0,false,.08f),"reverse");
            yield return Shot("wall");
            Travel(8); Interact(); Launch(false);
            Check(race!=null,"launch");
            yield return Shot("race");
            countdown=0;
            // Follow the circuit with the same steering and collision checks as Drive.
            for(int i=0;i<6000 && race!=null;i++)
            {
                var t=driving.Transform;
                var offset=Circuit.Gates[race.gate]-Position;
                float angle=Vector3.SignedAngle(t.forward,offset,Vector3.up);
                float turn=Mathf.Clamp(angle/7,-1,1);
                float velocity=Mathf.Abs(angle)>7?11:23;
                Check(CarMotion.Roll(driving,velocity,turn,false,.02f),"circuit obstruction "+Position);
                RaceTick(.02f);
            }
            Check(Game.won==1,"finish");
            yield return Shot("finish");
            Back();
            Travel(0);
            StartPhoto(c.id);
            yield return Shot("photo");
            Check(album.Capture(c),"photo");
            Show(Page.Walk);
            OpenOffice(Page.Stock);
            Inspect(c,Page.Stock,true);
            price=c.Value;
            TradePublish(c,true);
            Check(c.listed,"listing");
            yield return Shot("listing");
            LeaveDesk();
            for(int i=0;i<15&&c.buyers.Count==0;i++)Advance(20);
            Check(c.buyers.Count>0,"customer");
            var buyer=c.buyers[0];
            if(buyer.wantsReport)Check(Game.Certify(c.id),"certificate");
            Actors.Queue(true);
            focus=Actors.Person(buyer.id);action=ActionPoint.Buyer;Interact();
            yield return Shot("customer");
            price=buyer.limit;
            TradeSell(c,buyer,false);
            if(ScreenMode==Page.ConfirmSale)TradeSell(c,buyer,true);
            Check(Game.sold==1,"sale");
            Advance(1440-Game.minutes+600);
            Travel(5);
            yield return Shot("market");
            Check(Game.MarketOpen,"saturday");
            for(int i=3;i<5;i++){Travel(i);yield return Shot("house"+i);}
            long balance=Game.cash;
            ToTitle();Begin(true);
            Check(Game.cash==balance && Game.sold==1 && Game.won==1,"resume");
            yield return Shot("resume");
            Check(Game.offers.Exists(x=>x.source==Source.Visitor),"visitor");
            var used=Game.offers.Find(x=>x.source==Source.Market && x.ask<Game.cash);
            Check(used!=null && Game.Buy(used.id,used.ask),"market purchase");
            RefreshStock(true);
            // Separate funded fixture for endgame assets, after the real save check.
            Game.cash=20000000;
            foreach(int index in new[]{1,2,3,4})
            {
                PreviewProperty(index,Page.Map);
                yield return Shot("estate"+index);
                UseEstate();
                Check(Game.Owns(index),"estate");
            }
            Advance(720);
            Travel(2);
            yield return Shot("night");
            Debug.Log("TOUR PASS");
            Quit();
        }
    }
}
#endif
