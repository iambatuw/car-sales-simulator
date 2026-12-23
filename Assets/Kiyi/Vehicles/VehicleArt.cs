using UnityEngine;
using UnityEngine.Rendering;

namespace Kiyi
{
    /// <summary>
    /// Builds each body and tire once per (model, upgrade) pair. Paint,
    /// registration, dirt and lamps vary per instance without copying a mesh.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class VehicleArt
    {
        internal static readonly Quaternion Flip = new Quaternion(0, 1, 0, 0);
        static readonly Kit[,] kits = new Kit[VehicleProfile.All.Length, 4];
        static Material finish, shade;
        static Mesh footprint, roadLight;

        sealed class Kit
        {
            internal readonly Mesh body, wheel, distant;
            internal Kit(VehicleBuilder source)
            {
                string suffix = $" {source.model + 1}.{source.tune}";
                body = source.Body().Bake("KIYI · Kaporta" + suffix);
                wheel = source.Wheel().Bake("KIYI · Jant" + suffix);
                var reduced = new VehicleBuilder(source.model, source.tune, true);
                distant = reduced.Body().Bake("KIYI · Uzak" + suffix);
            }
        }

        public static VehicleView Create(Transform parent, int model, Color paint, int tune, int id)
        {
            model = Mathf.Clamp(model, 0, VehicleProfile.All.Length - 1);
            tune = Mathf.Clamp(tune, 0, 3);
            var builder = new VehicleBuilder(model, tune, false);
            var kit = kits[model, tune];
            if (kit == null || !kit.body || !kit.wheel || !kit.distant)
                kits[model, tune] = kit = new Kit(builder);

            if (!finish)
            {
                finish = new Material(Resources.Load<Shader>("KiyiAuto")) { name = "KIYI · Oto cila" };
                finish.SetTexture("_PlateType", LicenceType());
            }
            if (!shade)
                shade = new Material(Resources.Load<Shader>("KiyiContact")) { name = "KIYI · Temas gölgesi" };
            if (!footprint)
            {
                var quad = new CoachMesh(4);
                quad.Quad(CoachPalette.Soot, Vector3.up, new Vector3(-1, 0, -1), new Vector3(1, 0, -1),
                          new Vector3(1, 0, 1), new Vector3(-1, 0, 1));
                footprint = quad.Bake("KIYI · Taban");
            }
            if (!roadLight)
            {
                // Two projected light pools on the road. These are visible only
                // while driving or braking and need no extra real-time lights.
                var wash = new CoachMesh(8);
                wash.Quad(CoachPalette.Ice, Vector3.up, new Vector3(-1.08f, 0, .934f), new Vector3(1.08f, 0, .934f),
                          new Vector3(3.47f, 0, 4.51f), new Vector3(-3.47f, 0, 4.51f));
                wash.Quad(CoachPalette.Stop, Vector3.up, new Vector3(-1.09f, 0, -.917f), new Vector3(1.09f, 0, -.917f),
                          new Vector3(1.64f, 0, -1.692f), new Vector3(-1.64f, 0, -1.692f));
                roadLight = wash.Bake("KIYI · Far izi");
            }

            var root = new GameObject($"35 KY {Mathf.Abs(id % 1000):000}");
            root.transform.SetParent(parent, false);
            var view = root.AddComponent<VehicleView>();
            MeshRenderer Piece(string title, Mesh geometry, Material material)
            {
                var part = new GameObject(title);
                part.transform.SetParent(root.transform, false);
                part.AddComponent<MeshFilter>().sharedMesh = geometry;
                var renderer = part.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                return renderer;
            }

            var body = Piece("Gövde", kit.body, finish);
            var distant = Piece("Uzak", kit.distant, finish);
            var shadow = Piece("Temas", footprint, shade);
            shadow.transform.localPosition = new Vector3(0, .014f, 0);
            shadow.transform.localScale = new Vector3(builder.shape.width * .676f, 1, builder.shape.length * .59f);
            shadow.shadowCastingMode = ShadowCastingMode.Off;
            shadow.receiveShadows = false;
            var lightPool = Piece("Far izi", roadLight, shade);
            lightPool.transform.localPosition = new Vector3(0, .022f, 0);
            lightPool.transform.localScale = new Vector3(builder.shape.width * .5f, 1, builder.shape.length * .5f);
            lightPool.shadowCastingMode = ShadowCastingMode.Off;
            lightPool.receiveShadows = false;
            lightPool.enabled = false;

            var wheels = new Transform[4];
            var near = new Renderer[7];
            near[0] = body;
            near[1] = shadow;
            near[6] = lightPool;
            for (int i = 0; i < 4; i++)
            {
                var wheel = Piece(i < 2 ? "Ön teker" : "Arka teker", kit.wheel, finish);
                near[i + 2] = wheel;
                wheels[i] = wheel.transform;
                bool left = (i & 1) != 0;
                wheels[i].localPosition = builder.WheelCentre(i < 2, left ? -1 : 1);
                if (left) wheels[i].localRotation = Flip;
            }
            var group = root.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(.179f, near), new LOD(.017f, new Renderer[] { distant }) });
            group.localReferencePoint = Vector3.up * (builder.shape.height * .5f);
            group.size = builder.shape.length;
            view.Initialise(builder, body, distant, lightPool, wheels, paint, id);
            return view;
        }

        // One tiny atlas contains the original plate lettering, shared by all
        // front and rear plates. Characters are encoded as seven 5-bit scanlines.
        static Texture2D LicenceType()
        {
            byte[,] rows =
            {
                {14,17,17,17,17,17,14}, {4,12,4,4,4,4,14}, {14,17,1,2,4,8,31}, {30,1,1,14,1,1,30},
                {2,6,10,18,31,2,2}, {31,16,16,30,1,1,30}, {14,16,16,30,17,17,14}, {31,1,2,4,8,8,8},
                {14,17,17,14,17,17,14}, {14,17,17,15,1,1,14}, {17,18,20,24,20,18,17}, {17,17,10,4,4,4,4},
                {31,4,4,4,4,4,4}, {30,17,17,30,20,18,17}
            };
            const int width = 16 * 16, height = 32;
            var colors = new Color32[width * height];
            for (int glyph = 0; glyph < rows.GetLength(0); glyph++)
            for (int y = 0; y < 7; y++)
            for (int x = 0; x < 5; x++)
            {
                if ((rows[glyph, y] & (1 << (4 - x))) == 0) continue;
                int start = glyph * 16 + x * 2 + 3 + (2 + (6 - y) * 4) * width;
                for (int line = 0; line < 4; line++)
                for (int j = 0; j < 3; j++)
                    colors[start + line * width + j] = new Color32(255, 255, 255, 255);
            }
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, true, true)
            {
                name = "KIYI · Plaka yazısı", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(colors);
            texture.Apply(true, true);
            return texture;
        }
    }
}
