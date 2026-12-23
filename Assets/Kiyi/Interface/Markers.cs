using UnityEngine;
using UnityEngine.UI;
using static Kiyi.Palette;

namespace Kiyi
{
    public sealed partial class KiyiGame
    {
        sealed class WorldLabel
        {
            public RectTransform group;
            public InkGraphic fill, pin;
            public Icons icon;
            public Text caption;
            public Rect bounds;
            public string accent;
            public bool active;
        }

        struct LabelTarget
        {
            public Vector3 position;
            public string text, accent;
            public Symbol icon;
            public float score;
            public bool active;
        }

        // Only queue leaders are actionable. A bay contributes either a shopper or a car.
        readonly LabelTarget[] labelTargets=new LabelTarget[32];
        readonly WorldLabel[] worldLabels=new WorldLabel[5];
        const float LabelWidth=134, LabelHeight=34;

        void BuildMarkers()
        {
            var root=ui.Group(layer,0,0,ui.W,ui.H,"Yakındaki etkileşimler");
            root.SetAsFirstSibling();
            for(int i=0;i<worldLabels.Length;i++)
            {
                var m=worldLabels[i]=new WorldLabel();
                m.group=ui.Group(root,0,0,LabelWidth,LabelHeight+10,"İşaret");
                m.fill=ui.Fill(m.group,0,0,LabelWidth,LabelHeight,Night,.92f,8);
                m.icon=ui.Icon(m.group,Symbol.Person,9,7,20);
                m.caption=ui.Txt(m.group,"",34,0,LabelWidth-41,LabelHeight,16,White,TypeFace.Bold,TextAnchor.MiddleCenter);
                m.pin=ui.Fill(m.group,LabelWidth*.5f,LabelHeight+2,8,8,Aqua,1,1);
                m.pin.rectTransform.pivot=new Vector2(.5f,.5f);
                m.pin.rectTransform.localRotation=Quaternion.Euler(0,0,45);
                VisibleHud(m.group,false);
            }
            UpdateMarkers();
        }

        void UpdateMarkers()
        {
            int count=0,shown=0;
            Vector3 eye=View.transform.position;
            void Add(Vector3 point,float range,string text,Symbol icon,string tint,bool active,float bias=0)
            {
                var d=point-eye;
                float sq=d.sqrMagnitude;
                if(count==labelTargets.Length || sq>range*range || Vector3.Dot(View.transform.forward,d)<.6f) return;
                float score=active?-1:sq+bias;
                int index=count++;
                while(index>0 && labelTargets[index-1].score>score)
                {
                    labelTargets[index]=labelTargets[index-1];
                    index--;
                }
                labelTargets[index]=new LabelTarget{position=point,text=text,icon=icon,accent=tint,active=active,score=score};
            }

            if(OnRoad && !Driving && race==null)
            {
                foreach(var person in Actors.people)
                {
                    if(!person.front) continue;
                    bool active=person==focus && (action==ActionPoint.Buyer || action==ActionPoint.Seller);
                    var point=person.Transform.position+Vector3.up*2.04f;
                    if(person.Seller)
                        Add(point,15,"Satıcı",Symbol.Sell,Palette.Sun,active);
                    else if(person.buyer.wantsReport)
                        Add(point,15,"Ekspertiz",Symbol.Doc,Gold,active);
                    else if(person.buyer.interest==Interest.Immediate)
                        Add(point,15,"Peşin",Symbol.Bolt,Aqua,active);
                    else
                        Add(point,15,"İndirim",Symbol.Coin,Aqua,active);
                }
                bool starter=Game.cars.Count==0;
                if(Vector3.Distance(Position,TownMap.Desk(Game.activeShop))>3.85f)
                    Add(TownMap.Desk(Game.activeShop)+Vector3.up*(2.04f+.10f*Mathf.Sin(atmosphere*3)),starter?27:20,"Bilgisayar",Symbol.Monitor,starter?Gold:White,
                    action==ActionPoint.Computer,25);
                foreach(var v in Actors.vehicles)
                {
                    bool active=v==closeCar && action==ActionPoint.Vehicle;
                    if(!active && (v.car.source!=Source.Stock || (!v.Away && v.car.buyers.Count>0))) continue;
                    Add(v.Transform.position+Vector3.up*(v.model.Height+.28f),9,v.car.Name,Symbol.Car,Muted,active,100);
                }
            }

            float w=ui.W,h=ui.H;
            for(int i=0;i<count && shown<worldLabels.Length;i++)
            {
                var target=labelTargets[i];
                var uv=View.WorldToViewportPoint(target.position);
                // Convert through the actual canvas, including Kit's safe-area scaling.
                var screen=new Vector2(uv.x*Screen.width,uv.y*Screen.height);
                if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(layer,screen,null,out var local)) continue;
                float x=local.x-LabelWidth*.5f,y=-local.y-LabelHeight-10;
                if(x<14 || x+LabelWidth>w-14 || y<88 || y+LabelHeight+10>h-142) continue;
                if(y<151 && (x<344 || (hintTime>0 && toast && Mathf.Abs(local.x-w/2)<toast.sizeDelta.x/2+76))) continue;
                if(x<292 && y>h-296) continue;
                if(Mathf.Abs(local.x-w/2)<LabelWidth/2+12 && y<h/2+12 && y+LabelHeight+10>h/2-12)
                    y=h/2-LabelHeight-22;
                var bounds=new Rect(x-5,y-4,LabelWidth+10,LabelHeight+18);
                bool overlap=false;
                for(int j=0;j<shown;j++)
                    if(worldLabels[j].bounds.Overlaps(bounds)) { overlap=true;break; }
                bool guide=target.icon==Symbol.Monitor && Game.cars.Count==0 &&
                    (Position-TownMap.Centre(Game.activeShop)).sqrMagnitude<440;
                if(overlap || (!guide && Physics.Linecast(eye,target.position,WalkMask,QueryTriggerInteraction.Ignore))) continue;

                var m=worldLabels[shown++];
                m.bounds=bounds;
                VisibleHud(m.group,true);
                Kit.Move(m.group,x,y);
                HudText(m.caption,target.text,16);
                if(m.icon.icon!=target.icon)
                {
                    m.icon.icon=target.icon;
                    m.icon.SetVerticesDirty();
                }
                if(m.accent!=target.accent || m.active!=target.active)
                {
                    m.accent=target.accent;
                    m.active=target.active;
                    string tint=m.active?Aqua:m.accent;
                    m.fill.color=m.active?Hex(tint):Alpha(Night,.92f);
                    m.caption.color=Hex(m.active?Night:White);
                    m.icon.color=Hex(m.active?Night:tint);
                    m.pin.color=Hex(tint);
                }
            }
            for(int j=shown;j<worldLabels.Length;j++) VisibleHud(worldLabels[j].group,false);
        }
    }
}
