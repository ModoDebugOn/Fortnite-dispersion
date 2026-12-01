using UnityEngine;
using UnityEngine.Rendering;

namespace Spread.Presentation
{
    /// <summary>Simple pieces for the effects.</summary>
    internal static class Shapes
    {
        public static GameObject Create(PrimitiveType type, Material material, Transform parent)
        {
            GameObject piece = GameObject.CreatePrimitive(type);
            // Effects must not stop bullets.
            Collider solid = piece.GetComponent<Collider>();
            solid.enabled = false;
            Object.Destroy(solid);

            piece.transform.SetParent(parent);
            Renderer look = piece.GetComponent<Renderer>();
            look.sharedMaterial = material;
            look.shadowCastingMode = ShadowCastingMode.Off;
            return piece;
        }
    }
}
