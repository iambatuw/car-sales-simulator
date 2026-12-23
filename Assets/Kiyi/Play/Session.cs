using System;
using System.IO;
using UnityEngine;
using Key = Kiyi.InputBindings.Button;

namespace Kiyi
{
    public enum Page
    {
        Title, Walk, Pause, Help, Settings, Map, Office, Stock, Buy, Customer, Car, Report, Photo,
        Properties, PaintShop, Shop, Service, Race, Stake, Result, LeaveRace, Reset, Ledger, Day, ConfirmSale, Delivery, Desktop
    }

    public sealed partial class KiyiGame
    {
        public Page ScreenMode {get;private set;}
        public Vector3 Position => driving!=null?driving.Transform.position:foot;
        public bool Driving => driving!=null;
        public int Route => route;
        public float Speed => speed;
        public int CurrentGate => race?.gate??-1;
        public bool Playing => started;
        Page parentPage, reportFrom, confirmFrom, helpReturn;
        Kit ui;
        InputBindings keys;
        GameAudio sound;
        DriveEffects effects;
        StreetMotion traffic;
        Album album;
        bool started, hasSave, wasRecovered;
        Business pending;
        float music,fx,sensitivity,clockRemainder,autoSave;
        float hintTime,ignoreLook;
        bool warningToast;
        int quality;
        RectTransform layer,toast;
        DisplayCar driving;
        Car selected;
        Shopper partner;
        int price,browse,site,route=-1,styleWall,styleFloor,stylePattern,paint,selectedIndex;
        string reply="",lastResult="";
        float speed,steer,walkTime,yaw,pitch,driveYaw,drivePitch,stepMeter,distanceDriven;
        Vector3 foot;
        bool reversingCam,lights;
        Circuit race;
        VehicleView rivalView;
        float countdown,pace;
        bool didWin;
        bool OnRoad => ScreenMode==Page.Walk;
        bool IsTitle => ScreenMode==Page.Title||(!started&&ScreenMode!=Page.Walk);
        bool IsPreview => ScreenMode==Page.Properties||ScreenMode==Page.PaintShop;
        float StepTime => Time.unscaledTime;

        partial void SetupPlay()
        {
            keys=new InputBindings();
            ui=new Kit(transform);
            Sites.BindMonitors(Monitor);
            layer=ui.Group(ui.frame,0,0,ui.W,ui.H,"Sayfalar");
            sound=gameObject.AddComponent<GameAudio>();
            music=PlayerPrefs.GetFloat("Music",.42f);
            fx=PlayerPrefs.GetFloat("Effects",.78f);
            sensitivity=PlayerPrefs.GetFloat("Sensitivity",.117f);
            quality=Mathf.Clamp(PlayerPrefs.GetInt("Quality",1),0,2);
            ApplySettings();
            ui.tap=()=>sound.Play("click");
            effects=new DriveEffects(city);
            traffic=new StreetMotion(city);
            album=new Album(View,store,city);
            ReadSave();
            Show(Page.Title);
        }

        void ApplySettings()
        {
            sound.SetVolume(music,fx);
            Sun.Quality(quality);
            PlayerPrefs.SetFloat("Music",music);
            PlayerPrefs.SetFloat("Effects",fx);
            PlayerPrefs.SetFloat("Sensitivity",sensitivity);
            PlayerPrefs.SetInt("Quality",quality);
        }

        void ReadSave()
        {
            pending=store.Load(out wasRecovered);
            hasSave=pending!=null;
        }

        public void Begin(bool resume)
        {
            if(resume&&!hasSave) return;
            var g=resume ? pending : Business.New();
            if(g==null) return;
            bool cancelledRace=g.raceCar!=0;
            if(cancelledRace) g.EndRace(false);
            if(!resume&&store.Exists)
            {
                // Isolate the previous campaign so a new game cannot reuse old car photographs.
                if(!store.Archive()) { Notify("Önceki kayıt arşivlenemedi. Yeni oyun başlatılmadı.",true);return; }
            }
            Actors.Clear();
            Game=g;
            for(int i=0;i<=TownMap.Market;i++) Sites.Build(i,Game);
            Actors=new ShowroomActors(city,Game);
            album.Clear();
            LightTime();
            driving=null; speed=steer=distanceDriven=clockRemainder=0;
            race=null;partner=null; route=-1;
            started=true;
            foot=TownMap.Centre(Game.activeShop)+new Vector3(-2.35f,0,-10.65f);
            yaw=9; pitch=-3;
            Show(Page.Walk);
            if(!Save()) return;
            if(cancelledRace) Notify("Yarım kalan yarış hükmen kaybedildi. "+Game.message,true);
            else if(resume&&wasRecovered) Notify("Kayıt yedekten kurtarıldı.");
            else Notify(resume?"Galerine hoş geldin.":"Galerin hazır. İlk aracını ofis bilgisayarından bul.");
        }

