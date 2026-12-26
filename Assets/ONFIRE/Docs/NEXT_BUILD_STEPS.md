# ON FIRE — Prototype Roadmap

## Current foundation
- Player motor and health components.
- Match-state foundation.
- Character catalog, loadout, primitive character preview, and selection UI.
- Procedural greybox world generator with roads, districts, cover, and spawn markers.

## Next implementation gates
1. Create a real Unity project with a pinned editor version and required packages.
2. Add a test scene and wire the player, camera, character controller, and mobile input.
3. Add safe, non-networked bot navigation and match loop.
4. Add local-network room discovery and synchronization.
5. Profile on target Android devices before adding high-detail assets.

## Quality gates
- Compile all scripts in the selected Unity version.
- Verify UI EventSystem and input handling on touch devices.
- Test collisions, spawn placement, and player movement in the generated world.
- Keep final art and audio original or properly licensed.

A GitHub commit containing scripts and docs is not proof that the Unity project has compiled or that an Android build is ready.
