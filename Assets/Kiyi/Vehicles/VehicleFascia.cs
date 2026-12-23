using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static Kiyi.CoachPalette;

namespace Kiyi
{
    internal sealed partial class VehicleBuilder
    {
        float EndZ(int sign) => sign > 0 ? noseZ : tailZ;

        // U is fractional half-width and T follows the height of the bumper.
        // Using this same map for lamps and brightwork keeps each inlay wrapped
        // around the appropriate, model-specific corner radius.
        Vector3 Face(int sign, float u, float t, float lift = 0)
        {
            float edge = EndZ(sign);
            float radius = sign > 0 ? noseSetback : tailSetback;
            float u2 = u * u;
            float toe = Square(Unit(.29f, 0, t)) * (truck ? .123f : .087f);
            float brow = Square(Unit(.81f, 1, t)) * (classic ? .027f : .057f);
            float z = L - radius * u2 * u2 - (toe + brow) * (1 - u2);
            if (sign > 0 && !truck && !classic)
            {
                // Bumper cheeks flank the intake and turn inward beneath the lamps.
                z += Hump((Abs(u) - .571f) * 5.1f) * Hump((t - .384f) * 2.29f) * (sport ? .054f : .027f);
                z -= Hump((Abs(u) - .767f) * 5.2f) * Hump((t - .279f) * 4.25f) * .018f;
            }
            float crown = Top(u, edge).y - Hip(edge);
            if (sign > 0 && !truck && !classic && model != 4)
                crown -= (1 - u2) * (sport ? .039f : .049f);
            return new Vector3(u * Beam(edge) * Profile(t), Mix(B, Hip(edge), t) + crown * Unit(.89f, 1, t),
                               sign * (z + lift));
        }

        void Facework(int sign)
        {
            var axis = forward * sign;
            float edge = EndZ(sign);
            int sections = far ? 12 : 48;
            float[] levels = far ? LoLevels : Levels;
            mesh.Grid(Coat, axis, sections, levels.Length - 1,
                (u, v) => Face(sign, 2 * u - 1, CurveSample(levels, v)));
            mesh.Grid(Coat, up + axis * .25f, sections, 3, (u, v) =>
            {
                float x = 2 * u - 1;
                float halfStep = 2f / sections;
                Vector3 from = Top(x, edge);
                if (RoundToInt(u * sections) % 2 != 0)
                    from = .5f * (Top(x - halfStep, edge) + Top(x + halfStep, edge));
                Vector3 to = Face(sign, x, 1);
                return Lerp(from, to, v) + up * (.016f * (1 - x * x) * v * (1 - v));
            });
            mesh.Grid(Soot, down, sections, 1, (u, v) =>
                Lerp(Side(edge, 0) - right * (2 - 2 * u) * Side(edge, 0).x, Face(sign, u * 2 - 1, 0), v));

            if (sign > 0 && !far && !truck && !classic && model != 4)
            {
                float cut = sport ? .693f : .752f;
                mesh.Line(Seal, up + forward, .008f, 30, t =>
                {
                    float x = cut * (2 * t - 1);
                    float v = .86f * (1 - Square(x / cut));
                    return Lerp(Top(x, edge), Face(1, x, 1), v) + up * (.006f + .016f * (1 - x * x) * v * (1 - v));
                });
            }
            if (sign > 0) Nose();
            else Tail();
        }

        // Rounded trapezoid cut into the face. Positive taper narrows the top.
        void Panel(int sign, Enamel paint, float x0, float x1, float y0, float y1, float depth,
                   float taper = 0, float slope = 0, float rounding = 0)
        {
            int n = Max(2, CeilToInt((x1 - x0) * (far ? 9 : 16)));
            int rows = rounding > 0 && !far ? 4 : y1 - y0 > .208f ? (far ? 2 : 3) : 1;
            mesh.Grid(paint, forward * sign, n, rows, (u, v) =>
            {
                float inset = (1 - Hump(2 * v - 1)) * rounding;
                float x = Mix(x0 + taper * v + inset, x1 - taper * v - inset, u);
                return Face(sign, x, Mix(y0, y1, v) + slope * u, depth);
            });
        }

