# ON FIRE

<p align="center"><img src="Assets/ONFIRE/Art/ONFIRE_AppIcon.svg" alt="ON FIRE app icon" width="220"></p>

An original, mobile-first third-person battle-royale game prototype built with Unity.

> ON FIRE uses its own identity and planned assets. It does not copy Free Fire's proprietary maps, characters, branding, interface, audio, or game files.

## Game direction
- Android-first 3D third-person experience.
- Offline practice mode as the first playable target.
- Local multiplayer over Wi-Fi / phone hotspot as a later milestone.
- Online matchmaking after local networking is stable.
- Original island, characters, outfits, and visual identity.

## Repository status

The repository now contains:
- Unity 6.0 project baseline, UGUI package dependency, and a first prototype scene set as the build scene.
- Original editable ON FIRE app icon artwork in SVG format.
- Player movement and health foundations.
- Character catalog, outfit selection, and primitive character preview.
- An original procedural tropical island prototype with named locations, roads, hills, vegetation placeholders, and spawn areas.
- Third-person follow-camera component.
- Touch joystick movement component.
- Local match countdown and timed practice-match state.
- Setup and architecture documentation.

**This is still a development prototype, not a finished game.** The Unity project has not yet been imported and compiled in the Unity Editor in this workflow. There is no verified Android APK, final 3D art, complete bot mode, or working LAN/online multiplayer yet.

## Key files
- [Game design](docs/GAME_DESIGN.md)
- [Networking plan](docs/NETWORKING.md)
- [Island map setup](Assets/ONFIRE/Docs/WORLD_BLOCKOUT.md)
- [Playable prototype setup](Assets/ONFIRE/Docs/PLAYABLE_PROTOTYPE_SETUP.md)
- [Character selection setup](Assets/ONFIRE/Docs/CHARACTER_SELECTION_SETUP.md)

## Next release gates
1. Create and pin the Unity project version and package manifest.
2. Add a real test scene and wire player, camera, island, EventSystem, and touch UI.
3. Compile and fix all Unity errors.
4. Complete offline practice systems and bot navigation.
5. Implement and test local Wi-Fi room hosting and synchronization.
6. Optimize the island and build/test Android APKs on physical devices.

Do not treat source files committed to GitHub as proof that a build has passed.
