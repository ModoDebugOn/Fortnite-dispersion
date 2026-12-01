using UnityEngine;
using UnityEngine.UI;

namespace Spread.Presentation
{
    /// <summary>The texts on screen.</summary>
    public class HudView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text title;
        [SerializeField] private Text detail;

        public void Show(string titleText, string detailText)
        {
            title.text = titleText;
            detail.text = detailText;
        }

        public void ToggleVisible() => root.SetActive(!root.activeSelf);
    }
}