        void Stripe(int sign, Enamel paint, float x0, float x1, float y0, float y1, float depth, float width)
        {
            int samples = Max(1, CeilToInt(Abs(x0 - x1) * (far ? 5 : 15)));
            mesh.Line(paint, forward * sign, width, samples, t =>
                Face(sign, Mix(x0, x1, t), Mix(y0, y1, t), depth));
        }

        void Grille(float x, float low, float high, float taper, bool vertical, Enamel rim, int bars)
        {
            Panel(1, rim, -x, x, low, high, .009f, taper, 0, .037f);
            Panel(1, model == 2 || rally ? Honeycomb : Soot, -x + .027f, x - .027f, low + .03f, high - .025f, .017f, taper, 0, .023f);
            if (far) return;
            if (vertical)
            {
                for (int i = -bars; i <= bars; i++)
                {
                    float t = (float)i / bars;
                    float a = (x - .067f) * t;
                    float b = (x - .067f - taper) * t;
                    Stripe(1, model == 5 ? Silver : Steel, a, b, low + .039f, high - .042f,
                           .025f, model == 5 ? .014f : .028f);
                    if (truck)
                        Stripe(1, Nickel, a + .009f, b + .009f, low + .046f, high - .049f, .028f, .009f);
                }
            }
            else
            {
                for (int i = 1; i <= bars; i++)
                {
                    float f = (float)i / (bars + 1);
                    float span = x - .046f - taper * f;
                    float h = Mix(low, high, f);
                    Stripe(1, model == 1 || classic ? Nickel : Carbon, -span, span, h, h, .024f, classic ? .011f : .013f);
                }
            }
        }

        void Projector(int sign, float x, float y, float radius, Enamel light, float depth, bool surround)
        {
            Vector3 centre = Face(sign, x, y, depth);
            float slope = (sign == 1 ? noseSetback : tailSetback) * 4 * x * x * x / W;
            Vector3 axis = new Vector3(slope, 0, sign).normalized;
            int n = far ? 10 : 24;
            void Ring(Enamel colour, float a, float b, float from, float to)
            {
                mesh.Ring(colour, centre, axis, up, n, radius * a, from, radius * b, to);
            }
            if (!far)
            {
                if (surround) Ring(Soot, 1.115f, 1, -.019f, .003f);
                Ring(sign < 0 ? Garnet : classic || surround ? Bright : Steel, 1, .824f, .004f, .012f);
                Ring(light, .824f, .671f, .012f, .011f);
                Ring(sign < 0 ? Ruby : surround ? Piano : Lens, .671f, .531f, .011f, .004f);
                Ring(sign < 0 ? Garnet : classic ? Warm : Ice, .531f, 0, .004f, .014f);
            }
            else
            {
                Ring(Seal, 1, .752f, .004f, .009f);
                Ring(light, .752f, 0, .009f, .009f);
            }
        }

        void Crest(int sign, float y, float depth, float size = 1)
        {
            Vector3 p = Face(sign, 0, y, depth);
            Vector3 q = right * .061f * size;
            Vector3 h = up * .043f * size;
            Vector3 normal = forward * sign;
            mesh.Bezel(Silver, Piano, normal, .006f, .185f, p - q + h * .55f, p + h, p + q + .55f * h, p + .73f * q - .39f * h, p - h, p - .73f * q - .39f * h);
            if (far) return;
            p += normal * .009f;
            mesh.Dash(Bright, normal, .009f, p - q * .694f + h * .33f, p + q * .079f - h * .35f);
            mesh.Dash(Bright, normal, .009f, p + q * .687f + h * .33f, p - q * .058f - h * .35f);
            mesh.Dash(Bright, normal, .007f, p - q * .216f + h * .41f, p + q * .216f + h * .41f);
        }

        void Registration(int sign, float y)
        {
            Vector3 n = forward * sign;
            Vector3 c = Face(sign, 0, y, .038f);
            // Viewed from the nose, increasing local X appears on the left.
            Vector3 r = left * sign * .258f;
            Vector3 h = up * .056f;
            if (!far)
            {
                mesh.Bar(Seal, c - r * 1.049f - n * .014f, c + r * 1.049f - n * .014f,
                         up, .139f, .034f);
                c += n * .005f;
            }
            mesh.Quad(Plate, n, c - r - h, c + r - h, c + r + h, c - r + h);
        }

