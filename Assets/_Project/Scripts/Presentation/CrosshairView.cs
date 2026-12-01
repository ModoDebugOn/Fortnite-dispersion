using UnityEngine;

namespace Spread.Presentation
{
    /// <summary>
    /// Four lines and a dot. The lines open as much as the cone: a bullet can land anywhere between them.
    /// </summary>
    public class CrosshairView : MonoBehaviour
    {
        [SerializeField] private RectTransform canvas;
        [SerializeField] private RectTransform root;
        [SerializeField] private RectTransform up;
        [SerializeField] private RectTransform down;
        [SerializeField] private RectTransform left;
        [SerializeField] private RectTransform right;
        // So the lines never sit on top of each other.
        [SerializeField] private float minGap = 7f;

        /// <param name="screenPosition">Where it points: (0, 0) bottom left, (1, 1) top right.</param>
        /// <param name="radius">Radius of the cone on screen, in screen heights.</param>
        public void Show(Vector2 screenPosition, float radius)
        {
            root.anchorMin = screenPosition;
            root.anchorMax = screenPosition;
            root.anchoredPosition = Vector2.zero;

            float gap = Mathf.Max(minGap, radius * canvas.rect.height);
            // Each line grows outwards from its inner end.
            up.anchoredPosition = Vector2.up * gap;
            down.anchoredPosition = Vector2.down * gap;
            left.anchoredPosition = Vector2.left * gap;
            right.anchoredPosition = Vector2.right * gap;
        }
    }
}
