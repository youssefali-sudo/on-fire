# ON FIRE — Networking Plan

## Required offline LAN behavior

Players must be able to play together without mobile data or internet access:

1. One phone selects **Host Local Room**.
2. The host starts a local game session and displays its local address / room details.
3. Other phones connect to the same Wi-Fi network or the host phone's hotspot.
4. The host starts the match; connected clients receive the authoritative match state.

A phone hotspot is a local network. It does not inherently require an internet connection.

## Architecture

- Start with Unity Netcode for GameObjects and Unity Transport after pinning compatible package versions in the Unity project.
- Use a listen-server model for the first LAN prototype: the host device runs the authoritative session.
- Keep movement snapshots, player state, match state, and events separate from presentation.
- Use LAN discovery as a convenience layer only. Provide a manual local-IP entry fallback because Android multicast/broadcast behavior varies by device and OS version.
- Never require a cloud service for LAN room creation or LAN match traffic.

## Host responsibilities

- Validate joins and player limits.
- Own authoritative match state, health, spawn assignment, and match completion.
- Reject invalid or stale gameplay messages.
- Handle host departure clearly; host migration is a later feature, not part of the first prototype.

## Android considerations

- Test on at least two physical Android devices and multiple hotspot providers.
- Verify local-network permissions and behavior on supported Android versions.
- Test with mobile data disabled to prove the session is truly offline.
- Account for hotspot client isolation, firewall behavior, battery use, and Wi-Fi changes.
- Display actionable connection errors rather than silently failing.

## Online mode (later)

Online play is a separate transport/deployment milestone. It may require relay or dedicated server infrastructure and must not be coupled to the offline LAN path.
