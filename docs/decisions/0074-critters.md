# 0074: Critters

- **Status:** accepted (milestone 16, step 15: critters in the simulation; step 16: how they come, the director's two
  changes; step 17: their pictures and call). Their names, how many there are, how they look and sound, and whether
  they may be caught are the owner's
- **Date:** 2026-12-17

## Context

A natural place should feel alive: wings over a meadow, a frog on a pond's bank. The creatures there are (mossbacks,
cinderbacks) notice, chase and bite; a place under the sky is calm (decision 0072), and what lives there should be
harmless. The spawn director of decision 0062 brings creatures by lines of a table; critters should come the same way,
as lines, with nothing in the simulation that knows one critter from another.

## Decision

- **A critter is a creature with `CreatureKind.Critter`.** `CreatureKind` gains four fields: `Critter` (harmless),
  `Flies` (its body crosses edges and low things: still water, pits and fences, `Body.Crosses`), `Keeps` (grounds by
  name it keeps to, resolved once into a flat array by tile id in `Creatures.KeepsTo`, content naming content, and
  refused with a sentence if one is no ground) and `Call` (a sound it makes of itself, step 17).
- **Two lines** (`Creatures.cs`; the names are the owner's): the **motewing**, a moth that flies and keeps to sky grass
  and sky petalfall; the **mudhop**, a small frog that keeps to silt, sky silt, grass and sky grass. Both are of the
  family `critter`, which has no sound of a body struck, health 1, no blow, nothing dropped.
- **`Side.Critter`**, and `Sides.Hostile` answers no for it either way. So no blow or shot lands on one, nothing is
  dropped and no skill is trained on them; and a mossback does not go for one. `Mobs.Make` sets the side and what the
  body crosses from the kind.
- **`Idle` is the only state a critter is ever in.** It does not ask `Mobs.Sees`; it wanders as any creature does, with
  the same draws; and where the tile half a tile ahead is not one it keeps to, standing on one that is, it turns its
  wander back. No new state and no new saved field: a critter is saved and hashed as any `Mob` is, by its kind's name.

### How they come (step 16)

As m14 built it, the director could not keep a small place alive, for two reasons, and both are changed.

- **Two purses.** `Spawning.Most` (10) counted every roaming creature, so a meadow's wings would have starved the caves
  of mossbacks, and a line's crowd counted every creature within 12 tiles, so wings would have kept mossbacks away.
  Critters have a purse of their own, `Spawning.MostCritters` (12). `CountRoaming` counts the two apart; a beat stops
  before any try only when both are spent; `Room(line)` is the room in a line's own purse, asked by `Holds` (with the
  wait and the cap, `Ready`) and by `Bring`, which cuts a group to it; and `Crowded(x, y, critters)` counts critters for
  a critter's line and every other creature for any other. A resolved line says whether it is a critter's
  (`SpawnLine.Critter`).
- **A try aimed at a place** (`Spawning.Aimed.cs`). Creatures come 30 to 44 tiles from the player, a try anywhere in a
  square of 89, so a pond's bank is hit by about one try in two hundred. So:
  - A **line of a place** is one whose biome is a biome of places (`SpawnLine.OfPlace`). `SpawnRules` refuses one that
    names no ground: its grounds are what it is aimed at.
  - **The grounds near**, once a beat before anything is drawn: the grounds of the lines of places that could pass on
    their wait, cap and purse, and every chunk of the band's square (at most `AimedMost`, 49) whose census counts any
    of them, with that count (`Census.Counted`). It draws nothing, is a function of the tiles and the player's tile, and
    plans nothing, so it works in a world made by hand as in a planned one.
  - **`AnyCouldPass`** takes a line of a place as able to pass only where a chunk listed counts its own grounds. The
    felt corner of a chunk cannot say: a place is felt from its ground (decision 0073).
  - **The try**, after the band's tries brought nothing and flooded nothing: a chunk of the list (no draw where there is
    one), then a number below its count (no draw for one), and that tile of the chunk, in reading order, among those
    of a listed ground. It is held to everything any try is: in the band, standable, the lines in table order, no lit
    closed home, the group. A beat still floods at most once. `Spawning.Aimed` counts the tries for tests.