        bool Save()
        {
            if(!started) return false;
            autoSave=0;
            if(store.Save(Game)) return true;
            Notify("Kaydedilemedi. "+store.Error,true);
            return false;
        }

        void ToTitle()
        {
            if(race!=null) return;
            if(started&&!Save()) return;
            started=false;
            driving=null;
            speed=0;
            partner=null;
            ReadSave();
            Actors.Clear();
            Game=Business.Showcase();
            for(int i=0;i<=TownMap.Market;i++) Sites.Build(i,Game);
            Actors=new ShowroomActors(city,Game);
            Show(Page.Title);
        }

        void Quit()
        {
            if(started&&!Save())return;
            PlayerPrefs.Save();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
            #else
            Application.Quit();
            #endif
        }

        void OnApplicationQuit()
        {
            if(started) Save();
        }

        void OnApplicationFocus(bool focused)
        {
            if(!focused && Application.isPlaying && started && OnRoad) Show(Page.Pause);
            if(focused && keys!=null) { LockCursor(); ignoreLook=.16f; }
        }

        void LockCursor()
        {
            bool captured=OnRoad||ScreenMode==Page.Photo;
            Cursor.lockState=captured?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!captured;
        }

        partial void DisposePlay()
        {
            keys?.Dispose();
            album?.Clear();
            PlayerPrefs.Save();
        }

        void Show(Page page)
        {
            if(ScreenMode==Page.PaintShop && page!=Page.PaintShop) Sites.Build(Game.activeShop,Game);
            if(page==Page.PaintShop && ScreenMode!=page) InitDecor();
            if(page!=Page.Walk && toast && hintTime>0 && !warningToast) toast.gameObject.SetActive(false);
            ScreenMode=page;
            ignoreLook=.11f;
            if(page==Page.Walk)
            {
                atComputer=false;
                partner=null;
                if(driving==null) FootCamera();
                else Follow(1);
            }
            if(page==Page.Title)
            {
                foreach(var person in Actors.people) person.model.gameObject.SetActive(false);
                Sun.Set(14.4f);
                CityArt.SetNight(0);
                TitleCamera();
            }
            LockCursor();
            Draw();
        }

        readonly System.Collections.Generic.Dictionary<Page,int> focusByPage=new();
        Page drawnPage;
        UnityEngine.UI.Button[] controls=Array.Empty<UnityEngine.UI.Button>();
        RectTransform focusRing;
        UnityEngine.UI.Button preferredFocus;

        void Draw()
        {
            var events=UnityEngine.EventSystems.EventSystem.current;
            if(events && events.currentSelectedGameObject)
            {
                for(int i=0;i<controls.Length;i++)
                    if(controls[i] && controls[i].gameObject==events.currentSelectedGameObject)
                        focusByPage[drawnPage]=i;
            }
            if(drawnPage==Page.Walk) focusByPage.Clear();
            drawnPage=ScreenMode;
            controls=Array.Empty<UnityEngine.UI.Button>();
            preferredFocus=null;
            Kit.Clear(layer);
            album.Trim();
            Kit.Place(layer,0,0,ui.W,ui.H);
            if(ScreenMode==Page.Walk) { BuildHud();BuildMarkers();return; }
            if(ScreenMode==Page.Photo) { PhotoFrame();return; }
            var content=ui.Group(layer,(ui.W-1440)*.5f,(ui.H-810)*.5f,1440,810,"Sayfa");
            switch(ScreenMode)
            {
                case Page.Delivery: DeliveryPanel(content);break;
                case Page.Title: Title(content); break;
                case Page.Desktop: Desktop(content);break;
                case Page.Pause: Pause(content); break;
                case Page.Help: Guide(content); break;
                case Page.Settings: Settings(content); break;
                case Page.Reset: ConfirmNew(content); break;
                case Page.Map: MapPage(content); break;
                case Page.Office: case Page.Stock: case Page.Shop: case Page.Ledger: case Page.Day: Computer(content);break;
                case Page.Buy: case Page.Customer: case Page.Car: Trade(content);break;
                case Page.Report: Report(content);break;
                case Page.ConfirmSale: SaleWarning(content);break;
                case Page.Properties: PropertyPage(content);break;
                case Page.PaintShop: DesignPage(content);break;
                case Page.Service: Workshop(content);break;
                case Page.Race: case Page.Stake: case Page.LeaveRace: case Page.Result: RacePage(content);break;
            }
            if(!content || !content.gameObject.activeInHierarchy || !events) return;
            controls=content.GetComponentsInChildren<UnityEngine.UI.Button>();
            if(controls.Length==0)return;
            bool rail=ScreenMode==Page.Title||ScreenMode==Page.Pause;
            if(rail)
            {
                for(int i=0;i<controls.Length;i++)
                    controls[i].navigation=new UnityEngine.UI.Navigation
                    {
                        mode=UnityEngine.UI.Navigation.Mode.Explicit,
                        selectOnUp=controls[(i+controls.Length-1)%controls.Length],
                        selectOnDown=controls[(i+1)%controls.Length]
                    };
            }
            else
            {
                var ring=ui.Fill(content,0,0,1,1,Palette.Gold,1,4);
                ring.outline=3;
                focusRing=ring.rectTransform;
            }
            int index=0;
            if(ScreenMode!=Page.Reset && ScreenMode!=Page.ConfirmSale && ScreenMode!=Page.LeaveRace)
            {
                if(!focusByPage.TryGetValue(ScreenMode,out index) && preferredFocus)
                    index=Mathf.Max(0,Array.IndexOf(controls,preferredFocus));
            }
            if(index>=controls.Length || !controls[index].interactable)
                index=Array.FindIndex(controls,b=>b.interactable);
            if(index>=0)controls[index].Select();
            UpdateFocus();
        }

