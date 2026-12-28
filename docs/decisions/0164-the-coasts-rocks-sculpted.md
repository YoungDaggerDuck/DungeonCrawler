# 0164: The coast's rocks as the owner chose them: sculpted boulders, crags over two tiles, a warm rock

Status: accepted for how they are laid and taken; their look is the mock-up's the owner chose, set in the game, and the owner's to judge there. Date: 27 December 2026. Amends 0163 (what a rock in the sea and on the strand is drawn from, the coast rock's tones); adds to 0046 (a loose rule may lay a thing two tiles long).

## Context

Of the coast's mock-ups the owner wrote: "No - love the rocks and pickets of sand etc." The rocks in them are `garden.stone`, the owner's own kind of rock as the Blushgrove's brook has it: a great one with smaller ones against it, a broad top in the light, clearly a solid thing; pale and warm, a lavender one now and then.

Decision 0163 put rocks in the shallows and on the strand, but drew them from the hidden beach's rocks, which are the meadow's small lavender boulders with no grass: set beside the mock-up in the game's own frames they were a handful of dark lumps, a tile across at the most, and nothing like what was chosen. The coast's rock itself had been made a grey brown, where the mock-up's is the warm brown of home's rock.

## Decision

**The coast's rocks are the mock-up's own, pixel for pixel** (`tools/mockups/export_coast.py` writes `CoastDrawings.g.cs` from `garden.stone`, as `coast.py` sets them): twelve rocks for the shallows, wet along the foot; eight crags; ten boulders for the strand, dry; six handfuls of pebbles, the same stone small. Most are warm, about one in six lavender, as in the mock-up.

**A crag is a thing two tiles long** (`sea-crag-west`, `sea-crag-east`): a great stone, up to a tile and a half high, with one or two smaller ones against it. It is painted whole and cut at the line between its tiles, as a short log is; the stroke that breaks one piece takes the other (`TileKind.Piece`); a stone pick breaks it, in more strokes than a boulder; it stands too high for a shot to fly over. Each piece gives two to four stone.

**A loose rule may lay such a thing** (`LooseRule.East`, the name of its east piece): its west piece lies only on every other tile of a row (which ones, a hash of the row says, so that no two overlap and crags do not stand in columns), where the rule's roll passes at that tile and both tiles are bare ground of the rule's own in one biome; the tile east of it is its east piece by the same questions asked of the same two tiles, so the two agree whichever chunk each is made in. Such rules name their ground, lie anywhere, and come before a biome's other rules. The loose pass is handed the tiles west and east of its own whole, where it had their walls.

**A crag stands where rocks stand** (`LooseRule.ClumpsWith`): a rule may choose its squares among another rule's, so that crags lie in about every other handful of rocks, and a group is a great rock with smaller ones round it, as the mock-up has it.

**The strand's boulders are a kind of their own** (`strand-boulder`), so that the hidden beach keeps the rocks the owner approved there (`shore-rock`); its pebbles (`shore-pebbles`) are now the boulders' stone, small, a handful to a tile.

**The sea breaks at each rock's own foot.** Beside each drawing the script writes where it meets the water, a round off its foot (`RockFeet`, `CragFeet`); the sea asks `ObjectArt.SeaFootAt`, and measures from that round along the line from its middle. Where the sea breaks at rock is ragged by a field that stands still (`OpenSea.Breaks`), so that along a straight foot it is no ruled line.

**Saltstone is a warm sandstone**: the brown of the rock in the chosen coast, a little paler and less red than home's earth, darker throughout than the sand it stands on.

Generation is version 202.

## Consequences

- Gulls sat on the mock-up's rocks. Birds are the client's (0101); gulls are not built yet.
- A crag's two tiles may lie in two chunks: `IslandTests.ACragStandsWholeOverItsTwoTiles` meets some and holds that each piece has its other. `TakingTests` holds how each rock is taken.
- A crag does not ask what walls are beside it (a rule for a thing two tiles long lies anywhere): one may stand against the coast's rock.
- What a rock in the shallows or on the strand looked like in generation 201 is gone; `BeachDrawings.Rocks` are the hidden beach's alone again.
