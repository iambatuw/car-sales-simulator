using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            void PocketGarden(float x, float z)
            {
                Frame(x, z);
                b.Floor(0, .032f, 0, 14.84f, 14.24f, 0xDEC2A1);
                for (int i = -1; i <= 1; i += 2)
                {
                    Tree(5.4f * i, 4.83f, .96f);
                    Planter(0, i * 6.51f, 7.86f, .45f);
                    Parasol(i * 3.22f, i * 1.33f, i == 1 ? Brick : Lagoon);
                }
            }

            void Parasol(float x, float z, int cloth)
            {
                Solid(x, .461f, z, 1.42f, .95f, 1.42f);
                b.Post(x, .052f, z, .732f, .153f, .092f, Iron);
                b.Post(x, .771f, z, .086f, .78f, .78f, Timber, 10);
                b.Post(x, .84f, z, 1.91f, .054f, .054f, Copper, 5);
                b.Post(x, 2.692f, z, .282f, .083f, .058f, Copper, 6);
                var center = V(x, 2.88f, z);
                for (int i = 0; i < 10; i++)
                {
                    var a = V(x, 2.358f, z) + Radial(i * Tau / 10, 2.045f);
                    var f = V(x, 2.358f, z) + Radial((i + 1) * Tau / 10, 2.045f);
                    int tint = i % 2 == 0 ? Cream : cloth;
                    b.Tri(a, center, f, tint);
                    b.Tri(f, center, a, tint);
                    b.Quad(a - Up * .137f, a, f, f - Up * .137f, tint);
                }
                for (int i = -1; i <= 1; i += 2)
                {
                    b.Box(x + i * 1.15f, .493f, z, .53f, .087f, .53f, Timber);
                    b.Box(x + i * 1.39f, .762f, z, .081f, .612f, .53f, Timber);
                    for (int j = -1; j <= 1; j += 2)
                        d.Box(x + i * 1.15f, .266f, z + j * .203f, .482f, .451f, .066f, Iron);
                }
            }

            void Planter(float x, float z, float length, float h)
            {
                b.Box(x, h * .5f, z, length, h, .837f, Limestone, Mix(Limestone, Iron, 44));
                b.Box(x, h, z, length + .141f, .113f, .974f, Cream);
                b.Box(x, h + .195f, z, length - .231f, .452f, .817f, Myrtle, Pine);
                Solid(x, .36f, z, length, .72f, .83f);
                int petals = Chance(43) ? Rose : Sun;
                int count = Mathf.Max(4, (int)(length / .436f));
                for (int i = 0; i < count; i++)
                {
                    float px = x + (i - count * .5f + .5f) * ((length - .3f) / count);
                    float height = Range(.366f, .551f);
                    d.Box(px, h + .372f, z, .44f, height, .76f, Mix(Myrtle, Lime, rng.Next(16, 71)), Leaf);
                    if (Chance(72))
                        d.Post(px, h + .5f * height + .34f, z + Range(-.3f, .3f), .153f, .092f, .143f, petals, 5);
                }
            }

            void Park(bool clock)
            {
                Frame();
                b.Post(0, .026f, 0, .008f, 8.66f, 8.66f, Timber, 32);
                b.Post(0, .034f, 0, .005f, 8.37f, 8.37f, Limestone, 32);
                if (clock)
                {
                    ClockTower();
                    Frame();
                    Flagpole(-5.38f, -4.07f);
                }
                else Fountain(cx == 0);

                for (int i = 0; i < 4; i++)
                {
                    Frame(0, 0, i);
                    b.Floor(11.11f, .033f, 11.11f, 13.22f, 13.22f, Grass, Mix(Leaf, Grass, 65));
                    b.Floor(4.435f, .037f, 11.11f, .131f, 13.46f, Gold);
                    b.Floor(11.11f, .037f, 4.435f, 13.44f, .131f, Gold);
                    Tree(13.21f, 14.7f, Range(1, 1.48f));
                    Tree(15.486f, 8.55f, Range(.83f, 1.13f), true);
                    if (cz < 0) Palm(6.8f, 10.54f, Range(6.82f, 8.63f), 1.03f);
                    else Tree(7.56f, 12.63f, Range(.97f, 1.07f));
                    Planter(11.42f, 5.85f, 9.62f, .415f);
                    Bench(10.59f, 3.92f);
                    if (i % 2 == 0 && !clock) Parasol(6.69f, 15.91f, i == 0 ? Lagoon : Coral);
                    if (clock)
                    {
                        d.Floor(0, .036f, 13.325f, .128f, 9.202f, Copper);
                        for (int k = -1; k <= 1; k += 2) d.Floor(3.285f * k, .036f, 13.332f, .118f, 10.92f, Copper);
                    }
                }
            }

            void Fountain(bool sails)
            {
                Solid(0, .358f, 0, 6.55f, .731f, 6.55f);
                b.Post(0, .039f, 0, .419f, 4.66f, 4.51f, Lagoon, 28);
                b.Post(0, .446f, 0, .171f, 4.76f, 4.76f, Cloud, 28);
                b.Post(0, .616f, 0, .016f, 4.293f, 4.293f, 0x49BFCE, 28);
                b.Post(0, .638f, 0, .42f, 1.69f, 1.49f, Cream, 16);
                for (int i = 0; i < 12; i++)
                {
                    var dir = Radial(Tau * (i + .5f) / 12, 1);
                    var a = dir * 3.72f + Up * .642f;
                    for (int j = 1; j <= 6; j++)
                    {
                        float t = j / 6f;
                        var point = dir * (3.72f - 1.98f * t) + Up * (.654f + 4.78f * t * (1 - t));
                        b.Rod(a, point, .044f, .039f, 0xAFF7F2, 4);
                        a = point;
                    }
                    e.Rod(dir * 1.624f + Up * .683f, dir * 1.624f + Up * .817f, .086f, .078f, Seafoam);
                }

                if (sails)
                {
                    b.Post(0, 1.04f, 0, 8.791f, .146f, .062f, Gold);
                    for (int i = 0; i < 3; i++)
                    {
                        var u = Radial(Tau * i / 3 + .08f, 1);
                        var v = V(-u.z, 0, u.x);
                        int tint = i == 0 ? Coral : i == 1 ? Lagoon : Cloud;
                        var peak = u * .13f + Up * (9.54f - i * 1.47f);
                        var basePoint = u * .13f + Up * (1.24f + i * .413f);
                        var foot = u * (2.182f + i * .162f) + Up * 2.152f;
                        var bend = u * 1.44f + v * 1.04f + Up * (4.83f - i * .57f);
                        b.Quad(basePoint, peak, bend, foot, tint, Mix(tint, Blue, 31));
                        b.Quad(foot, bend, peak, basePoint, tint, Mix(tint, Blue, 31));
                        d.Rod(foot, bend, .045f, .044f, Gold);
                        d.Rod(bend, peak, .044f, .036f, Gold);
                    }
                }
                else
                {
                    b.Post(0, 1.036f, 0, 2.322f, .766f, .374f, Limestone);
                    b.Post(0, 3.3f, 0, .546f, .52f, 1.86f, Cream, 14);
                    b.Post(0, 3.81f, 0, .072f, 1.904f, 1.904f, Lagoon, 14);
                    b.Post(0, 3.88f, 0, 1.126f, .34f, .165f, Cloud);
                    Crown(V(0, 5.131f, 0), .325f, .528f, .327f, Gold, b);
                }
            }

            void ClockTower()
            {
                Solid(0, 11, 0, 5.85f, 22, 5.85f);
                b.Box(0, .36f, 0, 6.52f, .659f, 6.52f, Limestone);
                b.Box(0, 3.32f, 0, 5.65f, 5.48f, 5.65f, Cream, Limestone);
                b.Box(0, 6.171f, 0, 6.304f, .392f, 6.304f, Tile, Brick);
                b.Box(0, 10.698f, 0, 4.01f, 8.68f, 4.01f, Cream, 0xE4B179);
                b.Box(0, 14.975f, 0, 4.45f, .337f, 4.45f, Copper);
                b.Box(0, 15.25f, 0, 4.87f, .23f, 4.87f, Cloud);
                b.Box(0, 17.372f, 0, 4.18f, 4.021f, 4.18f, Limestone);
                b.Box(0, 19.391f, 0, 4.759f, .365f, 4.759f, Copper);
                b.Box(0, 19.72f, 0, 5.176f, .318f, 5.176f, Lagoon);
                b.Post(0, 19.822f, 0, 4.292f, 3.274f, .29f, 0x256D73, 8);
                b.Post(0, 24.046f, 0, 1.863f, .169f, .018f, Gold);
                for (int side = 0; side < 4; side++)
                {
                    Frame(0, 0, side);
                    Arch(0, .687f, -2.872f, 3.4f, 4.591f, Blue);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        b.Post(s * 2.355f, .71f, -2.822f, 4.93f, .265f, .207f, Cloud);
                        b.Post(s * 2.355f, 5.534f, -2.822f, .38f, .226f, .451f, Copper);
                        b.Post(s * 1.66f, 6.36f, -2.017f, 8.588f, .19f, .151f, Cloud);
                        Arch(s * .669f, 8.68f, -2.044f, .852f, 4.58f, Lagoon);
                    }

                    var c = V(0, 17.324f, -2.102f);
                    b.Rod(c, c - Vector3.forward * .159f, 1.708f, 1.602f, Iron, 24, true);
                    e.Rod(c - Vector3.forward * .16f, c - Vector3.forward * .18f, 1.423f, 1.42f, Cream, 24, true);
                    for (int i = 0; i < 12; i++)
                    {
                        float t = Tau * i / 12;
                        var dir = V(Mathf.Cos(t), Mathf.Sin(t), 0);
                        var dial = c - Vector3.forward * .2f;
                        b.Rod(dial + dir * 1.133f, dial + dir * 1.331f, .051f, .047f, Iron, 5);
                    }
                    var hub = c - Vector3.forward * .259f;
                    b.Rod(hub, hub + V(-.687f, .389f, 0), .084f, .058f, Ink);
                    b.Rod(hub, hub + V(.978f, .504f, 0), .063f, .042f, Ink);
                }
            }

            void Arch(float x, float y, float z, float width, float height, int color)
            {
                float r = width / 2;
                float h = height - r;
                int lower = Mix(color, Ink, 57);
                b.Wall(x, y + h / 2, z, width, h, color, lower);
                var center = V(x, y + h, z);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI / 8, c = (i + 1) * Mathf.PI / 8;
                    var u = V(Mathf.Cos(a), Mathf.Sin(a), 0);
                    var v = V(Mathf.Cos(c), Mathf.Sin(c), 0);
                    b.Tri(center, center + v * r, center + u * r, color);
                    b.Quad(center + u * r, center + v * r, center + v * (r + .149f), center + u * (r + .149f), Cloud);
                }
                d.Wall(x, y + h * .5f, z - .024f, .081f, h, Cream);
                d.Wall(x, y + h, z - .024f, width, .074f, Cream);
            }

            void Dome(float y, float radius, int color)
            {
                float baseY = y, r = radius;
                for (int i = 1; i <= 6; i++)
                {
                    float t = i * Mathf.PI / 12;
                    float topY = y + Mathf.Sin(t) * radius * .876f;
                    float newR = Mathf.Max(.055f, Mathf.Cos(t) * radius);
                    b.Rod(V(0, baseY, 0), V(0, topY, 0), r, newR, Mix(color, Cloud, i * 4), 24);
                    baseY = topY;
                    r = newR;
                }
                b.Post(0, baseY - .238f, 0, 1.881f, .217f, .036f, Gold);
                b.Post(0, baseY + .23f, 0, .327f, .342f, .211f, Gold);
            }

            void Courtyard()
            {
                Frame();
                Solid(0, 6, 0, 17.22f, 12, 17.22f);
                b.Box(0, 5.193f, 0, 17.172f, 10.381f, 17.172f, Cloud, Limestone);
                b.Box(0, 10.231f, 0, 18.217f, .556f, 18.217f, 0x477C85);
                b.Post(0, 10.44f, 0, 2.663f, 8.31f, 8.03f, Cream, 16);
                b.Post(0, 13.013f, 0, .368f, 8.378f, 8.275f, 0x316771, 24);
                Dome(13.321f, 8.096f, 0x468388);
                for (int i = 0; i < 4; i++)
                {
                    Frame(0, 0, i);
                    for (int j = -2; j <= 2; j++)
                    {
                        Arch(j * 3.031f, 6.292f, -8.619f, 1.61f, 2.882f, Blue);
                        Arch(j * 3.031f, j == 0 ? .122f : 1.135f, -8.619f, 1.95f, j == 0 ? 4.37f : 3.36f, j == 0 ? Timber : Lagoon);
                    }
                    b.Box(0, 5.396f, -8.879f, 17.17f, .268f, 1.661f, Cream, Limestone);
                    for (int k = -1; k <= 1; k += 2)
                        b.Post(7.856f * k, .06f, -8.71f, 9.976f, .337f, .276f, Cream);
                    Planter(8.83f, 15.53f, 11.1f, .55f);
                    Tree(7.77f, 14.01f, 1.12f, true);
                    Tree(-3.73f, 15.37f, 1.06f, true);
                    Bench(-5.71f, 14.811f);
                }
                Frame();
                Flagpole(11.46f, -11.12f);
                Frame(-10.97f, 10.98f);
                Solid(0, 12.5f, 0, 2.425f, 25, 2.425f);
                b.Post(0, 0, 0, 6.173f, 1.829f, 1.42f, Limestone, 12);
                b.Post(0, 6.121f, 0, 15.266f, 1.218f, .937f, Cloud, 12);
                b.Post(0, 20.83f, 0, 1.281f, .936f, 1.872f, Limestone, 12);
                b.Post(0, 22.061f, 0, 1.071f, 1.929f, 1.93f, Cream, 12);
                b.Post(0, 23.13f, 0, 6.18f, .903f, .855f, Cloud, 12);
                e.Post(0, 23.267f, 0, .266f, .929f, .934f, Cream, 12);
                b.Post(0, 29.223f, 0, 7.28f, 1.231f, .093f, 0x32727B, 12);
                b.Post(0, 36.47f, 0, 1.429f, .122f, .017f, Gold);
            }
        }
    }
}
