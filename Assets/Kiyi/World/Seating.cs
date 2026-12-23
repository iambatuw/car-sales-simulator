using System.IO;
using UnityEngine;

namespace Kiyi
{
    static class Seating
    {
        // Each plot owns both meshes. Sites handles their lighting and disposal.
        public static void Place(Transform plot,Material material,Vector3 chair,Vector3 sofa)
        {
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Seating").bytes));
            Add("Çalışma koltuğu",chair);
            Add("Misafir kanepesi",sofa);

            Vector3 ReadVector() => new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());

            void Add(string label,Vector3 offset)
            {
                int count=input.ReadInt32();
                var indices=new int[input.ReadInt32()];
                var positions=new Vector3[count];
                var normals=new Vector3[count];
                var colors=new Color32[count];
                for(int i=0;i<count;i++)
                {
                    positions[i]=ReadVector();
                    normals[i]=ReadVector();
                    colors[i]=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                }
                for(int i=0;i<indices.Length;i++) indices[i]=input.ReadUInt16();
                var mesh=new Mesh{name=label,vertices=positions,normals=normals,colors32=colors};
                mesh.SetIndices(indices,MeshTopology.Triangles,0);
                mesh.UploadMeshData(true);
                var item=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
                item.transform.SetParent(plot,false);
                item.transform.localPosition=offset;
                item.GetComponent<MeshFilter>().sharedMesh=mesh;
                item.GetComponent<MeshRenderer>().sharedMaterial=material;
            }
        }
    }
}
