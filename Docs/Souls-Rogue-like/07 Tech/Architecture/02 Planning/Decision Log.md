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
- **Affects:** [[Enemy AI]], 

## Template
- **Reason:**
- **Alternatives:**
- **Trade-offs:**
- **Affects:**

---

Related: [[Architecture Home]]
