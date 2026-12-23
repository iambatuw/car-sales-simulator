using UnityEngine;
using static Kiyi.CitizenStyle;

namespace Kiyi
{
    internal sealed partial class CitizenModel
    {
        bool Tailored => s.outfit == Outfit.Blazer;
        bool Open => Tailored || s.outfit == Outfit.Varsity || s.outfit == Outfit.Worker;
        bool Tucked => Tailored || s.outfit == Outfit.Polo || s.outfit == Outfit.Breton;
        float Width => (s.female ? 143 : 157) + 18 * s.shape + 24 * s.fullness;
        float HipWidth => 2 * s.hip + 4;
        float Depth => 92 + 19 * s.shape + 16 * s.fullness;

        void Trousers()
        {
            float w = HipWidth, d = Depth, belt = Width + 4;
            var cloth = s.pants;
            var seam = Shade(cloth, .72f);
            var high = Shade(cloth, 1.12f);
            const int pieces = 24;
            var hips = Joint.Hips;
            // The seat and both legs share a continuous seam through the stride.
            int start = positions.Count;
            for (int row = 0; row < 2; row++)
            {
                var cut = row == 0 ? new Cut(868, w - 1, d + 3, -3) : new Cut(918, w, d + 5, -7);
                for (int j = 0; j < pieces; j++)
                {
                    float a = Circle * j / pieces;
                    var thigh = j < pieces / 2 ? Joint.ThighR : Joint.Thigh;
                    float influence = Mathf.Abs(Mathf.Sin(a)) * (row == 0 ? .58f : .24f);
                    Vertex(cut.Point(a), cloth, new Influence(hips, thigh, influence));
                }
            }
            Strip(start, start + pieces, pieces);
            Ring(new Cut(951, (w + belt) * .5f, d + 1, -4), cloth, hips, pieces);
            Ring(new Cut(969, belt + 1, d + 1, -2), cloth, hips, pieces);
            int end = Ring(new Cut(1002, belt - 4, d - 3), seam, hips, pieces);
            Seal(end, pieces, true);
            if (Tucked && !Tailored)
            {
                Band(hips, s.leather, new Cut(969, belt + 6, d + 7, -3),
                    new Cut(1003, belt + 6, d + 6), pieces);
                Oval(hips, Gold, new Vector3(0, 987, d + 5), new Vector3(32, 17, 7), 10, 5);
                Oval(hips, s.leather, new Vector3(0, 987, d + 9), new Vector3(21, 10, 6));
                for (int i = -1; i <= 1; i += 2)
                {
                    float x = i * 75;
                    Cord(hips, high, 6.5f, new [] {
                        new Vector3(x, 965, d - 8), new Vector3(x, 985, d - 4), new Vector3(x, 1007, d - 9) });
                }
            }

            int left = 0, right = 0;
            for (int i = 0; i < 2; i++)
            {
                int sign = 2 * i - 1;
                float x = sign * s.hip;
                float thick = s.hip / 92;
                float cuff = (Tailored ? 60 : 54) * thick;
                var knee = Joint.Knee + i;
                var thigh = Joint.Thigh + i;
                var shade = Shade(cloth, .93f);
                const int n = 16;
                Cut Leg(float y, float rx, float rz, float z) => new Cut(y, rx * thick, rz * thick, z, x);

                int ankle = Ring(Leg(102, 49, 48, 0), seam, knee, n, false);
                Ring(Leg(120, cuff, 57, 2), shade, knee, n);
                Ring(Leg(159, cuff + 1, 58, -1), cloth, knee, n);
                Ring(Leg(192, cuff - 2, 56, -2), shade, knee, n);
                Ring(Leg(335, 63, 70, -8), cloth, knee, n);
                Ring(Leg(395, 65, 71, -7), cloth, knee, n);
                Ring(Leg(463, 61, 65, -2), shade, new Influence(knee, thigh, .08f), n);
                Ring(Leg(500, 63, 66, 1), cloth, new Influence(knee, thigh, .35f), n);
                Ring(Leg(530, 65, 69, 3), high, new Influence(knee, thigh, .65f), n);
                Ring(Leg(580, 68, 74, 2), cloth, new Influence(knee, thigh, .92f), n);
                Ring(Leg(654, 74, 80, 3), cloth, thigh, n);
                Ring(Leg(774, 86, 94, 5), cloth, thigh, n);
                int top = Ring(Leg(825, 88, 98, 2), cloth, new Influence(thigh, hips, .16f), n);
                if (i == 0) left = top;
                else right = top;
                for (int k = 0; k < 12; k++)
                {
                    int leg = (k + (i == 0 ? 6 : 14)) % n;
                    int waist = k + (i == 0 ? 12 : 0);
                    Quad(top + leg, top + (leg + 1) % n, start + waist, start + (waist + 1) % pieces);
                }
                Seal(ankle, n, false);
                if (!Tailored)
                    Band(knee, high, Leg(116, cuff + 4, 61, 1), Leg(150, cuff + 5, 61, 1), n);
            }
            for (int k = 0; k < 4; k++)
                Quad(right + 10 + k, right + 11 + k, left + 6 - k, left + 5 - k);
            Triangle(right + 14, start, left + 2);
            Triangle(right + 10, left + 6, start + 12);
        }

