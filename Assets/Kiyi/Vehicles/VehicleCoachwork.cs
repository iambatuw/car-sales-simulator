using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Kiyi.CoachPalette;
using static UnityEngine.Vector3;

namespace Kiyi
{
    // All measurements are local metres. Positive Z points at the nose.
    internal readonly struct VehicleProfile
    {
        internal readonly float length, width, clearance, radius, tyre, rearAxle, frontAxle;
        internal readonly float waist, noseDrop, tailRise, height, back, cowl, roofBack, roofFront, roofWidth;

        VehicleProfile(float length, float width, float clearance, float radius, float tyre,
                       float rearAxle, float frontAxle, float waist, float noseDrop, float tailRise,
                       float height, float back, float cowl, float roofBack, float roofFront, float roofWidth)
        {
            this.length = length;
            this.width = width;
            this.clearance = clearance;
            this.radius = radius;
            this.tyre = tyre;
            this.rearAxle = rearAxle;
            this.frontAxle = frontAxle;
            this.waist = waist;
            this.noseDrop = noseDrop;
            this.tailRise = tailRise;
            this.height = height;
            this.back = back;
            this.cowl = cowl;
            this.roofBack = roofBack;
            this.roofFront = roofFront;
            this.roofWidth = roofWidth;
        }

        internal static readonly VehicleProfile[] All =
        {
            // Length, beam, ride, tire R & width, rear & front axles, waist, nose & tail,
            // roof height, backlight foot, cowl, roof ends, roof half width.
            new VehicleProfile(3.84f,1.76f,.164f,.303f,.190f,-1.26f,1.18f,.916f,.182f,.005f,1.494f,-1.61f,1.02f,-1.29f,.31f,.657f), // city
            new VehicleProfile(4.47f,1.815f,.158f,.315f,.210f,-1.33f,1.34f,.936f,.141f,.016f,1.451f,-1.42f,.904f,-.817f,.198f,.663f), // saloon
            new VehicleProfile(4.34f,1.91f,.119f,.328f,.250f,-1.28f,1.31f,.838f,.201f,.012f,1.307f,-1.658f,.966f,-.738f,.075f,.626f), // GT
            new VehicleProfile(4.56f,1.971f,.278f,.404f,.265f,-1.455f,1.423f,1.123f,.062f,.000f,1.827f,-2.011f,.823f,-1.903f,.448f,.802f), // trail
            new VehicleProfile(4.79f,1.979f,.146f,.349f,.263f,-1.415f,1.469f,.925f,.112f,.044f,1.371f,-1.613f,.668f,-.792f,-.035f,.675f), // V8
            new VehicleProfile(5.09f,1.952f,.148f,.346f,.244f,-1.527f,1.532f,.988f,.147f,.020f,1.499f,-1.703f,1.025f,-.996f,.22f,.706f), // grand saloon
            new VehicleProfile(4.39f,1.786f,.174f,.309f,.195f,-1.284f,1.276f,.864f,.098f,.015f,1.373f,-1.327f,.573f,-.782f,.003f,.651f), // classic
            new VehicleProfile(5.19f,2.037f,.292f,.414f,.277f,-1.583f,1.628f,1.17f,.093f,-.006f,1.857f,-.668f,1.112f,-.596f,.614f,.812f), // pickup
            new VehicleProfile(4.61f,2.031f,.104f,.345f,.291f,-1.367f,1.356f,.806f,.258f,.060f,1.178f,-1.177f,1.199f,-.576f,.159f,.627f), // exotic
            new VehicleProfile(4.72f,1.871f,.177f,.323f,.223f,-1.389f,1.415f,.959f,.152f,.006f,1.535f,-2.034f,.913f,-1.619f,.224f,.694f), // estate
            new VehicleProfile(4.039f,1.854f,.165f,.324f,.241f,-1.307f,1.27f,.933f,.195f,.012f,1.443f,-1.678f,.994f,-1.282f,.252f,.628f), // rally
            new VehicleProfile(4.903f,2.016f,.212f,.385f,.277f,-1.465f,1.509f,1.065f,.161f,.023f,1.657f,-2.051f,1.046f,-1.235f,.301f,.712f) // sport utility
        };
    }

