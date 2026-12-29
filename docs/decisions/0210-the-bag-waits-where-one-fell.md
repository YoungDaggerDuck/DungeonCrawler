# 0210: The bag waits where one fell

Date: 29 December 2026. Status: the owner's choice of three ("Bag waits where you fell"), built.

## Context

Step 6 of the plan: "What falling costs." Until now it cost nothing. Three ways were shown: the bag's rows wait where one fell; half the coins are gone; or nothing, as it was.

## Decision

**What was in the three rows of the bag lies where the player fell, in a rucksack with a lantern beside it.** What is in the hotbar and what they wear stays with them, so nobody wakes with nothing in their hands.

**It waits for ever.** It is no tile and no drop (`Sim/Packs`): nothing breaks it, buries it or carries it off, and it is there whether the part of the world it stands in is loaded or not. Whoever falls again before they were there leaves another. Each has a pin on the map, and its lantern lights the place.

**E, or a click, gives it all back**, each thing into the slot it was in, or wherever there is room; what finds none stays in it.

**Not in the Stranger's duel**: whoever loses to him is carried upstairs with all they had.

## Consequences

- With nothing in the rows, nothing is left behind and nothing is said.
- It is saved and hashed as everything is that decides what comes next (`packs` in `world.json`).
- An idea for later: what falling costs as a choice when a world is begun.
