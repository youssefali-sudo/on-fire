using UnityEngine;

namespace ONFIRE.Characters
{
    public class OnFireLoadout : MonoBehaviour
    {
        [SerializeField] private string characterId = "ranger";
        [SerializeField] private string outfitId = "field";

        public string CharacterId => characterId;
        public string OutfitId => outfitId;
        public OnFireCharacter Character => OnFireCharacterCatalog.FindCharacter(characterId);
        public OnFireOutfit Outfit => OnFireCharacterCatalog.FindOutfit(outfitId);

        public void SelectCharacter(string id)
        {
            characterId = OnFireCharacterCatalog.FindCharacter(id).id;
            ApplyToChildren();
        }

        public void SelectOutfit(string id)
        {
            outfitId = OnFireCharacterCatalog.FindOutfit(id).id;
            ApplyToChildren();
        }

        private void Start() => ApplyToChildren();

        public void ApplyToChildren()
        {
            var visual = GetComponent<OnFireCharacterVisual>();
            if (visual == null) visual = gameObject.AddComponent<OnFireCharacterVisual>();
            visual.Build(Character, Outfit);
        }
    }
}