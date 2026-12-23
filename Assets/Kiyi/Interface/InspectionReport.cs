using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.TypeFace;
using static UnityEngine.TextAnchor;

namespace Kiyi
{
    public static class InspectionReport
    {
        public static void Draw(Kit ui, RectTransform panel, Car c)
        {
            var banner = ui.Fade(panel,0,0,1120,92,Glass,.88f,Graphite,.74f);
            banner.radius=10;
            var head=banner.rectTransform;

            ui.Fill(head,20,26,152,40,White,1,5);
            ui.Fill(head,23,29,24,34,"2156BB",1,3);
            ui.Txt(head,"TR",23,30,24,32,14,White,Bold,MiddleCenter);
            ui.Txt(head,c.Plate,50,25,118,41,21,Night,Bold,MiddleCenter);
            ui.Heading(head,c.Name,195,8,285,33);
            ui.Txt(head,c.year+"   •   "+c.Spec.type,196,48,280,31,18,White);
            foreach(int x in new[]{485,687,874}) ui.Fill(head,x,20,1,52,Muted,.3f);
            ui.Txt(head,"Kilometre",510,12,156,30,17,Muted);
            ui.Txt(head,c.km.ToString("N0",Business.Tr)+" km",510,39,164,37,22,White,Bold);
            ui.Txt(head,"Renk",712,12,146,30,17,Muted);
            ui.Fill(head,712,47,22,22,White,.6f,11);
            ui.Fill(head,714,49,18,18,Catalog.Colors[c.color],1,9);
            ui.Txt(head,Catalog.Paints[c.color],743,39,124,37,20,White,Bold);
            ui.Txt(head,"Ekspertiz belgesi",899,12,207,30,17,Muted);
            var status=c.certified?Aqua:Warm;
            ui.Icon(head,c.certified?Symbol.Check:Symbol.Doc,898,46,24,status);
            ui.Txt(head,c.certified?"Onaylı":"Belge yok",931,39,175,37,21,status,Bold);

            RectTransform Section(float x,float w,string title,Symbol symbol)
            {
                var box=ui.Fill(panel,x,106,w,450,Night,.86f,10).rectTransform;
                ui.Icon(box,symbol,18,16,24,Aqua);
                ui.Txt(box,title,52,6,w-70,44,20,White,Bold);
                ui.Rule(box,18,55,w-36);
                return box;
            }
            Specs(ui,Section(0,350,"Teknik özellikler",Symbol.Engine),c);
            Panels(ui,Section(364,410,"Kaporta ve boya",Symbol.Car),c);
            Condition(ui,Section(788,332,"Araç durumu",Symbol.Speed),c);
        }

        static void Specs(Kit ui, RectTransform p, Car c)
        {
            int row=0;
            void Field(string title,string value)
            {
                int y=63+34*row++;
                ui.Txt(p,title,18,y,141,34,17,Muted);
                ui.Txt(p,value,163,y,169,34,18,White,Bold,MiddleRight);
                if(row<11) ui.Fill(p,18,y+34,314,1,Denim,.18f);
            }
            var s=c.Spec;
            Field("Motor",s.engine);
            Field("Silindir hacmi",s.cc+" cc");
            Field("Güç",c.Horsepower+" hp");
            Field("Tork",c.Torque+" Nm");
            Field("0–100 km/sa",c.Sprint.ToString("F1",Business.Tr)+" sn");
            Field("Azami hız",c.TopSpeed+" km/sa");
            Field("Çekiş",s.traction);
            Field("Şanzıman",s.gearbox);
            Field("Yakıt",s.fuel);
            Field("Ort. tüketim",s.consumption.ToString("F1",Business.Tr)+" L/100 km");
            Field("Performans kiti",c.tune==0?"Standart":"Aşama "+c.tune);
        }

        static void Panels(Kit ui, RectTransform p, Car c)
        {
            var chart=ui.Group(p,10,61,390,284,"Parça dağılımı").gameObject.AddComponent<PanelDiagram>();
            chart.raycastTarget=false;
            chart.replaced=c.replaced;
            chart.painted=c.painted;
            ui.Txt(p,"Parça konumları temsilidir.",16,345,378,27,16,Muted,Body,MiddleCenter);
            ui.Rule(p,18,383,374);
            void Key(int x,string title,int count,string tint)
            {
                ui.Fill(p,x,400,30,30,tint,1,6);
                ui.Txt(p,count.ToString(),x,400,30,30,19,Night,Bold,MiddleCenter);
                ui.Txt(p,title,x+38,397,84,36,17,White,Bold);
            }
            Key(18,"Orijinal",PanelDiagram.Count-c.painted-c.replaced,Aqua);
            Key(149,"Boyalı",c.painted,Gold);
            Key(267,"Değişen",c.replaced,Error);
        }

        static void Condition(Kit ui, RectTransform p, Car c)
        {
            string Tone(int n) => n>=80?Aqua:n>=60?Gold:Error;
            ui.Ring(p,18,70,70,Graphite,6);
            var ring=ui.Ring(p,18,70,70,Tone(c.Condition),6);
            ring.arc=c.Condition*.01f;
            ui.Txt(p,"%"+c.Condition,22,70,62,70,20,White,Bold,MiddleCenter);
            ui.Txt(p,"Genel kondisyon",105,83,207,44,20,White,Bold);
            void Gauge(int y,string label,int n,Symbol icon)
            {
                ui.Icon(p,icon,18,y+3,22,Muted);
                ui.Txt(p,label,51,y,108,28,18,White);
                ui.Fill(p,151,y+10,106,8,Graphite,1,4);
                ui.Fill(p,151,y+10,106*n*.01f,8,Tone(n),1,4);
                ui.Txt(p,"%"+n,259,y,56,28,17,Tone(n),Bold,MiddleRight);
            }
            Gauge(156,"Motor",c.motor,Symbol.Engine);
            Gauge(196,"Kaporta",c.body,Symbol.Car);
            Gauge(236,"Lastikler",c.tires,Symbol.Wheel);
            ui.Rule(p,18,282,296);
            ui.Txt(p,"Hasar kaydı",18,289,122,46,18,Muted);
            ui.Txt(p,c.claim>0?Business.Money(c.claim):"Yok",141,289,173,46,20,c.claim>0?Warm:Aqua,Bold,MiddleRight);
            ui.Fill(p,14,345,304,91,Aqua,.09f,8);
            ui.Icon(p,Symbol.Chart,30,359,21,Aqua);
            ui.Txt(p,"Piyasa değeri",62,354,235,31,18,Aqua,Bold);
            ui.Txt(p,Business.Money(c.Value),30,380,274,49,32,White,Bold);
        }
    }
}
