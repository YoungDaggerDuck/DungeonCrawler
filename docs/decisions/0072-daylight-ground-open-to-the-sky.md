# 0072: Daylight: ground open to the sky

- **Status:** accepted (milestone 16); how bright the day is, its blue under the rim, the clouds' drift and how a place
  under the sky ends are the owner's to judge by feel
- **Date:** 2026-12-17

## Context

The owner (17 December 2026): "While the game is 'underground' per se, some places like groves, meadows, etc. should
almost feel like you got outside! And the above then maybe back 'under ground' feel! It's like a cohesive world
containing it all!" The fiction that keeps it one world: here and there the cave's roof has fallen in, daylight comes
down, grass and trees grow where it reaches, and the cave goes on all round. So a place out of doors is a pocket of day
inside the same caves, drawn by the same painters, lit by the same light field (guide §5.9) and heard by the same
soundscape. There is no second map and no loading: walking out is the same systems running backwards.

## Decision

- **"Almost outside" is one fact of one tile: `TileKind.Sky`**, ground the roof has fallen away from. A ground under the
  sky is a tile of its own that looks, ranks and sounds as the ground it is the open-air kind of (`sky-grass` as
  `grass`, `sky-silt` as `silt`; `TerrainLooks.Material` gives them one salt), and `sky-petalfall` and `spring-water` are
  sky alone. A ringed place's band chooses it by naming its ground, so grass can run on into the dark, and a bank can
  lie in the sun at a skywell and in the dark at a pond. `Tiles.IsSky` is the flat array.
- **The simulation takes sky ground for lit** (`Census.Lit` answers yes at once, O(1); amends decision 0061). So no line
  of the dark brings anything onto it, and a critter's line says `Light = Any`. Nothing else in the simulation knows of
  daylight. There is no hour yet: day is constant.
- **The light field lays the day** (`LightField.AddDaylight`, the numbers in `Rendering/Daylight.cs`), after the stamps
  and before `Finish`:
  - `Begin` notes sky ground as it notes walls, over the field and `Daylight.Deep` (3) tiles further each way.
  - Each sky tile's **depth under the opening**: its steps to any of eight neighbours to ground not open to the sky,
    capped at Deep, by a sweep forwards and one back. So under the rim of an opening the sky is narrow.
  - An open sky tile takes `Shade` at depth 1 (a cool sky blue at about a third of the day), `Sun` (a warm white, full
    day: the art is painted as in full light) from depth 3, and between at depth 2; times the strength (1: no hour)
    and a **cloud shadow**: `1 − 0.14 × noise`, noise of about 9 tiles drifting a third of a tile a second, from the
    clock and the place. A wall takes none, as with stamps; its top and face are lit from the floor beside it.
  - **`Finish` is unchanged**: the cap, then the bounce of three steps at a half. The bounce is the spill of day over the
    fringe and into the cave mouth, and what spills is the rim's blue: a sixth, a twelfth, a twenty-fourth, nothing.
    (Review 1 lays that spill by a rounder distance; see below.)
  - So the sky's tint is the light itself: warm where the sky is wide, blue where it is narrow, blue on the ground
    outside. It lies in the one light picture, multiplied over the ground in whole art pixels. No overlay, no shader.
- **Sky is read from the ground alone**, so a wall built on sky ground leaves the sky open: the depth of the tiles round
  it, the rays and `Census.Lit` are as they were. The wall itself takes no light and is lit from the ground beside it.
- **Exact whichever view shows it.** `WorldRenderer` begins the field `LightMargin` (4) tiles past the tiles that can
  show (it was 1): one for the blend between tiles and three for the bounce; and the sky is read 3 further. So a
  tile's light is the same in any view (tests compare two; review 2 says which light needs the margin, below). A 16:9 view's field is 41 by 33 tiles where it was 35 by
  27: about 1,350 tiles, one more read a tile in `Begin`, two sweeps and a noise a sky tile, where there is any sky.
