# 0203: Ore in the harder rock, carved, and what melts it

Date: 29 December 2026. Status: built. How the gems look is approved (picture 82, "This is really good!"), and the lumps on the floor (90, "This is good!"); coal, iron and lodestone in the wall, the bellows and the bench were sent as `99-ores-in-the-rock.png` and `100-bellows-and-jewellers-bench.png`, his word to come; the numbers are proposed, his to judge. Goes on from 0187, 0189 and 0200; ends the luck in 0184.

## Context

Step 5 of the plan: coal, iron, steel, lodestone and gems. The harder rock lies in layers (0180, 0181), each opened by the pick of the metal before it. Until now iron came by luck out of slate.

## Decision

**What lies where** (`Content/Ores.cs`; a rock may have several ores now): coal and tin in rimstone, iron and lodestone in slate, gems in deeprock. A gem's vein is of one kind, and the veins near it are of the same (`Veins.Around`), so each neighbourhood has a colour. Coal is softer than tin (640 against 700), iron and lodestone harder than bronze was meant for, gems hardest (1250).
On the floors of the hollows lie lumps of coal, tin, iron and now and then lodestone; gems never lie on a floor. Iron comes no more by luck.

**How it is drawn: carved, not laid.** Copper and tin are laid along the grooves of their rock piece by piece (0187). What is in the harder rock is a small sculpture for each block, looked at exactly, each side one flat tone, with the piece of rock that is broken out round it (`tools/mockups/gemrock.py`, `orewall.py`; `TerrainPainter.Carved.cs` lays them). Every other block of a vein has a large one, the ones
between small ones. Light moves the tones by a step.

**A bellows, not another furnace** (`TileKind.Beside`). It is a station of its own, of use beside a furnace alone, and what is made at it is made in that furnace: iron of ore and coal, steel of iron and more coal. Both go to work while it is done, and the fire burns white. It turns its spout to the furnace whichever side it stands on.

**A jeweller's bench** makes what is of gems and lodestone (0205).

## Consequences

- Measured over eight worlds, round home: 582 blocks of coal, 442 of tin, 326 of iron, 59 of lodestone, some 70 of gems (19 in the poorest), and 35, 52, 62 and 10 lumps of the first four.
- A new ore is a line of `Ores`, a wall and three lumps in `Tiles.Ores.cs`, and pictures by one of the two hands.
- The four old geode stones are the real gems now: a geode or a crystal gives what is mined.
- Generation is version 281.
