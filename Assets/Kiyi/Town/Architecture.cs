using UnityEngine;

namespace Kiyi
{
    public static partial class CityArt
    {
        sealed partial class Builder
        {
            // Neighbourhoods read from the road by their roof lines and architectural colours.
            static readonly int[] Plaster = { Cream, 0xEDB56F, 0xF6DFCD, 0xF1B8A8, 0xE99269, 0xAFCEB4, 0xE5B96C, 0x89BFC5, 0xEEDBB0 };
            static readonly int[] SeaPlaster = { Cloud, 0xF4ECDD, Cream, 0xD8ECE2, 0xFFE9CE };
            static readonly int[] Shutters = { 0x28777A, 0x9D5845, 0x3C6D92, 0x459481, 0x956344, 0x43795D };
            static readonly int[] Roofs = { 0xD8744A, 0xAC4C38, 0xC56141, 0xDE8357 };
            static readonly int[] Glass = { 0x427292, 0x76B0C3, 0x327287, 0x71949E, 0x61A0A8 };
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
                int stone = tower ? Mix(Blue, Iron, 35) : Mix(Mix(plaster, Limestone, 51), Timber, 19);
                Solid(0, h / 2, 0, w + .08f, h, depth + .08f);
                b.Box(0, ground / 2, 0, w, ground, depth, shop ? Mix(stone, Iron, 28) : stone, Mix(stone, Ink, 34));
                b.Box(0, (h + ground) * .5f, 0, w, h - ground, depth, plaster, Mix(plaster, stone, 47));
                b.Box(0, .23f, 0, w + .12f, .40f, depth + .12f, Mix(stone, Ink, 45));
                b.Box(0, ground - .1f, 0, w + .56f, .23f, depth + .56f, trim, Mix(trim, stone, 48));
                b.Box(0, ground - .26f, 0, w + .38f, .1f, depth + .38f, Mix(accent, Iron, 22));
                if (tower || (!tiled && Chance(45)))
                {
                    for (int k = 1; k < floors; k++)
                        b.Box(0, ground + k * storey, 0, w + .23f, .13f, depth + .23f, trim);
                }

                // Vary cornices, roof terraces and sun collectors even on the narrow lanes.
                b.Box(0, h - .12f, 0, w + .32f, .26f, depth + .32f, trim, stone);
                int roofColor = 0;
                if (tiled)
                {
                    roofColor = Pick(Roofs);
                    Hip(w + 1.06f, h, depth + 1.06f, Range(1.15f, 2.35f), roofColor);
                    b.Box(w * .29f, h + 1.2f, depth * .21f, .82f, 2.6f, .86f, plaster);
                    b.Box(w * .29f, h + 2.54f, depth * .21f, 1, .18f, 1, Brick);
                    b.Box(w * .29f, h + 2.76f, depth * .21f, .73f, .27f, .73f, Iron);
                    b.Box(w * .29f, h + 2.94f, depth * .21f, 1.09f, .13f, 1.09f, roofColor, Brick);
                }
                else
                {
                    b.Box(0, h + .12f, 0, w + .59f, .26f, depth + .59f, tower ? accent : stone);
                    b.Box(0, h + .31f, 0, w + .67f, .12f, depth + .67f, trim);
                    b.Box(-w * .16f, h + 1.3f, 1.8f, w * .49f, 2.43f, 5.3f, tower ? Blue : plaster);
                    b.Box(-w * .16f, h + 2.54f, 1.8f, w * .49f + .54f, .24f, 5.8f, trim);
                    if (Chance(63)) SolarHeater(w * .29f, h + .38f, -.5f);
                    if (!tower && (plaster & 3) != 0)
                        Pergola(-w * .16f, h + .36f, -depth * .5f + .84f, w * .49f, accent);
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
                            else
                            {
                                Window(local, 1.68f, face, 1.65f, 1.78f, accent, street, false, false);
                                if (street && tiled) Fanlight(local, 2.65f, face, accent);
                            }
                        }
                    }

