using System.Collections.Generic;
using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Structures;

namespace Kiyi
{
    public sealed partial class Sites
    {
        const string Wood="C98A55", DarkWood="8C523C", Steel="869FAB", Sky="72D5EB", Lawn="63AD73";
        readonly Transform world;
        readonly Grove grove;
        Transform planting;
        readonly Material[] palette;
        readonly Transform[] plots = new Transform[9];
        readonly List<Transform> brushes = new List<Transform>();
        readonly Pennants[] pennants = new Pennants[3];
        float breeze;
        Structures s;
        public Sites(Transform world,Business game,Grove grove)
        {
            this.world=world;
            this.grove=grove;
            var shader=Resources.Load<Shader>("KiyiColor");
            var glass=Resources.Load<Shader>("KiyiGlass");
            palette = new [] {
                new Material(shader){name="Mimari"},
                new Material(shader){name="Tabela"},
                new Material(shader){name="Cila"},
                new Material(glass){name="Cam"},
                new Material(shader){name="Aydınlatma"},
                new Material(shader){name="Kare"},
                new Material(shader){name="Dama"},
                new Material(shader){name="Baklava"}
            };
            for(int i=0;i<3;i++)
            {
                palette[Tile+i].SetFloat("_TileStyle",i+1);
                palette[Tile+i].SetFloat("_Smoothness",.57f);
            }
            palette[Gloss].SetFloat("_Smoothness",.74f);
            palette[Gloss].SetFloat("_Metallic",.2f);
            palette[Window].SetColor("_BaseColor",Alpha("93D6ED",.16f));
            for(int i=0;i<plots.Length;i++) Build(i,game);
            SetNight(0);
        }

        public void Dispose()
        {
            foreach(var mat in palette) Object.Destroy(mat);
            foreach(var plot in plots)
                if(plot) foreach(var f in plot.GetComponentsInChildren<MeshFilter>(true)) if(!grove.Owns(f.sharedMesh)) Object.Destroy(f.sharedMesh);
        }

        public void SetNight(float night)
        {
            palette[Lit].SetColor("_EmissionColor",new Color(.07f,.1f,.1f)*(.38f+night*2.1f));
            palette[Glow].SetColor("_EmissionColor",new Color(1,.92f,.68f)*(.32f+night*1.3f));
        }

        public void Tick(float dt)
        {
            for(int i=0;i<brushes.Count;i++) brushes[i].Rotate(0,dt*(i%2==0?145:-145),0);
            breeze+=dt;
            for(int i=0;i<pennants.Length;i++) pennants[i]?.Wave(breeze);
        }

        System.Action<Transform> drawMonitor;
        public void BindMonitors(System.Action<Transform> draw)
        {
            drawMonitor=draw;
            for(int i=0;i<3;i++) drawMonitor(plots[i]);
        }

        public void Build(int index,Business game,Decor preview=null)
        {
            if(plots[index])
            {
                var old=plots[index].gameObject;
                old.SetActive(false);
                foreach(var f in old.GetComponentsInChildren<MeshFilter>(true)) if(!grove.Owns(f.sharedMesh)) Object.Destroy(f.sharedMesh);
                Object.Destroy(old);
            }
            var t=plots[index]=new GameObject(TownMap.Places[index]).transform;
            t.SetParent(world,false);
            t.position=TownMap.Centre(index);
            planting=t;
            s=new Structures(t,palette);
            if(index<3)
            {
                Showroom(index,game,preview??game.styles[index]);
                Storefront(index,t);
                drawMonitor?.Invoke(t);
            }
            else if(index<5) Villa(index,game.Owns(index));
            else if(index==TownMap.Market) Market(game.MarketOpen);
            else if(index==TownMap.Race) Race();
            else if(index==TownMap.Wash) KopukShop(t);
            else PistonShop(t);
            s.Finish();
            if(index<3)
            {
                var lighting=new MaterialPropertyBlock();
                lighting.SetVector("_Interior",new Vector4(t.position.x,t.position.z,9+index*2.95f,14+index*1.5f));
                foreach(Transform part in t)
                    if(part.TryGetComponent<MeshRenderer>(out var renderer))
                        renderer.SetPropertyBlock(lighting);
            }
            s=null;
        }

