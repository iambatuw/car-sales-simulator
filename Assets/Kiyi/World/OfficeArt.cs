using System.Collections.Generic;
using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Structures;

namespace Kiyi
{
    public sealed partial class Sites
    {
        // Cut-paper travel posters. Collect all six prints in a single mesh per showroom.
        void GalleryPrints(Transform plot,float half,float back)
        {
            var vertices=new List<Vector3>();
            var indices=new List<int>();
            var colors=new List<Color32>();
            for(int side=-1;side<=1;side+=2)
            for(int j=0;j<3;j++)
            {
                float span=(back-6.4f)/3;
                var center=new Vector3(side*(half-.23f),2.15f,5.56f+(j+.5f)*span);
                var rot=Quaternion.Euler(0,side*90,0);
                float scale=Mathf.Min(.014f,(span-.53f)/180);
                Vector3 P(float x,float y,float depth) =>
                    center+rot*new Vector3((x-90)*scale,(y-70)*scale,-depth);
                void Panel(float depth,float border,string c)
                {
                    var p=P(90,70,depth);
                    s.Box(p.x,p.y,p.z,180*scale+border,140*scale+border,.038f,c,false,Solid,side*90);
                }
                Panel(-.063f,.31f,Night);
                Panel(-.03f,.24f,"D3A568");
                Panel(0,.21f,"FFF6DB");
                var rail=P(90,140,.056f)+Vector3.up*.23f;
                s.Box(rail.x,rail.y,rail.z,.23f,.07f,scale*83,Graphite);
                s.Box(rail.x,rail.y-.045f,rail.z,.15f,.026f,scale*77,Ivory,false,Glow);

                // Convex pieces use viewer-facing clockwise triangle fans.
                void Shape(int layer,string color,params float[] xy)
                {
                    int start=vertices.Count;
                    Color32 c=Hex(color);
                    for(int k=0;k<xy.Length;k+=2)
                    {
                        var v=P(xy[k],xy[k+1],.023f+layer*.0014f);
                        int last=vertices.Count;
                        vertices.Add(v);
                        colors.Add(c);
                        if(k<4) continue;
                        bool flip=Vector3.Dot(Vector3.Cross(vertices[last-1]-vertices[start],v-vertices[start]),rot*Vector3.forward)>0;
                        indices.Add(start);
                        indices.Add(flip?last:last-1);
                        indices.Add(flip?last-1:last);
                    }
                }
                void Band(int layer,string color,float x,float y,float w,float h) =>
                    Shape(layer,color,x,y,x,y+h,x+w,y+h,x+w,y);
                void Disc(int layer,string color,float x,float y,float radius)
                {
                    var xy=new float[48];
                    for(int k=0;k<24;k++)
                    {
                        float a=k*Mathf.PI/12;
                        xy[2*k]=x+radius*Mathf.Cos(a);
                        xy[2*k+1]=y+radius*Mathf.Sin(a);
                    }
                    Shape(layer,color,xy);
                }

                int theme=side<0?j:2-j;
                bool dusk=theme==2, yacht=theme==1;
                string sky=dusk?"514682":yacht?"FF947A":"56CBDF";
                string haze=dusk?"ED7998":yacht?"FFCF88":"FFE49B";
                string sea=dusk?"5F71AE":yacht?"0BAFAF":"0C88AF";
                string ridge=dusk?"835382":yacht?"BB605C":"4D96AC";
                float sun=dusk?51:125;
                Band(0,sky,0,0,180,140);
                Band(1,haze,0,63,180,35);
                Disc(2,dusk?"FFB464":"FFF8CD",sun,100,26);
                Band(3,White,13,120,22,1.6f);
                Band(3,Ivory,26,116,38,2);
                Band(3,haze,102,104,75,2);
                Shape(4,ridge,0,60,0,89,26,106,92,60);
                Shape(4,ridge,52,60,112,87,169,60);
                Shape(5,Glass,127,60,180,96,180,60);
                Shape(5,Graphite,0,60,0,83,24,79,58,60);
                Band(6,sea,0,0,180,64);
                for(int k=0;k<8;k++)
                    Band(7,k%2==0?Ivory:haze,sun-16+k%3*5,61-k*4,37-k*3,1.6f);
                for(int k=0;k<12;k++)
                    Band(7,k%3==1?Aqua:Glass,(k*53)%150,6+k*4.5f,11+k%4*4,1.2f);

                if(yacht)
                {
                    Shape(8,Night,32,39,147,39,132,26,53,26);
                    Shape(9,Sun,46,31,139,31,132,26,53,26);
                    Band(8,Ink,86,39,2,86);
                    Shape(9,White,40,45,83,119,83,45);
                    Shape(9,Ivory,92,114,141,47,92,47);
                    Shape(10,Sun,92,100,115,65,92,65);
                    Shape(10,Error,87,125,67,121,87,116);
                    Shape(9,"006785",53,22,133,22,97,17,71,17);
                    Band(10,Ivory,25,25,125,1.6f);
                    Band(10,Aqua,48,19,44,2);
                }
                else
                {
                    string paint=dusk?"FFCA38":"FF573E";
                    string shadow=dusk?"C57126":"9F2842";
                    Band(8,"273354",0,0,180,34);
                    Band(9,haze,0,29,180,3);
                    Band(9,Ink,13,12,155,6);
                    for(int k=0;k<4;k++) Band(9,Ivory,4+46*k,5,27,2);
                    // Fastback and upright touring silhouettes.
                    float roof=dusk?79:70, tail=dusk?35:56;
                    Shape(10,paint,22,46,tail,roof,95,roof,128,46);
                    Shape(11,Night,34,48,tail+4,roof-4,93,roof-4,120,48);
                    Shape(12,Denim,80,48,80,roof-4,93,roof-4,117,48);
                    Band(13,paint,76,48,4,roof-4-48);
                    Shape(11,paint,13,26,13,49,40,51,126,49,156,43,167,35,167,24,23,22);
                    Shape(12,shadow,13,34,167,30,163,23,24,21);
                    Shape(13,Warm,17,46,36,49,144,45,67,43);
                    Shape(13,White,144,43,157,42,165,36,151,36);
                    Band(13,Error,13,39,12,5);
                    Band(13,Ink,80,39,10,2);
                    Band(13,Night,62,23,56,3);
                    Band(13,White,151,25,17,3);
                    for(int k=0;k<2;k++)
                    {
                        int x=42+k*94;
                        Disc(14,shadow,x,30,18);
                        Disc(15,"10182A",x,28,16);
                        Disc(16,Ivory,x,28,10);
                        Disc(17,Graphite,x,28,7);
                        Disc(18,Steel,x,28,3);
                    }
                }
            }
            var part=new GameObject("Kıyı serigrafileri");
            part.transform.SetParent(plot,false);
            var mesh=new Mesh{name=part.name};
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices,0);
            mesh.SetColors(colors);
            mesh.RecalculateNormals();
            mesh.UploadMeshData(true);
            part.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=part.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=palette[Lit];
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
}
