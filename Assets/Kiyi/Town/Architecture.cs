using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            // Neighbourhoods read from the road by their roof lines and architectural colours.
            static readonly int[] Plaster = { Cream, 0xF2C087, 0xF5DBC9, 0xFACBC1, 0xF5AD86, 0xBCD5C5, 0xE9C589, 0xA2C6CC, 0xEEDBB0 };
            static readonly int[] SeaPlaster = { Cloud, 0xF4ECDD, Cream, 0xD8ECE2, 0xFFE9CE };
            static readonly int[] Shutters = { 0x28777A, 0x9D5845, 0x3C6D92, 0x459481, 0x956344, 0x43795D };
            static readonly int[] Roofs = { 0xD8744A, 0xAC4C38, 0xC56141, 0xDE8357 };
            static readonly int[] Glass = { 0x53859D, 0x609AB0, 0x43869B, 0x6699AA, 0x61A0A8 };
            int shopIndex;

            void Neighbourhood()
            {
                bool coast = cz <= -120;
                bool centre = cz >= 0 && cz <= 120 && cx >= 0;
                bool tall = centre && (cx == 180 || cz == 120 || (cx == 60 && cz == 60));
                bool garden = !tall && Chance(coast ? 77 : 40);
                int empty = garden ? (Chance(50) ? 2 : 3) : -1;
                bool largeBack = !garden && Chance(32);
                float seam = Range(-1.1f, 1.1f);

                for (int i = 0; i < 4; i++)
                {
                    int sx = (i & 1) == 0 ? -1 : 1;
                    int sz = i < 2 ? -1 : 1;
                    if (i == empty)
                    {
                        PocketGarden(9 * sx, 9);
                        continue;
                    }
                    if (largeBack && i == 3) break;

                    bool wide = largeBack && i == 2;
                    bool tower = tall && i == 2;
                    float w = wide ? 31 : Range(13.4f, 15.6f) - seam * sx;
                    float depth = Range(12.1f, 14.9f);
                    float x = wide ? 0 : sx * (1.2f + w / 2) + seam;
                    float z = sz * (Range(1.3f, 2.2f) + depth / 2);
                    int levels = tower ? rng.Next(6, 9) : rng.Next(1, coast ? 3 : centre ? 5 : 4);
                    bool tiled = !tower && (coast || (!centre && Chance(75)) || Chance(24));
                    int plaster = Pick(coast ? SeaPlaster : Plaster);
                    int accent = tower ? Blue : Pick(Shutters);
                    bool shop = i == 0 || (i == 1 && Chance(64));
                    House(x, z, w, depth, levels, plaster, accent, tiled, tower, shop,
                        wide ? 0 : sx, sz, garden ? empty : -1);
                }
            }

            void House(float x, float z, float w, float depth, int floors, int plaster, int accent,
                bool tiled, bool tower, bool shop, int sx, int sz, int empty)
            {
                Frame(x, z);
                float ground = shop ? 4.1f : 3.5f;
                const float storey = 3.06f;
                float h = ground + floors * storey;
                int trim = tower ? Mix(Blue, Cloud, 68) : Cloud;
                int stone = Mix(plaster, Asphalt, 33);
                Solid(0, h / 2, 0, w + .08f, h, depth + .08f);
                b.Box(0, ground / 2, 0, w, ground, depth, shop ? Mix(stone, Iron, 28) : stone, Mix(stone, Ink, 34));
                b.Box(0, (h + ground) * .5f, 0, w, h - ground, depth, plaster, Mix(plaster, stone, 58));
                b.Box(0, .23f, 0, w + .12f, .40f, depth + .12f, Mix(stone, Ink, 45));
                b.Box(0, ground - .1f, 0, w + .56f, .23f, depth + .56f, trim, Mix(trim, stone, 48));
                if (tower || (!tiled && Chance(45)))
                {
                    for (int k = 1; k < floors; k++)
                        b.Box(0, ground + k * storey, 0, w + .23f, .13f, depth + .23f, trim);
                }

                // Vary cornices, roof terraces and sun collectors even on the narrow lanes.
                b.Box(0, h - .12f, 0, w + .32f, .26f, depth + .32f, trim, stone);
                if (tiled)
                {
                    int roofColor = Pick(Roofs);
                    Hip(w + 1.06f, h, depth + 1.06f, Range(1.15f, 2.35f), roofColor);
                    b.Box(w * .29f, h + 1.2f, depth * .21f, .82f, 2.6f, .86f, plaster);
                    b.Box(w * .29f, h + 2.54f, depth * .21f, 1, .18f, 1, Brick);
                }
                else
                {
                    b.Box(0, h + .12f, 0, w + .59f, .26f, depth + .59f, tower ? accent : stone);
                    b.Box(0, h + .31f, 0, w + .67f, .12f, depth + .67f, trim);
                    b.Box(-w * .16f, h + 1.3f, 1.8f, w * .49f, 2.43f, 5.3f, tower ? Blue : plaster);
                    b.Box(-w * .16f, h + 2.54f, 1.8f, w * .49f + .54f, .24f, 5.8f, trim);
                    if (Chance(63)) SolarHeater(w * .29f, h + .38f, -.5f);
                    if (tower)
                    {
                        b.Post(-2, h + 2.6f, 2.5f, 4.6f, .14f, .047f, Iron, 5);
                        e.Post(-2, h + 7.2f, 2.5f, .19f, .11f, .1f, Coral, 5);
                    }
                }

                for (int side = 0; side < 4; side++)
                {
                    Frame(x, z, side);
                    bool front = side == 0, shopfront = shop && front;
                    bool longSide = (side & 1) == 0;
                    bool street = longSide ? (front ? sz < 0 : sz > 0) : sx == 0 || (side == 1 ? sx < 0 : sx > 0);
                    if (empty >= 0 && sz < 0 && side == 2 && (empty == 2) == (sx < 0)) street = true;
                    float span = longSide ? w : depth;
                    float face = -(longSide ? depth : w) * .5f;
                    int bays = Mathf.Max(3, Mathf.RoundToInt(span / (street ? 3.55f : 5.9f)));
                    float pitch = (span - .76f) / bays;

                    if (shopfront) Shop(span, face, shopIndex++);
                    else
                    {
                        bool doorway = side == (sz < 0 ? 0 : 2);
                        for (int i = 0; i < bays; i++)
                        {
                            float local = (i - (bays - 1) * .5f) * pitch;
                            if (doorway && i == bays / 2) Door(local, face, accent);
                            else Window(local, 1.68f, face, 1.65f, 1.78f, accent, street, false, false);
                        }
                    }

                    if (street)
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            b.Wall((span * .5f - .21f) * i, (h + ground) / 2, face - .025f, .36f, h - ground, trim, stone);
                            if (!shopfront)
                                d.Box((span * .5f - .25f) * i, ground * .5f, face, .44f, ground, .3f, Mix(stone, Cream, 44), stone);
                        }
                    }

                    bool alternating = Chance(60);
                    for (int level = 0; level < floors; level++)
                    {
                        float floorY = ground + storey * level;
                        for (int i = 0; i < bays; i++)
                        {
                            float local = (i - (bays - 1) * .5f) * pitch;
                            bool balcony = street && !tower && (i + (alternating ? 1 : 0)) % 3 == 1;
                            float ww = tower ? pitch - .14f : balcony ? pitch * .71f : street ? pitch * .51f : 1.48f;
                            float wh = balcony ? 2.44f : tower ? 2.35f : 1.76f;
                            Window(local, floorY + (balcony ? 1.31f : 1.57f), face, ww, wh, accent,
                                street, street && !balcony && tiled, balcony);
                            if (balcony) Balcony(local, floorY, face, pitch * .93f, accent, tiled);
                            else if (street && level == 0 && i == 0 && !tower && Chance(48))
                                CoolingUnit(local, floorY + .48f, face);
                        }
                    }
                }
            }

            void Hip(float w, float y, float depth, float rise, int color)
            {
                float u = w * .5f, v = depth * .5f;
                float ridge = Mathf.Max(.62f, u - v * .73f);
                var a = V(-u, y, -v);
                var f = V(u, y, -v);
                var c = V(u, y, v);
                var g = V(-u, y, v);
                var left = V(-ridge, y + rise, 0);
                var right = V(ridge, y + rise, 0);
                b.Quad(a, left, right, f, color, Mix(color, Brick, 36));
                b.Tri(f, right, c, Mix(color, Cream, 12));
                b.Quad(c, right, left, g, color);
                b.Tri(g, left, a, Mix(color, Brick, 30));
                b.Box(0, y - .035f, 0, w, .13f, depth, Brick);
                int cap = Mix(color, Cream, 17);
                d.Rod(left, right, .109f, .109f, cap);
                d.Rod(a, left, .083f, .083f, cap);
                d.Rod(f, right, .083f, .083f, cap);
                d.Rod(c, right, .083f, .083f, cap);
                d.Rod(g, left, .083f, .083f, cap);
            }

            void SolarHeater(float x, float y, float z)
            {
                b.Rod(V(x - 1.06f, y + 1.83f, z), V(x + 1.06f, y + 1.83f, z), .37f, .37f, Cloud, 8, true);
                b.Quad(V(x - 1, y, z - 1.52f), V(x - 1, y + 1.59f, z), V(x + 1, y + 1.59f, z), V(x + 1, y, z - 1.52f), Blue, Sky);
                for (int i = -1; i <= 1; i++)
                {
                    d.Box(x + .86f * i, y + .81f, z, .085f, 1.65f, .085f, Iron);
                    d.Rod(V(x + .97f * i, y, z - 1.52f), V(x + .97f * i, y + 1.59f, z), .044f, .044f, Cloud, 4);
                }
            }

            void Window(float x, float y, float z, float w, float h, int accent, bool street, bool shutters, bool balcony)
            {
                float front = z - .043f;
                int tone = Pick(Glass);
                bool lit = Chance(32);
                b.Wall(x, y, z - .022f, w + .20f, h + .21f, Ink, Mix(Blue, Cloud, 41));
                (lit ? e : b).Wall(x, y, front, w, h, tone, Mix(Ink, Blue, 58));
                if (!street) return;
                d.Wall(x, y, front - .016f, .073f, h + .03f, Cream);
                d.Wall(x, y + h * .26f, front - .016f, w, .062f, Cream);
                if (!balcony)
                    d.Box(x, y - h / 2 - .071f, front, w + .4f, .115f, .39f, Cloud, Limestone);
                if (shutters)
                {
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        float side = x + (w * .5f + .326f) * sign;
                        b.Wall(side, y, z - .06f, .425f, h + .12f, accent, Mix(accent, Iron, 24));
                        for (int i = -1; i <= 1; i++)
                            d.Wall(side, y + h * i * .37f, z - .087f, .418f, .071f, Mix(accent, Cloud, 30));
                    }
                    if (Chance(24)) Flowers(x, y - h * .5f - .035f, front - .28f, 1.03f);
                }
            }

            void Door(float x, float z, int accent)
            {
                b.Box(x, 1.36f, z - .082f, 2, 2.7f, .22f, accent, Mix(accent, Ink, 42));
                b.Wall(x, 1.32f, z - .209f, 1.65f, 2.55f, Mix(accent, Ink, 50));
                e.Wall(x, 1.63f, z - .23f, 1.39f, 1.56f, Sky, Blue);
                d.Wall(x, 1.35f, z - .245f, .09f, 2.4f, accent);
                d.Box(x - .19f, 1.14f, z - .30f, .065f, .49f, .068f, Gold);
                b.Box(x, 2.87f, z - .49f, 2.53f, .16f, 1.22f, Cream, Limestone);
                e.Box(x, 2.77f, z - .51f, .64f, .054f, .19f, Cloud);
                d.Box(x + 1.25f, 1.49f, z - .086f, .29f, .41f, .19f, Iron);
                d.Wall(x + 1.25f, 1.58f, z - .19f, .203f, .121f, Sky);
            }

            void Balcony(float x, float y, float z, float width, int accent, bool tiled)
            {
                int rail = tiled ? accent : Iron;
                b.Box(x, y, z - .52f, width, .18f, 1.37f, Cream, Limestone);
                float f = z - 1.15f;
                float left = x - width / 2 + .058f, right = x + width / 2 - .058f;
                int front = tiled ? Mix(Cream, accent, 17) : Mix(Sky, accent, 53);
                b.Quad(V(left, y + .07f, f), V(left, y + .78f, f), V(right, y + .78f, f), V(right, y + .07f, f), front, Mix(front, Iron, 30));
                b.Box(x, y + .996f, f, width, .085f, .102f, rail);
                for (int j = 0; j <= 4; j++)
                    d.Wall(Mathf.Lerp(left, right, j * .25f), y + .54f, f - .021f, .055f, .87f, rail);
                for (int s = -1; s <= 1; s += 2)
                {
                    float edge = x + s * (width / 2 - .059f);
                    d.Box(edge, y + 1, z - .57f, .08f, .079f, 1.15f, rail);
                    d.Box(edge, y + .45f, z - .57f, .08f, .77f, 1.15f, front);
                }
                if (Chance(26)) Flowers(x, y + .85f, f - .155f, 1.23f);
            }

            void Flowers(float x, float y, float z, float w)
            {
                d.Box(x, y, z, w, .226f, .26f, Tile, Brick);
                int flowers = Chance(50) ? Rose : Coral;
                for (int i = -1; i <= 1; i++)
                {
                    float px = x + i * w * .3f;
                    d.Box(px, y + .15f, z - .038f, w * .304f, Range(.18f, .27f), .3f, Myrtle, Pine);
                    d.Wall(px + .018f, y + Range(.19f, .28f), z - .203f, .173f, .184f, flowers);
                }
            }

            void CoolingUnit(float x, float y, float z)
            {
                d.Box(x, y, z - .23f, .92f, .52f, .43f, Cloud, Limestone);
                d.Rod(V(x + .12f, y, z - .44f), V(x + .12f, y, z - .462f), .185f, .184f, Iron, 8, true);
                for (int j = -1; j <= 1; j++)
                    d.Wall(x + .12f, y + .096f * j, z - .478f, .38f, .027f, Limestone);
            }
        }
    }
}