        void Storefront(int index,Transform plot)
        {
            float half=9+index*2.95f, h=4.15f+.52f*index;
            string trim=index==0?Aqua:index==1?Sun:Gold;

            // The projecting timber-lined porch frames the existing office sign.
            s.Box(0,3.49f,3.61f,4.36f,.28f,2.64f,Ink);
            s.Box(0,3.62f,3.61f,4.44f,.065f,2.72f,trim,false,Lit);
            s.Box(0,3.345f,3.61f,4.15f,.035f,2.5f,DarkWood);
            for(int j=-9;j<=9;j++)
                s.Box(j*.21f,3.31f,3.62f,.166f,.06f,2.42f,Wood);
            s.Box(0,3.27f,2.52f,3.92f,.045f,.09f,Ivory,false,Glow);
            s.Box(0,.067f,3.94f,2.85f,.018f,2.08f,Night);
            for(int j=0;j<3;j++)
                s.Box((j-1)*.32f,.081f,3.94f,.21f,.01f,.86f,j==2?Sun:Aqua,false,Lit,22);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.72f;
                s.Box(x,1.67f,4.55f,.47f,3.29f,.47f,Ink,true);
                for(int j=-1;j<=1;j++)
                    s.Box(x+j*.137f,1.7f,4.3f,.1f,3.16f,.13f,j==0?DarkWood:Wood);
                s.Box(x,.225f,4.52f,.55f,.36f,.59f,Graphite);
                s.Box(x,.418f,4.52f,.56f,.035f,.6f,trim,false,Lit);
                s.Box(x-side*.235f,1.85f,4.268f,.055f,2.85f,.08f,trim,false,Lit);
                s.Rod(new Vector3(x,3.65f,2.58f),new Vector3(x,h-.04f,4.72f),.036f,Steel,8);
                s.Box(side*2.28f,h-.075f,3.68f,.09f,.22f,.09f,Steel);
                s.Box(side*(half+.55f),h-.075f,3.68f,.09f,.22f,.09f,Steel);

                // Raised ribs break up the blank ends of the fascia.
                for(int j=0;j<10;j++)
                    s.Box(side*(half+1.8f-j*.29f),h+.95f,3.49f,.12f,1.47f,.21f,Graphite,false,Gloss,side*24);
                float sill=side*(half*.5f+.74f);
                s.Box(sill,.36f,4.84f,half-1.48f,.048f,.26f,trim,false,Lit);
                for(int j=0;j<3+index;j++)
                {
                    float pane=side*(1.45f+(half-1.45f)*(j+.5f)/(3+index));
                    Logo(pane,1.55f,4.91f,.26f);
                    s.Box(pane,h-.145f,4.15f,.68f,.1f,.32f,Graphite);
                    s.Box(pane,h-.209f,4.15f,.56f,.04f,.23f,Ivory,false,Glow);
                }
                Flowers(side*(half-3.48f),trim);
            }
            pennants[index]=new Pennants(plot,palette[Lit],s,half,h);
        }

        void Flowers(float x,string trim)
        {
            const float z=4.14f;
            s.Box(x,.27f,z,2.38f,.42f,.75f,Ink,true);
            s.Box(x,.33f,z,2.5f,.31f,.84f,Wood);
            s.Box(x,.48f,z,2.55f,.08f,.88f,Ivory);
            s.Box(x,.525f,z,2.41f,.025f,.76f,DarkWood);
            s.Box(x,.171f,z-.42f,2.44f,.04f,.042f,trim,false,Lit);
            for(int j=0;j<4;j++)
                grove.Place(planting,j%3==0?Plant.Amber:Plant.Rose,new Vector3(x-.9f+.60f*j,.52f,z),.82f+.12f*(j%2));
        }

        // Both swags share a single dynamic mesh. The cord stays pinned, while
        // each cloth strip bends progressively further towards its free tip.
        sealed class Pennants
        {
            readonly Mesh mesh;
            readonly MeshRenderer renderer;
            readonly Vector3[] rest,vertices;
            readonly int count;

