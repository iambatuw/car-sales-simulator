using UnityEngine;
using static Kiyi.CitizenStyle;

namespace Kiyi
{
    internal sealed partial class CitizenModel
    {
        Color32 LighterHair => Mix(s.hair, Pearl, s.silver ? .20f : .11f);

        // Tapered sections along a cubic curve produce swept, sculpted strands.
        void Lock(Influence joint, Color32 tint, float width, float depth, Vector3 normal,
            Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            const int slices = 7, n = 8;
            int first = positions.Count;
            for (int j = 0; j <= slices; j++)
            {
                float u = (float)j / slices, v = 1 - u;
                var p = v * v * v * a + 3 * u * v * v * b + 3 * u * u * v * c + u * u * u * d;
                var tangent = (v * v * (b - a) + 2 * u * v * (c - b) + u * u * (d - c)).normalized;
                var across = Vector3.Cross(tangent, normal).normalized;
                normal = Vector3.Cross(across, tangent);
                float scale = .08f + Mathf.Sin(Mathf.PI * u) * .77f + .28f * v;
                int row = positions.Count;
                for (int k = 0; k < n; k++)
                {
                    float angle = k * Circle / n;
                    var pos = p + scale * (Mathf.Sin(angle) * width * across + Mathf.Cos(angle) * depth * normal);
                    var shade = Shade(tint, .83f + .21f * Mathf.Cos(angle) + .05f * Mathf.Sin(u * Mathf.PI));
                    Vertex(pos, shade, joint);
                }
                if (j > 0) Strip(row - n, row, n);
            }
            Seal(first, n, false);
            Seal(positions.Count - n, n, true);
        }