                    if (street)
                    {
                        if (!tiled && !tower)
                        {
                            b.Box(0, h + .65f, face + .12f, span, .57f, .19f, plaster, stone);
                            b.Box(0, h + .96f, face + .12f, span + .07f, .08f, .27f, trim);
                            d.Wall(0, h + .84f, face + .014f, span, .065f, accent);
                        }
                        // Narrow washes below the cornices simulate dirt and contact shade.
                        int upper = Mix(plaster, stone, 5);
                        d.Wall(0, h - .43f, face - .009f, span, .42f, Mix(upper, Iron, 36), upper);
                        if (!shopfront)
                        {
                            d.Wall(0, ground - .48f, face - .009f, span, .39f, Mix(stone, Iron, 43), stone);
                            for (int row = 1; row < 8; row++)
                            {
                                int grout = Mix(stone, Iron, 31);
                                d.Wall(0, row * .42f, face - .014f, span, .019f, grout);
                                for (int joint = 1; joint < bays * 3; joint++)
                                {
                                    float at = span * ((joint + (row % 2) * .5f) / (bays * 3) - .5f);
                                    if (row > 1 && row < 6 && Mathf.Abs(Mathf.Repeat(at + pitch * bays * .5f, pitch) - pitch * .5f) < .85f)
                                        continue;
                                    d.Wall(at, row * .42f + .21f, face - .014f, .014f, .401f, grout);
                                }
                            }
                        }
                        float drain = span * .5f - .19f;
                        int pipe = Mix(accent, Iron, 37);
                        d.Rod(V(drain, .17f, face - .22f), V(drain, h, face - .22f), .074f, .074f, pipe, 6);
                        for (int k = 0; k <= floors; k++)
                            d.Wall(drain, ground - .62f + k * storey, face - .30f, .19f, .08f, Iron);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            b.Wall((span * .5f - .21f) * i, (h + ground) / 2, face - .025f, .36f, h - ground, trim, stone);
                            if (tiled)
                                for (int row = 1; row < 6; row++)
                                    d.Wall(i * (span * .5f - .21f), ground + (h - ground) * row / 6, face - .044f, .36f, .037f, stone);
                            if (!shopfront)
                                d.Box((span * .5f - .25f) * i, ground * .5f, face, .44f, ground, .3f, Mix(stone, Cream, 44), stone);
                        }
                    }