            public Pennants(Transform plot,Material material,Structures site,float half,float h)
            {
                var root=new GameObject("Flamalar");
                root.transform.SetParent(plot,false);
                renderer=root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=material;
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                mesh=new Mesh{name="Kıyı flamaları"};
                mesh.MarkDynamic();
                root.AddComponent<MeshFilter>().sharedMesh=mesh;
                int span=Mathf.RoundToInt((half-1.3f)/.85f);
                count=2*span;
                rest=new Vector3[count*10];
                vertices=new Vector3[rest.Length];
                var colors=new Color32[rest.Length];
                var indices=new int[count*18];
                int[] faces={0,1,2,2,1,3,2,3,4};
                Vector3 Anchor(float t,int side) =>
                    new Vector3(side*Mathf.Lerp(2.28f,half+.55f,t),h-.14f-1.67f*t*(1-t),3.68f);
                for(int j=0;j<count;j++)
                {
                    int side=j<span?1:-1;
                    float t=(float)(j%span)/span;
                    var a=Anchor(t,side);
                    var b=Anchor(t+1f/span,side);
                    site.Rod(a,b,.016f,Graphite,5);
                    var mid=(a+b)*.5f;
                    var edge=(b-a)*.377f;
                    int start=j*10;
                    rest[start]=mid-edge;
                    rest[start+1]=mid+edge;
                    rest[start+2]=mid-edge*.51f-Vector3.up*.36f;
                    rest[start+3]=mid+edge*.51f-Vector3.up*.36f;
                    rest[start+4]=mid-Vector3.up*.71f;
                    Color32 tint=Hex(j%4==0?Sun:j%4==2?White:Aqua);
                    for(int k=0;k<10;k++) colors[start+k]=tint;
                    for(int k=0;k<9;k++)
                    {
                        indices[j*18+k]=start+faces[k];
                        indices[j*18+17-k]=start+5+faces[k];
                    }
                }
                Wave(0,true);
                mesh.colors32=colors;
                mesh.triangles=indices;
                mesh.RecalculateNormals();
                mesh.bounds=new Bounds(new Vector3(0,h-.7f,3.68f),new Vector3(2*half+2,2,1));
            }

            public void Wave(float time,bool initial=false)
            {
                if(!initial && !renderer.isVisible) return;
                for(int j=0;j<count;j++)
                {
                    int start=j*10;
                    float phase=time*3.4f+rest[start].x*1.7f;
                    float bend=.18f+.25f*Mathf.Sin(phase);
                    float tip=bend+.22f*Mathf.Sin(phase-.92f);
                    var fold=new Vector3(0,1-Mathf.Cos(bend),-Mathf.Sin(bend))*.36f;
                    vertices[start]=rest[start];
                    vertices[start+1]=rest[start+1];
                    vertices[start+2]=rest[start+2]+fold;
                    vertices[start+3]=rest[start+3]+fold;
                    vertices[start+4]=rest[start+4]+fold+new Vector3(0,1-Mathf.Cos(tip),-Mathf.Sin(tip))*.35f;
                    for(int k=0;k<5;k++) vertices[start+5+k]=vertices[start+k];
                }
                mesh.vertices=vertices;
                if(!initial) mesh.RecalculateNormals();
            }
        }

        void Pot(float x,float z,float scale=1)
        {
            Vector3 pos=new Vector3(x,.045f,z);
            s.Rod(pos,pos+Vector3.up*(.55f*scale),.28f*scale,"E4E6DA",8,.38f*scale);
            s.Rod(pos+Vector3.up*.55f*scale,pos+Vector3.up*.61f*scale,.38f*scale,Wood,10);
            grove.Place(planting,Plant.Agave,pos+Vector3.up*.58f*scale,scale);
        }

        void Palm(float x,float z,float scale)
        {
            grove.Place(planting,Plant.Palm,new Vector3(x,.04f,z),scale);
        }

        void Gardens()
        {
            for(int i=-1;i<2;i+=2)
            {
                float x=20.5f*i;
                s.Box(x,.19f,1.4f,2.4f,.34f,32,Ivory,true);
                s.Box(x,.39f,1.4f,2.1f,.12f,31.8f,Lawn);
                for(int j=0;j<4;j++)
                {
                    var kind=j==1?(i==1?Plant.Judas:Plant.Olive):Plant.Palm;
                    grove.Place(planting,kind,new Vector3(x,.42f,-12+j*9),j==1?.87f:.93f+.14f*(j%2));
                }
                for(int j=0;j<27;j++)
                {
                    var a=new Vector3(x+.40f*Mathf.Sin(4.8f*j),.445f,-14+j*1.17f);
                    grove.Place(planting,j%5==2?Plant.Agave:j%4<2?Plant.Rose:Plant.Amber,a,1.18f+.13f*Mathf.Sin(j*3.6f));
                }
            }
        }