        void UpdateFocus()
        {
            if(!focusRing || !focusRing.gameObject.activeInHierarchy) return;
            var current=UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            if(!current || !current.transform.IsChildOf(layer))return;
            var target=(RectTransform)current.transform;
            if(focusRing.parent==target)return;
            focusRing.SetParent(target,false);
            Kit.Place(focusRing,-3,-3,target.rect.width+6,target.rect.height+6);
        }

        void Back()
        {
            switch(ScreenMode)
            {
                case Page.Result: if(!settled && !(settled=Save())) return; Show(Page.Walk);break;
                case Page.Delivery: FinishDelivery();break;
                case Page.Title: break;
                case Page.Walk: Show(Page.Pause);break;
                case Page.Settings: case Page.Help: Show(helpReturn);break;
                case Page.Reset: Show(confirmFrom);break;
                case Page.Report: Show(reportFrom);break;
                case Page.ConfirmSale: Show(Page.Customer);break;
                case Page.Desktop: LeaveDesk();break;
                case Page.Office: case Page.Stock: Show(atComputer?Page.Desktop:Page.Walk);break;
                case Page.PaintShop: Show(Page.Shop);break;
                case Page.Shop: case Page.Ledger: case Page.Day: browse=0;Show(Page.Desktop);break;
                case Page.Buy: case Page.Car: case Page.Properties: Show(parentPage);break;
                case Page.Stake: Show(Page.Race);break;
                case Page.LeaveRace: Show(Page.Pause);break;
                case Page.Photo: Show(Page.Walk);break;
                default: Show(Page.Walk);break;
            }
        }

        bool AtDesk => atComputer && ScreenMode is Page.Desktop or Page.Office or Page.Stock
            or Page.Shop or Page.Day or Page.Ledger or Page.Car or Page.Buy or Page.Report
            or Page.Properties or Page.PaintShop;

        void LeaveDesk()
        {
            browse=0;
            Show(Page.Walk);
        }

        partial void TickPlay(float dt)
        {
            if(ui==null) return;
            if(ui.Resize()) Draw();
            UpdateFocus();
            if(hintTime>0 && (hintTime-=dt)<=0 && toast) toast.gameObject.SetActive(false);
            ignoreLook=Mathf.Max(0,ignoreLook-dt);
            if(AtDesk && keys.Hit(Key.Use)) LeaveDesk();
            else if(keys.Hit(Key.Back)) Back();
            else if(ScreenMode==Page.Title)
            {
                TitleCamera();
                // Submit goes through InputSystemUIInputModule, including Enter and gamepad A.
            }
            else if(ScreenMode==Page.Delivery) Deliver(dt);
            else if(ScreenMode==Page.Photo) PhotoControl(dt);
            else if(OnRoad) FreePlay(dt);
            else if(ScreenMode==Page.Map && keys.Hit(Key.Map)) Back();
            else if(ScreenMode==Page.Help && keys.Hit(Key.Help)) Back();
            else if(ScreenMode==Page.Stock && keys.Hit(Key.Tab)) Show(Page.Walk);
            else if(ScreenMode==Page.Customer&&partner!=null)
                partner.model.Animate(0,true,dt);
            bool moving=OnRoad||ScreenMode==Page.Title;
            if(moving)
            {
                Sites.Tick(dt);
                birds.Tick(dt);
                if(!IsTitle) Actors.Tick(dt,View.transform.position,-1,Sun.IsNight,driving?.car.id??0);
                traffic.Tick(dt,IsTitle?TownMap.Centre(Game.activeShop):Position,driving,Sun.IsNight,race!=null);
            }
            sound.Tick(IsTitle,!moving,Driving,speed,Mathf.Abs(keys.move.y),driving?.car.model??0,Sun.IsNight,dt);
            effects.Tick(driving?.Transform,speed,steer,keys.brake,moving?dt:0);
            if(OnRoad) { UpdateHud();UpdateMarkers(); }
            keys.FrameEnd();
        }

