using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kiyi
{
    public enum Plant { Palm, Olive, Cypress, Judas, Rose, Amber, Agave }

    // One pair of shared Blender meshes per species. Instance transforms do not own the meshes.
    public sealed class Grove
    {
        readonly Mesh[,] shapes=new Mesh[7,2];
        readonly Material[] leaves=new Material[2];
        readonly HashSet<Mesh> shared=new();
        public bool Owns(Mesh mesh)=>shared.Contains(mesh);

        public Grove()
        {
            using var stream=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Grove").bytes));
            for(int i=0;i<7;i++)
            for(int lod=0;lod<2;lod++)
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
            int n=stream.ReadInt32();
            if(n<3 || n>60000 || n%3!=0) throw new InvalidDataException("Grove • "+type);
            var p=new Vector3[n];
            var normals=new Vector3[n];
            var colors=new Color32[n];
            var indices=new int[n];
            var sums=new Dictionary<Vector3,Vector3>();
            for(int i=0;i<n;i++)
            {
                p[i]=new Vector3(stream.ReadSingle(),stream.ReadSingle(),stream.ReadSingle());
                colors[i]=new Color32(stream.ReadByte(),stream.ReadByte(),stream.ReadByte(),255);
                indices[i]=i;
                if(i%3!=2) continue;
                var normal=Vector3.Cross(p[i-1]-p[i-2],p[i]-p[i-2]).normalized;
                for(int j=i-2;j<=i;j++)
                {
                    normals[j]=normal;
                    sums.TryGetValue(p[j],out var value);
                    sums[p[j]]=value+normal;
                }
            }
            for(int i=0;i<n;i++)
                normals[i]=(normals[i]*.37f+sums[p[i]].normalized*.63f).normalized;
            var mesh=new Mesh {name=type+" • "+level,vertices=p,normals=normals,colors32=colors,triangles=indices};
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
            var levels=new LOD[2];
            for(int i=0;i<2;i++)
            {
                var part=new GameObject(i==0?"Yakın":"Uzak",typeof(MeshFilter),typeof(MeshRenderer));
                part.transform.SetParent(root,false);
                part.GetComponent<MeshFilter>().sharedMesh=shapes[(int)plant,i];
                var r=part.GetComponent<MeshRenderer>();
                r.sharedMaterial=leaves[tree?0:1];
                r.shadowCastingMode=i==0?ShadowCastingMode.TwoSided:ShadowCastingMode.Off;
                r.lightProbeUsage=LightProbeUsage.Off;
                r.reflectionProbeUsage=ReflectionProbeUsage.Off;
                levels[i]=new LOD(tree?(i==0?.18f:.035f):(i==0?.046f:.014f),new Renderer[]{r});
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
