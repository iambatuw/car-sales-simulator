using System.Collections.Generic;
using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Structures;

namespace Kiyi
{
    public sealed partial class Sites
    {
        void KopukShop(Transform root)
        {
            const string cream="FFF2CF", lagoon="08626D", foam="BDF7E9", turquoise="16BDBA";
            WorkshopProps(root,true);
            Gardens();
            Pavement(38,0,37,"627E8B",0);
            KopukCanopy(root);
            s.Collider(new Vector3(0,5.35f,4),new Vector3(31,.66f,17.9f));

            // The front marquee sits under the centre crest.
            s.Box(0,5.8f,-5.05f,7.6f,1.94f,.48f,lagoon);
            s.Sign("KÖPÜK",0,6.05f,-5.32f,1.02f,cream,6);
            s.Sign("O T O    Y I K A M A",0,5.16f,-5.32f,.34f,Aqua,5.7f);
            for(int r=-1;r<=1;r+=2)
            {
                Disc(3.8f*r,5.8f,-5.29f,.97f,lagoon,.48f);
                Bubble(3.66f*r,5.63f,-5.33f,.39f);
                Bubble(4.06f*r,6.09f,-5.33f,.22f);
                Bubble(3.5f*r,6.27f,-5.33f,.13f);
            }

            // Round roadside clock-style sign, reusing the original sign footprint.
            s.Box(-16,.34f,-14,2.9f,.65f,1.32f,cream,true);
            s.Box(-16,3.2f,-14,1.6f,5.8f,.55f,lagoon,true);
            for(int i=-2;i<=2;i++)
                s.Box(-16+i*.31f,2.59f,-14,.09f,3.86f,.63f,i==0?Gold:Aqua,false,Lit);
            s.Collider(new Vector3(-16,5.85f,-14),new Vector3(3.44f,2.9f,.66f));
            Disc(-16,5.85f,-14.33f,1.74f,cream,.66f);
            Disc(-16,5.85f,-14.36f,1.54f,turquoise,.72f);
            Disc(-16,5.85f,-14.39f,1.43f,lagoon,.78f);
            for(int r=-1;r<=1;r+=2)
            {
                int angle=r<0?0:180;
                s.Sign("KÖPÜK",-16,5.94f,-14+r*.41f,.57f,cream,2.58f,angle);
                s.Sign("OTO YIKAMA",-16,5.23f,-14+r*.41f,.28f,Aqua,2.18f,angle);
            }
            Bubble(-16.32f,6.72f,-14.41f,.28f);
            Bubble(-15.77f,6.6f,-14.41f,.15f);
            Bubble(-14.75f,7.21f,-14.14f,.44f);
            Bubble(-15.52f,7.75f,-14.15f,.25f);

            // A setting sun and stepped bands of surf on the rear splash wall.
            s.Box(0,2.5f,12,30,5,.6f,foam,true);
            Disc(0,3,11.64f,1.66f,Sun,.1f);
            Disc(0,3,11.61f,1.42f,Gold,.05f);
            for(int i=-37;i<=37;i++)
            {
                float x=i*.4f;
                float swell=2.25f+.39f*Mathf.Sin(.93f*x)+.18f*Mathf.Sin(2.2f*x);
                s.Box(x,swell*.5f,11.52f,.4f,swell,.12f,turquoise);
                s.Box(x,swell,11.52f,.4f,.15f,.13f,White);
                float h=1.18f+.36f*Mathf.Sin(1.31f*x+.7f);
                s.Box(x,h*.5f,11.41f,.4f,h,.13f,lagoon);
            }
            s.Box(0,2.71f,12.37f,29.9f,2.2f,.23f,lagoon);
            s.Sign("KÖPÜK    OTO YIKAMA",0,2.73f,12.51f,.94f,cream,16,180);
            s.Box(0,1.65f,12.52f,29.9f,.11f,.1f,Aqua,false,Lit);

            s.Box(0,.062f,3.68f,9.98f,.02f,15.86f,"3E7881",false,Tile);
            s.Box(0,.08f,2.9f,3.16f,.014f,12.8f,"526976",false,Gloss);
            s.Box(0,4.52f,2.9f,5.9f,.53f,.73f,turquoise);
            s.Box(0,4.5f,2.5f,5.67f,.29f,.1f,lagoon);
            s.Box(0,4.21f,2.9f,3.34f,.11f,.39f,Steel);
            for(int i=-4;i<=4;i++)
                s.Rod(new Vector3(i*.35f,4.18f,2.9f),new Vector3(i*.35f,4.02f,2.87f),.044f,Graphite,8,.095f);

            for(int r=-1;r<=1;r+=2)
            {
                // Low splash walls and clear screens keep the forecourt visible.
                for(int row=0;row<2;row++)
                {
                    float x=r*(row==0?5.25f:14.75f);
                    float height=KopukHeight(x);
                    s.Collider(new Vector3(x,2.55f,4),new Vector3(.49f,5.1f,16));
                    s.Box(x,.45f,4,.49f,.86f,16,lagoon);
                    s.Box(x,.89f,4,.52f,.1f,16,cream);
                    s.Box(x,1.99f,4,.085f,2.12f,15.82f,White,false,Window);
                    s.Box(x,3.06f,4,.15f,.082f,15.88f,turquoise);
                    s.Box(x,1.17f,4,.1f,.067f,15.8f,Aqua);
                    for(int j=0;j<5;j++)
                    {
                        float z=-3.8f+j*3.88f;
                        s.Rod(new Vector3(x,.84f,z),new Vector3(x,height+.04f,z),.18f,cream,12,.22f);
                        s.Rod(new Vector3(x,height-.64f,z),new Vector3(x,height,z),.22f,turquoise,12,.41f);
                        s.Rod(new Vector3(x,.85f,z),new Vector3(x,1.45f,z),.21f,turquoise);
                    }
                    s.Box(x,2.98f,-4.015f,.1f,2.92f,.08f,White,false,Glow);
                }

                float bay=10*r;
                for(int j=0;j<4;j++)
                    s.Collider(new Vector3(r*(7+j*1.8f),2.26f,1.6f),new Vector3(.72f,4.51f,1.24f));
                s.Box(bay,.079f,1.6f,8.72f,.056f,2.82f,lagoon);
                s.Box(bay,.097f,.16f,8.78f,.04f,.1f,Aqua,false,Lit);
                s.Box(bay,4.31f,1.65f,8.72f,.67f,1.1f,cream);
                s.Box(bay,3.94f,1.08f,8.78f,.074f,.26f,White,false,Glow);
                s.Box(bay,4.31f,1,8.8f,.72f,.49f,lagoon);
                for(int i=-1;i<=1;i+=2)
                {
                    s.Rod(new Vector3(bay+i*3.5f,4.6f,1.42f),new Vector3(bay+i*3.5f,6,1.42f),.063f,Steel);
                    s.Box(bay+i*3.75f,4.31f,.72f,.53f,.076f,.08f,Gold,false,Lit);
                }
                s.Sign(r<0?"DURULAMA":"KURULAMA",bay,4.31f,.73f,.42f,White,6.4f);
                s.Box(bay,4.93f,-1.48f,7.9f,.095f,.18f,White,false,Glow);
                s.Box(bay,5.02f,-1.48f,8,.1f,.29f,lagoon);
                Pot(r*14.7f,-4.68f,1.36f);

                // Conveyor rails, indicators and brush carriages.
                s.Box(r*1.58f,.1f,2.9f,.18f,.067f,12.8f,Steel,false,Gloss);
                s.Box(r*1.58f,.137f,2.9f,.056f,.013f,12.8f,cream);
                s.Box(r*2.65f,2.25f,2.9f,.41f,4.5f,.64f,turquoise,true);
                s.Box(r*2.65f,.44f,2.9f,.48f,.76f,.7f,lagoon);
                s.Box(r*2.65f,3.35f,2.54f,.34f,1.08f,.12f,Graphite);
                for(int j=0;j<3;j++)
                    Disc(r*2.65f,3.03f+j*.31f,2.44f,.115f,j==0?Aqua:j==1?Warm:Sun,.08f);
                s.Box(1.99f*r,4.19f,2.61f,.65f,.31f,1.14f,Steel);
                s.Box(1.99f*r,4.18f,2.01f,.49f,.14f,.071f,White,false,Glow);
                s.Box(3.1f*r,KopukHeight(3.1f)-.07f,3,.24f,.16f,14,White,false,Glow);
                for(int j=0;j<6;j++)
                    s.Box(r*2.8f,.074f,-16+j*2.26f,.16f,.025f,1.72f,Aqua,false,Lit);
                for(int j=0;j<3;j++)
                    s.Box(r*.62f,.076f,-13+j*3,1.46f,.02f,.19f,cream,false,Solid,29*r);
            }
            foreach(float z in new[]{-4.71f,8.52f})
            {
                s.Box(0,.09f,z,8.8f,.024f,.69f,Ink);
                for(int i=-26;i<=26;i++)
                    s.Box(i*.166f,.107f,z,.085f,.013f,.64f,Steel,false,Gloss);
                for(int r=-1;r<=1;r+=2)
                    s.Box(0,.104f,z+.34f*r,8.82f,.021f,.052f,Concrete);
            }

            void Disc(float x,float y,float z,float radius,string color,float depth)
            {
                s.Rod(new Vector3(x,y,z+depth),new Vector3(x,y,z),radius,color,radius>.7f?40:16,-1,Lit);
            }

            void Bubble(float x,float y,float z,float radius)
            {
                Disc(x,y,z,radius,White,.17f);
                Disc(x,y,z-.018f,radius*.84f,turquoise,.03f);
                Disc(x-radius*.31f,y+radius*.37f,z-.037f,radius*.23f,White,.03f);
            }
        }

