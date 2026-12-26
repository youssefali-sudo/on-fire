# ON FIRE

A mobile-first, third-person multiplayer battle royale prototype built with Unity.

> Original project identity and assets. ON FIRE is inspired by the broad battle-royale genre; it does not use Free Fire branding, maps, characters, UI, audio, or other proprietary assets.

## Project goals

- Android-first 3D third-person gameplay.
- Offline practice against bots.
- Local multiplayer over the same Wi-Fi network or a phone hotspot, with no internet requirement.
- Online multiplayer as a later milestone.
- Performance-conscious visuals for a range of Android devices.

## Current status

This repository contains the initial project architecture and gameplay foundations. It is **not yet a finished game or installable APK**. The Unity Editor and Android Build Support are required to import, test, and build the Unity project.

## Getting started

1. Install a supported Unity 6 LTS release (or the exact version selected in a future project settings commit).
2. Add Android Build Support, Android SDK & NDK Tools, and OpenJDK through Unity Hub.
3. Open the repository root in Unity Hub.
4. Open the scene under `Assets/ONFIRE/Scenes` once the first playable scene is added.

## Planned milestones

1. Playable third-person movement and camera.
2. Small greybox test arena and touch controls.
3. Basic match loop, health, and safe-zone prototype.
4. Local Wi-Fi / hotspot rooms and synchronized gameplay.
5. Bots, content, optimization, and Android builds.
6. Online matchmaking and account progression.

See [docs/GAME_DESIGN.md](docs/GAME_DESIGN.md) and [docs/NETWORKING.md](docs/NETWORKING.md).
