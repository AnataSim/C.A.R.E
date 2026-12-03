using UnityEngine;
using UnityEngine.UI;

namespace CARE.UI.Figma
{
    public class GameplayHUDView : UIViewBase
    {
        [SerializeField] private FigmaUIManager uiManager;
        [SerializeField] private Image progressFillImage;
        [SerializeField] private Button pauseButton;

        private void Awake()
        {
            if (pauseButton != null)
                pauseButton.onClick.AddListener(() => uiManager.OpenPause());
        }

        public void SetProgress(float normalizedValue)
        {
            if (progressFillImage != null)
                progressFillImage.fillAmount = Mathf.Clamp01(normalizedValue);
        }
    }
}
