using System;
using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.TypeFace;
using static UnityEngine.TextAnchor;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        RectTransform Modal(RectTransform content,string title,string category,float width=1184,float height=704)
        {
            bool workstation=atComputer && ScreenMode is Page.Office or Page.Stock or Page.Ledger or Page.Day or Page.Shop or Page.Buy or Page.Car or Page.Report;
            if(workstation)
            {
                ui.Fill(layer,0,0,ui.W,ui.H,"051525").transform.SetAsFirstSibling();
                ui.Photo(content,Resources.Load<Texture2D>("Sahil"),0,0,1440,810);
                ui.Fill(content,0,0,1440,810,"071929",.38f);
            }
            else ui.Fill(layer,0,0,ui.W,ui.H,"041020",.72f).transform.SetAsFirstSibling();
            var p=ui.Group(content,(1440-width)/2,(810-height)/2,width,height,title);
            ui.Fill(p,7,10,width,height,"040D16",.4f);
            ui.Fill(p,0,0,width,height,"102435");
            ui.Fill(p,0,0,width,88,"0A1C2B");
            ui.Fill(p,0,0,7,88,Palette.Sun);
            ui.Txt(p,category,32,11,width-124,24,15,"FFB18A",Bold);
            ui.Txt(p,title,31,29,width-123,51,39,White,Tall);
            if(AtDesk)
            {
                float left=width-(ScreenMode is Page.Office or Page.Stock or Page.Shop or Page.Ledger or Page.Day?451:262);
                var exit=ui.Fill(p,left-7,22,184,44,Graphite,1,4);
                ui.Click(exit,LeaveDesk,"Masadan kalk");
                ui.Key(p,"E",left,30);
                ui.Txt(p,"Masadan kalk",left+43,22,134,44,18,White,Bold);
            }
            ui.Mini(p,Symbol.Close,width-76,22,44,Back,Ink);
            ui.Rule(p,0,88,width);
            return p;
        }

        void NewGame()
        {
            if(!store.Exists) Begin(false);
            else { confirmFrom=ScreenMode; Show(Page.Reset); }
        }
        void HelpOrSettings(Page next)
        {
            helpReturn=ScreenMode;
            Show(next);
        }
        // The tilted sign and the moving selection share the angle of the showroom fascia.
        void MenuLine(RectTransform p,float y,string label,Action action,float width=372)
        {
            var face=ui.Fill(p,0,y,width,55,Night,0,0,10);
            var button=ui.Click(face,action,label);
            button.transition=UnityEngine.UI.Selectable.Transition.None;
            var marker=ui.Group(face.transform,0,0,width,55,"Vites");
            ui.Fill(marker,0,0,width,55,"FFCA56",1,0,10);
            ui.Fill(marker,width+6,0,7,55,Palette.Sun,1,0,10);
            ui.Fill(marker,width+18,0,3,55,Ivory,1,0,10);
            ui.Icon(marker,Symbol.Arrow,width-48,14,27,Night);
            var text=ui.Txt(face.transform,label,18,0,width-72,55,31,White,Tall);
            var line=face.gameObject.AddComponent<MenuLineFocus>();
            line.Bind(marker,text);
        }

        void Title(RectTransform p)
        {
            float edge=(ui.W-1440)/2;
            const string navy="071A2B";
            ui.Fill(layer,0,0,edge,ui.H,navy).transform.SetAsFirstSibling();
            ui.Fade(layer,edge,0,793,ui.H,navy,1,navy,0).transform.SetAsFirstSibling();
            ui.Fade(layer,edge,0,508,ui.H,navy,.9f,navy,0).transform.SetAsFirstSibling();
            ui.Fade(layer,0,ui.H-192,ui.W,192,navy,0,navy,.85f,true).transform.SetAsFirstSibling();
            var sign=ui.Group(p,76,49,400,238,"Tabela");
            sign.localRotation=Quaternion.Euler(0,0,3);
            ui.Txt(sign,"KIYI",4,6,386,182,185,"DA5632",Sport);
            ui.Txt(sign,"KIYI",0,0,386,182,185,"FFF2D5",Sport);
            ui.Fill(sign,13,177,274,52,"D34426",1,0,10);
            ui.Txt(sign,"OTO GALERİ",22,174,260,54,45,"FFF4DC",Sport,MiddleCenter);
            for(int i=0;i<3;i++)ui.Fill(sign,294+i*16,177,11,52,i==0?Palette.Sun:i==1?Gold:Aqua,1,0,10);
            var rail=ui.Group(p,83,335,405,325,"Ana menü");
            float y=0;
            void Item(string label,Action action)
            {
                MenuLine(rail,y,label,action,330);
                y+=61;
            }
            if(hasSave) Item("Devam et",()=>Begin(true));
            Item("Yeni oyun",NewGame);
            Item("Nasıl oynanır?",()=>HelpOrSettings(Page.Help));
            Item("Ayarlar",()=>HelpOrSettings(Page.Settings));
            Item("Çıkış",Quit);
            if(hasSave)
            {
                ui.Rule(p,86,685,373);
                ui.Txt(p,pending.day+". gün   ·   "+pending.Weekday+" "+pending.Clock,87,697,359,30,20,White,Bold);
                ui.Txt(p,Business.Money(pending.cash),86,724,373,43,32,Gold,Tall);
            }
        }

        void ConfirmNew(RectTransform content)
        {
            var p=Modal(content,"Yeni oyun başlatılsın mı?","KAYIT",650,307);
            ui.Txt(p,"Mevcut kaydın ve fotoğrafların arşive taşınacak. Devam et seçeneği bundan sonra yeni galerini açacak.",32,100,586,100,22,White,Body,MiddleLeft,true);
            ui.Btn(p,"Vazgeç",32,221,182,54,Back);
            ui.Btn(p,"Arşivle ve başla",228,221,390,54,()=>Begin(false),Aqua,Night,Symbol.Play);
        }
        void Pause(RectTransform content)
        {
            ui.Fade(layer,0,0,ui.W,ui.H,Night,1,Night,.28f).transform.SetAsFirstSibling();
            var p=ui.Group(content,89,150,495,520,"Mola");
            ui.Txt(p,Game.Weekday+"   "+Game.Clock,12,0,412,35,22,Gold,Bold);
            ui.Txt(p,"Mola",5,30,442,105,90,White,Sport);
            MenuLine(p,165,"Devam et",Back);
            MenuLine(p,226,"Nasıl oynanır?",()=>HelpOrSettings(Page.Help));
            MenuLine(p,287,"Ayarlar",()=>HelpOrSettings(Page.Settings));
            if(race!=null) MenuLine(p,370,"Yarıştan çekil",()=>Show(Page.LeaveRace));
            else
            {
                var shortcuts=ui.Group(content,851,315,470,274,"Hızlı erişim");
                ui.Txt(shortcuts,"Hızlı erişim",0,0,390,43,30,White,Tall);
                ui.Btn(shortcuts,"Şehir haritası",0,54,382,54,OpenMap,Graphite,White,Symbol.Pin);
                if(!Driving) ui.Btn(shortcuts,"Araçlarım",0,118,382,54,()=>OpenOffice(Page.Stock,true),Graphite,White,Symbol.Garage);
                else if(Mathf.Abs(speed)<=2.5f)
                    ui.Btn(shortcuts,"Araçtan in",0,118,382,54,()=>{Show(Page.Walk);ExitCar(false);},Graphite,White,Symbol.Key);
                if(action!=ActionPoint.None && (!Driving || Mathf.Abs(speed)<2))
                    ui.Btn(shortcuts,prompt,0,182,382,54,()=>{Show(Page.Walk);PickAction();Interact();},Aqua,Ink,null,17);
                MenuLine(p,348,"Oyunu kaydet",()=>{if(Save())Notify("Oyun kaydedildi.");});
                MenuLine(p,409,"Kaydet ve ana menüye dön",ToTitle);
            }
        }

        void Settings(RectTransform content)
        {
            var p=Modal(content,"Ayarlar","KIYI OTO GALERİ",750,480);
            void Row(int i,string label,string value,int n,int max,Action<int> change)
            {
                float y=115+82*i;
                void UpdateValue(int v){change(v);ApplySettings();Draw();}
                ui.Txt(p,label,32,y,250,52,22,White,Bold);
                ui.Mini(p,Symbol.Minus,325,y,48,n>0?()=>UpdateValue(n-1):null);
                ui.Txt(p,value,383,y,277,48,23,White,Bold,MiddleCenter);
                ui.Mini(p,Symbol.Plus,670,y,48,n<max?()=>UpdateValue(n+1):null);
                float tick=274f/max;
                for(int j=0;j<max;j++)ui.Fill(p,384+j*tick,y+50,tick-3,6,j<n?Gold:Graphite,1,0,1);
            }
            Row(0,"Müzik","%"+Mathf.RoundToInt(music*100),Mathf.RoundToInt(music*20),20,v=>music=v*.05f);
            Row(1,"Ses efektleri","%"+Mathf.RoundToInt(fx*100),Mathf.RoundToInt(fx*20),20,v=>fx=v*.05f);
            int aim=Mathf.Clamp(Mathf.RoundToInt(sensitivity*100)-2,0,28);
            Row(2,"Fare hassasiyeti",(aim+2).ToString(),aim,28,v=>sensitivity=(v+2)*.01f);
            Row(3,"Grafik kalitesi",new[]{"Düşük","Orta","Yüksek"}[quality],quality,2,v=>quality=v);
        }

        void Guide(RectTransform content)
        {
            var p=Modal(content,"Nasıl oynanır?","KIYIKENT   /   REHBER");
            void Row(int i,string key,string label)
            {
                int y=120+i*44;
                ui.Key(p,key,32,y,112,33,Graphite,Ivory);
                ui.Txt(p,label,162,y,344,33,19,White,Bold);
            }
            Row(0,"W A S D","Yürü veya aracı sür");
            Row(1,"Fare","Etrafa bak");
            Row(2,"Shift","Koş");
            Row(3,"E","Konuş veya etkileşime geç");
            Row(4,"F","Araca bin veya araçtan in");
            Row(5,"Boşluk","El freni");
            Row(6,"P","Fotoğraf modunu aç");
            Row(7,"Sol tık","Etkileşime geç veya fotoğraf çek");
            Row(8,"Tab","Stoktaki araçları incele");
            Row(9,"M","Harita ve hızlı seyahat");
            Row(10,"B  /  L  /  C","Korna, farlar ve kamera");
            Row(11,"R","Geri dön veya aracı kurtar");
            Row(12,"Esc / Sağ tık","Mola veya geri dön   •   H Rehber");
            void Tip(int i,string title,string body)
            {
                int y=110+i*142;
                if(i>0)ui.Rule(p,526,y-4,617);
                ui.Txt(p,"0"+(i+1),526,y+10,56,47,33,Gold,Sport);
                ui.Txt(p,title,586,y+10,546,47,27,White,Tall);
                ui.Txt(p,body,586,y+53,536,66,19,Muted,Body,UpperLeft,true);
            }
            Tip(0,"İlk aracın","E ile masaüstünü aç. Bireysel ilanlardan bir araç seç, raporuna bak ve teklifini rakamlarla yaz.");
            Tip(1,"İlan hazırla","Aracın yanında P tuşuna bas. Fare tekerleğiyle yakınlaş ve çekim yap. Ofis bilgisayarında Stok bölümünden ilanı yayımla.");
            Tip(2,"İlk satışın","Alıcıların gelmesi biraz sürer. Sıranın başındaki kişiyle pazarlık et. Ertesi gün ofise satıcı da gelir. Cumartesi pazarı gez.");
            Tip(3,"Şehri keşfet","Haritada servis, yıkama, evler ve yarışlar seni bekliyor. Ruhsat yarışını kaybedersen veya yarıda bırakırsan aracın rakibe geçer.");
        }
    }
}
