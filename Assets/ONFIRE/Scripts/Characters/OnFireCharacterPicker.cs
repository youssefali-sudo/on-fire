using System;
using UnityEngine;

namespace ONFIRE.Characters
{
    /// <summary>Simple UI-facing API for a character and outfit selection screen.</summary>
    public class OnFireCharacterPicker : MonoBehaviour
    {
        [SerializeField] private OnFireLoadout loadout;
        public event Action<OnFireCharacter, OnFireOutfit> SelectionChanged;

        private int characterIndex;
        private int outfitIndex;

        private void Awake()
        {
            if (loadout == null) loadout = GetComponent<OnFireLoadout>();
            if (loadout == null) loadout = gameObject.AddComponent<OnFireLoadout>();
        }

        public void NextCharacter() => SelectCharacterAt(characterIndex + 1);
        public void PreviousCharacter() => SelectCharacterAt(characterIndex - 1);
        public void NextOutfit() => SelectOutfitAt(outfitIndex + 1);
        public void PreviousOutfit() => SelectOutfitAt(outfitIndex - 1);

        public void SelectCharacter(string id)
        {
            for (var i = 0; i < OnFireCharacterCatalog.Characters.Length; i++)
                if (OnFireCharacterCatalog.Characters[i].id == id) { SelectCharacterAt(i); return; }
        }

        public void SelectOutfit(string id)
        {
            for (var i = 0; i < OnFireCharacterCatalog.Outfits.Length; i++)
                if (OnFireCharacterCatalog.Outfits[i].id == id) { SelectOutfitAt(i); return; }
        }

        private void SelectCharacterAt(int index)
        {
            var list = OnFireCharacterCatalog.Characters;
            characterIndex = (index % list.Length + list.Length) % list.Length;
            loadout.SelectCharacter(list[characterIndex].id);
            RaiseChanged();
        }

        private void SelectOutfitAt(int index)
        {
            var list = OnFireCharacterCatalog.Outfits;
            outfitIndex = (index % list.Length + list.Length) % list.Length;
            loadout.SelectOutfit(list[outfitIndex].id);
            RaiseChanged();
        }

        private void RaiseChanged() => SelectionChanged?.Invoke(loadout.Character, loadout.Outfit);
    }
}