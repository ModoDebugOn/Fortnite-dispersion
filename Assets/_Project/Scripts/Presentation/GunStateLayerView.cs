using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace Spread.Presentation
{
    /// <summary>Layer 7: what the gun knows and the game does not tell you.</summary>
    public class GunStateLayerView : MonoBehaviour
    {
        [SerializeField] private Text opening;
        [SerializeField] private Text firstShot;
        [SerializeField] private RectTransform openingBar;
        [SerializeField] private RectTransform recoveryBar;
        [SerializeField] private Color yesColor = new Color(0.18f, 0.82f, 0.48f);
        [SerializeField] private Color noColor = new Color(1f, 0.35f, 0.3f);

        private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-ES");

        public void Show(float coneDegrees, float maxDegrees, bool exact, float recovery)
        {
            opening.text = "Apertura: " + coneDegrees.ToString("0.0", Spanish) + "°";
            firstShot.text = exact ? "Primer disparo preciso: SÍ" : "Primer disparo preciso: NO";
            firstShot.color = exact ? yesColor : noColor;

            // The bars fill from the left by moving their right anchor.
            Fill(openingBar, maxDegrees > 0f ? coneDegrees / maxDegrees : 0f);
            Fill(recoveryBar, recovery);
        }

        private static void Fill(RectTransform bar, float amount) =>
            bar.anchorMax = new Vector2(Mathf.Clamp01(amount), 1f);
    }
}