        void Nose()
        {
            Panel(1, truck ? Carbon : Piano, -.992f, .992f, .019f, truck ? .269f : .106f, .009f, .012f);
            if (truck)
            {
                Panel(1, Nickel, -.527f, .527f, .046f, .19f, .023f, -.069f);
                if (!far)
                    for (int i = -3; i <= 3; i++)
                        Panel(1, Carbon, .126f * i - .027f, .126f * i + .027f, .062f, .156f, .028f);
            }
            else if (!classic && model != 5 && model != 11 && !exotic)
            {
                float span = sport ? .579f : .516f;
                Panel(1, Graphite, -span, span, .112f, .451f, .008f, .109f, 0, .041f);
                Panel(1, Honeycomb, -span + .033f, span - .033f, .153f, .419f, .016f, .109f, 0, .038f);
                if (!far)
                    for (int i = 0; i < 4; i++)
                    {
                        float w = span - .074f - i * .02f;
                        Stripe(1, Carbon, -w, w, .194f + i * .059f, .194f + i * .059f, .022f, .009f);
                    }
            }
            switch (model)
            {
                case 0:
                    Grille(.422f, .571f, .774f, -.056f, false, Piano, 2);
                    Stripe(1, Silver, -.466f, .466f, .749f, .749f, .031f, .015f);
                    break;
                case 1:
                case 9:
                    Grille(.393f, .486f, .803f, -.081f, false, Silver, 4);
                    break;
                case 2:
                    Grille(.385f, .496f, .738f, -.088f, false, Piano, 0);
                    if (!far)
                    {
                        // Projecting splitter with a returned underside.
                        Vector3 Blade(float u, float v)
                        {
                            float x = 2 * u - 1;
                            return Face(1, x, .061f, .012f + v * (.069f + .063f * Square(x))) +
                                   up * (.028f * Hump((Abs(x) - .78f) * 4));
                        }
                        mesh.Grid(Carbon, up, 32, 1, Blade);
                        mesh.Grid(Piano, forward, 32, 1, (u, v) => Blade(u, 1) - up * (.027f * v));
                        mesh.Grid(Seal, down, 32, 1, (u, v) => Blade(u, v) - up * .027f);
                    }
                    break;
                case 3:
                    Grille(.474f, .389f, .88f, 0, true, Graphite, 3);
                    break;
                case 4:
                    Panel(1, Carbon, -.961f, .961f, .496f, .874f, .009f, .013f, 0, .047f);
                    Panel(1, Soot, -.93f, .93f, .522f, .846f, .019f, .011f, 0, .039f);
                    if (!far)
                        for (int i = 0; i < 5; i++)
                            Stripe(1, Rubber, -.467f, .467f, .566f + .052f * i, .566f + .052f * i, .026f, .012f);
                    break;
                case 5:
                    Grille(.337f, .247f, .875f, -.104f, true, Silver, 9);
                    break;
                case 6:
                    Grille(.51f, .461f, .857f, -.01f, false, Bright, 7);
                    Panel(1, Silver, -.987f, .987f, .251f, .371f, .022f);
                    Stripe(1, Bright, -.963f, .963f, .353f, .353f, .031f, .011f);
                    break;
                case 7:
                    Grille(.482f, .374f, .892f, -.059f, false, Silver, 4);
                    Stripe(1, Nickel, -.467f, .467f, .68f, .68f, .032f, .058f);
                    break;
                case 8:
                    Panel(1, Carbon, -.483f, .483f, .073f, .467f, .011f, .224f);
                    Panel(1, Soot, -.425f, .425f, .121f, .415f, .018f, .181f);
                    break;
                case 10:
                    Grille(.407f, .507f, .787f, -.061f, false, Graphite, 3);
                    break;
                default:
                    Grille(.334f, .163f, .859f, -.144f, false, Nickel, 7);
                    break;
            }
            var half = mesh.Mark();
            NoseLights();
            if (!classic) Intake();
            mesh.Mirror(half);
            float emblemY = model == 5 || model == 11 || truck || model == 4 ? .696f : exotic ? .788f : .654f;
            Crest(1, emblemY, .046f, truck ? 1.34f : 1);
            Registration(1, truck ? .325f : exotic ? .305f : .386f);
            if (sport || tune > 1)
                Stripe(1, tune == 3 ? Persimmon : Steel, -.94f, .94f, .072f, .072f, .029f, .017f);
        }