        void Shoe(int i, int side)
        {
            var bone = Joint.Foot + i;
            float x = s.hip * side, size = s.female ? .94f : 1;
            var sole = Tailored ? Night : Pearl;
            var shoe = Tailored ? s.leather : s.outfit == Outfit.Varsity ? s.top : s.shirt;
            var trim = Tailored ? Shade(s.leather, .68f) : s.outfit == Outfit.Worker ? s.leather : s.pants;
            const int n = 16;
            int Last(float y, float wide, float longAxis, float offset, float rise, Color32 color, bool link = true)
            {
                int start = positions.Count;
                for (int j = 0; j < n; j++)
                {
                    float a = Circle * j / n;
                    float p = Mathf.Cos(a), t = Mathf.Sin(a);
                    float foot = Mathf.Sign(t) * Mathf.Pow(Mathf.Abs(t), .70f);
                    float toe = Mathf.Max(0, p);
                    var pos = new Vector3(x + size * (wide * foot * (1 + .12f * p) - side * toe * 6),
                        y + toe * toe * rise, (p * longAxis + offset) * size);
                    Vertex(pos, color, bone);
                }
                if (link) Strip(start - n, start, n);
                return start;
            }
            int soleBase = Last(0, 53, 130, 52, 4, Shade(sole, .65f), false);
            Last(5, 58, 136, 53, 5, sole);
            Last(20, 58, 137, 53, 6, sole);
            int welt = Last(25, 56, 135, 52, 6, sole);
            Seal(soleBase, n, false);
            Seal(welt, n, true);

            Last(21, 56, 134, 52, 5, Shade(shoe, .65f), false);
            Last(43, 57, 134, 52, 2, shoe);
            Last(69, 55, 119, 43, -7, shoe);
            Last(88, 50, 85, 15, -3, shoe);
            Last(116, 48, 58, -1, -6, trim);
            int collar = Last(132, 46, 49, -1, -6, trim);
            Seal(collar, n, true);
            if (Tailored)
            {
                Cord(bone, trim, 6, new [] { new Vector3(x - 49, 68, 92), new Vector3(x - 28, 82, 97),
                    new Vector3(x, 90, 99), new Vector3(x + 28, 82, 97), new Vector3(x + 49, 68, 92) });
                return;
            }
            for (int k = 0; k < 3; k++)
            {
                float y = 78 + 9 * k, z = (124 - 15 * k) * size;
                Cord(bone, trim, 3, new [] { new Vector3(x - 28, y - 4, z),
                    new Vector3(x, y + 3, z + 4), new Vector3(x + 28, y - 4, z) });
            }
            Cord(bone, trim, 6, new [] { new Vector3(x + side * 46, 75, -52),
                new Vector3(x + side * 55, 48, 14), new Vector3(x + side * 58, 59, 59) }, .6f, .5f);
        }

        readonly Cut[] torso = new Cut[12];
        static Influence Chest(float y) => new Influence(Joint.Hips, Joint.Spine, Mathf.InverseLerp(977, 1080, y));

