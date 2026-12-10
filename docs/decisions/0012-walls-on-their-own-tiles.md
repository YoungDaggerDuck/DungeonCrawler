# 0012: A wall's face is drawn on its own tile, and its top is dark

- **Status:** accepted; it replaces 0008, and it changes what the guide says in §5.1 and §5.5. Changed in part
  by 0021: a wall's top is now drawn half a tile up the screen, in the walls' own pass, and `CapH` and
  `WallRise` are gone. Which walls have a face, the dark top with its rim and the edge of the world stand.
  The ragged line where floor meets wall was changed by 0022: an edge runs in stones.
- **Date:** 2026-12-10

## Context

Until now a wall was drawn as the guide describes (§5.5): one picture a tile wide and `TS + WallH` tall, its top
face over its front face, raised `WallH` (10, decision 0008) up the screen, with its top lit.

The owner then gave reference pictures and asked for the camera angle and the height of walls and figures to
match them (`docs/art/references`, group *cohesive*). Measured at art-pixel size (`docs/art/style.md`):

- A wall is **not** shifted up the screen. A wall with open ground south of it shows a front face that stands on
  the wall's own tile, with a cap 4 to 6 pixels higher: about 20 to 22 pixels in all.
- A wall with another wall south of it shows only its top, and **the top is black**, with a thin lit rim where
  it meets open ground: 3 to 6 pixels along the west and east of a room, 2 to 4 along its south side.
- The line where floor meets wall is ragged, and the rock of a face is large lumps that run on from one tile
  into the next.

How the game looks is the owner's to decide, so the guide's wall is replaced.

## Decision

- **A faced wall** is a wall whose south neighbour is not a wall. It shows a front face on its own tile and a
  cap `CapH = 6` pixels above it (`Game.Art.Look`). Its picture is a tile wide and `WallRise = 22` high.
  `TerrainPainter.IsFaced` is the one place that says which walls are faced.
- **Every other wall shows only its top.** The top is flat, so it is part of the ground's picture and not of
  the standing pass. It is `Palette.Void`, pure black, with a rim in the wall's own tones where open ground is
  near: 4 to 6 pixels wide, a third narrower along the south side of a room.
- **Only faces stand.** A face is one picture with one base line, the south edge of its tile, drawn in the
  cut-out depth mode like everything else that stands. Its pixels are wholly there or wholly not.
- **The pointer** (§5.5): a pointer in the lowest `CapH` pixels of a tile is on the faced wall south of that
  tile, if there is one. Otherwise it is on the tile it is over (`View.TileAt`).
- **A tile outside the world counts as solid rock of no kind**: no rim and no face is drawn against it, so the
  edge of the world is dark and stays as it is when the chunk beyond arrives, until that chunk is there.
- `WallH` is gone. The mock-up of 0008 is kept as the record of that decision.

## What of the guide is kept

The rules of §2 and §5.5 that the first design served are all kept: everything that stands is one picture with
a base line; depth comes from that line and nothing is sorted; the standing pass may be drawn in any order; a
tile's picture comes from the tiles alone; the baked world is equal to one made fresh.

## Consequences

- A wall hides almost nothing. A figure north of a faced wall loses only its feet behind the cap, and a corridor
  one tile wide shows its whole floor. Decision 0008's trade between wall height and what a corridor hides is gone.
- A wall block standing alone, two tiles deep, shows a black top with a rim behind its face. From a distance
  that can read as a hole with a rock in front of it; a pit differs by its lip, which is on its north side
  only. If that proves confusing in play, the remedy is in the rim (make it wider on small tops), not the model.
- The standing pass draws far fewer quads: faces only. Tops cost nothing each frame.
- Light on a wall's top is no longer needed: decision 0014.
- `docs/engine-guide.md` still describes the first design in §5.1 and §5.5. This record is what the code follows.
