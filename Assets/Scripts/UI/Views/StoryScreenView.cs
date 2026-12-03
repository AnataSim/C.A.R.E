using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CARE.UI.Figma
{
    public class StoryScreenView : UIViewBase
    {
        [SerializeField] private FigmaUIManager uiManager;
        [SerializeField] private List<StorySlideData> slides = new();

        [Header("Visual Layers")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image portraitImage;

        [Header("Dialog Containers (sesuai Figma)")]
        [SerializeField] private GameObject bottomFullBox;
        [SerializeField] private TMP_Text bottomFullText;
        [SerializeField] private GameObject topFullBox;
        [SerializeField] private TMP_Text topFullText;
        [SerializeField] private GameObject bottomCharBox;
        [SerializeField] private TMP_Text bottomCharText;
        [SerializeField] private GameObject topCharBox;
        [SerializeField] private TMP_Text topCharText;
        [SerializeField] private GameObject centerTransitionBox;
        [SerializeField] private TMP_Text centerTransitionText;

        [Header("Navigation")]
        [SerializeField] private Button nextSlideButton;
        [SerializeField] private Button skipButton;

        private int _currentIndex;

        private void Awake()
        {
            if (nextSlideButton != null)
                nextSlideButton.onClick.AddListener(AdvanceSlide);

            if (skipButton != null)
                skipButton.onClick.AddListener(() => uiManager.OpenAnimalHub());
        }

        public override void Show()
        {
            base.Show();
            _currentIndex = 0;
            RenderSlide();
        }

        private void AdvanceSlide()
        {
            _currentIndex++;
            if (_currentIndex >= slides.Count)
            {
                uiManager.OpenAnimalHub();
                return;
            }
            RenderSlide();
        }

        private void RenderSlide()
        {
            if (slides == null || slides.Count == 0) return;

            StorySlideData slide = slides[_currentIndex];
            if (backgroundImage != null && slide.backgroundIllustration != null)
                backgroundImage.sprite = slide.backgroundIllustration;

            if (portraitImage != null)
            {
                portraitImage.gameObject.SetActive(slide.characterPortrait != null);
                if (slide.characterPortrait != null)
                    portraitImage.sprite = slide.characterPortrait;
            }

            if (bottomFullBox != null) bottomFullBox.SetActive(slide.layoutMode == StoryDialogLayout.BottomFull);
            if (topFullBox != null) topFullBox.SetActive(slide.layoutMode == StoryDialogLayout.TopFull);
            if (bottomCharBox != null) bottomCharBox.SetActive(slide.layoutMode == StoryDialogLayout.BottomCharacter);
            if (topCharBox != null) topCharBox.SetActive(slide.layoutMode == StoryDialogLayout.TopCharacter);
            if (centerTransitionBox != null) centerTransitionBox.SetActive(slide.layoutMode == StoryDialogLayout.CenterTransition);

            TMP_Text activeText = slide.layoutMode switch
            {
                StoryDialogLayout.BottomFull => bottomFullText,
                StoryDialogLayout.TopFull => topFullText,
                StoryDialogLayout.BottomCharacter => bottomCharText,
                StoryDialogLayout.TopCharacter => topCharText,
                _ => centerTransitionText
            };

            if (activeText != null)
                activeText.text = slide.narrativeText;

            if (skipButton != null)
                skipButton.gameObject.SetActive(slide.showSkipButton);
        }
    }
}
