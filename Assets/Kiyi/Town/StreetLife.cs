using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            static readonly int[] Crowns = { Leaf, Myrtle, 0x6BA954, 0x389868, 0x8DB95C, 0x5C9D67 };

            void StreetFurniture()
            {
                for (int side = 0; side < 4; side++)
                {
                    Frame(0, 0, side);
                    StreetLamp(13.4f, -20.23f);
                    bool palm = cz < 0 || (side & 1) == 0 || Chance(40);
                    AvenueTree(-14.16f, -19.78f, palm);
                    if (Chance(73)) AvenueTree(-1.16f, -20.13f, palm);
                    if (Chance(54)) Bench(6.8f, -19.59f);
                    if (Chance(35)) WasteBin(9.09f, -19.53f);
                    if (side == 1 || side == 3) CrossingSign(19.25f, -20.3f);
                }
            }

            void AvenueTree(float x, float z, bool palm)
            {
                d.Post(x, .027f, z, .023f, .93f, .93f, Iron, 12);
                d.Post(x, .05f, z, .011f, .81f, .81f, Mix(Timber, Iron, 60), 12);
                if (palm) Palm(x, z, Range(5.4f, 8.3f), Range(.84f, 1.16f));
                else Tree(x, z, Range(.8f, 1.21f), Chance(31));
            }

            // Facets have staggered rings and different colour temperatures at crown and root.
            void Crown(Vector3 p, float rx, float ry, float rz, int leaf, Batch mesh)
            {
                const int sides = 7;
                float start = Range(0, Tau);
                var crown = p + V(rx * .12f, ry, rz * .08f);
                var basePoint = p - V(rx * .08f, ry * .93f, rz * .12f);
                Vector3 top0 = default, bottom0 = default;
                Vector3 top = default, bottom = default;
                for (int i = 0; i <= sides; i++)
                {
                    float angle = start + Tau * i / sides;
                    float r = Range(.84f, 1.11f);
                    var nextTop = p + V(rx * r * Mathf.Cos(angle + .27f) * .81f, ry * Range(.26f, .65f), rz * r * Mathf.Sin(angle + .27f) * .81f);
                    var nextBottom = p + V(rx * r * Mathf.Cos(angle), ry * Range(-.51f, -.06f), rz * r * Mathf.Sin(angle));
                    if (i == sides) { nextTop = top0; nextBottom = bottom0; }
                    if (i == 0) { top0 = nextTop; bottom0 = nextBottom; }
                    else
                    {
                        mesh.Tri(top, crown, nextTop, Mix(leaf, Lime, rng.Next(10, 44)));
                        mesh.Quad(bottom, top, nextTop, nextBottom, Mix(leaf, Cream, rng.Next(1, 11)), Mix(leaf, Pine, 36));
                        mesh.Tri(bottom, nextBottom, basePoint, Mix(leaf, Pine, 54));
                    }
                    top = nextTop;
                    bottom = nextBottom;
                }
            }

            // Preserve the original random stream so replacing a model never rearranges later blocks.
            void ConsumeLayout(int samples)
            {
                for(int j=0;j<samples;j++) rng.NextDouble();
            }

            void Tree(float x, float z, float size, bool cypress = false)
            {
                Solid(x,1.44f,z,.56f*size,2.9f,.56f*size);
                var p=b.Point(V(x,0,z));
                var type=cypress?Plant.Cypress:Mathf.Sin(p.x*4.17f+p.z*8.5f)>.54f?Plant.Judas:Plant.Olive;
                grove.Place(block.transform,type,p,size);
                // A crown previously consumed one phase, eight triples and seven pairs.
                const int crown=1+8*3+7*2;
                ConsumeLayout(cypress ? 1+2*crown : 2+3*3+4*crown);
            }

            void Palm(float x, float z, float h, float size)
            {
                Solid(x,1.74f,z,.44f*size,3.49f,.44f*size);
                grove.Place(block.transform,Plant.Palm,b.Point(V(x,0,z)),size,h/(6*size));
                ConsumeLayout(3+12*5);
            }

            void StreetLamp(float x, float z)
            {
                Solid(x, 2.59f, z, .264f, 5.21f, .264f);
                b.Post(x, .04f, z, .63f, .204f, .146f, Iron);
                b.Post(x, .57f, z, 4.86f, .113f, .073f, Iron, 6);
                d.Post(x, .67f, z, .087f, .122f, .122f, Gold);
                var a = V(x, 5.39f, z);
                var f = V(x, 6.01f, z - .76f);
                var tip = V(x, 6.11f, z - 2.83f);
                b.Rod(a, f, .091f, .082f, Iron);
                b.Rod(f, tip, .08f, .061f, Iron);
                d.Rod(V(x, 4.81f, z), V(x, 6.06f, z - 1.83f), .04f, .04f, Iron);
                b.Box(x, tip.y, tip.z, .49f, .16f, 1.17f, Iron);
                e.Box(x, tip.y - .106f, tip.z, .42f, .119f, 1.03f, Cloud);
            }

            void Bench(float x, float z)
            {
                Solid(x, .45f, z, 2.16f, .91f, .625f);
                b.Box(x, .467f, z, 2.26f, .086f, .57f, Timber, Copper);
                b.Box(x, .826f, z + .258f, 2.26f, .29f, .095f, Timber, Copper);
                d.Wall(x, .821f, z + .205f, 2.22f, .027f, Iron);
                for (int i = -1; i <= 1; i += 2)
                {
                    float side = x + i * .828f;
                    d.Floor(x, .515f, z + i * .098f, 2.241f, .018f, Iron);
                    b.Box(side, .257f, z, .094f, .448f, .516f, Iron);
                    b.Box(side, .719f, z + .26f, .094f, .53f, .111f, Iron);
                    d.Box(side, .687f, z, .091f, .061f, .59f, Iron);
                    d.Box(side, .595f, z - .22f, .079f, .153f, .08f, Iron);
                }
            }

            void WasteBin(float x, float z)
            {
                b.Post(x, .049f, z, .879f, .25f, .328f, Pine, 8);
                b.Post(x, .916f, z, .126f, .352f, .336f, Iron, 8);
                d.Post(x, 1.041f, z, .013f, .253f, .253f, Ink, 8);
                d.Wall(x, .615f, z - .302f, .192f, .196f, Cream);
            }

            void CrossingSign(float x, float z)
            {
                d.Post(x, .037f, z, 2.63f, .054f, .046f, Asphalt, 5);
                d.Box(x, 2.49f, z, .706f, .706f, .069f, Cloud);
                d.Wall(x, 2.49f, z - .044f, .658f, .658f, 0x2675B2);
                d.Tri(V(x - .284f, 2.28f, z - .05f), V(x, 2.756f, z - .05f), V(x + .284f, 2.28f, z - .05f), Cloud);
                d.Wall(x + .018f, 2.555f, z - .054f, .063f, .063f, Iron);
                d.Wall(x, 2.455f, z - .054f, .083f, .109f, Iron);
                for (int sign = -1; sign <= 1; sign += 2)
                    d.Rod(V(x, 2.419f, z - .054f), V(x + .091f * sign, 2.333f, z - .054f), .019f, .016f, Iron, 4);
            }
        }
    }
}
