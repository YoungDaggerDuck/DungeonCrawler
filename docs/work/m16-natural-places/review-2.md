# m16-natural-places: review 2 (the whole milestone)

This review covers `git diff a256334..606c809` (steps 15 to 19, fix round 1, art round 7), read at 606c809. I read it
with review 1's findings in mind. The worktree is `/home/claude/dc-m16-review`; `git status` is clean.

**Counts: 1 must, 2 should, 4 nit.**

- **Gravest:** review 1's M1 is not fixed. The light-margin test still passes with `LightMargin` set to 1, 2 or 3,
  though CLAUDE.md, decision 0072 and the pull request each say it fails at any margin under 4.
- **Next:** the per-place share of critters is counted round the try's tile, not round the place. A meadow the size
  the game makes still fills with the whole purse of 12.

## What was run

The logs are in `/tmp/work/m16-natural-places/`.

- **The full check** (`r2-full.log`): **609 passed, 0 failed** in 262 s. CI is green on 606c809 (Linux and Windows).
- **Mutations.** Each was put in, built, run and reverted.

  | Mutation | Result | Caught by | Log |
  | --- | --- | --- | --- |
  | `LightMargin` 3 | **survives** | – | `r2-mutM1-3.log` |
  | `LightMargin` 2 | **survives** | – | `r2-mutM1-2.log` |
  | `LightMargin` 1 | **survives** | – | `r2-mutM1-1.log` |
  | the greatfern made mirror halves | caught | the lab's `no-mirrored-halves` (greatfern 100 %) | `r2-mutA.log` |
  | the day passes between walls meeting at a corner | caught | `DaylightIsFullInTheOpen…` | `r2-mutA.log` |
  | calls every frame | caught | `CritterArtTests.AMudhopWithinHearing…` (7,200 in 120 s) | `r2-mutA.log` |
  | no hover | caught | `EveryCreatureHasItsThreeFacings` | `r2-mutA.log` |
  | trees chosen by the chessboard again | caught | `ArtTests` (10,146, 20,000, 9,854) | `r2-mutA.log` |
  | `gated: true` (S4) | caught | `SpawningTests.TheDirectorAsksWhatIsFeltWithoutThePlaces` | `r2-mutB.log` |
  | `PlaceMost` ignored | caught | `APlaceTakesNoMoreThanItsShare…` (7) | `r2-mutB.log` |
  | the crowd counts every sort | caught | `CrittersAndCreaturesHaveAPurseEach` | `r2-mutB.log` |
  | the drop not at the striker's feet | caught | `ATreeGatheredIsBare…` | `r2-mutB.log` |
  | growth's blocks-alike refusal off | caught | `AGrowthLineThatChangesWhatBlocks…` | `r2-mutB.log` |
  | flying crosses nothing | caught | `AMotewingCrossesWater…` | `r2-mutB.log` |
  | island refusal off (N8) | caught | `ARingedRuleThatWillNotDo…` | `r2-mutB.log` |
  | `Open` refusal off (N4) | caught | `BiomeTests` | `r2-mutB.log` |
  | one purse for both | caught | purse test | `r2-mutB2.log` |
  | critters hostile | caught | `CritterTests` | `r2-mutB2.log` |
  | the aimed try off | caught | `AWalkInFindsAPlaceAlive` (75 of 200), `TheTryAtAPlace…` | `r2-mutB2.log` |
  | place lines skip the calm | caught | `ABeatNoLineCanPassDrawsNothing` | `r2-mutB2.log` |
  | keeps-to-ground off | caught | `CritterTests` | `r2-mutB3.log` |
  | early return when either purse is full | caught | purse test | `r2-mutB3.log` |

- **Probes.** The copy is `r2-ReviewProbes2.cs.txt`, removed from the worktree.
  - **Shapes over 1,000 lays** (`r2-probe-shapes.log`).
    - The skywell's pool is 26 to 94 tiles, 59 on the median. In review 1 it was 2 to 32.
    - The glade and the pond have no spurs.
    - The skywell still has one-tile spurs of water in 756 lays (N1).
  - **A full-size meadow's share** (`r2-probe-share.log`): S1.

