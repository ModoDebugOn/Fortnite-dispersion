using System.Collections.Generic;
using UnityEngine;

namespace Spread.Presentation
{
    /// <summary>The marks the bullets leave. They stay until cleared.</summary>
    public class ImpactMarksView : MonoBehaviour
    {
        [SerializeField] private Material markMaterial;
        [SerializeField] private float size = 0.09f;
        [SerializeField] private float thickness = 0.02f;

        private readonly List<GameObject> _marks = new List<GameObject>();
        private readonly Dictionary<Transform, StickyAnchor> _anchors = new Dictionary<Transform, StickyAnchor>();

        /// <param name="normal">Direction out of the surface that was hit.</param>
        /// <param name="character">Who was hit, so the mark moves along. Null for the scenery.</param>
        public void Add(Vector3 point, Vector3 normal, Transform character)
        {
            GameObject mark = Shapes.Create(PrimitiveType.Sphere, markMaterial, transform);
            mark.transform.position = point;
            mark.transform.rotation = Quaternion.LookRotation(normal);
            mark.transform.localScale = new Vector3(size, size, thickness);
            if (character != null) StickyAnchor.Stick(mark.transform, character, transform, _anchors);
            _marks.Add(mark);
        }

        public void Clear()
        {
            foreach (GameObject mark in _marks) Destroy(mark);
            _marks.Clear();
        }
    }
}
