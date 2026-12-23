using UnityEngine;

namespace Kiyi
{
    // Directions increase clockwise from north. Distances, including the bends,
    // are arc length so a driver doesn't speed up or cut the pavement on a turn.
    internal static class StreetRoute
    {
        internal const float Shoulder = 2.64f;
        internal const float Entry = 8.36f;
        internal const float Gap = 60 - Entry * 2;
        const float WalkStraight = 20.21f;
        static readonly Vector3[] Axes = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };

        internal static Vector3 Axis(int i) => Axes[i & 3];
        internal static Vector3 Right(Vector3 v) => new Vector3(v.z, 0, -v.x);
        internal static bool OnMap(Vector3 p) => Mathf.Abs(p.x) <= 210 && Mathf.Abs(p.z) <= 210;
        internal static int Index(Vector3 junction) =>
            Mathf.RoundToInt((junction.x + 210) / 60) + 8 * Mathf.RoundToInt((junction.z + 210) / 60);

        internal static float Length(int turn) => turn == 0 ? 2 * Entry : (Entry - turn * Shoulder) * Mathf.PI * .5f;

        // The signed coordinate starts negative on the approach and is zero at the entry tangent.
        internal static Vector3 Road(Vector3 node, int incoming, int turn, float distance, out Vector3 heading)
        {
            var f = Axis(incoming);
            var r = Axis(incoming + 1);
            float length = Length(turn);
            if (distance <= 0 || turn == 0)
            {
                heading = f;
                return node + r * Shoulder + f * (distance - Entry);
            }
            if (distance >= length)
            {
                heading = Axis(incoming + turn);
                return node + Right(heading) * Shoulder + heading * (Entry + distance - length);
            }
            float radius = Entry - turn * Shoulder;
            float theta = distance / radius;
            heading = f * Mathf.Cos(theta) + r * (turn * Mathf.Sin(theta));
            var pivot = node + (r * turn - f) * Entry;
            return pivot - Right(heading) * (turn * radius);
        }

        // Walkers keep to the outside of the planters and clear the kerb at the corners.
        internal static Vector3 Footpath(Vector3 centre, int direction, float distance, out Vector3 heading)
        {
            float half = direction > 0 ? 23.27f : 22.43f;
            float radius = half - WalkStraight;
            float leg = 2 * WalkStraight + radius * Mathf.PI * .5f;
            float loop = Mathf.Repeat(distance, 4 * leg);
            int side = Mathf.FloorToInt(loop / leg);
            var f = Axis(1 - side);
            var r = Right(f);
            float along = loop - side * leg;
            centre.y = .026f;
            if (along <= 2 * WalkStraight)
            {
                heading = f * direction;
                return centre + f * (along - WalkStraight) + r * half;
            }
            float theta = (along - 2 * WalkStraight) / radius;
            float cos = Mathf.Cos(theta), sin = Mathf.Sin(theta);
            heading = (f * cos - r * sin) * direction;
            return centre + (f + r) * WalkStraight + (f * sin + r * cos) * radius;
        }
    }
}
