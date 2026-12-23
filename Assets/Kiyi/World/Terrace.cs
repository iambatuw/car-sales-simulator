using UnityEngine;

namespace Kiyi
{
    // A single Blender mesh is instanced across the three courtyards.
    public sealed class Terrace
    {
        readonly Mesh furniture;
        readonly Material enamel;
        public Terrace(Transform city)
        {
            var data=Resources.Load<TextAsset>("Patio").bytes;
            int count=data.Length/15;
            var p=new Vector3[count];
            var rgb=new Color32[count];
            var indices=new int[count];
            using(var reader=new System.IO.BinaryReader(new System.IO.MemoryStream(data)))
                for(int i=0;i<count;i++)
                {
                    p[i]=new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                    rgb[i]=new Color32(reader.ReadByte(),reader.ReadByte(),reader.ReadByte(),255);
                    indices[i]=i;
                }
            furniture=new Mesh{name="Kıyı • Teras",vertices=p,colors32=rgb,triangles=indices};
            furniture.RecalculateNormals();
            furniture.UploadMeshData(true);
            enamel=new Material(Resources.Load<Shader>("KiyiColor"));
            enamel.SetFloat("_Cull",0);
            for(int i=0;i<3;i++)
            {
                var obj=new GameObject("Teras • "+TownMap.Places[i],typeof(MeshFilter),typeof(MeshRenderer),typeof(BoxCollider));
                obj.transform.SetParent(city,false);
                obj.transform.position=TownMap.Centre(i)+(i==0?new Vector3(13.1f,.058f,3.4f):new Vector3(16.9f,.058f,2.9f));
                obj.GetComponent<MeshFilter>().sharedMesh=furniture;
                obj.GetComponent<MeshRenderer>().sharedMaterial=enamel;
                var box=obj.GetComponent<BoxCollider>();
                box.center=Vector3.up*.54f;
                box.size=new Vector3(2.7f,1.08f,1.05f);
            }
        }

        public void Dispose()
        {
            Object.Destroy(furniture);
            Object.Destroy(enamel);
        }
    }
}