## Review 1, finding by finding

| Finding | Now |
| --- | --- |
| **M1** the margin test cannot fail | **Reopened: M1 below** |
| M2 the greatfern | **Fixed.** It is redrawn as a leaning palm, 34 × 42, lit on the upper left, taller than the reeds (`standing.png`). The lab's new rule fails a mirrored one (mutation). The art lab cannot see sides yet, but this rule now can. |
| S1 square places, diamond light | **Fixed.** Depth and the day outside are a 3/4 chamfer. The glade and skywell are lit round on `places.png`. The skywell's pool is round and a real pool, with fanleaves, reeds and palms: it reads as an oasis. A small residue is N1. |
| S2 felled for good | **Closed** by step 18 (bare tree, stems, timers). Mutations caught. |
| S3 docs | **Fixed.** Roadmap row 16, `owner.md` (fourteen questions, each with its picture or sound), and progress's "Now". |
| S4 `gated:false` untested | **Fixed** (mutation caught). |
| S5 tree designs | **Fixed** (mutation caught; a third each). |
| N1 to N8 | **Fixed.** N4 and N8 were checked by mutation. N2 now uses one plan per order, forgetting plots. N3's constant is gone. N5, N6 and N7 were read. |
| The lead's motewing | **Fixed.** Blue wings over a dark body, a shadow and a hover read as a creature at game size (zoom of `meadow-alive.png`). |
| The lead's "all twelve at one place" | **Not fixed for a meadow of the game's size: S1 below** |

## Must fix

### M1. The light-margin test still cannot fail (reopened)

**Where:**
- `tests/Game/DaylightTests.cs:167-196`;
- the claim in CLAUDE.md's "Daylight is no stamp" ("fails at any margin under 4");
- decision 0072's "Review 1: round, and held" ("1, 2 and 3 were each tried");
- PR 19's "M1" line.

**What is wrong.** At 606c809, `tools/check.sh Whichever` passes with `LightMargin` set to 1, 2 and 3
(`r2-mutM1-{1,2,3}.log`). The test is among the three run there.

**Why.** S1's fix lays the day round an opening from the sky array, which is read `Daylight.Deep` tiles past the field
whatever the margin, and lays it after the bounce. So in the test's geometry, tile 26 takes an eighth of the rim's
day from the sky at 29 in both views, even with a field that ends at 26. Tile 25 takes none in either. What the screen
shows at the east edge of 25 then only blends tiles 25 and 26, which a margin of 1 holds.

The margin may still matter for the bounce of a stamp's light round a corner, but nothing tests that, and the
documents say the day needs it.

**Fix.** Either:
- **(a)** Hold the margin by what still needs it. For example, a torch beyond the west view whose light reaches a
  shown tile only by the four-way bounce round a wall, three steps, so that a field short of it loses that light.
  Then rewrite the test's comment, CLAUDE.md and 0072 to say so.
- **(b)** If nothing needs 4 any longer, say so, set the margin to what is needed, and keep a test that fails below
  that.

Either way, make CLAUDE.md, 0072 and the pull request true.

## Should fix

### S1. A place's share is counted round the try's tile, so a full-size meadow still takes the whole purse

**Where:** `src/Game.Sim/Sim/Spawning.Places.cs` (`AtPlace`, `Holds`) and `Spawning.Group.cs` (`Bring`), with
`Spawning.PlaceReach` = 24. The claims are in `Content/Spawns.cs`, decision 0074 ("Review 1"), CHANGELOG, `owner.md`
("six wings at a meadow"), and the PR.

**What is wrong.**
- `AtPlace` counts motewings within 24 tiles of the tile tried, not on the place. A meadow is 47 to 53 tiles long, so a
  try at its west end does not count the wings at its east end, and both ends fill to six.
