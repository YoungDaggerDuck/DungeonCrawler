# 0098: The owner's lip of grass round a pond

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0089 (the pond's look: its near bank's deep green line, the bank darkening toward the water, the cobbles' tones)

## Context

With the new grass the pond's edge stood out: a dark line of blades round it and the bank darkened toward the water. The
owner saw three ways of it (`tools/mockups/look_edges.py`), then sent a picture of a bank: "Now for grass on pond edge, work
with something like this instead of the current one! And the dirt wall going down into pond make a little less contrast to
the 'grooves'." Read from it (`tools/mockups/look_pond2.py`): a lip of leafy tufts lightening toward their tips, hanging over
the edge in points; a dark green under them; a shade on the bank under that; dark specks in the grass behind the gaps. Round
by round the owner asked that the far bank be hung over from above alone at an inner corner, that the dark row between the
grass and the lip go, and that the near bank (the bottom of the pond) be "a middle way", blending with the grass; then "This
is great! Love it!!!"

## Decision

- **A lip of grass** (`TerrainPainter.Sunken.cs`, `Lip`, `WaterLip`, `TuftAt`; `SunkenLook.Lip`, `Under`, `Speck`): along the
  shore tufts three to six pixels wide in cells of six, by place. On the grass, within four pixels of the water, a tuft
  lightens toward the water over one to three pixels; between two a dark gap at the edge and a speck behind it. Over the
  water a tuft hangs one or two pixels at its point, then its underside; over the far bank's face a shade of two pixels on
  the cobbles; at a side a pixel of shade on the water. The far bank's face is hung over from the grass above it alone.
- **The near bank is a middle way**: the grass a quarter of the way to the lip's tones, points of a pixel, gaps a touch
  darker, a faint shade on the water; no deep green line.
- **No darkening of the bank** toward the water (`ShoreShade` is gone), and the lip only where the bank is grass (`Grassy`).
- **The cobbles' tones are each halfway to their middle**, so the grooves between them show half as strongly.
- A pixel still reads the five by five tiles round its own, no further (`TerrainPainter.Reads`).

## Consequences

- `TileGroundTests.APoolIsAHoleInTheGround` checks the lip over the far bank, its underside, no dark line at the near bank,
  and a face of cobbles (or of cobbles in the lip's shade) all along the far bank.
