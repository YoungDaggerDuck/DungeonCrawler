# 0187: Ore in the rock's own blocks, and lumps that come up through the floor

Status: accepted (the owner, 28 December 2026: "I think I like it in the Blocks!", "Love the new ores"). Takes the place of ore by luck (0184) for copper and tin; iron still comes so until its own step.

## Context

"For the ores, I want them 1) where they are in wall blocks to show visually! Should be able to see from all sides, ie also top and 2) nubbins in caverns". Shown three ways: in the rock's own blocks, in blocks of its own, and both.

## Decision

**Ore lies in the rock's own blocks.** Such a block is its rock to all that asks what rock it is (`Tiles.RockOf`), dug as that rock is, a little harder, and gives the ore and the rock. A line of `Content/Ores.cs` says which rock has which ore and how often; `Gen/Veins.cs` lays veins of 4 to 9 blocks, told square by square from the seed.

- Copper is in every land's own rock (stone, mossrock, the ash land's dark rock); tin in rimstone, which is the band round home and the outermost layer of every mass.
- **It is seen on front and top**: some nuggets, lodged in hollows of the stone and never over a joint between two; a top's lie flat and bright, a front's stand and are darker. Green, which time puts on copper, ties wall and lump together. A white star stands on one now and then, as on marble.

**A lump comes up through a cave's floor** (`Gen/Lumps.cs`), stones among the metal and the floor's slabs lifted round it: great (two tiles), middling, small. A great one gives some of its ore and is a middling one, that a small one, that nothing.

## Consequences

- Near home, 3.2 blocks and 2.6 lumps to a thousand open tiles; the nearest copper 6 to 56 tiles from the start, 15 in the middle (`OreTests`, which prints it). How much there is, is the owner's to judge.
- Generation is version 260.
- Metal drawn over a joint looks glued on; so does metal in the black of a top: it is laid only where the top is seen, and goes dark with it.