- The probe (`r2-probe-share.log`):
  - The meadow was hand-made at the game's size: sky grass 46 × 26 with a 3-tile fringe.
  - The player stood 36 tiles north of its middle, so the band ran along its whole length.
  - Over ten minutes it held **12 motewings at the most in each of 5 lucks**, spread from x = 47 to 92.
- `CritterSpawnTests.APlaceTakesNoMoreThanItsShareOfThePurse` passes only because its player stands so that the band
  meets a strip of the meadow 7 tiles wide.

**Fix.** Count a place's share over the place.
- For example, count roaming creatures of the kind standing on the line's own grounds (`On`, or `Keeps`) within a reach
  that covers the largest place: `StructureRules.Across` of the largest ringed kind, about 55.
- Or flood the line's grounds from the try's tile, bounded, and count on that.
- Then test it with a meadow of the game's size and the band along it.
- Or, if 12 at a long meadow is acceptable, say "six within 24 tiles" in the docs and to the owner.

### S2. PR 19's body is not true at the head

**Where:** `gh api repos/YoungDaggerDuck/dungeoncrawler/pulls/19` (draft, head 606c809).

**What is wrong.**
- **The pictures are pinned to a6394e6.** Four of them changed in 606c809, round 7's muted leaf trees: `trees.png`,
  `standing.png`, `artlab-places.png` and `place-edges.png`. The owner would see the older ones.
- **"What is unsure" is stale.** It says the leaf trees are over reference 09 and terrain is 0.97, with "round M …
  not pinned". At the head, round 7 is pinned, terrain is 0.981, and every leaf-tree reading is 1.00.
- **The "M1" line is false** (M1 above).
- **The "a place keeps at most its share" bullet** needs S1's fix or a truer wording.

**Fix.** Point the images at the head, refresh "What is unsure", and correct the M1 and share lines.

## Nits

- **N1. The skywell's pool has one-tile water spurs** in 756 skywells of 1,000. They are visible on `places.png` at its
  north, west, east and south. The sky band has one-tile spikes into the fringe at lobe tips, in the glade and the
  skywell alike, where the chamfer's contour meets the flat top row of a lobe's disc. The same join rule that mends
  corners could trim a tile of a band whose band neighbours number one.
- **N2. CHANGELOG under version 61** keeps "a glade … in 199 seeds of 200" inside a line now headed "(62 after review
  1)". At 62 it is every first area of 200, as CLAUDE.md and 0070 say.
- **N3. The walk film's first two frames** show the hotbar's "Wooden pick" label, the first frame of PR 19's first
  picture. Let it fade before recording, as the walking note was handled.
- **N4. The art lab's mirror rule** passes `tree-leaf-3` at 46 %, near enough the 60 % bound that a redraw may cross
  it. That is fine, but worth knowing when the owner asks for changes.

## Steps 15 to 19, as reviewed

**The director**
- **Two purses.** `Room`, `Ready` and the early return only when both are spent.
- **Crowd by sort.** Guardians count for cave lines and not for critters.
- **The aimed try.** It runs only after the band's tries brought nothing and flooded nothing. Its draws are of the
  state alone: two plays, and saved-and-opened, are equal.
- **The calm.** The first two minutes draw nothing (mutation caught).
- Every mutation above was caught.
- **Starve or flood.**
  - Mossbacks still come with the critters' purse full.
  - Critters still come with the other purse full.
  - The beat floods at most once.
  - Flooding is bounded by the purse (12) and let-go past 48 tiles. S1 is the one gap.
- **Measured.**
  - Standing in mossdeep, seed 1, 5 minutes: 12 critters, at three places (5, 5, 2).
  - Walking in, the window shows wings 177 times in 200 and mudhops 184 times in 200.
  - 17,457 tries were aimed in 18,400 beats. The cost is bounded: at most 256 tile reads, no plan.

