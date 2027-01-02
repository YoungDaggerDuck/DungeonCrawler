# 0282: What the far lands give, and that it grows again

- **Status:** accepted; which materials there are is a first step of the item list the owner has yet to go through (`docs/work/m30-far-lands/progress.md`), and every number is his to judge
- **Date:** 2 January 2027
- **Adds to:** 0036, 0065, 0066, 0076, 0086, 0103, 0271 and 0272

## Context

The owner, 1 January 2027: "I would like there to be MANY MANY MANY more components, full items, sets, armors, crafting ingredients, plants, etc. native to each land"; and 2 January: "ways of obtaining we can be very unique and creative too! Of course most should be drops from enemies, chests, foliage,
etc.". As the far lands stood, their ice, their peat, their lava stone and their great caps gave plain stone, plain wood or nothing at all, and a plant picked there was gone for good, which is against what holds everywhere else (0066, 0086: whatever grows can be taken away, and what is picked comes again).

## Decision

- **Every stuff of a far land is its own.** Ice, peat, obsidian and the pale blocks of the ruins are things one can carry home and set down as the walls they were; a snowy heap gives snowballs, a cypress its own wood, a great cap stalk and leather of its hat, a burnt tree charwood, a vent sulphur. What is for building
  is set down as what it was dug from (`ItemKind.Places`); what is for making something has a recipe or waits for one.
- **What is picked there grows again** (`Content/Harvests.cs`, a line each: the plant, what is left of it, and how long it takes). What is left is a tile of its own made from that line (`Tiles.Harvest.cs`), and its growth too (`Growths.cs`), so a new plant is one line and a picture. Two kinds of it: **cut**, a stubble; and
  **picked**, the same plant without what was on it (holly without its berries, a banana plant and a fruit tree without their fruit), which for the fruit trees and the banana stands on and stops feet as it did (`Stands`). Fruit is taken with the hand; a tree is still felled with a pick.
- **A stubble is worked out from the plant, not drawn** (`ObjectArt.Harvest.cs`): what of it is no higher than a hand over its foot, uneven along its top, and only what still hangs together with the ground.
- **Some things are lost, not dropped** (`Sim/Shedding.cs`, `CreatureKind.Loses`): a penguin loses down where it slips, a strider a quill and a parrot a feather as they take fright, a cap snail leaves silver behind it as it goes. Nobody has to be hurt for it, and there is no message that says so: one finds it.
- **Cold makes slow** (`ShotKind.Chills`, `Mob.ChilledFor`, `Mob.ColdPace`): a snowball and an arrow with a tip of ice leave whoever they hit at six tenths of their pace for a while, seen as ice about their feet; who lives in the cold takes no notice (`CreatureKind.OfTheCold`). A snowball hurts nobody much.
- Seven recipes more, so that none of it lies about to no end: arrows of ice, torches of resin and of cattails, bandages of cotton grass, drops that glow, coconut milk, and coal from charwood at the furnace.

## Consequences

- Nothing that generation lays has changed, and its version stays.
- The chance of a thing that is lost is the session's own, and is drawn only for a creature that has something to lose; what somebody is chilled for is saved and hashed.
- A new plant of a land is added at the end of `Harvests`: the numbers of the tiles go by that order. `HarvestTests` holds that each of them comes back as itself, that nobody is locked in by it, and that a fruit tree bears again.
- Materials that have no recipe yet are named in `docs/work/m30-far-lands/progress.md`; they get theirs as the lands' items come into the game.
