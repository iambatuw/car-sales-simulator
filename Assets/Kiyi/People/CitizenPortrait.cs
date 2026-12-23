using UnityEngine;
using static Kiyi.CitizenStyle;

namespace Kiyi
{
    internal sealed partial class CitizenModel
    {
        readonly Cut[] face = new Cut[15];

        Vector3 Skin(float x, float y, float offset = 0) => new Vector3(x, y, At(face, y).Front(x) + offset);

        void Portrait()
        {
            float w = s.faceWidth;
            float jaw = (s.female ? .88f : 1) * w * s.chin;
            face[0] = new Cut(1489, 15 * jaw, 17, 67);
            face[1] = new Cut(1494, 38 * jaw, 42, 60);
            face[2] = new Cut(1504, 58 * jaw, 61, 53);
            face[3] = new Cut(1522, 76 * jaw, 77, 41);
            face[4] = new Cut(1548, 86 * w, 88, 32);
            face[5] = new Cut(1571, 96 * w, 95, 26);
            face[6] = new Cut(1592, 101 * w, 100, 22);
            face[7] = new Cut(1610, 102 * w, 101, 17);
            face[8] = new Cut(1632, 102 * w, 104, 17);
            face[9] = new Cut(1651, 103 * w, 105, 17);
            face[10] = new Cut(1678, 100 * w, 100, 15);
            face[11] = new Cut(1706, 89 * w, 89, 13);
            face[12] = new Cut(1731, 66 * w, 66, 12);
            face[13] = new Cut(1745, 42 * w, 42, 12);
            face[14] = new Cut(1753, 10 * w, 10, 12);

            var flush = Mix(s.skin, Rose, .29f);
            const int n = 32;
            int first = positions.Count;
            for (int j = 0; j < face.Length; j++)
            {
                int row = positions.Count;
                for (int i = 0; i < n; i++)
                {
                    Vector3 pt = face[j].Point(Circle * i / n);
                    float cheek = Mathf.Clamp01(1 - Mathf.Abs(Mathf.Abs(pt.x) - 60) / 40) *
                        Mathf.Clamp01(1 - Mathf.Abs(pt.y - 1584) / 30);
                    float shade = j < 4 ? .80f + j * .065f : j == 7 ? .935f : j > 9 ? .85f : 1;
                    Color32 tint = Mix(s.skin, flush, pt.z > 55 ? cheek : 0);
                    Vertex(pt, Shade(tint, shade), Joint.Head);
                }
                if (j > 0) Strip(row - n, row, n);
            }
            Seal(first, n, false);
            Seal(positions.Count - n, n, true);

            float nose = (s.female ? .86f : 1) * s.nose;
            Ring(new Cut(1563, 6 * nose, 7, 120), Shade(flush, .76f), Joint.Head, 12, false);
            Ring(new Cut(1568, 14 * nose, 12, 124), Shade(flush, .91f), Joint.Head, 12);
            Ring(new Cut(1573, 16 * nose, 15 * nose, 128), flush, Joint.Head, 12);
            Ring(new Cut(1578, 15 * nose, 16 * nose, 129), Mix(s.skin, flush, .52f), Joint.Head, 12);
            Ring(new Cut(1585, 11 * nose, 15 * nose, 127), Mix(s.skin, flush, .36f), Joint.Head, 12);
            Ring(new Cut(1613, 8 * nose, 10, 118), s.skin, Joint.Head, 12);
            Ring(new Cut(1637, 11 * nose, 8, 112), s.skin, Joint.Head, 12);

            for (int side = -1; side <= 1; side += 2)
            {
                Oval(Joint.Head, Shade(flush, .6f), new Vector3(side * 8 * nose, 1570, 125 + 11 * nose),
                    new Vector3(3.3f, 2, 2.3f), 6, 4, 0, side * 14);
                Oval(Joint.Head, flush, new Vector3(100 * w * side, 1588, 8),
                    new Vector3(19, 34, 17), 10, 6, -side * 12, side * 14);
                Oval(Joint.Head, Shade(flush, .82f), new Vector3((100 * w + 8) * side, 1590, 19),
                    new Vector3(8, 20, 6), 8, 5, -side * 10, side * 15);
                if (s.earrings)
                {
                    float x = (100 * w + 1) * side;
                    Oval(Joint.Head, Gold, new Vector3(x, 1564, 21), new Vector3(6, 6, 5));
                    if (s.part == 1)
                    {
                        var hoop = new Vector3[13];
                        for (int k = 0; k < hoop.Length; k++)
                        {
                            float a = Circle * k / 12;
                            hoop[k] = new Vector3(x + 9 * Mathf.Sin(a), 1553 + 12 * Mathf.Cos(a), 21 + 6 * side * Mathf.Sin(a));
                        }
                        Cord(Joint.Head, Gold, 2, hoop);
                    }
                }
                Eye(side);
            }
            Smile();
            if (s.glasses) Glasses();
        }