        void NoseLights()
        {
            if (model == 3 || classic)
            {
                if (truck) Panel(1, Graphite, .505f, .944f, .431f, .882f, .014f, .026f, 0, .034f);
                Projector(1, .716f, .667f, truck ? .152f : .139f, classic ? Warm : Ice, .036f, true);
                Panel(1, Turn, .63f, .817f, .407f, .466f, .031f);
                return;
            }
            if (model == 4)
            {
                Projector(1, .585f, .685f, .091f, Warm, .029f, false);
                Projector(1, .801f, .685f, .097f, Ice, .031f, false);
                return;
            }
            if (model == 7)
            {
                Panel(1, Piano, .56f, .948f, .461f, .873f, .01f, .013f, 0, .009f);
                Panel(1, Lens, .583f, .839f, .553f, .782f, .017f);
                Stripe(1, Ice, .594f, .866f, .821f, .821f, .024f, .032f);
                Stripe(1, Ice, .866f, .866f, .821f, .503f, .027f, .032f);
                Stripe(1, Ice, .61f, .866f, .503f, .503f, .027f, .032f);
                if (!far) Projector(1, .701f, .667f, .073f, Ice, .03f, false);
                return;
            }
            if (model == 2)
            {
                Panel(1, Piano, .559f, .922f, .586f, .814f, .015f, -.061f, .125f, .014f);
                if (!far)
                {
                    Panel(1, Smoke, .599f, .896f, .612f, .78f, .026f, -.05f, .126f, .011f);
                    for (int i = 0; i < 3; i++)
                    {
                        float x = .627f + .093f * i;
                        float y = .666f + .029f * i;
                        Panel(1, Nickel, x, x + .073f, y, y + .101f, .036f, .002f, .016f, .006f);
                        Panel(1, Lens, x + .007f, x + .066f, y + .014f, y + .089f, .041f, 0, .016f);
                        Stripe(1, Ice, x + .008f, x + .065f, y + .053f, y + .068f, .047f, .023f);
                    }
                    Stripe(1, Turn, .916f, .95f, .765f, .89f, .041f, .014f);
                }
                Stripe(1, Ice, .507f, .951f, .794f, .918f, .044f, .026f);
                Stripe(1, Ice, .506f, .587f, .794f, .612f, .044f, .019f);
                Stripe(1, Ice, .587f, .732f, .612f, .662f, .044f, .012f);
                return;
            }
            float inner = exotic ? .52f : model == 0 ? .489f : model == 5 ? .462f : .477f;
            float low = exotic ? .622f : model == 0 ? .502f : model == 11 ? .688f : .606f;
            float high = exotic ? .766f : model == 11 ? .807f : model == 0 ? .842f : .803f;
            float rise = sport ? .131f : model == 0 ? .096f : .057f;
            float slant = sport ? -.059f : -.038f;
            Panel(1, Piano, inner + .051f, .934f, low, high, .012f, slant, rise, .01f);
            if (!far)
            {
                Panel(1, Steel, inner + .079f, .904f, low + .019f, high - .013f, .019f, slant, rise, .009f);
                Panel(1, Smoke, inner + .086f, .898f, low + .026f, high - .032f, .027f, slant, rise, .005f);
                if (luxury || exotic)
                {
                    for (int i = 0; i < (exotic ? 3 : 4); i++)
                    {
                        float x = .584f + .078f * i;
                        float y = low + .045f + (x - inner) * rise * 2;
                        Stripe(1, Ice, x, x + .033f, y, y + (exotic ? .012f : .02f), .036f, .021f);
                    }
                }
                else
                {
                    float yc = (low + high) * .5f;
                    Projector(1, .701f, yc + rise * .39f, model == 0 ? .072f : .047f, Ice, .034f, false);
                    Projector(1, .827f, yc + rise * .691f, .037f, Ice, .036f, false);
                }
                Stripe(1, Turn, .926f, .953f, low + rise + .065f, high + rise - .025f, .029f, .015f);
            }
            float strip = high - .018f;
            Stripe(1, Ice, inner + .02f, .932f, strip, strip + rise * .931f, .041f, exotic ? .017f : .016f);
            if (model == 0)
            {
                Stripe(1, Ice, .509f, .568f, strip, .546f, .044f, .017f);
                Stripe(1, Nickel, .568f, .881f, .546f, .623f, .043f, .012f);
            }
            if (model == 9 || luxury || rally)
                Stripe(1, Ice, inner + .017f, inner + .087f, strip, low + .047f, .042f, .015f);
            if (exotic || model == 5)
                Stripe(1, Ice, .615f, .917f, low + .051f, low + rise + .021f, .04f, .013f);
        }

