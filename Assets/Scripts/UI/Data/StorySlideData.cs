using UnityEngine;

namespace CARE.UI.Figma
{
    public enum StoryDialogLayout
    {
        BottomFull,      // Frame 51:1421 - 57:36 (2052x387 di bawah)
        TopFull,         // Frame 58:679 - 58:1337 (2052x387 di atas)
        BottomCharacter, // Frame 58:2254, 58:2387 (1500.5x387, x=662)
        TopCharacter,    // Frame 58:3078 (1500.5x387, x=662, y=88)
        CenterTransition // Frame 58:3583 - 58:3893 (teks tengah)
    }

    [CreateAssetMenu(menuName = "Animul/UI/Story Slide Data")]
    public class StorySlideData : ScriptableObject
    {
        [TextArea(3, 6)]
        public string narrativeText;
        public StoryDialogLayout layoutMode;
        public Sprite backgroundIllustration;
        public Sprite characterPortrait;
        public bool showSkipButton = true;
    }
}