- **The four lines** (`Spawns.cs`): motewings on a meadow's sky grass (groups of 2 to 3) and a grove's petalfall and
  sky grass (1 to 2), crowd 5; mudhops on a pond's silt and a skywell's sky silt and sky grass, one at a time, crowd 2.
  Each may come on a lit tile, keeps the two minutes of calm (`After = 120`), and has the critters' whole purse for its
  cap (12): caps are counted by kind across lines, so a smaller cap would let a grove's wings shut a meadow's line.
- **The rolls, measured** (`CritterSpawnTests.AWalkInFindsAPlaceAlive`, 200 lucks of a player walking in from 60 tiles
  off a meadow of 42 by 24 and a pond of 12 by 6 in silt): one in 6 for wings and one in 4 for mudhops. First measured
  by what stood within `Spawning.Shown` (28 tiles) on arriving: the meadow 184 times in 200 with 5.4 motewings, the pond
  187 with 1.9; one in 2 filled the meadow with ten wings (the whole purse) and one in 8 left it empty one walk in
  five; without the aimed try, 72 and 17. At step 19 the film showed that 28 tiles is far more than a window shows, so
  the test now counts what a window of 1920 by 1080 shows round the player (30 by 17 tiles): motewings at some moment
  from the first sky grass to the meadow's middle 179 times in 200 (four at once at the most, on the mean), mudhops on
  arriving at the pond 184 times (1.8). The rolls stand.

### Their pictures and call (step 17)