        void Jacket()
        {
            float w = Width, d = Depth, h = HipWidth, pad = Open ? 8 : 0;
            float bust = s.female ? 12 : 0, collar = s.female ? 56 : 62;
            float hem = Tailored ? 897 : Tucked ? 995 : 923;
            float girth = Tucked && !Open ? w + 1 : Mathf.Max(h, w + 3) + pad + 6;
            float hemDepth = Tucked && !Open ? d + 1 : d + pad + 12;
            float sh = s.shoulder;
            torso[0] = new Cut(hem, girth, hemDepth, -3);
            torso[1] = new Cut(hem + 13, girth + 3, hemDepth + 3, -3);
            torso[2] = new Cut(1024, w + pad + (Tucked ? 7 : 17), d + pad + 6, 2);
            torso[3] = new Cut(1096, w + pad - (s.female ? 9 : 2), d + pad - 3 + 16 * s.fullness, 3 + 13 * s.fullness);
            torso[4] = new Cut(1184, w + pad + 2, d + pad + 11 * s.fullness, 2 + 8 * s.fullness);
            torso[5] = new Cut(1255, w + pad + 15, d + pad + 7 + bust, 4 + bust * .5f);
            torso[6] = new Cut(1308, sh + pad - 6, d + pad + 9 + bust, 1 + bust * .5f);
            torso[7] = new Cut(1354, sh + pad + 1, d + pad - 3, -2);
            torso[8] = new Cut(1385, sh + 1, d - 17 + pad, -5);
            torso[9] = new Cut(1409, sh - 20, 77, -5);
            torso[10] = new Cut(1431, 105, 65, -3);
            torso[11] = new Cut(1444, collar + 3, 57);

            const int n = 28;
            int bottom = positions.Count;
            for (int i = 0; i < torso.Length; i++)
            {
                float shade = i == 0 ? .77f : i < 5 ? .93f : i == 10 ? 1.04f : i == 11 ? .90f : 1;
                Ring(torso[i], Shade(s.top, shade), Chest(torso[i].y), n, i > 0);
            }
            Seal(bottom, n, false);
            Seal(positions.Count - n, n, true);

            if (s.striped)
            {
                int count = s.outfit == Outfit.Breton ? 6 : 2;
                for (int k = 0; k < count; k++)
                {
                    float y = count == 2 ? 1266 + k * 40 : 1072 + k * 53;
                    Stripe(y, y + (count == 2 && k == 0 ? 30 : 13), count == 2 && k == 0 ? s.accent : Ivory);
                }
            }
            if (s.outfit == Outfit.Crew)
                Stripe(hem + 1, hem + 29, Shade(s.top, .81f));
            if (s.outfit == Outfit.Varsity)
            {
                Stripe(hem + 1, hem + 10, Shade(s.top, .81f));
                Stripe(hem + 10, hem + 18, Ivory);
                Stripe(hem + 18, hem + 29, Shade(s.top, .81f));
                // Two-tone embroidered diamond on the breast.
                Panel(1244, 111, 115, Ivory, 8, false);
                Panel(1285, 79, 147, Ivory, 8, true);
                Panel(1326, 111, 115, Ivory, 8, true);
                Panel(1255, 111, 115, s.accent, 12, false);
                Panel(1285, 90, 136, s.accent, 12, true);
                Panel(1315, 111, 115, s.accent, 12, true);
            }

            var tan = Shade(s.skin, .76f);
            Ring(new Cut(1401, collar + 4, 54), tan, Joint.Spine, 16, false);
            Ring(new Cut(1446, collar - 1, 51), Shade(s.skin, .90f), Joint.Spine, 16);
            Ring(new Cut(1478, collar - 5, 51, 3), Shade(s.skin, .86f), new Influence(Joint.Spine, Joint.Head, .5f), 16);
            Ring(new Cut(1535, collar + 1, 57, 8), tan, Joint.Head, 16);

            var tee = Open ? s.shirt : s.top;
            if (!Tailored && s.outfit != Outfit.Polo && s.outfit != Outfit.Worker)
                Band(Joint.Spine, Shade(tee, .86f), new Cut(1432, collar + 42, 70),
                    new Cut(1450, collar + 6, 59), 22, false);
            if (Open || s.outfit == Outfit.Polo) FrontPanels();
            if (s.necklace && !Tailored && s.outfit != Outfit.Polo)
            {
                Cord(Joint.Spine, Gold, 2.4f, new [] { F(-62, 1440, 13), F(-55, 1422, 13), F(-33, 1387, 15),
                    F(0, 1355, 16), F(33, 1387, 15), F(55, 1422, 13), F(62, 1440, 13) });
                Oval(Joint.Spine, Gold, F(0, 1346, 15), new Vector3(8, 12, 4));
            }
        }

        void Stripe(float y0, float y1, Color32 tint)
        {
            Cut Outer(float y)
            {
                var cut = At(torso, y);
                return new Cut(y, cut.rx + 2.2f, cut.rz + 2.2f, cut.z);
            }
            Ring(Outer(y0), tint, Chest(y0), 28, false);
            Ring(Outer(y1), tint, Chest(y1), 28);
        }

        Vector3 F(float x, float y, float layer = 5) => new Vector3(x, y, At(torso, y).Front(x) + layer);

        void Panel(float y, float left, float right, Color32 color, float depth, bool next)
        {
            int row = positions.Count;
            for (int i = 0; i < 5; i++)
            {
                float x = Mathf.Lerp(left, right, .25f * i);
                Vertex(F(x, y, depth), color, Chest(y));
            }
            if (next) Strip(row - 5, row, 5, false);
        }

