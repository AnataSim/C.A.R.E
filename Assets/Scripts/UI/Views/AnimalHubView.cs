using UnityEngine;
using UnityEngine.UI;

namespace CARE.UI.Figma
{
    public class AnimalHubView : UIViewBase
    {
        [SerializeField] private FigmaUIManager uiManager;
        [SerializeField] private Button startGameplayButton;
        [SerializeField] private Button[] animalSlotButtons;
        [SerializeField] private AnimalProfileData[] animalProfiles;

        private void Awake()
        {
            if (startGameplayButton != null)
                startGameplayButton.onClick.AddListener(() => uiManager.OpenLevelSelect());

            if (animalSlotButtons == null || animalProfiles == null) return;

            for (int i = 0; i < animalSlotButtons.Length && i < animalProfiles.Length; i++)
            {
                int index = i;
                if (animalSlotButtons[i] != null)
                    animalSlotButtons[i].onClick.AddListener(() => uiManager.OpenAnimalDetail(animalProfiles[index]));
            }
        }
    }
}
