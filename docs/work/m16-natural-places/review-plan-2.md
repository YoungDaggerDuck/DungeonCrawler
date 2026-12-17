# m16-natural-places: second look at the plan

This is a focused second look at the revised plan: `docs/work/m16-natural-places/plan.md` at fc160f7 on
`work-process`, 941 lines. It was read against the code in m14 (now at 00a8e4f and done), m13 final and m15.

I checked the sizes and banks again with a script of my own, written from the plan's text in §2.1 and not from the
planner's `places2.py`: `/tmp/work/m16-natural-places/sim/recheck2.py`, 1,500 lays of each place. Nothing in any
worktree was changed.

**Counts: 1 must, 3 should, 7 nit.**

**Can a builder start from it once m15 is done? Yes.** Steps 1 to 7 can start as written; none of them touches what is
felt. Before step 8 the plan needs §5 and §6.3 amended (M1 below), and tests 25, 26, 30, 33 and 46 corrected (S1, S2).
That is a change in place of an hour or so, not a new plan.

---

## 1. The first review's findings, in the body

Every must and should is closed in the plan's body, not only in its table, except S1. S1's answer is weighed in M1
below.

| Finding | Closed in | Re-checked |
| --- | --- | --- |
| M1 sizes | §2.1 (lobes in a row), §2.4, §9, `Across` in §2.1, tests 5, 14 and 15 | **Same figures as the plan**, from my own script. A meadow is 45, 48 and 51 across (least, median, most) and 29, 32 and 33 down. Its sky is 39 to 45 across and 23 to 27 down. A 30 × 17 screen at its middle is 0.98 sky at the least and 1.00 at the median. A grove's screen is 0.73 at the least and 0.88 at the median, a glade's 0.38 at the median. The limit "neck wider than the bands are deep" holds for all five rules (meadow 659 ≥ 64; pond 35 ≥ 16). |
| M2 open ground | §2.2 is m13 final; §1 gives the edge; old test 12 dropped | — |
| M3 reach | §2.1 step 4 puts `@` just inside the door; test 12 extends ReachTests and adds `AReachNeverStepsOnWater…`; lilies and reeds are health 0, so `Reach.Breaks` is false for them | — |
| M4 banks | §2.1 step 2 (depth by steps to any of eight neighbours) and step 5 (the guard); tests 5 and 6 | **No band in pieces, no ground feet stand on in pieces, and no innermost band in pieces, in 0 of 1,500 lays of each place.** |
| M5 moat | §3 (ground kinds of their own under the sky, one material), the refusal in §2.1, tests 4, 9 and 20 | Equal ranks draw no rim in `OpenTile`, as the plan says. Decals across the line are held by test 4. |
| M6 ambient | §7.2 (a wait for each sound, a scan, loudness by count, no voice gives way), tests 29 to 31 | Every tape fits `Most` × its shortest wait (wind: 3.0 ≤ 3.2). See N3. |
| M7 step 1 red | §7.1, §14 step 1, test 3 | — |
| S1 felt by chunk | Replaced by `Plan.FeltPlaceAt` | See M1 below. |
| S2 director | §6.3: the four spots, the places near, a cap that is the whole purse, `After = 120`, the m14 tests named (all exist in m14 under those names) | See S2 below. |
| S3 cost counted | §10 | See N2. |
| S4 the edge | §1, §9, §18; crowns sway | See part 5. |
| S5 the lab | §3.4 (trees measured first), step 14 | — |
| S6 tests | tests 15, 20, 25, 30 and 33 | Two contradict the plan's own numbers (S1 below). |
| S7 order | 19 steps; filmed by step 10; the cut after 14 | See S3 below. |
| S8 drops and lilies | §8, §3, tests 51 and 52 | — |

## 2. Where the planner did not follow the review

**Turf "seen further in" is not built: sound.** Decision 0023, a top seen half a tile in, is the owner's own choice.
Changing it is theirs to ask for. Offering half-a-tile turf as a mock-up, with the question "deeper?" in §18, is the
right way round. The fringe, the default, keeps the black frame away from full day without touching 0023.

**Bays along the outline are not built: sound for the fringe**, with one gap:
- The fringe is the place's own open ground all round. It is grass following round lobes, not the ditch lined with
  loose stones along straight sides that m13 dropped.
- **The gap:** if the owner picks black tops or turf, there is no fringe. The place then meets the cave with only m13's
  rectangle bays, which do not touch a round place at its diagonals, and M2's question comes back.
- §1 and `owner.md` should say that choosing either of those reopens bays along the outline. That is a line, not work
  now (N6).

## 3. M1. Felt from what was laid goes against the owner's rule; a way read from the tiles keeps the same timing (§5, §6.3, tests 25, 26, 46)

