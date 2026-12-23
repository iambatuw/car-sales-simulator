using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kiyi
{
    public enum Plant { Palm, Olive, Cypress, Judas, Rose, Amber, Agave }

    // Shared Blender meshes by species and detail level. Instance transforms do not own the meshes.
    public sealed class Grove
    {
        readonly Mesh[,] shapes=new Mesh[7,3];
        readonly Material[] leaves=new Material[2];
        readonly HashSet<Mesh> shared=new();
        public bool Owns(Mesh mesh)=>shared.Contains(mesh);

        static int Levels(Plant type) => type is Plant.Olive or Plant.Cypress or Plant.Judas ? 3 : 2;

        public Grove()
        {
            using var stream=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Grove").bytes));
            for(int i=0;i<7;i++)
            for(int lod=0;lod<Levels((Plant)i);lod++)
            {
                var mesh=Read(stream,(Plant)i,lod);
                shapes[i,lod]=mesh;
                shared.Add(mesh);
            }
            for(int j=0;j<2;j++)
            {
                var mat=leaves[j]=new Material(Resources.Load<Shader>("KiyiColor"));
                mat.SetFloat("_Cull",0);
                mat.SetFloat("_Wind",j==0?.082f:.023f);
                mat.SetFloat("_Smoothness",.055f);
            }
        }

        static Mesh Read(BinaryReader stream,Plant type,int level)
        {
            int n=stream.ReadInt32(), count=stream.ReadInt32();
            if(n<3 || n>300000 || count<3 || count>600000 || count%3!=0)
                throw new InvalidDataException("Grove • "+type);
            var p=new Vector3[n];
            var colors=new Color32[n];
            var indices=new int[count];
            for(int i=0;i<n;i++)
            {
                p[i]=new Vector3(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
                colors[i]=new Color32(stream.ReadByte(),stream.ReadByte(),stream.ReadByte(),255);
            }
            for(int i=0;i<count;i++)
            {
                indices[i]=stream.ReadInt32();
                if((uint)indices[i]>=n) throw new InvalidDataException("Grove index • "+type);
            }
            var mesh=new Mesh
            {
                name=type+" • "+level,
                indexFormat=n>65535?IndexFormat.UInt32:IndexFormat.UInt16,
                vertices=p,colors32=colors,triangles=indices
            };
            mesh.RecalculateNormals();
            mesh.UploadMeshData(true);
            return mesh;
        }

        public void Place(Transform parent,Plant plant,Vector3 position,float size=1,float stretch=1)
        {
            bool tree=(int)plant<4;
            var root=new GameObject(plant.ToString()).transform;
            root.SetParent(parent,false);
            root.localPosition=position;
            root.localScale=new Vector3(size,size*stretch,size);
            root.localRotation=Quaternion.Euler(0,position.x*77+position.z*39,0);
            var group=root.gameObject.AddComponent<LODGroup>();
            var levels=new LOD[Levels(plant)];
            for(int i=0;i<levels.Length;i++)
            {
                var part=new GameObject(i==0?"Yakın":i==levels.Length-1?"Uzak":"Orta",typeof(MeshFilter),typeof(MeshRenderer));
                part.transform.SetParent(root,false);
                part.GetComponent<MeshFilter>().sharedMesh=shapes[(int)plant,i];
                var r=part.GetComponent<MeshRenderer>();
                r.sharedMaterial=leaves[tree?0:1];
                r.shadowCastingMode=i==0?ShadowCastingMode.TwoSided:ShadowCastingMode.Off;
                r.lightProbeUsage=LightProbeUsage.Off;
                r.reflectionProbeUsage=ReflectionProbeUsage.Off;
                float threshold=levels.Length==3 ? (i==0?.96f:i==1?.36f:.08f)
                    : tree ? (i==0?.18f:.035f) : (i==0?.046f:.014f);
                levels[i]=new LOD(threshold,new Renderer[]{r});
            }
            group.SetLODs(levels);
            group.RecalculateBounds();
        }

        public void Dispose()
        {
            foreach(var mesh in shared) Object.Destroy(mesh);
            foreach(var mat in leaves) Object.Destroy(mat);
        }
    }
}