        void Intake()
        {
            if (truck)
            {
                Panel(1, Seal, .632f, .917f, .158f, .339f, .019f, -.023f);
                Projector(1, .761f, .247f, .057f, Warm, .036f, false);
                return;
            }
            float a = exotic ? .472f : sport ? .603f : .568f;
            float top = exotic ? .53f : model == 11 ? .582f : .397f;
            float bottom = sport ? .137f : .169f;
            float rake = exotic ? .067f : .027f;
            float slope = exotic ? .057f : .02f;
            Panel(1, model == 5 ? Nickel : Graphite, a, .926f, bottom, top, .014f, rake, slope, .014f);
            Panel(1, sport ? Honeycomb : Soot, a + .029f, .897f, bottom + .032f, top - .025f, .022f, rake, slope, .009f);
            if (far) return;
            if (sport || luxury)
            {
                for (int i = 1; i <= 3; i++)
                {
                    float t = i * .24f;
                    float y = Mix(bottom + .03f, top - .032f, t);
                    Stripe(1, model == 5 ? Silver : Carbon, a + .039f + t * rake, .887f - t * rake, y, y + slope, .031f, .013f);
                }
                if (exotic || model == 11)
                    Stripe(1, Nickel, .823f, .73f, bottom + .043f, top + .006f, .041f, .027f);
            }
            else Projector(1, .747f, (top + bottom) * .5f + .014f, .046f, Warm, .031f, false);
        }