                    bool alternating = Chance(60);
                    // Use plot coordinates so the seeded sequence for shops and trees stays unchanged.
                    int style = Mathf.Abs(cx / 60 * 7 + cz / 60 * 11 + sx * 3 + sz + side);
                    int projectingBay = tiled && style % 3 != 0 ? (alternating ? 0 : 1) : -1;
                    for (int level = 0; level < floors; level++)
                    {
                        float floorY = ground + storey * level;
                        for (int i = 0; i < bays; i++)
                        {
                            float local = (i - (bays - 1) * .5f) * pitch;
                            bool balcony = street && !tower && (i + (alternating ? 1 : 0)) % 3 == 1;
                            if (balcony && i == projectingBay)
                            {
                                Cumba(local, floorY, face, pitch * .9f, storey, accent, roofColor,
                                    level == 0 && !shopfront, level == floors - 1);
                                continue;
                            }
                            float ww = tower ? pitch - .14f : balcony ? pitch * .71f : street ? pitch * .51f : 1.48f;
                            float wh = balcony ? 2.44f : tower ? 2.35f : 1.76f;
                            Window(local, floorY + (balcony ? 1.31f : 1.57f), face, ww, wh, accent,
                                street, street && !balcony && tiled, balcony);
                            if (balcony)
                            {
                                if (!tiled && level == 0)
                                    BalconyFrame(local, ground, face, pitch, h - ground, accent, style);
                                Balcony(local, floorY, face, pitch * .93f, accent, tiled);
                                if (tiled && (level + i + floors + side) % 3 == 1)
                                    Sunshade(local, floorY + 2.69f, face, pitch * .87f, accent);
                            }
                            else if (street && level == 0 && i == 0 && !tower && Chance(48))
                                CoolingUnit(local, floorY + .48f, face);
                        }
                    }
                }
            }

            // Painted timber bay with side lights, recessed panels and a small hipped canopy.
            void Cumba(float x, float y, float z, float width, float height, int paint, int tile,
                bool brackets, bool last)
            {
                float f = z - 1.08f;
                int shadow = Mix(paint, Ink, 42);
                int highlight = Mix(paint, Cream, 42);
                float body = last ? height - .16f : height;
                b.Box(x, y + body * .5f, z - .54f, width, body, 1.08f, paint, shadow);
                b.Box(x, y + .06f, z - .58f, width + .14f, .17f, 1.2f, highlight, shadow);
                Window(x, y + 1.62f, f, width - .48f, 1.83f, paint, true, false, false);
                for (int s = -1; s <= 1; s += 2)
                {
                    float edge = x + s * (width * .5f + .015f);
                    var sill = V(edge, y + .7f, z - .59f);
                    var extent = Vector3.forward * (.35f * s);
                    var up = Up * 1.84f;
                    b.Quad(sill - extent, sill - extent + up, sill + extent + up, sill + extent, Sky, Blue);
                    d.Box(edge, y + 2.1f, z - .59f, .055f, .056f, .72f, Cream);
                    d.Wall(edge - s * .085f, y + body * .5f, f - .036f, .09f, body - .16f, highlight, paint);
                    if (brackets)
                    {
                        float support = edge - s * .27f;
                        d.Rod(V(support, y - .54f, z), V(support, y, f + .12f), .105f, .105f, shadow, 4);
                    }
                }
                for (int i = -1; i <= 1; i++)
                {
                    float panel = x + i * width * .3f;
                    d.Wall(panel, y + .37f, f - .025f, width * .265f, .29f, highlight, shadow);
                    d.Wall(panel, y + .37f, f - .035f, width * .23f, .21f, shadow, paint);
                }
                if (Chance(26)) Flowers(x, y + .63f, f - .28f, 1.64f);
                if (!last) return;
                float top = y + height - .16f;
                b.Box(x, top - .05f, z - .65f, width + .4f, .15f, 1.35f, Cream, shadow);
                var left = V(x - width * .5f - .23f, top + .03f, z - 1.38f);
                var right = V(x + width * .5f + .23f, top + .03f, z - 1.38f);
                var back = Vector3.forward * 2.13f;
                var ridge = left + back + V(.66f, .28f, 0);
                var end = right + back + V(-.66f, .28f, 0);
                b.Quad(left, ridge, end, right, tile, Mix(tile, Brick, 55));
                b.Tri(left, left + back, ridge, Mix(tile, Iron, 23));
                b.Tri(right, end, right + back, Mix(tile, Cream, 14));
            }

            void BalconyFrame(float x, float y, float z, float pitch, float height, int accent, int style)
            {
                int edge = Mix(accent, Cloud, 22);
                b.Wall(x, y + height * .5f, z - .016f, pitch * .94f, height, accent, Mix(accent, Ink, 50));
                for (int s = -1; s <= 1; s += 2)
                {
                    float side = x + s * pitch * .445f;
                    bool screen = s == (style % 2 == 0 ? 1 : -1);
                    float depth = screen ? 1.24f : .37f;
                    b.Box(side, y + height * .5f, z - depth * .5f, .13f, height, depth, Cloud, Limestone);
                    if (screen)
                        d.Wall(side, y + height * .5f, z - depth - .01f, .07f, height, edge);
                }
                b.Box(x, y + height - .06f, z - .67f, pitch * .99f, .21f, 1.41f, edge, accent);
                b.Box(x, y + height + .07f, z - .7f, pitch, .08f, 1.46f, Cloud);
            }

            // The penthouse forms the rear support of the roof terrace.
            void Pergola(float x, float y, float z, float width, int accent)
            {
                int wood = Mix(Timber, Iron, 37);
                float run = -.72f - z;
                for (int i = -1; i <= 1; i++)
                {
                    float px = x + (width * .5f - .16f) * i;
                    b.Box(px, y + 1.07f, z, .16f, 2.14f, .16f, wood);
                    d.Box(px, y + .39f, z, .32f, .78f, .32f, Limestone);
                    d.Box(px, y + .79f, z, .38f, .08f, .38f, Cloud);
                }
                b.Box(x, y + 2.11f, z, width + .44f, .2f, .19f, Timber, wood);
                int count = Mathf.CeilToInt(width / .76f);
                for (int i = 0; i <= count; i++)
                    b.Box(x + width * (i / (float)count - .5f), y + 2.27f, z + run * .5f - .21f,
                        .14f, .17f, run + .42f, Copper, wood);
                b.Box(x, y + .35f, z, width, .7f, .15f, Cream, Limestone);
                b.Box(x, y + .73f, z, width, .065f, .19f, accent);
            }

            void Fanlight(float x, float y, float z, int accent)
            {
                // Half-ellipse of glass and cut limestone blocks above the lintel.
                var origin = V(x, y, z - .12f);
                var inner = V(.825f, 0, 0);
                var outer = V(1.01f, 0, 0);
                for (int i = 1; i <= 9; i++)
                {
                    float angle = Mathf.PI * i / 9;
                    var next = V(.825f * Mathf.Cos(angle), .38f * Mathf.Sin(angle), 0);
                    var rim = V(1.01f * Mathf.Cos(angle), .52f * Mathf.Sin(angle), 0);
                    d.Tri(origin, origin + next, origin + inner, Mix(Blue, accent, 29));
                    d.Quad(origin + inner, origin + next, origin + rim, origin + outer,
                        i == 5 ? Cream : (i % 2 == 0 ? Limestone : Cloud));
                    if (i % 2 == 0)
                        d.Tri(origin + V(0, 0, -.015f), origin + next + V(-.024f, 0, -.015f),
                            origin + next + V(.024f, 0, -.015f), Cream);
                    inner = next;
                    outer = rim;
                }
                d.Box(x, y, z - .09f, 2.13f, .11f, .25f, Cloud, Limestone);
            }

            void Sunshade(float x, float y, float z, float width, int accent)
            {
                float step = width / 9;
                for (int i = 0; i < 9; i++)
                {
                    float left = x - width * .5f + step * i;
                    int cloth = i % 2 == 0 ? accent : Cream;
                    var a = V(left, y - .48f, z - 1.32f);
                    var c = V(left, y, z - .049f);
                    var span = Vector3.right * step;
                    b.Quad(a, c, c + span, a + span, cloth, Mix(cloth, Cloud, 22));
                    d.Quad(a + span, c + span, c, a, Mix(cloth, Ink, 41), cloth);
                    b.Wall(left + step * .5f, a.y - .079f, a.z, step, .16f, cloth, Mix(cloth, Iron, 26));
                    if (i == 0 || i == 8)
                    {
                        var edge = i == 0 ? a : a + span;
                        d.Rod(edge, V(edge.x, y - .94f, z - .11f), .031f, .031f, Iron, 4);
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
                // Thin overlapping terracotta courses, clipped to each hip.
                for (int row = 1; row < 16; row++)
                {
                    float t = row / 16f, t2 = t + .018f;
                    var p = Vector3.Lerp(a, left, t) + Up * .045f;
                    var q = Vector3.Lerp(f, right, t) + Up * .045f;
                    var r = Vector3.Lerp(a, left, t2) + Up * .045f;
                    var s = Vector3.Lerp(f, right, t2) + Up * .045f;
                    var back = V(0, 0, depth * (1 - t));
                    var inner = V(0, 0, depth * (1 - t2));
                    int edge = Mix(color, Iron, 31);
                    d.Quad(p, r, s, q, color, edge);
                    d.Quad(q, s, s + inner, q + back, color, edge);
                    d.Quad(q + back, s + inner, r + inner, p + back, color, edge);
                    d.Quad(p + back, r + inner, r, p, color, edge);
                }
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
                (lit ? e : b).Wall(x, y, front, w, h, Mix(tone, Sky, 41), Mix(Ink, Blue, 24));
                if (!street) return;
                int variant = Mathf.Abs(Mathf.RoundToInt(x * 67 + y * 31 + z * 23) + (tone & 255)) % 9;
                int frame = shutters ? Cream : w > 2.7f ? Iron : Mix(accent, Cloud, 68);
                float bottom = y - h / 2, top = y + h / 2;
                float pane = front - .013f;
                int fabric = Mix(lit ? Cream : Cloud, tone, lit ? 18 : 44);
                // A dark roof line and a sliver of reflected sky behind the curtains.
                float horizon = bottom + h * (.30f + .032f * (variant % 4));
                float reflection = front - .007f;
                d.Wall(x, (bottom + horizon) * .5f, reflection, w, horizon - bottom,
                    Mix(Blue, tone, 36), Mix(Ink, tone, 29));
                float sideWidth = w * (.19f + .1f * (variant % 3));
                float dx = (w - sideWidth) * (variant % 2 == 0 ? .5f : -.5f);
                d.Wall(x + dx, horizon + h * .06f, reflection, sideWidth, h * .12f,
                    Mix(Blue, tone, 36));
                if (variant < 3)
                {
                    float drop = h * (.19f + variant * .18f);
                    d.Wall(x, top - drop * .5f, pane, w, drop, Mix(fabric, Iron, 38), fabric);
                    d.Wall(x, top - drop, pane - .006f, w, .043f, Mix(fabric, Ink, 54));
                }
                else if (variant < 7)
                {
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        float edge = x + sign * w * .5f;
                        float fold = edge - sign * w * (variant == 6 ? .34f : .19f);
                        float gather = fold + sign * w * .08f;
                        var outer = V(edge, bottom, pane);
                        var inner = V(gather, bottom, pane);
                        var high = V(fold, top, pane);
                        if (sign < 0) d.Quad(outer, outer + Up * h, high, inner, fabric, tone);
                        else d.Quad(inner, high, outer + Up * h, outer, fabric, tone);
                    }
                }
                else
                {
                    float l = x - w * .46f;
                    d.Quad(V(l, y, pane), V(l + w * .3f, top, pane), V(l + w * .45f, top, pane),
                        V(l + w * .15f, y, pane), Mix(tone, Cloud, 31), Mix(tone, Blue, 32));
                }
                d.Wall(x, y, front - .033f, .073f, h + .03f, frame);
                d.Wall(x, y + h * .26f, front - .038f, w, .062f, frame);
                const float projection = .104f;
                d.Wall(x, top + .045f, front - projection, w + .18f, .09f, frame, Mix(frame, Ink, 41));
                var lintel = V(x - w * .5f, top, front - projection);
                var span = Vector3.right * w;
                var recess = Vector3.forward * projection;
                d.Quad(lintel, lintel + span, lintel + span + recess, lintel + recess, Ink, Mix(frame, Iron, 44));
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    float edge = x + sign * (w / 2 + .043f);
                    d.Wall(edge, y, front - projection, .084f, h, frame, Mix(frame, Iron, 28));
                    float outside = edge + sign * .042f;
                    var a = V(outside, bottom, front - projection);
                    var c = V(outside, bottom, z);
                    if (sign > 0) d.Quad(a, a + Up * h, c + Up * h, c, frame);
                    else d.Quad(c, c + Up * h, a + Up * h, a, frame);
                    var jamb = V(x + sign * w * .5f, bottom, front - projection);
                    var back = jamb + recess;
                    int shade = Mix(frame, Ink, 48);
                    if (sign < 0) d.Quad(jamb, jamb + Up * h, back + Up * h, back, shade);
                    else d.Quad(back, back + Up * h, jamb + Up * h, jamb, shade);
                }
                if (!balcony)
                    d.Box(x, y - h / 2 - .071f, front, w + .4f, .115f, .39f, Cloud, Limestone);
                if (shutters)
                {
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        float side = x + (w * .5f + .326f) * sign;
                        b.Wall(side, y, z - .06f, .425f, h + .12f, accent, Mix(accent, Iron, 24));
                        for (int i = -4; i <= 4; i++)
                            d.Wall(side, y + h * i * .11f, z - .087f, .335f, .151f,
                                Mix(accent, Ink, 47), Mix(accent, Cloud, 26));
                    }
                    if (Chance(24)) Flowers(x, y - h * .5f - .035f, front - .28f, 1.32f);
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
                if (tiled)
                {
                    b.Wall(x, y + .22f, f, right - left, .28f, front, Limestone);
                    b.Wall(x, y + .39f, f, right - left, .065f, rail);
                    for (int j = 1; j < 16; j++)
                        d.Wall(Mathf.Lerp(left, right, j / 16f), y + .66f, f, .045f, .6f, rail);
                }
                else
                {
                    b.Quad(V(left, y + .07f, f), V(left, y + .78f, f), V(right, y + .78f, f), V(right, y + .07f, f), front, Mix(front, Iron, 43));
                    d.Wall(x, y + .79f, f, right - left, .048f, Mix(front, Cloud, 57));
                }
                d.Wall(x, y - .036f, z - 1.212f, width, .063f, Mix(accent, Iron, 30));
                b.Box(x, y + .996f, f, width, .085f, .102f, rail);
                for (int j = 0; j <= 4; j++)
                    d.Wall(Mathf.Lerp(left, right, j * .25f), y + .54f, f - .021f, .055f, .87f, rail);
                for (int s = -1; s <= 1; s += 2)
                {
                    float edge = x + s * (width / 2 - .059f);
                    if (tiled && y > 5f)
                    {
                        float bracket = edge - s * .26f;
                        d.Box(bracket, y - .16f, z - .43f, .21f, .15f, .88f, Cloud, Limestone);
                        d.Rod(V(bracket, y - .56f, z), V(bracket, y - .2f, z - .77f), .082f, .082f, rail, 4);
                    }
                    d.Box(edge, y + 1, z - .57f, .08f, .079f, 1.15f, rail);
                    d.Box(edge, y + (tiled ? .22f : .45f), z - .57f, .08f, tiled ? .32f : .77f, 1.15f, front);
                    if (tiled)
                        for (int j = 0; j < 5; j++)
                            d.Box(edge, y + .66f, f + j * .23f, .047f, .61f, .047f, rail);
                }
                if (Chance(26)) Flowers(x, y + .85f, f - .155f, 1.64f);
            }

            void Flowers(float x, float y, float z, float w)
            {
                d.Box(x, y, z, w, .226f, .26f, Tile, Brick);
                d.Box(x, y + .103f, z, w + .042f, .057f, .296f, Mix(Tile, Cream, 36), Brick);
                int flowers = Chance(50) ? 0xDB2463 : 0xF85536;
                for (int i = -1; i <= 1; i++)
                {
                    float px = x + i * w * .3f;
                    float height = Range(.18f, .27f);
                    d.Post(px, y + .08f, z, height, w * .19f, w * .12f, Myrtle, 5);
                    // Trailing foliage spills over the outside of the terracotta box.
                    int leaves = i == 0 ? Pine : Leaf;
                    float trail = height * (i == -1 ? 2.3f : i == 1 ? 1.7f : 1.1f);
                    var tip = V(px + .08f * i, y - trail, z - .202f);
                    d.Tri(tip, V(px - .22f, y + .16f, z - .173f), V(px + .20f, y + .17f, z - .173f), leaves);
                    for (int j = 0; j < 4; j++)
                    {
                        var stem = Vector3.Lerp(tip, V(px, y + .17f, z - .205f), (j + 1) * .2f);
                        var petal = stem + V(j % 2 == 0 ? -.105f : .105f, .033f, -.035f);
                        d.Quad(petal - Up * .105f, petal - Vector3.right * .094f, petal + Up * .06f,
                            petal + Vector3.right * .094f, j == 1 || j == 3 ? flowers : Lime, leaves);
                    }
                    float bloom = y + Range(.19f, .28f);
                    for (int j = -1; j <= 1; j++)
                    {
                        float stem = px + j * .132f;
                        float bud = bloom + (j == 0 ? .091f : j * .035f);
                        d.Tri(V(stem, y + .09f, z - .16f), V(stem - .089f, bud, z - .177f),
                            V(stem + .085f, bud - .025f, z - .177f), j == 0 ? Leaf : Lime);
                        float plane = z - .214f - .021f * j;
                        d.Quad(V(stem, bud - .108f, plane), V(stem - .115f, bud, plane),
                            V(stem, bud + .107f, plane), V(stem + .118f, bud, plane), Mix(flowers, Cream, 35), flowers);
                    }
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
