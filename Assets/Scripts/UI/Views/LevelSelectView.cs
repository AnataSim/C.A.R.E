using System;
using UnityEngine;
using UnityEngine.UI;

namespace CARE.UI.Figma
{
    public class LevelSelectView : UIViewBase
    {
        [Serializable]
        private struct LevelCardSlot
        {
            public Button selectButton;
            public GameObject lockedOverlay;
        }

        [SerializeField] private FigmaUIManager uiManager;
        [SerializeField] private LevelCardSlot[] levelCards;

        public void SetUnlockedLevelCount(int unlockedCount)
        {
            if (levelCards == null) return;

            for (int i = 0; i < levelCards.Length; i++)
            {
                bool isUnlocked = i < unlockedCount;
                if (levelCards[i].selectButton != null)
                    levelCards[i].selectButton.interactable = isUnlocked;

                if (levelCards[i].lockedOverlay != null)
                    levelCards[i].lockedOverlay.SetActive(!isUnlocked);
            }
        }

        private void Awake()
        {
            if (levelCards != null)
            {
                foreach (LevelCardSlot card in levelCards)
                {
                    if (card.selectButton != null)
                        card.selectButton.onClick.AddListener(() => uiManager.OpenGameplay());
                }
            }
            SetUnlockedLevelCount(1);
        }
    }
}
