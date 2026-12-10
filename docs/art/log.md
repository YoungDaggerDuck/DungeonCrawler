# The rounds

Each round of work on the art: what changed, what the lab said, what was seen. A round is numbered by its pin
(`scores.json`). Newest first.

## Round 2: a creature and the first items (2026-12-10, pinned)

Added with milestones 5 and 6: the mossback in three facings, and pictures for the pick, the sword, the bow,
earth, stone and moss. All are held to the rules; the mossback is also measured against the creature sheets.

| Group | Round 1 | Round 2 |
| --- | --- | --- |
| terrain | 0.94 | 0.94 |
| creatures | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 |

- The mossback is green because the floor is clay: the same reasoning as the player's blue. Its eyes are its
  glow picture, so they are the first thing seen of it in the dark.
- Nothing new broke a rule on its first run: the edges were drawn in a darker step of their own colour from
  the start, which is what round 1 taught.
- **Not yet art:** a walk has no frames, a swing is not drawn, and a creature rears by being lifted three
  pixels, not by a pose of its own. Each is a round to come, and each has a film test to look at it with
  (`tests/Game/PlayFilmTests.cs`, `FightFilmTests.cs`).

## Round 1: the look (2026-12-10, pinned)

The first art after the owner's references. Scores are the groups' against the references, 0 to 1.

| Step | What changed | Terrain | Creatures | Rules broken |
| --- | --- | --- | --- | --- |
| a | Terrain painted from the world for the first time: flat ground with patches and specks, faces with thin cracks and bevels, the first figure with its outline removed | 0.53 | 0.95 | ink outline (torch 27 %, fence 15 %) |
| b | Ground in four close tones with a grain; clay made pinker; an ochre rock for walls | 0.65 | 0.98 | ink outline; repeat (slate faces 8 %) |
| c | Face tones brought closer; lumps larger with a shaded lower part; the regular lattice of slate dropped | 0.80 | 0.98 | ink outline |
| d | Faces remade as a few large flat lumps with dark gaps two pixels wide, darker towards the top; rims wider, and narrower along the south of a room | 0.94 | 0.98 | ink outline |
| e | The player redrawn as a hooded delver in blue with a yellow scarf; torch and fence redrawn with no near-black edge; things given a shadow | 0.94 | 0.98 | none |

Cohesive, measured on two lit screens of the demo cave: 1.00. All four readings sit inside what the eight
reference screens show.

**What the lab said that the eye had missed.**
- Step a: the floor was too flat pixel to pixel (grain 2.1 % against 3.6 to 4.2 %) and the faces far too busy
  (23 % against about 9 %). On the sheet they had only looked "a bit plain" and "a bit harsh".
- Step a: faces were about a third as bright as the floor at their foot; the references' are a little over half.
- Step b: the slate faces repeated every tile. Their lumps were on a regular lattice 15 pixels wide, which is
  nearly a tile. Nothing designed had been wrong; the lattice had to go.

**What the eye said that the lab had missed.**
- The first figure had copper hair, which sank into the clay floor. No measure saw it. A rule was added for
  it (a figure stands out from the floor under a torch), and the figure was redrawn in blue.
- The references' faces are darker at the top, not lighter. The first faces had a lit cap, which looked like a
  shelf. It took the sheet, ours beside theirs, to see it.

**Left as it is, knowingly.**
- `figure-back/colour` 0.71: the back of the figure is all hood and tunic, so it is more strongly coloured
  than the creature sheets. That is the design.
- `face-slate/details` 0.65: slate's lumps are larger than ochre's, so it has fewer dark gaps. It is meant to
  look harder and plainer.
- Our demo cave is dimmer than the nearest reference (the lit cave room): middle brightness of what is lit is
  about 50 against 90. That room has four torches in it. It is a matter of how the first area is lit
  (milestone 7), not of the art.

**Next rounds, when their subjects arrive:** a creature (milestone 6) against the creature sheets; trees and
plants against the terrain sheets; the figure walking.
