using UnityEngine;

namespace Kiyi
{
    /// <summary>Creates a dressed, rigged adult. The caller owns position, facing and locomotion.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class CitizenArt
    {
        static Material cloth;
        static int users;

        public static CitizenView Create(Transform parent, int seed, bool female)
        {
            var style = new CitizenStyle(seed, female);
            var root = new GameObject("Kıyıkent • " + seed);
            root.transform.SetParent(parent, false);
            var body = new GameObject("Figure").transform;
            body.SetParent(root.transform, false);
            body.localScale = Vector3.one * style.scale;

            var bones = new Transform[(int)Joint.Count];
            var bind = new Matrix4x4[bones.Length];
            void JointAt(Joint index, Joint up, float x, float y, float z = 0)
            {
                var bone = new GameObject(index.ToString()).transform;
                var point = new Vector3(x, y, z) * .001f;
                bone.SetParent(up == Joint.Count ? body : bones[(int)up], false);
                bone.localPosition = up == Joint.Count ? point : point + (Vector3)bind[(int)up].GetColumn(3);
                bones[(int)index] = bone;
                bind[(int)index] = Matrix4x4.Translate(-point);
            }

            JointAt(Joint.Hips, Joint.Count, 0, 940);
            JointAt(Joint.Spine, Joint.Hips, 0, 1000);
            JointAt(Joint.Head, Joint.Spine, 0, 1485, 12);
            JointAt(Joint.Eyes, Joint.Head, 0, 1610, 117);
            JointAt(Joint.Brows, Joint.Head, 0, 1640, 117);
            JointAt(Joint.Lip, Joint.Head, 0, 1542, 122);
            JointAt(Joint.Hair, Joint.Head, 0, 1610, -78);

            for (int i = 0; i < 2; i++)
            {
                int side = i * 2 - 1;
                float x = style.shoulder * side;
                JointAt(Joint.UpperArm + i, Joint.Spine, x, 1370);
                JointAt(Joint.Elbow + i, Joint.UpperArm + i, x, 1064);
                JointAt(Joint.Wrist + i, Joint.Elbow + i, x, 815);
                x = style.hip * side;
                JointAt(Joint.Thigh + i, Joint.Hips, x, 940);
                JointAt(Joint.Knee + i, Joint.Thigh + i, x, 515);
                JointAt(Joint.Foot + i, Joint.Knee + i, x, 90);
            }

            var skin = body.gameObject.AddComponent<SkinnedMeshRenderer>();
            var mesh = CitizenModel.Make(style);
            mesh.bindposes = bind;
            skin.bones = bones;
            skin.rootBone = body;
            skin.sharedMesh = mesh;
            skin.quality = SkinQuality.Bone2;
            skin.localBounds = new Bounds(new Vector3(0, .94f, .04f), new Vector3(1.5f, 2.1f, 1.6f));

            if (!cloth)
            {
                cloth = new Material(Resources.Load<Shader>("KiyiColor")) { name = "Kıyı • Pamuk" };
                cloth.SetFloat("_Smoothness", .20f);
                cloth.SetFloat("_Metallic", 0f);
            }
            skin.sharedMaterial = cloth;
            users++;
            var citizen = root.AddComponent<CitizenView>();
            citizen.Initialize(mesh, bones, style);
            return citizen;
        }

        internal static void Release(Mesh mesh)
        {
            Object.Destroy(mesh);
            if (--users == 0)
            {
                Object.Destroy(cloth);
                cloth = null;
            }
        }
    }

    // Paired joints are indexed left, right throughout the animator and garment patterns.
    internal enum Joint
    {
        Hips, Spine, Head, Eyes, Brows, Lip, Hair,
        UpperArm, UpperArmR, Elbow, ElbowR, Wrist, WristR,
        Thigh, ThighR, Knee, KneeR, Foot, FootR, Count
    }
}