        void Coiffure()
        {
            int type = s.hairdo;
            var dark = Shade(s.hair, .72f);
            var light = LighterHair;
            float w = s.faceWidth;
            int side = s.part;
            bool close = !s.female && (type == 3 || type == 5);
            bool curls = s.female ? type == 4 : type == 2;
            bool bob = s.female && (type == 0 || type == 1 || type == 5);
            const int n = 36, m = 11;
            for (int j = 0; j <= m; j++)
            {
                int row = positions.Count;
                float t = (float)j / m;
                for (int i = 0; i < n; i++)
                {
                    float a = Circle * i / n, front = Mathf.Cos(a), lateral = Mathf.Sin(a);
                    float edge = front > .45f ?
                        1598 + 81 * Mathf.Clamp01((front - .45f) / .35f) + 5 * Mathf.Cos(5 * a) :
                        front > .03f ? 1610 - (front - .03f) * 35 : 1547 + 68 * Mathf.Clamp01((front + .5f) / .53f);
                    if (close && type == 5) edge += 32 * Mathf.Max(0, front);
                    if (bob) edge -= Mathf.Max(0, 1 - Mathf.Abs(front)) * 41;
                    if (s.female && type == 1) edge -= 21 * Mathf.Max(0, front);
                    edge += 6 * lateral * side;
                    float y = edge + (1753 - edge) * Mathf.Sin(t * Mathf.PI * .5f);
                    var section = At(face, y);
                    float lift = close ? 5 : bob ? 13 : 9;
                    float puff = Mathf.Sin(t * Mathf.PI) * (close ? 2 : 9) + lift;
                    if (j == 0) puff = -3;
                    var p = new Vector3(lateral * (section.rx + puff), y + t * lift,
                        section.z + front * (section.rz + puff));
                    float shade = .86f + .12f * t + .06f * Mathf.Sin(a * 9 + t * 2);
                    Vertex(p, j < 2 ? dark : Shade(s.hair, shade), Joint.Head);
                }
                if (j > 0) Strip(row - n, row, n);
            }
            Seal(positions.Count - n, n, true);

            if (bob) LongHair(type);
            if (curls)
            {
                for (int i = 0; i < 14; i++)
                {
                    float a = Circle * i / 14;
                    float x = w * Mathf.Sin(a), z = Mathf.Cos(a);
                    var center = new Vector3(86 * x, 1688 + 8 * Mathf.Sin(i * 3.7f) - 20 * (1 - z), 16 + 93 * z);
                    Oval(Joint.Head, i % 3 == 0 ? light : s.hair, center,
                        new Vector3(29, 36, 30), 9, 6, -17 * x, i * 27, -10 * z);
                    if (i % 2 == 0)
                        Oval(Joint.Head, s.hair, new Vector3(55 * x, 1733, 16 + 59 * z),
                            new Vector3(41, 34, 38), 9, 6, -15 * x, i * 17, -10 * z);
                }
            }
            else if (s.female && (type == 2 || type == 3))
            {
                bool bun = type == 2;
                if (bun)
                {
                    Oval(Joint.Head, dark, new Vector3(0, 1730, -49), new Vector3(48, 28, 45), 12, 6);
                    Oval(Joint.Head, s.hair, new Vector3(0, 1760, -57), new Vector3(56, 47, 53), 14, 9, 10);
                    Lock(Joint.Head, light, 14, 12, Vector3.back, new Vector3(-44, 1742, -68),
                        new Vector3(-59, 1800, -78), new Vector3(28, 1798, -145), new Vector3(48, 1747, -63));
                }
                else
                {
                    Oval(Joint.Hair, s.accent, new Vector3(0, 1634, -102), new Vector3(35, 37, 27), 10, 6);
                    Lock(Joint.Hair, s.hair, 56, 46, Vector3.right, new Vector3(0, 1636, -100),
                        new Vector3(0, 1689, -214), new Vector3(12, 1480, -166), new Vector3(22, 1390, -203));
                    Lock(Joint.Hair, light, 26, 22, Vector3.left, new Vector3(0, 1636, -100),
                        new Vector3(-49, 1665, -228), new Vector3(-40, 1475, -163), new Vector3(0, 1412, -222));
                }
                // The hairband follows the crown from the nape to the hairline.
                var ribbon = new Vector3[29];
                for (int k = 0; k < ribbon.Length; k++)
                {
                    float a = Circle * k / 28;
                    float y = 1660 + 46 * Mathf.Cos(a);
                    var cut = At(face, y);
                    ribbon[k] = new Vector3((cut.rx + 16) * Mathf.Sin(a), y, cut.z + (cut.rz + 17) * Mathf.Cos(a));
                }
                Cord(Joint.Head, s.accent, 6.8f, ribbon, 1, 1, 6);
                for (int i = -1; i <= 1; i += 2)
                {
                    Lock(Joint.Head, s.hair, 9, 8, Vector3.forward, new Vector3(72 * i, 1672, 85),
                        new Vector3(86 * i, 1635, 73), new Vector3(88 * i, 1613, 55), new Vector3(96 * i, 1573, 43));
                }
            }
            else if (s.female && type == 1)
            {
                for (int i = -3; i <= 3; i++)
                {
                    float x = i * 24;
                    Lock(Joint.Head, i % 3 == 0 ? light : s.hair, 23, 20, Vector3.forward,
                        new Vector3(x * .43f, 1744, 37), new Vector3(x, 1736, 102),
                        new Vector3(x + 15, 1695, 145 - Mathf.Abs(i) * 11),
                        new Vector3(x + side * 7, 1652 + Mathf.Abs(i) * 3, 128 - i * i * 3));
                }
            }
            else if (!close)
            {
                // A broken part and overlapping swept locks make the fringe read from the side.
                float fringe = s.female ? 16 : type == 1 ? 0 : type == 4 ? 28 : 45;
                for (int k = 0; k < 3; k++)
                {
                    float back = k * 26;
                    Lock(Joint.Head, k == 1 ? light : s.hair, 32, 28, Vector3.forward,
                        new Vector3(-59 * side * w, 1679 + k * 8, 87 - back),
                        new Vector3(-37 * side * w, 1740 + fringe, 161 - back),
                        new Vector3(73 * side * w, 1630 + fringe + k * 30, 133 - back),
                        new Vector3(99 * side * w, 1637 + k * 14, 36 - back));
                }
                Lock(Joint.Head, s.hair, 23, 20, Vector3.forward,
                    new Vector3(-37 * side, 1694, 89), new Vector3(-91 * side, 1734, 111),
                    new Vector3(-118 * side, 1645, 56), new Vector3(-98 * side, 1614, 29));
            }

            if (!s.female && type == 5) Cap();
            if (s.beard == 1 || s.beard == 2 || s.beard == 3) Beard(s.beard == 3);
            if (s.beard >= 2)
                for (int i = -1; i <= 1; i += 2)
                {
                    float length = s.beard == 4 ? 37 : 34;
                    Cord(Joint.Head, s.brow, s.beard == 4 ? 7.3f : 5.2f, new [] {
                        Skin(1 * i, 1557, 6), Skin(10 * i, 1558, 6),
                        Skin(22 * i, 1556, 6), Skin(31 * i, 1552, 6),
                        Skin(length * i, 1545, 6) }, .53f, .22f, 7);
                }
        }

