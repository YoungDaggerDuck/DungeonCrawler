# 0083: The meadow's animals are critters that are shy

Status: accepted
Date: 2026-12-18

## Context

The owner's meadow has a fawn, a fox, rabbits (one white), bluebirds and butterflies in it, and on 18 December they
drew a little creature of leaves with twig antlers and a face of bone: "I also feel like a cute little creature could
look something like this." Decision 0074 gave natural places critters: harmless, hostile to none, struck by nothing,
only ever idle, keeping to their grounds. An animal that stands still while the player walks into it is a prop.

## Decision

Decision 0074 stands, with three things more.

- **A critter may be shy** (`CreatureKind.Shy`, in tiles, with `FleeFor` and `FleeSpeed`). It still never looks and
  is only ever `Idle`. In `Idle.Step`, a shy critter not already in flight whose middle is within `Shy` of the
  player's takes flight: its wander is set straight away from the player, for `FleeFor` seconds.
- **A flight is held in the wander itself.** A wander's vector was of length 1 or 0; a fleeing wander's is of length
  `FleeSpeed / (0.4 × Speed)`, so the push, the wander times 0.4 of the kind's speed, comes out at `FleeSpeed`. A
  wander longer than 1 is a flight (`Mob.Fleeing`), on the tick after the player is gone as on the tick before, and
  after saving and loading: the wander is saved and hashed already, and nothing new is. A flight draws no chance. Its
  way is held until its time is up; aimed afresh each tick it shook at an edge.
- **Only a flight turns aside.** Where the ground a tile ahead of a fleeing critter is none it keeps to, it takes, of
  the eight ways, the one it may go that leads furthest from the player, so it runs along the meadow's edge and,
  cornered, slips out past them; it stands if none will do. A plain wander turns back as before, so the motewing and
  the mudhop walk as they did. Every flee speed is over the 72 a player of no skill walks at.
- **A critter may be restless or not** (`CreatureKind.Restless`, 0.5 if not said): the chance that a wander is a walk.
  The draws are the same in number and order, so every creature there was draws as it did.
- **Seven kinds**, all keeping to `sky-grass`: `fawn`, `fox`, `rabbit`, `white-rabbit` (the rabbit's figure in white),
  `bluebird` and `butterfly` (which fly), and `leaf-creature` (titled "Leafling": a placeholder, the owner's to name).
  The butterfly is not shy and is seldom still.
- **Their pictures** (`CreatureArt.Meadow.cs`) are rows of letters at three quarters of the owner's sizes, in three
  facings and in frames by the clock and by what the body did this tick, nothing kept: what walks on four legs has
  two steps; a rabbit is stretched and hops four pixels high while it moves; a bluebird pecks now and then, and in
  flight from the player beats its wings fourteen pixels up; a butterfly's wings open and close as it hovers. No
  outline: each ends in the dark steps of its own colours, the leaf creature in deep green and brown where the
  owner's picture has black.
- **How they come** (`Spawns.cs`): lines of the place `meadow`, on sky grass, in any light, after the two minutes of
  calm, the rarest first: a fox (one at a place), the leaf creature (one), a fawn (one), a white rabbit (one),
  rabbits (two), bluebirds (three), butterflies (three). The critters' purse goes from 12 to 16. **Butterflies take
  the motewing's place in meadows**; motewings keep the groves.

## Changed after review 4

- **The big animals keep to broad meadows** (S3). A line of a place may ask that the chunks within its place's
  breadth count at least so many tiles of its grounds (`SpawnRule.AtLeast`, read from the census): 500 for the fox,
  the fawn, the white rabbit and the leaf creature. The first area's glade, some 240 tiles of sky grass, has rabbits,
  bluebirds and butterflies alone, seven at the most. `Feeling` is unchanged.
- **A bird sits on things** (the lead): a bluebird standing still on a tile that holds a boulder, a stump, a log or a
  bush is drawn on that thing's top (`ObjectArt.PerchHeight`), in front of it, with no shadow, wherever in the tile it
  stopped. Nothing is kept: `Scene` reads the tile under it.
- **A bluebird rises and comes down** over a quarter of a second at each end of its flight (N4), by how long it has
  flown and has left (`Mob.WanderLeft`).
- **The leaf creature is seen more often** (one try in 30, where it was 50) and is drawn again: antlers two pixels
  wide standing clear, a mask wider than it is high with one eye hole high in it and a shaded foot.
- Tests: every line played alone brings its animal; all together a meadow holds 11 at the most and a glade 7, with
  none of the big four; a flight draws no chance; a flight saved a tick in is a flight when the world is opened.

## Not as planned

- A bluebird has no call yet.

## Consequences

- A boulder is low since step 8 (a shot flies over it), as this decision's plan asked.
- Tests: `MeadowCritterTests` (flight held in the wander and played alike twice; a fawn walked at for a minute never
  within a tile and a half, never off the grass; a bluebird flies off; a rabbit goes along the edge and does not
  shake; a butterfly restless and a fawn not; no blow lands), `CritterArtTests`, `CritterSpawnTests`,
  `SpawningTests`.
