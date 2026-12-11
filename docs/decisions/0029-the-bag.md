# 0029: The bag: forty slots, the hotbar its first row, one table of rules

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The hotbar of ten slots was all the player carried (decision 0017). The guide's step 10 asks for a bag.
The model's players carry a few rows of slots with the hotbar among them, and move stacks with the mouse and
with a gamepad.

## Decision

- `Hotbar` becomes `Bag` (`Sim/Bag.cs`): forty slots, the first ten the hotbar the player holds from. What is
  taken up goes onto stacks of its kind first, then into the first empty slot, the hotbar's before the rest.
- **One table of rules** (`Sim/Bag.Moves.cs`) for a click on a slot:

  | | left | right |
  |---|---|---|
  | nothing lifted, a stack in the slot | lift all of it | lift half, rounded up |
  | nothing lifted, an empty slot | nothing | nothing |
  | a stack lifted, an empty slot | put all down | put one down |
  | a stack lifted, its kind with room | put as many as fit | put one down |
  | a stack lifted, its kind and full | swap | nothing |
  | a stack lifted, another kind | swap | swap |

  Shift and a click moves a stack between the hotbar and the rest of the bag, onto its kind first; a number
  key over a slot swaps it with that slot of the hotbar; pressed on one slot and let go on another drags.
- **A lifted stack is the session's**: saved (`lifted` in `world.json`, with where it came from) and hashed.
  Put back, it goes to the slot it came from if there is room, else as anything taken up goes, and what finds
  no room is laid at the player's feet.
- **Throwing**: a click outside the open bag throws what is lifted (the right button one of it) a tile and a
  half towards the aim, where it cannot be taken up for 2 s (`Drop.TakenAfter`, saved and hashed). Nothing is
  left to chance.
- **Nothing made or lost**: a slot never holds more than its kind allows, an empty slot is none of nothing, and
  a test plays 90,000 random moves (clicks of either button, shift, swaps, throws, put-backs, slots that are not
  there) checking that the bag, what is lifted and the drops hold every item there was.

## Consequences

- An older save's ten slots load into the first ten; its missing fields are as a new player's.
- `Player.Held` is the bag's slot held; `Drops`, `NewGame` and the tests use `Bag`.
- Crafting (milestone 10) takes from the bag the same way.
