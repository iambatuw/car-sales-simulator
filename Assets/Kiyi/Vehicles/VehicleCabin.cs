using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static Kiyi.CoachPalette;

namespace Kiyi
{
    internal sealed partial class VehicleBuilder
    {
        const float Sill = .078f, Header = .929f;
        float CabinStart(float v) => Mix(shape.back, shape.roofBack, v) - (truck ? .008f : .076f) * v * (1 - v);
        float CabinEnd(float v) => Mix(shape.cowl, shape.roofFront, v) + (truck ? .083f : .161f) * v * (1 - v);

        Vector3 Greenhouse(float u, float v, float lift = 0)
        {
            float z0 = Mix(shape.back, shape.cowl, u);
            float u2 = Square(2 * u - 1);
            float baseX = W * (truck ? .878f : sport ? .835f : .856f) - (truck ? .016f : .038f) * u2;
            float topX = shape.roofWidth - (truck ? .013f : .046f) * u2;
            float x = Mix(baseX, topX, v) + v * (1 - v) * (truck ? .066f : .116f);
            float low = Top(baseX / Top(1, z0).x, z0).y - .011f;
            float high = shape.height - (truck ? .034f : .046f) - (truck ? .031f : .06f) * u2;
            return new Vector3(x + lift, Mix(low, high, v), Mix(CabinStart(v), CabinEnd(v), u));
        }

        float WindowEdge(bool front, float v)
        {
            float t = Unit(Sill, Header, v);
            float lower = Hump(t * 4.3f);
            float upper = Hump((1 - t) * 3.9f);
            float span = CabinEnd(v) - CabinStart(v);
            if (front) return 1 - (.073f + .045f * lower + .055f * upper) / span;
            float post = truck || classic ? .136f : sport && !rally ? .266f : .185f;
            return Min(.405f, (post + lower * .045f + upper * .096f) / span);
        }

        Vector3 Window(float t, float v, float lift = 0) =>
            Greenhouse(Mix(WindowEdge(false, v), WindowEdge(true, v), t), v, lift);

        float DoorPost => twoDoor ? (model == 7 ? -.294f : model == 4 ? -.748f : exotic ? -.536f : -.612f) :
                          model == 3 ? -.275f : -.221f;

        Vector3 Pillar(float z, float v, float offset)
        {
            float span = CabinEnd(v) - CabinStart(v);
            float u = (z + v * .064f - CabinStart(v)) / span;
            return Greenhouse(Clamp(u, WindowEdge(false, v), WindowEdge(true, v)), v, offset);
        }

        void CabinSide()
        {
            int horizontal = far ? 5 : 18;
            int vertical = far ? 3 : 10;
            void Region(float a, float b, int rows, Enamel infill)
            {
                mesh.Grid(Coat, right, 2, rows, (u, t) =>
                {
                    float v = Mix(a, b, t);
                    return Greenhouse(u * WindowEdge(false, v), v);
                });
                mesh.Grid(infill, right, horizontal, rows, (u, t) => Window(u, Mix(a, b, t)));
                mesh.Grid(Coat, right, 1, rows, (u, t) =>
                {
                    float v = Mix(a, b, t);
                    return Greenhouse(Mix(WindowEdge(true, v), 1, u), v);
                });
            }

            Region(0, Sill, 1, Coat);
            Region(Sill, Header, vertical, model == 11 || exotic ? Privacy : Tint);
            Region(Header, 1, 1, Coat);
            // Quarter window posts are anchored in body space, not parallel
            // to the raked windscreen. Coups retain a slender fixed pane.
            void Post(float z, float width, Enamel colour)
            {
                mesh.Grid(colour, right, 1, vertical, (u, v) =>
                    Pillar(z + (u - .5f) * width, Mix(Sill, Header, v), .007f));
            }
            Post(DoorPost, twoDoor ? .033f : .107f, Piano);
            if (!twoDoor && (wagon || model == 11)) Post(shape.rearAxle + .21f, .091f, Piano);
            if (far) return;
            if (!twoDoor) Post(DoorPost, .01f, Soot);
            Enamel brightwork = luxury || classic || model == 9 ? Silver : Piano;
            foreach (float t in new[] { 0f, 1f })
            {
                mesh.Line(Seal, right, .033f, vertical, f => Window(t, Mix(Sill, Header, f), .009f));
                mesh.Line(brightwork, right, .013f, vertical, f => Window(t, Mix(Sill, Header, f), .012f));
            }
            foreach (float v in new[] { Sill, Header })
            {
                mesh.Line(Seal, right, .034f, horizontal, u => Window(u, v, .009f));
                mesh.Line(brightwork, right, .014f, horizontal, u => Window(u, v, .012f));
            }
            mesh.Line(Smoke, right, .018f, horizontal, u => Window(u, Header - .044f, .004f));
        }

