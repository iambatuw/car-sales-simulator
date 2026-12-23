using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace Kiyi
{
    public sealed partial class DriveEffects
    {
        // Art extends almost to the 9.2 m trigger radius. The opening and all
        // road markings have no collision. Only the player can advance the race.
        const float Radius = 9.2f;
        static readonly Vector3 GridStart = new Vector3(2.5f, 0, -150);
        static readonly byte[] Digits = { 0x3f, 6, 0x5b, 0x4f, 0x66, 0x6d, 0x7d, 7, 0x7f, 0x6f };
        int nextGate = -1, totalGates;
        Vector3 activeGate, origin, exitPoint, incoming, lateral;
        float passing;
        FxBatch course, afterglow;

        static Vector3 Road(Vector3 p) => new Vector3(p.x, .029f, p.z);

        static Vector3 Heading(Vector3 a, Vector3 b)
        {
            Vector3 travel = b - a;
            travel.y = 0;
            return travel.sqrMagnitude > .0001f ? travel.normalized : forward;
        }

        public void SetGates(Vector3[] route, int next)
        {
            if (route == null || next < 0 || next >= route.Length)
            {
                nextGate = -1;
                totalGates = 0;
                course.Hide();
                afterglow.Hide();
                passing = 0;
                return;
            }

            Vector3 start = Road(next == 0 ? GridStart : route[next - 1]);
            Vector3 current = Road(route[next]);
            Vector3 following = next + 1 < route.Length ? Road(route[next + 1]) : current;
            if (next == nextGate && totalGates == route.Length &&
                start == origin && current == activeGate && following == exitPoint) return;

            if (nextGate >= 0 && next == nextGate + 1 && activeGate == start)
            {
                // A passed gate leaves two short bursts and a fading pair of
                // beacons, keeping momentum through the bend after activation.
                (course, afterglow) = (afterglow, course);
                passing = .55f;
                for (int i = 0; i < 18; i++)
                {
                    float side = (i & 1) == 0 ? 1 : -1;
                    Vector3 from = start + lateral * (side * Range(5.3f, 8.1f)) + up * Range(.3f, 2.8f);
                    Vector3 velocity = -lateral * (side * Range(.8f, 4.5f)) + up * Range(1.3f, 4.9f);
                    Spawn(Kind.Spark, from, velocity + incoming * Range(-1, 3),
                          Range(.31f, .67f), Range(.045f, .132f), i % 3 == 0 ? Cream : Mint);
                }
            }
            else
            {
                afterglow.Hide();
                passing = 0;
            }

            origin = start;
            activeGate = current;
            exitPoint = following;
            incoming = Heading(start, current);
            lateral = Cross(up, incoming);
            totalGates = route.Length;
            nextGate = next;
            course.Clear();
            course.Opacity(1);
            int turn = Turn(route, next);
            // Submit dim previews first. All translucent surfaces are in one
            // mesh and triangle order determines their blend in the overlap.
            if (next + 1 < totalGates)
            {
                var onward = Heading(current, following);
                Gate(following, onward, next + 1, Turn(route, next + 1), true);
                Lane(current, following, 6.2f, 6.2f, .27f, 8.25f);
                if (turn != 0) Bend(current, incoming, onward, .93f);
            }
            if (next > 0 && Turn(route, next - 1) != 0)
                Bend(start, Heading(next > 1 ? route[next - 2] : GridStart, start), incoming, .82f);
            Lane(start, current, next == 0 ? 4.25f : 8.4f, turn == 0 ? .57f : 8.4f, .89f, 6.72f);
            Gate(current, incoming, next, turn, false);
            course.Submit();
        }

        static int Turn(Vector3[] route, int i)
        {
            if (i + 1 >= route.Length) return 0;
            var a = Heading(i == 0 ? GridStart : route[i - 1], route[i]);
            var b = Heading(route[i], route[i + 1]);
            if (Dot(a, b) < -.78f) return 2;
            float c = Cross(a, b).y;
            return Abs(c) < .32f ? 0 : c > 0 ? 1 : -1;
        }

        void Bend(Vector3 centre, Vector3 approach, Vector3 depart, float opacity)
        {
            var p = centre - approach * 8.18f;
            var q = centre + depart * 8.18f;
            for (int i = 0; i < 5; i++)
            {
                float t = (i + .5f) / 5;
                var a = Lerp(p, centre, t);
                var b = Lerp(centre, q, t);
                Arrow(Lerp(a, b, t), Heading(a, b), i * .31f, opacity, .886f, true);
            }
        }

        void Lane(Vector3 a, Vector3 b, float begin, float end, float opacity, float spacing)
        {
            Vector3 travel = Heading(a, b);
            float length = Distance(a, b) - begin - end;
            if (length < 0) return;
            int n = Clamp(FloorToInt(length / spacing) + 1, 1, 56);
            for (int i = 0; i < n; i++)
            {
                float f = (i + .5f) / n;
                Vector3 p = a + travel * (begin + length * f);
                Arrow(p, travel, i * .237f, opacity, opacity > .6f ? 1.17f : .882f, false);
            }
        }

        void Arrow(Vector3 p, Vector3 heading, float phase, float opacity, float size, bool corner)
        {
            var side = Cross(up, heading) * size;
            var ahead = heading * size;
            int tint = corner ? Gold : Mint;
            course.Patch(p, side * 1.7f, ahead * 1.6f, tint, opacity * .24f, FxSurface.Glow);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 wing = side * sign;
                course.Quad(p + wing - ahead * .764f, p + wing - ahead * .223f,
                    p + ahead * .626f, p + ahead * .076f, Ink, opacity * .8f);
                course.Quad(p + wing - ahead * .616f, p + wing - ahead * .271f,
                    p + ahead * .586f, p + ahead * .244f, tint, opacity, FxSurface.Guide, phase);
                if (corner || opacity < .5f) continue;
                course.Quad(p + wing * .68f - ahead * .819f, p + wing * .68f - ahead * .705f,
                    p - ahead * .109f, p - ahead * .241f, Cream, opacity * .71f, FxSurface.Guide, phase);
            }
        }

        void Gate(Vector3 p, Vector3 travel, int index, int turn, bool preview)
        {
            Vector3 r = Cross(up, travel);
            bool finish = index == totalGates - 1;
            float scale = preview ? .426f : 1;
            int tint = finish ? Gold : Mint;
            int signal = (turn == 0 || finish) ? tint : Coral;
            Vector3 Point(float x, float y, float z = 0) => p + x * r + y * up + z * travel;
            void Deck(float x, float y, float width, float height, int colour, float alpha = 1,
                      FxSurface style = FxSurface.Solid, float phase = 0)
            {
                course.Patch(Point(x, y), r * width * .5f, up * height * .5f,
                             colour, alpha * scale, style, phase);
            }
            void Bar(float x, float y, float endX, float endY, float width, int color, float alpha = 1,
                     FxSurface style = FxSurface.Solid, float phase = 0)
            {
                var a = Point(x, y);
                var b = Point(endX, endY);
                var half = Cross(travel, b - a).normalized * (width * .5f);
                course.Quad(a - half, a + half, b + half, b - half, color, alpha * scale, style, phase);
            }

            if (!preview)
            {
                // The painted arc follows the scoring radius. Its gap in the
                // centre leaves clear space for the luminous driving line.
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 At(float k, float radius) =>
                        p + side * r * radius * Sin(k) + travel * radius * Cos(k);
                    for (int i = 0; i < 38; i++)
                    {
                        float a = .198f + i * .072f;
                        float b = a + .054f;
                        bool key = i % 4 == 0;
                        float inset = key ? .42f : .103f;
                        course.Quad(At(a, Radius), At(b, Radius), At(b, Radius - inset), At(a, Radius - inset),
                                    tint, key ? .728f : .49f, FxSurface.Guide, i * .047f);
                    }
                }
            }
            if (finish)
            {
                for (int i = 0; i < 24; i++)
                for (int j = 0; j < 3; j++)
                    course.Patch(Point((i - 11.5f) * .475f, .009f, (j - 1) * .475f), .237f * r,
                                 .237f * travel, ((i + j) & 1) == 0 ? Ink : Cream, .88f * scale);
            }
            else
            {
                course.Patch(p, r * 8.976f, travel * .079f, tint, .69f * scale, FxSurface.Guide);
                course.Patch(p, r * 8.976f, travel * .465f, tint, .184f * scale, FxSurface.Glow);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 8.848f * side;
                float k = side;
                course.Patch(Point(x, .005f), r * 2.62f, travel * 1.864f, tint,
                             .74f * scale, FxSurface.Glow);
                Deck(x, 3.03f, 3.42f, 8.61f, tint, .39f, FxSurface.Glow);
                // Open corner brackets, swept inward over the shoulder.
                Bar(x, .23f, x, 4.605f, .535f, Ink, .652f);
                Bar(x, 4.504f, k * 7.63f, 5.723f, .535f, Ink, .652f);
                Bar(k * 7.746f, 5.647f, k * 3.265f, 5.647f, .284f, Ink, .83f);
                Bar(x, .25f, x, 4.55f, .144f, tint, 1, FxSurface.Ribbon);
                Bar(x, 4.55f, k * 7.744f, 5.647f, .144f, tint, 1, FxSurface.Ribbon);
                Bar(k * 7.744f, 5.647f, k * 3.27f, 5.647f, .108f, tint, 1, FxSurface.Ribbon);
                if (!preview)
                {
                    Deck(x - k * .18f, 2.31f, .038f, 4.13f, Cream, .83f, FxSurface.Ribbon);
                    Deck(x + k * .377f, 2.31f, .021f, 3.038f, tint, .83f);
                    for (int s = 0; s < 9; s++)
                    {
                        float h = .46f + s * .421f;
                        Bar(x - k * .084f, h, x - k * .624f, h + .267f, .112f, tint, .812f,
                            FxSurface.Guide, s * .145f);
                    }
                    for (int s = 0; s < 5; s++)
                        Bar((3.568f + .32f * s) * k, 5.79f, (3.776f + .32f * s) * k, 6.125f,
                            .137f, s == 0 ? signal : tint, 1, FxSurface.Guide, -.131f * s);
                    for (int s = 0; s < 5; s++)
                    {
                        float t = s * 1.416f;
                        Deck(x - .51f * k * Sin(t), .643f + t * .705f, .059f, .059f, Cream, .86f, FxSurface.Guide, t);
                    }
                }
                if (turn != 0 && turn != 2 && side == -turn && !preview)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float a = k * (7.921f - i * 1.038f), b = a - k * .703f;
                        Bar(a, 2.966f, b, 2.22f, .459f, Ink, .93f);
                        Bar(a, 1.464f, b, 2.22f, .459f, Ink, .93f);
                        Bar(a, 2.966f, b, 2.22f, .28f, signal, 1, FxSurface.Guide, i * .151f);
                        Bar(a, 1.464f, b, 2.22f, .28f, signal, 1, FxSurface.Guide, i * .151f);
                    }
                }
                Deck(x, 4.535f, 1.148f, 1.148f, Cream, .836f, FxSurface.Flare);
                Deck(k * 3.252f, 5.645f, .78f, .78f, tint, .807f, FxSurface.Flare);
            }

            // Chamfered number and direction plaque. The top half carries
            // contrast against the sky, the lower half stays above traffic.
            const float hub = 5.652f;
            Deck(0, hub, 8.9f, 4.3f, tint, .61f, FxSurface.Glow);
            void Plaque(float width, float height, int colour, float alpha)
            {
                float end = width - .392f;
                Deck(0, hub, 2 * end, height * 2, colour, alpha);
                for (int k = -1; k <= 1; k += 2)
                    course.Quad(Point(k * end, hub - height), Point(k * width, hub - height + .362f),
                                Point(k * width, hub + height - .362f), Point(k * end, hub + height),
                                colour, alpha * scale);
            }
            Plaque(3.082f, 1.081f, tint, 1);
            Plaque(2.994f, .993f, Ink, 1);
            Deck(-.289f, hub, .045f, 1.316f, tint, .765f);
            Deck(-1.572f, hub - .808f, 1.671f, .032f, tint, .582f);
            Deck(1.278f, hub - .808f, 1.63f, .032f, signal, .58f);
            void Digit(int value, float x)
            {
                byte mask = Digits[value % 10];
                if ((mask & 1) != 0) Deck(x, hub + .602f, .623f, .167f, Cream);
                if ((mask & 2) != 0) Deck(x + .317f, hub + .301f, .147f, .551f, Cream);
                if ((mask & 4) != 0) Deck(x + .317f, hub - .301f, .147f, .551f, Cream);
                if ((mask & 8) != 0) Deck(x, hub - .602f, .623f, .167f, Cream);
                if ((mask & 16) != 0) Deck(x - .317f, hub - .301f, .147f, .551f, Cream);
                if ((mask & 32) != 0) Deck(x - .317f, hub + .301f, .147f, .551f, Cream);
                if ((mask & 64) != 0) Deck(x, hub, .623f, .154f, Cream);
            }
            Digit((index + 1) / 10, -2.088f);
            Digit(index + 1, -1.09f);
            if (finish)
            {
                for (int j = 0; j < 4; j++)
                for (int i = 0; i < 6; i++)
                    Deck(.496f + i * .313f, hub + (j - 1.5f) * .313f, .313f, .313f,
                         ((i + j) & 1) == 0 ? Cream : Gold, ((i + j) & 1) == 0 ? 1 : .393f);
            }
            else if (turn == 0)
            {
                for (int i = 0; i < 2; i++)
                {
                    float top = hub + .649f - i * .639f;
                    Bar(.489f, top - .515f, 1.312f, top, .26f, signal, 1, FxSurface.Guide, i * .266f);
                    Bar(2.135f, top - .515f, 1.312f, top, .26f, signal, 1, FxSurface.Guide, i * .266f);
                }
            }
            else
            {
                int k = turn == 2 ? -1 : turn;
                const float cx = 1.291f;
                float stem = cx - k * .623f;
                Deck(stem, hub - .182f, .277f, 1.038f, signal, 1, FxSurface.Ribbon);
                Deck(cx + k * .056f, hub + .279f, 1.541f, .276f, signal, 1, FxSurface.Ribbon);
                if (turn == 2)
                {
                    Deck(cx - .623f, hub + .066f, .276f, .579f, signal, 1, FxSurface.Ribbon);
                    Bar(cx - 1.001f, hub + .012f, cx - .623f, hub - .472f, .259f, signal, 1, FxSurface.Ribbon);
                    Bar(cx - .245f, hub + .012f, cx - .623f, hub - .472f, .259f, signal, 1, FxSurface.Ribbon);
                }
                else
                {
                    for (int i = -1; i <= 1; i += 2)
                        Bar(cx + k * .381f, hub + .279f + i * .414f, cx + k * .896f,
                            hub + .279f, .25f, signal, 1, FxSurface.Ribbon);
                }
            }
        }
    }
}
