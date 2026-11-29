# Networking (PurrNet)

**Decision:** Use PurrNet over NGO (Unity's Netcode for GameObjects)

**Why PurrNet**
- Client authority options suit co-op, where the server isn't needed for everything
- RPCs
- Network Rules
- Easier instantiating / destroying, not everything has to be a network object

**Authority**

| Setting | Who can perform the action | Notes |
| --- | --- | --- |
| Server Auth | Server only | Safer against cheating, suits competitive games |
| Everyone | Server and all clients | Faster to develop, suits co-op, allows cheating |

- Set through Network Rules, so it can be switched without rewriting game code
- A host is still needed (P2P)
- NGO has similar options, plus paid Distributed Server Authority

**Connecting Players**
- No / minimal server (probably)
- Lobby codes or Steam invites

**Trade-offs**
- Relatively young, so community help may be limited
- Lose some Unity built-in features


# Questions to consider
- **Authority:** for movement, hits, health, enemies and loot, who decides: the host or the owning client?
- **Map sync:** does the host send a seed for everyone to build from, or spawn the blocks over the network?
---

Related: [[فهرس (I forgot what its called in english)]] · [[Under Consideration]] · [[Multiplayer]] · [[Resources]]