        float ScreenBow(int sign, float v) => sign * Mix(truck ? .056f : .135f, truck ? .035f : .081f, v);

        Vector3 Screen(int sign, float u, float v, float lift = 0)
        {
            var side = Greenhouse(sign == 1 ? 1 : 0, v);
            float z = side.z + ScreenBow(sign, v) * (1 - u * u);
            float x = side.x * u;
            float baseZ = (sign == 1 ? shape.cowl : shape.back) + ScreenBow(sign, 0) * (1 - u * u);
            float bottom = Top(x / Top(1, baseZ).x, baseZ).y - Greenhouse(sign == 1 ? 1 : 0, 0).y - .007f;
            float crown = Mix(bottom, truck ? .034f : .046f, v) + .037f * v * (1 - v);
            return new Vector3(x, side.y + crown * (1 - u * u) + lift, z + lift * sign);
        }

        Vector3 Roof(float u, float t, float lift = 0)
        {
            var side = Greenhouse(t, 1);
            float crown = (1 - u * u) * (truck ? .034f : .046f);
            float bow = Mix(ScreenBow(-1, 1), ScreenBow(1, 1), t) * (1 - u * u);
            return new Vector3(side.x * u, side.y + crown + lift, side.z + bow);
        }

        void CabinTop()
        {
            int n = far ? 6 : 16;
            mesh.Grid(Coat, up, n, far ? 4 : 12, (u, v) => Roof(2 * u - 1, v));
            foreach (int sign in new[] { -1, 1 })
            {
                var normal = forward * sign + up * (truck ? .21f : .72f);
                float windscreen = sign < 0 && !wagon && !truck && !luxury ? .832f : .904f;
                float low = sign < 0 && exotic ? .226f : .078f;
                float high = sign < 0 && truck ? .834f : .927f;
                void Area(float a, float b, int segments, Enamel fill)
                {
                    mesh.Grid(fill, normal, n, segments, (u, v) =>
                        Screen(sign, (2 * u - 1) * windscreen, Mix(a, b, v)));
                    var start = mesh.Mark();
                    mesh.Grid(Coat, normal, 2, segments, (u, v) =>
                        Screen(sign, Mix(windscreen, 1, u), Mix(a, b, v)));
                    mesh.Mirror(start);
                }
                Area(0, low, 1, Piano);
                Area(low, high, far ? 2 : 7, sign < 0 ? Smoke : Laminated);
                Area(high, 1, 1, Coat);
                if (far) continue;
                foreach (float v in new[] { low, high })
                    mesh.Line(Seal, normal, v == low ? .029f : .022f, n,
                        t => Screen(sign, (2 * t - 1) * windscreen, v, .004f));
                foreach (int side in new[] { -1, 1 })
                {
                    mesh.Line(Seal, normal, .028f, 8, t =>
                        Screen(sign, side * windscreen, Mix(low, high, t), .005f));
                    if (classic) mesh.Line(Silver, normal, .012f, 8, t =>
                        Screen(sign, side * windscreen, Mix(low, high, t), .008f));
                }
                if (sign > 0)
                {
                    mesh.Grid(Smoke, normal, n, 1, (u, v) =>
                        Screen(sign, (2 * u - 1) * windscreen, high - .067f * v, .003f));
                    foreach (int i in new[] { -1, 0 })
                    {
                        mesh.Line(Seal, normal, .016f, 7, t =>
                            Screen(1, i * .753f + Mix(-.028f, .649f, t), .132f - .024f * t, .009f));
                        mesh.Dash(Graphite, normal, .018f, Screen(1, i * .753f + .599f, .052f, .008f),
                            Screen(1, i * .753f + .285f, .124f, .013f));
                    }
                    mesh.Grid(Piano, normal, 4, 2, (u, v) => Screen(1, (u - .5f) * .084f, .757f + .152f * v, .008f));
                    mesh.Grid(Seal, normal, 6, 3, (u, v) =>
                        Screen(1, (u - .5f) * (.326f - .026f * Square(2 * v - 1)), .712f + .091f * v, .012f));
                }
                else if (!classic)
                {
                    mesh.Grid(Stop, normal, 6, 1, (u, v) => Screen(-1, (u - .5f) * .516f, high - .071f + v * .038f, .007f));
                    if (wagon) mesh.Line(Seal, normal, .019f, 7, t => Screen(-1, t * .677f, .094f + t * .046f, .012f));
                }
            }
            if (luxury || model == 9 || model == 2 || (model == 1 && tune > 1))
            {
                // The GT gets one continuous smoked panel that narrows toward the tail.
                Vector3 Sunroof(float u, float v, float lift) =>
                    Roof((u * 2 - 1) * (model == 2 ? .703f + .157f * v : .778f),
                        Mix(.103f, .929f, v), lift);
                mesh.Grid(Smoke, up, n, far ? 3 : 9, (u, v) => Sunroof(u, v, .006f));
                if (!far)
                {
                    if (model != 2)
                        mesh.Line(Seal, up, .019f, n, t => Sunroof(t, .515f, .009f));
                    foreach (float edge in new[] { 0f, 1f })
                    {
                        mesh.Line(Piano, up, .026f, 9, t => Sunroof(edge, t, .009f));
                        mesh.Line(Piano, up, .026f, n, t => Sunroof(t, edge, .009f));
                    }
                }
            }
            if (far) return;
            if (!classic && !truck)
            {
                var centre = Roof(0, .136f, -.004f);
                mesh.Bezel(Piano, Piano, right, .026f, .11f,
                    centre + back * .066f, centre + up * .093f + back * .037f,
                    centre + up * .075f, centre + forward * .111f);
                mesh.Bezel(Piano, Piano, left, .026f, .11f,
                    centre + back * .066f, centre + up * .093f + back * .037f,
                    centre + up * .075f, centre + forward * .111f);
            }
            if (model == 3 || model == 9 || model == 11)
            {
                var mark = mesh.Mark();
                Enamel rail = luxury ? Silver : Carbon;
                for (int i = 0; i < 6; i++)
                {
                    float a = .068f + i * .145f;
                    mesh.Bar(rail, Roof(.879f, a, .059f), Roof(.879f, a + .145f, .059f), right, .046f, .037f);
                }
                foreach (float t in new[] { .086f, .49f, .91f })
                    mesh.Bar(Seal, Roof(.879f, t, -.004f), Roof(.879f, t, .056f), right, .056f, .113f);
                mesh.Mirror(mark);
            }
        }