        void FrontPanels()
        {
            bool polo = s.outfit == Outfit.Polo;
            float hem = torso[0].y;
            var lapel = Shade(s.top, 1.16f);
            var edge = Shade(s.top, .72f);
            if (Open)
            {
                int start = Tailored ? 3 : 0;
                for (int k = start; k < torso.Length; k++)
                {
                    float w = Tailored ? Mathf.Lerp(2, 64, Mathf.InverseLerp(1096, 1444, torso[k].y)) :
                        k == 0 ? 60 : k < 7 ? 46 : 52;
                    Panel(torso[k].y, -w, w, s.shirt, 5, k > start);
                }
            }
            else
            {
                Panel(1284, -15, 15, edge, 5, false);
                Panel(1354, -15, 15, lapel, 5, true);
                Panel(1409, -15, 15, lapel, 5, true);
                Panel(1377, -2, 2, Shade(s.skin, .74f), 8, false);
                Panel(1409, -23, 23, Shade(s.skin, .83f), 8, true);
                Panel(1444, -43, 43, Shade(s.skin, .90f), 8, true);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                void Flap(float y, float x0, float x1, Color32 tint, float depth, bool next = true)
                {
                    Panel(y, side < 0 ? -x1 : x0, side < 0 ? -x0 : x1, tint, depth, next);
                }
                if (Tailored)
                {
                    Flap(1090, 1, 5, edge, 8, false);
                    Flap(1184, 15, 55, lapel, 9);
                    Flap(1255, 28, 84, lapel, 10);
                    Flap(1308, 38, 113, lapel, 10);
                    Flap(1354, 46, 125, lapel, 9);
                    Flap(1368, 48, 92, edge, 9);
                    Flap(1385, 51, 112, lapel, 10);
                    Flap(1409, 54, 97, lapel, 10);
                    Flap(1443, 60, 70, edge, 8);
                    Flap(1040, 76, 145, edge, 5, false);
                    Flap(1059, 76, 145, lapel, 5);
                }
                else if (Open)
                {
                    for (int k = 0; k < torso.Length; k++)
                    {
                        float x = k == 0 ? 60 : k < 7 ? 46 : 52;
                        Flap(torso[k].y, x - 1, x + 10, k % 2 == 0 ? edge : Shade(edge, 1.1f), 8, k > 0);
                    }
                    if (s.outfit == Outfit.Worker)
                    {
                        Flap(1180, 102, 112, edge, 6, false);
                        Flap(1197, 72, 141, lapel, 6);
                        Flap(1255, 72, 141, lapel, 6);
                        Flap(1272, 72, 141, edge, 6);
                        Flap(1297, 72, 141, lapel, 6);
                        Oval(Joint.Spine, Pearl, F(side * 106, 1283, 9), new Vector3(5, 5, 5));
                    }
                }
                if (polo || s.outfit == Outfit.Worker || Tailored)
                {
                    var color = Tailored ? Ivory : lapel;
                    Flap(1354, 72, 75, Shade(color, .83f), 15, false);
                    Flap(1385, 45, 86, color, 15);
                    Flap(1409, 24, 87, color, 15);
                    Flap(1431, 34, 75, color, 16);
                    Flap(1442, 39, 67, color, 16);
                    Flap(1458, 53, 63, Shade(color, .91f), 9);
                }
            }
            if (Tailored)
            {
                Oval(Joint.Spine, Gold, F(8, 1097, 6), new Vector3(11, 11, 6));
                if (!s.female && (s.silver || s.part > 0))
                {
                    var tie = s.part > 0 ? Dye(0x954545) : Dye(Petrol);
                    Panel(1111, -1, 1, tie, 10, false);
                    Panel(1184, -14, 14, tie, 11, true);
                    Panel(1255, -19, 19, tie, 11, true);
                    Panel(1308, -17, 17, tie, 11, true);
                    Panel(1354, -14, 14, tie, 11, true);
                    Panel(1385, -13, 13, tie, 11, true);
                    Panel(1409, -12, 12, tie, 11, true);
                    Panel(1415, -10, 10, Shade(tie, .68f), 12, true);
                    Panel(1431, -18, 18, tie, 13, true);
                    Panel(1443, -24, 24, Shade(tie, 1.14f), 13, true);
                }
                Panel(1264, 103, 148, s.accent, 9, false);
                Panel(1282, 112, 113, s.accent, 9, true);
                Panel(1255, 98, 151, edge, 11, false);
                Panel(1267, 98, 151, lapel, 11, true);
            }
            if (polo)
                for (int k = 0; k < 2; k++)
                    Oval(Joint.Spine, Pearl, F(0, 1310 + k * 43, 8), new Vector3(6, 6, 4));
            if (s.outfit == Outfit.Varsity)
                Oval(Chest(hem + 30), Gold, F(52, hem + 30, 12), new Vector3(8, 19, 7));
        }
    }
}
