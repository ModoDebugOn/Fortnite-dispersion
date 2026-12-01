using System.Collections.Generic;
using UnityEngine;

namespace Spread.Presentation
{
    /// <summary>Layer 6: every impact, big and colored, and the widest circle they can fill.</summary>
    public class CloudLayerView : MonoBehaviour
    {
        [SerializeField] private Material hitMaterial;
        [SerializeField] private Material missMaterial;
        [SerializeField] private Material lineMaterial;
        [SerializeField] private Color limitColor = Color.white;
        [SerializeField] private float limitWidth = 0.025f;
        [SerializeField] private float size = 0.13f;
        [SerializeField] private float thickness = 0.02f;

        private readonly List<GameObject> _dots = new List<GameObject>();
        private readonly Dictionary<Transform, StickyAnchor> _anchors = new Dictionary<Transform, StickyAnchor>();
        private LineRenderer _limit;

        /// <param name="normal">Direction out of the surface that was hit.</param>
        /// <param name="character">Who was hit, so the dot moves along. Null if it missed everybody.</param>
        public void Add(Vector3 point, Vector3 normal, Transform character)
        {
            bool hit = character != null;
            GameObject dot = Shapes.Create(PrimitiveType.Sphere, hit ? hitMaterial : missMaterial, transform);
            // A bit out, to cover the plain mark underneath.
            dot.transform.position = point + normal * thickness;
            dot.transform.rotation = Quaternion.LookRotation(normal);
            dot.transform.localScale = new Vector3(size, size, thickness);
            if (hit) StickyAnchor.Stick(dot.transform, character, transform, _anchors);
            _dots.Add(dot);
        }

        public void ShowLimit(Vector3[] rim)
        {
            if (_limit == null) _limit = Lines.Create(lineMaterial, transform, limitColor, limitWidth, true);
            Lines.Set(_limit, rim);
        }

        public void Clear()
        {
            foreach (GameObject dot in _dots) Destroy(dot);
            _dots.Clear();
        }
    }
}