        void SideDetails()
        {
            SideMirror();
            float rear = shape.rearAxle + arch + lip + .073f;
            float front = shape.frontAxle - arch - lip - .082f;
            Enamel runner = truck || model == 11 || tune > 1 || exotic ? Graphite : Cove;
            mesh.Grid(runner, right, far ? 3 : 14, 2, (u, v) =>
                Side(Mix(rear - .048f, front + .048f, u), Mix(.01f, .153f, v), .018f));
            if (far) return;
            float frontTop = shape.cowl - .05f;
            float rearTop = shape.rearAxle + .167f;
            void Shut(float head, float foot, float bend)
            {
                mesh.Line(Seal, right, .009f, 24, t =>
                {
                    float z = Mix(foot, head, Ease(Unit(.1f, .99f, t))) + bend * Sin(PI * t);
                    return Side(z, Mix(.172f, .99f, t), .008f);
                });
                mesh.Line(Seal, up, .009f, 4, t => Top(Mix(.876f, 1, t), head, .007f));
            }
            Shut(frontTop, front, -.053f);
            Shut(DoorPost, DoorPost + .049f, -.049f);
            if (!twoDoor) Shut(rearTop, rear, .066f);
            mesh.Line(Seal, right, .011f, 17, t => Side(Mix(twoDoor ? DoorPost + .049f : rear, front, t), .172f, .007f));
            mesh.Line(tune >= 2 ? Carbon : truck || luxury || classic ? Silver : Shade, right, .028f, 16,
                t => Side(Mix(rear - .041f, front + .041f, t), .092f, .03f));
            if (truck)
            {
                mesh.Bar(Carbon, new Vector3(W, B - .03f, rear), new Vector3(W, B - .03f, front), right, .165f, .066f);
                mesh.Bar(Nickel, new Vector3(W + .082f, B - .021f, rear), new Vector3(W + .082f, B - .021f, front), right, .019f, .046f);
                // Reinforced door rub strip with a narrow nickel edge.
                mesh.Grid(Piano, right, 14, 1, (u, v) =>
                    Side(Mix(rear, front, u), .238f + .078f * v, .018f));
                mesh.Line(Nickel, right, .014f, 14, t => Side(Mix(rear, front, t), .31f, .022f));
                if (!twoDoor)
                    mesh.Dash(Seal, right, .016f, Side(DoorPost + .024f, .238f, .026f),
                        Side(DoorPost + .024f, .316f, .026f));
            }
            else if (model == 2 || exotic)
            {
                // Taper the sill blade upward behind the door.
                mesh.Grid(Piano, right, 14, 2, (u, v) =>
                    Side(Mix(rear, front, u), .057f + v * (.069f + .135f * Hump(3 * u)), .039f));
                mesh.Line(tune == 3 ? Bronze : Nickel, right, .014f, 14,
                    t => Side(Mix(rear, front, t), .126f + .135f * Hump(3 * t), .043f));
            }
            else if (classic)
                mesh.Line(Silver, right, .021f, 24, t => Side(Mix(tailZ, noseZ, t), .793f, .013f));
            Handle(DoorPost + .172f);
            if (!twoDoor) Handle(rearTop + .202f);
            if (exotic || model == 2 || model == 4 || tune >= 2)
            {
                bool intake = exotic || model == 4;
                float z = intake ? rear + .109f : front + .112f;
                float depth = exotic ? .36f : .177f;
                Vector3 V(float t, float k) => Side(z + (intake ? t : -t) * depth, k, .013f);
                mesh.Bezel(Carbon, Soot, right, .021f, .134f,
                    V(-.34f, .627f), V(.976f, .719f), V(.44f, exotic ? .261f : .537f), V(.007f, exotic ? .213f : .52f));
                if (!exotic) mesh.Dash(Nickel, right, .014f, V(-.124f, .617f) + right * .03f, V(.629f, .643f) + right * .03f);
            }
            if (model == 7)
                mesh.Line(Seal, right, .017f, 17, t => Side(shape.back - .062f, t, .011f));
        }