        static float KopukHeight(float x) => 5.82f+.82f*Mathf.Cos(Mathf.PI*x/10);

        // One continuous shell. The dipping eaves follow the wash bays.
        void KopukCanopy(Transform root)
        {
            var points=new List<Vector3>();
            var colors=new List<Color32>();
            var faces=new List<int>();
            void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 tint)
            {
                int n=points.Count;
                points.Add(a); points.Add(b); points.Add(c); points.Add(d);
                for(int k=0;k<4;k++) colors.Add(tint);
                faces.Add(n); faces.Add(n+1); faces.Add(n+2);
                faces.Add(n+2); faces.Add(n+3); faces.Add(n);
            }

            var shell=Hex("FFF2CF");
            var trim=Hex("16BDBA");
            var lip=Hex("08626D");
            var front=Vector3.back*5;
            var rear=Vector3.forward*12.95f;
            var top=Vector3.up*.69f;
            Vector3 Edge(int i) => new Vector3(i*.5f,KopukHeight(i*.5f),0);
            for(int i=-32;i<32;i++)
            {
                var a=Edge(i);
                var b=Edge(i+1);
                Quad(a+front,b+front,b+rear,a+rear,shell);
                Quad(a+front+top,a+rear+top,b+rear+top,b+front+top,trim);
                Quad(a+rear,b+rear,b+rear+top,a+rear+top,shell);
                var low=Vector3.up*.14f;
                var high=Vector3.up*.48f;
                Quad(a+front,a+front+low,b+front+low,b+front,lip);
                Quad(a+front+low,a+front+high,b+front+high,b+front+low,trim);
                Quad(a+front+high,a+front+top,b+front+top,b+front+high,shell);
                var tube=front+low+Vector3.back*.025f;
                s.Rod(a+tube,b+tube,.045f,White,6,-1,Glow);
                if(i%4==0)
                    s.Box(a.x,a.y-.045f,4,.13f,.15f,17.52f,"B5D4C4");
            }
            foreach(int r in new[]{-1,1})
            {
                var edge=Edge(r*32);
                var p=edge+(r>0?front:rear);
                var q=edge+(r>0?rear:front);
                Quad(p,p+top,q+top,q,shell);
                s.Box(edge.x,edge.y+.25f,3.97f,.085f,.23f,17.96f,"16BDBA");
            }
            var mesh=new Mesh{name="Köpük • Dalga çatı"};
            mesh.SetVertices(points);
            mesh.SetColors(colors);
            mesh.SetTriangles(faces,0);
            mesh.RecalculateNormals();
            mesh.UploadMeshData(true);
            var part=new GameObject(mesh.name,typeof(MeshFilter),typeof(MeshRenderer));
            part.transform.SetParent(root,false);
            part.GetComponent<MeshFilter>().sharedMesh=mesh;
            part.GetComponent<MeshRenderer>().sharedMaterial=palette[Solid];
        }
    }
}