        void Logo(float x,float y,float z,float scale)
        {
            for(int j=0;j<3;j++)
                s.Rod(new Vector3(x+(j*.46f-.64f)*scale,y-.49f*scale,z),
                      new Vector3(x+(j*.46f-.23f)*scale,y+.49f*scale,z),.164f*scale,j==2?Sun:Aqua,4,-1,Lit);
        }

        void Board(int i,bool owned)
        {
            var point=TownMap.Board(i)-TownMap.Centre(i);
            float x=point.x,z=point.z;
            string accent=owned?Aqua:Sun;
            // A timber easel sits beside the approach, clear of the central walkway.
            foreach(int side in new[]{-1,1})
            {
                s.Box(x+side*1.19f,1.02f,z,.13f,1.98f,.16f,DarkWood,true);
                s.Box(x+side*1.19f,.13f,z,.23f,.24f,.58f,Ink);
            }
            s.Box(x,1.36f,z,2.84f,1.25f,.19f,Ink,true);
            s.Box(x,2,z,2.94f,.095f,.27f,accent);
            s.Box(x,.76f,z,2.94f,.075f,.22f,DarkWood);
            s.Box(x,1.25f,z-.108f,2.55f,.027f,.025f,accent);
            s.Sign(owned?"MÜLKÜM":"SATILIK",x,1.6f,z-.136f,.31f,Ivory,2.53f);
            string subtitle=i<3 ? Property.All[i].slots+" ARAÇ" : Property.All[i].size+" M2";
            s.Sign(subtitle,x,1.01f,z-.136f,.18f,White);
        }

        void Pylon(float x,float z,string top,string bottom,string accent)
        {
            using var input=new System.IO.BinaryReader(new System.IO.MemoryStream(Resources.Load<TextAsset>("Pylon").bytes));
            Color32 trim=Hex(accent);
            AddPanel("Emaye",palette[Gloss]);
            AddPanel("Işık",palette[Glow]);

            // Local coordinates match the two preview faces in Tools/Models/pylon.py.
            for(int side=-1;side<=1;side+=2)
            {
                int angle=side<0?0:180;
                s.Sign(top,x,5.89f,z+side*.365f,.8f,"FFF1CB",2.77f,angle,Glow);
                s.Sign(bottom,x,4.435f,z+side*.317f,.48f,accent,2.49f,angle,Glow);
                for(int i=0;i<3;i++)
                {
                    float y=1.17f+i*1.14f;
                    s.Collider(new Vector3(x+side*(.295f+.152f*(y-.6f)),y,z),new Vector3(.51f,1.14f,.46f));
                }
            }
            s.Collider(new Vector3(x,.33f,z),new Vector3(2.1f,.6f,1.06f));
            s.Collider(new Vector3(x,4.4f,z),new Vector3(3.21f,1.05f,.61f));
            s.Collider(new Vector3(x,6,z),new Vector3(3.76f,1.98f,.71f));

            Vector3 ReadVector() => new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());

            void AddPanel(string name,Material material)
            {
                int count=input.ReadInt32();
                var indices=new int[input.ReadInt32()];
                var vertices=new Vector3[count];
                var normals=new Vector3[count];
                var colors=new Color32[count];
                for(int i=0;i<count;i++)
                {
                    vertices[i]=ReadVector();
                    normals[i]=ReadVector();
                    var c=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                    colors[i]=c.r==0x47 && c.g==0xE4 && c.b==0xCE ? trim : c;
                }
                for(int i=0;i<indices.Length;i++) indices[i]=input.ReadUInt16();
                var mesh=new Mesh{name=top+" "+name,vertices=vertices,normals=normals,colors32=colors};
                mesh.SetIndices(indices,MeshTopology.Triangles,0);
                mesh.UploadMeshData(true);
                var panel=new GameObject(mesh.name,typeof(MeshFilter),typeof(MeshRenderer));
                panel.transform.SetParent(planting,false);
                panel.transform.localPosition=new Vector3(x,0,z);
                panel.GetComponent<MeshFilter>().sharedMesh=mesh;
                panel.GetComponent<MeshRenderer>().sharedMaterial=material;
            }
        }

        void Pavement(float w,float z,float d,string baseColor,int pattern)
        {
            s.Box(0,.04f,z,w,.02f,d,baseColor,false,Tile+pattern);
        }
    }
}
