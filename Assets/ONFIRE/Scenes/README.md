# First playable greybox

1. Open this repository as a Unity project using a current Unity 6 LTS editor.
2. Create a new scene named `Assets/ONFIRE/Scenes/ONFIRE_Greybox.unity`.
3. Create an empty GameObject named `ONFIRE_Bootstrap`.
4. Add the `OnFireGreyboxBootstrap` component from Scripts/Bootstrap.
5. Press Play. The bootstrap creates a temporary arena, capsule player, directional light and orbit camera at runtime.

The first pass intentionally uses Unity primitives. It is a movement/camera test area, not final art and not a complete battle-royale match.

## Input test

For an editor smoke test, select the player and use the component public methods from a temporary input adapter or Unity UI. The mobile bridge exposes:
- `SetMove(Vector2)`
- `SetSprint(bool)`
- `Jump()`
- `Look(Vector2)`

No weapon, damage, or combat loop is included in this greybox milestone.