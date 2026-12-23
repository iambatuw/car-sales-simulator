using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random = System.Random;

namespace Kiyi
{
    /// <summary>All coordinates are metres in the town transform. The coast is south (-Z).</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class CityArt
    {
        static Material night;

        public static void Build(Transform parent,Grove grove)
        {
            var town = new GameObject("Kıyıkent");
            town.transform.SetParent(parent, false);
            new Builder(town.AddComponent<TownResources>(),grove).Generate();
            SetNight(0f);
        }

        public static void SetNight(float amount01)
        {
            if (night) night.SetColor("_EmissionColor", new Color(1.15f, .56f, .19f) * Mathf.Clamp01(amount01));
        }

        const int Asphalt = 0x414E61, Cloud = 0xFFF7E4, Cream = 0xFFEAC8, Limestone = 0xE2D2B9;
        const int Sun = 0xFFC067, Coral = 0xFF8359, Brick = 0xC65839, Tile = 0xE16A43;
        const int Timber = 0xB26C45, Copper = 0xB88351, Gold = 0xE6B45C, Iron = 0x283B4C;
        const int Ink = 0x102236, Blue = 0x245374, Sky = 0x7BB9CD, Lagoon = 0x208582;
        const int Seafoam = 0x47E4CE, Leaf = 0x308D71, Pine = 0x1F6556, Lime = 0x9ABB58;
        const int Grass = 0x86B76D, Myrtle = 0x418D59, Rose = 0xE95B82;

        static int Mix(int a, int b, int weight)
        {
            int other = 100 - weight;
            return (((a >> 16) * other + (b >> 16) * weight) / 100 << 16)
                | ((((a >> 8) & 255) * other + ((b >> 8) & 255) * weight) / 100 << 8)
                | (((a & 255) * other + (b & 255) * weight) / 100);
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector3 Radial(float angle, float radius) => V(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
        const float Tau = Mathf.PI * 2;
        static readonly Vector3 Up = Vector3.up;

        sealed partial class Builder
        {
            readonly TownResources owner;
            readonly Grove grove;
            readonly Material surface;
            readonly Batch b = new Batch(32768);   // silhouette, broad colours, shadows
            readonly Batch d = new Batch(32768);   // near trim, furniture and other fine details
            readonly Batch e = new Batch(8192);    // windows and lamps
            readonly Random rng = new Random(3549);
            GameObject block;
            int cx, cz;

            public Builder(TownResources owner,Grove grove)
            {
                this.owner = owner;
                this.grove = grove;
                surface = Material("KiyiColor", "Kireç ve kiremit");
                surface.SetFloat("_Smoothness", .18f);
                night = Material("KiyiColor", "Akşam ışıkları");
                night.SetFloat("_Smoothness", .38f);
            }

            Material Material(string resource, string title)
            {
                return owner.Keep(new Material(Resources.Load<Shader>(resource)) { name = title });
            }

            float Range(float min, float max) => min + (max - min) * (float)rng.NextDouble();
            int Pick(int[] options) => options[rng.Next(options.Length)];
            bool Chance(int percent) => rng.Next(100) < percent;

            public void Generate()
            {
                Streets();
                for (int z = -180; z <= 180; z += 60)
                for (int x = -180; x <= 180; x += 60)
                {
                    if (Reserved(x, z)) continue;
                    StartBlock($"Ada {x}, {z}", x, z);
                    if (x == 0 && z == 60) Park(true);
                    else if ((x == 0 && z == -60) || (x == 120 && z == 0)
                          || (x == -120 && z == -120) || (x == -180 && z == 120)) Park(false);
                    else if (x == -60 && z == 120) Courtyard();
                    else Neighbourhood();
                    StreetFurniture();
                    FinishBlock();
                }
                Seafront();
                Horizon();
            }

            static bool Reserved(int x, int z) =>
                (x == 0 && (z == 0 || z == -120)) ||
                (x == -120 && z == 60) || (x == 120 && z == 120) ||
                (x == -60 && z == -60) || (x == 60 && (z == 0 || z == -60)) ||
                (Mathf.Abs(x) == 120 && z == -180);

            void StartBlock(string title, int x = 0, int z = 0)
            {
                block = new GameObject(title);
                block.transform.SetParent(owner.transform, false);
                cx = x;
                cz = z;
                Frame();
            }

            // Front = local -Z. Sides 0, 1, 2, 3 face south, west, north, east.
            void Frame(float x = 0, float z = 0, int side = 0)
            {
                float yaw = side * (Mathf.PI / 2);
                Orient(x, z, Mathf.RoundToInt(Mathf.Cos(yaw)), Mathf.RoundToInt(Mathf.Sin(yaw)));
            }

            void Orient(float x, float z, float c, float s)
            {
                b.Set(cx + x, cz + z, c, s);
                d.Set(cx + x, cz + z, c, s);
                e.Set(cx + x, cz + z, c, s);
            }

            // Many static box shapes share one block object. No physics on paving or lane paint.
            void Solid(float x, float y, float z, float w, float h, float depth)
            {
                var col = block.AddComponent<BoxCollider>();
                col.center = b.Point(V(x, y, z));
                col.size = b.Size(w, h, depth);
            }

            void FinishBlock(bool horizon = false)
            {
                b.Draw(owner, block.transform, surface, !horizon);
                e.Draw(owner, block.transform, night, false);
                var trim = d.Draw(owner, block.transform, surface, false, "İnce işçilik");
                if (trim && !horizon)
                {
                    var lod = trim.gameObject.AddComponent<LODGroup>();
                    lod.SetLODs(new[] { new LOD(.32f, new Renderer[] { trim }) });
                    lod.localReferencePoint = V(cx, 5, cz);
                    lod.size = 28;
                }
            }
        }

        /// <summary>Builds hard-edged geometry in a movable horizontal frame. Buffers are reused for every block.</summary>
        sealed class Batch
        {
            readonly List<Vector3> vertices, normals;
            readonly List<Color32> colors;
            readonly List<int> indices;
            float ox, oz, c = 1, s;

            public Batch(int capacity)
            {
                vertices = new List<Vector3>(capacity);
                normals = new List<Vector3>(capacity);
                colors = new List<Color32>(capacity);
                indices = new List<int>(capacity * 2);
            }

            public void Set(float x, float z, float cos, float sin)
            {
                ox = x;
                oz = z;
                c = cos;
                s = sin;
            }

            public Vector3 Point(Vector3 p) => V(ox + p.x * c + p.z * s, p.y, oz + p.z * c - p.x * s);
            public Vector3 Size(float w, float h, float depth) =>
                V(Mathf.Abs(w * c) + Mathf.Abs(depth * s), h, Mathf.Abs(depth * c) + Mathf.Abs(w * s));

            public MeshRenderer Draw(TownResources owner, Transform parent, Material mat, bool cast, string name = null)
            {
                if (vertices.Count == 0) return null;
                var obj = new GameObject(name ?? mat.name);
                obj.transform.SetParent(parent, false);
                var mesh = owner.Keep(new Mesh { name = obj.name });
                if (vertices.Count > 65534) mesh.indexFormat = IndexFormat.UInt32;
                mesh.SetVertices(vertices);
                mesh.SetNormals(normals);
                mesh.SetColors(colors);
                mesh.SetTriangles(indices, 0, true);
                mesh.UploadMeshData(true);
                obj.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = obj.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = mat;
                renderer.shadowCastingMode = cast ? ShadowCastingMode.On : ShadowCastingMode.Off;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                vertices.Clear();
                normals.Clear();
                indices.Clear();
                colors.Clear();
                return renderer;
            }

            void Vertex(Vector3 p, Vector3 n, int rgb)
            {
                vertices.Add(Point(p));
                normals.Add(V(c * n.x + s * n.z, n.y, c * n.z - s * n.x));
                colors.Add(new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255));
            }

            public void Tri(Vector3 a, Vector3 b, Vector3 c, int rgb)
            {
                var normal = Vector3.Cross(b - a, c - a).normalized;
                int k = vertices.Count;
                Vertex(a, normal, rgb);
                Vertex(b, normal, rgb);
                Vertex(c, normal, rgb);
                indices.Add(k);
                indices.Add(k + 1);
                indices.Add(k + 2);
            }

            // With two colors, vertices a,d are the lower edge and b,c the upper edge.
            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int top, int lower = -1)
            {
                var n = Vector3.Cross(b - a, d - a).normalized;
                int k = vertices.Count;
                int bottom = lower < 0 ? top : lower;
                Vertex(a, n, bottom);
                Vertex(b, n, top);
                Vertex(c, n, top);
                Vertex(d, n, bottom);
                indices.Add(k);
                indices.Add(k + 1);
                indices.Add(k + 2);
                indices.Add(k);
                indices.Add(k + 2);
                indices.Add(k + 3);
            }

            public void Wall(float x, float y, float z, float w, float h, int rgb, int lower = -1)
            {
                float l = x - w / 2, r = x + w / 2, a = y - h / 2, b = y + h / 2;
                Quad(V(l, a, z), V(l, b, z), V(r, b, z), V(r, a, z), rgb, lower);
            }

            public void Floor(float x, float y, float z, float w, float depth, int rgb, int far = -1)
            {
                float l = x - w / 2, r = x + w / 2, a = z - depth / 2, b = z + depth / 2;
                Quad(V(l, y, a), V(l, y, b), V(r, y, b), V(r, y, a), far < 0 ? rgb : far, rgb);
            }

            public void Box(float x, float y, float z, float w, float h, float depth, int rgb, int lower = -1)
            {
                float l = x - w / 2, r = x + w / 2, a = z - depth / 2, b = z + depth / 2;
                float bottom = y - h / 2;
                var sw = V(l, bottom, a);
                var nw = V(l, bottom, b);
                var se = V(r, bottom, a);
                var ne = V(r, bottom, b);
                var up = Up * h;
                Quad(sw, sw + up, se + up, se, rgb, lower);
                Quad(se, se + up, ne + up, ne, rgb, lower);
                Quad(ne, ne + up, nw + up, nw, rgb, lower);
                Quad(nw, nw + up, sw + up, sw, rgb, lower);
                Quad(sw + up, nw + up, ne + up, se + up, rgb);
                Quad(sw, se, ne, nw, lower < 0 ? rgb : lower);
            }

            public void Post(float x, float y, float z, float h, float bottom, float top, int rgb, int sides = 8)
            {
                Rod(V(x, y, z), V(x, y + h, z), bottom, top, rgb, sides, true);
            }

            public void Rod(Vector3 start, Vector3 end, float ra, float rb, int rgb, int sides = 5, bool cap = false)
            {
                var up = (end - start).normalized;
                var right = Vector3.Cross(up, Mathf.Abs(up.z) > .9f ? Vector3.right : Vector3.forward).normalized;
                var forward = Vector3.Cross(right, up);
                var a = start + right * ra;
                var b = end + right * rb;
                float dot = Mathf.Cos(Tau / sides), turn = Mathf.Sin(Tau / sides);
                var unit = right;
                for (int i = 0; i < sides; i++)
                {
                    var next = unit * dot + forward * turn;
                    forward = forward * dot - unit * turn;
                    unit = next;
                    var d = start + next * ra;
                    var c = end + next * rb;
                    if (rb > .0001f) Quad(a, b, c, d, rgb);
                    else Tri(a, b, d, rgb);
                    if (cap)
                    {
                        Tri(start, a, d, rgb);
                        if (rb > .0001f) Tri(end, c, b, rgb);
                    }
                    a = d;
                    b = c;
                }
            }
        }
    }
}
