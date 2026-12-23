using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Business;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        bool estateInterior;

        void PreviewProperty(int index,Page returnTo)
        {
            if(index<0||index>=Property.All.Length||race!=null) return;
            site=index;
            parentPage=returnTo;
            estateInterior=false;
            Show(Page.Properties);
        }

        void InitDecor()
        {
            var current=Game.styles[Game.activeShop];
            styleWall=current.wall;
            styleFloor=current.floor;
            stylePattern=current.pattern;
            estateInterior=true;
        }

        void EstateView(int index)
        {
            var origin=TownMap.Centre(index);
            bool home=Property.All[index].Home;
            bool inside=estateInterior&&!home;
            float aspect=Mathf.Max(.6f,View.aspect);
            // Preserve the horizontal framing on narrower displays.
            float halfWidth=inside?1.02f:home?.94f:.99f;
            View.fieldOfView=2*Mathf.Atan(halfWidth/Mathf.Min(aspect,1.78f))*Mathf.Rad2Deg;
            if(inside)
            {
                View.transform.position=origin+new Vector3(5.3f+index,2.45f,5.85f);
                View.transform.LookAt(origin+new Vector3(-1.65f,1.33f,10.2f));
            }
            else
            {
                View.transform.position=origin+(home?new Vector3(-9,9,-28):new Vector3(-7,8+index*1.4f,-23-index*2.8f));
                View.transform.LookAt(origin+new Vector3(0,home?3.1f:2.2f+index*.72f,home?1:2));
            }
            // Offset the centre of interest to the left of the inspector.
            float shift=halfWidth*450/1440;
            View.transform.rotation*=Quaternion.Euler(0,Mathf.Atan(shift)*Mathf.Rad2Deg,0);
        }

        RectTransform EstatePanel(RectTransform content,int index,string category)
        {
            EstateView(index);
            var p=ui.Group(content,984,64,424,682,"Mülk");
            ui.Fill(p,0,0,424,682,Night,.97f,14);
            ui.Brand(p,26,26,22);
            ui.Txt(p,category,62,17,264,40,16,Aqua,TypeFace.Bold);
            ui.Mini(p,Symbol.Close,355,18,46,Back);
            ui.Heading(p,Property.All[index].name,24,65,376,38);
            ui.Rule(p,24,127,376);
            if(!Property.All[index].Home)
            {
                ui.Btn(content,estateInterior?"Dış cepheyi gör":"Ofisi gör",36,700,232,54,()=>{
                    estateInterior=!estateInterior;
                    Draw();
                },Night,White,estateInterior?Symbol.Store:Symbol.Monitor);
            }
            return p;
        }

        void EstateLine(RectTransform p,float y,string label,string value,string color=White)
        {
            ui.Txt(p,label,24,y,150,44,18,Muted);
            ui.Txt(p,value,176,y,224,44,21,color,TypeFace.Bold,TextAnchor.MiddleRight);
        }

        void PropertyPage(RectTransform content)
        {
            var item=Property.All[site];
            bool owned=Game.Owns(site),active=site==Game.activeShop;
            var p=EstatePanel(content,site,active?"AKTİF GALERİ":owned?"MÜLKÜM":item.Home?"SATILIK KONUT":"SATILIK GALERİ");
            EstateLine(p,143,"Semt",item.area);
            EstateLine(p,191,"Alan",item.size+" m²");
            if(item.Home) EstateLine(p,239,"Konut",site==3?"2 katlı • Havuzlu":"3 katlı • Havuzlu");
            else EstateLine(p,239,"Kapasite",item.slots+" araç",Aqua);
            EstateLine(p,287,"Satış fiyatı",owned?"Sana ait":Money(item.price),owned?Aqua:Warm);
            EstateLine(p,335,"Bakiye",Money(Game.cash));
            ui.Rule(p,24,390,376);
            string info=item.Home?(owned?"Dinlenince yarın saat 09.00’da burada uyanırsın.":"Bu evde dinlenip ertesi sabaha geçebilirsin. Galerin aynı yerde kalır."):
                active?"Bu galeri şu anda açık. Stokta "+Game.cars.Count+" araç var.":
                "Stoktaki "+Game.cars.Count+" araç buraya taşınır. Önceki galerin sana ait kalır.";
            string block=Driving?"İşlem yapmak için önce araçtan in.":
                !item.Home&&Game.cars.Count>item.slots?"Taşınmak için önce "+(Game.cars.Count-item.slots)+" araç sat.":
                !owned&&Game.cash<item.price?"Eksik bakiye   •   "+Money(item.price-Game.cash):null;
            ui.Txt(p,info,24,402,376,88,19,White,TypeFace.Body,TextAnchor.MiddleLeft,true);
            ui.Txt(p,block??(owned?"":"Satın alma sonrası   •   "+Money(Game.cash-item.price)),24,494,376,40,17,block==null?Aqua:Warm,TypeFace.Bold);
            string label=active?"Aktif galerin":!owned?(item.Home?"Satın al":"Satın al ve taşın")+"   •   "+Money(item.price):
                item.Home?"Yarına kadar dinlen":"Buraya taşın   •   Ücretsiz";
            bool enabled=block==null&&!active;
            ui.Btn(p,label,24,544,376,58,enabled?UseEstate:null,enabled?Aqua:Graphite,Ink,item.Home&&owned?Symbol.Moon:Symbol.Key);
            ui.Mini(p,Symbol.Back,24,614,46,()=>StepEstate(-1));
            ui.Txt(p,"Mülk   "+(site+1)+" / "+Property.All.Length,77,614,270,46,18,Muted,TypeFace.Bold,TextAnchor.MiddleCenter);
            ui.Mini(p,Symbol.Arrow,354,614,46,()=>StepEstate(1));
        }

        void StepEstate(int step)
        {
            int count=Property.All.Length;
            PreviewProperty((site+count+step)%count,parentPage);
        }

        void UseEstate()
        {
            if(Driving||race!=null) return;
            int previous=Game.activeShop;
            bool sleep=Property.All[site].Home&&Game.Owns(site);
            string message;
            if(sleep)
            {
                Advance(1440-Game.minutes+9*60);
                message="Günaydın!   •   "+Game.Weekday+"   "+Game.Clock;
            }
            else
            {
                if(!Game.Acquire(site))
                {
                    sound.Play("deny");
                    Notify(Game.message,true);
                    return;
                }
                message=Game.message;
                if(previous!=Game.activeShop) Sites.Build(previous,Game);
                Sites.Build(site,Game);
                if(previous!=Game.activeShop) RefreshStock(true);
                else Physics.SyncTransforms();
                sound.Play("sale");
            }
            Travel(site);
            if(Save()) Notify(message);
        }

        void DesignPage(RectTransform content)
        {
            var p=EstatePanel(content,Game.activeShop,"GALERİ TASARIMI");
            void Swatches(int y,string label,string[] colors,int current,bool wall)
            {
                ui.Txt(p,label,24,y,376,34,20,White,TypeFace.Bold);
                for(int i=0;i<colors.Length;i++)
                {
                    int swatch=i;
                    float x=24+i*64;
                    ui.Fill(p,x,y+43,54,54,i==current?Aqua:Graphite,1,8);
                    ui.Click(ui.Fill(p,x+4,y+47,46,46,colors[i],1,5),()=>{
                        if(wall) styleWall=swatch;
                        else styleFloor=swatch;
                        PreviewDecor();
                    },label+" "+(i+1));
                    if(i==current)
                    {
                        ui.Fill(p,x+14,y+57,26,26,Night,.91f,13);
                        ui.Icon(p,Symbol.Check,x+18,y+61,18,Aqua);
                    }
                }
            }
            Swatches(144,"Duvar rengi",Walls,styleWall,true);
            Swatches(258,"Zemin rengi",Floors,styleFloor,false);
            ui.Txt(p,"Zemin deseni",24,372,376,34,20,White,TypeFace.Bold);
            string[] patterns={"Kare","Dama","Baklava"};
            for(int i=0;i<patterns.Length;i++)
            {
                int id=i;
                bool chosen=i==stylePattern;
                ui.Btn(p,patterns[i],24+128*i,416,120,48,()=>{stylePattern=id;PreviewDecor();},chosen?Aqua:Graphite,chosen?Ink:White,null,17);
            }
            ui.Rule(p,24,490,376);
            EstateLine(p,499,"Bakiye",Money(Game.cash),Warm);
            var old=Game.styles[Game.activeShop];
            bool changed=old.wall!=styleWall||old.floor!=styleFloor||old.pattern!=stylePattern;
            bool enabled=changed&&Game.cash>=6000&&!Driving;
            string caption=!changed?"Mevcut tasarım":Driving?"Önce araçtan in":Game.cash<6000?"Bakiye yetersiz":"Uygula   •   "+Money(6000);
            ui.Btn(p,caption,24,556,376,56,enabled?ApplyDecor:null,enabled?Aqua:Graphite,Ink);
            ui.Btn(p,"Vazgeç",24,622,376,42,Back,Graphite,White,null,17);
        }

        void PreviewDecor()
        {
            Sites.Build(Game.activeShop,Game,new Decor(styleWall,styleFloor,stylePattern));
            Draw();
        }

        void ApplyDecor()
        {
            if(Driving||race!=null) return;
            if(!Game.Decorate(styleWall,styleFloor,stylePattern))
            {
                sound.Play("deny");
                Notify(Game.message,true);
                return;
            }
            sound.Play("sale");
            Back();
            if(Save()) Notify(Game.message);
        }
    }
}