    internal sealed partial class VehicleBuilder
    {
        internal readonly VehicleProfile shape;
        internal readonly int model, tune;
        internal readonly bool far;
        readonly bool truck, sport, luxury, wagon, twoDoor, classic, rally, exotic;
        readonly float W, L, B, R, axleX, arch, lip, noseSetback, tailSetback, noseZ, tailZ;
        CoachMesh mesh;
        List<Vector3> contour;

        internal VehicleBuilder(int model, int tune, bool far)
        {
            this.model = model;
            this.tune = tune;
            this.far = far;
            shape = VehicleProfile.All[model];
            truck = model == 3 || model == 7;
            luxury = model == 5 || model == 11;
            rally = model == 10;
            classic = model == 6;
            exotic = model == 8;
            sport = model == 2 || model == 4 || exotic || rally;
            wagon = model == 0 || model == 3 || model == 9 || rally;
            twoDoor = sport || classic || model == 7;
            W = shape.width * .5f;
            L = shape.length * .5f;
            B = shape.clearance - (truck ? 0 : tune * .006f);
            R = shape.radius;
            axleX = W - shape.tyre * .5f - (truck || sport ? .021f : .032f);
            lip = truck ? .053f : rally ? .043f : .029f;
            arch = R + (truck ? .092f : rally ? .061f : model == 11 ? .054f : .043f - tune * .003f);
            noseSetback = truck || classic ? .142f : model == 4 ? .172f : exotic ? .384f : .283f;
            tailSetback = truck || classic ? .12f : sport && !rally ? .233f : .195f;
            noseZ = L - noseSetback;
            tailZ = -L + tailSetback;
        }

        internal Vector3 WheelCentre(bool front, int side) =>
            new Vector3(axleX * side, R, front ? shape.frontAxle : shape.rearAxle);

        internal CoachMesh Body()
        {
            mesh = new CoachMesh(far ? 4200 : 15400);
            var half = mesh.Mark();
            BodySide();
            CabinSide();
            SideDetails();
            mesh.Mirror(half);
            if (!far && !exotic) FillerCap();
            Decks();
            CabinTop();
            Facework(1);
            Facework(-1);
            Equipment();
            if (far)
            {
                CoachMesh wheels = Wheel();
                foreach (int side in new[] { -1, 1 })
                {
                    mesh.AddWheel(wheels, WheelCentre(false, side), side);
                    mesh.AddWheel(wheels, WheelCentre(true, side), side);
                }
            }
            return mesh;
        }

        static float Mix(float a, float b, float t) => a + (b - a) * t;
        static float Square(float value) => value * value;
        static float Unit(float a, float b, float x) => Clamp01((x - a) / (b - a));
        static float Ease(float value) => value * value * (3 - 2 * value);
        static float Hump(float value) => Square(Max(0, 1 - value * value));
        static float CurveSample(float[] nodes, float t)
        {
            float pos = Clamp01(t) * (nodes.Length - 1);
            int i = Min(nodes.Length - 2, (int)pos);
            return Mix(nodes[i], nodes[i + 1], pos - i);
        }

        float Fender(float z)
        {
            float offset = Min(Abs(z - shape.rearAxle), Abs(z - shape.frontAxle));
            return Hump(offset / (R * 2.4f));
        }

        float Beam(float z)
        {
            float end = Max(Unit(shape.frontAxle, noseZ, z), Unit(shape.rearAxle, tailZ, z));
            float bulge = truck ? .019f : sport ? .050f : .029f;
            return W * (1 - bulge * (1 - Fender(z)) - Square(end) * (truck ? .008f : .026f));
        }

        float Hip(float z)
        {
            float forward = Unit(shape.cowl, noseZ, z);
            float aft = Unit(shape.back, tailZ, z);
            float shoulder = shape.waist - .021f * z / L - shape.noseDrop * Mix(Square(forward), Ease(forward), .76f) +
                             shape.tailRise * Ease(aft);
            float flare = exotic ? .108f : sport ? .067f : truck ? .009f : .03f;
            return shoulder + Fender(z) * flare;
        }

        // Cross-section of the stamped steel. The high crease above the handles
        // reverses curvature briefly to catch a thin horizon reflection.
        static readonly float[] Levels = { 0, .058f, .147f, .245f, .52f, .689f, .738f, .786f, .887f, .963f, 1 };
        static readonly float[] Widths = { .872f, .937f, .961f, .964f, .985f, .990f, .983f, 1, .996f, .973f, .918f };
        static readonly float[] TruckWidths = { .944f, .978f, .99f, .99f, .997f, .998f, .989f, 1, 1, .989f, .945f };
        static readonly float[] LoLevels = { 0, .147f, .786f, .963f, 1 };