        void Tail()
        {
            bool band = sport || model == 5 || model == 11;
            Panel(-1, truck ? Graphite : Carbon, -.977f, .977f, .013f, truck ? .272f : .222f, .009f, .063f);
            if (band)
            {
                Panel(-1, Piano, -.973f, .973f, .61f, .881f, .008f, -.011f, 0, .017f);
                if (model == 5 || model == 11 || exotic)
                    Stripe(-1, Stop, -.871f, .871f, .811f, .811f, .021f, .013f);
            }
            if (model == 7)
            {
                Panel(-1, Piano, -.173f, .173f, .784f, .883f, .017f, 0, 0, .019f);
                Stripe(-1, Nickel, -.123f, .123f, .834f, .834f, .025f, .026f);
            }
            if (classic) Panel(-1, Silver, -.98f, .98f, .232f, .354f, .021f);
            else if (truck) Panel(-1, Nickel, -.631f, .631f, .059f, .17f, .017f, -.041f);
            else if (luxury || model == 1)
                Stripe(-1, Silver, -.764f, .764f, .595f, .595f, .017f, .018f);
            var half = mesh.Mark();
            TailLights();
            if (!far)
            {
                Stripe(-1, Ruby, .621f, .876f, .288f, .316f, .012f, .026f);
                if (truck || model == 9)
                    Stripe(-1, Seal, .383f, .658f, .587f, .98f, .005f, .009f);
                else if (!band)
                    Stripe(-1, Seal, .383f, .529f, .587f, .719f, .005f, .009f);
                Stripe(-1, Seal, .383f, .382f, .328f, .587f, .006f, .008f);
                Stripe(-1, Seal, 0, .383f, .328f, .328f, .007f, .008f);
                for (int i = 0; i < 3; i++)
                    Stripe(-1, Silver, .496f + .036f * i, .521f + .036f * i, .532f, .566f, .011f, .011f);
                if (sport || tune > 1)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float x = .087f + .137f * i;
                        Vector3 p = Face(-1, x, .109f, .011f);
                        mesh.Bar(Seal, p + forward * .151f - up * .066f, p - forward * .039f, right, .023f, .097f);
                    }
                }
            }
            if (sport || luxury || truck || tune > 0) Exhaust();
            mesh.Mirror(half);
            if (!sport && !luxury && !truck && tune == 0) Exhaust();
            Crest(-1, band ? .729f : model == 7 ? .694f : .756f, .032f);
            Registration(-1, model == 7 ? .286f : .459f);
        }

        void TailLights()
        {
            if (model == 2 || classic)
            {
                Panel(-1, classic ? Nickel : Piano, .452f, .933f, .572f, .871f, .013f, .009f, 0, .022f);
                Projector(-1, .593f, .724f, .084f, Stop, .026f, false);
                Projector(-1, .807f, .724f, .092f, Stop, .028f, false);
                Stripe(-1, Back, .536f, .657f, .562f, .562f, .017f, .021f);
                return;
            }
            if (model == 4)
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = .452f + .157f * i;
                    Panel(-1, Garnet, x, x + .117f, .633f, .864f, .024f, 0, .011f);
                    Stripe(-1, Stop, x + .025f, x + .097f, .653f, .838f, .037f, .037f);
                }
                Stripe(-1, Back, .444f, .59f, .572f, .572f, .017f, .019f);
                return;
            }
            if (truck || model == 9)
            {
                float inside = model == 9 ? .714f : .673f;
                Panel(-1, Piano, inside, .975f, .384f, .949f, .01f, .011f, 0, .022f);
                Panel(-1, Garnet, inside + .023f, .953f, .411f, .927f, .019f, .009f, 0, .017f);
                Panel(-1, Stop, inside + .041f, .932f, .715f, .895f, .026f, .013f, 0, .01f);
                Panel(-1, Ruby, inside + .041f, .932f, .442f, .559f, .028f);
                Stripe(-1, Stop, .915f, .918f, .46f, .812f, .033f, .024f);
                Stripe(-1, Back, inside + .054f, .86f, .599f, .599f, .027f, .025f);
                Stripe(-1, Turn, inside + .054f, .86f, .667f, .667f, .027f, .022f);
                if (model == 9) Stripe(-1, Stop, .416f, .81f, .742f, .766f, .022f, .034f);
                return;
            }
            float x0 = model == 0 ? .501f : exotic ? .31f : .396f;
            float bottom = exotic ? .697f : model == 0 ? .53f : .611f;
            float rise = model == 0 ? .094f : .046f;
            Panel(-1, Piano, x0, .958f, bottom, .843f, .018f, -.026f, rise, .017f);
            Panel(-1, Garnet, x0 + .024f, .935f, bottom + .03f, .829f, .024f, -.021f, rise, .01f);
            Stripe(-1, Stop, x0, .941f, .793f, .793f + rise, .032f, .027f);
            Stripe(-1, Stop, .941f, .868f, .793f + rise, bottom + rise + .062f, .033f, .025f);
            Stripe(-1, Stop, .868f, x0 + .197f, bottom + rise + .062f, bottom + .063f, .033f, .021f);
            Stripe(-1, Back, x0 + .047f, x0 + .152f, bottom + .062f, bottom + .068f, .038f, .018f);
            if (!far && !exotic)
                for (int i = 0; i < 5; i++)
                    Stripe(-1, Ruby, .621f + .046f * i, .65f + .046f * i, .713f + .008f * i, .777f + .008f * i, .031f, .017f);
        }

        void Exhaust()
        {
            float x = exotic ? .448f : .694f;
            int pipes = (model == 4 || model == 8 || tune == 3) && !truck ? 2 : 1;
            for (int i = 0; i < pipes; i++)
            {
                float r = sport || truck || luxury ? .061f : .047f;
                Vector3 origin = Face(-1, x + .147f * i, truck ? .094f : .118f, .047f);
                float flatten = luxury ? .668f : .924f;
                int n = far ? 8 : 18;
                if (!far)
                    mesh.Ring(Steel, origin, back, right, n, r, -.138f, r, -.006f, flatten);
                mesh.Ring(Silver, origin, back, right, n, r, -.006f, r * .811f, .005f, flatten);
                mesh.Ring(Soot, origin, back, right, n, r * .811f, .005f, 0, -.009f, flatten);
            }
        }
    }
}
