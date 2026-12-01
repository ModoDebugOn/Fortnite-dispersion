using UnityEngine;
using UnityEngine.UI;

namespace Spread.Presentation
{
    /// <summary>How many shots have hit, and whether the recoil is being corrected.</summary>
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private Text score;
        [SerializeField] private Text correcting;

        public void Show(int hits, int shots) => score.text = $"Aciertos {hits}/{shots}";

        public void ShowCorrecting(bool on) => correcting.text = on ? "Retroceso corregido" : "";
    }
}
