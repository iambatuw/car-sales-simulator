using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.TypeFace;
using static UnityEngine.TextAnchor;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        static readonly (Page page,string name,Symbol symbol,string color)[] apps={
            (Page.Office,"Bireysel ilanlar",Symbol.Car,"D54C31"),
            (Page.Stock,"Stok ve ilanlar",Symbol.Garage,"236F88"),
            (Page.Shop,"Mülkler",Symbol.House,"AC572D"),
            (Page.Ledger,"Hesaplar",Symbol.Chart,"197559"),
            (Page.Day,"Takvim",Symbol.Clock,"634F87")
        };

        const float MonitorWidth=1.44f;
        static Vector3 MonitorCenter=>new Vector3(-2.35f,1.66f,9.5f);
        static Rect Shortcut(int i)=>new Rect(30,32+139*i,184,124);

        void Monitor(Transform plot)
        {
            var obj=new GameObject("Ofis ekranı",typeof(RectTransform),typeof(Canvas));
            var rect=(RectTransform)obj.transform;
            rect.SetParent(plot,false);
            rect.sizeDelta=new Vector2(1440,810);
            rect.localScale=Vector3.one*(MonitorWidth/1440f);
            rect.localRotation=Quaternion.Euler(0,180,0);
            rect.localPosition=MonitorCenter;
            obj.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
            PaintDesktop(rect,false);
        }

        // Looking directly at a shortcut opens its app. A click beside it opens the desktop.
        bool ClickMonitor()
        {
            var direction=View.transform.forward;
            if(direction.z>=-.01f)return false;
            var origin=View.transform.position-TownMap.Centre(Game.activeShop)-MonitorCenter;
            float t=-origin.z/direction.z;
            if(t<=0 || t>3.85f)return false;
            var hit=origin+t*direction;
            var pixel=new Vector2(720-hit.x*1000,405-hit.y*1000);
            if(!new Rect(0,0,1440,810).Contains(pixel))return false;
            for(int index=0;index<apps.Length;index++)
            {
                if(!Shortcut(index).Contains(pixel))continue;
                OpenOffice(apps[index].page);
                return true;
            }
            OpenOffice(Page.Desktop);
            return true;
        }

        void Desktop(RectTransform content)
        {
            ui.Fill(layer,0,0,ui.W,ui.H,"040C17",.82f).transform.SetAsFirstSibling();
            var frame=ui.Group(content,34,19,1372,772,"Kıyı Bilgisayar");
            ui.Fill(frame,-15,-14,1402,801,"080E19",1,12);
            var screen=ui.Group(frame,0,0,1440,810,"Masaüstü");
            screen.localScale=Vector3.one*(1372f/1440);
            PaintDesktop(screen,true);
        }

        void PaintDesktop(RectTransform p,bool interactive)
        {
            ui.Photo(p,Resources.Load<Texture2D>("Sahil"),0,0,1440,810);
            for(int i=0;i<apps.Length;i++)
            {
                var app=apps[i];
                Rect bounds=Shortcut(i);
                var tile=ui.Fill(p,bounds.x,bounds.y,bounds.width,bounds.height,Ink,.09f,5);
                if(interactive)
                {
                    var button=ui.Click(tile,()=>OpenOffice(app.page),app.name);
                    var colors=button.colors;
                    colors.normalColor=new Color(1,1,1,0);
                    colors.highlightedColor=colors.selectedColor=new Color(2,3,3,1);
                    button.colors=colors;
                }
                var q=tile.rectTransform;
                ui.Fill(q,60,11,68,68,"06192B",.55f,14);
                ui.Fill(q,58,7,68,68,"FFF3D6",1,13);
                ui.Fill(q,61,10,62,62,app.color,1,11);
                ui.Icon(q,app.symbol,72,20,40,"FFF7DC");
                ui.Txt(q,app.name,1,83,182,34,21,Night,Bold,MiddleCenter);
                ui.Txt(q,app.name,0,81,182,34,21,White,Bold,MiddleCenter);
            }
            ui.Fill(p,0,744,1440,66,"081B2D",.97f);
            ui.Brand(p,25,762,30);
            ui.Txt(p,"KIYI",73,749,99,53,32,Ivory,Sport);
            ui.Fill(p,160,759,1,37,Muted,.43f);
            if(!interactive)
            {
                ui.Txt(p,"Oto Galeri",184,749,300,54,23,White,Bold);
                return;
            }
            ui.Txt(p,TownMap.Places[Game.activeShop],184,749,328,54,23,White,Bold);
            ui.Txt(p,Business.Money(Game.cash),510,749,348,54,24,Gold,Bold,MiddleRight);
            ui.Txt(p,Game.Weekday+"   "+Game.Clock,870,749,298,54,21,White,Bold,MiddleRight);
            ui.Btn(p,"Masadan kalk",1206,754,212,46,Back,Graphite,White,Symbol.Back,18);
        }
    }
}
