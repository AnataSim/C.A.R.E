using UnityEngine;
using UnityEngine.UI;

namespace CARE.UI.Figma
{
    public class TitleScreenView : UIViewBase
    {
        [SerializeField] private FigmaUIManager uiManager;
        [SerializeField] private Button startButton;

        private void Awake()
        {
            if (startButton != null)
                startButton.onClick.AddListener(() => uiManager.OpenStory());
        }
    }
}