- **The sky that is seen: rays.** The ceiling is never in the picture, so the sky shows by what it does. A sky tile
  whose north neighbour is not sky ground is on an opening's north rim; `ChunkBaker` lists one such tile in three, by
  a hash of its place (`BakedChunk.Rays`, `ChunkBaker.HasRay`), as it lists lights. Each carries a ray: a broad, soft
  shaft slanting from the upper left (`ArtLibrary.Ray`, 40 to 56 art pixels long and 12 to 15 wide, its length and
  width its place's), its foot on the rim tile, so it crosses the ground north of the opening, where light through a
  hole in the roof shows. It is painted in steps with a checked edge as a halo is, added with `Lighter` in the halo
  pass in the sun's colour, and its strength breathes slowly by the clock. A quad each. (The plan's first numbers, 5
  to 7 wide and 20 to 30 long, read as rain on screen; the lab's round may change these.) A wall built on a rim tile
  leaves its ray, as the sky is the ground's.
- **Daylight is no stamp**: nothing is kept, `StampsMade` stands, and a still view under the sky makes none and
  allocates nothing.
- **The edge of a place under the sky** (decision 0070) is its outer band: by default three tiles of grass not under
  the sky, over which the day falls off by the bounce, so no black top stands beside full day and the twilight is six
  tiles (three of rim, three of fringe). Black tops and turfed rock are a line each, the owner's to choose.

### Review 1: round, and held

- **Round, not a diamond** (review 1, S1). The depth under the opening was by steps to eight neighbours (a square),
  and the day outside it was the four-way bounce alone (a diamond): seed 1's glade was a lit rhombus. Now both are
  counted in thirds of a tile, 3 a step across or down and 4 corner to corner (a chamfer): a sky tile's depth is its
  distance to ground not under the sky (`Daylight.At` takes it as a fraction, so a corner of the rim is a little
  brighter than a side), and the ground round an opening takes the rim's day halved for every tile out, to Deep (3)
  tiles, over ground that is not a wall and never between two walls that meet at a corner. That day is kept apart and
  laid after the bounce, where it is brighter, so it is not carried further: four tiles out there is still none.
  Walls are read past the field with the sky, so both distances stay exact in any view.
- **The test that holds the margin can fail** (review 1, M1). It put the sky three past what the west view showed, and
  a margin of 1 already held it. Review 1's fix moved the sky to four tiles past the last tile the west view can show
  (25); review 2 found that it still passed at 1, 2 and 3, and why (below).

### Review 2: what needs the margin

- **The day needs none of it** (review 2, M1). Since review 1 the day round an opening is laid from the sky, which is
  read `Daylight.Deep` tiles past the field whatever the field is, and after the bounce: a field that ends three tiles
  short of the sky has the day round it all the same (`DaylightTests.ATilesDaylightIsTheSameWhicheverViewShowsIt`
  checks it, and passes at any margin).
- **The bounce needs it.** `Finish` carries the light on any open floor three steps at a half, whatever lit it: a
  torch's light that reaches a tile only round a corner comes from a tile three steps on, and that tile must be in the
  field. With the blend's one tile, that is 4. `LightTests.ATilesLightIsTheSameWhicheverViewShowsIt` holds it: a torch
  in a nook south of a corridor's end sees tile 29 of the corridor and not 28, 27 nor 26, so tile 26, which the west
  view blends at the east edge of its last tile, 25, is lit only by the bounce from 29. With `LightMargin` at 1, 2 and 3
  it fails (each was tried: the west view shows that edge black, the east view lit); at 4 it passes. So 4 stays, held
  by the light that needs it. (The day on sky ground bounces too, so it may come into it at the rim, by a step of
  colour at most; the day round an opening never does.)

## Consequences

- Walking in from the cave: the rays and the blue of the fringe are seen first, then three tiles of fringe, three of
  rim, full day. Walking out is the same backwards: the light narrows to what the player carries.
- The pond, under no sky, has none of it.
- Day and night later are one number (`Daylight.Strength`) and an hour to drive it.
