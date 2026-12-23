using UnityEngine;
using UnityEngine.Rendering;

namespace Kiyi
{
    // Two groups orbit the harbour and fountain. The same three small meshes are shared
    // by every bird and all motion uses the game clock, including shutter and pause stops.
    internal sealed class CoastGulls
    {
        readonly Transform[] body = new Transform[6], left = new Transform[6], right = new Transform[6];
        readonly Transform roost;
        float time;

        internal CoastGulls(Transform parent)
        {
            roost = new GameObject("Martılar").transform;
            roost.SetParent(parent, false);
            var owner = roost.gameObject.AddComponent<TownResources>();
            var finish = owner.Keep(new Material(Resources.Load<Shader>("KiyiColor")) { name = "Martı tüyü" });
            finish.SetFloat("_Smoothness", .04f);
            finish.SetFloat("_Cull", 0);
            var cloud = new Color32(248, 244, 220, 255);
            var silver = new Color32(189, 210, 220, 255);
            var ink = new Color32(46, 62, 79, 255);
            var amber = new Color32(255, 172, 65, 255);
            var bird = owner.Keep(new Mesh
            {
                name = "Martı",
                vertices = new[]
                {
                    new Vector3(0,.103f,.14f), new Vector3(0,-.092f,.11f), new Vector3(-.123f,.034f,.075f),
                    new Vector3(.123f,.034f,.075f), new Vector3(0,.086f,.389f), new Vector3(0,.153f,.266f),
                    new Vector3(-.164f,.014f,-.437f), new Vector3(.164f,.014f,-.437f)
                },
                colors32 = new[] { cloud, cloud, silver, silver, amber, cloud, cloud, cloud },
                triangles = new[] { 0,5,2, 0,3,5, 5,4,2, 5,3,4, 2,4,1, 1,4,3, 0,2,6, 0,7,3, 6,7,0, 1,6,2, 1,3,7, 1,7,6 }
            });
            bird.RecalculateNormals();
            bird.UploadMeshData(true);

            Mesh Wing(int sign)
            {
                var mesh = owner.Keep(new Mesh
                {
                    name = "Kanat",
                    vertices = new[]
                    {
                        new Vector3(.036f * sign,.027f,-.151f), new Vector3(.038f * sign,.041f,.116f),
                        new Vector3(.478f * sign,.137f,.207f), new Vector3(.532f * sign,.101f,-.042f),
                        new Vector3(.978f * sign,-.053f,-.179f), new Vector3(.827f * sign,.012f,.032f)
                    },
                    colors32 = new[] { cloud, cloud, silver, cloud, ink, ink },
                    triangles = sign > 0 ? new[] { 0,1,2, 0,2,3, 3,2,5, 3,5,4 } : new[] { 2,1,0, 3,2,0, 5,2,3, 4,5,3 }
                });
                mesh.RecalculateNormals();
                mesh.UploadMeshData(true);
                return mesh;
            }

            Transform Piece(Transform joint, Mesh mesh)
            {
                var obj = new GameObject(mesh.name);
                obj.transform.SetParent(joint, false);
                obj.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = obj.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = finish;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                return obj.transform;
            }

            var a = Wing(-1);
            var b = Wing(1);
            for (int i = 0; i < body.Length; i++)
            {
                body[i] = Piece(roost, bird);
                left[i] = Piece(body[i], a);
                right[i] = Piece(body[i], b);
            }
        }

        internal void Tick(float dt, Vector3 player)
        {
            time += dt;
            bool visible = player.z < 81 && Mathf.Abs(player.x) < 168;
            if (roost.gameObject.activeSelf != visible) roost.gameObject.SetActive(visible);
            if (!visible) return;
            for (int i = 0; i < body.Length; i++)
            {
                bool park = i < 2;
                float t = time * (park ? .391f : .224f) + i * .42f;
                float radius = park ? 13.9f + i * 1.724f : 37 + i * 2.128f;
                float wingbeats = time * (12.4f + i * .327f) + 2.85f * i;
                float flap = 30 * Mathf.Sin(wingbeats) * Mathf.Clamp01(2.42f * Mathf.Sin(t * 3.7f));
                var p = new Vector3(Mathf.Sin(t) * radius, (park ? 15.32f : 12) + i * 1.613f + Mathf.Sin(t * 2.29f),
                    (park ? -60 : -246) + (park ? radius : 22) * Mathf.Cos(t));
                var f = new Vector3(Mathf.Cos(t) * radius, 2.29f * Mathf.Cos(t * 2.29f), -(park ? radius : 22) * Mathf.Sin(t));
                body[i].SetPositionAndRotation(p, Quaternion.LookRotation(f) * Quaternion.Euler(0, 0, park ? -21 : -9));
                left[i].localRotation = Quaternion.Euler(0, 0, -flap);
                right[i].localRotation = Quaternion.Euler(0, 0, flap);
            }
        }
    }
}
