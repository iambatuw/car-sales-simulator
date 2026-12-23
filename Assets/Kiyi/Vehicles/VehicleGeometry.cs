using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Kiyi
{
    // The finish number is read by KiyiAuto.shader. The second channel controls
    // the clear coat, the other two carry local coordinates for tread and plates.
    internal enum Finish { Trim, Paint, Glass, Metal, Lamp, Brake, Reverse, Tread, Plate, Rotor, Windscreen, MeshGrille, SideWindow }

    internal readonly struct Enamel
    {
        internal readonly Color32 colour;
        internal readonly Finish finish;
        internal readonly float polish;
        internal Enamel(int rgb, Finish finish = Finish.Trim, float polish = .13f)
        {
            colour = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
            this.finish = finish;
            this.polish = polish;
        }
    }

    internal static class CoachPalette
    {
        public static readonly Enamel
            Coat = new Enamel(0xffffff, Finish.Paint, .89f),
            Cove = new Enamel(0xdfe3ea, Finish.Paint, .81f),
            Shade = new Enamel(0xbcc2cc, Finish.Paint, .68f),
            Soot = new Enamel(0x101622, Finish.Trim, .04f),
            Seal = new Enamel(0x1a202b, Finish.Trim, .19f),
            Rubber = new Enamel(0x272b33, Finish.Trim, .09f),
            Tread = new Enamel(0x30333a, Finish.Tread, .10f),
            Wall = new Enamel(0x393e46, Finish.Trim, .14f),
            Graphite = new Enamel(0x373f4d, Finish.Trim, .31f),
            Piano = new Enamel(0x172131, Finish.Trim, .82f),
            Tint = new Enamel(0x173447, Finish.SideWindow, .96f),
            Privacy = new Enamel(0x101f30, Finish.SideWindow, .96f),
            Laminated = new Enamel(0x152635, Finish.Windscreen, .96f),
            Honeycomb = new Enamel(0x0d1016, Finish.MeshGrille, .14f),
            Smoke = new Enamel(0x0f2336, Finish.Glass, .88f),
            Mirror = new Enamel(0x8aa4b6, Finish.Metal, .98f),
            Nickel = new Enamel(0x8193a1, Finish.Metal, .74f),
            Silver = new Enamel(0xc8d6da, Finish.Metal, .86f),
            Bright = new Enamel(0xf0f5f2, Finish.Metal, .96f),
            Steel = new Enamel(0x596370, Finish.Metal, .49f),
            Carbon = new Enamel(0x303741, Finish.Metal, .43f),
            Bronze = new Enamel(0xc99b63, Finish.Metal, .72f),
            Persimmon = new Enamel(0xf44b2d, Finish.Trim, .56f),
            Lens = new Enamel(0x6c9fb4, Finish.Glass, .72f),
            Ice = new Enamel(0xc2f3ff, Finish.Lamp, .49f),
            Warm = new Enamel(0xffebbd, Finish.Lamp, .42f),
            Turn = new Enamel(0xff9b32, Finish.Trim, .54f),
            Garnet = new Enamel(0x770e20, Finish.Trim, .65f),
            Ruby = new Enamel(0xd91d29, Finish.Trim, .59f),
            Stop = new Enamel(0xff2331, Finish.Brake, .41f),
            Back = new Enamel(0xe0f3f2, Finish.Reverse, .48f),
            Plate = new Enamel(0xf4f4e9, Finish.Plate, .18f),
            Cream = new Enamel(0xffeac8, Finish.Trim, .65f);
    }

    // Independent patches share vertices across their own smooth surfaces. A new
    // patch at a panel fold or a metal edge creates a crisp change of normal.
    internal sealed class CoachMesh
    {
        internal readonly List<Vector3> points;
        internal readonly List<Vector3> normals;
        internal readonly List<int> indices;
        internal readonly List<Color32> colours;
        internal readonly List<Vector4> uv;

        internal CoachMesh(int estimate)
        {
            points = new List<Vector3>(estimate);
            normals = new List<Vector3>(estimate);
            indices = new List<int>(estimate * 4);
            colours = new List<Color32>(estimate);
            uv = new List<Vector4>(estimate);
        }

        internal int Vertex(Vector3 p, Enamel s, float u = 0, float v = 0)
        {
            int index = points.Count;
            points.Add(p);
            colours.Add(s.colour);
            uv.Add(new Vector4((float)s.finish, s.polish, u, v));
            normals.Add(default);
            return index;
        }

        internal void Triangle(int a, int b, int c, Vector3 outward)
        {
            Vector3 n = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
            float length2 = n.sqrMagnitude;
            if (length2 < 1e-15f) return;
            if (Vector3.Dot(n, outward) < 0)
            {
                (b, c) = (c, b);
                n = -n;
            }
            n *= 1 / Sqrt(length2);
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
            normals[a] += n;
            normals[b] += n;
            normals[c] += n;
        }

        internal void Grid(Enamel s, Vector3 outward, int uSteps, int vSteps, Func<float, float, Vector3> sample)
        {
            int stride = uSteps + 1;
            for (int j = 0; j <= vSteps; j++)
            for (int i = 0; i <= uSteps; i++)
            {
                float u = (float)i / uSteps;
                float v = (float)j / vSteps;
                int p = Vertex(sample(u, v), s, u, v);
                if (j == 0 || i == 0) continue;
                Triangle(p - stride - 1, p - stride, p, outward);
                Triangle(p - stride - 1, p, p - 1, outward);
            }
        }

        internal void Quad(Enamel s, Vector3 outward, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int p = Vertex(a, s, 0, 0);
            Vertex(b, s, 1, 0);
            Vertex(c, s, 1, 1);
            Vertex(d, s, 0, 1);
            Triangle(p, p + 1, p + 2, outward);
            Triangle(p + 2, p + 3, p, outward);
        }

        // A closed convex panel with its own outer bevel and a contrasting inset.
        internal void Bezel(Enamel edge, Enamel face, Vector3 normal, float depth, float inset,
                            params Vector3[] outline)
        {
            Vector3 centre = default;
            foreach (var point in outline) centre += point;
            centre /= outline.Length;
            Vector3 rise = normal * depth;
            int start = points.Count;
            for (int i = 0; i < outline.Length; i++)
                Vertex(Vector3.Lerp(outline[i], centre, inset) + rise, face);
            int middle = Vertex(centre + rise, face);
            for (int i = 0; i < outline.Length; i++)
            {
                int next = (i + 1) % outline.Length;
                Triangle(middle, start + i, start + next, normal);
                var a = outline[i];
                var b = outline[next];
                var towards = normal + (a + b - 2 * centre).normalized * .5f;
                Quad(edge, towards, a, b, points[start + next], points[start + i]);
            }
        }

        internal void Line(Enamel s, Vector3 normal, float thickness, int segments, Func<float, Vector3> path)
        {
            Vector3 a = path(0);
            Vector3 b = path(1f / segments);
            Vector3 prev = a;
            for (int i = 0; i <= segments; i++)
            {
                Vector3 side = Vector3.Cross(b - prev, normal).normalized * (thickness * .5f);
                int p = Vertex(a - side, s);
                Vertex(a + side, s);
                if (i > 0)
                {
                    Triangle(p - 2, p - 1, p, normal);
                    Triangle(p - 1, p + 1, p, normal);
                }
                prev = a;
                a = b;
                if (i < segments - 1) b = path((i + 2f) / segments);
            }
        }

        internal void Dash(Enamel s, Vector3 normal, float thickness, Vector3 a, Vector3 b)
        {
            Vector3 side = Vector3.Cross(b - a, normal).normalized * (thickness * .5f);
            Quad(s, normal, a - side, a + side, b + side, b - side);
        }

        // Swept rectangular section. Kept separate from the surface for railings,
        // spoiler struts and other details which can be viewed from underneath.
        internal void Bar(Enamel s, Vector3 a, Vector3 b, Vector3 across, float width, float depth)
        {
            Vector3 axis = (b - a).normalized;
            Vector3 q = Vector3.Cross(axis, across).normalized;
            Vector3 p = Vector3.Cross(q, axis) * (width * .5f);
            q *= depth * .5f;
            Quad(s, q, a - p + q, b - p + q, b + p + q, a + p + q);
            Quad(s, -q, a - p - q, b - p - q, b + p - q, a + p - q);
            Quad(s, p, a + p - q, b + p - q, b + p + q, a + p + q);
            Quad(s, -p, a - p - q, b - p - q, b - p + q, a - p + q);
            Quad(s, -axis, a - p - q, a - p + q, a + p + q, a + p - q);
            Quad(s, axis, b - p - q, b - p + q, b + p + q, b + p - q);
        }

        // Lathe an open ring between two profiles. If one radius is zero this
        // becomes a cap. The optional longitude is used for tread coordinates.
        internal void Ring(Enamel s, Vector3 origin, Vector3 axis, Vector3 tangent, int steps,
                           float r0, float d0, float r1, float d1, float aspect = 1, float u0 = 0, float u1 = 1)
        {
            Vector3 cross = Vector3.Cross(axis, tangent);
            int start = points.Count;
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                float angle = t * 2 * PI;
                Vector3 dir = Cos(angle) * tangent + Sin(angle) * aspect * cross;
                int a = Vertex(origin + dir * r0 + axis * d0, s, u0, t);
                int b = Vertex(origin + dir * r1 + axis * d1, s, u1, t);
                if (i == 0) continue;
                Vector3 toward = dir * (d1 - d0) + axis * (r0 - r1);
                Triangle(a - 2, b - 2, b, toward);
                Triangle(a - 2, b, a, toward);
            }
            normals[start] = normals[start + steps * 2] = normals[start] + normals[start + steps * 2];
            normals[start + 1] = normals[start + steps * 2 + 1] = normals[start + 1] + normals[start + steps * 2 + 1];
        }

        internal (int vertex, int triangle) Mark() => (points.Count, indices.Count);

        internal void Mirror((int vertex, int triangle) begin)
        {
            int n = points.Count;
            int end = indices.Count;
            int offset = n - begin.vertex;
            for (int i = begin.vertex; i < n; i++)
            {
                Vector3 p = points[i];
                Vector3 normal = normals[i];
                points.Add(new Vector3(-p.x, p.y, p.z));
                normals.Add(new Vector3(-normal.x, normal.y, normal.z));
                colours.Add(colours[i]);
                uv.Add(uv[i]);
            }
            for (int i = begin.triangle; i < end; i += 3)
            {
                indices.Add(offset + indices[i]);
                indices.Add(offset + indices[i + 2]);
                indices.Add(offset + indices[i + 1]);
            }
        }

        internal void AddWheel(CoachMesh source, Vector3 centre, int sign)
        {
            int offset = points.Count;
            for (int i = 0; i < source.points.Count; i++)
            {
                var p = source.points[i];
                var normal = source.normals[i];
                points.Add(centre + new Vector3(p.x * sign, p.y, p.z * sign));
                normals.Add(new Vector3(normal.x * sign, normal.y, normal.z * sign));
                colours.Add(source.colours[i]);
                uv.Add(source.uv[i]);
            }
            foreach (int index in source.indices) indices.Add(index + offset);
        }

        internal Mesh Bake(string name)
        {
            for (int i = 0; i < normals.Count; i++)
                normals[i] = normals[i].sqrMagnitude > .000001f ? normals[i].normalized : Vector3.up;
            var result = new Mesh { name = name };
            result.SetVertices(points);
            result.SetNormals(normals);
            result.SetColors(colours);
            result.SetUVs(0, uv);
            result.SetTriangles(indices, 0);
            result.UploadMeshData(true);
            return result;
        }
    }
}
