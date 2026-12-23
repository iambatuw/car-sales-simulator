using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static Kiyi.CoachPalette;

namespace Kiyi
{
    internal sealed partial class VehicleBuilder
    {
        void Equipment()
        {
            if (wagon || model == 11)
            {
                // A moulded extension above the rear screen.
                float extension = rally || tune > 1 ? .206f : .126f;
                Enamel finish = tune > 1 ? Carbon : Coat;
                Vector3 Span(float u, float t)
                {
                    float x = 2 * u - 1;
                    return Roof(x, .061f, .006f) + back * (t * extension + .046f) +
                           up * (t * (rally ? .065f : .013f) - .011f * x * x);
                }
                mesh.Grid(finish, up, 12, 2, Span);
                mesh.Grid(Shade, down, 12, 1, (u, t) => Span(u, t) - up * .036f);
                mesh.Grid(finish, back, 12, 1, (u, t) => Span(u, 1) - up * (t * .036f));
                foreach (int side in new[] { -1, 1 })
                    mesh.Grid(finish, right * side, 1, 1,
                        (u, t) => Span(side < 0 ? 0 : 1, u) - up * (t * .036f));
                if (!far && rally)
                    mesh.Line(Stop, back, .013f, 7, t => Span(.287f + .426f * t, 1) + back * .002f - up * .017f);
            }
            else if (model != 7 && (sport || tune > 1))
            {
                bool wing = tune > 1 || exotic && tune > 0;
                float z = tailZ + (wing ? .116f : .057f);
                float rise = wing ? (tune == 3 ? .231f : .162f) : .027f;
                float span = wing ? .982f : .887f;
                if (wing)
                {
                    var mark = mesh.Mark();
                    Vector3 post = Top(.561f, z + .029f);
                    mesh.Bar(Carbon, post + forward * .031f, post + up * rise - forward * .114f, right, .034f, .079f);
                    mesh.Mirror(mark);
                }
                Enamel blade = wing ? Piano : Coat;
                Vector3 Foil(float u, float t)
                {
                    float f = (u * 2 - 1) * span;
                    Vector3 p = Top(f, z, rise);
                    return p + back * (t * .161f) + up * (Square(f) * .039f + .043f * t + .013f * Sin(t * PI));
                }
                mesh.Grid(blade, up, 12, 3, Foil);
                mesh.Grid(Carbon, down, 12, 1, (u, t) => Foil(u, t) - up * .032f);
                mesh.Grid(blade, back, 12, 1, (u, t) => Foil(u, 1) - up * (.032f * t));
                mesh.Grid(blade, forward, 12, 1, (u, t) => Foil(u, 0) - up * (.032f * t));
                var half = mesh.Mark();
                if (wing)
                    mesh.Bezel(Carbon, tune == 3 ? Persimmon : Carbon, right, .011f, .164f,
                        Foil(1, 0) + forward * .036f, Foil(1, 0) + up * .069f,
                        Foil(1, 1) + up * .047f + back * .042f, Foil(1, 1) - up * .079f,
                        Foil(1, 0) - up * .069f);
                else
                    mesh.Grid(Coat, right, 2, 1, (u, t) => Foil(1, u) - up * (t * .032f));
                mesh.Mirror(half);
            }

            if (model == 4)
            {
                var mark = mesh.Mark();
                // Twin paint masks extend across the crowned deck and roof.
                void StripeSet(float start, float end, Enamel stripe)
                {
                    mesh.Grid(stripe, up, 3, 14, (u, t) => Top(Mix(start, end, u), Mix(shape.cowl + .102f, noseZ, t), .009f));
                    mesh.Grid(stripe, up + forward * .21f, 3, 2, (u, t) =>
                    {
                        float x = Mix(start, end, u);
                        return Lerp(Top(x, noseZ), Face(1, x, 1), t) + up * .009f;
                    });
                    mesh.Grid(stripe, up, 3, 8, (u, t) => Roof(Mix(start, end, u) * 1.34f, t, .007f));
                    mesh.Grid(stripe, up, 3, 9, (u, t) => Top(Mix(start, end, u), Mix(tailZ, shape.back - .097f, t), .008f));
                }
                StripeSet(.039f, .249f, Piano);
                if (!far) StripeSet(.272f, .288f, Cream);
                mesh.Mirror(mark);
            }
            if (rally || model == 4 || tune == 3 && (model == 0 || model == 2))
            {
                float start = shape.cowl + .196f, end = noseZ - .207f;
                float width = model == 4 ? .263f : .291f;
                Vector3 Scoop(float u, float v)
                {
                    float x = (2 * u - 1) * width;
                    return Top(x, Mix(start, end, v), .011f + v * .081f);
                }
                var finish = model == 4 || tune > 1 ? Piano : Coat;
                mesh.Grid(finish, up, 8, 6, Scoop);
                mesh.Grid(Soot, forward, 6, 1, (u, v) => Scoop(u, 1) - up * (.089f * v));
                mesh.Grid(Carbon, forward, 6, 1, (u, v) => Scoop(u, 1) - up * (.017f * v) + forward * .003f);
                var mark = mesh.Mark();
                mesh.Grid(finish, right, 6, 1, (u, t) => Lerp(Scoop(1, u), Top(width + .041f, Mix(start, end, u)), t));
                mesh.Mirror(mark);
            }
            if (exotic || model == 2 || model == 4 && tune > 0)
            {
                var half = mesh.Mark();
                float start = shape.cowl + .138f;
                // Tapered extractor pockets with raised, forward-facing vanes.
                Vector3 Vent(float u, float t, float lift) =>
                    Top(Mix(.326f + t * .103f, .572f, u), start + t * .51f, lift);
                mesh.Grid(Piano, up, 4, 6, (u, t) => Vent(u, t, .014f));
                if (!far)
                {
                    mesh.Grid(Soot, up, 4, 6, (u, t) => Vent(.09f + .82f * u, .045f + .91f * t, .017f));
                    for (int i = 0; i < 5; i++)
                    {
                        float k = .083f + i * .175f;
                        mesh.Grid(Carbon, up, 3, 1, (u, v) =>
                            Vent(.096f + .808f * u, k + .098f * v, .02f + .022f * v));
                        mesh.Line(Nickel, up, .012f, 3, u =>
                            Vent(.096f + .808f * u, k + .098f, .044f));
                    }
                }
                mesh.Mirror(half);
            }
            if (exotic)
            {
                float span = shape.back - .122f;
                mesh.Grid(Piano, up, 12, 8, (u, t) =>
                    Top((2 * u - 1) * Mix(.621f, .516f, t), Mix(tailZ, span, t), .011f));
                if (!far)
                    for (int i = 0; i < 7; i++)
                    {
                        float k = .122f + i * .118f;
                        mesh.Grid(Carbon, up, 10, 1, (u, t) =>
                            Top((2 * u - 1) * (.581f - k * .106f), Mix(tailZ, span, k) + .053f * t, .026f + .021f * t));
                    }
            }
            if (truck && tune > 0)
            {
                Vector3 p = Roof(0, .899f, .084f);
                mesh.Bar(Carbon, p + left * .646f, p + right * .646f, up, .086f, .071f);
                var mark = mesh.Mark();
                mesh.Bar(Graphite, p + right * .596f, Roof(.761f, .89f, -.006f), right, .042f, .074f);
                for (int i = 0; i < 6; i++)
                {
                    var a = p + right * (.021f + .097f * i) + forward * .038f;
                    mesh.Dash(Ice, forward, .041f, a, a + right * .076f);
                }
                mesh.Mirror(mark);
            }
        }

