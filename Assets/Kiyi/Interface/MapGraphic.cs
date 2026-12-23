using UnityEngine;
using UnityEngine.UI;

namespace Kiyi
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MapGraphic : MaskableGraphic
    {
        const float MiniScale=1.35f;
        Vector3 player;
        Vector3[] race;
        float heading;
        int target, shop, properties, gate;
        bool whole, open, ready;
        Rect area;
        VertexHelper mesh;
        Vector2 origin;
        float scale;

        public void Show(Vector3 player,float yaw,int site,int activeShop,int ownedSites,
                         bool saturday,Vector3[] raceRoute,int gate,bool full)
        {
            player.y=0;
            if(ready && whole==full && shop==activeShop && properties==ownedSites &&
               target==site && open==saturday && race==raceRoute && this.gate==gate &&
               (this.player-player).sqrMagnitude<.015f && Mathf.Abs(Mathf.DeltaAngle(heading,yaw))<.35f) return;
            if(!ready) raycastTarget=false;
            ready=true;
            this.player=player;
            heading=yaw;
            target=site;
            shop=activeShop;
            properties=ownedSites;
            open=saturday;
            race=raceRoute;
            this.gate=gate;
            whole=full;
            SetVerticesDirty();
        }

        void Frame()
        {
            area=rectTransform.rect;
            scale=whole?Mathf.Min(area.width,area.height)/500:MiniScale;
            origin=area.size*.5f+(whole?new Vector2(0,-10):new Vector2(-player.x,player.z))*scale;
        }

        public Vector2 Project(Vector3 world)
        {
            Frame();
            return Point(world.x,world.z);
        }

        Vector2 Point(float x,float z)=>origin+new Vector2(x,-z)*scale;
        Vector2 Point(Vector3 p)=>Point(p.x,p.z);
        static Color32 RGB(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        const int Ink=0x0C1C2B, Aqua=0x47E4CE, Amber=0xFFBC66, White=0xF6FCFF, Coral=0xFF8359;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Frame();
            if(!ready || area.width<52 || area.height<52) return;
            mesh=vh;
            Landscape();
            bool racing=race!=null && gate>=0 && gate<race.Length;
            if(racing) CircuitLine();
            else if(target>=0 && target<TownMap.Places.Length) Navigate();
            if(!whole && !racing)
            {
                for(int i=0;i<TownMap.Places.Length;i++)
                    if(i!=target) Marker(i);
                if(target>=0 && target<TownMap.Places.Length) Marker(target);
            }
            float yaw=heading*Mathf.Deg2Rad;
            Vector2 direction=new(Mathf.Sin(yaw),-Mathf.Cos(yaw));
            Vector2 here=Point(player);
            Disc(here,17,new Color32(71,228,206,55));
            Arrow(here,direction,14,Ink);
            Arrow(here,direction,11,White);
            Arrow(here,direction,8,0x008C93);
            mesh=null;
        }

        void Landscape()
        {
            Box(area.size*.5f,area.width,area.height,0x132C3E);
            // Contours beyond the ring road, and the four yacht piers on the south quay.
            for(int i=0;i<3;i++)
                Block(0,0,500-i*26,500-i*26,i==0?0x173544:i==1?0x1B4048:0x235052);
            Block(0,-288,720,140,0x105175);
            Block(0,-227,720,18,0x12658A);
            for(int i=-15;i<=15;i++)
            {
                int depth=(i*i*7+9*i+137)%61;
                Block(i*21,-228-depth,9,1.4f,0x28769A);
                Block(i*21+4,-231-depth,5,1,0x28769A);
            }
            for(int i=0;i<4;i++)
            {
                int x=-162+108*i;
                int length=34+7*(i%2);
                Block(x,-219-length*.5f,3,length,0xAF9D83);
                for(int j=0;j<4;j++)
                {
                    Block(x+7,-224-j*8,8,3,0x93B9C8);
                    if(j!=i) Block(x-8,-224-j*8,10,3,0xACCBD2);
                }
            }
            Block(0,-217.5f,432,3.5f,0xD6C4A1);
            Block(0,0,434,434,0x94A7AC);
            Block(0,0,432,432,0x8296A2);
            Block(0,0,408,408,0x657D8C);
            for(int x=-180;x<=180;x+=60)
            for(int z=-180;z<=180;z+=60)
            {
                Vector2 c=Point(x,z);
                float bound=31*scale;
                if(c.x < -bound || c.x>area.width+bound || c.y < -bound || c.y>area.height+bound) continue;
                Block(x,z,49,49,0x354E61);
                Block(x,z,47,47,0x192E40);
                if((x==0 && Mathf.Abs(z)==60)||(x==120 && z==0)||
                   (x==-120 && z==-120)||(x==-180 && z==120))
                {
                    Block(x,z,45,45,0x226150);
                    Block(x,z,45,4,0x81A792);
                    Block(x,z,4,45,0x81A792);
                    for(int a=-1;a<=1;a+=2)
                    for(int b=-1;b<=1;b+=2)
                        Block(x+12*a,z+12*b,14,14,0x308061);
                    if(c.x>11 && c.x<area.width-11 && c.y>11 && c.y<area.height-11)
                    {
                        Disc(c,8*scale,0xB1C5B3);
                        Disc(c,6*scale,0x277896);
                        if(x==0 && z==60)
                        {
                            Disc(c,6*scale,Ink);
                            Block(x,z+2,1.5f,5,Amber);
                            Block(x+1.5f,z,4,1.5f,Amber);
                        }
                    }
                    continue;
                }
                if(x==-60 && z==120)
                {
                    Block(x,z,40,40,0x44605F);
                    Block(x,z,21,21,0xAFC4C3);
                    Block(x,z,16,16,0x357289);
                    Block(x-11,z+11,5,5,White);
                    continue;
                }
                int lot=Site(x,z);
                if(lot>=0)
                {
                    bool owned=lot<5 && (properties&(1<<lot))!=0;
                    Block(x,z,42,42,owned?0x164B4E:0x1E364B);
                    Block(x,z+10,36,15,owned?0x25706C:0x34536B);
                    Block(x,z-9,32,11,0x152A3D);
                    Block(x,z-21,10,7,0x657D8C);
                    if(lot==shop) Block(x,z+19,35,2,Aqua);
                    continue;
                }
                int cut=(((x+180)/60)*5+((z+180)/60)*7)%13-6;
                Block(x-11+cut*.5f,z+9,18+cut,21,0x283F54);
                Block(x+11+cut*.5f,z+13,18-cut,13,0x31495D);
                Block(x+11+cut*.5f,z-8,18-cut,22,0x22394D);
                Block(x-11+cut*.5f,z-12,18+cut,14,cut>2?0x265448:0x31495D);
            }
        }

        static int Site(int x,int z)
        {
            for(int i=0;i<TownMap.Places.Length;i++)
            {
                var p=TownMap.Centre(i);
                if(p.x==x && p.z==z) return i;
            }
            return -1;
        }

        // All lots open south. Join the closest street, then turn on a grid intersection.
        static float Street(float v)=>Mathf.Clamp(Mathf.Round((v+30)/60)*60-30,-210,210);
        void Navigate()
        {
            var goal=TownMap.TravelPoint(target);
            float x=player.x, z=player.z, sx=Street(x), sz=Street(z);
            int block=Site(Mathf.RoundToInt(x/60)*60,Mathf.RoundToInt(z/60)*60);
            if(block>=0 && Mathf.Abs(x-sx)>9 && Mathf.Abs(z-sz)>9)
            {
                var exit=TownMap.Centre(block);
                if(block==target)
                {
                    Segment(Point(player),Point(x,goal.z),Aqua);
                    Segment(Point(x,goal.z),Point(goal),Aqua);
                    return;
                }
                sz=exit.z-30;
                Segment(Point(x,z),Point(x,sz),Aqua);
                z=sz;
            }
            float end=TownMap.Centre(target).z-30;
            if(Mathf.Abs(z-sz)<=Mathf.Abs(x-sx))
            {
                Segment(Point(x,z),Point(x,sz),Aqua);
                z=sz;
                // Use the intersection towards the destination when changing streets.
                if(z!=end)
                {
                    sx=Street(x+Mathf.Clamp(goal.x-x,-29.9f,29.9f));
                    Segment(Point(x,z),Point(sx,z),Aqua);
                    x=sx;
                }
            }
            else
            {
                Segment(Point(x,z),Point(sx,z),Aqua);
                x=sx;
            }
            Segment(Point(x,z),Point(x,end),Aqua);
            Segment(Point(x,end),Point(goal.x,end),Aqua);
            Segment(Point(goal.x,end),Point(goal),Aqua);
        }

        void CircuitLine()
        {
            Vector2 next=Point(race[gate]);
            for(int i=gate+1;i<race.Length;i++)
                Segment(Point(race[i-1]),Point(race[i]),0xE6923F);
            var prev=Point(race[gate==0?race.Length-1:gate-1]);
            var pos=Point(player);
            Vector2 foot=prev.x==next.x?new(next.x,pos.y):new(pos.x,next.y);
            Segment(pos,foot,Amber);
            Segment(foot,next,Amber);
            var p=ClampEdge(next,14);
            Disc(p,10,Ink);
            Disc(p,8,Amber);
            if((p-next).sqrMagnitude>.1f) Arrow(p,(next-p).normalized,6,Ink);
            else Disc(p,4,Ink);
        }

        void Segment(Vector2 a,Vector2 b,int c)
        {
            var delta=b-a;
            if(delta.sqrMagnitude<.01f) return;
            var mid=(a+b)*.5f;
            Box(mid,Mathf.Abs(delta.x)+8,Mathf.Abs(delta.y)+8,Ink);
            Box(mid,Mathf.Abs(delta.x)+5,Mathf.Abs(delta.y)+5,c);
        }

        Vector2 ClampEdge(Vector2 p,float margin)
        {
            Vector2 mid=area.size*.5f, d=p-mid;
            float ratio=Mathf.Max(Mathf.Abs(d.x)/(mid.x-margin),Mathf.Abs(d.y)/(mid.y-margin));
            return ratio>1?mid+d/ratio:p;
        }

        void Marker(int i)
        {
            var at=Point(i==target?TownMap.TravelPoint(i):TownMap.Centre(i));
            var p=ClampEdge(at,17);
            bool outside=(p-at).sqrMagnitude>.1f;
            int tint=i==target?Amber:i==shop?Aqua:i<5?((properties&(1<<i))!=0?Aqua:0xFFD69B):
                i==TownMap.Market?(open?0xFFD264:0x849AAA):i==TownMap.Wash?0x67D7FF:i==TownMap.Service?White:Coral;
            if(outside && i!=target) return;
            if(i!=target && target>=0 && (p-ClampEdge(Point(TownMap.TravelPoint(target)),17)).sqrMagnitude<30*30) return;
            if(outside) Arrow(p+(at-p).normalized*10,(at-p).normalized,6,tint);
            if((p-Point(player)).sqrMagnitude<25*25) return;
            if(i==target) Disc(p,14,Amber);
            Disc(p,12,Ink);
            Disc(p,10,tint);
            if(i<3)
            {
                Box(p+Vector2.up,12,5,Ink);
                Box(p+Vector2.down*2,8,4,Ink);
                Box(p+Vector2.down*2,5,2,tint);
                Box(p+new Vector2(-4,4),2,2,Ink);
                Box(p+new Vector2(4,4),2,2,Ink);
            }
            else if(i<5)
            {
                Triangle(p+new Vector2(-7,0),p+new Vector2(0,-6),p+new Vector2(7,0),Ink);
                Box(p+Vector2.up*2,9,6,Ink);
                Box(p+Vector2.up*3,3,4,tint);
            }
            else if(i==TownMap.Market)
            {
                Box(p+Vector2.down*3,13,4,Ink);
                Box(p+Vector2.up*2,10,6,Ink);
                Box(p+Vector2.up*3,4,4,tint);
            }
            else if(i==TownMap.Wash)
            {
                Triangle(p+new Vector2(-4.5f,1),p+new Vector2(0,-7),p+new Vector2(4.5f,1),Ink);
                Disc(p+Vector2.up*2,4.6f,Ink);
                Box(p+new Vector2(2,3),1.5f,2,tint);
            }
            else if(i==TownMap.Service)
            {
                Disc(p,6,Ink);
                Disc(p,3,tint);
                Box(p,2,6,Ink);
                Box(p,6,2,Ink);
            }
            else
            {
                Box(p+Vector2.left*4,2,12,Ink);
                for(int j=0;j<3;j++) Box(p+new Vector2(-2+3*j,j==1?0:-3),3,3,Ink);
            }
        }

        void Block(float x,float z,float w,float h,int c)=>Box(Point(x,z),w*scale,h*scale,c);

        void Box(Vector2 p,float w,float h,int c)
        {
            float l=Mathf.Max(0,p.x-w*.5f), r=Mathf.Min(area.width,p.x+w*.5f);
            float t=Mathf.Max(0,p.y-h*.5f), b=Mathf.Min(area.height,p.y+h*.5f);
            if(l>=r || t>=b) return;
            int i=mesh.currentVertCount;
            var col=RGB(c);
            Vertex(new(l,t),col); Vertex(new(r,t),col); Vertex(new(r,b),col); Vertex(new(l,b),col);
            mesh.AddTriangle(i,i+1,i+2);
            mesh.AddTriangle(i,i+2,i+3);
        }

        void Arrow(Vector2 p,Vector2 d,float r,int c)
        {
            Vector2 side=new(-d.y,d.x);
            var tip=p+d*r;
            var back=p-d*(r*.74f);
            var notch=p-d*(r*.33f);
            Triangle(tip,back+side*(r*.73f),notch,c);
            Triangle(tip,notch,back-side*(r*.73f),c);
        }

        void Triangle(Vector2 a,Vector2 b,Vector2 c,int tint)
        {
            int i=mesh.currentVertCount;
            var col=RGB(tint);
            Vertex(a,col); Vertex(b,col); Vertex(c,col);
            mesh.AddTriangle(i,i+1,i+2);
        }

        void Disc(Vector2 p,float r,int c)=>Disc(p,r,RGB(c));
        void Disc(Vector2 p,float r,Color32 col)
        {
            int i=mesh.currentVertCount;
            Vector2 radial=new(r,0);
            for(int j=0;j<20;j++)
            {
                Vertex(p+radial,col);
                radial=new(radial.x*.9510565f-radial.y*.309017f,radial.y*.9510565f+radial.x*.309017f);
                if(j>1) mesh.AddTriangle(i,i+j-1,i+j);
            }
        }

        void Vertex(Vector2 p,Color32 col)
        {
            mesh.AddVert(new Vector3(area.xMin+p.x,area.yMax-p.y,0),col,Vector2.zero);
        }
    }
}
