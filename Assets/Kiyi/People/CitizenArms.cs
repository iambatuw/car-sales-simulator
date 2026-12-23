using UnityEngine;
using static Kiyi.CitizenStyle;

namespace Kiyi
{
    internal sealed partial class CitizenModel
    {
        void Arm(int i, int side)
        {
            var sleeve = Joint.UpperArm + i;
            var elbow = Joint.Elbow + i;
            var wrist = Joint.Wrist + i;
            float x = side * s.shoulder, r = s.arm;
            bool shortSleeve = s.outfit == Outfit.Polo || s.outfit == Outfit.Crew;
            bool rolled = s.outfit == Outfit.Worker;
            bool varsity = s.outfit == Outfit.Varsity;
            var cloth = varsity ? s.shirt : s.top;
            var shade = Shade(cloth, .80f);
            var skin = s.skin;
            var blush = Mix(skin, Rose, .14f);
            Cut A(float y, float rx, float rz, float z = 0) => new Cut(y, rx * r, rz * r, z, x);
            const int n = 12;

            // Shoulder and sleeve. A small weight on the chest closes the seam at the deltoid.
            if (!shortSleeve)
            {
                int first = Ring(A(rolled ? 979 : 827, rolled ? 53 : 40, rolled ? 55 : 43), shade, elbow, n, false);
                if (!rolled)
                {
                    Ring(A(865, 42, 46), cloth, elbow, n);
                    Ring(A(906, 48, 50), cloth, elbow, n);
                    Ring(A(925, 46, 50), Shade(cloth, .92f), elbow, n);
                }
                Ring(A(1001, 55, 58), cloth, elbow, n);
                Ring(A(1036, 54, 56, -2), shade, new Influence(elbow, sleeve, .16f), n);
                Ring(A(1064, 54, 59, -3), cloth, new Influence(elbow, sleeve, .5f), n);
                Ring(A(1093, 53, 57), shade, new Influence(elbow, sleeve, .84f), n);
                Ring(A(1130, 55, 60), cloth, sleeve, n);
                Seal(first, n, false);
            }
            int upper = Ring(A(1177, shortSleeve ? 57 : 60, 65), shortSleeve ? shade : cloth, sleeve, n, !shortSleeve);
            Ring(A(1217, 64, 72), cloth, sleeve, n);
            Ring(A(1310, 68, 75), cloth, sleeve, n);
            Ring(A(1354, 66, 73), cloth, new Influence(sleeve, Joint.Spine, .11f), n);
            Ring(A(1385, 56, 63), cloth, new Influence(sleeve, Joint.Spine, .25f), n);
            Ring(A(1404, 42, 51), cloth, new Influence(sleeve, Joint.Spine, .45f), n);
            int cap = Ring(A(1416, 19, 26), Shade(cloth, 1.05f), new Influence(sleeve, Joint.Spine, .6f), n);
            Seal(cap, n, true);
            if (shortSleeve)
            {
                Seal(upper, n, false);
                Band(sleeve, s.outfit == Outfit.Polo ? s.shirt : shade, A(1175, 60, 68), A(1193, 63, 71), n);
            }
            else if (rolled)
            {
                Band(elbow, Shade(cloth, 1.21f), A(963, 59, 61), A(1005, 60, 64), n);
                Band(elbow, cloth, A(992, 62, 66), A(1008, 62, 66), n);
            }
            else
            {
                Band(elbow, Tailored ? s.shirt : varsity ? s.top : shade, A(813, 38, 42), A(850, 43, 46), n);
                if (varsity) Band(elbow, Pearl, A(825, 41, 46), A(834, 43, 47), n);
                if (s.outfit == Outfit.Breton)
                    for (int k = 0; k < 3; k++)
                        Band(sleeve, Ivory, A(1172 + k * 55, 62 + k * 5, 68 + k * 5),
                            A(1185 + k * 55, 64 + k * 5, 70 + k * 5), n, false);
            }

            // Forearm, wrist and a continuous palm with a separately opposed thumb.
            int baseOfPalm = Ring(A(724, 16, 32, 1), blush, wrist, n, false);
            Ring(A(746, 20, 40, 2), blush, wrist, n);
            Ring(A(778, 22, 39, 1), skin, wrist, n);
            Ring(A(800, 21, 31), skin, new Influence(wrist, elbow, .18f), n);
            Ring(A(817, 26, 32), skin, new Influence(wrist, elbow, .62f), n);
            Ring(A(851, 30, 34), skin, elbow, n);
            Seal(baseOfPalm, n, false);
            if (shortSleeve || rolled)
            {
                Ring(A(911, 39, 42, 1), skin, elbow, n);
                Ring(A(993, 46, 49), skin, elbow, n);
                if (shortSleeve)
                {
                    Ring(A(1032, 44, 47, -1), skin, new Influence(elbow, sleeve, .12f), n);
                    Ring(A(1064, 41, 46, -3), blush, new Influence(elbow, sleeve, .5f), n);
                    Ring(A(1097, 44, 46), skin, new Influence(elbow, sleeve, .90f), n);
                    Ring(A(1154, 49, 51, 2), skin, sleeve, n);
                    Ring(A(1207, 52, 57), Shade(skin, .73f), sleeve, n);
                }
                if (i == 0 && s.watch)
                {
                    Band(elbow, s.leather, A(831, 34, 39), A(859, 36, 39), n);
                    Oval(elbow, Gold, new Vector3(x + side * 34 * r, 847, 2), new Vector3(8, 23, 23));
                    Oval(elbow, Night, new Vector3(x + side * 39 * r, 847, 2), new Vector3(6, 18, 18));
                    Cord(elbow, Pearl, 1.4f, new [] { new Vector3(x + side * 45 * r, 841, 9),
                        new Vector3(x + side * 45 * r, 847, 2), new Vector3(x + side * 45 * r, 858, 5) });
                }
                else if (s.earrings && i == 1)
                {
                    Band(elbow, Gold, A(838, 34, 38), A(847, 34, 39), n);
                    Band(elbow, s.accent, A(851, 35, 39), A(858, 36, 40), n);
                }
            }

            Oval(wrist, skin, new Vector3(x - side * 9, 753, 33 * r), new Vector3(14, 37, 15),
                8, 5, -side * 17, 0, -21);
            for (int k = 0; k < 4; k++)
            {
                float z = (-26 + k * 17.5f) * r;
                float tip = k == 0 ? 681 : k == 2 ? 658 : 666;
                float width = k == 0 ? 8.4f : 9.4f;
                Cord(wrist, blush, width * r, new [] { new Vector3(x, 742, z),
                    new Vector3(x - side * 2, 711, z), new Vector3(x - side * 10, tip + 12, z),
                    new Vector3(x - side * 17, tip, z + 1) }, 1.14f, .63f, 6);
            }
        }
    }
}
