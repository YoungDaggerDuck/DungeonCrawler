# 0163: The coast's own rock, sand in the mouths of its caves, and rocks in the shallows

Status: accepted for how it is laid; its look (the rock's tones, how much of it there is, how many rocks stand in the sea) is proposed, the owner's to judge from the game. Date: 27 December 2026. Adds to 0160 (the island) and 0162 (its sea); changes what generation 200 laid behind a beach.

## Context

The owner chose the coast from mock-ups (`tools/mockups/coast.py`): pale brown rock standing at the water with its rim in the day, boulders in the shallows, pockets of sand that only the sea leads to. "Love the rocks and pickets of sand etc." And: "No higher cliffs needed. Would mess up mining etc."

Generation 200 gave the island its shore and its sea, and the game's own frames of it showed three things the mock-ups did not have:

- **Behind every beach lay a band of open cave.** The land's caves were blended toward open ground as they neared a beach, so the bright sand ended at dark floor all along, with no rock to stand at its back.
- **At a shore with no beach the land's caves met the water as they were**: a dark floor at the sea, and little rock.
- **The land's own rock is dark by design** (a wall is darker than its floor, and mossrock's loam and basalt's ash are dark): in the whole sky's day, at the water, it was a black lump. And the strand's pebbles were the meadow's, with grass at their foot.

## Decision

**The island's coast has a rock of its own, saltstone** (`saltstone-wall`, `IslandShape.Rock`): a stone weathered pale by salt and sun, the lightest rock there is, greyer than clay's earth. A stone pick breaks it as it does mossrock (the same strokes: nothing about mining changes). Within some tiles of the water, or of a beach's back, the land's rock is saltstone in place of the land's own: 3 to 9 tiles in, by a field (`Island.RockDeep`), a seam of stone showing through it as anywhere.

**Sand lies under it.** For the first half of that depth the rock stands on the beach's own sand, open to the sky (`BiomeMap.CoastOpen`): so the rock at the water is in the day, its rim lit as in the mock-ups, and **where a cave comes out through it there is a pocket of sand in the sun**. Further in it stands on `drift-sand`, the same sand under the land's roof (`CoastRoofed`): one material with the shore's, so no line shows where a cave's mouth meets a beach, and the day falls off over it into the dark of the cave. A cave floor among the coast's rock is that sand.

**Toward a shore with no beach the land's caves close** (`IslandShape.RockyCloses`, `BiomeMap.Solid`): within seven tiles of the water their openness blends toward solid rock, so rock stands at the sea, and only what was planned comes out through it: the zone's own ways, a plot's passages. Along six islands, of 818 tiles hard by such a shore 225 were open, each where a way was planned: a pocket of sand about every fourth tile of rocky shore. **Toward a beach a cave is as anywhere**, a mouth here and rock there: generation 200's blend is gone.

**Rock stands in the shallows** off a shore with no beach (`Island.Stack`): saltstone on the sea's own ground, in small groups by a field, more of them the nearer the shore, none at the water's very edge (so that one may wade between rock and land), none more than seven tiles out. The sea is painted under it and breaks at its foot, as at any rock (0162).

**And rocks** (`sea-rock`): a thing on a tile, which stops feet and lets a shot over, and which a stone pick breaks for stone as it does a boulder. They stand by handfuls. A rock's picture is one of the hidden beach's own rocks (the owner's boulders with no grass at their foot), set a little off its tile's middle, some with a handful of pebbles beside it, wet along its foot, its shade on the water the sea's own dark (`ObjectArt.Coast.cs`): so a group of them is no row of like stones on a grid. The sea knows where each one's foot is (`ObjectArt.SeaRockFootAt`) and breaks white all round it.

**What the sea left on the sand lies by handfuls too** (`LooseRule.ClumpAcross`, `ClumpOneIn`): a loose rule may lie only in one square in so many, of so many tiles a side. The strand has the hidden beach's rocks by twos and threes and pebbles round them (`shore-pebbles`: the meadow's pebbles with what is green of their picture left out, as `cove.py`'s `bare` leaves it out), with bare sand between.

Generation is version 201.

## Consequences

- A structure that stands near the coast is written in the land's own rock, as everywhere: a patch of mossrock among the saltstone.
- The land's loose things do not lie on the coast's sand, and the strand's do not lie in a cave's mouth: a pocket of sand is bare but for what a later step leaves there (the owner: "Maybe some chests and other cool finds too!").
- Saltstone is one more kind of rock for the map, the art lab and the rules every rock keeps (`TerrainTests.AWallStandsOffTheGroundOfItsOwnRock`: it is held against its own sand, whose shadows were given tones of their own for it).
- `IslandTests.TheCoastsOwnRockStandsAtTheWater` walks six islands; `SeaTests` holds that the sea breaks at a rock's foot and lies as before once it is taken away.
