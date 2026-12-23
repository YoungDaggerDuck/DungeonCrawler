# 0129: The camp at the oasis, and a landing over its water

Status: accepted; what the chest holds is proposed. Date: 23 December 2026. Adds to 0080 and 0108.

## Context

The livelier oasis the owner chose ("Love it! ... then implement") has somebody's camp in it: a tent, a fire, a chest, pots, and a landing of planks out over the water with two torches.

## Decision

- Two oases in three have a camp, where there is room. Lines of a ringed place may name `In` and `Of`, drawn once for the place, so that a camp and its landing come together.
- **The landing is a ground of its own** (`landing`), walked on as any. To everything that asks where water is, it is the water it stands in (`TerrainPainter.WaterUnder`), so the shore and the depth run on under it.
- It is a stamp laid `FromBank`: its first row has sand to its north, and the rows after it have water on every side. In a stamp, the letter it lies on is a tile left bare, and `?` one that is not asked about.
- The chest is opened by a blow, as a pot is broken, and gives all it `Holds`: six torches, three mushrooms, four blooms.
- The spring is broader (across 4 to 5, down 2 to 3), to have room for it.

## Consequences

Nothing may be built over water still. The landing cannot be taken up.