        internal CoachMesh Wheel()
        {
            var wheel = new CoachMesh(far ? 260 : 1950);
            float w = shape.tyre * .5f;
            float ratio = truck ? .607f : classic ? .612f : exotic ? .797f : sport ? .771f : luxury ? .751f : model == 0 ? .704f : .674f;
            float rim = R * Min(.838f, ratio + .027f * tune);
            int n = far ? 12 : 32;
            void Band(Enamel s, float r0, float x0, float r1, float x1, float u0 = 0, float u1 = 1)
            {
                wheel.Ring(s, zero, right, up, n, r0, x0, r1, x1, 1, u0, u1);
            }
            if (!far)
            {
                Band(Rubber, 0, -w, R * .917f, -w);
                Band(Rubber, R * .917f, -w, R, -.776f * w);
                Band(Tread, R, -.776f * w, R, .776f * w);
                Band(Wall, R, .776f * w, R * .973f, .934f * w);
                Band(Rubber, R * .973f, .934f * w, R * .921f, 1.011f * w);
                Band(Wall, R * .921f, 1.011f * w, R * .907f, 1.02f * w);
                Band(Rubber, R * .907f, 1.02f * w, rim + .011f, w);
                Band(classic && tune == 0 ? Cream : Seal, rim + .011f, w, rim, w * .952f);
                if (truck)
                {
                    // Alternating raised lugs around the shoulder.
                    const int lugs = 34;
                    Vector3 Lug(float phase, float position, float depth)
                    {
                        float t = 2 * PI * phase / lugs;
                        return new Vector3(w * depth, Cos(t) * (R + position), Sin(t) * (R + position));
                    }
                    for (int k = 0; k < lugs; k++)
                    {
                        float a = k + .079f;
                        float b = k + .814f;
                        Vector3 p = Lug(a, .002f, .747f);
                        Vector3 q = Lug(b, .002f, .747f);
                        Vector3 r = Lug(b - .123f, -.021f, 1.013f);
                        Vector3 s = Lug(a - .176f, -.021f, 1.013f);
                        wheel.Quad(Wall, p, p, q, r, s);
                        wheel.Quad(Rubber, right, s, r, Lug(b - .231f, -.048f, 1.022f), Lug(a - .261f, -.048f, 1.022f));
                    }
                }
            }
            else
            {
                Band(Rubber, R, -w, R, w * .852f);
                Band(Rubber, R, w * .852f, rim, w);
            }

            Enamel wheelPaint = tune == 3 ? Bronze : tune == 2 ? Steel : rally ? Bright : truck ? Nickel : Silver;
            Enamel lipPaint = tune == 3 || classic || sport ? Bright : tune == 2 ? Nickel : Silver;
            Band(lipPaint, rim, .951f * w, rim * .933f, 1.012f * w);
            if (!far)
            {
                Band(Steel, rim * .933f, 1.012f * w, rim * .893f, .904f * w);
                Band(Seal, rim * .893f, .904f * w, rim * .893f, .424f * w);
                Band(Soot, rim * .893f, .424f * w, rim * .746f, .424f * w);
                Band(Steel, rim * .746f, .424f * w, rim * .693f, .486f * w);
                Band(sport || luxury || tune > 0 ? new Enamel(0x4c535e, Finish.Rotor, .27f) : Graphite,
                    rim * .693f, .486f * w, rim * .408f, .486f * w);
                Band(Carbon, rim * .408f, .486f * w, 0, .529f * w);
            }
            else Band(Seal, rim * .933f, w, 0, .769f * w);

            int spokes = model == 5 ? 14 : truck ? 6 : classic ? 12 : rally ? 11 : model == 1 || model == 9 ? 7 : 5;
            bool split = !far && (exotic || model == 11 || model == 2 || tune == 1);
            if (far) spokes = Min(spokes, 6);
            if (tune >= 2) spokes = 6;
            float twist = exotic || model == 11 ? .244f : model == 2 ? .132f : rally ? .106f : model == 0 ? -.156f : 0;
            float baseAngle = .189f;
            Vector3 Radial(float angle, float radius, float depth) =>
                new Vector3(depth * w, Cos(angle) * radius * rim, Sin(angle) * radius * rim);
            for (int i = 0; i < spokes; i++)
            {
                float angle = baseAngle + i * 2 * PI / spokes;
                for (int k = 0; k < (split ? 2 : 1); k++)
                {
                    float cast = split ? (2 * k - 1) * Min(.188f, 2.1f / spokes) : 0;
                    float spokeWidth = (classic ? 1.39f : truck ? 1.114f : model == 4 ? .86f :
                                        model == 0 ? .933f : model == 5 ? 1.134f : .693f) / spokes;
                    if (split) spokeWidth *= .595f;
                    float rootWidth = Min(2.73f / spokes, spokeWidth * 2.45f);
                    if (split) rootWidth = Min(rootWidth, Abs(cast) * .665f);
                    var a = Radial(angle - rootWidth + cast * .665f, .214f, .899f);
                    var b = Radial(angle + rootWidth + cast * .665f, .214f, .899f);
                    var c = Radial(angle + twist + spokeWidth + cast, .938f, .984f);
                    var d = Radial(angle + twist - spokeWidth + cast, .938f, .984f);
                    if (far) wheel.Quad(wheelPaint, right, a, b, c, d);
                    else
                    {
                        var u = (a + b) * .5f + right * .011f;
                        var v = (c + d) * .5f + right * .008f;
                        wheel.Quad(split && tune == 0 ? Bright : wheelPaint, right, a, d, v, u);
                        wheel.Quad(tune == 2 || truck && tune == 0 ? Carbon : model == 2 && tune == 0 ? Steel : wheelPaint,
                                   right, b, c, v, u);
                        if (model == 0 && tune == 0)
                        {
                            // Recessed graphite detail down the wide cast spokes.
                            Vector3 Inlay(float t, float width) =>
                                Lerp(Lerp(u, v, t), Lerp(b, c, t), width) + right * .0018f;
                            wheel.Quad(Carbon, right, Inlay(.156f, .21f), Inlay(.156f, .76f),
                                       Inlay(.847f, .63f), Inlay(.847f, .36f));
                        }
                        Vector3 inner = left * (w * .25f);
                        Vector3 normal = new Vector3(0, -Sin(angle), Cos(angle));
                        wheel.Quad(Carbon, normal, b, c, c + inner, b + inner);
                        wheel.Quad(Carbon, -normal, a, d, d + inner, a + inner);
                        if (truck && tune == 0)
                        {
                            wheel.Quad(Seal, right,
                                Radial(angle - .078f, .518f, 1.041f), Radial(angle + .078f, .518f, 1.041f),
                                Radial(angle + .049f, .818f, 1.067f), Radial(angle - .049f, .818f, 1.067f));
                        }
                    }
                }
            }
            if (classic && tune == 0)
            {
                Band(Nickel, rim * .704f, w, rim * .541f, w * 1.128f);
                Band(Bright, rim * .541f, w * 1.128f, rim * .471f, w * 1.171f);
                Band(Silver, rim * .471f, w * 1.171f, rim * .215f, w * 1.222f);
                Band(Piano, rim * .215f, w * 1.222f, 0, w * 1.246f);
                return wheel;
            }
            Band(wheelPaint, rim * .321f, w * .868f, rim * .266f, w * 1.044f);
            Band(Carbon, rim * .266f, w * 1.044f, 0, w * 1.044f);
            if (!far)
            {
                int bolts = truck ? 6 : 5;
                for (int i = 0; i < bolts; i++)
                {
                    var bolt = Radial(i * 2 * PI / bolts, .213f, 1.047f);
                    wheel.Ring(Nickel, bolt, right, up, 6, .0079f, 0, 0, .004f);
                }
                Band(Nickel, rim * .144f, w * 1.048f, rim * .117f, w * 1.064f);
                Band(tune >= 2 ? Persimmon : Piano, rim * .117f, w * 1.064f, 0, w * 1.074f);
                var centre = right * (1.079f * w);
                wheel.Dash(Bright, right, .004f, centre + forward * .017f + up * .008f, centre + down * .008f);
                wheel.Dash(Bright, right, .004f, centre + back * .017f + up * .008f, centre + down * .008f);
            }
            return wheel;
        }
    }
}
