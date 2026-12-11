# 0034: Gear, armour and enchantments, above the inventory

- **Status:** accepted; the pieces, their names and numbers are the owner's to change
- **Date:** 2026-12-11
- **Amended:** 2026-12-11, after the interface's second review and its final look; listed under Amendments,
  and the lines in Decision are as amended.

## Context

The owner wrote: "Don't call the bag bag - it just is! Above we need somewhere to put enchantments,
gear/armor, etc.!" The guide's §8.5 already has armour where hits land (`base − 0.75 × armour`, never under a
quarter of the base), and the model's players wear a few pieces and carry a few trinkets.

## Decision

- **The inventory has no title.** What a slot holds is named beside the pointer (or above the gamepad's
  focus), and above the pointer when there is no room under it.
- **Gear slots** are slots of the same `Bag` (`Sim/Bag.cs`), after its forty: head, body, legs, two trinkets
  and four enchantments (`Bag.GearWear`, `Bag.FirstGear`, `Bag.AllSlots`). Each item says in Content where it
  is worn (`ItemKind.Wear`, `Content/Wear.cs`); a gear slot takes only what is worn there, one at a time.
- **The bag's rules cover them** (`Bag.Moves.cs`): a click that would put anything else into a gear slot does
  nothing; shift and a click puts a thing to wear into the first empty slot it is worn in, and takes what is
  worn back into the bag; a number key over a gear slot swaps only what is worn there. Conservation holds
  over every move (`BagTests`, with gear worn).
- **Armour.** What is worn adds up to the player's armour (`Bag.Armour`), set at every tick after the orders
  (`Player.Step`), and it counts where a hit lands on the player (`Fighting.Land`), as for a creature.
- **The first pieces**, by feel, to try the slots (by `/give` now; crafting adds recipes in milestone 10): a
  moss hood (2 armour), a moss tunic (4), moss leggings (3) and a pebble charm (a trinket, 1). Their pictures
  are painted in code (`ItemArt`).
- **Enchantments** have their slots and their kind (`Wear.Enchantment`), and nothing to put in them yet: an
  empty one shows a faint shape, as every empty gear slot shows what it takes.
- What is worn is saved and hashed with the bag (`PlayerState.Slots` holds every slot, the gear's too).
- **Nothing worn is lost to a change of the tables.** A save that has something in a gear slot it is not worn
  in (its kind's `Wear` changed since) is read with it put among what is carried, onto stacks of its kind and
  then into the first empty slot, or laid at the player's feet if there is no room (`PlayerState.Loose`, laid
  down by `SavedGame.Open` once the drops kept are back, so that it takes a number no drop has); the player is
  told (`JsonNotes.Moved`). Nothing within a stack is let go: what a slot held past a full stack is let go
  and said, as in any slot.

## Consequences

- The page above the inventory is shared with the skills (decision 0035): a tab, or a shoulder of the
  gamepad, swaps it.
- `GearTests` checks the slots, the clicks, shift and a click, the armour where a hit lands, and the save.
- Dying keeps what is worn (nothing is dropped on death yet).

## Amendments (2026-12-11)

- **Nothing worn is lost to a change of the tables** (second review, finding 4): a piece found on loading in
  a gear slot it is not worn in was let go. It is put among what is carried, or at the player's feet, and the
  player is told (`GearTests.WhatIsFoundWornWhereItIsNotWornIsKeptNotLost`,
  `WhatFindsNoRoomAsTheWorldOpensIsLaidAtThePlayersFeetUnderANumberOfItsOwn`). What is past a full stack is
  still let go, and said, as in any slot (the final look: "nothing is let go" said more than was so).
