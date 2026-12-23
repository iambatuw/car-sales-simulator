using UnityEngine;

namespace Kiyi
{
    /// <summary>Visual pose only. The owner calls Animate once per simulation tick, even at rest.</summary>
    public sealed class CitizenView : MonoBehaviour
    {
        Transform[] bones;
        CitizenStyle style;
        Mesh generated;
        float clock, phase, motion, voice, blinkIn, stride, lean, speed, hairSwing;
        Buyer customer;
        int attempts;
        bool browsing, waiting, attending;
        float inspect, patience, attention, greeting, refusal;

        internal void ShowroomPose(Buyer buyer, bool first, bool nearby)
        {
            if (customer != buyer)
            {
                customer = buyer;
                attempts = buyer?.attempts ?? 0;
                refusal = 0;
            }
            browsing = first && buyer != null;
            waiting = !first || buyer == null;
            if (nearby && !attending && first) greeting = 1;
            attending = nearby;
        }

        static float Pulse(float remaining)
        {
            float edge = Mathf.Clamp01(Mathf.Min(remaining, 1 - remaining) * 3.5f);
            return edge * edge * (3 - 2 * edge);
        }

        internal void Initialize(Mesh mesh, Transform[] skeleton, CitizenStyle appearance)
        {
            generated = mesh;
            bones = skeleton;
            style = appearance;
            clock = style.start;
            phase = Mathf.Repeat(clock * .71f, 1f);
            blinkIn = 1f + 3f * phase;
            Animate(0, false, 0);
        }

        void OnDestroy()
        {
            if (generated) CitizenArt.Release(generated);
        }

        Transform Bone(Joint joint) => bones[(int)joint];

