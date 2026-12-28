# 0184: Copper, bronze and iron picks, and ore by luck for now

Status: accepted for the milestone; the ore is a stopgap until the plan's fourth step. Amends 0036 and 0037.

## Context

Layers mean nothing without the picks that open them. The plan has ore in veins one can see, a furnace and an anvil in its next step. The owner chose the picks' pictures; nothing yet gives copper, tin or iron but the shore.

## Decision

**A pick too weak for a rock rings off it**, as it always has. The ladder:

| Pick | Strength | Opens |
| --- | --- | --- |
| Stone | 140 | the lands' own rock, sandstone |
| Copper | 240 | rimstone: the band round home, the gates' seals, every mass |
| Bronze | 380 | slate and marble |
| Iron | 560 | deeprock |

**The ring round home opens with the copper pick**, and the gates' seals with it, as the plan has it.

**Until there are veins, ore comes by luck out of the rock** (`TileKind.Also`, `AlsoOneIn`, drawn by `Luck.One`): copper from stone (one block in eight), mossrock and basalt (one in ten), tin from rimstone (one in eight), iron from slate (one in eight).

**Until there is a furnace, the picks are made at the workbench**: six copper and three wood; six copper, four tin and three wood; eight iron and three wood.

## Consequences

- Breaking rock draws a chance where it drew none, so two runs of one seed differ from before; replays within a version still match.
- Both stopgaps go when the veins, the furnace and the anvil come.
