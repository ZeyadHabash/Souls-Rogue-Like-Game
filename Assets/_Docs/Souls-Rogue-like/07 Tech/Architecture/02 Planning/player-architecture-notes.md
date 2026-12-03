# Player Architecture Notes

Sketch/whiteboard notes on organizing player-related code (state machine, controller, misc systems).

## Open Decisions (TBD)

- [ ] Decide the **states** and draw the **state graph**
- [ ] Decide the **misc. classes**

## Guiding Principles

- ⚠️ **SINGLE RESPONSIBILITY!!!!**
- ⚠️ **SEPARATION OF CONCERNS!!!**

---

## Player State Classes

- Handles each individual player action.
- The **state machine class** handles the transition-between-states logic and holds all the methods related to it.
- States have "action logic" and just call the state machine when they want to interact with other states (ex. lock transitions / transition / lock certain types of state).
- States will be **grouped together** if they share similar logic (grounded states, aired states, for example).
- All states will be children of a base class **`PlayerState`** containing base shared logic.
- **EACH STATE CLASS HAS 1 JOB AND 1 JOB ONLY, AND IS AGNOSTIC TO EVERYTHING ELSE.**

---

## Player Controller Class

- Holds **universal methods/values**.
- Agnostic to *most* implementation/logic.
- Basically the **"hub" class**.
- Calls other player-related classes which hold the actual logic (think PlayerCombat, PlayerMove, PlayerHealth, etc.).
- (If state pattern) the state machine / states handle most transitional/instance logic.
- Weapons/classes will just be children of this class to handle changes in logic.

---

## Player Misc. Classes

- Handle **background operations that should always be running**:
  - VFX / SFX
  - Resources (HP / mana? / stamina)
  - Combat manager
  - Ability management
  - Inventory
- The controller class holds a reference to them so all states / other misc. classes can access them and mutate their variables easily.

---

## Movement

- Each movement will have **its own state class**.
- **Compound movements** (think air dash) will have separate states.
- Some movements **lock you out of other states** (not just movement).

## Combat

- Ability states
- Attack and combo states
- Combat manager class
- TBD: the following and how they interact/morph according to movement.
- Dependent on **class/weapon**.