        public void Animate(float metersPerSecond, bool talking, float dt)
        {
            if (bones == null) return;
            dt = Mathf.Max(0, dt);
            clock += dt * style.tempo;
            float t = clock;
            float v = Mathf.Clamp(metersPerSecond / style.scale, 0, 2.6f);
            float walk = Mathf.Clamp01(Mathf.Sqrt(v / 1.45f));
            float transition = 1 - Mathf.Exp(-12 * dt);
            float accel = (v - speed) / Mathf.Max(.01f, dt);
            speed = v;
            motion += (walk - motion) * transition;
            voice += ((talking ? 1 : 0) - voice) * transition;
            lean += (Mathf.Clamp(accel, -5, 6) - lean) * (1 - Mathf.Exp(-8 * dt));

            // Speed / stride length sets cadence. During stance the planted sole travels
            // backwards at the owner's translation speed, including for shorter citizens.
            stride = 1.26f * motion;
            phase = Mathf.Repeat(phase + dt * v / Mathf.Max(.42f, 1.26f * walk), 1);
            float angle = phase * Mathf.PI * 2;
            float gait = Mathf.Cos(angle) * motion;
            float shift = Mathf.Sin(angle) * motion;
            float breath = Mathf.Sin(t * 2.19f);
            float relax = Mathf.Sin(t * 1.33f) * (1 - motion);
            float emphasis = .5f + .5f * Mathf.Sin(t * 4.3f + Mathf.Sin(t * 2));
            float nod = Mathf.Sin(t * 6.1f) * emphasis;
            if (talking && customer != null && customer.attempts != attempts)
            {
                attempts = customer.attempts;
                refusal = 1;
            }
            refusal = talking ? Mathf.Max(0, refusal - dt / 1.18f) : 0;
            greeting = Mathf.Max(0, greeting - dt / 1.55f);
            float reject = Pulse(refusal);
            float ease = 1 - Mathf.Exp(-5 * dt);
            attention += ((attending || talking ? 1 : 0) - attention) * ease;
            inspect += ((browsing ? 1 : 0) - inspect) * ease;
            patience += ((waiting ? 1 : 0) - patience) * ease;
            float idle = (1 - motion) * (1 - attention);
            float study = idle * inspect * Pulse(Mathf.Repeat(t / 7.4f, 1));
            float lookAround = idle * patience * Pulse(Mathf.Repeat(t / 8.9f, 1));
            float wave = Pulse(greeting) * attention * (1 - voice) * (1 - motion);
            float hand = style.part * Mathf.Sin(2.67f * t);
            float pause = Pulse(Mathf.Repeat(t / 5.3f, 1) * 3);
            float gesture = voice * style.manner * (1 - .82f * pause) * (1 - reject);
            float twist = hand * gesture;
            float scan = study * Mathf.Sin(t * 1.04f) + style.part * lookAround;

            var pelvisRot = Quaternion.Euler(0, 6 * gait + 2 * relax, -1.8f * shift + .7f * relax);
            var center = new Vector3(-.025f * shift + .024f * relax,
                .934f + .002f * breath - .013f * motion - .029f * gait * gait, 0);

            var left = Step(phase, -1, out float leftPitch);
            var right = Step(Mathf.Repeat(phase + .5f, 1), 1, out float rightPitch);
            float separation = style.hip * .001f;
            var delta = pelvisRot * new Vector3(separation, 0, 0);
            center.y = Mathf.Min(center.y, Reach(left, center, -delta));
            center.y = Mathf.Min(center.y, Reach(right, center, delta));
            Bone(Joint.Hips).SetLocalPositionAndRotation(center, pelvisRot);
            Plant(0, left - (center - delta), pelvisRot, leftPitch);
            Plant(1, right - (center + delta), pelvisRot, rightPitch);

            var chest = Quaternion.Euler(3 * motion + lean + .7f * breath + gesture * (3 + nod) + 10 * study - 6 * reject,
                -6.5f * gait - 2.4f * relax + 6 * twist + 10 * scan,
                2.1f * shift + 2.2f * relax - 1.5f * twist + style.part * (4 * study - 3 * wave));
            Bone(Joint.Spine).localRotation = Quaternion.Inverse(pelvisRot) * chest;
            float glance = (10 * Mathf.Sin(.88f * t) + 4.5f * Mathf.Sin(1.81f * t)) *
                (1 - .64f * motion) * (1 - .84f * attention);
            glance += 23 * scan + reject * (13 + attempts * 3) * Mathf.Sin(13 * refusal);
            float pitch = 1.4f * breath + .9f * gait + 2.3f * Mathf.Sin(.63f * t) + 5 * gesture * nod
                + 21 * study + wave * (3 + 6 * Mathf.Sin(9 * greeting)) - 5 * reject;
            var gaze = Quaternion.Euler(pitch, glance + 1.6f * gait,
                relax * 2 + 4 * twist + style.part * (6 * study + 6 * pause * voice - 5 * reject));
            Bone(Joint.Head).localRotation = Quaternion.Inverse(chest) * gaze;
            hairSwing += (4.8f * shift - .7f * pitch + 1.8f * breath - hairSwing) * (1 - Mathf.Exp(-7 * dt));
            Bone(Joint.Hair).localRotation = Quaternion.Euler(hairSwing, -glance * .20f, hairSwing * .5f);

            for (int i = 0; i < 2; i++)
            {
                int side = i * 2 - 1;
                float address = gesture * (.53f + .47f * hand * side);
                float beat = address * (.67f + .33f * emphasis);
                float swing = side * ((18 + 10 * style.manner) * gait + 4 * shift);
                float rest = (1 - motion) * (1 - voice) * (.5f + .5f * side * style.part);
                var shoulder = Quaternion.Euler(
                    6 - swing - 36 * beat + breath + rest * (4 + relax * 3), -side * 7 * beat,
                    side * (6.1f + 2 * motion + 14 * address + 1.2f * relax + rest * 1.5f));
                var elbow = Quaternion.Euler(
                    -14 - motion * 4 - Mathf.Max(0, swing * .26f) - 84 * address - 3 * breath - rest * (13 + relax * 6),
                    -side * (6 + 27 * beat), -side * (3 + 7 * address));
                var wrist = Quaternion.Euler(
                    3 + 9 * beat * nod + 2 * gait, side * (6 + 49 * beat), side * (4 - 15 * beat));

                // The leading hand indicates a detail on the car, waves or counters an offer.
                if (side == style.part)
                {
                    float point = study * (.72f + .24f * breath);
                    shoulder = Quaternion.Slerp(shoulder, Quaternion.Euler(-40, -side * 16, side * 10), point);
                    elbow = Quaternion.Slerp(elbow, Quaternion.Euler(-17, -side * 8, 0), point);
                    float raise = wave + reject;
                    float arc = wave * Mathf.Sin(16 * greeting);
                    shoulder = Quaternion.Slerp(shoulder, Quaternion.Euler(-58, 0, side * 25), raise);
                    elbow = Quaternion.Slerp(elbow, Quaternion.Euler(-119 + 42 * reject, -side * 9, side * 16 * arc), raise);
                    wrist = Quaternion.Slerp(wrist, Quaternion.Euler(-6, -side * 79, side * 13 * arc), raise);
                }
                else
                {
                    shoulder = Quaternion.Slerp(shoulder, Quaternion.Euler(20, 0, side * 21), lookAround);
                    elbow = Quaternion.Slerp(elbow, Quaternion.Euler(-68, -side * 47, 0), lookAround);
                }
                Bone(Joint.UpperArm + i).localRotation = shoulder;
                Bone(Joint.Elbow + i).localRotation = elbow;
                Bone(Joint.Wrist + i).localRotation = wrist;
            }

            blinkIn -= dt;
            if (blinkIn < 0) blinkIn = 2.1f + 1.4f * (1 + Mathf.Sin(t * 2.47f));
            float open = Mathf.Clamp(Mathf.Abs(blinkIn - .089f) * 12, .045f, 1);
            Bone(Joint.Eyes).localScale = new Vector3(1, open, 1);
            var brows = Bone(Joint.Brows);
            brows.SetLocalPositionAndRotation(new Vector3(0, .155f + .001f * breath +
                gesture * (.002f + .005f * emphasis) + .007f * wave - .005f * reject, .105f),
                Quaternion.Euler(0, 0, twist * 3 + style.part * 4 * reject));
            float syllable = Mathf.Sin(t * 23 + Mathf.Sin(7.1f * t) * 1.2f);
            float mouth = voice * (1 - pause) * (.48f + .52f * emphasis) * (.5f + .5f * syllable);
            Bone(Joint.Lip).localPosition = new Vector3(0, .057f - .013f * mouth, .110f);
        }

