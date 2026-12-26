# Character Selection Screen Setup

1. Add an empty GameObject named `ONFIRE_CharacterSelection` to a Unity scene.
2. Add `OnFireLoadout` and `OnFireCharacterSelectionUI`.
3. Add a visible player preview object with `OnFireCharacterVisual` or `OnFireLoadout`; assign its loadout as needed.
4. Press Play. The runtime UI creates a lower-screen panel with character and outfit navigation.
5. Add `OnFireCharacterPreview` to a scene object and assign the preview model transform to rotate it.

The UI currently uses Unity's built-in legacy UI Text for a dependency-light prototype. Replace it with TMP, custom Arabic fonts, animated cards, rarity frames, and touch-optimized art in the polished release.

This is prototype code and has not been compiled in Unity in this environment.