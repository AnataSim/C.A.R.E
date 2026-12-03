using UnityEngine;

namespace CARE.UI.Figma
{
    public class FigmaUIManager : MonoBehaviour
    {
        [Header("Screens")]
        [SerializeField] private TitleScreenView titleScreen;
        [SerializeField] private StoryScreenView storyScreen;
        [SerializeField] private AnimalHubView animalHubScreen;
        [SerializeField] private LevelSelectView levelSelectScreen;
        [SerializeField] private GameplayHUDView gameplayHUD;

        [Header("Modals")]
        [SerializeField] private AnimalDetailModalView animalDetailModal;
        [SerializeField] private PauseModalView pauseModal;

        private UIViewBase _activeScreen;

        private void Start()
        {
            HideAll();
            if (titleScreen != null)
                ShowScreen(titleScreen);
        }

        private void HideAll()
        {
            if (titleScreen != null) titleScreen.Hide();
            if (storyScreen != null) storyScreen.Hide();
            if (animalHubScreen != null) animalHubScreen.Hide();
            if (levelSelectScreen != null) levelSelectScreen.Hide();
            if (gameplayHUD != null) gameplayHUD.Hide();
            if (animalDetailModal != null) animalDetailModal.Hide();
            if (pauseModal != null) pauseModal.Hide();
        }

        public void ShowScreen(UIViewBase target)
        {
            if (target == null) return;

            if (_activeScreen != null)
                _activeScreen.Hide();

            _activeScreen = target;
            _activeScreen.Show();
        }

        public void OpenTitle() => ShowScreen(titleScreen);
        public void OpenStory() => ShowScreen(storyScreen);
        public void OpenAnimalHub() => ShowScreen(animalHubScreen);
        public void OpenLevelSelect() => ShowScreen(levelSelectScreen);
        public void OpenGameplay() => ShowScreen(gameplayHUD);

        public void OpenAnimalDetail(AnimalProfileData data)
        {
            if (animalDetailModal != null && data != null)
                animalDetailModal.Open(data);
        }

        public void OpenPause()
        {
            if (pauseModal != null)
                pauseModal.Show();
        }

        public void ClosePause()
        {
            if (pauseModal != null)
                pauseModal.Hide();
        }
    }
}