        float Profile(float t)
        {
            var widths = truck || classic ? TruckWidths : Widths;
            int i = 1;
            while (i < Levels.Length - 1 && Levels[i] < t) i++;
            return Mix(widths[i - 1], widths[i], Unit(Levels[i - 1], Levels[i], t));
        }

        Vector3 SideAt(float z, float y, float lift = 0)
        {
            float k = (y - B) / (Hip(z) - B);
            float cove = Hump((k - .375f) * 3.3f) * Hump(z / 1.45f) * (sport ? .033f : .012f);
            return new Vector3(Beam(z) * Profile(k) - cove + lift, y, z);
        }

        Vector3 Side(float z, float t, float lift = 0) => SideAt(z, Mix(B, Hip(z), t), lift);

        Vector3 Top(float u, float z, float raise = 0)
        {
            float progress = Unit(shape.cowl, noseZ, z);
            float ridge = Hump((Abs(u) - Mix(.758f, sport ? .633f : .685f, progress)) * 6.5f)
                          * Unit(shape.cowl - .07f, shape.cowl + .19f, z);
            float recess = Hump((Abs(u) - .457f) * 5) * Ease(progress) * (sport ? .021f : .009f);
            float swell = (1 - u * u) * ((truck ? .033f : .054f) -
                            (sport && !rally ? .046f : .014f) * Fender(z));
            return new Vector3(Beam(z) * Profile(1) * u, Hip(z) + swell + ridge * (sport ? .038f : .026f) - recess + raise, z);
        }

        void BodySide()
        {
            contour = new List<Vector3>(76);
            void Run(float from, float to, int steps)
            {
                for (int i = 0; i < steps; i++) contour.Add(Side(Mix(from, to, (float)i / steps), 0));
            }

            float opening = arch + lip + .027f;
            Run(tailZ, shape.rearAxle - opening, far ? 1 : 4);
            Wheelhouse(shape.rearAxle, contour);
            Run(shape.rearAxle + opening, shape.frontAxle - opening, far ? 3 : 14);
            Wheelhouse(shape.frontAxle, contour);
            Run(shape.frontAxle + opening, noseZ, far ? 1 : 4);
            contour.Add(Side(noseZ, 0));
            float[] levels = far ? LoLevels : Levels;
            int stride = levels.Length;
            for (int i = 0; i < contour.Count; i++)
            {
                var edge = contour[i];
                for (int j = 0; j < stride; j++)
                {
                    float y = Max(edge.y, Mix(B, Hip(edge.z), levels[j]));
                    int p = mesh.Vertex(SideAt(edge.z, y), Coat);
                    if (i * j == 0) continue;
                    mesh.Triangle(p - stride - 1, p - stride, p, right);
                    mesh.Triangle(p - stride - 1, p, p - 1, right);
                }
            }
            for (int i = 1; i < contour.Count; i++)
            {
                Vector3 edge = contour[i];
                Vector3 prev = contour[i - 1];
                Vector3 deep = right * (axleX - shape.tyre * .79f);
                mesh.Quad(Soot, down, prev, edge, deep + new Vector3(0, edge.y, edge.z),
                          deep + new Vector3(0, prev.y, prev.z));
            }
            mesh.Quad(Soot, down, new Vector3(0, B, tailZ), new Vector3(W * .74f, B, tailZ),
                new Vector3(W * .74f, B, noseZ), new Vector3(0, B, noseZ));
        }

