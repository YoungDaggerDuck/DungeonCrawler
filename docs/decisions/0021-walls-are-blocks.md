# 0021: Walls are blocks: a top half a tile up the screen, over a face a tile high

- **Status:** accepted; it changes 0012 (what a wall's picture is and where its top is drawn) and 0014 (how a
  wall is lit), and with them what the guide says in §5.1, §5.5 and §5.9. Changed in part by 0022: how a
  top's outline and rim are painted (stones and rounded corners, not a ragged line), and that the ground has
  shadows and runs on under a wall's edge. Changed in part by 0023: a top is seen half a tile in from every
  edge, its black fades in, and all of what is seen is lit. The block itself stands: the rise, the face, the passes, the light,
  the pointer.
- **Date:** 2026-12-10

## Context

Decision 0012 drew a wall's face on its own tile with a ragged cap of 6 pixels, and a wall's top flat in the
ground's picture: black with a lit rim. The owner saw the first playable and said the walls "look too much
like thin wallpaper rather than blocks": a wall should be about a tile and a half tall with a clear top where
that makes sense, and should read rightly however much of it and of what is behind it can be seen: a dug
tunnel, a block alone, and so on. They sent six more pictures and asked for every reference to be gone
through for walls.

`docs/art/walls.md` is that reading: all twenty-five pictures, thirteen of which show walls, measured in art
pixels. What it found:

- A face is a tile high (15.5 to 18) and stands on the wall's own tile. 0012 had that right.
- **A wall's top is drawn half a tile up the screen** (7.5 to 9). All tops are one raised plane, and a wall
  hides half a tile of whatever is north of it. A block alone is 1.56 to 1.63 tiles tall.
- A top is dark with a lit rim where it meets open ground, and above a face it shows a lit edge 4 to 5 deep.
  0012 had the rim; it had no top above a face, and a block alone had none at all.

Two other models were tried first and dropped. A top raised 10 with its whole surface lit and textured (the
guide's first wall, decision 0008) is not what the pictures show: tops are dark beside bright ground. A
shorter face (10) under a full top made a block 1.6 tiles tall with the wrong split, a face of 0.6 tile where
the pictures have a whole one.

## Decision

- **`Look.TopRise = 8`.** A wall's top is its own tile's square drawn `TopRise` art pixels up the screen.
  `Look.BlockHigh = TS + TopRise = 24`. `CapH` and `WallRise` are gone.
- **A wall's picture** is a tile wide and `BlockHigh` high, drawn `TopRise` above its tile
  (`TerrainPainter.Walls.cs`):
  - a wall with a wall south of it shows its whole top, 16 by 16; the 8 rows under that are clear, and the top
    of the wall south of it is drawn there;
  - a wall with open ground south of it (`TerrainPainter.IsFaced`, as before) shows its face, 16 rows, on its
    own tile, and above it the far half of its top, 8 rows: the band.
- **A top** is `Palette.Void` within, with a rim of the wall's two rim tones along every edge that meets open
  ground: 4 to 6 pixels wide, a third less where the open ground is north of the wall. Above a face the band
  has a rim along the face too, the lip, 4 to 5 deep. On a wall with open ground both north and south (a
  block alone, a thin wall) both are 3, so that a dark middle is left. The outline of a top draws back up to
  2 pixels where it meets open ground, and the rim fades into the dark through the wall's crack tone.
- **The ground's picture is floor alone.** Under a wall it is the wall's crack tone, which shows only through
  the ragged outline of a top and the gaps at the foot of a face. The floor is shaded at the foot of a wall
  north of it and beside a wall west or east of it.
- **Walls are a pass of their own**, after the ground and its shadows and before the light: each row of walls
  in a baked chunk is one quad in the cut-out depth mode, with the row's south edge as its base line
  (`BakedChunk.Walls`, `WallRows`). The standing pass is objects and movers, tested against the walls' depth.
- **Light** (`LightField.Compose`): one picture of light as the screen shows the world, laid over ground and
  walls together. Where a face shows it has the floor's light at the face's foot; where a top shows it has
  the fine value of that wall, which is the light of the open ground on that side of it (0014); the band above
  a face takes that and `LipShare = 0.5` of the light at the face's foot. Things are still tinted by
  `FloorAt`, from the fine grid.
- **The pointer** (`View.TileAt`): the tile half a tile further down the screen is tried first; if a wall
  stands there the pointer is on that wall's top. Otherwise it is on the tile under it, the floor or a face.
- **Marks**: the mark round an aimed wall is as high as what shows of it (`ArtLibrary.TargetMark(high)`), and
  cracks go on the face, or on the raised top of a wall with no face.
- **The art lab** measures a block alone against the references' blocks (`block-height`, `top-share`,
  `top-dark`) and the lit rows above a face (`lip-rows`), and its sheet has a scene with every case of
  `docs/art/walls.md` in it.

## What of the guide is kept

Everything that stands is one picture with a base line and is drawn with one depth from it; nothing is
sorted. A tile's picture comes from the tiles alone and from no further than two away
(`TerrainPainter.Reads`), so the baked world equals one made fresh. Every pixel of what stands is wholly
there or wholly not. In effect this is the guide's wall of §5.5 again, a top raised over a face, with the
references' numbers and the references' dark top in place of a lit one.

## Consequences

- **A wall hides half a tile north of it.** In a tunnel one tile high, half the floor shows, and a figure on
  the south side of it is hidden to the shins. That is what the references show, and it is why 0008 chose a
  low wall; the trade is back, at 8 pixels and not 10 or 16. A dropped thing in that half tile can be missed:
  when it matters, the remedy is the guide's (a hidden thing shows through as an outline), not a lower wall.
- **The top of a room's south wall overlaps the floor's last row.** The player can stand there, half hidden.
- **Tiles are aimed at where they are drawn.** To aim at the floor just north of a wall, the pointer must be
  on the half of that tile that shows.
- A row of walls is one quad whatever is in it, so the walls cost at most 16 quads a chunk.
- The light picture is composed once a frame over the field: one more pass over 12 values a tile.
- A block is 1.5 tiles tall and the references' 1.58. A rise of 9 would match, off the half-tile grid the
  light is worked out on. The owner asked for about 1.5; it is theirs to change.
- Not matched yet, listed in `docs/art/walls.md`: the soft edge of a top's dark middle, the stones of a top
  under strong light, and walls of other makes (strata, planks, brick).
- `docs/engine-guide.md` still describes the first design. This record, with 0012 and 0014 where they are not
  changed, is what the code follows.