- **Pictures.** Each has three facings, as every creature has (`CreatureArt`): the motewing about 7 by 6, pale wings
  with a warm edge over a small brown body; the mudhop about 8 by 6, an olive back lit on top and a pale belly, its
  eyes its glow picture (as the mossback's are), so that on a pond's dark bank it is seen by two pale points (step 19:
  the still of a pond showed it otherwise lost in the dark). The
  motewing has **two frames**, wings open and beaten up, its body where it was (`CreatureArt.Frames`, `FrameAt`:
  `WingBeats` 6 a second, out of step by its id); `ArtLibrary.Creature` takes a frame. The art lab shows every frame,
  unscored: the references' creatures are figures, and these are specks.
- **Height by the clock** (`CreatureArt.Lift`, asked by `Scene`): a motewing hovers `HoverHigh` (5) pixels over its
  shadow and bobs `HoverBob` (1.5) either way, out of step by its id; a mudhop that moved this tick goes in arcs
  `HopHigh` (3) high, `HopEvery` (0.4 s) apart, and one standing is on the ground. Nothing is kept: the clock, the id
  and whether the body moved are all it reads.
- **A call** (`CreatureKind.Call`; the mudhop's `call.mudhop`: two low, pulsed croaks, the second higher, half a second
  long). It is the client's, as the ambience is (decision 0075): `Soundscape.Calls.cs` hears each creature with a call
  that is within hearing once a wait of its own, `CallShortest` to `CallLongest` (6 to 14) seconds of real time, at a
  point in that wait of its own, both from its id alone (`CallWait`). So it never calls oftener than its wait, two side
  by side are out of step, and nothing is kept or drawn for it; it is heard from its side at its distance's strength
  times `CallLevel` (0.7), and not under `AmbientFloor`. The simulation says nothing and draws nothing for it.
  `SoundNames` takes every creature's call, so the library and the table are read both ways.

### Review 1

- **A place keeps its share of the purse.** Standing still near a meadow, all twelve critters could come there. Now a
  line of a place may say `PlaceMost`: the most of its kind that may roam within `Spawning.PlaceReach` (24 tiles,
  about half a meadow's length) of the place (review 2 counts it over the place's whole breadth: below). `Holds` asks it and `Bring` cuts a group to it; `SpawnRules` refuses one
  under 0 or over the cap. Six wings at a meadow, five in a grove, three mudhops at a pond or a skywell; the purse
  stays 12, so three places near can each have theirs (seed 1 by mossdeep: 5, 5 and 2).
- **Motewings read as living things.** At game size the pale moths read as white flowers. Their wings are now sky
  blue deepening to their edge, over a dark body: a colour no flower of a meadow has. With the hover over their shadow,
  the bob and the wings beating twelve times a second, a window shows them as creatures (`meadow-alive.png`).
- **The walk-in counts what a window shows** (from step 19), and the rolls stand: 177 walks of 200 see motewings on
  the way to a meadow's middle (3.5 at once at the most, on the mean), 184 see mudhops on arriving at a pond.

### Review 2

- **A place's share is counted over the place.** Counted within 24 tiles of the tile tried, a meadow as broad as the
  game lays one (47 to 53 tiles) filled to six at each end, and so took the whole purse of 12 (the reviewer's probe:
  12 in each of five lucks). Now each line with a `PlaceMost` counts its kind standing on its own grounds (`On`) within
  its own `PlaceReach`: the most tiles the structure its biome is named for may be laid across
  (`StructureRules.Across`: 53 for a meadow, 45 for a grove), worked out once by `SpawnRules`, which refuses such a line
  whose biome names no structure. Any tile of a place is within its breadth of any other, so every wing on it counts
  wherever the try falls; the wings of a grove near, on its petalfall, do not count for a meadow's sky grass (eight of
  them leave the meadow's line open, as before). Two places of the same grounds within that breadth share their count,
  which only ever brings fewer. `CritterSpawnTests` holds it
  with a meadow 51 tiles across and the band along the whole of it: six wings at most in each of three lucks of ten
  minutes, spread over more than 30 tiles (with the old count, eight came by the 846th tick).

## Consequences

- `CritterTests`: a sword swung through a motewing lands nothing; a mudhop beside the player for a minute stays idle;
  ten minutes on a meadow, six motewings never leave the sky grass, three mudhops never the silt; a motewing pushed
  east crosses four tiles of water, a mudhop stops at the edge. `SavingTests` plays with two critters in the world.
- A critter that is put on ground it does not keep to wanders freely until it finds one.
- The art lab shows the critters unscored: the references' creatures are figures, and these are specks.
- `CritterSpawnTests`: with the critters' purse full, mossbacks still come, cut to their own room; with the other purse
  full, wings come; wings round a field are no mossback's crowd, nor mossbacks round a meadow a wing's; eight wings in a
  grove do not shut the meadow's line; the walk in finds each place alive; the aimed draws are the state's alone (two
  plays alike, saved and opened between alike, nothing drawn with no place near or in the first two minutes), and a beat
  tries at most three places and one aimed and floods once (`SpawnCostTests` too).
- m14's tests changed as the plan named them: the most roaming is counted by purse
  (`SpawningTests.HowOftenTheyComeToAPlayerStandingStill`), the cost test counts the aimed try, and the game's lines
  bring critters only on their places' grounds (`TheGamesLinesBringTheirCreaturesWhereTheySay`).
- `CritterArtTests`: every creature has its three facings in every frame, with hard edges, and a frame it has not is
  refused; the motewing's two frames differ; it hovers 3.5 to 6.5 pixels up and its wings change 120 times in ten
  seconds, out of step with another's; a mudhop standing is on the ground and moving hops no higher than 3; a mudhop
  within hearing calls once a wait (15 times in 120 s at a wait of 8.2 s), one past hearing never, no voice gives
  way, the session's hash and chance are untouched, and frames of it make nothing.
- A player standing still near a place sees its share come there and stay, since they are let go only past 48 tiles
  (`CritterSpawnTests.APlaceTakesNoMoreThanItsShareOfThePurse`: six at a meadow in five minutes, never seven).
  Whether that is too many or too few is the owner's to judge.
