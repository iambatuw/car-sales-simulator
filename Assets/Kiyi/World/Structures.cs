using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kiyi
{
    // Each site is merged into a handful of meshes, including the custom sign lettering.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    sealed class Structures
    {
        sealed class Surface
        {
            public readonly List<Vector3> points=new List<Vector3>();
            public readonly List<Color32> colors=new List<Color32>();
            public readonly List<int> faces=new List<int>();

            public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 color)
            {
                int i=points.Count;
                points.Add(a); points.Add(b); points.Add(c); points.Add(d);
                for(int j=0;j<4;j++) colors.Add(color);
                faces.Add(i); faces.Add(i+1); faces.Add(i+2);
                faces.Add(i+2); faces.Add(i+3); faces.Add(i);
            }

            public Mesh Bake(string name)
            {
                var mesh=new Mesh {name=name, indexFormat=points.Count>65535 ? IndexFormat.UInt32 : IndexFormat.UInt16};
                mesh.SetVertices(points);
                mesh.SetColors(colors);
                mesh.SetTriangles(faces,0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                mesh.UploadMeshData(true);
                return mesh;
            }
        }

        sealed class Letter
        {
            public Vector2[] vertices;
            public int[] triangles;
            public float width;
        }

        static Dictionary<char,Letter> letters;
        static void LoadLetters()
        {
            if(letters!=null) return;
            letters=new Dictionary<char,Letter>();
            using var bin=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("SignLetters").bytes));
            while(bin.BaseStream.Position<bin.BaseStream.Length)
            {
                char ch=(char)bin.ReadInt32();
                var l=new Letter{width=bin.ReadSingle(),vertices=new Vector2[bin.ReadInt32()],triangles=new int[bin.ReadInt32()]};
                for(int i=0;i<l.vertices.Length;i++) l.vertices[i]=new Vector2(bin.ReadSingle(),bin.ReadSingle());
                for(int i=0;i<l.triangles.Length;i++) l.triangles[i]=bin.ReadInt32();
                letters[ch]=l;
            }
        }

        public const int Solid=0, Lit=1, Gloss=2, Window=3, Glow=4, Tile=5;
        readonly Surface[] surfaces={new(),new(),new(),new(),new(),new(),new(),new()};
        readonly Dictionary<string,Color32> colors=new Dictionary<string,Color32>();
        readonly Transform root;
        readonly Material[] palette;
        public Structures(Transform root,Material[] palette)
        {
            this.root=root; this.palette=palette;
            LoadLetters();
        }

        Color32 Tint(string code)
        {
            if(!colors.TryGetValue(code,out var c)) colors.Add(code,c=Palette.Hex(code));
            return c;
        }

        public void Box(float x,float y,float z,float w,float h,float d,string tint,bool solid=false,int mat=0,float angle=0)
        {
            var t=surfaces[mat];
            var c=Tint(tint);
            var o=new Vector3(x,y,z);
            var rot=Quaternion.Euler(0,angle,0);
            Vector3 a=rot*Vector3.right*(w*.5f), b=Vector3.up*h*.5f, f=rot*Vector3.forward*(d*.5f);
            t.Quad(o-a-b-f,o-a+b-f,o+a+b-f,o+a-b-f,c);
            t.Quad(o+a-b+f,o+a+b+f,o-a+b+f,o-a-b+f,c);
            t.Quad(o-a+b-f,o-a+b+f,o+a+b+f,o+a+b-f,c);
            t.Quad(o+a-b-f,o+a-b+f,o-a-b+f,o-a-b-f,c);
            t.Quad(o+a-b-f,o+a+b-f,o+a+b+f,o+a-b+f,c);
            t.Quad(o-a-b+f,o-a+b+f,o-a+b-f,o-a-b-f,c);
            if(solid) Collider(o,new Vector3(w,h,d),angle);
        }

        public void Dome(Vector3 origin,Vector3 size,string color)
        {
            Vector3 Point(int slice,int row)
            {
                float a=slice*Mathf.PI/10,b=row*Mathf.PI/14;
                return origin+Vector3.Scale(size,new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b)));
            }
            for(int i=0;i<20;i++)
            for(int j=0;j<7;j++)
                surfaces[Gloss].Quad(Point(i,j),Point(i,j+1),Point(i+1,j+1),Point(i+1,j),Tint(color));
        }

        public void Collider(Vector3 pos,Vector3 size,float angle=0)
        {
            if(angle==0)
            {
                var box=root.gameObject.AddComponent<BoxCollider>();
                box.center=pos; box.size=size;
            }
            else
            {
                var go=new GameObject("Kenar");
                go.transform.SetParent(root,false);
                go.transform.SetLocalPositionAndRotation(pos,Quaternion.Euler(0,angle,0));
                go.AddComponent<BoxCollider>().size=size;
            }
        }

        public void Rod(Vector3 a,Vector3 b,float radius,string tint,int sides=10,float end=-1,int mat=0)
        {
            var dir=(b-a).normalized;
            var u=Vector3.Cross(dir,Mathf.Abs(dir.x)>.98f?Vector3.up:Vector3.right).normalized;
            var v=Vector3.Cross(dir,u);
            var c=Tint(tint);
            if(end<0) end=radius;
            var s=surfaces[mat];
            Vector3 p=u;
            for(int i=1;i<=sides;i++)
            {
                float q=i*2*Mathf.PI/sides;
                var n=u*Mathf.Cos(q)+v*Mathf.Sin(q);
                s.Quad(a+p*radius,a+n*radius,b+n*end,b+p*end,c);
                s.Quad(b,b+p*end,b+n*end,b,c);
                s.Quad(a,a+n*radius,a+p*radius,a,c);
                p=n;
            }
        }

        public void Sign(string value,float x,float y,float z,float height,string code,float max=40,float angle=0,int mat=Lit)
        {
            var s=surfaces[mat];
            var rot=Quaternion.Euler(0,angle,0);
            var center=new Vector3(x,y,z);
            var c=Tint(code);
            float width=0;
            foreach(char ch in value) if(letters.TryGetValue(ch,out var l)) width+=l.width+.033f;
            float h=Math.Min(height,max/Math.Max(.01f,width)), offset=-width*.5f;
            foreach(char ch in value)
            {
                if(!letters.TryGetValue(ch,out var l)) continue;
                int start=s.points.Count;
                foreach(var v in l.vertices)
                {
                    s.points.Add(center+rot*new Vector3((offset+v.x)*h,(v.y-.5f)*h,0));
                    s.colors.Add(c);
                }
                for(int j=0;j<l.triangles.Length;j+=3)
                {
                    s.faces.Add(start+l.triangles[j]);s.faces.Add(start+l.triangles[j+2]);s.faces.Add(start+l.triangles[j+1]);
                }
                offset+=l.width+.033f;
            }
        }

        public void Finish()
        {
            for(int i=0;i<surfaces.Length;i++)
            {
                if(surfaces[i].points.Count==0) continue;
                var part=new GameObject(palette[i].name);
                part.transform.SetParent(root,false);
                var filter=part.AddComponent<MeshFilter>();
                filter.sharedMesh=surfaces[i].Bake(root.name+" "+palette[i].name);
                var renderer=part.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=palette[i];
                if(i==Window || i==Glow) renderer.shadowCastingMode=ShadowCastingMode.Off;
            }
        }
    }
}
