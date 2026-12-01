using UnityEngine;
using UnityEngine.Rendering;

namespace Spread.Presentation
{
    /// <summary>Lines for the debug layers.</summary>
    internal static class Lines
    {
        public static LineRenderer Create(Material material, Transform parent, Color color, float width, bool loop)
        {
            var line = new GameObject("Line").AddComponent<LineRenderer>();
            line.transform.SetParent(parent, false);
            line.sharedMaterial = material;
            line.startColor = color;
            line.endColor = color;
            line.widthMultiplier = width;
            line.loop = loop;
            line.useWorldSpace = true;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            return line;
        }

        public static void Set(LineRenderer line, params Vector3[] points)
        {
            line.positionCount = points.Length;
            line.SetPositions(points);
        }
    }
}
