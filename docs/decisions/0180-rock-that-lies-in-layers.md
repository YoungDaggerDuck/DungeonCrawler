# 0180: Rock that lies in layers

Status: accepted (each wall and floor chosen by the owner, 28 December 2026). Adds to 0013, 0021 to 0023 and 0174.

## Context

The plan's third step: harder rock, each kind needing a better pick and holding better ore. The game had rimstone and slate as names with plain looks, and stone. The owner went through many rounds of pictures and chose: slate as first drawn ("keep slate as is"), deeprock in its cracked version ("Cracked! Maybe some of the largest very dark cracks just a tiny bit lighter"), sandstone in plates ("Sandstone is great!"), and marble as one flat light stone with veins across many tiles ("Much much much better!", and with its polish "This is so fucking good!"). Of what went before he said what each must not be: noise, blur, soft gradients, stripes of gloss, slabs with an outline, a line between one tile and the next.

## Decision

**A rock is one thing, seen from above and in front.** Each wall is told from its place on the picture, not from its tile, and runs on from the top over the edge and down the front (`RockSheet`, `TerrainPainter.Rock.cs`; slate has a hand of its own, `SlateLook`, `TerrainPainter.Slate.cs`). Top and front differ by the light alone. A corner is worn, and the edge between them is uneven. So it can be dug out and set down block by block and always fits.

| Rock | Its wall | Its floor |
| --- | --- | --- |
| Slate | leaves of blue grey stone at different depths, fossils in it here and there | leaves, one flat tone, a crack now and then |
| Deeprock | dark red, cracked, polished by its own weight | bands as in agate, flecks of gold |
| Sandstone | bands of ochre, cream and rose | plates, joints worn away here and there, some plates darker, some red |
| Marble (white, rose, navy) | large flat faces with a bright line of one pixel along their edges | one flat light tone; veins, few specks |

**A floor is one flat tone and a step or two about it** (`PlainLook.Rock.cs`). There is no shading on it, no gradient, and no line between tiles. A vein or a crack crosses tiles and ends of itself.

**The strengths** are one ladder with the picks (0184):

| Wall | Threshold | Health |
| --- | --- | --- |
| Sandstone | 60 | 360 |
| Rimstone | 150 | 630 |
| Marble | 250 | 780 |
| Slate | 250 | 910 |
| Deeprock | 390 | 1190 |

A thing of stone in a hollow (a shell, a crystal, a geode) has a threshold of 60, so any stone pick takes it up again at home.

## Consequences

- No tone of a wall is a tone of its own floor, and a wall is darker than its floor, marble too: a test says so.
- A new rock is a hand and a few rows of tones. A new shape of block is not wanted (basalt stays the one, 0172).
- `LayerRockTests` paints every wall in every case it can meet, and beside each other.
