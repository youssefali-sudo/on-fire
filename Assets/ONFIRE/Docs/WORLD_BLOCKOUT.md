# ON FIRE: ISLAND — World Prototype

This is an original tropical battle-royale island concept. It is not a copy of a Free Fire map or its protected assets.

## Current generated layout
- **Palm Town:** central compact town with multiple low-rise buildings.
- **Harbor:** warehouses, container props, and a pier on the western coast.
- **Military Base:** walled compound with watch posts in the southeast.
- **Airstrip:** runway markings and a hangar in the southern area.
- **Research Station:** elevated compound near the eastern hills.
- **Fisherman Village:** smaller coastal settlement.
- **Radar landmark:** tower and dish on the northern ridge.
- **Island terrain:** procedural mesh with several raised hill zones, surrounded by a simple ocean surface.
- **Roads and spawn zones:** prototype route segments and four squad spawn markers.

## Unity setup
1. Add an empty GameObject named `World` to a test scene.
2. Attach `OnFireWorldBlockout` from namespace `OnFire.World`.
3. Press Play, or use the component context menu **Generate ON FIRE Island**.
4. Optionally assign materials for terrain, water, roads, buildings, foliage, and details.

## Important prototype limitations
The current pass uses generated terrain and Unity primitives. It is a playable-layout foundation, not production-ready art. Terrain texture blending, detailed coast/beaches, authored buildings, interior spaces, foliage meshes, lighting, navigation, loot, safe-zone logic, and optimization remain to be implemented and tested in Unity. The roads are blockout geometry and may need height fitting against the terrain mesh.

No Unity compilation or Android build has been performed by this repository update.
