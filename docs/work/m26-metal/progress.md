# Milestone 26: what was said and what was done, in order

Times are the owner's (Copenhagen), 28 December 2026.

- 15:59 "For the ores, I want them 1) where they are in wall blocks to show visually! Should be able to see from all sides, ie also top and 2) nubbins in caverns (see core keeper)"
- 16:00 "TBD if ores are "in" other blocks (walls) or their own blocks you can find in clusters etc. (more terraria style) can you ultrathink and show me both options?"
- Sent at 16:11: `1-ore-three-ways.png`, `2-ore-close-up.png`, `3-ore-in-other-rocks.png` (`tools/mockups/ores.py`): the same cave, the game's own ground and walls, with A ore in the rock's own blocks, B blocks of its own in clusters, C both, the cluster its own blocks and thin veins of it in the rock round it. The lead's own choice: C.
  - How it is made: nuggets sculpted (`lump`: copper in grapes, tin in cubes, iron with edges), laid by the tile alone, the largest first, on front and top, none over the edge between the two; the joints of the rock filled with metal; into the dark a little farther than the rock is seen. The lumps on the floor are one skin (`nub`).
- Sent at 16:45: `6-following-a-vein.mp4` (the same dig all three ways, a block at a time: every block that goes shows what is behind it), `4-furnaces-and-anvils.png`, `5-furnaces-at-work.mp4` (`tools/mockups/smithy.py`): furnaces 1 field stone, 2 clay, 3 an open bowl with a gutter and moulds; anvils 4 bronze on a stump, 5 a basalt column, 6 a boulder with a copper plate. The lead's own choice: 3.
- 17:02 "Furnace 3 / Anvil work with 4 but better. / For the ores.. I think I like it in the Blocks! But we have to model it better visually. Don't quite like this.. aaaand, the torch shows above the tile below it? When it should be half hidden. / Let's give the ores in blocks another spin! Maybe smaller nubs? More lodged into it and less poking out? Give me 5 options. / Nubbins on the ground can also look better! Iterate a ton on those"
  - So: **ore lies in the rock's own blocks (A)**, no block of its own; **furnace 3** (the open bowl with its gutter and moulds) as it is; the anvil on the stump, better.
  - The torch: the mock-up had it wrong, the game has it right (`tests/Game/BehindWallsTests.cs`, `build/shots/behind/`). `ores.py` cuts what stands by the wall before it from now on.
