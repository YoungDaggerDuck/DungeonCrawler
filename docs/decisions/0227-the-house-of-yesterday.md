# 0227 The house of yesterday: a second world in a lantern's light

- Status: accepted (the place and its look are the owner's choice: picture 121 and film 128; how it plays is ours)
- Date: 30 December 2026

## Context

A hall in ruins, and a lantern in whose light the hall is as it once was: a fire, food on the tables, people dancing, and a way into a room that is nothing but rubble now. The owner chose it among the small places. It has to look like his picture (a ragged round with a line of gold), be walked through, and keep a promise: what one takes out of the light one keeps.

## Decision

- **The hall as it was is a world of its own** (`PastView`, the client's alone): the same tiles at the same places, boards of oak and timbered walls instead of old paving and castle stone, drawn by a second `WorldRenderer` into a picture of its own. `WorldRenderer.Past.cs` lays of that picture only the rows of the light's round over the world as it is, so its edge is wholly there or not, and draws the line of gold along it. It ends at the walls of the house. It is painted ahead like any other world, when there is time to spare.
- **The simulation knows two things alone** (`Yesterdays`): where the light is, and which of the rubble is not there in it. A tile of rubble goes and comes only while it is wholly inside the light, so nobody sees it change; it never comes back on a body, and whoever stands among it when the light goes out has room round them and can walk out.
- **What stands in the hall stands at the same places in both** (`YesterdayPlan.Things`), so one walks round the same table in the ruin and at the feast. What has grown in the ruin since stops nobody, and is not there in the light. What the player sets down is there in both.
- **What one does**: E at the stone takes the lantern, its light goes out over the hall, and goes with whoever carries it; E at the long table eats with them, once an evening; E opens the chest in the room that is not there. Then all of them turn round and wave, and once one is back in the hall the light goes out. It burns again after a day. Nobody carries the lantern out of the house.
- The guests are people of the tavern, unchanged, in a breath of gold. They are pictures: they make room for whoever walks by, and lift a hand.

## Consequences

- Whoever draws the world with a renderer of their own hands it the scene's `Past`, as they do its waters.
- The evening can be come back to each day, for the food and the company; the chest is empty from the first time on.
- Generation has a new structure, one in every world near home and more farther out.
