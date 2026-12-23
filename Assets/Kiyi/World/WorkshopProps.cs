using System.IO;
using UnityEngine;
using static Kiyi.Structures;

namespace Kiyi
{
    public sealed partial class Sites
    {
        // Blender exports the service displays, wash equipment and animated brush
        // in that order. Each plot owns its meshes, including both rotating copies.
        void WorkshopProps(Transform root,bool wash)
        {
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("WorkshopProps").bytes));
            if(wash) Skip();
            Add(wash?"Köpük • Basınç ünitesi":"Piston • Jant ve süspansiyon",palette[Gloss]);
            if(!wash) return;

            brushes.Clear();
            long start=input.BaseStream.Position;
            for(int side=-1;side<=1;side+=2)
            {
                input.BaseStream.Position=start;
                var brush=Add("Döner fırça",palette[Solid]);
                brush.localPosition=new Vector3(1.99f*side,0,2.42f);
                brushes.Add(brush);
            }

            void Skip()
            {
                int count=input.ReadInt32();
                input.BaseStream.Seek(count*15L,SeekOrigin.Current);
            }

            Transform Add(string name,Material material)
            {
                int count=input.ReadInt32();
                var vertices=new Vector3[count];
                var colors=new Color32[count];
                var indices=new int[count];
                for(int i=0;i<count;i++)
                {
                    vertices[i]=new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
                    colors[i]=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                    indices[i]=i;
                }
                var mesh=new Mesh{name=name,vertices=vertices,colors32=colors,triangles=indices};
                mesh.RecalculateNormals();
                mesh.UploadMeshData(true);
                var part=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
                part.transform.SetParent(root,false);
                part.GetComponent<MeshFilter>().sharedMesh=mesh;
                part.GetComponent<MeshRenderer>().sharedMaterial=material;
                return part.transform;
            }
        }
    }
}
