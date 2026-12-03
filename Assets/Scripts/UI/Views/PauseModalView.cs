using UnityEngine;
using UnityEngine.UI;

namespace CARE.UI.Figma
{
    public class PauseModalView : UIViewBase
    {
        [SerializeField] private FigmaUIManager uiManager;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button surrenderButton;

        private void Awake()
        {
            if (resumeButton != null)
                resumeButton.onClick.AddListener(() => uiManager.ClosePause());

            if (surrenderButton != null)
            {
                surrenderButton.onClick.AddListener(() =>
                {
                    Hide();
                    uiManager.OpenLevelSelect();
                });
            }

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        private void OnSettingsClicked()
        {
            // Hubungkan ke panel audio/settings jika sudah tersedia
        }
    }
}