        void Wheelhouse(float centre, List<Vector3> contour)
        {
            int n = far ? 8 : 22;
            Vector3 outerPrev = default, crestPrev = default, rimPrev = default;
            Enamel surround = truck || model == 11 ? Graphite : rally && tune >= 2 ? Carbon : Coat;
            for (int i = -1; i <= n + 1; i++)
            {
                float angle = PI * (Clamp01((float)i / n) - .5f);
                bool foot = i < 0 || i > n;
                float z = centre + Sin(angle) * (arch + (foot ? .027f : 0));
                float y = foot ? B : R + Cos(angle) * arch;
                Vector3 ArchPoint(float extra, float lift)
                {
                    float yy = foot ? B : y + Cos(angle) * extra;
                    return SideAt(z + Sin(angle) * extra, yy, lift);
                }
                var outer = ArchPoint(lip, 0);
                var crest = ArchPoint(lip * .76f, truck ? .037f : .012f);
                var rim = ArchPoint(0, truck ? .042f : .009f);
                if (i <= n) contour.Add(outer);
                if (i >= 0)
                {
                    if (far) mesh.Quad(surround, right, outerPrev, outer, rim, rimPrev);
                    else
                    {
                        mesh.Quad(surround, right, outerPrev, outer, crest, crestPrev);
                        mesh.Quad(surround, right, crestPrev, crest, rim, rimPrev);
                    }
                    Vector3 behind = new Vector3(axleX - shape.tyre * .81f, R, centre);
                    Vector3 a = new Vector3(behind.x, rimPrev.y, rimPrev.z);
                    Vector3 b = new Vector3(behind.x, rim.y, rim.z);
                    mesh.Quad(Soot, behind - (a + b) * .5f, rimPrev, rim, b, a);
                    mesh.Quad(Soot, right, a, b, new Vector3(b.x, B, b.z), new Vector3(a.x, B, a.z));
                }
                outerPrev = outer;
                crestPrev = crest;
                rimPrev = rim;
            }
        }

        void Decks()
        {
            if (model == 7) Bed();
            float start = model == 7 ? shape.back - .066f : tailZ;
            // Both longitudinal edges share their samples with the fenders,
            // including the almost vertical portions of each wheel opening.
            // Every second fascia control point is also a deck control point.
            int bands = far ? 6 : 24;
            var slices = new List<float>(contour.Count) { start };
            foreach (Vector3 point in contour)
                if (point.z > slices[slices.Count - 1] + .00001f) slices.Add(point.z);
            mesh.Grid(Coat, up, bands, slices.Count - 1, (u, v) =>
                Top(2 * u - 1, slices[RoundToInt(v * (slices.Count - 1))]));
            if (!far)
            {
                var mark = mesh.Mark();
                mesh.Line(Seal, up, .009f, 14, t =>
                {
                    float z = Mix(shape.cowl - .006f, noseZ, t);
                    return Top(Mix(.799f, sport ? .693f : .752f, t), z, .006f);
                });
                if (!wagon && model != 7 && model != 11)
                    mesh.Line(Seal, up, .009f, 9, t => Top(.765f, Mix(tailZ, shape.back, t), .006f));
                mesh.Mirror(mark);
            }
        }

        void Bed()
        {
            float end = shape.back - .066f;
            float rear = tailZ + .066f;
            const float inner = .805f;
            Vector3 Low(float u, float z) => new Vector3(Top(u, z).x, shape.waist - .418f, z);
            mesh.Grid(Coat, up, far ? 6 : 24, 1, (u, v) => Top(u * 2 - 1, Mix(tailZ, rear, v)));
            mesh.Grid(Seal, up, 6, 3, (u, v) => Low((u * 2 - 1) * inner, Mix(rear, end, v)));
            mesh.Grid(Graphite, forward, 6, 1, (u, v) => Lerp(Low((u * 2 - 1) * inner, rear), Top((u * 2 - 1) * inner, rear), v));
            mesh.Grid(Seal, back, 6, 1, (u, v) => Lerp(Low((u * 2 - 1) * inner, end), Top((u * 2 - 1) * inner, end), v));
            var mark = mesh.Mark();
            mesh.Grid(Coat, up, 3, 12, (u, v) => Top(Mix(inner, 1, u), Mix(rear, end, v)));
            mesh.Grid(Graphite, left, 12, 1, (u, v) =>
            {
                var z = Mix(rear, end, u);
                return Lerp(Low(inner, z), Top(inner, z), v);
            });
            mesh.Grid(Rubber, up, 1, 12, (u, v) => Top(Mix(inner, inner + .057f, u), Mix(rear, end, v), .009f));
            if (!far)
                for (int i = 0; i < 6; i++)
                    mesh.Bar(Graphite, Low(.07f + .128f * i, rear), Low(.07f + .128f * i, end), right, .036f, .045f);
            mesh.Mirror(mark);
        }
    }
}
