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
            ui.Fill(layer,0,0,ui.W,ui.H,"041020",.72f).transform.SetAsFirstSibling();
            var p=ui.Group(content,(1440-width)/2,(810-height)/2,width,height,title);
            ui.Fill(p,0,0,width,height,Night,1,17);
            ui.Brand(p,32,26,36);
            ui.Txt(p,category,90,12,width-186,25,15,Aqua,Bold);
            ui.Txt(p,title,89,31,width-185,47,35,White,Tall);
            ui.Mini(p,Symbol.Close,width-74,22,44,Back);
            ui.Rule(p,32,89,width-64);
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
        void Title(RectTransform p)
        {
            float edge=(ui.W-1440)/2;
            ui.Fill(layer,0,0,edge,ui.H,Night).transform.SetAsFirstSibling();
            ui.Fade(layer,edge,0,885,ui.H,Night,1,Night,0).transform.SetAsFirstSibling();
            ui.Fade(layer,0,ui.H-216,ui.W,216,Night,0,Night,.9f,true).transform.SetAsFirstSibling();
            ui.Brand(p,82,70,29);
            ui.Txt(p,"K I Y I K E N T    /    T Ü R K İ Y E",134,69,356,30,16,White,Bold);
            ui.Txt(p,"KIYI",70,87,495,217,204,White,Sport);
            ui.Txt(p,"OTO GALERİ",86,277,430,82,71,Aqua,Sport);
            float y=410;
            void Item(string label,Symbol symbol,Action action)
            {
                bool first=y==410;
                ui.Btn(p,label,86,y,313,first?60:50,action,first?Aqua:Ink,first?Night:White,symbol,first?24:20);
                y+=first?73:61;
            }
            if(hasSave) Item("Devam et",Symbol.Play,()=>Begin(true));
            Item("Yeni oyun",hasSave?Symbol.Plus:Symbol.Play,NewGame);
            Item("Nasıl oynanır?",Symbol.Doc,()=>HelpOrSettings(Page.Help));
            Item("Ayarlar",Symbol.Gear,()=>HelpOrSettings(Page.Settings));
            Item("Çıkış",Symbol.Close,Quit);
            if(hasSave)
                ui.Txt(p,pending.day+". gün   /   "+pending.Weekday+" "+pending.Clock+"   /   "+Business.Money(pending.cash),87,730,485,38,18,White,Bold);
            ui.Txt(p,"KIYI   /   02",1140,730,206,38,17,White,Bold,MiddleRight);
            ui.Brand(p,1364,737,22);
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
            var p=Modal(content,"Oyun duraklatıldı",Game.Weekday+"   /   "+Game.Clock,520,452);
            ui.Btn(p,"Devam et",32,111,456,52,Back,Aqua,Night,Symbol.Play);
            ui.Btn(p,"Nasıl oynanır?",32,175,456,52,()=>HelpOrSettings(Page.Help),Graphite,White,Symbol.Doc);
            ui.Btn(p,"Ayarlar",32,239,456,52,()=>HelpOrSettings(Page.Settings),Graphite,White,Symbol.Gear);
            if(race!=null)
                ui.Btn(p,"Yarıştan çekil",32,331,456,56,()=>Show(Page.LeaveRace),Palette.Sun,Night,Symbol.Flag);
            else
            {
                ui.Btn(p,"Oyunu kaydet",32,303,456,52,()=>{if(Save())Notify("Oyun kaydedildi.");},Graphite,White,Symbol.Check);
                ui.Btn(p,"Kaydet ve ana menüye dön",32,367,456,52,ToTitle,Graphite,White,Symbol.Back);
            }
        }

        void Settings(RectTransform content)
        {
            var p=Modal(content,"Ayarlar","SES   /   KONTROL   /   GÖRÜNTÜ",750,480);
            void Row(int i,string label,string value,int n,int max,Action<int> change)
            {
                float y=115+82*i;
                void UpdateValue(int v){change(v);ApplySettings();Draw();}
                ui.Txt(p,label,32,y,250,52,22,White,Bold);
                ui.Mini(p,Symbol.Minus,325,y,48,n>0?()=>UpdateValue(n-1):null);
                ui.Txt(p,value,383,y,277,48,23,Aqua,Bold,MiddleCenter);
                ui.Mini(p,Symbol.Plus,670,y,48,n<max?()=>UpdateValue(n+1):null);
                ui.Fill(p,384,y+50,274,4,Graphite);
                if(n>0) ui.Fill(p,384,y+50,274f*n/max,4,Aqua);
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
                ui.Key(p,key,32,y,112,33);
                ui.Txt(p,label,162,y,344,33,19,White,Bold);
            }
            Row(0,"W A S D","Yürü veya aracı sür");
            Row(1,"Fare","Etrafa bak");
            Row(2,"Shift","Koş");
            Row(3,"E","Konuş veya etkileşime geç");
            Row(4,"F","Araca bin veya araçtan in");
            Row(5,"Boşluk","El freni");
            Row(6,"P","Fotoğraf modunu aç");
            Row(7,"Sol tık","Fotoğraf çek");
            Row(8,"Tab","Stoktaki araçları incele");
            Row(9,"M","Harita ve hızlı seyahat");
            Row(10,"B  /  L  /  C","Korna, farlar ve kamera");
            Row(11,"R","Geri dön veya aracı kurtar");
            Row(12,"H  /  Esc","Rehber veya geri dön");
            void Tip(int i,string title,string body)
            {
                int y=110+i*142;
                ui.Fill(p,506,y,646,130,Ink,1,10);
                ui.Txt(p,"0"+(i+1),526,y+10,56,47,33,Aqua,Tall);
                ui.Txt(p,title,586,y+10,546,47,27,White,Tall);
                ui.Txt(p,body,586,y+53,536,66,19,Muted,Body,UpperLeft,true);
            }
            Tip(0,"İlk aracın","Ofise gir. Bilgisayarda bireysel ilanları aç, ekspertizi incele ve bütçene uygun ilk aracını satın al.");
            Tip(1,"İlan hazırla","Aracın yanında P tuşuna bas. Fare tekerleğiyle yakınlaş ve çekim yap. Ofis bilgisayarında Stok bölümünden ilanı yayımla.");
            Tip(2,"İlk satışın","Alıcıların gelmesi biraz sürer. Sıranın başındaki kişiyle pazarlık et. Ertesi gün ofise satıcı da gelir. Cumartesi pazarı gez.");
            Tip(3,"Şehri keşfet","Haritada servis, yıkama, evler ve yarışlar seni bekliyor. Ruhsat yarışını kaybedersen veya yarıda bırakırsan aracın rakibe geçer.");
        }
    }
}
