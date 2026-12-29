# 0216: Raven camps, that live

Date: 29 December 2026. Status: the owner asked for camps (17:50), for camps that come back, move and grow (18:09), and chose this one (18:32, picture 118); of the first in the game: "This is nice! The tents (and tents in our game in general)... can be better! Much more 3D modellen ... Also, the spike fences - I think we can work better with them, they look a bit random" (22:14); of the new tents: "Tent 1, 2, 3 can all work so we have variety (also both and more colors)" (22:19). The numbers are proposed.

## Context

"If you slay them but don't remove their camp, they / it their type may reappear after some in game days. If you remove camp, maybe new camps can appear on the world where certain criteria are met.. to keep the work alive and not turn stale over time! This also makes sure they are not one offs eg if they drop items the player wants to farm!"

## Decision

**The world has clearings, and a camp is what is in one of them just now.** Generation lays clearings with a cold fireplace (`raven-camp` and its three other shapes, `Content/CampPlan.cs`), eight of them on home's land; everything else is set up by the simulation (`Sim/Camps`), so that a camp can be anywhere there is a clearing. Four are lived in as a world begins, the nearest the youngest; farther out two of three are.

**A camp grows by the day**, in three stages (0, 2 and 5 days), and always while nobody is near: one thief, a tent and a fire; then a bowman and a chest; then a captain, a brute, a lookout with a bell, a strongbox, a cage and a palisade. What the player has put or taken there stays as they left it.

**Its people are places, not creatures, until somebody comes**: `Camp.Alive` is a bit to a place; as the player comes near they are creatures (`Mob.Camp`, `Mob.Post`), and are let go again with their chunk. They sit, rummage, stand watch and talk; at night they sleep, all but the lookout, who runs to the bell. The bell wakes all of them, and the player can ring it themselves to draw them off.

**Beaten, they come back while a tent stands**: the fire dies, after two days one of them is there to look, after three all are, with a new chest. **With the last tent down the camp is gone**, and a day later another settles in the empty clearing farthest from the player, where they were not driven out lately (`CampPlan.Shuns`).

**Each has a trick of its own**: a thief takes coins with a stab and is slower for them, and drops them when beaten; the captain has the strongbox's key about him, and one in five a raven mask, with which on they take one for theirs until one strikes or robs them. In the first cage of a world sits the tavern's postman, who is missed there meanwhile; after him a beast, which runs down whoever of them it can reach.

**Tents are cloth** (`tools/mockups/tents.py`): a shell over poles that sags between what holds it, so its folds run to its pegs, and what lies inside lies in its shade, darker toward the back. Three ways to pitch one in seven cloths, the thieves' four and the travellers' three (`Content/Tents.cs`); a camp has one cloth, a tent at an oasis has its look from its place.

**A palisade is a fence** (`Tiles.Palisade`, `tools/mockups/palisade.py`): it joins its neighbours and the rock as every fence does, but is as high as a wall is and no shot flies over it. A camp's closes its clearing from rock to rock, with a gate one walks through under (`Tiles.CampGate`), whose lamps burn while they are about. The player can take it home and build with it.

**The map shows a clearing as it was when one was there last** (`MapArt.AsSeen`): a tent, or a cold fireplace.

## Consequences

- `CampTests` holds the rules, and says what a camp costs in hearts with `SANDBOX_MEASURE=1`: a small one next to nothing, the middle one three with a stone sword and half of one with copper, the strong one more than anybody has with stone, five with copper, under three with bronze, one or two with iron.
- Another folk with a camp of its own is another set of layouts, posts and creatures; the raven hold and the light thieves' den may use them.
- What is laid in a layout must keep off what hides it: nothing low in the row behind the palisade, and room before the cage (`CampTests.TheLayoutsAreWhole`).
