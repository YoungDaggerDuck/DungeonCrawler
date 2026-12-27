# 0161: The sea, in kinds a tile can be told as

Status: accepted; the look is the owner's choice of 27 December 2026 and still his to judge in the game. Date: 27 December 2026. Adds to 0071 (still water is ground that is an edge) and 0130 (the hidden beach's sea, which keeps its own tiles).

## Context

The coast was shown to the owner in mock-ups on the game's own ground (`tools/mockups/coast.py`). Of three waters he chose "mix between clear lagoon and rolling surf"; of two ways the world may end, "Dark deep (but of course more tile-focused than mock-up)". His rule for water, sand and paths stands: they follow the tiles, with soft random edges, since "the game always can track and tell... WATER TILE, SAND TILE".

## Decision

**The sea is ground, in six kinds, each a biome of its own with no rock** (`Tiles.Island.cs`, `Biomes.cs`), by how far a tile lies from the shore (`BiomeMap`, `IslandShape.Sea`):

| ground | feet | from the shore |
| --- | --- | --- |
| `sea-shallows` | go in, to the shins (`TileKind.Wade`) | about 10 tiles, to 20 in a bay |
| `sea-shelf` | an edge | 8 more |
| `sea-deep` | an edge | 8 more |
| `sea-dusk`, `sea-dark`, `sea-night` | an edge | 4, 4, and without end |

Each edge wanders by a tile or two. The last three are the dark deep: the world ends there, by the tile. The shelf is as broad as the sketch the owner chose from had it, so that somebody who has waded out to the shallows' edge sees the water go from the shelf's blue to the deep's at the foot of an ordinary window (which shows eight tiles down from its middle, fourteen across); the dark begins twenty tiles past the shallows and is seen from there only in the largest windows, and on the map. The shelf grows broad when there are isles to put on it (the plan's second stage), and with boats the dark is come to.

**Shallows are walked as any ground is.** Only a floor is laid on them, and what is built there stands on that floor: boards out over the water, a pier, a hut on it (`Building.CanPlace`). No fire burns on them (`Fires.Light`). The other kinds are edges, as still water is: feet stop, a shot flies over, nothing is built or laid. A line may be cast into any of the first three (`Fishes.WaterOf`: the sea's fish).

**The strand's sand is a ground of its own**, `shore-sand`, so that the hidden beach (0130), whose sand it looks like, is still felt as itself. The strand and the shallows are felt as places, each from its own ground underfoot, and have the song of daylight.

**Every kind lies open to the sky**, and each ranks under the one before it and under every ground of the land, so that sand and rock's own ground lie over the water and the shallows over the shelf, each edge the curve every meeting of grounds is.

## Consequences

Until the sea is drawn as the owner chose it (its surf, its waves, the figure wading: the next step, on the mock-up's way), each kind is still water in its own tones. A creature that walks goes into the shallows as the player does.
