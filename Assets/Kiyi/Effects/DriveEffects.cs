using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace Kiyi
{
    /// <summary>
    /// World-space feedback for the driver. No colliders, timers or gameplay
    /// state of its own beyond the visual lifetimes driven by the caller's dt.
    /// </summary>
    public sealed partial class DriveEffects
    {
        const int Mint = 0x47E4CE, Ink = 0x102236, Cream = 0xFFEAC8, Coral = 0xFF8359,
            Gold = 0xFFBC66, Ice = 0xC7F6FC, Sea = 0x47B9E0, Dust = 0xB8AD99, Mist = 0xDEE8EB;
        const float WashTime = 3f;
        enum Kind { Plume, Spark, Foam, Drop, Paper, Shine, Air }

        struct Particle
        {
            internal Kind kind;
            internal Vector3 position, velocity;
            internal float age, life, radius, seed;
            internal int tint;
        }

        struct Track
        {
            internal Vector3 a, b, rightA, rightB;
            internal float life, opacity;
        }

        readonly Particle[] particles = new Particle[384];
        readonly Track[] tracks = new Track[136];
        readonly FxBatch moving;
        readonly Material material;
        readonly int clockProperty;
        int particleCount, trackCount, overwrite;
        uint noise = 0x2eac499;
        float clock, previousSpeed, plumeBudget, windBudget, washBudget, shineBudget, washTimer;
        float trackHalfWidth, axleSetback;
        Vector3 lastCar, lastRear, lastRight;
        Transform focus, washed;
        Vector3 washPosition, washForward, washRight;
        float washLength, washHalfWidth, washHeight;

        public DriveEffects(Transform parent)
        {
            var root = new GameObject("KIYI · Sürüş efektleri");
            root.transform.SetParent(parent, true);
            var owner = root.AddComponent<DriveEffectsOwner>();
            material = new Material(Resources.Load<Shader>("KiyiDriveFx")) { name = "KIYI · Rota ve izler" };
            owner.material = material;
            clockProperty = Shader.PropertyToID("_FxClock");
            course = owner.Batch("Rota", 740);
            afterglow = owner.Batch("Geçiş", 740);
            moving = owner.Batch("Teker izleri ve parçacıklar", 760);
        }

        // Local random stream avoids perturbing sales or race generation.
        float Range(float low, float high)
        {
            noise ^= noise << 13;
            noise ^= noise >> 17;
            noise ^= noise << 5;
            return low + (high - low) * ((noise & 0x00ffffffu) / 16777216f);
        }

        void Spawn(Kind kind, Vector3 p, Vector3 velocity, float life, float radius, int tint)
        {
            int index = particleCount < particles.Length ? particleCount++ : overwrite++ % particles.Length;
            particles[index] = new Particle
            {
                kind = kind, position = p, velocity = velocity, life = life,
                radius = radius, tint = tint, seed = Range(0, 6.2832f)
            };
        }

        public void Celebrate(Vector3 pos)
        {
            for (int i = 0; i < 74; i++)
            {
                int hue = i % 5;
                float angle = Range(0, 2 * PI);
                var axis = new Vector3(Sin(angle), 0, Cos(angle));
                var start = pos + axis * Range(.64f, 1.87f) + up * Range(.728f, 1.416f);
                var velocity = axis * Range(.511f, 4.6f) + up * Range(4.8f, 9.3f);
                Spawn(Kind.Paper, start, velocity, Range(1.21f, 2.16f), Range(.051f, .11f),
                      hue == 0 ? Cream : hue == 1 ? Gold : hue == 2 ? Coral : Mint);
                if (i % 4 == 0)
                    Spawn(Kind.Spark, start, velocity * .873f, Range(.414f, .778f), Range(.062f, .172f), Gold);
            }
        }

        public void Wash(Transform vehicle)
        {
            if (!vehicle) return;
            washed = vehicle;
            VehicleView view = vehicle.GetComponent<VehicleView>();
            washLength = view ? view.Length : 4.38f;
            washHalfWidth = view ? view.Width * .5f : .95f;
            washHeight = view ? view.Height : 1.48f;
            washTimer = WashTime;
            washBudget = shineBudget = 0;
            WashPose();
        }

        void WashPose()
        {
            if (!washed) return;
            washPosition = washed.position;
            washForward = washed.forward;
            washRight = washed.right;
        }

        public void Tick(Transform vehicle, float speed, float steer, bool handbrake, float dt)
        {
            if (dt <= 0 || !material) return;
            clock = Repeat(clock + dt, 1024f);
            material.SetFloat(clockProperty, clock);
            if (passing > 0)
            {
                passing -= dt;
                if (passing <= 0) afterglow.Hide();
                else afterglow.Opacity(Square(passing / .55f));
            }
            if (vehicle) Wake(vehicle, speed, steer, handbrake, dt);
            else focus = null;
            moving.Clear();
            DrawTracks(dt);
            if (washTimer > 0) Spray(dt);
            Advance(dt);
            moving.Submit();
        }

        static float Square(float x) => x * x;

        void Wake(Transform vehicle, float speed, float steer, bool handbrake, float dt)
        {
            var origin = vehicle.position;
            var direction = vehicle.forward;
            var rightAxis = vehicle.right;
            if (focus != vehicle || (origin - lastCar).sqrMagnitude > Square(3 + Abs(speed) * dt * 2))
            {
                focus = vehicle;
                VehicleView view = vehicle.GetComponent<VehicleView>();
                trackHalfWidth = view ? view.Width * .418f : .809f;
                axleSetback = view ? view.Length * .308f : 1.29f;
                lastCar = origin;
                lastRear = origin - direction * axleSetback;
                lastRight = rightAxis;
                previousSpeed = speed;
                windBudget = plumeBudget = 0;
                return;
            }

            float v = Abs(speed);
            float acceleration = (v - Abs(previousSpeed)) / Max(dt, .005f);
            float slip = Abs(Dot(origin - lastCar, rightAxis)) / Max(dt, .005f);
            float slide = Max(InverseLerp(2.94f, 8.446f, slip), InverseLerp(11.73f, 23.67f, Abs(steer) * v));
            float stopping = InverseLerp(7.68f, 13.9f, -acceleration);
            float launch = InverseLerp(4.89f, 9.72f, acceleration) * (1 - InverseLerp(4, 12, v));
            float intensity = handbrake ? 1 : Max(slide, Max(stopping, launch * .657f));
            intensity *= InverseLerp(.77f, 3.33f, v);

            Vector3 rear = origin - direction * axleSetback;
            if (intensity > .078f)
            {
                if ((rear - lastRear).sqrMagnitude > .0004f)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var a = lastRear + lastRight * (side * trackHalfWidth);
                        var b = rear + rightAxis * (side * trackHalfWidth);
                        a.y = Max(.018f, a.y + .008f);
                        b.y = Max(.018f, b.y + .008f);
                        Trace(a, b, lastRight, rightAxis, intensity);
                    }
                plumeBudget += dt * (11 + 32 * intensity);
                int count = Min(10, (int)plumeBudget);
                plumeBudget -= (int)plumeBudget;
                for (int i = 0; i < count; i++)
                {
                    float side = Range(-1, 1) < 0 ? -1 : 1;
                    Vector3 p = Lerp(rear, lastRear, Range(0, 1)) + rightAxis * (side * trackHalfWidth) + up * .132f;
                    Vector3 velocity = rightAxis * (side * Range(.32f, 1.12f)) + up * Range(.45f, 1.34f);
                    velocity += direction * (speed * Range(.037f, .147f));
                    Spawn(Kind.Plume, p, velocity, Range(.335f, .746f), intensity * Range(.32f, .617f),
                          stopping > .5f || handbrake ? Mist : Dust);
                }
            }
            float rush = InverseLerp(19.2f, 43f, v);
            if (rush > 0)
            {
                windBudget += dt * 34 * rush;
                int n = Min(8, (int)windBudget);
                windBudget -= (int)windBudget;
                for (int i = 0; i < n; i++)
                {
                    float side = Range(-1, 1) < 0 ? -1 : 1;
                    Vector3 p = origin + rightAxis * (side * Range(1.78f, 4.92f)) +
                                up * Range(.292f, 2.82f) + direction * Range(3.2f, 8.6f);
                    Spawn(Kind.Air, p, -direction * Range(1.7f, 4.2f), Range(.132f, .309f),
                          rush * Range(.72f, 1.518f), Ice);
                }
            }

            lastCar = origin;
            lastRear = rear;
            lastRight = rightAxis;
            previousSpeed = speed;
        }

        void Trace(Vector3 a, Vector3 b, Vector3 aRight, Vector3 bRight, float opacity)
        {
            int index;
            if (trackCount < tracks.Length) index = trackCount++;
            else
            {
                index = 0;
                for (int i = 1; i < tracks.Length; i++)
                    if (tracks[i].life < tracks[index].life) index = i;
            }
            tracks[index] = new Track
            {
                a = a, b = b, rightA = aRight * .115f, rightB = bRight * .115f,
                opacity = .57f * opacity, life = 2.17f
            };
        }

        void DrawTracks(float dt)
        {
            for (int i = trackCount - 1; i >= 0; i--)
            {
                ref Track t = ref tracks[i];
                t.life -= dt;
                if (t.life <= 0)
                {
                    tracks[i] = tracks[--trackCount];
                    continue;
                }
                float alpha = t.opacity * SmoothStep(0, 1, t.life / 1.93f);
                moving.Quad(t.a - t.rightA, t.a + t.rightA, t.b + t.rightB, t.b - t.rightB,
                             Ink, alpha, FxSurface.Skid);
            }
        }

        void Spray(float dt)
        {
            WashPose();
            float f = 1 - washTimer / WashTime;
            washTimer = Max(0, washTimer - dt);
            if (washTimer <= 0) washed = null;
            float cover = Clamp01(Min(f * 12, (1 - f) * 7));
            float z = -.414f * washLength * Cos(2 * PI * f);
            float level = washHeight * (1 - .356f * InverseLerp(.133f, .415f, Abs(z) / washLength));
            Vector3 sweep = washPosition + washForward * z;
            if (f < .906f)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    var tip = sweep + washRight * (side * (washHalfWidth + .83f)) + up * (level + 1.221f);
                    for (int j = 0; j < 7; j++)
                    {
                        float sample = j / 6f;
                        var start = tip + washForward * ((sample - .5f) * .284f);
                        float x = washHalfWidth * (.154f + sample * .966f);
                        var end = sweep + washRight * (x * side) + up * (level * (1 - .707f * Square(sample))) +
                                  washForward * ((sample - .5f) * 1.168f + .082f * Sin(31 * clock + j));
                        var ray = Cross(end - start, washForward).normalized * .023f;
                        var spread = washForward * .071f + ray;
                        moving.Quad(start - ray, start + ray, end + spread, end - spread, j % 3 == 0 ? Ice : Sea,
                                     cover * .536f, FxSurface.Jet, sample, cover * .191f);
                    }
                    moving.Billboard(tip, .202f, Ice, .513f * cover, FxSurface.Glint);
                }
                washBudget += dt * (f < .557f ? 166 : 109) * cover;
                int count = Min(28, (int)washBudget);
                washBudget -= (int)washBudget;
                for (int i = 0; i < count; i++)
                {
                    float side = Range(-1, 1) < 0 ? -1 : 1;
                    float x = Range(.162f, 1.109f);
                    var p = sweep + washRight * (side * x * washHalfWidth) + washForward * Range(-.514f, .619f) +
                            up * (level * (1.027f - .267f * Square(x)) + Range(.096f, .247f));
                    var outward = washRight * side;
                    var velocity = outward * Range(.66f, 2.814f) + up * Range(.52f, 1.86f) + washForward * Range(-1.5f, 1.5f);
                    if (Range(0, 1) < (f < .49f ? .62f : .207f))
                        Spawn(Kind.Foam, p, velocity * .591f, Range(.347f, .762f), Range(.044f, .141f), Ice);
                    else
                        Spawn(Kind.Drop, p, velocity, Range(.379f, .646f), Range(.013f, .034f), i % 4 == 0 ? Sea : Ice);
                }
            }
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 patch = washPosition + washRight * (side * washHalfWidth) + up * .014f;
                moving.Patch(patch, washRight * 1.26f, washForward * washLength * .814f,
                              Sea, .31f * cover, FxSurface.Glow);
                for (int i = 0; i < 3; i++)
                {
                    float age = Repeat(2 * f + i * .336f, 1);
                    float size = .167f + .813f * age;
                    Vector3 ripple = patch + washForward * ((i - 1) * 1.327f) + washRight * (.36f * side);
                    moving.Patch(ripple, washRight * size, washForward * size * .88f,
                                  Ice, .31f * cover * (1 - age), FxSurface.Ripple);
                }
            }
            if (f > .741f && f < .957f)
            {
                shineBudget += dt * 16f;
                if (shineBudget >= 1)
                {
                    shineBudget -= 1;
                    float side = Range(-1, 1) < 0 ? -1 : 1;
                    Vector3 point = washPosition + washForward * Range(-.41f, .41f) * washLength +
                                    washRight * (side * washHalfWidth * Range(.7f, 1)) + up * washHeight * Range(.65f, 1.1f);
                    Spawn(Kind.Shine, point, up * .197f, .432f, Range(.12f, .31f), Cream);
                }
            }
        }

        void Advance(float dt)
        {
            for (int i = particleCount - 1; i >= 0; i--)
            {
                ref Particle p = ref particles[i];
                p.age += dt;
                if (p.age >= p.life)
                {
                    particles[i] = particles[--particleCount];
                    continue;
                }
                float f = p.age / p.life;
                float fade = Sin(PI * f);
                float size = p.radius;
                p.position += p.velocity * dt;
                switch (p.kind)
                {
                    case Kind.Paper:
                    {
                        p.velocity += down * (12.3f * dt);
                        p.velocity *= 1 - Min(.41f, .528f * dt);
                        p.velocity.x += 2.75f * dt * Sin(p.seed * 2 + f * 16);
                        float angle = p.seed + f * (13.51f + p.seed);
                        float tilt = Cos(angle * 1.268f);
                        Vector3 span = new Vector3(Cos(angle), 0, Sin(angle));
                        Vector3 normal = Cross(span, up);
                        Vector3 tall = up * tilt + normal * Sin(angle * 1.268f);
                        float r = size * Min(1, (1 - f) * 4);
                        moving.Patch(p.position, span * (.55f * r), tall * r, p.tint,
                            .96f * Min(1, (1 - f) * 3.8f), FxSurface.Guide, p.seed);
                        break;
                    }
                    case Kind.Plume:
                        p.velocity *= Max(0, 1 - 1.67f * dt);
                        p.velocity.y += dt * .528f;
                        moving.Billboard(p.position, size * (.42f + f), p.tint,
                            .317f * fade * (1 - f * .67f), FxSurface.Smoke);
                        break;
                    case Kind.Foam:
                        p.velocity.y -= dt * 1.87f;
                        moving.Billboard(p.position, size * Sqrt(fade), p.tint, .791f * fade, FxSurface.Bubble);
                        break;
                    case Kind.Drop:
                    {
                        p.velocity.y -= dt * 10.56f;
                        Vector3 d = p.velocity * .023f;
                        var width = Cross(p.velocity, up).normalized * size;
                        moving.Patch(p.position, width, d, p.tint, .648f * fade, FxSurface.Streak);
                        break;
                    }
                    case Kind.Air:
                        moving.Patch(p.position, up * .013f, p.velocity.normalized * size,
                                      p.tint, .137f * fade, FxSurface.Streak);
                        break;
                    default:
                        if (p.kind == Kind.Spark) p.velocity.y -= dt * 7.35f;
                        moving.Billboard(p.position, size * fade, p.tint, .972f * fade, FxSurface.Glint);
                        break;
                }
            }
        }
    }
}
