# m14-living: answers to review 1

The review is `review-1.md` (of b7c96ad). This round's commits are 7d65e11 (the merge of `m11-sound`, 0337e4e) and
22fa368 to f57b008. Each fix has a test that fails without it. Each test was checked by putting back the fault, or
the mutation the review made, and watching the test fail. The full `tools/check.sh` passes: **527 passed, 0 failed**
(it was 469 at b7c96ad, and 519 after the merge).

## Must fix

### M1. `CapsAndCrowdsHold` cannot fail on its claim that guardians count to a crowd: fixed

`SpawningTests.AGuardianCountsToACrowd` sets up this case:
- the only ground the line takes is an 11 × 17 field of earth in the band;
- two guardians are shut in one-tile pockets inside the field, each within 12 tiles of every tile of it;
- the line's crowd is 2.

What it checks:
- In 6,000 ticks nothing comes, and more than 500 places are tried.
- Once one guardian is let go, creatures come on the field.

`if (all[i].Roaming && …)` in `Crowded` makes it fail. `CapsAndCrowdsHold`'s comment no longer claims what it cannot
show. `SpawnRule.Crowd`'s summary now says what the code does: a creature comes only where *fewer than* this many
stand round.

## Should fix

### S1. Four conditions the director checks are guarded by no test: fixed

All four are new tests in `SpawningTests`. Each fails under the mutation the review made:

| Test | What it shows | Mutation that makes it fail |
| --- | --- | --- |
| `AWallBesideAndTheLightAreKept` | A `Beside = "stone-wall"` line brings creatures only where a stone wall is among the eight round (more than 50 came). A `Lit` line brings them only on lit tiles. An `Any` line brings them on both. | Beside removed; light always dark; `Any` ignored |
| `WhereNothingIsFeltTheMapDecides` | A generated world whose biomes have no felt rules. A line of the hollows brings creatures where nothing is felt and the map says hollows. | The `Array.Fill` branch removed |
| `NoCreatureOfAGroupComesOverABody` | Groups of five among 150 guardians. No creature that comes overlaps a body. In the run, 101 groups came, and 231 of their creatures stood right beside a guardian. | `Standable` changed to `!Body.Blocked` in `MembersTiles` |

### S2. The dark past 28 tiles is untested on the window's own path: fixed

`Playing.DrawWorld(world, clock)` now sets `ShownAround` and draws the scene. Three things draw through it:
- `App` (the window);
- `WindowShots`;
- `ViewFilmTests`, which reads the dark back from it.

Removing the line from `DrawWorld` makes `ViewFilmTests.TheViewAtEveryShape` fail. The m11 merge touched
`App.Draw`, as the review foresaw, and the line survived it.

### S3. The name's band is not among `Layout.Parts`: fixed

- `Parts` yields `place name`.
- `LayoutTests` checks that the band is among the parts at every window and state. That check fails without the
  yield. The band now also goes through the overlap and inside-the-window checks of `LayoutTests` and `CoverTests`,
  and it passes them.
- Both lists of windows now hold 3840 × 1080 and 1920 × 620.
- The progress line is corrected.

### S4. About twenty window tests draw luck from the operating system: fixed

Tests now cannot be given the operating system's luck unless they ask for it.

- **No default entropy.** `App.Open` and `Running` take the entropy with no default. The window (`App`) is the one
  place that names `Entropy.Fresh`.
- **Tests give `TestLuck.Never`** (`tests/Support/TestLuck.cs`). If a test draws on it, the test fails with a
  sentence saying to add `--exact` or `--stir n`.
- **Tests open worlds exactly by default**:
  - `TestLuck.Exactly` adds `--exact` unless the test says `--seed` or `--stir`. It is used by
    `SavedWindowTests.With`, `SavingPicturesTests.With`, `SaveRecoveryTests` and the game run as a process.
  - `TitleDriver.Start` always passes `--exact`; its `exact` switch is gone.
  - Tests that build a `Running` themselves set `Options { Exact = true }`.
- **Only `LuckTests` stirs**, with numbers of its own.
- **A guard test**: `LuckTests.NoTestDrawsTheOperatingSystemsLuck` checks that no file but `App` names
  `Entropy.Fresh`, and that a test which forgets `--exact` is told so.
- Decision 0064, CLAUDE.md and the structure guide say this.

### S5. `owner.md` gives an old first-area rate and no rate for a player standing still: fixed

