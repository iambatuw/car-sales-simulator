using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static Kiyi.Palette;

namespace Kiyi
{
    public enum TypeFace { Body, Bold, Tall, Sport }

    // Uniform design coordinates; the safe frame grows on ultrawide or 4:3 screens.
    public sealed class Kit
    {
        public const int Width=1440, Height=810;
        public readonly RectTransform root, frame, middle;
        readonly Font[] type;
        readonly Canvas canvas;
        public Action tap;
        Rect safe;
        int pixelsX, pixelsY;
        public float W => frame.sizeDelta.x;
        public float H => frame.sizeDelta.y;
        public float Scale => canvas.scaleFactor;
        public Kit(Transform parent)
        {
            var obj=new GameObject("Kıyı • Arayüz",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            root=(RectTransform)obj.transform;
            root.SetParent(parent,false);
            canvas=obj.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect=false;
            var scaler=obj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new(Width,Height);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            if(!EventSystem.current)
            {
                var e=new GameObject("Girdi",typeof(EventSystem),typeof(InputSystemUIInputModule));
                e.transform.SetParent(parent,false);
                e.GetComponent<InputSystemUIInputModule>().deselectOnBackgroundClick=false;
            }
            type=new Font[4];
            var names=new[]{"KiyiBody","KiyiBold","KiyiTall","KiyiDisplay"};
            for(int i=0;i<4;i++) type[i]=Resources.Load<Font>(names[i]);
            frame=Group(root,0,0,Width,Height,"Güvenli alan");
            middle=Group(frame,0,0,Width,Height,"İçerik");
            Resize(true);
        }

        public bool Resize(bool force=false)
        {
            if(!force&&pixelsX==Screen.width&&pixelsY==Screen.height&&safe==Screen.safeArea) return false;
            pixelsX=Screen.width;
            pixelsY=Screen.height;
            safe=Screen.safeArea;
            if(safe.width<=1||safe.height<=1) safe=new Rect(0,0,pixelsX,pixelsY);
            float k=Mathf.Max(.001f,Mathf.Min(pixelsX/(float)Width,pixelsY/(float)Height));
            float s=Mathf.Min(1,Mathf.Min(safe.width/(k*Width),safe.height/(k*Height)));
            frame.localScale=Vector3.one*s;
            Place(frame,safe.x/k,(pixelsY-safe.yMax)/k,safe.width/(k*s),safe.height/(k*s));
            Move(middle,(W-Width)/2,(H-Height)/2);
            return true;
        }

        public static void Clear(RectTransform parent)
        {
            for(int i=parent.childCount-1;i>=0;i--)
            {
                var child=parent.GetChild(i).gameObject;
                child.SetActive(false);
                UnityEngine.Object.Destroy(child);
            }
        }
        public static void Move(RectTransform t,float x,float y) => t.anchoredPosition=new Vector2(x,-y);
        public static void Place(RectTransform t,float x,float y,float w,float h)
        {
            t.anchorMin=t.anchorMax=t.pivot=Vector2.up;
            Move(t,x,y); t.sizeDelta=new Vector2(w,h);
        }

        public RectTransform Group(Transform p,float x,float y,float w,float h,string name="Grup")
        {
            var t=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;
            t.SetParent(p,false);
            Place(t,x,y,w,h);
            return t;
        }
        public InkGraphic Fill(Transform p,float x,float y,float w,float h,string color,float alpha=1,float radius=0,float skew=0)
        {
            var gr=Group(p,x,y,w,h,"Yüzey").gameObject.AddComponent<InkGraphic>();
            gr.raycastTarget=false;
            gr.color=Alpha(color,alpha); gr.radius=radius; gr.skew=skew;
            return gr;
        }
        public InkGraphic Fade(Transform p,float x,float y,float w,float h,string a,float left,string b,float right,bool vertical=false)
        {
            var gr=Fill(p,x,y,w,h,a,left);
            gr.gradient=true; gr.end=Alpha(b,right); gr.vertical=vertical;
            return gr;
        }
        public InkGraphic Ring(Transform p,float x,float y,float d,string c,float stroke,float alpha=1)
        {
            var gr=Fill(p,x,y,d,d,c,alpha,d*.5f);
            gr.outline=stroke;
            return gr;
        }
        public Text Txt(Transform p,string value,float x,float y,float w,float h,int size,string color=White,
            TypeFace face=TypeFace.Body,TextAnchor align=TextAnchor.MiddleLeft,bool wrap=false)
        {
            var t=Group(p,x,y,w,h,"Metin").gameObject.AddComponent<Text>();
            t.raycastTarget=false;
            t.font=type[(int)face];
            t.text=value;
            t.color=Hex(color);
            t.fontSize=size;
            t.alignment=align;
            t.horizontalOverflow=wrap?HorizontalWrapMode.Wrap:HorizontalWrapMode.Overflow;
            t.verticalOverflow=VerticalWrapMode.Overflow;
            t.supportRichText=false;
            t.lineSpacing=1.04f;
            if(!wrap && value.Length>0) Fit(t);
            return t;
        }
        public static void Fit(Text t)
        {
            float width=t.rectTransform.sizeDelta.x;
            if(width>1&&t.preferredWidth>width+1) t.fontSize=Mathf.Max(11,Mathf.FloorToInt(t.fontSize*width/t.preferredWidth));
        }
        public Icons Icon(Transform p,Symbol name,float x,float y,float size,string c=White)
        {
            var icon=Group(p,x,y,size,size,name.ToString()).gameObject.AddComponent<Icons>();
            icon.raycastTarget=false;icon.icon=name;icon.color=Hex(c);
            return icon;
        }
        public RawImage Photo(Transform p,Texture texture,float x,float y,float w,float h)
        {
            var image=Group(p,x,y,w,h,"Görsel").gameObject.AddComponent<RawImage>();
            image.texture=texture;
            image.raycastTarget=false;
            if(texture)
            {
                float ratio=(float)texture.width/texture.height / (w/h);
                image.uvRect=ratio>1?new Rect((1-1/ratio)*.5f,0,1/ratio,1):new Rect(0,(1-ratio)*.5f,1,ratio);
            }
            return image;
        }

        public Button Click(Graphic gr,Action callback,string label)
        {
            gr.raycastTarget=true;
            gr.gameObject.name=label;
            var b=gr.gameObject.AddComponent<Button>();
            b.targetGraphic=gr;
            var cb=b.colors;
            cb.normalColor=new Color(1,1,1);
            cb.highlightedColor=new Color(1.38f,1.38f,1.38f);
            cb.selectedColor=cb.highlightedColor;
            cb.pressedColor=new Color(.67f,.84f,.86f);
            cb.disabledColor=new Color(.67f,.67f,.67f,.58f);
            cb.fadeDuration=.065f;
            b.colors=cb;
            b.navigation=new Navigation{mode=Navigation.Mode.Automatic};
            b.interactable=callback!=null;
            if(callback!=null)b.onClick.AddListener(()=>{tap?.Invoke();callback();});
            return b;
        }

        public Button Btn(Transform p,string label,float x,float y,float w,float h,Action action,
            string fill=Graphite,string ink=White,Symbol? icon=null,int size=20)
        {
            var gr=Fill(p,x,y,w,h,fill,1,3);
            var b=Click(gr,action,label);
            float pad=icon==null?0:29;
            if(icon.HasValue) Icon(gr.transform,icon.Value,15,(h-22)/2,22,ink);
            Txt(gr.transform,label,9+pad,0,w-18-pad,h,size,action==null?Muted:ink,TypeFace.Bold,TextAnchor.MiddleCenter);
            return b;
        }
        public Button Mini(Transform p,Symbol icon,float x,float y,float d,Action action,string fill=Graphite,string ink=White)
        {
            var gr=Fill(p,x,y,d,d,fill,1,3);
            var b=Click(gr,action,icon.ToString());
            Icon(gr.transform,icon,d*.225f,d*.225f,d*.55f,ink);
            return b;
        }

        public void Brand(Transform p,float x,float y,float h)
        {
            for(int j=0;j<3;j++)
                Fill(p,x+j*h*.36f,y,h*.258f,h,j==2?Sun:Aqua,1,h*.028f,h*.33f);
        }
        public void Rule(Transform p,float x,float y,float w)=>Fill(p,x,y,w,1,Muted,.21f);
        public void Key(Transform p,string key,float x,float y,float w=32,float h=29,string fill=White,string color=Ink)
        {
            Fill(p,x,y,w,h,fill,1,4);
            Txt(p,key,x+2,y,w-4,h,16,color,TypeFace.Bold,TextAnchor.MiddleCenter);
        }
        public Text Heading(Transform p,string value,float x,float y,float width,int size=35) =>
            Txt(p,value,x,y,width,size*1.28f,size,White,TypeFace.Tall);
    }
}
