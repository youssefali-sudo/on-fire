# ON FIRE — World Blockout

The first world pass is a **greybox prototype**, not final art.

## Included
- A square island floor and two crossing roads.
- Four named test districts: Harbor, Industrial, Outpost, and Research.
- Simple block buildings with colliders, concrete cover, spawn markers, and a perimeter boundary.
- Optional material slots so the scene can be styled without changing code.

## Unity setup
1. Create a scene and add an empty GameObject named `World`.
2. Add `OnFireWorldBlockout` from `OnFire.World`.
3. Leave **Generate On Awake** enabled, or use the component context menu **Generate ON FIRE Blockout**.
4. Optionally assign materials to Ground, Road, Building, and Accent.
5. Press Play to generate the prototype geometry.

The generated cubes and cylinders use Unity primitive colliders. They are intentionally simple placeholders. Replace them later with original modular environment meshes, terrain, foliage, lighting, and optimized collision meshes.

## Prototype notes
- The world is approximately 180 × 180 Unity units by default.
- The two roads cross through the center.
- District building placement is randomized from a seed for repeatable test layouts.
- This script does not create networking, loot, weapons, bots, or a finished battle-royale map.
