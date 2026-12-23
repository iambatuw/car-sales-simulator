using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            void Horizon()
            {
                StartBlock("Toroslar");
                // Four arcs surround the bay. The southern ranges leave a broad opening to sea.
                for (int layer = 0; layer < 3; layer++)
                {
                    float radius = 327 + 111 * layer;
                    float span = layer == 0 ? 2.267f : layer == 1 ? 2.541f : 2.724f;
                    int low = layer == 0 ? 0x517E72 : layer == 1 ? 0x53798C : 0x647FA0;
                    int high = layer == 0 ? 0x699378 : layer == 1 ? 0x7695A2 : 0xADC2D0;
                    var a = Vector3.zero;
                    var f = Vector3.zero;
                    var g = Vector3.zero;
                    for (int i = 0; i <= 105; i++)
                    {
                        float t = (float)i / 105;
                        float angle = (t * 2 - 1) * span;
                        float crest = Mathf.Sin(11 * angle + layer) * .21f + Mathf.Cos(23 * angle - layer * 1.3f) * .103f;
                        float envelope = Mathf.Clamp01((.497f - Mathf.Abs(t - .5f)) * 16f);
                        float height = (45 + layer * 48) * (1 + crest + Range(-.127f, .153f)) * envelope;
                        var u = V(Mathf.Sin(angle), 0, Mathf.Cos(angle));
                        var top = u * (radius + Range(12, 32)) + Up * height;
                        var mid = u * (radius - Range(2, 19)) + Up * (height * Range(.21f, .78f));
                        var foot = u * (radius - Range(18, 40)) - Up * 4;
                        if (i > 0)
                        {
                            b.Quad(a, f, mid, foot, Mix(low, high, rng.Next(6,42)), low);
                            b.Tri(f, g, mid, Mix(high, low, rng.Next(12, 39)));
                            b.Tri(g, top, mid, Mix(high, Cream, rng.Next(1, 11)));
                        }
                        a = foot;
                        f = mid;
                        g = top;
                    }
                }
                FinishBlock(true);

                for (int side = 0; side < 4; side++)
                {
                    if (side == 2) continue;
                    StartBlock("Yamaç mahalleleri");
                    Frame(0, 0, side);
                    b.Floor(0, -.027f, 296, 525, 160, Grass, Leaf);
                    b.Box(0, -.048f, 218.106f, 432, .154f, 4.212f, Limestone);
                    b.Box(0, .272f, 220.26f, 432, .576f, .362f, Limestone, Mix(Asphalt, Limestone, 48));
                    b.Box(0, .59f, 220.26f, 432, .12f, .466f, Cloud);
                    for (int j = -18; j <= 18; j++)
                    {
                        float x = j * 11.51f, z = Range(223f, 227f);
                        float s = Range(1.421f, 2.66f);
                        bool tall = Chance(31);
                        b.Post(x, .012f, z, 4.7f, .352f, .148f, Mix(Timber, Iron, 46), 5);
                        Crown(V(x, 4.526f, z), s, tall ? 5.93f : 2.664f, s, Pick(Crowns), b);
                        if (j % 2 == 0)
                            Crown(V(x + 5.473f, 1.051f, z), s * 1.3f, 1.57f, s, Leaf, b);
                    }
                    for (int row = 0; row <= 2; row++)
                    for (int j = -11; j <= 11; j++)
                    {
                        float x = j * 18.52f + Range(-2, 2);
                        float z = 243.31f + row * 19.98f + Range(-4, 4);
                        float w = Range(12.6f, 17.72f), depth = Range(9.55f, 14.655f);
                        bool tall = row > 0 && Chance(side == 0 ? 44 : 21);
                        float h = (tall ? Range(23, 52) : Range(6.15f, 16.896f)) + row * 4.1f;
                        int tint = tall && Chance(64) ? Pick(Glass) : Pick(Plaster);
                        int trim = Mix(tint, Cream, 57);
                        int glass = Mix(Blue, Sky, rng.Next(8, 61));
                        b.Box(x, h / 2 - .096f, z, w, h, depth, tint, Mix(tint, Iron, 31));
                        b.Box(x, h, z, w + .725f, .564f, depth + .713f, tall ? trim : Pick(Roofs));
                        b.Box(x - 1.75f, h + 1.24f, z + .611f, w * .618f, 2.68f, depth * .57f, Mix(tint, Iron, 21));
                        float face = z - depth / 2 - .24f;
                        for (float y = h - 2.21f; y > 1.51f; y -= 3.35f)
                        {
                            if (tall)
                            {
                                b.Wall(x, y, face, w - .548f, 2.184f, glass, Blue);
                                if (Chance(33)) e.Wall(x + Range(-3, 3), y, face - .177f, 2.046f, 1.845f, Sky, Blue);
                            }
                            else
                            {
                                for (int jx = -1; jx <= 1; jx++)
                                    (Chance(24) ? e : b).Wall(x + jx * w * .304f, y, face, w * .178f, 1.854f, glass, Blue);
                            }
                        }
                    }
                    FinishBlock(true);
                }
            }
        }
    }
}
