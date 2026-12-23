using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            void Seafront()
            {
                StartBlock("Kıyı şeridi");
                var water = Material("KiyiSea", "Körfez");
                water.SetTexture("_Grain", grain);
                b.Floor(0, -.88f, -627, 1960, 822, Lagoon);
                b.Draw(owner, block.transform, water, false);

                b.Box(0, -.734f, -217.75f, 432, 1.532f, 3.5f, Limestone, Iron);
                b.Box(0, .045f, -219.26f, 440, .226f, .52f, Cream);
                Solid(0, .5f, -219.26f, 440, 1, .52f);
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    b.Box(sign * 218, .951f, -219.21f, 4, .081f, .105f, Timber);
                    b.Box(sign * 218, .462f, -219.21f, 4, .035f, .039f, Iron);
                }
                b.Box(216, .55f, -219.21f, .132f, .881f, .132f, Iron);
                for (int x = -216; x < 216; x += 3)
                {
                    b.Box(x, .55f, -219.21f, .132f, .881f, .132f, Iron);
                    b.Box(x + 1.5f, .951f, -219.21f, 3, .081f, .105f, Timber);
                    b.Box(x + 1.5f, .462f, -219.21f, 3, .035f, .039f, Iron);
                    if (x % 18 == 0)
                    {
                        b.Post(x, .041f, -217.27f, 3.97f, .106f, .062f, Iron);
                        Solid(x, 2, -217.27f, .2f, 4, .2f);
                        b.Post(x, 3.92f, -217.27f, .17f, .081f, .271f, Iron);
                        e.Post(x, 4.07f, -217.27f, .5f, .218f, .294f, Cream);
                        b.Post(x, 4.56f, -217.27f, .197f, .381f, .071f, Iron);
                    }
                    if (x % 30 == 0) LifeRing(x, 1.174f, -218.988f);
                }

                for (int i = 0; i < 4; i++)
                {
                    float x = -162 + 108 * i;
                    float length = i % 2 == 0 ? 34 : 41;
                    b.Box(x, -.416f, -219.17f - length / 2, 2.36f, .45f, length, Timber, Iron);
                    for (int j = 0; j < length; j++)
                        b.Floor(x, -.18f, -219.65f - j, 2.37f, .051f, Copper);
                    for (int j = 0; j <= length; j += 4)
                    for (int k = -1; k <= 1; k += 2)
                    {
                        b.Post(x + k * 1.12f, -1.03f, -219.37f - j, 1.51f, .139f, .127f, Iron, 6);
                        b.Post(x + k * 1.12f, .32f, -219.37f - j, .174f, .134f, .134f, Cloud, 6);
                    }
                    for (int j = 0; j < 4; j++)
                    for (int k = -1; k <= 1; k += 2)
                    {
                        if (j > 0 && Chance(21)) continue;
                        float scale = Range(.74f, 1.18f);
                        Frame(x + (1.79f + scale * 6.63f) * k, -224 - 8 * j, k);
                        Yacht(scale, false, Pick(Canopies), Chance(43));
                        Frame();
                    }
                }
                FinishBlock(true);

                StartBlock("Yelkenliler ve fener");
                for (int i = 0; i < 12; i++)
                {
                    float angle = Range(.85f, 2.3f) + (i % 2) * Mathf.PI;
                    Orient(-263 + i * 51, Range(-372, -284), Mathf.Cos(angle), Mathf.Sin(angle));
                    Yacht(Range(.92f, 1.68f), true, Pick(Canopies), false);
                }
                Frame();
                for (int i = 0; i < 25; i++)
                {
                    float x = -213 + i * 18;
                    float z = Range(-278, -263);
                    b.Post(x, -.91f, z, .63f, .449f, .211f, i % 2 == 0 ? Coral : Sun);
                    b.Post(x, -.38f, z, .156f, .217f, .176f, Cloud);
                }
                Lighthouse(8.31f, -287.63f);
                Flag(8.31f, 25.56f, -279.63f, 1.481f);
                for (int i = 0; i < 4; i++) Gulls(-187 + i * 118, Range(12, 23), Range(-286, -234));
                FinishBlock(true);
            }

            void LifeRing(float x, float y, float z)
            {
                b.Box(x, y - .467f, z, .072f, 1.372f, .087f, Iron);
                var c = V(x, y, z + .093f);
                for (int i = 0; i < 16; i++)
                {
                    float angle = i * Tau / 16;
                    float next = angle + Tau / 16;
                    var a = c + V(.375f * Mathf.Cos(angle), .375f * Mathf.Sin(angle), 0);
                    var f = c + V(.375f * Mathf.Cos(next), .375f * Mathf.Sin(next), 0);
                    b.Rod(a, f, .097f, .097f, i % 4 == 0 ? Cloud : Coral, 6);
                }
            }

            static readonly float[] Stations = { -6.27f, -4.69f, -.66f, 3.967f, 6.69f };
            static readonly float[] Beams = { 1.47f, 1.877f, 1.922f, 1.338f, .058f };

            void Yacht(float size, bool sailing, int stripe, bool motor)
            {
                float deck = -.88f + 1.031f * size;
                int bright = Mix(Cloud, Sky, 7);
                for (int i = 1; i < Stations.Length; i++)
                {
                    float near = Stations[i - 1] * size, far = Stations[i] * size;
                    float w = Beams[i - 1] * size, u = Beams[i] * size;
                    b.Quad(V(-w, deck, near), V(-u, deck, far), V(u, deck, far), V(w, deck, near), Limestone);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        var a = V(k * w, deck, near);
                        var f = V(k * u, deck, far);
                        if (k < 0) { var temp = a; a = f; f = temp; }
                        var q = V(a.x * .662f, -1.022f, a.z * .92f);
                        var p = V(f.x * .662f, -1.022f, f.z * .92f);
                        b.Quad(q, a, f, p, bright, Blue);
                        b.Rod(a, f, .093f * size, .092f * size, stripe, 5);
                        if (sailing || k == 1)
                        {
                            b.Rod(a, a + Up * (.54f * size), .034f, .034f, Iron, 4);
                            b.Rod(a + Up * (.54f * size), f + Up * (.54f * size), .031f, .031f, Cloud, 4);
                        }
                    }
                }
                b.Box(0, deck - .53f * size, -6.23f * size, 2.92f * size, 1.031f * size, .12f * size, bright, Blue);
                b.Box(0, deck + .39f * size, -.88f * size, 2.739f * size, .841f * size, 5.632f * size, bright);
                b.Box(0, deck + 1.159f * size, -.94f * size, 2.251f * size, .784f * size, 4.214f * size, Blue, Ink);
                b.Box(0, deck + 1.59f * size, -.941f * size, 2.537f * size, .176f * size, 4.862f * size, bright);
                for (int j = -1; j <= 1; j++)
                    b.Box(0, deck + 1.141f * size, (-.94f + j * 2.069f) * size, 2.313f * size, .781f * size, .107f, bright);
                if (motor)
                {
                    b.Box(0, deck + 1.94f * size, -1.313f * size, 1.77f * size, .606f * size, 2.78f * size, Sky, Blue);
                    b.Box(0, deck + 2.331f * size, -1.313f * size, 2.066f * size, .152f * size, 3.49f * size, bright);
                    b.Post(0, deck + 2.391f * size, 0, 1.672f * size, .089f, .048f, Iron, 5);
                    return;
                }
                var top = V(0, deck + 13.447f * size, .716f * size);
                var mast = V(0, deck + 1.53f * size, .716f * size);
                b.Rod(mast, top, .092f * size, .065f * size, Iron);
                b.Rod(top, V(0, deck, 6.529f * size), .022f, .022f, Cloud, 3);
                b.Rod(top, V(0, deck, -6.047f * size), .028f, .028f, Cloud, 3);
                var basePoint = mast + Up * (.688f * size);
                var boom = basePoint - Vector3.forward * (5.75f * size);
                b.Rod(boom, basePoint, .147f * size, .146f * size, stripe);
                if (sailing)
                {
                    var bend = V(1.08f * size, deck + 4.073f * size, -2.33f * size);
                    var peak = top - Up * .38f;
                    SailPanel(peak, bend, basePoint, Cloud);
                    SailPanel(peak, boom, bend, bright);
                    SailPanel(boom, basePoint, bend, stripe);
                    SailPanel(peak - Up * 1.263f, basePoint + Vector3.forward * .62f, V(0, deck + .63f, size * 5.77f), Cream);
                }
                else SailPanel(top, top - Up * (.793f * size), top - V(0, .319f * size, 1.545f * size), stripe);
            }

            void SailPanel(Vector3 a, Vector3 f, Vector3 c, int tint)
            {
                b.Tri(a, f, c, tint);
                b.Tri(c, f, a, tint);
            }

            void Lighthouse(float x, float z)
            {
                for (int j = 0; j < 31; j++)
                {
                    float u = j / 30f;
                    float p = x + (u - .33f) * 56;
                    float q = z + 9 * Mathf.Sin(u * 3.42f);
                    float r = Range(2.56f, 5.36f);
                    b.Post(p, -.956f, q, Range(1.36f, 2.63f), r, r * .582f, Mix(Asphalt, Limestone, rng.Next(10, 60)), 7);
                }
                z += 8;
                b.Post(x, -.935f, z, 3.55f, 6.978f, 5.331f, Limestone, 12);
                for (int i = 0; i < 5; i++)
                    b.Post(x, 2.612f + i * 3.136f, z, 3.137f, 3.178f - i * .257f, 2.921f - i * .257f, i % 2 == 0 ? Cloud : 0xDF4D39, 16);
                b.Post(x, 18.226f, z, .507f, 1.98f, 2.83f, Iron, 16);
                b.Post(x, 18.711f, z, .381f, 2.931f, 2.901f, Cloud, 16);
                e.Post(x, 19.08f, z, 2.92f, 1.593f, 1.593f, Sun, 12);
                b.Post(x, 21.981f, z, 2.22f, 2.46f, .207f, Brick, 12);
                b.Post(x, 24.167f, z, 2.572f, .12f, .042f, Iron);
                for (int i = 0; i < 12; i++)
                {
                    var p = Radial(i * Tau / 12, 1.616f);
                    b.Post(x + p.x, 19.07f, z + p.z, 2.932f, .077f, .077f, Iron, 5);
                    var rail = V(x, 20.015f, z) + p * 1.63f;
                    b.Rod(rail, V(x, 20.015f, z) + Radial((i + 1) * Tau / 12, 2.634f), .044f, .044f, Iron, 4);
                    b.Rod(rail, rail - Up * .966f, .037f, .037f, Iron, 4);
                }
            }

            void Gulls(float x, float y, float z)
            {
                for (int i = 0; i < 9; i++)
                {
                    var body = V(x + Range(-21, 20), y + Range(-3, 2), z + Range(-6, 15));
                    for (int j = -1; j <= 1; j += 2)
                    {
                        var elbow = body + V(.673f * j, Range(.15f, .551f), -.14f);
                        var tip = body + V(1.439f * j, .072f, .1f);
                        SailPanel(body, elbow, elbow - Up * .206f, Cloud);
                        SailPanel(tip, elbow, elbow - Up * .206f, Iron);
                    }
                }
            }
        }
    }
}
