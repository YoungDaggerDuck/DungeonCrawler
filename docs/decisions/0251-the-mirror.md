# 0251: The bag's window is a mirror in oak

- **Status:** accepted: the owner's choice of five
- **Date:** 2026-12-31
- **Changes:** 0032 and 0250 (how the open bag looks and where its parts are), 0205 (the crafting window), 0034 (the page). The rules of the bag are 0250's.

## Context

The owner, of the bag with ammunition and coins in a panel beside it: "Slightly large spacing - not sure if we can fix in a way? Idk, be creative! Can also change a lot. Give me 3-5 inventory UI's to choose from please!", and "Alternatively ammo and coins split as two separate boxes?" Five were drawn over a real screen with the game's own
items: today's with two boxes, gear on a ring round the player in the world, all in one low leather belt, a character sheet in oak, and two banners at the sides. He wrote: "I actually quite like the mirror! Let's rock that for now!!"

## Decision

- **Frames of oak** with brass corners (`OakArt`, `BagView.Frame`) round the bag, crafting and the mirror; slots are cut into oak everywhere, on the hotbar too. A chest's window stays in the chest's own wood (0169). Other windows (talking, the board, the pause menu, cards beside the pointer) are as they were.
- **The mirror**, to the right: whoever plays, twice as large, as they are dressed, in a glass; head, body, legs and a shield with their armour to its left, two rings and two artifacts to its right, four accessories under it; and under those **what all of it adds up to** (`GearSums`): health and armour always, and a line for each thing something worn gives. It
  asks the bag as the rules do. Where there are more lines than room, pointing at them shows all. Skills are the other tab.
- **Two pockets** on the head of the bag, to either side of the player's feet: six small slots for ammunition, three for coins, each named in small letters.
- **Crafting**, to the left, has five small tabs that sort it (`RecipeSort`): all, tools and supplies, weapons, what is worn, what one builds with. Opened at a station there are none, and its name stands there. The button that turns pictures into a list and back stands beside them.
- **The button that puts things away** into chests nearby is a small one with a chest on it, beside the coins, there only while there are such chests.
- Nothing of it is over the player and the camera does not move (0250): `CraftingWindowTests` and `CoverTests` hold it at every size of window.

## Consequences

- The gamepad's focus prefers what is in the same row or column at all to what is nearer in another (`Navigation`), so that it goes over from one pocket to the other and not down into the bag.
- A new thing something worn can give wants a line in `GearSums`, or nobody is told of it.
- A new recipe sorts itself by what it makes (`RecipeSorts`).