**Critters**
- On `Side.Critter`, struck by nothing and striking nothing.
- Only ever idle, keeping to their ground (10 minutes in a test).
- The motewing flies over water.
- Made through `Mobs.Make`, so a loaded critter takes its side and crossing from its kind (`ThingsJson` → `Mobs.Make`).
- Saved and hashed by kind. `SavingTests` plays with two, and `CritterSpawnTests` saves and opens the aimed play.
- Let go as any roaming creature.

**Regrowth**
- Stems become flowers (5 to 9 minutes), and a bare tree becomes a blossom tree (8 to 14). Each line changes its own
  tile, so nothing spreads.
- `GrowthRules` refuses a line that changes `Blocks` or `Low`.
- A gathered tree's drop bursts at the striker's feet (the only caller is `Player`).
- A held swing never clears stems it just made (m15's `heldSince`).
- It is the same near or away, tile for tile and timer for timer.

**The croak**
- `CreatureKind.Call`, named by `SoundNames`, read both ways by `SoundTests`.
- Heard once a wait by id, on real time, never the session's chance.

**Art**
- Every frame and facing is hard-edged, and none has an ink outline (lab rules pass).
- **Motewing:** at game size, a hovering blue-winged speck with a shadow; it reads as alive, more so in motion.
- **Mudhop:** a small olive frog. On a pond's dark bank it is hard to see but for its pale eyes, which is the owner's
  question 12.

## The heart

- **The walk film, seed 2** (`build/shots/places/walk/`, `walk-film.png`):
  - Fifteen tiles of cave at 0.00.
  - The light rises 0.01, 0.05, 0.11, 0.22, 0.41, 0.61, 0.80 and 0.91 over six tiles, then holds about 0.91. It falls
    0.90, 0.75, 0.53, 0.38, 0.22, 0.11, 0.05 and 0.01.
  - The wind is first heard at 4.5 s with the meadow off the screen, and last at 16.1 s of 21.0. Brightlea shows going
    in; Mossdeep and its glowcaps come going out.
  - **"Almost outside, then under again" is true** in light, sound, name and song.
- **The meadow's middle reads as open land now.** It has a lone tree in leaf or two, a boulder, low bushes, clumps of
  tall grass and flowers, with motewings over it (`meadow-screen.png`, `meadow-alive.png`). The screen at its middle is
  still all sky ground over 40 meadows.
- **The skywell reads as an oasis.** A round spring, a pale rim with fanleaves and reeds, and palm-like greatferns in
  a round pool of day.
- **Round places are round.** The glade and skywell are lit as ovals, no longer as a rhombus. The grove and meadow are
  ovals. The pond is unchanged: dark, lit by its lilies.
- **The edge question.** `place-edges.png` shows all three endings (the fringe, black tops, turfed rock), each a north
  edge and a middle, beside references 02 and 05.

## Coherence

| Document | State |
| --- | --- |
| CLAUDE.md | True but for the margin sentence (M1). It covers critters, the director's purses and aimed try, regrowth, the chamfer, `/go` to places and version 62. |
| `structure.md` | True. It covers critters and calls in sound, purses and the aimed try in spawning, and the chamfer as a pattern. |
| Roadmap | Row 16 is true: draft PR into m15, how to try, the shots. |
| CHANGELOG | True but N2. |
| Decisions 0070 to 0076 | 0074 is new and matches the code, but for S1's "six at a meadow". 0072 is false on M1. 0070, 0071, 0075 and 0076 match. |
| `owner.md` | Complete and clear: fourteen questions, each with its picture or sound, names and sizes included. Its "six wings at a meadow" needs S1. |
| PR 19's body | S2. |
| Commit names | True. |

## Is it ready for the owner?

The owner's pack is ready to look at: `owner.md`, the pictures and the sounds, with the heart convincing.

Before it is sent:
- refresh PR 19's body (S2);
- either fix the per-place share or reword "six at a meadow" (S1).

The milestone is not merge-ready until M1 is closed, which is a test and three documents and nothing the owner sees.
