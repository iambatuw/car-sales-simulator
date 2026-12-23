using UnityEngine;

namespace Kiyi
{
    /// <summary>One dynamic mesh per flock. Wing roots and tips follow separate arcs.</summary>
    public sealed class Seabirds
    {
        readonly Material plumage;
        readonly Flock[] flocks;

        public Seabirds(Transform city)
        {
            plumage = new Material(Resources.Load<Shader>("KiyiColor")) { name = "Martı" };
            plumage.SetFloat("_Cull", 0);
            flocks = new[]
            {
                new Flock(city, plumage, TownMap.Centre(0) + new Vector3(0, 11, 8), 5, 19, 16),
                new Flock(city, plumage, new Vector3(0, 9, -238), 7, 37, 19)
            };
        }

        public void Tick(float dt)
        {
            foreach (var flock in flocks) flock.Tick(dt);
        }

        public void Dispose()
        {
            foreach (var flock in flocks) flock.Dispose();
            Object.Destroy(plumage);
        }

        sealed class Flock
        {
            readonly GameObject root;
            readonly Mesh mesh;
            readonly MeshRenderer renderer;
            readonly int count;
            readonly float width, depth;
            readonly Vector3[] points;
            readonly Color32[] tint;
            readonly Color32 white = new Color32(255, 255, 250, 255);
            readonly Color32 silver = new Color32(209, 224, 239, 255);
            readonly Color32 black = new Color32(41, 56, 74, 255);
            readonly Color32 gold = new Color32(255, 173, 46, 255);
            int vertex;
            float clock;
            Vector3 position;
            Quaternion orientation;

            public Flock(Transform city, Material material, Vector3 center, int size, float radius, float radiusZ)
            {
                count = size;
                width = radius;
                depth = radiusZ;
                root = new GameObject("Martılar");
                root.transform.SetParent(city, false);
                root.transform.localPosition = center;
                renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mesh = new Mesh { name = "Martılar" };
                mesh.MarkDynamic();
                points = new Vector3[60 * count];
                tint = new Color32[points.Length];
                Pose();
                var indices = new int[vertex];
                for (int i = 0; i < vertex; i++) indices[i] = i;
                mesh.vertices = points;
                mesh.colors32 = tint;
                mesh.triangles = indices;
                mesh.RecalculateNormals();
                mesh.bounds = new Bounds(Vector3.zero, new Vector3(width + 6, 7, depth + 6) * 2);
                root.AddComponent<MeshFilter>().sharedMesh = mesh;
            }

            public void Dispose()
            {
                Object.Destroy(root);
                Object.Destroy(mesh);
            }

            public void Tick(float dt)
            {
                clock += dt;
                if (!renderer.isVisible) return;
                Pose();
                mesh.SetVertices(points, 0, points.Length, UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
                mesh.RecalculateNormals();
            }

            void Face(Vector3 a, Vector3 b, Vector3 c, Color32 color)
            {
                tint[vertex] = tint[vertex + 1] = tint[vertex + 2] = color;
                points[vertex++] = position + orientation * a;
                points[vertex++] = position + orientation * b;
                points[vertex++] = position + orientation * c;
            }

            void Pose()
            {
                vertex = 0;
                for (int i = 0; i < count; i++)
                {
                    float time = clock + i * 1.73f;
                    float a = clock * (8.4f / width) - i * .22f + .04f * Mathf.Sin(time);
                    float x = width + (i % 3 - 1) * 2.5f;
                    float z = depth + (i % 3 - 1) * 2;
                    float beat = time * (15.3f + .47f * i);
                    float flap = Mathf.SmoothStep(0, 1, .65f + Mathf.Sin(.97f * time));
                    float lift = Mathf.Sin(beat) * flap;
                    float height = time * .79f;
                    position = new Vector3(x * Mathf.Sin(a), (i % 4) * .84f + 1.25f * Mathf.Sin(height)
                        - .045f * lift, z * Mathf.Cos(a));
                    var tangent = new Vector3(x * Mathf.Cos(a), 0, -z * Mathf.Sin(a));
                    tangent.y = Mathf.Cos(height) * width / 8.4f;
                    float bank = -19 - 9 * Mathf.Sin(time * .61f) + 5 * Mathf.Cos(2 * a);
                    orientation = Quaternion.LookRotation(tangent) * Quaternion.Euler(0, 0, bank);
                    Body();
                    float inner = .19f + lift * .62f;
                    float outer = -.16f + Mathf.Sin(beat - .84f) * flap * .90f;
                    Wing(-1, inner, outer);
                    Wing(1, inner, outer);
                }
            }

            void Body()
            {
                var head = new Vector3(0, .055f, .285f);
                var tail = new Vector3(0, .02f, -.27f);
                var back = new Vector3(0, .11f, .035f);
                var belly = new Vector3(0, -.105f, .04f);
                var left = new Vector3(-.095f, 0, .02f);
                var right = new Vector3(.095f, 0, .02f);
                Face(head, back, right, white);
                Face(head, left, back, white);
                Face(head, belly, left, white);
                Face(head, right, belly, white);
                Face(tail, right, back, silver);
                Face(tail, back, left, silver);
                Face(tail, left, belly, white);
                Face(tail, belly, right, white);
                Face(Vector3.zero, new Vector3(.13f, .025f, -.38f), new Vector3(-.13f, .025f, -.38f), white);
                Face(new Vector3(0, .04f, .38f), new Vector3(-.043f, .05f, .22f),
                    new Vector3(.043f, .05f, .22f), gold);
            }

            void Wing(int side, float inner, float outer)
            {
                var leading = new Vector3(0, .03f, .125f);
                var trailing = new Vector3(0, .025f, -.155f);
                var wrist = leading + new Vector3(side * .45f * Mathf.Cos(inner), .45f * Mathf.Sin(inner), .023f);
                var cuff = wrist - Vector3.forward * .232f;
                var tip = wrist + new Vector3(side * .41f * Mathf.Cos(outer), .41f * Mathf.Sin(outer), -.32f);
                var front = Vector3.Lerp(wrist, tip, .63f);
                var rear = Vector3.Lerp(cuff, tip, .58f);
                void Feather(Vector3 p, Vector3 q, Vector3 r, Color32 color)
                {
                    if (side > 0) Face(p, q, r, color);
                    else Face(p, r, q, color);
                }
                Feather(leading, wrist, trailing, white);
                Feather(trailing, wrist, cuff, silver);
                Feather(wrist, front, cuff, white);
                Feather(cuff, front, rear, silver);
                Feather(front, tip, rear, black);
            }
        }
    }
}
