using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CARE.UI.Figma
{
    public class AnimalDetailModalView : UIViewBase
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Image illustrationImage;

        [Header("Page 1: Description")]
        [SerializeField] private GameObject page1Container;
        [SerializeField] private TMP_Text descriptionText;

        [Header("Page 2: Taxonomy / Habitat / Diet")]
        [SerializeField] private GameObject page2Container;
        [SerializeField] private TMP_Text taxonomyText;
        [SerializeField] private TMP_Text habitatText;
        [SerializeField] private TMP_Text dietText;

        [Header("Controls")]
        [SerializeField] private Button togglePageButton;
        [SerializeField] private Button closeButton;

        private bool _showingPage1 = true;

        private void Awake()
        {
            if (togglePageButton != null)
                togglePageButton.onClick.AddListener(TogglePage);

            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);
        }

        public void Open(AnimalProfileData data)
        {
            if (data == null) return;

            if (titleText != null) titleText.text = data.animalName;
            if (illustrationImage != null) illustrationImage.sprite = data.detailIllustration;
            if (descriptionText != null) descriptionText.text = data.descriptionText;
            if (taxonomyText != null) taxonomyText.text = data.taxonomyText;
            if (habitatText != null) habitatText.text = data.habitatText;
            if (dietText != null) dietText.text = data.dietText;

            _showingPage1 = true;
            RefreshPages();
            Show();
        }

        private void TogglePage()
        {
            _showingPage1 = !_showingPage1;
            RefreshPages();
        }

        private void RefreshPages()
        {
            if (page1Container != null) page1Container.SetActive(_showingPage1);
            if (page2Container != null) page2Container.SetActive(!_showingPage1);
        }
    }
}
