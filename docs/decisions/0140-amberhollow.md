# 0140: Amberhollow, the hollow of the Sleepy Mole

Status: accepted; amended by 0154 (its great things carved anew, the court). Date: 24 December 2026.

## Context

The owner: "Next up I want a Tavern mini-biome. Tavern, Tavernkeeper, guests and regulars. ... Super engaging, nice, amazing and cozy place! ... Also a smaller outside area!" And of the first drawings: "at least 3x as many travelers", "Bedrooms larger and better! More rooms to the tavern!" And later, of the Stranger's corner: "He is just lurking in the corner!!"

## Decision

**One place, laid whole.** Amberhollow is a structure of one stamp (`Structures.Amberhollow.cs`), 75 tiles by 52, as the Blushgrove is (0137): a hollow of autumn trees round a court, with a road up to it, stalls, a yard with long tables, and the house. It is a biome of its own while one is in it (its name, its light by the hour, its music). Generation is version 160.

**The house has no roof.** One looks into all of it from above: the hall (20 tiles by 14), games room, bathhouse, brewhouse, kitchen, snug, five guest rooms, the family's own room, and a passage. Walls, floors and doors are the game's own tiles.

**The mock-up is the plan.** `tools/mockups/tavern.py` draws the hollow, and `export_tavern.py` writes `AmberhollowPlan.cs` from it: its tiles, what stands where, and **spots**, the places where somebody can sit, stand, work or sleep, each with the tile one comes to it from and the way one looks there. Nothing of it is edited by hand.

**A seat is straight above, below or beside its table**, never aslant (the owner: "we can't have diagonal chairs to the table as characters only look up, down, sideways").

**Lamps are two kinds of tile**, dark and lit, so that their light is the world's own and Nils can light them of an evening.

## Consequences

`TavernTests` holds that every world has one, that every spot can be walked to from the court, that no two seats share a place, and that nobody sits aslant to a table. A spot is saved by its place in the list: the list may grow at its end, and a change of the plan is a new version of generation.
