using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kiyi
{
    // The scene owns the draw buffers and deletes them when the town unloads.
    internal sealed class DriveEffectsOwner : MonoBehaviour
    {
        readonly List<Mesh> meshes = new List<Mesh>(3);
        internal Material material;

        internal FxBatch Batch(string title, int quads)
        {
            var child = new GameObject(title);
            child.transform.SetParent(transform, false);
            var geometry = new Mesh { name = title };
            geometry.MarkDynamic();
            meshes.Add(geometry);
            child.AddComponent<MeshFilter>().sharedMesh = geometry;
            var renderer = child.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.enabled = false;
            return new FxBatch(geometry, renderer, quads);
        }

        void OnDestroy()
        {
            foreach (Mesh geometry in meshes)
                if (geometry) Destroy(geometry);
            if (material) Destroy(material);
        }
    }

    // All effects are double-sided. UV.xy describes a quad, UV.z selects the
    // procedural surface and UV.w carries the pulse phase or billboard radius.
    internal enum FxSurface
    {
        Solid, Glow, Ribbon, Guide, Flare, Smoke, Bubble, Streak, Skid, Ripple, Glint, Jet
    }

    internal sealed class FxBatch
    {
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        readonly List<Vector3> positions;
        readonly List<Color32> colors;
        readonly List<Vector4> uvs;
        readonly List<int> indices;
        readonly MaterialPropertyBlock parameters;
        int allocated;

        internal FxBatch(Mesh mesh, MeshRenderer renderer, int capacity)
        {
            this.mesh = mesh;
            this.renderer = renderer;
            parameters = new MaterialPropertyBlock();
            positions = new List<Vector3>(4 * capacity);
            colors = new List<Color32>(4 * capacity);
            uvs = new List<Vector4>(4 * capacity);
            indices = new List<int>(6 * capacity);
            Reserve(capacity);
        }

        void Reserve(int capacity)
        {
            for (; allocated < capacity; allocated++)
            {
                int i = allocated * 4;
                indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
                indices.Add(i); indices.Add(i + 2); indices.Add(i + 3);
            }
        }

        internal void Clear()
        {
            positions.Clear();
            colors.Clear();
            uvs.Clear();
        }

        internal void Hide() => renderer.enabled = false;

        internal void Opacity(float amount)
        {
            parameters.SetFloat("_Opacity", amount);
            renderer.SetPropertyBlock(parameters);
        }

        internal void Submit()
        {
            if (positions.Count == 0)
            {
                if (renderer.enabled) Hide();
                return;
            }
            int quads = positions.Count / 4;
            Reserve(quads);
            mesh.Clear();
            mesh.SetVertices(positions);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(indices, 0, quads * 6, 0);
            var bounds = mesh.bounds;
            bounds.Expand(3f);
            mesh.bounds = bounds;
            renderer.enabled = true;
        }

        internal void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int tint,
                           float opacity, FxSurface surface = FxSurface.Solid, float phase = 0,
                           float endAlpha = -1)
        {
            Color32 tone = new Color32((byte)(tint >> 16), (byte)(tint >> 8), (byte)tint,
                                       (byte)Mathf.RoundToInt(255 * Mathf.Clamp01(opacity)));
            positions.Add(a); positions.Add(b); positions.Add(c); positions.Add(d);
            colors.Add(tone); colors.Add(tone);
            if (endAlpha >= 0) tone.a = (byte)Mathf.RoundToInt(255 * Mathf.Clamp01(endAlpha));
            colors.Add(tone); colors.Add(tone);
            uvs.Add(new Vector4(-1, -1, (float)surface, phase));
            uvs.Add(new Vector4(1, -1, (float)surface, phase));
            uvs.Add(new Vector4(1, 1, (float)surface, phase));
            uvs.Add(new Vector4(-1, 1, (float)surface, phase));
        }

        internal void Patch(Vector3 centre, Vector3 across, Vector3 along, int tint, float opacity,
                            FxSurface surface = FxSurface.Solid, float phase = 0)
        {
            Quad(centre - across - along, centre + across - along, centre + across + along,
                 centre - across + along, tint, opacity, surface, phase);
        }

        internal void Billboard(Vector3 centre, float size, int tint, float alpha, FxSurface surface) =>
            Quad(centre, centre, centre, centre, tint, alpha, surface, size);
    }
}