        void Eye(int side)
        {
            float w = s.faceWidth;
            float center = 42 * side * w;
            float width = (s.female ? 23 : 22) * w;
            float height = s.female ? 13 : 11.5f;
            Vector3 OnEye(float x, float y, float offset = 0)
            {
                float u = (x - center) / width, v = (y - 1610) / height;
                return Skin(x, y, 3 + 5 * Mathf.Clamp01(1 - u * u - v * v) + offset);
            }

            const int samples = 13;
            var lid = new Vector3[samples];
            var lower = new Vector3[samples];
            for (int j = 0; j < 5; j++)
            {
                int row = positions.Count;
                for (int i = 0; i < samples; i++)
                {
                    float u = 2f * i / (samples - 1) - 1;
                    float arch = Mathf.Sqrt(1.01f - u * u);
                    float v = (j * .5f - 1);
                    float rise = arch * height * v * (v > 0 ? 1.05f : .86f);
                    var point = OnEye(center + u * width, 1610 + side * u * 1.7f + rise);
                    Vertex(point, Shade(Ivory, j == 4 ? .80f : j == 0 ? .91f : 1), Joint.Eyes);
                    if (j == 4) lid[i] = point + Vector3.forward * 1.6f;
                    if (j == 0) lower[i] = point;
                }
                if (j > 0) Strip(row - samples, row, samples, false);
            }

            void Iris(float x, float y, float radius, float z, Color32 color, int steps)
            {
                int middle = Vertex(OnEye(x, y, z), color, Joint.Eyes);
                for (int k = 0; k < steps; k++)
                {
                    float a = Circle * k / steps;
                    float dx = Mathf.Cos(a) * radius * .94f;
                    float dy = Mathf.Sin(a) * radius;
                    var c = Shade(color, 1 - .15f * Mathf.Sin(a));
                    Vertex(OnEye(x + dx, y + dy, z), c, Joint.Eyes);
                }
                for (int k = 0; k < steps; k++) Triangle(middle, middle + 1 + k, middle + 1 + (k + 1) % steps);
            }
            float focus = center - side * 2;
            Iris(focus, 1611, height * .95f, 1.1f, Night, 16);
            Iris(focus, 1611, height * .85f, 2.6f, s.eye, 16);
            Iris(focus, 1612, height * .58f, 3.9f, Night, 12);
            Iris(focus + 3.7f, 1616, 2.8f, 5.1f, Ivory, 8);
            Iris(focus - 3.5f, 1606, 1.25f, 4, Pearl, 6);
            Cord(Joint.Eyes, s.brow, s.female ? 2.5f : 1.9f, lid, .42f, .42f);
            Cord(Joint.Eyes, Shade(s.skin, .69f), 1.28f, lower, .32f, .32f, 4);
            if (s.female)
                Cord(Joint.Eyes, s.brow, 2.2f, new [] { lid[side > 0 ? 10 : 2],
                    Skin(center + side * width, 1616, 5), Skin(center + side * (width + 6), 1619, 5) }, 1, .12f);
            float archHeight = 1640 + s.manner * 3 + s.browAngle;
            Cord(Joint.Brows, s.brow, s.female ? 4 : 5.5f, new []
            {
                Skin(17 * side * w, 1636 - s.browAngle, 4), Skin(26 * side * w, 1638, 5),
                Skin(45 * side * w, archHeight, 5), Skin(58 * side * w, archHeight - 1, 5),
                Skin(72 * side * w, 1635 + 2 * s.browAngle, 5)
            }, .74f, .23f, 7);
        }