        Vector3 Step(float cycle, int side, out float pitch)
        {
            const float contact = .55f;
            float z, lift = 0;
            if (cycle < contact)
            {
                z = .5f * contact - cycle;
                pitch = -10 * Mathf.Clamp01(1 - cycle / .1f) + 18 * Mathf.Clamp01((cycle - .44f) / .11f);
            }
            else
            {
                float u = (cycle - contact) / (1 - contact);
                // Hermite interpolation matches ground velocity at heel strike and push-off.
                z = -.5f * contact + u * u * (3 - 2 * u) - (1 - contact) * u;
                float arc = Mathf.Sin(u * Mathf.PI);
                lift = .063f * arc * arc;
                pitch = 4 + 14 * Mathf.Cos(u * Mathf.PI) + 7 * Mathf.Sin(2 * Mathf.PI * u);
            }
            pitch *= motion;
            float a = pitch * Mathf.Deg2Rad;
            float sn = Mathf.Sin(a), cs = Mathf.Cos(a), size = style.female ? .94f : 1;
            // Roll over the rounded shoe toe or meet the ground on the heel.
            float toe = Mathf.Clamp01(.130f * size * sn / (.008f * cs));
            float y = (.09f - .004f * toe * toe) * cs +
                (pitch > 0 ? .052f + .130f * toe : -.078f) * size * sn;
            return new Vector3(side * ((style.hip + 14) * .001f - .015f * motion),
                y + lift * motion, z * stride + side * style.part * .033f * (1 - motion));
        }

        static float Reach(Vector3 ankle, Vector3 hips, Vector3 offset)
        {
            var d = ankle - hips - offset;
            return ankle.y - offset.y + Mathf.Sqrt(Mathf.Max(0, .846f * .846f - d.x * d.x - d.z * d.z));
        }

        // Analytic two-link IK. Both leg segments are 425 mm in bind pose.
        void Plant(int i, Vector3 target, Quaternion pelvis, float pitch)
        {
            float bend = Mathf.Acos(Mathf.Clamp01(target.magnitude / .85f)) * Mathf.Rad2Deg;
            var thigh = Quaternion.FromToRotation(Vector3.down, target) * Quaternion.Euler(-bend, 0, 0);
            var shin = Quaternion.Euler(2 * bend, 0, 0);
            var foot = Quaternion.Euler(pitch, (i * 2 - 1) * (6 - 3 * motion), 0);
            Bone(Joint.Thigh + i).localRotation = Quaternion.Inverse(pelvis) * thigh;
            Bone(Joint.Knee + i).localRotation = shin;
            Bone(Joint.Foot + i).localRotation = Quaternion.Inverse(thigh * shin) * foot;
        }
    }
}
