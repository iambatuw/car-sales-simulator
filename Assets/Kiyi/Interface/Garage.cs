using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Business;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        bool GarageSelection(RectTransform content, string title)
        {
            if(Game.cars.Count==0)
            {
                var panel=Modal(content,title,"ARAÇ SEÇİMİ",700,308);
                ui.Icon(panel,Symbol.Garage,36,116,64,Aqua);
                ui.Heading(panel,"Galerinde araç yok",122,106,530);
                ui.Txt(panel,"Bilgisayardaki ilanlardan veya oto pazarından araç al.",122,155,538,36,19,Muted);
                ui.Btn(panel,"Şehre dön",36,220,628,56,Back,Aqua,Ink);
                return false;
            }
            var current=Driving?driving.car:selected;
            selectedIndex=Game.cars.IndexOf(current);
            if(selectedIndex<0) selectedIndex=0;
            if(selected!=Game.cars[selectedIndex] || paint<0 || paint>=Catalog.Colors.Length)
            {
                selected=Game.cars[selectedIndex];
                paint=selected.color;
            }
            return true;
        }

        void GarageCycle(int step)
        {
            if(Driving||Game.cars.Count==0) return;
            selectedIndex=(selectedIndex+Game.cars.Count+step)%Game.cars.Count;
            selected=Game.cars[selectedIndex];
            paint=selected.color;
            Draw();
        }

        void GarageCar(RectTransform p,Car c,bool opponent,bool preview)
        {
            var accent=opponent?Warm:Aqua;
            ui.Fill(p,0,0,548,76,Graphite,.84f,9);
            ui.Fill(p,0,12,4,52,accent,1,2);
            string who=opponent?"RAKİP":Driving?"DİREKSİYONDA":"GALERİ  "+(selectedIndex+1)+" / "+Game.cars.Count;
            ui.Txt(p,who+"   •   "+c.Plate,20,6,395,24,15,accent,TypeFace.Bold);
            ui.Heading(p,c.Name,20,28,400,32);
            if(!opponent&&!Driving&&Game.cars.Count>1)
            {
                ui.Mini(p,Symbol.Back,430,14,48,()=>GarageCycle(-1),Ink);
                ui.Mini(p,Symbol.Arrow,488,14,48,()=>GarageCycle(1),Ink);
            }
            ui.Photo(p,preview?RenderCar(c,paint):Picture(c),0,82,548,282);
            if(preview)
            {
                ui.Fill(p,14,96,228,32,Night,.93f,6);
                ui.Txt(p,"ÖNİZLEME   •   "+Catalog.Paints[paint],25,96,206,32,16,Aqua,TypeFace.Bold);
            }
            ui.Fade(p,0,291,548,73,Night,0,Night,.96f,true);
            ui.Txt(p,c.year+"   •   "+c.Spec.engine,18,319,270,38,18,White,TypeFace.Bold);
            ui.Txt(p,Money(c.Value),292,319,238,38,20,accent,TypeFace.Bold,TextAnchor.MiddleRight);
        }

        void GarageMetric(RectTransform p,int i,string label,string value,string accent)
        {
            float x=18+131*i;
            ui.Txt(p,label,x,372,126,25,15,Muted,TypeFace.Bold);
            ui.Txt(p,value,x,395,126,36,24,accent,TypeFace.Bold);
        }

        void Workshop(RectTransform content)
        {
            bool wash=site==TownMap.Wash;
            var title=TownMap.Places[wash?TownMap.Wash:TownMap.Service];
            if(!GarageSelection(content,title)) return;
            var p=Modal(content,title,Driving?"ARAÇ BAKIMI":"VALE HİZMETİ");
            var left=ui.Group(p,32,108,548,566);
            var right=ui.Group(p,604,108,548,566);
            Car c=selected;
            GarageCar(left,c,false,!wash&&paint!=c.color);
            GarageMetric(left,0,"Motor","%"+c.motor,White);
            GarageMetric(left,1,"Kaporta","%"+c.body,White);
            GarageMetric(left,2,"Lastikler","%"+c.tires,White);
            GarageMetric(left,3,"Temizlik","%"+(100-c.dirt),Aqua);
            ui.Rule(left,0,446,548);
            ui.Txt(left,"Mevcut renk   •   "+Catalog.Paints[c.color],16,456,290,38,18,Muted);
            ui.Txt(left,"Kit   "+c.tune+" / 3    •    "+c.Horsepower+" BG",306,456,228,38,18,White,TypeFace.Bold,TextAnchor.MiddleRight);
            ui.Fill(left,0,506,548,60,Graphite,1,8);
            ui.Icon(left,Symbol.Coin,17,523,26,Warm);
            ui.Txt(left,"Bakiye",56,506,145,60,19,White,TypeFace.Bold);
            ui.Txt(left,Money(Game.cash),200,506,328,60,26,Warm,TypeFace.Bold,TextAnchor.MiddleRight);

            void ActionButton(Job job,string label,string done,int y)
            {
                int cost=Game.Quote(c,job);
                bool needed=cost>0&&(job!=Job.Paint||paint!=c.color);
                bool afford=cost<=Game.cash;
                string caption=!needed?done:(afford?label:"Bakiye yetersiz")+"   •   "+Money(cost);
                bool enabled=needed&&afford;
                ui.Btn(right,caption,18,y,512,50,enabled?()=>PayGarage(job):null,enabled?Aqua:Graphite,Ink);
            }
            if(wash)
            {
                ui.Fill(right,0,0,548,566,Graphite,.54f,10);
                ui.Icon(right,Symbol.Drop,222,54,104,Aqua);
                ui.Txt(right,"Dış yıkama",24,175,500,60,42,White,TypeFace.Tall,TextAnchor.MiddleCenter);
                ui.Txt(right,c.dirt==0?"Aracın tertemiz.":"Köpüklü yıkama tüm kiri giderir.",24,242,500,38,21,Muted,TypeFace.Body,TextAnchor.MiddleCenter);
                ui.Txt(right,"Temizlik",30,327,274,46,20,White,TypeFace.Bold);
                ui.Txt(right,"%"+(100-c.dirt),302,327,216,46,26,Aqua,TypeFace.Bold,TextAnchor.MiddleRight);
                ui.Fill(right,30,382,488,10,Night,1,5);
                if(c.dirt<100) ui.Fill(right,30,382,488*(1-c.dirt*.01f),10,Aqua,1,5);
                ui.Txt(right,Driving?"Yıkamadan sonra sürüşe dönersin.":"Vale seçtiğin aracı bulunduğu yerde yıkar.",18,442,512,44,18,Muted,TypeFace.Body,TextAnchor.MiddleCenter);
                ActionButton(Job.Wash,"Yıka","Yıkama gerekmiyor",496);
                return;
            }
            void ServiceBlock(int y,int h,string label,Symbol icon,string detail)
            {
                ui.Fill(right,0,y,548,h,Graphite,.52f,9);
                ui.Icon(right,icon,18,y+13,26,Aqua);
                ui.Txt(right,label,56,y+6,470,38,23,White,TypeFace.Bold);
                ui.Txt(right,detail,18,y+44,512,28,17,Muted);
            }
            ServiceBlock(0,144,"Tam onarım",Symbol.Tool,"Motor, kaporta ve lastikler %100 duruma gelir.");
            ActionButton(Job.Repair,"Onar","Onarım gerekmiyor",81);
            ServiceBlock(154,144,"Performans kiti",Symbol.Bolt,
                c.tune==3?"En yüksek aşamadasın.":"Aşama "+(c.tune+1)+"   •   "+((int)System.Math.Round(c.Spec.hp*(1+.09f*(c.tune+1))))+" BG   •   Ekspertiz geçersiz olur.");
            ActionButton(Job.Tune,"Kiti tak","En yüksek aşama",235);
            ServiceBlock(308,204,"Kaplama   •   "+Catalog.Paints[paint],Symbol.Shine,"Önizleme için bir renk seç. Kaplama yıkamayı içerir.");
            for(int i=0;i<Catalog.Colors.Length;i++)
            {
                int id=i;
                float x=20+52*i;
                ui.Fill(right,x-3,388,46,46,i==paint?Aqua:Denim,1,8);
                ui.Click(ui.Fill(right,x,391,40,40,Catalog.Colors[i],1,6),()=>{paint=id;Draw();},Catalog.Paints[i]);
            }
            ActionButton(Job.Paint,"Kaplamayı uygula","Farklı bir renk seç",448);
            ui.Txt(right,"Kit veya kaplama alınca ilan kapanır ve araç fotoğrafı silinir.",0,523,548,40,17,Warm,TypeFace.Body,TextAnchor.MiddleCenter);
        }

        void PayGarage(Job job)
        {
            if(!Game.Service(selected.id,job,paint))
            {
                sound.Play("deny");
                Notify(Game.message,true);
                return;
            }
            string receipt=Game.message;
            RefreshStock();
            sound.Play(job==Job.Wash?"wash":"sale");
            if(job==Job.Wash&&Driving)
            {
                effects.Wash(driving.Transform);
                Show(Page.Walk);
            }
            else Draw();
            if(Save()) Notify(receipt);
        }

        void RacePage(RectTransform content)
        {
            if(ScreenMode==Page.Result)
            {
                var panel=Modal(content,didWin?"Yarışı kazandın":"Yarışı kaybettin","LİMAN YARIŞI",760,386);
                ui.Icon(panel,Symbol.Flag,36,126,70,didWin?Aqua:Warm);
                ui.Txt(panel,lastResult,130,102,586,118,23,White,TypeFace.Bold,TextAnchor.MiddleLeft,true);
                ui.Rule(panel,36,234,688);
                ui.Txt(panel,Game.won+" galibiyet     •     "+Game.lost+" mağlubiyet     •     "+Game.reputation+" itibar",36,242,688,50,19,Muted,TypeFace.Bold,TextAnchor.MiddleCenter);
                ui.Btn(panel,settled?"Devam et":"Kaydı yeniden dene",36,302,688,54,Back,Aqua,Ink);
                return;
            }
            if(ScreenMode==Page.LeaveRace)
            {
                var panel=Modal(content,"Yarıştan çekilmek istiyor musun?","LİMAN YARIŞI",810,330);
                string loss=Game.wager?"Rakibin "+Game.Owned(Game.raceCar)?.Name+" aracını alacak.":"Aracın sende kalacak. Ödül alamayacaksın.";
                ui.Txt(panel,"Hükmen kaybedeceksin. "+loss,36,102,738,102,23,Warm,TypeFace.Bold,TextAnchor.MiddleLeft,true);
                ui.Btn(panel,"Yarışa dön",36,236,360,58,()=>Show(Page.Walk),Aqua,Ink);
                ui.Btn(panel,"Çekil ve kaybet",414,236,360,58,()=>FinishRace(false),Palette.Sun,Ink);
                return;
            }
            if(!GarageSelection(content,"Liman yarışı")) return;
            Car rival=Game.RivalFor(selected);
            if(ScreenMode==Page.Stake)
            {
                var panel=Modal(content,"Aracını ortaya koyuyor musun?","RUHSAT YARIŞI",830,488);
                ui.Txt(panel,"Kazanırsan   •   "+rival.Name+" senin olur.",36,108,758,48,25,Aqua,TypeFace.Bold);
                ui.Txt(panel,"Kaybedersen   •   "+selected.Name+" rakibine geçer.",36,164,758,48,25,Warm,TypeFace.Bold);
                ui.Txt(panel,selected.Plate+"    •    Araç değeri "+Money(selected.Value)+"    •    Giriş ücretsiz",36,216,758,36,18,White);
                ui.Rule(panel,36,268,758);
                ui.Txt(panel,"Çekilirsen veya yarışı bitirmeden çıkıp kaydı yeniden yüklersen hükmen kaybedersin. Aracını geri alamazsın.",36,276,758,100,21,Warm,TypeFace.Bold,TextAnchor.MiddleLeft,true);
                ui.Btn(panel,"Vazgeç",36,396,350,58,Back,Graphite);
                ui.Btn(panel,"Aracımı ortaya koy ve başla",402,396,392,58,()=>Launch(true),Palette.Sun,Ink);
                return;
            }
            var p=Modal(content,"Liman yarışı",Circuit.Gates.Length+" KAPI   •   TEK TUR");
            void Racer(Car c,bool other)
            {
                var side=ui.Group(p,other?604:32,104,548,434);
                GarageCar(side,c,other,false);
                GarageMetric(side,0,"Güç",c.Horsepower+" BG",White);
                GarageMetric(side,1,"0–100 km/sa",c.Sprint.ToString("0.0",Tr)+" sn",White);
                GarageMetric(side,2,"Son hız",c.TopSpeed+" km/sa",White);
                GarageMetric(side,3,"Kondisyon","%"+c.Condition,other?Warm:Aqua);
            }
            Racer(selected,false);
            Racer(rival,true);
            ui.Rule(p,32,544,1120);
            string locked=Game.cars.Count<2?"Son aracını riske atamazsın.":Game.cars.Count>=Game.Capacity?"Ödül için galeride bir yer aç.":Game.lastWagerWin==Game.day?"Bugün araç kazandın. Yarın tekrar gel.":null;
            string prize=Game.lastPrizeDay==Game.day?"Bugünkü ödülü aldın. Aracın güvende.":"İlk antrenman zaferin bugün "+Money(45000)+" • Aracın güvende.";
            ui.Txt(p,prize,32,554,548,42,18,Muted,TypeFace.Bold,TextAnchor.MiddleCenter);
            ui.Txt(p,locked??"Kazanan iki aracı da alır.",604,554,548,42,18,Warm,TypeFace.Bold,TextAnchor.MiddleCenter);
            ui.Btn(p,"Antrenmana başla",32,606,548,62,()=>Launch(false),Aqua,Ink,Symbol.Flag);
            ui.Btn(p,"Ruhsat yarışına gir",604,606,548,62,locked==null?()=>Show(Page.Stake):null,locked==null?Warm:Graphite,Ink,Symbol.Key);
        }
    }
}
