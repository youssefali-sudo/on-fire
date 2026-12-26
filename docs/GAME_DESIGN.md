# ON FIRE — Game Design Brief

## Product direction

ON FIRE is an original Android-first 3D battle-royale game. The target experience is a readable, responsive third-person action game with short matches and reliable local multiplayer. Visual quality should be pushed carefully without sacrificing stable frame rate or device compatibility.

## Game modes

- **Offline Practice:** solo play against AI bots; no network connection.
- **Local Party:** one device hosts a match and nearby devices join over the same Wi-Fi network or a phone hotspot. Internet access is not required.
- **Online Party (later):** internet-based rooms and matchmaking.

## Match types

- Solo: every player competes individually.
- Duo: two-player teams.
- Squad: configurable teams, introduced after the core networking loop is stable.
- Private Room: host-controlled match settings and invite code / LAN discovery.

## Core player loop

1. Enter the lobby and choose a mode.
2. Create or join a room.
3. Spawn in the match arena.
4. Explore, collect fictional in-game equipment, and compete.
5. Stay inside the shrinking play zone.
6. Finish when one player/team remains or the match timer ends.

## First playable scope

The first playable build is deliberately smaller than a full commercial battle royale:
- One compact greybox arena.
- One placeholder player character.
- Third-person movement, camera, and touch input.
- Basic health and match state.
- Local two-device connection proof-of-concept.
- Offline target dummies/bots after movement is stable.

## Quality requirements

- Stable controls and camera; no accidental camera snapping.
- Clear feedback for hit, damage, match start, and match end.
- Scalable quality settings and object counts.
- Network authority for match-critical state; clients must not decide their own authoritative health or match results.
- No pay-to-win mechanics. The game is free to play; optional cosmetics can be considered later without gameplay advantages.

## Originality and rights

Use original names, maps, characters, sounds, interface layouts, and assets, or assets with licenses that explicitly allow commercial use. Do not copy another game's proprietary assets or distinctive presentation.
