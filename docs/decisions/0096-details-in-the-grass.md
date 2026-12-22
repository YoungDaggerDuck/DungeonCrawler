# 0096: Rare details painted into the grass

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0086 (the grass holds no flower nor coloured speck: now it may, in these details alone)

## Context

With the meadow of decision 0095 saved, the owner, with two crops of their licensed picture (a trio of small flowers, a
sprout with a pink bud): "Can we try to create a version of the grass with a few rare built in pebbles, flowers, etc.
scattered for a little more variance - but as part of the grass tile not on it. That is different from the stones in the
grass ... Part of the tiles potential look, but relatively rare!! Just like corresponding to ~5-10 on a meadow". A mock-up
(`tools/mockups/look_grass5.py`, round 5) showed trios of daisies, of buttercups and of both, two sprouts, two kinds of flat
pebbles and a twig. The owner: "Think this is good! ... No twigs - rest stay! Closer to 10-15". Shown in the game at about 12 a meadow: "I can already
tell this is good! But maybe we double amount of those grass details!"

## Decision

- **A drawn tile may hold details** (`TileDetail`, `TileLook.Details`, `DetailsOneIn`, `TileLook.Details.cs`): small pictures
  of a few pixels, painted into the tile flat, as its own marks are. Nothing stands, casts a shadow, blocks or is taken away;
  the ground under them is the grass as before, for feet, for the census and for generation alike. This is the client's
  picture alone: generation and its version are untouched.
- **Which tile, which detail and where in it are the tile's place alone** (`DetailAt`, salts from the tile's own), so every
  meadow holds its own and a picture is the same each time it is painted.
- **Only on a tile of plain ground all the way across** (the plain path of `TerrainPainter.Ground.cs`: no other ground, wall
  or water beside it), at least two pixels in from its edge. So a detail never meets an edge, a lap or a shore, and a pixel
  still depends on its own tile (`TerrainPainter.Reads` holds).
- **What grows sits in the grass**: the tile's bright blade tips (tones 3 and 4) cross the lowest row of a flower or a sprout
  at about a third of its pixels. A pebble lies whole.
- **The grass's details** (`TerrainLooks.GrassDetails`): two trios of daisies (white petals, a pale green-gold heart), a trio
  of buttercups (yellow, an orange heart), a mixed trio, two sprouts (bright leaves round a pink bud), two kinds of flat
  pebbles. No twig (the owner's word). On the light grass alone: the darker grass and the earth hold none.
- **How often**: one plain tile in 15 (`GrassDetailsOneIn`). A meadow has some 650 tiles of light grass, about 370 of them
  plain, so it holds about 25 on the mean (at one in 30 it was 12.6, 7 to 21 over the ten worlds; `TenWorldsTests` prints
  it and fails outside 15 to 40 on the mean): the owner's 10 to 15, doubled.

## Consequences

- `MeadowArtTests.TheGrassHoldsNoColourButItsRareDetails` (was `TheGrassHoldsNoFlowerAndNoColouredSpeck`): every pixel of a
  field of grass is a green, the earth's, or a detail's; the details are there, and rare.
- Grass not under the sky (`Tiles.Grass`) is the same tile and holds them too.
- A new detail is a line of `GrassDetails`; a ground that wants its own gives its tile `Details`.