        void Handle(float z)
        {
            Enamel finish = truck ? Carbon : luxury || classic ? Silver : Coat;
            float y = .824f;
            Vector3 P(float dz, float h) => Side(z + dz, y + h / (shape.waist - B), .008f);
            mesh.Bezel(Shade, Seal, right, .008f, .27f, P(-.112f, 0), P(-.088f, .029f), P(.069f, .029f),
                P(.108f, .016f), P(.083f, -.026f), P(-.077f, -.026f));
            mesh.Bezel(Shade, finish, right, .019f, .169f, P(-.093f, .004f), P(-.083f, .025f),
                P(.084f, .024f), P(.104f, .002f), P(.071f, -.005f), P(-.073f, -.004f));
        }

        void SideMirror()
        {
            var foot = Greenhouse(.972f, .112f, -.02f);
            var centre = new Vector3(W + .056f, foot.y + .067f, foot.z - .094f);
            float size = truck ? 1.174f : sport ? .939f : 1;
            mesh.Bar(Piano, foot, centre - right * .045f, forward, .073f, .043f);
            int segments = far ? 6 : 12;
            Enamel shell = classic ? Silver : tune > 1 || truck ? Piano : Coat;
            Vector3 Rim(float t, float scale, float length)
            {
                float a = 2 * PI * t;
                float x = Cos(a);
                float y = Sin(a);
                return centre + new Vector3(.128f * x * scale, .072f * y * scale + .012f * x,
                    length - .026f * x) * size;
            }
            for (int i = 0; i < segments; i++)
            {
                float a = (float)i / segments, b = (float)(i + 1) / segments;
                var normal = Rim((a + b) * .5f, 1, 0) - centre;
                mesh.Quad(Piano, normal, Rim(a, .93f, -.034f), Rim(b, .93f, -.034f), Rim(b, 1, .013f), Rim(a, 1, .013f));
                mesh.Quad(shell, normal + forward * .09f, Rim(a, 1, .013f), Rim(b, 1, .013f),
                    Rim(b, .74f, .068f), Rim(a, .74f, .068f));
                mesh.Quad(shell, forward, Rim(a, .74f, .068f), Rim(b, .74f, .068f), Rim(b, 0, .087f), Rim(a, 0, .087f));
                mesh.Quad(Piano, back, Rim(a, .93f, -.034f), Rim(b, .93f, -.034f), Rim(b, .79f, -.038f), Rim(a, .79f, -.038f));
                mesh.Quad(Mirror, back, Rim(a, .79f, -.038f), Rim(b, .79f, -.038f), Rim(b, 0, -.043f), Rim(a, 0, -.043f));
            }
            if (!far && !classic && !truck)
                mesh.Dash(Ice, forward, .008f, Rim(0, .89f, .045f), Rim(.5f, .302f, .097f));
        }

        void FillerCap()
        {
            float z = shape.rearAxle - .294f;
            mesh.Line(Seal, right, .006f, 20, t =>
                SideAt(z + .069f * Cos(t * 2 * PI), Hip(z) - .151f + .065f * Sin(t * 2 * PI), .008f));
        }
    }
}
