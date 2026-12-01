using System.Collections.Generic;
using UnityEngine;

namespace Spread.Presentation
{
    /// <summary>Layer 5: a line per shot, green if it hits and red if it misses.</summary>
    public class ShotsLayerView : MonoBehaviour
    {
        [SerializeField] private Material material;
        [SerializeField] private Color hitColor = new Color(0.18f, 0.82f, 0.48f);
        [SerializeField] private Color missColor = new Color(1f, 0.25f, 0.25f);
        [SerializeField] private float width = 0.03f;
        // Above the cone: both are see-through, and the cone would wash the lines out.
        [SerializeField] private int sortingOrder = 1;
        // Older lines go away so the screen stays readable.
        [SerializeField] private int maxLines = 30;
        // 0 = they stay. Needed when the shooter moves.
        [SerializeField] private float seconds;

        private readonly Queue<GameObject> _lines = new Queue<GameObject>();

        public void Add(Vector3 from, Vector3 to, bool hit)
        {
            LineRenderer line = Lines.Create(material, transform, hit ? hitColor : missColor, width, false);
            Lines.Set(line, from, to);
            line.sortingOrder = sortingOrder;
            if (seconds > 0f) Destroy(line.gameObject, seconds);
            _lines.Enqueue(line.gameObject);
            if (_lines.Count > maxLines) Remove(_lines.Dequeue());
        }

        public void Clear()
        {
            foreach (GameObject line in _lines) Remove(line);
            _lines.Clear();
        }

        // It may be gone already, if its time ran out.
        private static void Remove(GameObject line)
        {
            if (line != null) Destroy(line);
        }
    }
}
