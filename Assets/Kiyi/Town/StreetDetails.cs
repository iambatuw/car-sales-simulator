using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            // Additional street-level dressing uses a separate seed, preserving the town layout.
            readonly System.Random details = new System.Random(632);

            void RetailDisplay(string label, float width, float z, int door, int stripe)
            {
                bool cafe = label.Contains("KAFE") || label.Contains("ÇAY") || label.Contains("KAHVE");
                bool chemist = label.Contains("ECZANE");
                bool florist = label.Contains("ÇİÇEK");
                bool grocer = label.Contains("MANAV") || label.Contains("BAKKAL");
                float pos = (door < 2 ? 1 : -1) * width * .237f;
                if (cafe || chemist || florist || grocer)
                {
                    float bx = (door < 2 ? 1 : -1) * (width * .5f - .72f);
                    d.Box(bx, 3.62f, z - 1.146f, .088f, .089f, 2.152f, Iron);
                    d.Box(bx, 3.19f, z - 1.676f, .211f, 1.02f, 1.03f, Iron);
                    int tint = chemist ? 0xCF3432 : stripe;
                    d.Box(bx, 3.18f, z - 1.676f, .241f, .901f, .915f, tint);
                    if (chemist)
                    {
                        e.Box(bx, 3.18f, z - 1.676f, .27f, .65f, .207f, Cloud);
                        e.Box(bx, 3.18f, z - 1.676f, .268f, .206f, .65f, Cloud);
                    }
                    else if (cafe)
                    {
                        e.Box(bx, 3.095f, z - 1.656f, .272f, .294f, .411f, Cream);
                        e.Box(bx, 2.874f, z - 1.676f, .27f, .055f, .617f, Cream);
                        e.Box(bx, 3.136f, z - 1.899f, .27f, .123f, .125f, Cream);
                        for (int i = -1; i <= 1; i++)
                            e.Box(bx, 3.413f, z - 1.65f + i * .134f, .27f, .177f - .058f * Mathf.Abs(i), .047f, Cream);
                    }
                    else
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            float t = i * Tau / 6;
                            float py = 3.18f + .215f * Mathf.Cos(t), pz = z - 1.676f + .215f * Mathf.Sin(t);
                            d.Rod(V(bx - .142f, py, pz), V(bx + .142f, py, pz), .105f, .105f, Cloud, 6, true);
                        }
                        d.Rod(V(bx - .153f, 3.18f, z - 1.676f), V(bx + .153f, 3.18f, z - 1.676f), .139f, .139f, Sun, 7, true);
                    }
                }
                if (grocer || florist)
                {
                    float pz = z - 1.015f;
                    Solid(pos, .419f, pz, 3.673f, .819f, .959f);
                    b.Box(pos, .438f, pz, 3.674f, .812f, .961f, Timber, Mix(Timber, Ink, 51));
                    for (int k = 0; k < 4; k++)
                    {
                        float x = pos - 1.335f + k * .89f;
                        int tone = k == 0 ? Rose : k == 1 ? Lime : k == 2 ? Sun : Coral;
                        d.Box(x, .893f, pz, .807f, .11f, .893f, Copper);
                        d.Box(x, .861f, pz - .455f, .818f, .24f, .058f, Limestone);
                        for (int i = -1; i <= 1; i++)
                        for (int j = -1; j <= 1; j++)
                        {
                            float px = x + i * .235f;
                            float q = pz + j * .222f;
                            float h = .974f + details.Next(4) * .036f;
                            if (florist)
                            {
                                d.Post(px, .917f, q, .217f, .072f, .118f, Brick, 6);
                                d.Post(px, 1.121f, q, h - .675f, .086f, .117f, Myrtle, 5);
                                h += .49f;
                            }
                            d.Post(px, h - .039f, q, .131f, .104f, .081f, Mix(tone, Cream, details.Next(17)), 5);
                        }
                        d.Wall(x, .812f, pz - .492f, .346f, .183f, Ink);
                        d.Wall(x, .828f, pz - .502f, .226f, .031f, Cream);
                        d.Wall(x, .775f, pz - .502f, .156f, .023f, Cream);
                    }
                }
                else if (cafe)
                {
                    float pz = z - 1.293f;
                    d.Post(pos, .04f, pz, .173f, .412f, .242f, Iron, 8);
                    d.Post(pos, .184f, pz, .779f, .072f, .072f, Iron);
                    d.Post(pos, .941f, pz, .082f, .542f, .542f, Timber, 10);
                    Solid(pos, .501f, pz, .957f, 1.04f, .957f);
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        float px = pos + sign * .827f;
                        d.Post(px, .042f, pz, .543f, .227f, .103f, Iron, 6);
                        d.Post(px, .58f, pz, .086f, .244f, .251f, Timber, 8);
                        d.Post(pos + sign * .241f, 1.027f, pz, .029f, .132f, .132f, Cream, 8);
                        d.Post(pos + sign * .241f, 1.055f, pz, .127f, .055f, .081f, Brick, 7);
                    }
                }

                if (cz <= -120 || florist)
                {
                    float x = (door < 2 ? 1 : -1) * (width / 2 - .28f);
                    int hue = details.Next(2) == 0 ? 0xCB3C73 : 0xE85F8A;
                    for (int i = 0; i < 19; i++)
                    {
                        float delta = i <= 8 ? .19f * i : 1.52f - (i - 8) * .143f;
                        float px = x + (x > 0 ? -1 : 1) * (i < 9 ? .09f * i : .72f - (i - 9) * .07f);
                        float py = 3.08f + delta;
                        float q = z - .454f - .037f * details.Next(6);
                        d.Post(px, py, q, .271f, .187f, .227f, Pine, 5);
                        d.Post(px + .063f, py + .097f, q - .146f, .223f, .126f, .164f, Mix(hue, Cream, details.Next(21)), 5);
                    }
                }
            }

            void Flag(float x, float y, float z, float h)
            {
                const int scarlet = 0xDA213C;
                float half = h / 2;
                var left = V(x, y, z);
                var right = left + Vector3.right * (1.5f * h);
                var up = Up * half;
                b.Quad(left - up, left + up, right + up, right - up, scarlet, 0xBD2030);
                b.Quad(right - up, right + up, left + up, left - up, scarlet, 0xBD2030);
                var moon = left + Vector3.right * (.5f * h);
                var sun = moon + Vector3.right * (.0625f * h);
                var star = left + Vector3.right * (.885f * h);
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    var depth = Vector3.forward * (.023f * sign);
                    for (int i = 0; i < 24; i++)
                    {
                        float t = sign * Tau * i / 24, q = sign * Tau * (i + 1) / 24;
                        var a = V(Mathf.Cos(t), Mathf.Sin(t), 0);
                        var f = V(Mathf.Cos(q), Mathf.Sin(q), 0);
                        b.Tri(moon + depth, moon + depth + a * (.25f * h), moon + depth + f * (.25f * h), Cloud);
                        b.Tri(sun + depth * 2, sun + depth * 2 + a * (.20f * h), sun + depth * 2 + f * (.20f * h), scarlet);
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        float t = Mathf.PI + sign * Tau * i / 10, q = Mathf.PI + sign * Tau * (i + 1) / 10;
                        var a = V(Mathf.Cos(t), Mathf.Sin(t), 0) * (i % 2 == 0 ? .125f : .049f);
                        var f = V(Mathf.Cos(q), Mathf.Sin(q), 0) * (i % 2 == 0 ? .049f : .125f);
                        b.Tri(star + depth * 3, star + depth * 3 + a * h, star + depth * 3 + f * h, Cloud);
                    }
                }
            }

            void Flagpole(float x, float z)
            {
                b.Post(x, .04f, z, .526f, .35f, .234f, Iron);
                b.Post(x, .553f, z, 10.031f, .091f, .052f, Cream);
                b.Post(x, 10.52f, z, .228f, .107f, .074f, Gold);
                Flag(x, 9.473f, z, 1.705f);
                Solid(x, 5, z, .243f, 10, .243f);
            }
        }
    }
}