**What is wrong.** `Plan.FeltPlaceAt` makes a place felt where the plan laid it, and decision 0073 would amend 0060 to
say so. The owner asked for biomes felt from what is there, "Terraria-like". Decision 0060's principle is the same: the
census, never the map. Today the result would be the same either way, because no play can change ground (`Items`
places only walls and objects, and `Digging` never touches ground). But the rule would be wrong the day ground can
change (the guide's tile types already list dug and watered ground). It also makes `Play` worlds unable to feel or
draw a place (S2).

**Yes, there is a way read from the tiles.** It keeps the change at the sky's edge within 9 tiles. In the plan's
terms:

- **A gate underfoot.** `FeltRule` gains `Underfoot`: grounds by name, resolved into a flat bool array. A rule that has
  one counts at a tile only if that tile's own ground is in it, read once from the world, O(1); the census already
  holds the world (`Census.Lights` reads it).
- **Which place, from the tiles near.** One of two ways:
  - **(a) The census window, as m14 does.** It is cheapest. Its risk: the window is 3 × 3 chunks, so two kinds of
    place within about 48 tiles of each other can name each other's edge.
  - **(b) Recommended: `FeltOver.Near` with a `Reach` (6).** The rule's tiles are counted in the square of 13 × 13
    round the tile, read from the world chunk by chunk. That is only done when the gate has passed, so it costs
    nothing off a place. It is one pass for all the gated rules, about 340 reads, and allocates nothing.
- **The lines.** The same counts as the first plan, with these gates and ranks:

  | Place | Underfoot | Rank |
  | --- | --- | --- |
  | meadow (and the glade) | grass, sky-grass | 4 |
  | grove | grass, sky-grass, sky-petalfall | 5 |
  | skywell | grass, sky-grass, sky-silt | 5 |
  | pond | silt | 4 |

  The grove and the skywell outrank the meadow, because their rims are grass too. A meadow never holds petalfall,
  spring water or sky silt within 6 tiles of its own ground unless another place lies that close.
- **The timing, as the plan's.** The gate opens on the fringe's first tile. After the one-second hold (4.5 tiles) the
  name shows about a tile and a half into the sky. Going out, it shuts 3 tiles past the last sky tile, and the name
  changes about 7.5 tiles past it. Test 25 stands as written.
- **What goes.** `StructureKind.Feels`, `Laid.Wrote` and `Plan.FeltPlaceAt` are no longer needed. `BiomeRules` refuses
  a biome of places with no felt line or with no `Underfoot`, the opposite of today's §5. Decision 0073 amends 0060:
  a felt rule may be gated by the ground underfoot and counted near. §17 risk 10 goes.
- **`FeltNear`** reads chunk corners, so it skips gated rules. The plan already has it leave places to "the places
  near".
- **Tests.**
  - Test 26 becomes: every tile of a place's ground is felt as its place, and no tile off it is.
  - A probe over 30 seeds prints how many place tiles are felt as another place. It must be 0, or a few at fringes
    with the reason given.
  - `InterfaceCostTests` holds that a frame stood on grass allocates nothing.

## 4. Should fix

### S1. Two tests fail by the plan's own numbers (tests 33 and 30; §4.4)

- **Test 33**, "rises from under a fifth of full to over four fifths over at least 5 tiles". By §4.2 and §4.4 the light
  at the tiles' middles runs as follows:

  | Tile | Light |
  | --- | --- |
  | fringe, outer | 1/24 |
  | fringe, middle | 1/12 |
  | fringe, inner | 1/6 |
  | rim, depth 1 | about 1/3 (`Shade`) |
  | depth 2 | about 2/3 |
  | depth 3 | `Sun` × drift, at least 0.86 |

  So the light goes from under 1/5 to over 4/5 in 3 tiles, not 5, and the test fails as written. (The way `ShownAt`
  blends quarter points moves this by less than half a tile.)

  **Fix:** "from under a twentieth to over four fifths, over at least 5 tiles" (fringe outer to depth 3 is 5 steps).
  Keep "never more than two fifths from one tile to the next" (the steps are about a third) and keep the hard-edge
  mutation.
- **Test 30**, "one 20 tiles off is fainter and seldomer than one underfoot", and §4.4's "faint and seldom, then
  nearer and oftener". In §7.2 a sound plays once per wait whenever any tile in the scan gives it, so a place 20 tiles
  off is fainter but **not** seldomer.

  **Fix:** either let a line play on its turn only with the chance `min(1, count / Full)`, drawn from the soundscape's
  own source (then "seldom" is true and a lone tile is seldom as well as faint), or strike "seldomer" from test 30 and
  §4.4.

### S2. Test 46 needs a plan that `Play` does not have, and the film's world and path are not said (tests 33, 46; §6.3)

- **Test 46** asks for "a `TestTables` world with a meadow and with a pond, `Play.Spawning()`". But `Play` is a world
  made by hand (`Play(TextMap map, …)`), and §5 says "a world made by hand has no plan and no places felt". The aimed
  try draws from `Plan.PlacedIn`, so it cannot fire there either. **Fix**, either of:
  - play test 46 in a planned session (`NewGame.Start(seed, tables: TestTables…)`), which exists, with its spawning
    on; or
  - with M1's tiles, aim from the tiles too. Among the chunks in the band's square whose census counts of a waiting
    place line's `On` grounds are above 0, draw one. Then draw `n` under that count and take the n-th such tile in
    reading order: at most 256 reads, and the try always lands on its ground. This also works in `Play` worlds, and
    plans no plot in the director's turn (N4).
- **Test 33 and step 10** say "a walk into a meadow and out" but not which meadow or by what path.
  - A ring meadow's door may stand behind rock: `Joining` roots it when no bend goes clear.
  - Its second door may be on a side next to the first, not across from it.
  - `/go meadow` lands in the doorway, inside.

  **Fix:** name the world (a `TestTables` plan whose meadow has both doors joined, or the first game seed in which
  ReachTests walks to both doors) and the path: from 15 tiles out along the first door's way, to the middle, and out
  by the second door, with `Hands` turning where the doors are not across from each other.

### S3. Step 14 is several hours (§14)

Step 14 holds all of the following:
- the new parts and running the Python;
- `Subjects.Places.cs`;
- the edge sheet, from three plans;
- lighting the lab's screens with the game's own `LightField`, pixel by pixel through `ShownAt`;
- the art round itself, pinned and logged;
- the film made again.

Split it into three:
1. Parts and measures (trees, grass and water), the Python run, and the log.
2. The places sheet and the edge sheet, lit by `LightField`.
3. The round, put right, pinned, with the film made again.

Steps 4 (four places, two versions, goldens, shares, `PlotTests`, the floors in `StructureTests`) and 9 (a table, the
scan, eight recipes, `MixCounters`) are long too; they can stay if the builder logs their halves. The cut after 14
(after 16 once 14 is split) is sound: the first pull request holds look, light, sound, song, film and the art lab,
which is everything the heart is judged by.

## 5. The default edge (S4): a fringe of three tiles of unlit grass

It fits the art rules:
- **Light.** The fringe is ground painted in full light. Daylight's bounce darkens it to 1/6, 1/12 and 1/24 and then
  nothing, and the dark is the light's multiply, not paint. So "pure black only for what is not seen" holds, as for
  any unlit floor, and no black top stands beside full day.
- **One material.** Grass and sky grass are one material, so no rim is drawn between them, and grain and decals run
  across.
- **Rank.** Grass (7) bulges over loam (4) with its own edge tone, as any ground does.
- **Rays** cross the near-black fringe as light added in the halo pass, as halos do.
- **The reference.** It matches the owner's 05-lit-meadow, which falls off "into dark grass".

The two other edges keep the rules too:
- **Black tops.** Sky grass meets the rock. The rock is lit by `Quarter` and `Compose`, its top is seen half a tile in
  and then fades through `Gloom`, as rule 7 and decision 0023 ask.
- **Turfed rock.** It is a wall look of tones only (stones in `Leaf`), as "a stone is of the kind of wall its middle
  is in" asks. Only a wall band on the outside is allowed, and the way in is cut through it.

Two small things are in the nits: "one band line each" is one line of the definition rather than one band (N6), and
nothing tests that turfrock stands off the grass beside it (N7).

## 6. Nits

- **N1 (§4.3).** "At the skywell, two or three rays over the pool are the shaft of light" is no longer so. With the
  bands of §9 the rim is the outer edge of the sky grass, two or three tiles from the pool, and a ray goes up the
  screen over the fringe, away from the pool. Say the rays stand at the skywell's north rim, or drop the sentence.
- **N2 (§10, test 16).** The guard can flood once for each try, and a blocking thing has up to 8 tries. So the true
  bound on laying a place is rectangle × (3 + 8 × the blocking things), not × (3 + the things). Say the bound truly,
  or count floods. In practice it is about one flood a tree.
- **N3 (§7.2, test 29).** "No voice gives way" does not allow for a take's `Stray`. A pitch strayed down plays longer
  (wind's 3.0 s tape at −2 semitones is 3.37 s, over 2 × 1.6). Either the bound takes the slowest rate, or ambient
  sounds stray by nothing.
- **N4 (§6.3).** `Plan.PlacedIn` over the band's square may plan plots in the director's turn just after an opening.
  Count that as `StructureAt`'s planning is counted in `SpawnCostTests`. This goes if the try is aimed from the census
  (S2).
- **N5 (§3.4, test 38).** If `Look.CrownsSway` is a constant, a test cannot turn it off. If it is a static the test
  sets, it breaks guide §2 rule 5. Pass it to `ObjectFrame`, or drop the clause "with it off".
- **N6 (§1, §9).** Black tops are "the same rule without its first band, radii 3 less": one line of the definition,
  but two numbers in it. Add the line from part 2: picking black tops or turf brings back the question of bays along
  the outline.
- **N7 (§3.2).** Turfrock's top in `Leaf` tones is "darker than grass so that it stands off it", but
  `AWallStandsOffTheGroundOfItsOwnRock` checks only against loam (its `Under`). Extend it to the ground a wall band is
  laid beside in its place, or check turfrock against sky grass in test 42. Also: the heading still says m14 is at
  8520654; it is done at 00a8e4f.