        void OpenMap()
        {
            site=route>=0?route:Game.activeShop;
            Show(Page.Map);
        }

        void FreePlay(float dt)
        {
            if(keys.Hit(Key.Help)){helpReturn=Page.Walk;Show(Page.Help);return;}
            if(keys.Hit(Key.Map)&&race==null) {OpenMap();return;}
            if(keys.Hit(Key.Tab)&&race==null&&!Driving) {OpenOffice(Page.Stock,true);return;}
            if(!Application.isEditor && Cursor.lockState!=CursorLockMode.Locked) LockCursor();
            if(race==null)
            {
                clockRemainder+=dt;
                if(clockRemainder>=1f)
                {
                    int minutes=(int)clockRemainder;
                    clockRemainder-=minutes;
                    Advance(minutes);
                }
                autoSave+=dt;
                if(autoSave>40) Save();
                if(route>=0 && (TownMap.TravelPoint(route)-Position).sqrMagnitude<75)
                {Notify(TownMap.Places[route]+" • Hedefe ulaştın.");route=-1;}
            }
            if(Driving) Drive(dt); else Walk(dt);
        }

        bool OnDisplay(Car c) => c!=driving?.car && Actors.Vehicle(c.id)?.Away==false;

        void Advance(int minutes)
        {
            int oldDay=Game.day, oldQueue=Game.Customers, oldOffers=Game.offers.Count;
            Game.Advance(minutes,OnDisplay);
            LightTime();
            if(Game.day!=oldDay)
            {
                Sites.Build(TownMap.Market,Game);
                RefreshStock();
                if(!Save())return;
                Notify(Game.MarketOpen?"Cumartesi • Oto pazarı açıldı!":"Yeni gün • Bireysel ilanlar yenilendi.");
            }
            else if(Game.offers.Count!=oldOffers)
            {
                RefreshStock();
                Notify("Ofise bir satıcı geldi. Aracını inceleyebilirsin.");
            }
            else if(oldQueue!=Game.Customers)
            {
                Actors.Queue(false,driving?.car.id??0);
                if(oldQueue==0 && Game.Customers>0) Notify("Galerine bir alıcı geldi. Yanına gidip E ile konuş.");
            }
        }

        void RefreshStock(bool reset=false)
        {
            int id=driving?.car.id??0;
            Vector3 p=Position;
            Quaternion dir=driving!=null?driving.Transform.rotation:Quaternion.identity;
            Actors.Refresh(reset);
            if(id!=0)
            {
                driving=Actors.Vehicle(id);
                if(driving!=null)
                {
                    driving.Transform.SetPositionAndRotation(p,dir);
                    driving.box.enabled=false;
                    Actors.Queue(false,id);
                }
            }
            Physics.SyncTransforms();
            if(!Driving && !CarMotion.Walkable(foot)) foot=TownMap.Entry(Game.activeShop);
        }

        void Notify(string value,bool warn=false)
        {
            if(string.IsNullOrWhiteSpace(value)||ui==null) return;
            if(toast) {toast.gameObject.SetActive(false);Destroy(toast.gameObject);}
            float w=Mathf.Clamp(92+value.Length*10.1f,310,940);
            float top=OnRoad?98:Mathf.Max(0,(ui.H-810)*.5f+2);
            toast=ui.Group(ui.frame,(ui.W-w)*.5f,top,w,49,"Bildirim");
            ui.Fill(toast,0,0,w,49,Palette.Night,.97f,9);
            ui.Fill(toast,0,7,4,35,warn?Palette.Sun:Palette.Aqua,1,2);
            ui.Icon(toast,warn?Symbol.Bolt:Symbol.Check,14,13,23,warn?Palette.Sun:Palette.Aqua);
            ui.Txt(toast,value,48,0,w-61,49,18,Palette.White,TypeFace.Bold,TextAnchor.MiddleCenter);
            warningToast=warn;
            hintTime=warn?4.5f:3.35f;
        }
    }
}