        void Cap()
        {
            var weave = Tailored || s.silver ? s.leather : s.pants;
            float w = s.faceWidth;
            const int n = 24;
            Band(Joint.Head, Shade(weave, .72f), new Cut(1662, 115 * w, 114, 16),
                new Cut(1682, 120 * w, 120, 16), n, false);
            Ring(new Cut(1681, 120 * w, 119, 16), weave, Joint.Head, n, false);
            Ring(new Cut(1703, 127 * w, 129, 19), weave, Joint.Head, n);
            Ring(new Cut(1724, 122 * w, 118, 7), weave, Joint.Head, n);
            Ring(new Cut(1750, 89 * w, 85, 2), weave, Joint.Head, n);
            Ring(new Cut(1765, 56 * w, 52, 0), Shade(weave, 1.1f), Joint.Head, n);
            int crown = Ring(new Cut(1771, 18 * w, 18, 0), weave, Joint.Head, n);
            Seal(crown, n, true);
            Oval(Joint.Head, Shade(weave, .84f), new Vector3(0, 1666, 114),
                new Vector3(94 * w, 11, 64), 20, 6, 0, 0, 7);
            Oval(Joint.Head, Shade(weave, .75f), new Vector3(0, 1770, 0), new Vector3(10, 5, 10));
        }

        void LongHair(int type)
        {
            float w = s.faceWidth;
            float bottom = type == 0 ? 1375 : type == 1 ? 1494 : 1434;
            // The back curtain is one continuous volume with a curved hem.
            Influence weight = new Influence(Joint.Head, Joint.Hair, .74f);
            int start = Ring(new Cut(bottom, 63 * w, 37, -61), Shade(s.hair, .78f), weight, 20, false);
            Ring(new Cut(bottom + 18, 94 * w, 51, -60), s.hair, weight, 20);
            Ring(new Cut((bottom + 1640) * .5f, 119 * w, 63, -56), s.hair, weight, 20);
            Ring(new Cut(1640, 112 * w, 69, -44), s.hair, Joint.Head, 20);
            Ring(new Cut(1696, 84 * w, 51, -38), s.hair, Joint.Head, 20);
            Seal(start, 20, false);
            Seal(positions.Count - 20, 20, true);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * w;
                float hem = bottom + (side == s.part ? 0 : 24);
                Lock(weight, s.hair, 51, 30, Vector3.right * side,
                    new Vector3(83 * x, 1694, 60), new Vector3(123 * x, 1621, 31),
                    new Vector3(131 * x, 1492, 19), new Vector3(91 * x, hem, 71));
                Lock(weight, LighterHair, 21, 19, Vector3.right * side,
                    new Vector3(74 * x, 1692, 85), new Vector3(107 * x, 1580, 61),
                    new Vector3(120 * x, hem + 45, 73), new Vector3(94 * x, hem + 24, 95));
                Lock(weight, LighterHair, 31, 16, Vector3.back,
                    new Vector3(49 * x, 1693, -71), new Vector3(75 * x, 1621, -111),
                    new Vector3(100 * x, 1492, -113), new Vector3(60 * x, hem + 5, -88));
            }
        }

        void Beard(bool full)
        {
            int n = 29;
            Color32 tint = s.beard == 1 ? Mix(s.skin, s.hair, .55f) : Mix(s.brow, s.hair, .36f);
            for (int j = 0; j < 10; j++)
            {
                float t = j / 9f;
                int row = positions.Count;
                for (int i = 0; i < n; i++)
                {
                    float a = (2f * i / (n - 1) - 1) * 1.44f;
                    float edge = Mathf.Clamp01((Mathf.Abs(a) - .24f) / 1.2f);
                    float high = 1523 + edge * 78 + 6 * Mathf.Sin(edge * Mathf.PI * 2);
                    float low = 1490 + 45 * edge * edge;
                    float y = Mathf.Lerp(low, high, t);
                    var cut = At(face, y);
                    float puff = (full ? 12 : 4) * Mathf.Sin(t * Mathf.PI) + 1.6f;
                    Vector3 pos = new Cut(y, cut.rx + puff, cut.rz + puff, cut.z).Point(a);
                    pos.y -= (1 - t) * (1 - edge) * (full ? 7 : 1);
                    Vertex(pos, Shade(tint, .80f + .19f * t), Joint.Head);
                }
                if (j > 0) Strip(row - n, row, n, false);
            }
        }
    }
}