`SpawningTests.HowOftenTheyComeToAPlayerStandingStill` prints, on every run, the second each creature came:
- the player is kept alive;
- it covers the start for 10 minutes, and mossdeep and cinderways for 5 minutes each;
- it runs seeds 1 and 42;
- it asserts only the calm and `Most`.

Its numbers match the review's probe. The only difference is seed 42 in cinderways, where the player kept alive
meets more.

`owner.md` §1 now gives both measures, the walk's and standing still. It says what the caps do to a player who stays
put. It asks whether that player should meet more once the cap is full.

## Nits

- **N1** (a dying roaming creature is never let go): fixed. `|| !mob.Alive` is gone.
  `ARoamingCreatureFarAwayIsLetGo` now kills one creature in the unstepped ring and sees it let go; it fails with
  the guard put back.
- **N2** (the garbled sentence in `structure.md`): fixed, as the review worded it.
- **N3** (the dark's edge in `views.png`): `docs/shots/living/32x9-bag-open.png` is the frame at full size (3840 ×
  1080), and `owner.md` §5 names it. I looked at it: the cut is straight, with three art pixels of gloom. That is
  the owner's to judge, as asked there.
- **N4** (the arrival film):
  - `WindowShots` can caption a frame. Each frame of the film now says the time, how far the creature is, and
    whether it is off the window, on it in the dark, or in the carried light. The first two frames now read "nothing
    roams yet" and "a mossback came 32 tiles off, off the window".
  - The test's header claims only what the test checks: the creature's middle is off the window as it comes.
  - `docs/shots/living/arrive-film.png` is replaced.
- **N5** (`PlotTests.NoPlotTakesLong`, m13's wall-clock bound): not changed here, because it is m13's code. **For the
  lead:** pass it to m13's fix round. It did not fail in this round's runs.
- **N6** (two floods with kept buffers): not changed. The two differ in what they keep: the home flood stops at
  `HomeMost` and runs over a square of `HomeReach`; the group's runs over its own 5 × 5. A shared helper would need
  both bounds and the stamp scheme as parameters, for about twenty lines saved. The duplication is worth less than
  the indirection; a third flood would change that.
- **N7** (drawing under the dark): not changed. It costs time only when a window wider than about 2:1 has the bag
  open, and correctness does not depend on it. Clipping the drawn range to `ShownOn` is a change to the renderer's
  tile loop and its light, better made with a cost test of its own. It is noted for the lead as a possible later step.

## Also in this round

### The merge of `m11-sound` (0337e4e)

A merge, with no rebase and no force: 7d65e11. The conflicts were resolved keeping both sides:
- **Session**: the session makes `Spawning` and `Sounds`. `Play` keeps its tables and `Quiet`, and hears
  `Sounds.Heard`.
- **Title and pause menu**: `Running` keeps the view cap's `Stir` reset and sound's volumes on leaving for the
  title. The pause menu has its volumes.
- **Docs**: CLAUDE.md, README and the roadmap hold both sides' lines.

Sound's library answers every family the tiles name:
- m12's and m13's tiles (and so every structure's) name earth, stone or wood. These were set before sound came in:
  ash and loam are earth; mossrock, basalt, deeprock and rimstone are stone; the glowcap is wood.
- Their creatures are beasts.
- `SoundTests` checks both directions, and passes.
- No family was added. A glowcap, a fungus, sounding like wood is the one weak fit, and a soft family for it is the
  owner's sound to judge later.

Generation's output did not change, so the version stays 40 and the golden hashes hold.

### The song follows the felt biome (the plan's test 23)

- `PlaceName.Biome` is the biome settled on after the one-second hold.
- `Music.For` gives that biome's song, or the cave's.
- `Playing` plays it each frame. `Soundscape.PlaySong` goes on with a song already playing, and nothing is made.
- A world begun plays its own place's song at once.

Every biome of the game still names no song (there are only the two placeholder pieces), so the game sounds as
before.

Tests, both in `MusicTests` (there is no `SoundscapeTests`):
- **`TheSongIsTheFeltBiomes`**: in a test's tables mossdeep names the title's song. It is not playing at 0.9 s,
  plays at 1.1 s, and the cave's is back at the start. It fails if the song does not follow, or follows before the
  hold.
- **`EveryBiomesSongIsASongOfTheBook`**.

Decision 0060 records it (it changes 0044's "a world plays cave"). `owner.md` asks whether the ring's biomes should
have songs of their own.
