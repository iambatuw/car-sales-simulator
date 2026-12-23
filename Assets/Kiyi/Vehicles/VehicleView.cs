using UnityEngine;

namespace Kiyi
{
    /// <summary>Local visual state only. The owner moves the root and supplies its speed.</summary>
    public sealed class VehicleView : MonoBehaviour
    {
        public float Length { get; private set; }
        public float Width { get; private set; }
        public float Height { get; private set; }

        static readonly int Paint = Shader.PropertyToID("_Paint");
        static readonly int Number = Shader.PropertyToID("_PlateDigits");
        static readonly int Condition = Shader.PropertyToID("_Condition");

        readonly Transform[] wheels = new Transform[4];
        MeshRenderer body, distant, lightPool;
        MaterialPropertyBlock properties;
        float radius, angle, steering, dirt, lightHold;
        bool brakeLights, headlamps, reverse;

        internal void Initialise(VehicleBuilder model, MeshRenderer main, MeshRenderer far,
                                 MeshRenderer projected, Transform[] tires, Color paint, int id)
        {
            body = main;
            distant = far;
            lightPool = projected;
            Length = model.shape.length;
            Width = model.shape.width;
            Height = model.shape.height;
            radius = model.shape.radius;
            for (int i = 0; i < wheels.Length; i++) wheels[i] = tires[i];

            int plate = Mathf.Abs(id % 1000);
            properties = new MaterialPropertyBlock();
            properties.SetColor(Paint, paint);
            properties.SetVector(Number, new Vector4(plate / 100, plate / 10 % 10, plate % 10, 0));
            ApplyFinish();
        }

        public void SetDirt(float dirt01)
        {
            float value = Mathf.Clamp01(dirt01);
            if (Mathf.Abs(dirt - value) < .0001f) return;
            dirt = value;
            ApplyFinish();
        }

        void ApplyFinish()
        {
            if (!body) return;
            properties.SetVector(Condition, new Vector4(dirt, brakeLights ? 1 : 0,
                headlamps ? 1 : 0, reverse ? 1 : 0));
            body.SetPropertyBlock(properties);
            distant.SetPropertyBlock(properties);
            if (lightPool.enabled) lightPool.SetPropertyBlock(properties);
        }

        public void Drive(float metersPerSecond, float steer01, bool braking, bool night, float dt)
        {
            if (!body) return;
            bool reversing = metersPerSecond < -.18f;
            if (Mathf.Abs(metersPerSecond) > .1f || braking) lightHold = 2.5f;
            else lightHold = Mathf.Max(0, lightHold - dt);
            bool illuminate = braking || reversing || (night && lightHold > 0);
            if (headlamps != night || brakeLights != braking || reverse != reversing || lightPool.enabled != illuminate)
            {
                lightPool.enabled = illuminate;
                headlamps = night;
                brakeLights = braking;
                reverse = reversing;
                ApplyFinish();
            }

            // The wheel pivot stays on the axle. Apply side orientation after
            // rolling so a shared right-facing tire rotates correctly on both sides.
            float target = Mathf.Clamp(steer01, -1, 1) * 24f;
            float roll = metersPerSecond * Mathf.Max(0, dt) * Mathf.Rad2Deg / radius;
            if (Mathf.Abs(roll) < .0001f && Mathf.Abs(steering - target) < .001f) return;
            steering = Mathf.MoveTowards(steering, target, 154f * Mathf.Max(0, dt));
            angle = Mathf.Repeat(angle + roll, 360f);
            Quaternion spin = Quaternion.AngleAxis(angle, Vector3.right);
            Quaternion front = Quaternion.AngleAxis(steering, Vector3.up) * spin;
            wheels[0].localRotation = front;
            wheels[1].localRotation = front * VehicleArt.Flip;
            wheels[2].localRotation = spin;
            wheels[3].localRotation = spin * VehicleArt.Flip;
        }
    }
}
