# 0155: The player's map

Status: accepted; the look is the owner's to judge. Date: 25 December 2026. Adds to 0027 (what may lie over the player) and 0024 (what a save is).

## Context

A map was planned as what one gets for finding the pieces of a torn one. The owner, 25 December 2026, 11:32: "I think the map should be something you always have (om M click). So replace that!"

## Decision

**M takes it out, always** (the gamepad's left stick pressed down does the same). It is a sheet of paper over nearly the whole window. The world stands still behind it, as behind the pause menu: it is the second window that may lie over the player, and nothing can come upon them while they read it.

**It is filled in as one walks** (`Sim/Chart.cs`). A few times a second, whenever the player has come to another tile, what lies open round them is looked over from tile to tile, as far as a window shows, and goes on to the map with the rock about it. A wall or a shut door hides what is behind it. For each tile the map keeps one thing: the wall, else what stands in the way, else what is laid on the ground, else the ground. What is dug or built near the player is seen too. A place is found by standing in it.

**It decides nothing**, so it is not hashed, and a mark is set at once and not by an order. The tiles are in a file of their own, `map.bin` (`Saves/ChartFile.cs`), written whole on the save's worker when something new is on it; the sheets handed over are copied before they change again. It need not be of the same save as `world.json`. One that cannot be read is begun again, with a word to the player, and nothing else is the worse for it. The places found and the marks are in `world.json`.

**It looks drawn** (`Art/MapInks.cs`, `Ui/MapSheet.cs`): bare paper where nobody has looked; a wash for every ground in the colour the game itself has for it, running a little into the next; ink where the ground ends at rock, rounded at the corners, and strokes behind it, longest to the north, where a wall shows its face; water with a shore; a house in beams and boards; a tree by its crown's own colour; blades, grains and cracks here and there. Five distances, from one pixel to a tile to six. On it (`Ui/MapView.cs`) every kind of place has a small picture (`Art/MapArt.cs`) and its name, what was promised has a gold pin, at the sheet's edge if it lies past it, a mark of one's own a red one, and the player is their own head in what they wear.

## Consequences

A kind of ground, wall or tree that is new is on the map without anything done for it. A kind of place that is new wants a picture in `MapArt`; `ChartTests` says so. The sheet is painted only when something on it has changed or it is moved.
