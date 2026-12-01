using System.Collections.Generic;
using UnityEngine;

namespace Spread.Presentation
{
    /// <summary>
    /// Moves like another object without being its child, so the marks stuck to a walking character
    /// still belong to their view and hide with it.
    /// </summary>
    internal class StickyAnchor : MonoBehaviour
    {
        private Transform _leader;

        /// <summary>Sticks something to a surface, using one anchor per surface.</summary>
        /// <param name="anchors">The anchors the view already has.</param>
        public static void Stick(Transform piece, Transform surface, Transform view,
            Dictionary<Transform, StickyAnchor> anchors)
        {
            if (!anchors.TryGetValue(surface, out StickyAnchor anchor))
            {
                anchor = new GameObject("Stuck to " + surface.name).AddComponent<StickyAnchor>();
                anchor.transform.SetParent(view, false);
                anchor._leader = surface;
                anchors.Add(surface, anchor);
            }

            // A hidden anchor does not update by itself.
            anchor.Follow();
            piece.SetParent(anchor.transform, true);
        }

        private void Follow() => transform.SetPositionAndRotation(_leader.position, _leader.rotation);

        private void LateUpdate() => Follow();
    }
}
