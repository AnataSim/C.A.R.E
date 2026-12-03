using UnityEngine;

namespace CARE.UI.Figma
{
    [CreateAssetMenu(menuName = "Animul/UI/Animal Profile Data")]
    public class AnimalProfileData : ScriptableObject
    {
        public string animalName;
        public Sprite slotIcon;
        public Sprite detailIllustration;

        [Header("Page 1: Deskripsi")]
        [TextArea(5, 12)]
        public string descriptionText;

        [Header("Page 2: Taksonomi, Habitat, Makanan")]
        [TextArea(2, 4)] public string taxonomyText;
        [TextArea(2, 4)] public string habitatText;
        [TextArea(2, 4)] public string dietText;
    }
}
