using UnityEngine;
using UnityEngine.UI;
using static Kiyi.Palette;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        sealed class Dashboard
        {
            public MapGraphic map;
            public RectTransform drive, walk, promptPanel, extra, dot, bearing, arrow, bar, countPanel;
            public Text clock, day, money, stars, objective, caption, key, action, nearby, kmh, gear;
            public Text destination, metres, time, gates, rank, count;
            public int dayNo=-1, minute=-1, rep=-1, velocity=-1, distance=-1, lastGate=-1, tenth=-1;
            public long cash=long.MinValue;
        }
        Dashboard hud;

        static void HudText(Text field,string value,int size)
        {
            if(field.text==value) return;
            field.fontSize=size;
            field.text=value;
            Kit.Fit(field);
        }

        static void VisibleHud(RectTransform group,bool visible)
        {
            if(group.gameObject.activeSelf!=visible) group.gameObject.SetActive(visible);
        }

        float MapHeading => Driving?driving.Transform.eulerAngles.y:yaw;

        void BuildHud()
        {
            var h=hud=new Dashboard();
            float w=ui.W,b=ui.H-24,c=w*.5f;
            var left=ui.Group(layer,24,24,310,54,"Kıyıkent");
            ui.Fill(left,0,0,310,54,Night,.95f,0,9);
            ui.Fill(left,5,0,6,54,Palette.Sun,1,0,9);
            h.caption=ui.Txt(left,"",27,0,74,54,16,Gold,TypeFace.Bold);
            h.day=ui.Txt(left,"",103,0,106,54,19,White,TypeFace.Bold);
            ui.Fill(left,211,11,1,32,Muted,.45f);
            h.clock=ui.Txt(left,"",218,0,76,54,29,Ivory,TypeFace.Tall,TextAnchor.MiddleRight);

            var wallet=ui.Group(layer,w-332,24,296,54,"Bakiye ve itibar");
            ui.Fill(wallet,0,0,296,54,Night,.95f,0,9);
            ui.Icon(wallet,Symbol.Star,17,15,24,Gold);
            h.stars=ui.Txt(wallet,"",47,0,42,54,22,Gold,TypeFace.Bold);
            ui.Fill(wallet,92,12,1,30,Muted,.32f);
            h.money=ui.Txt(wallet,"",102,0,179,54,31,Ivory,TypeFace.Tall,TextAnchor.MiddleRight);

            if(race==null)
            {
                ui.Fade(left,0,58,335,60,Night,.94f,Night,.66f);
                h.objective=ui.Txt(left,"",15,61,312,54,17,White,TypeFace.Bold,TextAnchor.MiddleLeft,true);
            }
            else
            {
                ui.Fill(left,0,64,310,68,Night,.95f,8);
                ui.Icon(left,Symbol.Flag,13,74,23,Gold);
                h.rank=ui.Txt(left,"",44,70,124,31,19,Gold,TypeFace.Bold);
                h.time=ui.Txt(left,"",176,67,120,34,27,White,TypeFace.Tall,TextAnchor.MiddleRight);
                h.gates=ui.Txt(left,"",15,99,282,27,16,White,TypeFace.Bold);
                h.countPanel=ui.Group(layer,c-68,ui.H*.27f,136,88,"Start");
                ui.Fill(h.countPanel,0,0,136,88,Night,.91f,8,8);
                h.count=ui.Txt(h.countPanel,"",4,0,136,88,65,Gold,TypeFace.Sport,TextAnchor.MiddleCenter);
            }

            h.bearing=ui.Group(layer,c-140,24,280,54,"İstikamet");
            ui.Fill(h.bearing,0,0,280,54,Night,.95f,9);
            ui.Fill(h.bearing,9,8,38,38,Gold,1,19);
            h.arrow=ui.Icon(h.bearing,Symbol.Arrow,16,15,24,Ink).rectTransform;
            h.arrow.pivot=new Vector2(.5f,.5f);
            Kit.Move(h.arrow,28,27);
            h.destination=ui.Txt(h.bearing,"",56,0,144,54,18,White,TypeFace.Bold);
            h.metres=ui.Txt(h.bearing,"",201,0,66,54,18,Gold,TypeFace.Bold,TextAnchor.MiddleRight);

            var radar=ui.Group(layer,24,b-220,257,220,"Navigasyon");
            ui.Fill(radar,0,0,257,220,Night,.97f,3);
            h.map=ui.Group(radar,6,6,245,174,"Kent planı").gameObject.AddComponent<MapGraphic>();
            if(race==null)
            {
                ui.Key(radar,"M",12,187,26,25,Gold);
                ui.Txt(radar,"Harita",46,181,85,37,16,White,TypeFace.Bold);
            }
            else
            {
                ui.Icon(radar,Symbol.Flag,12,189,21,Gold);
                ui.Txt(radar,"Liman yarışı",40,181,128,37,16,White,TypeFace.Bold);
            }
            ui.Txt(radar,"K",221,181,22,37,15,Muted,TypeFace.Bold,TextAnchor.MiddleCenter);
            var north=ui.Icon(radar,Symbol.Arrow,193,209,18,Aqua).rectTransform;
            north.localRotation=Quaternion.Euler(0,0,90);

            h.walk=ui.Group(layer,w-264,b-44,240,44,"Kısayollar");
            ui.Fill(h.walk,0,0,240,44,Night,.9f,7);
            ui.Key(h.walk,"TAB",10,9,45,26);
            ui.Txt(h.walk,"Stok",64,0,52,44,16,White,TypeFace.Bold);
            ui.Key(h.walk,"H",125,9,27,26);
            ui.Txt(h.walk,"Rehber",162,0,70,44,16,White,TypeFace.Bold);

            h.drive=ui.Group(layer,w-259,b-112,235,112,"Gösterge");
            ui.Fill(h.drive,0,0,235,112,Night,.94f,9);
            ui.Fill(h.drive,17,23,42,45,Gold,1,6,4);
            h.gear=ui.Txt(h.drive,"",19,23,42,45,28,Ink,TypeFace.Bold,TextAnchor.MiddleCenter);
            h.kmh=ui.Txt(h.drive,"",63,0,100,86,64,White,TypeFace.Tall,TextAnchor.MiddleRight);
            ui.Txt(h.drive,"km/sa",169,39,55,32,16,Muted,TypeFace.Bold);
            ui.Fill(h.drive,15,87,201,9,Graphite,1,1,3);
            h.bar=ui.Fill(h.drive,15,87,1,9,Aqua,1,1,3).rectTransform;
            for(int i=1;i<10;i++) ui.Fill(h.drive,15+20*i,87,3,9,Night,1,0,3);

            h.dot=ui.Group(layer,c-5,ui.H*.5f-5,10,10,"Nişan");
            ui.Fill(h.dot,0,0,10,10,Night,.5f,5);
            ui.Fill(h.dot,2,2,6,6,White,.97f,3);
            h.promptPanel=ui.Group(layer,c-202,b-101,404,54,"Etkileşim");
            ui.Fill(h.promptPanel,0,0,404,54,Night,.96f,8);
            ui.Fill(h.promptPanel,10,9,43,36,Gold,1,5);
            h.key=ui.Txt(h.promptPanel,"",12,9,39,36,21,Ink,TypeFace.Bold,TextAnchor.MiddleCenter);
            h.action=ui.Txt(h.promptPanel,"",67,0,324,54,19,White,TypeFace.Bold);
            h.extra=ui.Group(layer,c-186,b-39,372,39,"Diğer eylemler");
            ui.Fill(h.extra,0,0,372,39,Night,.87f,7);
            h.nearby=ui.Txt(h.extra,"",9,0,354,39,16,White,TypeFace.Bold,TextAnchor.MiddleCenter);
            UpdateHud();
        }

        string HudObjective()
        {
            if(route>=0) return "Turkuaz rotayı takip et.\nHedefi değiştirmek için M tuşuna bas.";
            if(action==ActionPoint.Race) return Game.cars.Count==0?"Yarış için önce bir araç al.":Game.cars.Count==1?
                "Antrenmanda aracın güvende.\nRuhsat yarışı için iki araç gerekli.":"Ruhsat yarışında kaybedersen\naracın rakibine geçer.";
            if(action==ActionPoint.Wash) return "Yıkama öncesi fiyatı ve kir\noranını kontrol edebilirsin.";
            if(action==ActionPoint.Service) return "Onarım, performans ve kaplama\nseçeneklerini incele.";
            if((TownMap.Centre(TownMap.Market)-Position).sqrMagnitude<400 && Game.MarketOpen && !Driving)
                return "Satıcıya yaklaş veya E ile\ntüm pazar ilanlarına göz at.";
            if(Driving) return "M ile bir hedef seç.\nF ile araçtan in.";
            if(Game.cars.Count==0) return Game.purchased==0?"İlk aracını al   •   Ofise gir ve\nbilgisayarı E ile aç.":"Yeni stok için ofise uğra.\nHesaplar bölümünde iş alabilirsin.";
            if(Game.sold==0 && Game.Customers>0) return "Sıranın başındaki müşteriye\nyaklaş ve E ile konuş.";
            if(Game.published==0)
            {
                foreach(var car in Game.cars)
                    if(car.photo>0) return "Fotoğrafın hazır. Ofisteki\nbilgisayardan ilan yayınla.";
                return "Aracın yanında P ile fotoğraf çek.\nF ile sürüşe çıkabilirsin.";
            }
            if(Game.sold==0 && Game.Customers==0 && Game.ShowroomOpen && Game.cars.Exists(car=>car.listed))
                return "İlanın yayında. Alıcılar gelene\nkadar şehri keşfet.";
            if(Game.MarketOpen && Game.cars.Count<Game.Capacity) return "Oto pazarı bugün açık.\nM ile pazara rota çiz.";
            if(Game.activeShop<2 && Game.cash>=Property.All[Game.activeShop+1].price)
                return "Daha büyük bir galeriye taşınmak\niçin M ile haritayı aç.";
            if(Game.Customers>0) return "Galeride müşteriler bekliyor.\nE ile sıradaki müşteriyle konuş.";
            if(!Game.ShowroomOpen) return "Galeri 08.00’de açılıyor.\nOfisten yeni güne geçebilirsin.";
            return "Stokunu TAB ile kontrol et.\nYeni araçlar için ofise uğra.";
        }

        void UpdateHud()
        {
            var h=hud;
            if(h.dayNo!=Game.day)
            {
                h.dayNo=Game.day;
                HudText(h.caption,Game.day+". gün",16);
                HudText(h.day,Game.Weekday,19);
            }
            if(h.minute!=Game.minutes)
            {
                h.minute=Game.minutes;
                HudText(h.clock,Game.Clock,29);
            }
            if(h.cash!=Game.cash)
            {
                h.cash=Game.cash;
                HudText(h.money,Business.Money(Game.cash),31);
            }
            if(h.rep!=Game.reputation)
            {
                h.rep=Game.reputation;
                HudText(h.stars,Game.reputation.ToString(),22);
            }
            VisibleHud(h.walk,!Driving);
            VisibleHud(h.dot,!Driving);
            VisibleHud(h.drive,Driving);
            if(Driving)
            {
                int kmh=Mathf.RoundToInt(Mathf.Abs(speed)*3.6f);
                h.gear.text=speed<-.12f?"R":"D";
                if(kmh!=h.velocity)
                {
                    h.velocity=kmh;
                    HudText(h.kmh,kmh.ToString(),64);
                    h.bar.sizeDelta=new Vector2(201*Mathf.Clamp01(kmh/(float)driving.car.TopSpeed),9);
                }
            }
            VisibleHud(h.promptPanel,race==null && !string.IsNullOrEmpty(prompt));
            VisibleHud(h.extra,race==null && !string.IsNullOrEmpty(nearbyKeys));
            if(!string.IsNullOrEmpty(prompt))
            {
                HudText(h.key,promptKey,21);
                HudText(h.action,prompt,19);
            }
            if(!string.IsNullOrEmpty(nearbyKeys)) HudText(h.nearby,nearbyKeys,16);

            var pos=Position;
            h.map.Show(pos,MapHeading,route,Game.activeShop,Game.ownedSites,Game.MarketOpen,
                       race==null?null:Circuit.Gates,CurrentGate,false);
            bool racing=race!=null && CurrentGate<Circuit.Gates.Length;
            VisibleHud(h.bearing,racing||route>=0);
            if(racing || route>=0)
            {
                var delta=(racing?Circuit.Gates[CurrentGate]:TownMap.TravelPoint(route))-pos;
                delta.y=0;
                int metres=Mathf.RoundToInt(delta.magnitude);
                if(h.distance!=metres)
                {
                    h.distance=metres;
                    HudText(h.metres,metres+" m",18);
                }
                HudText(h.destination,racing?(CurrentGate==Circuit.Gates.Length-1?"Finiş":"Sonraki kapı"):MapName(route),18);
                float aim=Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg;
                h.arrow.localRotation=Quaternion.Euler(0,0,90+View.transform.eulerAngles.y-aim);
            }
            if(race==null)
            {
                if(h.objective) h.objective.text=HudObjective();
                return;
            }
            if(!racing || !h.rank) return;
            VisibleHud(h.countPanel,countdown>0 || race.elapsed<.65f);
            h.count.text=countdown>2?"3":countdown>1?"2":countdown>0?"1":"GAZ!";
            bool ahead=race.gate>race.rivalGate ||
                (race.gate==race.rivalGate && (pos-Circuit.Gates[race.gate]).sqrMagnitude<=
                                             (race.opponent-Circuit.Gates[race.gate]).sqrMagnitude);
            h.rank.text=ahead?"1 / 2":"2 / 2";
            if(h.lastGate!=race.gate)
            {
                h.lastGate=race.gate;
                h.gates.text="Kapı   "+(race.gate+1)+" / "+Circuit.Gates.Length+
                             (Game.wager?"     •     Araç ödüllü":"     •     Antrenman");
            }
            int tenth=(int)(race.elapsed*10);
            if(tenth!=h.tenth)
            {
                h.tenth=tenth;
                h.time.text=(tenth/600).ToString("00")+":"+(tenth/10%60).ToString("00")+","+(tenth%10);
            }
        }

        static Symbol PlaceSymbol(int index) => index<3?Symbol.Garage:index<5?Symbol.House:
            index==TownMap.Market?Symbol.Store:index==TownMap.Wash?Symbol.Drop:
            index==TownMap.Service?Symbol.Tool:Symbol.Flag;

        static string MapName(int i) => i==TownMap.Wash?"Köpük":i==TownMap.Service?"Piston":TownMap.Places[i];

        void AtlasKey(RectTransform chart,MapGraphic map)
        {
            float span=map.Project(Vector3.right*50).x-map.Project(Vector3.zero).x;
            ui.Fill(chart,13,15,span,2,White);
            for(int i=0;i<3;i++) ui.Fill(chart,13+span*i*.5f,10,2,7,White);
            ui.Txt(chart,"50 m",80,0,53,25,15,White,TypeFace.Bold);
            ui.Txt(chart,"K",514,0,20,25,16,White,TypeFace.Bold,TextAnchor.MiddleCenter);
            var north=ui.Icon(chart,Symbol.Arrow,538,23,20,Aqua).rectTransform;
            north.localRotation=Quaternion.Euler(0,0,90);
            ui.Txt(chart,"K Ö R F E Z",233,535,104,27,16,"C0EAF6",TypeFace.Bold,TextAnchor.MiddleCenter);
        }

        void AtlasPin(RectTransform chart, Vector2 point, Vector2 playerPoint, int index,
                      string accent, System.Action select)
        {
            // Face labels outwards so the two pairs in the centre have separate space.
            bool left=TownMap.Centre(index).x<0 || index==0;
            bool chosen=index==site;
            float d=chosen?40:34;
            string title=MapName(index);
            float width=Mathf.Min(116,19+title.Length*7.8f);
            var mark=point;
            float along=(left?-1:1)*(playerPoint.x-point.x);
            if(along>-38 && along<width+38 && Mathf.Abs(playerPoint.y-point.y)<38)
            {
                // Adjacent lots are 68 pixels apart. Keep a lifted pin clear of both neighbours.
                d=27;
                float offset=playerPoint.y>=point.y?-33:33;
                mark.y+=offset;
                if(Mathf.Abs(along)>=17)
                {
                    ui.Fill(chart,point.x-1,Mathf.Min(mark.y,point.y),2,33,accent);
                    ui.Fill(chart,point.x-3,point.y-3,6,6,accent,1,3);
                }
            }
            float x=left?mark.x-d*.5f-width:mark.x+d*.5f;
            var label=ui.Fill(chart,x,mark.y-13,width,26,Night,.97f,3);
            ui.Click(label,select,title);
            ui.Txt(chart,title,x+5,mark.y-13,width-10,26,16,chosen?Gold:White,TypeFace.Bold,TextAnchor.MiddleCenter);
            ui.Fill(chart,mark.x-d*.5f-2,mark.y-d*.5f-2,d+4,d+4,Night,1,5);
            ui.Mini(chart,PlaceSymbol(index),mark.x-d*.5f,mark.y-d*.5f,d,select,
                    chosen?Gold:Graphite,chosen?Ink:accent);
        }

        string PlaceInfo(int index)
        {
            if(index<5)
            {
                var property=Property.All[index];
                return property.area+"   •   "+property.size+" m²"+
                    (property.Home?"":"   •   "+property.slots+" araç")+
                    (Game.Owns(index)?"":"   •   "+Business.Money(property.price));
            }
            switch(index)
            {
                case TownMap.Market: return Game.MarketOpen?"Pazar açık. Satıcılarla yüz yüze pazarlık yap.":"Pazar yalnızca cumartesi günleri kuruluyor.";
                case TownMap.Wash: return "Aracını yıkat ve fotoğraf çekimine hazırla.";
                case TownMap.Service: return "Onarım, performans kiti ve kaplama hizmetleri.";
                default: return "Antrenmana çık veya aracını ortaya koyarak yarış.";
            }
        }

        void MapPage(RectTransform content)
        {
            ui.Fill(layer,0,0,ui.W,ui.H,Night,.82f).transform.SetAsFirstSibling();
            var shell=ui.Fill(content,97,32,1246,746,Ink,.99f,15).rectTransform;
            ui.Brand(shell,27,25,31);
            ui.Heading(shell,"Kıyıkent",76,11,211,44);
            ui.Txt(shell,"ŞEHİR HARİTASI",285,21,220,39,16,Aqua,TypeFace.Bold);
            ui.Txt(shell,Game.Weekday+"    "+Game.Clock,815,20,332,40,19,White,TypeFace.Bold,TextAnchor.MiddleRight);
            ui.Mini(shell,Symbol.Close,1172,18,44,()=>Show(Page.Walk));
            ui.Rule(shell,28,76,1190);

            var chart=ui.Group(shell,28,97,570,570,"Şehir haritası");
            var map=chart.gameObject.AddComponent<MapGraphic>();
            map.Show(Position,MapHeading,site,Game.activeShop,Game.ownedSites,Game.MarketOpen,null,-1,true);
            var playerPoint=map.Project(Position);
            AtlasKey(chart,map);
            var list=ui.Group(shell,627,97,591,620,"Konumlar");
            ui.Txt(list,"KONUMLAR",15,0,240,24,15,Muted,TypeFace.Bold);
            ui.Txt(list,"KUŞ UÇUŞU",400,0,170,24,15,Muted,TypeFace.Bold,TextAnchor.MiddleRight);
            for(int i=0;i<TownMap.Places.Length;i++)
            {
                int index=i;
                bool selectedSite=i==site;
                var point=map.Project(TownMap.Centre(i));
                var symbol=PlaceSymbol(i);
                string accent=selectedSite?Gold:Game.Owns(i)?Aqua:i==TownMap.Race?Palette.Sun:White;
                string name=MapName(i);
                void SelectSite()
                {
                    if(site==index) return;
                    site=index;
                    Draw();
                }
                AtlasPin(chart,point,playerPoint,i,accent,SelectSite);
                var delta=TownMap.TravelPoint(i)-Position;
                delta.y=0;
                int meters=Mathf.RoundToInt(delta.magnitude);
                float y=32+i*48;
                var row=ui.Fill(list,0,y,591,44,selectedSite?Glass:Night,selectedSite?1:.88f,6);
                ui.Click(row,SelectSite,name);
                if(selectedSite) ui.Fill(list,0,y+6,4,32,Gold,1,2);
                ui.Icon(list,symbol,16,y+10,24,accent);
                ui.Txt(list,name,55,y,230,44,19,White,TypeFace.Bold);
                string status=i==Game.activeShop?"Aktif galeri":Game.Owns(i)?"Mülküm":
                    i==TownMap.Market?(Game.MarketOpen?"Açık":"Cumartesi"):i<5?"Satılık":
                    i==TownMap.Wash?"Oto yıkama":i==TownMap.Service?"Servis ve modifiye":"Yarış";
                ui.Txt(list,status,286,y,138,44,16,Game.Owns(i)||i==TownMap.Market&&Game.MarketOpen?Aqua:Muted);
                if(i==route) ui.Icon(list,Symbol.Pin,442,y+12,20,Aqua);
                ui.Txt(list,meters+" m",472,y,99,44,18,selectedSite?Gold:Muted,TypeFace.Bold,TextAnchor.MiddleRight);
            }
            ui.Rule(list,0,477,591);
            ui.Heading(list,MapName(site),0,486,364,32);
            if(site==Game.activeShop && !Driving)
                ui.Btn(list,"Ofise git",400,487,191,38,TravelToOffice,Graphite,White,Symbol.Monitor,17);
            else if(site<5) ui.Btn(list,"Mülkü incele",400,487,191,38,()=>PreviewProperty(site,Page.Map),Graphite,White,Symbol.House,17);
            ui.Txt(list,PlaceInfo(site),0,529,591,32,18,Muted);

            void SetRoute()
            {
                route=site;
                Show(Page.Walk);
            }
            ui.Btn(list,"Rota çiz",0,572,257,51,SetRoute,Aqua,Ink,Symbol.Pin);
            ui.Btn(list,"Hızlı seyahat",269,572,322,51,()=>Travel(site),Graphite,White,Symbol.Bolt);
            ui.Icon(shell,Symbol.Pin,28,687,22,Aqua);
            ui.Txt(shell,route>=0?"GPS   •   "+MapName(route):"Önizleme   •   "+MapName(site),58,675,317,46,17,White,TypeFace.Bold);
            if(route>=0) ui.Btn(shell,"Rotayı sil",396,678,202,42,()=>{route=-1;Show(Page.Walk);},Graphite,White,Symbol.Close,17);
            else
            {
                ui.Key(shell,"M",486,685,31,27);
                ui.Txt(shell,"Kapat",527,677,71,44,17,White,TypeFace.Bold);
            }
        }
    }
}
