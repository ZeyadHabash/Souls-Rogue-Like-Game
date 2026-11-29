# Architecture Overview

**Draft, to be confirmed.** Arrows mean "depends on". (this is just here to point out we can use mermaid charts in obsidian, pretty cool)

```mermaid
graph TD
    Run[Run Flow] --> Map[Map Generation]
    Combat[Combat System] --> Player[Player Controller]
    Upgrades[Upgrade System] --> Player
    Upgrades --> Combat
```

Networking cuts across all systems, see [[Authority and Sync]].

## Systems

- [[Player Controller]]
- [[Combat System]]
- [[Upgrade System]]
- [[Map Generation]]
- [[Run Flow]]

---

Related: [[Architecture Home]] · [[Architecture To Do]] · [[Requirements]]
