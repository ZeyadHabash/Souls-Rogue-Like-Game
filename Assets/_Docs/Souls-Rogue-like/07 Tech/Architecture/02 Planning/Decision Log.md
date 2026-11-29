# Decision Log

## PurrNet for networking

- **Reason:** Better fit for co-op, Network Rules, RPC handling, easier instantiating / destroying
- **Alternatives:** Unity's Netcode for Gameobjects, Mirror
- **Trade-offs:** Young community, lose some Unity built-in features
- **Affects:** [[Packages and Plugins]], [[Authority and Sync]]

## Randomly placed handcrafted blocks

- **Decided by:** Lube
- Reason: //TODO
- **Reference:** Kind of like DRG or Nightreign
- **Alternatives:** fully Procedural, fully handcrafted with minor variations (ROR2)
- **Trade-offs:** still not fully aware of its effect on workload
- **Affects:** [[Map Generation]]

## Unity Behaviour for Enemy AI

- **Reason:** Modular and designer friendly
- **Alternatives:** Custom Finite State Machine
- **Trade-offs:** Relatively new and constantly changing, difficult to get used to at first, more workload at the beginning, requires a lot more planning to make use of its modularity, not sure how it would work on the network
- **Affects:** [[Enemy AI]]

## Small bootstrap for map-first startup

- **Decision:** Generate the map before spawning and initializing the player, enemies, and other systems; keep ongoing behavior in components.
- **Reason:** Makes startup order explicit when other systems depend on the generated map.
- **Alternatives:** Let independent components initialize themselves, or centralize all runtime behavior.
- **Trade-offs:** A focused bootstrap fits our generation flow, while a fully centralized loop requires custom infrastructure and departs from Unity's component-driven model.
- **Reference:** [Single entry point in Unity](https://discussions.unity.com/t/what-is-the-standard-industry-way-to-organize-code-and-follow-a-single-entry-point-if-that-s-even-a-thing/1663536/2)
- **Affects:** [[Map Generation]], [[Run Flow]]

## Template

- **Reason:**
- **Alternatives:**
- **Trade-offs:**
- **Affects:**

---

Related: [[Architecture Home]]