        void Smile()
        {
            var lip = Mix(s.skin, Rose, s.female ? .73f : .36f);
            const int count = 15;
            // Intermediate rows follow the lower lip by different amounts so the smile
            // opens into a syllable, showing a thin line of teeth under the upper lip.
            for (int row = 0; row < 6; row++)
            {
                int first = positions.Count;
                for (int i = 0; i < count; i++)
                {
                    float u = 2f * i / (count - 1) - 1;
                    float shape = 1 - u * u;
                    float y = 1542 + u * u * 6 + u * s.part;
                    float x = 29 * s.faceWidth * u * s.smile;
                    float offset, amount;
                    Color32 tint;
                    switch (row)
                    {
                        case 0: offset = -6; amount = 1; tint = lip; break;
                        case 1: offset = -2; amount = 1; tint = Shade(lip, .85f); break;
                        case 2: offset = -1.7f; amount = 1; tint = LipShadow; break;
                        case 3: offset = .9f; amount = .24f; tint = LipShadow; break;
                        case 4: offset = 1; amount = 0; tint = Mathf.Abs(u) < .72f ? Pearl : LipShadow; break;
                        default: offset = 3.8f; amount = 0; tint = Shade(lip, .86f); break;
                    }
                    var point = Skin(x, y + offset * (shape + .035f), 3 + shape * 1.6f);
                    Vertex(point, tint, new Influence(Joint.Head, Joint.Lip, shape * amount));
                }
                if (row > 0) Strip(first - count, first, count, false);
            }
        }

        void Glasses()
        {
            float w = s.faceWidth;
            var frame = s.part > 0 ? Night : Coffee;
            for (int side = -1; side <= 1; side += 2)
            {
                var wire = new Vector3[21];
                for (int k = 0; k < wire.Length; k++)
                {
                    float a = Circle * k / 20;
                    float exponent = s.part > 0 ? .72f : 1;
                    float dx = Mathf.Sign(Mathf.Cos(a)) * Mathf.Pow(Mathf.Abs(Mathf.Cos(a)), exponent);
                    float dy = Mathf.Sign(Mathf.Sin(a)) * Mathf.Pow(Mathf.Abs(Mathf.Sin(a)), exponent);
                    wire[k] = new Vector3(side * w * (46 + 33 * dx), 1609 + 24 * dy + 2 * dx, 128 - 7 * dx);
                }
                Cord(Joint.Head, frame, 2.6f, wire, 1, 1, 6);
                Cord(Joint.Head, frame, 2.9f, new [] { new Vector3(78 * side * w, 1615, 121),
                    new Vector3(96 * side * w, 1615, 106), new Vector3(107 * side * w, 1614, 25),
                    new Vector3(106 * side * w, 1605, -5) });
                Oval(Joint.Head, Gold, new Vector3(83 * side * w, 1615, 121), new Vector3(3, 2.6f, 3), 6, 4);
            }
            Cord(Joint.Head, frame, 2.6f, new [] { new Vector3(-14 * w, 1612, 135),
                new Vector3(-7 * w, 1616, 137), new Vector3(7 * w, 1616, 137), new Vector3(14 * w, 1612, 135) });
        }
    }
}
