# 0173: Lands that run together

Status: accepted (the owner's asking, 26 and 27 December 2026); the breadths and shares are his to judge by eye. Amends 0053, 0070 and 0160.

## Context

The owner, of the first map of the whole game: "I want it substantially larger, and not as cut off biome by biome! ... more like terraria, but our top down." And of a map with places all over it alike: "rigid and not random enough". The plan's second step says: where two lands meet they are strewn among each other for 20 to 60 tiles; a patch of one land lies deep inside another; and a border has things of its own.

Until now a tile was of the land its side of a line said, and at the line the one ended and the other began.

## Decision

**The map's lands stay as they are.** Whatever is planned (a plot, a structure) goes by the side of the line a place is on. What runs together is what a tile is made of (`BiomeAt.Of`, `On`, `Cave`): its rock, its floor, what lies loose on it, and how its caves open. `Gen/Meeting.cs` alone says it, from the place, the seed and the tables:

- **The line itself is moved in lobes**, up to twelve tiles either way and some fifty across, which leave islands of the one land in the other. The caves go by that line and blend across it.
- **Rock** is of the land over the line where a field of patches, some eight tiles across, outweighs how far off it is: half and half on the line, a patch now and then at the belt's rim, and here and there one farther out yet.
- **Floor** is told likewise, by smaller patches laid over those: ash in patches on loam, and loam on ash. Each patch lies by the tile, and its edge on the screen is the painter's own curve (decision 0174).
- The belt is 20 to 60 tiles broad (`IslandShape.BeltLeast`, `BeltMost`). About a pocket of one land in the other it is narrower.

**A border has what is its own from a table** (`Content/Borders.cs`, `BorderKind`): a rock, a ground, what lies loose there, how much of the border's length has it and in how long stretches. Two lands with no line in it run into each other all the same. The first line is `stillfire`, the basalt (decision 0172), which lies on the border as a lens does: broad in the middle of a stretch and nothing at its ends, so it is nowhere a hem.

**A border has places of its own too**: `StructureSite.OnBorder` stands a structure where the belt goes through its plot. The first two are the silver meadow (0175) and the warm lagoon (0176). Every world has one or two of each within home's sure land, and more farther out.

**Places come by handfuls.** One plot in so many still has a meadow or a shrine over the whole world, but nearly twice as many in some stretches, a few plots across, and none in others (`StructureRule.Rolls`). Each kind has stretches of its own. And the oases, which on the map were one disc forty tiles across wherever one lay, are fewer (one plot of the Cinderways in six, where it was in four) and no two alike: broad or narrow, lying this way or that, 26 to 51 tiles across. What is in one is as it was. The meadows stay as the owner drew them.

**Where moss and ash meet only three grounds lie: loam, ash and basalt.** The owner, of a first picture with five of them: "Why a mix of so many ground tiles?" Earth and stone lie at home and nowhere in the belt.

## Consequences

- Generation is version 221 (the milestone's range is 220 to 239), and the golden worlds are pinned again.
- A tile asks for its belt only within `Meeting.Farthest` of a border; elsewhere nothing is worked out. A chunk still takes under 2 ms (`GenCostTests`).
- What a world has a set number of (the temple, the wonders, and now these two) is looked for in more plots than before (`Plot.GreatTries`, a second pass of `Landmarks`), for places on a border have fewer to choose from. A test counts them in many seeds.
- `BorderPlaceTests` holds that both places stand on a border, are reached on foot and are whole; `BorderLookTests` paints them.
- For the borders still to come (six kinds in the plan) each is a line here and a set of its own, shown to the owner first.
