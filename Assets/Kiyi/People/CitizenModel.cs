using System.Collections.Generic;
using UnityEngine;
using static Kiyi.CitizenStyle;

namespace Kiyi
{
    /// <summary>
    /// Builds the complete outfit and face in the same neutral pose, in millimetres.
    /// The finished mesh belongs to one citizen. Staging buffers are reused on the main thread.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed partial class CitizenModel
    {
        static readonly CitizenModel table = new CitizenModel();
        readonly List<Vector3> positions = new List<Vector3>(8192);
        readonly List<Color32> colors = new List<Color32>(8192);
        readonly List<BoneWeight> weights = new List<BoneWeight>(8192);
        readonly List<int> indices = new List<int>(40000);
        CitizenStyle s;

        internal static Mesh Make(CitizenStyle style) => table.Build(style);

        Mesh Build(CitizenStyle style)
        {
            s = style;
            positions.Clear();
            colors.Clear();
            weights.Clear();
            indices.Clear();

            Trousers();
            Jacket();
            for (int i = 0; i < 2; i++)
            {
                Arm(i, i * 2 - 1);
                Shoe(i, i * 2 - 1);
            }
            Portrait();
            Coiffure();

            var mesh = new Mesh { name = "Kıyı • " + s.outfit };
            mesh.SetVertices(positions);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices, 0);
            mesh.boneWeights = weights.ToArray();
            mesh.RecalculateNormals();
            return mesh;
        }

        readonly struct Influence
        {
            internal readonly BoneWeight skin;
            public static implicit operator Influence(Joint a) => new Influence(a, a, 0);

            internal Influence(Joint a, Joint b, float amount)
            {
                amount = Mathf.Clamp01(amount);
                bool reverse = amount > .5f;
                skin = new BoneWeight
                {
                    boneIndex0 = (int)(reverse ? b : a), weight0 = reverse ? amount : 1 - amount,
                    boneIndex1 = (int)(reverse ? a : b), weight1 = reverse ? 1 - amount : amount
                };
            }
        }

        // Elliptic horizontal section of the dress form, skewed at the chest, hips and chin.
        readonly struct Cut
        {
            internal readonly float y, rx, rz, x, z;
            internal Cut(float y, float rx, float rz, float z = 0, float x = 0)
            {
                this.y = y; this.rx = rx; this.rz = rz; this.z = z; this.x = x;
            }
            internal Vector3 Point(float angle) => new Vector3(x + rx * Mathf.Sin(angle), y, z + rz * Mathf.Cos(angle));
            internal float Front(float offset) => z + rz * Mathf.Sqrt(Mathf.Max(0, 1 - offset * offset / (rx * rx)));
        }

        static Cut At(Cut[] cuts, float y)
        {
            for (int i = 1; i < cuts.Length; i++)
            {
                var b = cuts[i];
                if (b.y < y) continue;
                var a = cuts[i - 1];
                float k = Mathf.InverseLerp(a.y, b.y, y);
                return new Cut(y, Mathf.Lerp(a.rx, b.rx, k), Mathf.Lerp(a.rz, b.rz, k), Mathf.Lerp(a.z, b.z, k));
            }
            return cuts[cuts.Length - 1];
        }

        int Vertex(Vector3 point, Color32 color, Influence joint)
        {
            positions.Add(point * .001f);
            colors.Add(color);
            weights.Add(joint.skin);
            return positions.Count - 1;
        }

        void Triangle(int a, int b, int c)
        {
            indices.Add(a); indices.Add(b); indices.Add(c);
        }

        void Quad(int a, int b, int c, int d)
        {
            Triangle(a, b, c);
            Triangle(b, d, c);
        }

        void Strip(int a, int b, int count, bool loop = true)
        {
            int limit = loop ? count : count - 1;
            for (int i = 0; i < limit; i++)
            {
                int next = i + 1 == count ? 0 : i + 1;
                Quad(a + i, a + next, b + i, b + next);
            }
        }

        void Seal(int first, int count, bool upper)
        {
            for (int i = 1; i < count - 1; i++)
                if (upper) Triangle(first, first + i, first + i + 1);
                else Triangle(first, first + i + 1, first + i);
        }

        const float Circle = Mathf.PI * 2;
        int Ring(Cut cut, Color32 tint, Influence joint, int n = 14, bool join = true)
        {
            int start = positions.Count;
            for (int i = 0; i < n; i++) Vertex(cut.Point(Circle * i / n), tint, joint);
            if (join) Strip(start - n, start, n);
            return start;
        }

        void Band(Influence joint, Color32 tint, Cut lower, Cut upper, int n = 14, bool closed = true)
        {
            int start = Ring(lower, Shade(tint, .86f), joint, n, false);
            int end = Ring(upper, tint, joint, n);
            if (!closed) return;
            Seal(start, n, false);
            Seal(end, n, true);
        }

        void Oval(Influence joint, Color32 tint, Vector3 center, Vector3 radii,
            int n = 8, int m = 5, float tilt = 0, float turn = 0, float pitch = 0)
        {
            var orientation = Quaternion.Euler(pitch, turn, tilt);
            int low = Vertex(center + orientation * Vector3.down * radii.y, Shade(tint, .80f), joint);
            for (int j = 1; j < m; j++)
            {
                float a = Mathf.PI * j / m;
                float y = -Mathf.Cos(a);
                var c = Shade(tint, .93f + .10f * y);
                var cut = new Cut(y * radii.y, radii.x * Mathf.Sin(a), radii.z * Mathf.Sin(a));
                int first = positions.Count;
                for (int k = 0; k < n; k++)
                    Vertex(center + orientation * cut.Point(Circle * k / n), c, joint);
                if (j > 1) Strip(first - n, first, n);
                else for (int k = 0; k < n; k++) Triangle(low, first + (k + 1) % n, first + k);
            }
            int high = Vertex(center + orientation * Vector3.up * radii.y, tint, joint);
            for (int k = 0; k < n; k++) Triangle(high, high - n + k, high - n + (k + 1) % n);
        }

        // Parallel transport keeps long curved locks, frames and piping free of twists.
        void Cord(Influence joint, Color32 tint, float radius, Vector3[] points,
            float start = 1, float end = 1, int sides = 5)
        {
            Vector3 normal = Vector3.forward;
            int first = positions.Count;
            for (int i = 0; i < points.Length; i++)
            {
                int lo = i == 0 ? 0 : i - 1;
                int hi = i == points.Length - 1 ? i : i + 1;
                var tangent = (points[hi] - points[lo]).normalized;
                if (Mathf.Abs(Vector3.Dot(tangent, normal)) > .98f)
                    normal = Mathf.Abs(tangent.y) < .9f ? Vector3.up : Vector3.right;
                var u = Vector3.Cross(tangent, normal).normalized;
                normal = Vector3.Cross(u, tangent);
                float width = radius * (i == 0 ? start : i == points.Length - 1 ? end : 1);
                int row = positions.Count;
                for (int k = 0; k < sides; k++)
                {
                    float a = Circle * k / sides;
                    var dir = u * Mathf.Sin(a) + normal * Mathf.Cos(a);
                    Vertex(points[i] + dir * width, tint, joint);
                }
                if (i > 0) Strip(row - sides, row, sides);
            }
            Seal(first, sides, false);
            Seal(positions.Count - sides, sides, true);
        }
    }
}
