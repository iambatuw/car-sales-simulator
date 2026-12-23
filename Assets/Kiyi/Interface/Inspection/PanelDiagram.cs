using UnityEngine;
using UnityEngine.UI;
using static Kiyi.Palette;

namespace Kiyi
{
    // A folded-out view. The model stores totals, so the order is illustrative
    // and prioritizes outer panels before the roof. Both sides use the same mesh.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PanelDiagram : MaskableGraphic
    {
        public const int Count=11;
        public int painted,replaced;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var rect=rectTransform.rect;
            Color Panel(int i) => Hex(i<replaced ? Error : i<replaced+painted ? Gold : Aqua);
            Color navy=Hex(Night),glass=Hex(Glass),edge=Hex(Denim),shine=Hex(White);
            int side=1;
            void Vertex(float x,float y,Color tint)
            {
                vh.AddVert(new Vector3(rect.center.x+x-195,rect.center.y+y*side),tint,Vector2.zero);
            }
            void Quad(Color tint,float x,float y,float a,float b,float u,float v,float m,float n)
            {
                int k=vh.currentVertCount;
                Vertex(x,y,tint); Vertex(a,b,tint); Vertex(u,v,tint); Vertex(m,n,tint);
                vh.AddTriangle(k,k+1,k+2);
                vh.AddTriangle(k,k+2,k+3);
            }
            void Box(Color tint,float x,float y,float w,float h) => Quad(tint,x,y,x+w,y,x+w,y+h,x,y+h);
            void Strip(Color tint,float x,float low,float high,float end,float bottom,float top)
                => Quad(tint,x,low,x,high,end,top,end,bottom);

            // Lateral panels are separated from the plan view by dotted guides.
            void Fender(Color tint,int x)
            {
                Strip(tint,x-44,98,124,x-35,96,135);
                Strip(tint,x-35,96,135,x-28,96,135);
                Strip(tint,x-28,96,135,x-23,96,118);
                Strip(tint,x-23,96,118,x-14,96,110);
                Strip(tint,x-14,96,110,x,96,106);
                Strip(tint,x,96,106,x+14,96,110);
                Strip(tint,x+14,96,110,x+23,96,118);
                Strip(tint,x+23,96,118,x+28,96,135);
                Strip(tint,x+28,96,135,x+42,96,135);
                Box(Alpha(White,.35f),x-34,98,71,2);
            }
            void Door(Color tint,int start,int end)
            {
                Quad(tint,start+5,96,end,96,end-5,135,start,135);
                Box(Alpha(White,.32f),start+6,98,end-start-9,2);
                Box(navy,end-23,104,14,4);
                Box(Alpha(Night,.25f),start+4,129,end-start-12,3);
            }

            foreach(int sign in new[]{1,-1})
            {
                side=sign;
                for(int x=55;x<=355;x+=40) Box(Alpha(Muted,.12f),x,0,1,136);
                for(int y=17;y<140;y+=40) Box(Alpha(Muted,.12f),9,y,372,1);
                foreach(int x in new[]{80,169,254,310})
                    for(int y=81;y<95;y+=6) Box(edge,x,y,2,3);
                Fender(Panel(sign>0?0:5),80);
                Door(Panel(sign>0?4:1),125,207);
                Door(Panel(sign>0?6:7),206,263);
                Fender(Panel(sign>0?3:8),310);

                // Chassis outline, bumpers, lights and mirrors.
                Strip(edge,17,0,37,23,0,61);
                Strip(edge,23,0,61,42,0,74);
                Strip(edge,42,0,74,77,0,78);
                Box(edge,77,0,244,78);
                Strip(edge,321,0,78,357,0,73);
                Strip(edge,357,0,73,370,0,60);
                Strip(edge,370,0,60,374,0,37);
                Strip(navy,20,0,37,26,0,59);
                Strip(navy,26,0,59,43,0,71);
                Strip(navy,43,0,71,77,0,75);
                Box(navy,77,0,244,75);
                Strip(navy,321,0,75,355,0,70);
                Strip(navy,355,0,70,367,0,58);
                Strip(navy,367,0,58,371,0,37);
                Quad(shine,26,37,31,42,48,67,32,58);
                Quad(shine,32,58,48,67,60,70,41,67);
                for(int y=2;y<34;y+=6) Box(edge,23,y,5,2);
                Quad(Hex(Sun),356,65,364,55,369,29,361,43);
                Quad(edge,137,72,145,72,153,91,143,88);
                Box(shine,144,83,4,5);
                Box(edge,81,70,53,2);
                Box(edge,159,70,157,2);

                // Hood and trunk.
                Color hood=Panel(2),trunk=Panel(9);
                Strip(hood,33,0,36,51,0,59);
                Strip(hood,51,0,59,80,0,65);
                Strip(hood,80,0,65,122,0,64);
                Quad(Alpha(Night,.21f),44,34,65,47,117,55,68,52);
                Strip(trunk,318,0,64,345,0,64);
                Strip(trunk,345,0,64,357,0,43);
                Strip(trunk,357,0,43,363,0,32);
                Quad(Alpha(Night,.25f),350,0,354,0,350,43,345,52);

                // Glazing and roof.
                Strip(glass,126,0,62,137,0,60);
                Strip(glass,137,0,60,175,0,44);
                Quad(Alpha(White,.16f),131,0,140,0,170,43,154,49);
                Quad(glass,277,0,277,43,314,61,314,0);
                Quad(glass,144,65,180,49,219,51,219,65);
                Quad(glass,225,51,273,49,305,65,225,65);
                Quad(Alpha(White,.2f),184,53,196,53,206,62,194,62);
                Strip(Panel(10),179,0,44,220,0,47);
                Strip(Panel(10),220,0,47,273,0,44);
                Box(Alpha(White,.32f),187,39,78,2);
            }
        }
    }
}
