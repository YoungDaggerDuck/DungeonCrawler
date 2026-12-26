# m14-living: for the owner

What only the owner can judge, each with its picture or numbers and a question in a line. Everything here is a
starting number or a first look: it changes in a line of a table.

## 1. How often creatures come, and how many at most

The spawn table (`src/Game.Sim/Content/Spawns.cs`), a line each:

| Creature | Where (felt biome) | On | From the centre | First after | Group | One in | Most of its kind | Crowd |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| mossback | the hollows (first area) | earth, stone | beyond 24 tiles | 2 minutes | 1 | 120 | 3 | 2 |
| mossback | mossdeep | loam, earth | — | at once | 1–2 | 60 | 6 | 3 |
| cinderback | cinderways | ash, stone | — | at once | 1 | 40 | 5 | 2 |

At most 10 roaming creatures in the world at once. Two measures, both printed by the tests on every run (generation
version 41, with milestone 13's fixes):

- **Walking** (seed 1's walk through every biome, `WorldWalkTests`): in mossdeep **1.7 creatures a minute**, in
  cinderways **2.6 a minute**, in the first area 0.4. A player on the move leaves what came behind, and it is let go
  once it has been more than 48 tiles away for 20 s, so the caps are seldom reached.
- **Standing still** (`SpawningTests.HowOftenTheyComeToAPlayerStandingStill`, the player kept alive): the seconds at
  which each creature came, and how many were let go and how many roamed at the end:

  | Where | Seed 1 | Seed 42 |
  | --- | --- | --- |
  | The start, 10 minutes (cap 3) | 264, 273, 286, 591; 1 let go, 3 at the end | 174, 306; none let go, 2 at the end |
  | Mossdeep, 5 minutes (cap 6) | 112, 112, 120, 135, 135, 149; none let go, 6 at the end | 42, 42, 54, 70, 70, 116; 1 let go, 5 at the end |
  | Cinderways, 5 minutes (cap 5) | 17, 38, 52, 67, 91; none let go, 5 at the end | 10, 15, 28, 36, 61, 263; 1 let go, 5 at the end |

  So at the start nothing comes in the two minutes of calm, and the first creature one to two and a half minutes
  after them; after that they come irregularly, sometimes several within a minute (264, 273 and 286 s), sometimes
  none for minutes. A place **fills towards its line's cap** (three mossbacks round the start, six in mossdeep, five
  cinderbacks): mossdeep and cinderways reach it within a few minutes, the start not always in ten. Once a cap is full
  nothing more of that kind comes until one is killed or let go, and **a creature that wanders more than 48 tiles off
  for 20 s is let go and replaced even while the player stays put**: in three of the six runs one was, and in two of
  them another came after (seed 1 at the start, at 591 s; seed 42 in cinderways, at 263 s).

**Question:** do these rates, caps and groups feel right: is mossdeep busy enough, cinderways too busy, the first area
too quiet, and should a player who stays put meet more than the cap once it is full (now only a creature that
wanders off makes room)?

## 2. Which creatures, where

Mossbacks in the first area and in mossdeep, cinderbacks in cinderways; nothing in the bands. Generation now puts
only what a place is built to hold: the first area's chambers' mossbacks, and a guardian at each place for a creature
of a structure (a barrow's mossbacks, a warren's cinderbacks). Everything else comes of itself.

**Question:** is this the right cast for each biome, and should any biome have a creature of its own next?

## 3. The calm at the start

A new world has **two minutes of calm**, and nothing ever comes **within 24 tiles of the centre** (the start room).

**Question:** is two minutes and 24 tiles right for a new player?

## 4. The band creatures come in

Picture: `docs/shots/living/arrive-film.png`, each frame captioned with where the creature is. Standing still in mossdeep, a mossback comes 44 tiles away after
nearly two minutes, out of sight; nothing is seen to appear. Walking towards it, it is seen only once it stands in the light the player carries.

Creatures come **30 to 44 tiles from the player** (across or down), the same on every screen, never on a lit tile or
in a lit room the player has closed (a fence holds as a door). One that stays more than **48 tiles** away for **20
seconds** is let go, and so is one in ground the game puts away.

**Question:** does 30 to 44 tiles feel right, or do creatures feel too far off? Are 48 tiles and 20 seconds right for
letting them go?

## 5. What a window shows

Picture: `docs/shots/living/views.png` (rows: 4:3, 16:9, 21:9, 32:9; nothing open, then the bag open), and the
32:9 window with the bag open at full size, where the dark's edge shows best: `docs/shots/living/32x9-bag-open.png`.

- No window shows the world farther than **28 tiles** from the player, so a creature is never seen to appear.
- 4:3 and 16:9 look exactly as before, bag open or not.
- A 32:9 window (3840 × 1080) is drawn **a step larger** (5 where it was 4), and so is a short, wide window.
- With the bag open on a window wider than about 2:1, the world past 28 tiles is **dark** (the right edge of the 21:9
  and 32:9 rows).

**Question:** is the dark at the side of a very wide window with the bag open acceptable, and the larger picture on
32:9? (The other ways were a band farther out, past what the world makes round the player, or a nearer band with part
of every 16:9 window dark whenever the bag is open.)

## 6. How a felt biome shows

Picture: `docs/shots/living/views.png`, the "Mossdeep" at the top of each frame.

A second after coming into a biome, its **name shows at the top** in large letters for three seconds, then fades. A
world begun is not named. The name follows the biome **felt** there, not the map: walking from mossdeep over the
map's border into cinderways, it says "Mossdeep" until the ground round the player is mostly basalt and ash.

**The music follows the felt biome too** (now that milestone 11's sound is in this line): a biome's line may name a
song, and a second after coming into it, as its name shows, that song takes over, the one before fading out over two
seconds. There are only the two placeholder pieces yet, the title's and the cave's, so every biome plays the cave's,
and the game sounds as it did. Not built: a tint of the light, an ambience.

**Question:** keep the name, and at this size and time? Should mossdeep and cinderways each have a song of their own
(and in what mood), or a light or an ambience?

## 7. How much makes a place feel like a biome

`src/Game.Sim/Content/Biomes.cs`, each biome's `Felt` line, and `/felt` in the game, which says what is felt where you
stand and how strongly. For example, sixty glowcaps (or 480 tiles of mossrock and loam) in the first area make it feel
like mossdeep; the bands feel like themselves where at least half a chunk is their rock.

**Question:** do these thresholds feel right? (`/felt` shows the scores where you stand; growing glowcaps comes with
milestone 15, which is where a player first makes a biome.)

## 8. Fresh luck

Done at your word: each time a world is opened, 32 bits of fresh luck from the computer are stirred in, so a fight
lost is not replayed blow for blow. `--exact` opens a world exactly as saved; the world's `luck.txt` says each
opening's stir, and `--stir n` plays it again.

Recommended, and done: **a new world begun from the title is stirred too**, so two worlds of one seed are one place
with two lucks. `--seed n` stays exact.

**Question:** keep a new world's luck stirred too?
