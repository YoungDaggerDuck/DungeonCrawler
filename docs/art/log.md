# The rounds

Each round of work on the art: what changed, what the lab said, what was seen. A round is numbered by its pin
(`scores.json`). Newest first.

## Round 31: the enemies of the wide world (2026-12-31, pinned)

Small bats, five of the dead and nine goblins (decisions 0256 and 0257), sculpted on the bones of the little folk, each chosen by the owner from several rounds ("Really good!", "This is amazing!"), and since tonight seen from six sides (0261). They are of bone, leather and iron, and so have less strong
colour in them than the references' creatures: the measure `colour` gives the rattler, the old guard and the goblin nothing, and the group falls from 0.96 to 0.91. All other measures stand: no outline, hard edges, light from the upper left.

## Round 30: walls with depth (2026-12-28, pinned)

Every rock built one way (decision 0188): fronts eighteen rows high, six rows of top over each, the top always the lighter, black within by steps, and shapes of its own to each rock: upright stones, earth, dripstone, ledges with moss or ash on them, the coast's cream edges, turf. Chosen by the owner over an evening of
pictures (`docs/work/m26-metal/progress.md` has all of his words), and lit since by a light that knows where it comes from (decision 0190), which no picture of a wall shows: `build/shots/walls/` has each by torchlight.

The `terrain` group falls from 0.99 to 0.96. The references' walls were what the old flat ones had been matched to. Where the new ones differ on purpose it is shown and not scored: how busy a front is (he chose the calmer), how straight the edge of a top runs, how much of a block is top (he wanted fronts taller), and the dark seam in a small top. A front may
repeat a little more from tile to tile than a floor, for its blocks are about a tile broad.

## Round 29: the caves' plain grounds (2026-12-27, pinned)

Earth, stone, rimstone, loam and ash drawn anew as the owner chose them of three rounds of mock-ups (decision 0174, `tools/mockups/grounds.py`, `docs/shots/m24/grounds-now-and-new.png`): each with a character of its own and one thing it says, in half steps
of tone, with patches in it and curved edges close to the tiles. They are calmer than the references' floors on purpose ("coherent and smooth/fluid enough like our beaches and meadows"), so how busy a floor is (`grain`, `specks`, `details`) is shown for them
and no longer scored. The rule that no surface repeats from tile to tile found that the ash's curves, at a slant of 31 to 73, lay a tile along where they had lain: they run at 26 to 73 now.

## Round 27: the owner's broadleaf and birch (2026-12-19, pinned)

The owner chose the meadow's trees from mock-ups worked from a picture licensed to them (decision 0090,
`docs/art/licensed/`): a broadleaf in ten designs and a birch in nine, with three golden birches, drawn in code from
`ObjectArt.Trees.g.cs`. The meadow and the glade grow these alone, each kind to a side of the place. The `owner` group
falls from 0.74 to 0.68: the meadow's tree is still measured against the owner's old drafts of a meadow, which their
choice has moved away from; the licensed trees keep every rule of what stands but `no-ink-outline`, whose near black
their darkest green counts (`Subject.Licensed`).

## Round 25: lighter and more open, as the owner's first picture (2026-12-18, pinned)

The lead, by eye, with the builders stopped by their weekly limit, against the owner's first picture for the overall
look: our screen was too full and too dark (twice their trees, `canopy-share` 43 % against their 18 to 25), a broad
band of shade lay across open grass where no tree stood, the grass was less green than theirs, and the pool had a dark
dashed rim.

- **Fewer trees and bushes** (generation version 87): broad trees five or six a meadow and a little further apart,
  birches five to seven, spruce stands three or four, golden stands two or three, about half the bushes, in the open
  and on the fringe. A meadow holds 21 to 36 trees, 27 on the mean (it was 24 to 50); a screen is as dark under its trees as
  theirs: `canopy-share` 23.5 %.
- **Shade over bare grass is faint**: the passing cloud takes a tenth of the day at most (it was nearly a quarter) and
  the standing shade a fifth, in patches a tile or two across (it was three tiles and two fifths). Shade over bare
  grass in round 24 read as bands cast by nothing. The pools of light are now the trees' own shade, a little deeper
  (`ArtLibrary.ShadeDeep` and `ShadeLight`, 158 and 102, from 150 and 95), and the rays: a whole screen is 1.93 by
  `pool-contrast`, inside the owner's 1.86 to 2.68, and the art lab's test now holds that. Bare lit grass alone is 1.54
  (it was 1.84 to 1.93).
- **Brighter grass, of more contrast**: a yellower, brighter ramp (`Palette.Meadow`), its two top tones held under the
  lab's line of bright so the clover's lights stay as few as theirs; its body's darkest tone is its ramp's second (a
  tone of its own before, lifted between two steps), so stretches of our grass have the contrast theirs have
  (`tone-spread` 0.18 and 0.09, scored 0.84 and 1.00; round 24's scored 0.28 and 1.00). Grass of noise still scores
  well under ours (`GrassOfNoise`).
- **The pool**: no glints in its edge and no stones in its bank; a step of the grass's green from the bank in, its
  reflection, then its body; under a north bank a soft bank of earth that wanders.
- Not changed: the trees, the flowers, the animals, the light's colours.

| Reading | Round 24 | Round 25 |
| --- | --- | --- |
| owner (group) | 0.78 | 0.79 |
| A screen's `lit-brightness` | 90 | 101 (theirs 87 to 103) |
| `bright` | 5.4 % | 6.0 % (theirs 4.9 to 5.7) |
| `canopy-share` | 43 % | 23.5 % (theirs 17.5 to 24.6) |
| `pool-contrast` | 2.16 | 1.93 (theirs 1.86 to 2.68) |
| grass b, c `tone-spread`, scored | 0.28, 1.00 | 0.84, 1.00 |

**Left as it is, knowingly.** `bright` is a little over theirs: their pictures' brightest greens are the tops of their
trees, ours a share of the clover. Lowering the clover's lights further made the grass flat.

## Round 24: gold shafts, an oval pool, a mask of bone, the day brighter, flowers of every colour (2026-12-18, pinned)

The new builder, by eye, on the lead's five checks after review 4, against the owner's two pictures (the second "has
better coloring") and the study.

- **The shafts** read grey-khaki: a pale gold added over the deep green under the rim sums to khaki. A ray is now
  (255, 180, 70) at a peak of 52, its pool (255, 198, 96): amber columns, warm pools.
- **The open meadow** was a fifth darker than the owner's (the median green 0.41 bright against their 0.52;
  `lit-brightness` 82 against 87 to 103), and `canopy-share` counted the shaded grass as trees. The cloud's shadow and
  the standing shade now lie over part of the ground only, the standing shade deeper: most of it is in full sun, the
  shade darker where it lies, as in their pictures. `lit-brightness` 90, `bright` 5.4 % (theirs 4.9 to 5.7),
  `pool-contrast` 2.16.
- **Flowers of every colour**: half as many again, the rarer colours strewn first, so a screen shows pink, violet,
  magenta and peach among the white and yellow, as their second picture does (`bloom-share` 0.6 to 1.3 %; theirs 1.1
  to 2.6). Generation version 86.
- **The pool** is weighed over five tiles each way: an oval, with no notch where its rows step; from the bank in it is a
  step darker, so nothing pale rings it.
- **The leaf creature's face** is a skull of bone under a hood of leaves: from the side a brow, a socket high at its back
  and a snout running forward, shaded at its foot and tip; from in front a brow wider than its snout, the socket high on
  one side. Before, a round plate with the hole in its middle read as an eye.
- Not changed: how a place ends; the trees' number (the lead's, round 23). `canopy-share` is still 43 % against their
  18 to 25: twice the trees on a screen closer in than theirs.

| Reading | Round 23 | Round 24 |
| --- | --- | --- |
| owner (group) | 0.77 | 0.78 |
| A screen's `lit-brightness` | 82 | 90 |
| `bright` | 3.3 % | 5.4 % |
| `bloom-share` | 0.6 % | 1.3 % |
| `pool-contrast` | 2.08 | 2.16 |

## Round 23: pools of sun, twice the trees, a capsule pool, the animals beside the owner's (2026-12-18, pinned)

The lead after review point 4, and review 4.

- **The day lies in pools**: standing shade in patches some three tiles across (`Daylight.Dapple`), a stronger cloud,
  a margin a tile wider and deeper, rays of warm gold landing in brighter pools, a deeper dappled shade. The lab's new
  `pool-contrast` reads a screen of ours at 2.08 (the owner's two: 2.04 and 2.50; before, about 1.7) and `shade-hue`
  at 29° (theirs 25° and 37°).
- **Twice the trees and bushes**: 32 to 50 trees a meadow. The screen is darker for it: `lit-brightness` 83 (the
  owner's 87 to 103) and `bright` 2.9 % (theirs 4.9 to 5.7), which is most of the group's fall with the nine new
  matches of the animals.
- **The pool** is a capsule, with no notch and no pale rim; the lab paints the game's own.
- **The leaf creature** drawn again: a mask, not an eye.
- **Pinned by eye**: the lead asked for the density and the contrast, and the sheets beside the owner's two pictures
  and the study read nearer than round 22's. Owner 0.82 to 0.77.

| Reading | Round 22 | Round 23 |
| --- | --- | --- |
| owner (group) | 0.82 | 0.77 (nine new matches; a darker screen) |
| A screen's `pool-contrast` | about 1.7 (review 4's probe) | 2.08 |
| The owner's parts with ours beside them | 30 of 41 | 41 of 41 |

## Round 22: lime clover, pads in groups, and the meadow's light (2026-12-18, pinned)

Review 3 (S1, S2, S4) and step 13.

- **Grass**: the clover's sunlit leaflets reach the ramp's lime, and the darkest body tone is a more saturated green
  (`#3a8230`): the reviewer measured lime at 4 % of our grass against the owner's 11 %.
- **Pads** are strewn in groups of two to four; **pebbles** are rounded stones in twos and threes.
- **The light** (decision 0085): green shade at the rim, the day in pools, dappled shade under trees, long shafts that
  land in warm pools, amber caps on the fringe. Seen on `light.png` beside the study, and in the walk's stills.
- **The pool is in the lab now**, beside the owner's three parts of their pond. They score nothing on `tone-spread`
  (0.65 to 0.86 off): the owner's parts hold bank, flowers and grass round the water, ours are mostly water. That is
  the fall in the group, 0.84 to 0.81, and it is pinned as measured so that the pool is held from here.

| Reading | Round 21 | Round 22 |
| --- | --- | --- |
| owner (group) | 0.84 | 0.81 (three new matches) |
| terrain | 0.98 | 0.98 |

## Round 21: a round pool, and cleaner grass (2026-12-18, pinned)

The lead, on `meadow-pool.png` after review point 3: the pool a blocky plus with a pale rim like an outline, its pads
rectangles in rows; the grass a little blotchy, its dark patches like dirt.

- **The shore is drawn round** (`WaterLook.Round`): a pixel is water where the water's tiles weighed round it come to
  half. A first try had the measure 18 times too steep, so no shallows and no cut showed: the whole pool was its deep.
  Scaled to a pixel a pixel, the pool has its earthen lip along the north, shallows, and a darker middle between the
  pads.
- **No pale rim**: the line at the bank is the water's own tone, with a short stroke of light on one stretch in five.
- **Pads** are round, of three sizes, three or four in a loose group; three designs of six carry a pink lily.
- **Grass**: its darkest tone lifted to `#3f7b35`, between two steps of the ramp, and fewer small dark blotches
  (`Blotches` 120 to 90). The lie of the land is kept.
- **The score falls for it, and the round is pinned by eye**: grass against B's `tone-spread` 0.16 to 0.33 off, since
  B's grass has darker darks than the lead wants of ours; the screen's `bright` 0.86. Owner 0.86 to 0.84.

| Reading | Round 20 | Round 21 |
| --- | --- | --- |
| owner (group) | 0.86 | 0.84 |
| terrain | 0.98 | 0.98 |

## Round 20: the pool (2026-12-18, pinned)

Step 12. Pool water in a teal sampled from the owner's second picture (its body about `#36757e` in art tones, its deep
`#274d56`), a pale line at the bank, a cut of earth with stones under the north bank, lily pads, reeds at the bank.

- **The shape took three tries**, each seen on the meadow sheet: corners cut two tiles square; then a spike of water a
  tile wide at each end; then four rows with the outer two a tile shorter, which reads as a pond.
- **Left as it is, knowingly**: the shore is squarer than the owner's, whose bank wanders. Put to the reviewer.

| Reading | Round 19 | Round 20 |
| --- | --- | --- |
| owner (group) | 0.86 | 0.86 |
| terrain | 0.98 | 0.98 |

## Round 19: the meadow filled by rule (2026-12-18, pinned)

Step 11. No picture changed; the screen did. The meadow's screen now holds logs, boulders with pebbles, ferns and
mushrooms by the trees, leaf clumps, and flowers in patches of one colour with open grass between (generation
version 82). `bloom-share` of the screen is 1.59 % (the owner's screens: 1.11 to 2.57; ours was 0.92, sprinkled). Pinned
so that the screen's score is held as it now stands; owner 0.85.

## Round 18: flowers in clumps, a colour a kind (2026-12-18, pinned)

Step 9. The lead and review 2: ours were one small bloom at a time, colours mixed; the owner's are clumps of several
blooms, each patch one colour.

- **A clump** is five to seven blooms three or four pixels across, lit on the upper left with a heart of another
  colour, on short leafy stems; six designs laid by rule. A first try had long dark stems that read as a row of pins;
  shorter, in a middle green with pale leaves at the foot, the blooms are what is seen.
- **Six colours and blue spikes**, each a kind (decision 0087), so four more of the owner's parts have ours beside them
  (pink, magenta, peach, blue).
- **The group's score falls for it**: 0.87 to 0.85. The four new matches score low on `tone-spread` (pink 0.73 off,
  peach 0.42, magenta 0.46): the owner's parts hold their setting too (a trunk, a bush, shade), and ours stand on
  plain grass. By eye the clumps are far nearer than the single blooms were, so the round is pinned at what is now
  measured, as round 15 was when the trees joined the screen.

| Reading | Round 17 | Round 18 |
| --- | --- | --- |
| owner (group) | 0.87 | 0.85 |
| The owner's parts with ours beside them | 23 | 27 (11 not yet painted) |

## Round 17: undergrowth and stones, a bushier spruce, a birch of lumps (2026-12-18, pinned)

Step 8 and review 2's notes on the look (S8, S9).

- **The bush**: five lumps by the crown's painter, 24 by 19, two of five designs in white or pink bloom.
- **The boulder**: a warm grey-brown (`Palette.Fieldstone`, hue about 72° where the cave's stone is 240°), lit from the
  upper left, moss lying on it in patches by a lattice (16 to 24 % of it); two single stones and two clusters.
- **Tall grass** in the meadow's own tones; **pebbles, mushrooms, a leaf clump** and the stubble kinds, flat, a handful of
  pixels each.
- **The fern** took four tries. Fronds drawn as a stalk with leaflets a pixel either side read as dotted lines; rows of
  light and dark read as a comb; widened along the screen's rows, a leaning frond had no breadth at all, and its shaded
  side was the grass's own tone and vanished. It is whole blades now, as broad across their own line as anywhere, in
  the canopy's two lightest tones, toothed in outline and ribbed a tone down every third step.
- **The spruce**: eight or nine tiers, a rounder outline, hems uneven and bushy, bough tips lit, a dark band under each
  tier (97 % of what lies under a hem in shade, the whole top edge lit).
- **The birch**: separate lumps up a white trunk, boughs showing between.
- **The lab**: `broad-light` for a screen (ours 0.47; the owner's 0.34 and 0.60); grass of plain noise scores worse than
  ours on the grass's own readings (9.50 against 11.39), and a test holds it.

| Reading | Round 16 | Round 17 |
| --- | --- | --- |
| owner (group) | 0.85 | 0.87 |
| terrain | 0.98 | 0.98 |

## Round 16: the lie of the land, and a spruce with lit tops (2026-12-18, pinned)

The lead, on `meadow.png` after the trees stood by rule: the clover read as one even carpet, where the owner's grass
has broad, soft light and dark, the clover showing more in some places than others; and the spruce's ribs were faint.
(Round 15 pinned the screen with its trees and changed no art.)

- **The lie of the land** (`GroundLook.Lie`): one lattice some five tiles across gives hollows a tone down and, more
  rarely, drifts a tone up, under the swaths. A first try eight tiles across put a whole screen in one drift, as
  bright as the owner's sunniest patch all over (lit brightness 118 against 87 to 103); smaller, with hollows broader
  than drifts, a screen now shows several of each (104).
- **Clover in places**: `Thick` 106 to 120, so about half the grass has none and the drifts are clear patches (15 %
  of all grass is clover, where it was 19 %).
- **The spruce**: each tier's top three rows lit, its hem three rows dark and the tier under it shaded for three; its
  body darker with ribs two tones up on the left boughs and one on the right; no tier square on the one under it.
  (Symmetric tiers broke the lab's rule against mirrored halves, 60 to 67 %; they are 41 to 52 % now.)
- **The lab**: `texture-off` measures a stretch of ours the size of the owner's part. Over our whole stretch it read
  the lie of the land as coarse texture (1.72 off A's), which a part a tile and a half high cannot show. Over the same
  reach ours is 0.05 off A's, where round 13 read 0.61.

| Reading | Round 14 | Round 16 |
| --- | --- | --- |
| owner (group) | 0.85 | 0.85 |
| Grass's texture against A's, over A's own reach | 0.61 off (over ours) | 0.05 off (1.00) |
| Grass `tone-spread` against B's two | 0.43, 0.06 | 0.16, 0.06 |
| A screen: brightness of what is lit | 106 | 104 |
| Painting a chunk of grass, against clay | 1.7 to 3.3 times by the run | 3.4 times (bound 5) |

## Round 14: birches, spruces and the young (2026-12-18, pinned)

Milestone 17, step 5. The meadow's other trees, each set beside the owner's in `owner.png`.

- **Young tree**: six lumps a step lighter than the broad tree's, two tiles across; two of four designs bushier and
  in the broad tree's own tones. First pass: 22 across, a twig with a tuft; widened to 30.
- **Birch and golden birch**: one painter, one set of shapes, two ramps. First pass: four small lumps far apart on a
  post, a lollipop; now five lumps that overlap into a tall crown with the white trunk and its marks showing below
  and between. In `Canopy`, not a step lighter: lighter read pale beside the owner's.
- **Spruce**: tiers from a point, each a skirt from half its hem's width, ending in points that droop at the ends, in
  the shade of the tier over it for two rows and lit along its own top; ribs along the boughs. First pass: stacked
  narrow triangles with level stripes. Darker in its body on the second, as the owner's are the darkest thing there.
- **The stump**: a first picture, a level cut with a ring over a drum of bark; its own after the owner's at step 10.

| Reading | Ours | Theirs |
| --- | --- | --- |
| Spruce: mean brightness of needles, against a broad tree's leaves | 83 to 89 | 108 |
| Spruce against B's: `palette-away` | 8.0 of 441 (1.00) | |
| Golden birch against B's: `palette-away` | 27.6 (0.67) | |
| The stump against the owner's: `palette-away` | 6.5 (1.00) | |
| owner (group, with eight more things beside theirs) | 0.85 | |

**Left to do, knowingly:** the golden birch's golds are paler and less orange than B's glowing stand, which is lit by
its own light in a dark corner (step 13); the spruce's ribs are fainter than the owner's fans of needle.

## Round 13: review 1's eye, the lab made to see form, and the owner's word that the grass holds no flowers (2026-12-18, pinned)

Review 1 (`docs/work/m17-meadow-art/review-1.md`) looked at rounds 10 and 11 beside the owner's pictures and found the
lab blind to form (S1): a crown lit from the lower right scored better than ours, and noise scored as grass. And the
owner said that what grows is in the grass, not part of it (decision 0086).

**The lab.** Three matches that see form: `light-side-off`, `lump-scale-off` (the scale of the texture inside a
thing's shape) and `texture-off` (a stretch of grass against A's, whose form we follow). `texture-scale` is shown
only. A test holds that a thing lit from the other side, a crown of noise and grass of noise each fail theirs. So the
group is not what it was, and its number is not to be read against round 12's.

| Reading | Round 12 | Round 13 |
| --- | --- | --- |
| owner (group; other matches now) | 0.87 | 0.86 |
| The tree's lit side against theirs (a, b, c) | not scored | 0.02, 0.04, 0.09 off (1.00 each) |
| The tree's lumps and leaves against theirs | not scored | 0.15, 0.19, 0.18 off (1.00 each) |
| Grass's texture against A's | not scored | 0.61 off (0.51): ours 1.5 pixels, A's 0.9 |
| Grass `tone-spread` against B's two | 0.07, 0.15 | 0.43, 0.06 |
| A screen: brightness of what is lit, share bright | 103, 5.1 % | 106, 5.2 % |
| The two designs most alike, by what both cover | 0.90 | 0.86 |
| Painting a chunk of grass, against clay | six times loam (review 1) | 1.7 times clay |

**The crown** (S9, S2): its mass is leaves laid like scales, so a cap of light is several pale leaf shapes and no
lump is a smooth puff; the crown is lit as a whole, bright at its top and sinking to blue-green below; the fork
begins well under the crown and its boughs are seen; the roots are wedges; the blades at its foot are few and dark.
Six designs of their own proportions out of three crowns (a dome, a wide one, a tiered one) where there was one
silhouette six times.

**The grass** (S10, S3, S6, decision 0086): no flecks, for good; clumps of clover of six shapes, three to seven
across, each with a leaflet in the sun and one away from it; small patches of light as well as of shade between the
drifts, and more grain and blades, over a body whose four tones lie wider apart; bare earth as bright as the grass and
warmer, a third as much of it on a fringe, so that a patch is a worn place and not a pit; fallen petals lie on the
grass itself, with no edge of blades between grass and grass.

**By eye** (`owner.png`, `meadow.png`, `build/shots/meadow/grass.png`): the crown reads as leaves, the six trees as
six trees, the grass as clover on a living lawn. **Still off, knowingly:** our grass is coarser than A's dense carpet
and far finer than B's brushwork (`texture-off` 0.51); one stretch of ours beside B's has less contrast than theirs;
the tree's shade is still an oval under its foot (step 13 makes it the crown's own dappled shade).

## Round 12: the second picture's colour, kept vivid (2026-12-18, pinned)

The owner's words decide whose colour: "First attached image for overall look - second has better coloring." Round
11 had gone towards the first picture's greens; the lead corrected it. Round 11's form is kept whole.

**Why the second picture's colours had read grey on ours.** Not the colours. Sampled again in its lit middle, B's
grass is the same wherever it is taken (its middle `#609737`, 63 % saturated, against the first picture's 80 %):
- B is a picture of **contrast**: a quarter of its lit ground is a deep blue-green shade (`#275229`, hue 122) and a
  tenth a warm yellow-green (`#a6c259`, hue 75). Rounds 9 and 10 laid its middle tones flat all over, with a dark end
  that was a grey blue (`#2a4b35` in white light, 44 % saturated). Middle tones with no deep shade and no warm light
  beside them are olive.
- The crown's ramp had B's yellow glints, but the painter spent nine tenths of a crown on its two middle tones.
- Laid flat, B's *lit* tones are as wrong the other way: the first try of this round put its sunniest patch over the
  whole screen (lit brightness 116 against the owner's 87 to 103; 7.9 % of the screen bright against 4.9 to 5.7).

So: the body of grass is B's middle tones, a little more saturated than its mean (62 to 66 %); clover and the sun
are its warm yellow-greens; shade is its deep blue-green; and a crown goes from that shade to B's yellow-lime
(`#b8d03c`) on each lump's cap. `Bark` is B's redder brown.

| Reading | Round 11 | Round 12 |
| --- | --- | --- |
| owner (group) | 0.87 | 0.87 |
| Grass against B's two: `palette-away` | 18.0, 17.5 of 441 (0.87, 0.88) | 5.1, 4.1 (1.00, 1.00) |
| Grass against B's two: `palette-missed` | 19.2, 19.3 (0.85, 0.85) | 7.6, 8.9 (1.00, 1.00) |
| The tree against B's: `palette-away`, `palette-missed` | 21.4, 22.0 (0.80, 0.79) | 12.5, 15.9 (0.99, 0.92) |
| A screen: brightness of what is lit, share that is bright | 100, 4.76 % | 103, 5.1 % (theirs 87 to 103, 4.9 to 5.7 %) |
| Grass `tone-spread` against B's two | 0.02, 0.12 off | 0.07, 0.15 off |
| The tree's `tone-spread` against B's | 0.30 off | 0.33 off |

**By eye** (`meadow.png`, ours beside B): the grass is B's grass, warm and rich, and no longer the first picture's
emerald; the tree's caps are B's yellow-lime over a deep shade. **Left for the light** (step 13): B's tree stands
lit against a dark wall and in pools of sun, so its contrast is still a third more than ours.

For the owner: a strip of grass and a tree in each picture's colouring, in `owner.md`, to confirm.

## Round 11: the tree and the grass beside the owner's, by the lead's eye (2026-12-18, pinned)

Milestone 17, between steps 3 and 4. The lead set `owner.png` and `meadow.png` beside the owner's pictures and said
what the eye saw: our greens a muted olive where theirs are vivid; our crown jagged, all small leaf points, where
theirs is a few big round lumps with a bright rim on each and dark pockets between; our trunk thin, straight and
dark; our shadow a grey-olive oval where theirs is a deep green shade; our grass light olive and speckled like
noise, where theirs is a deep green with clover in distinct rounded clumps and darker gaps between.

| Group | Round 10 | Round 11 |
| --- | --- | --- |
| terrain | 0.98 | 0.98 |
| creatures | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 |
| owner | 0.84 | 0.87 |

| Reading | Round 10 | Round 11 | Theirs |
| --- | --- | --- | --- |
| A screen of meadow: brightness of what is lit | 104 and over (0.47) | 100 (1.00) | 87 to 103 |
| A screen of meadow: share that is bright | 0.87 | 4.76 % (0.91) | 4.87 to 5.73 % |
| Grass: `tone-spread` against B's two | 0.00, 0.28 off | 0.02, 0.12 off | |
| Grass against A's (shown only): `palette-away`, `tone-spread` | | 8.5 of 441, 0.22 off | |
| The tree against A's two (shown only): `palette-away` | | 9.7, 12.3 of 441 | |
| The tree: `shape-overlap` (A's two, B's one) | 0.79, 0.79, 0.75 | 0.87, 0.85, 0.79 | |
| The tree: `light-side` (A's middle tree) | 1.23 | 1.36 | 1.34 |
| The tree against B's: `palette-away`, `tone-spread` | 0.96, 0.94 | 0.80, 0.60 | |
| Grass against B's two: `palette-away` | 1.00, 1.00 | 0.87, 0.88 | |

**What changed.**
- **The ramps.** The owner's two pictures were sampled again. The first's greens are 65 to 82 % saturated, the
  second's 47 to 68 %; ours had been the second's, to the number, and flat on our grass and crowns they read grey.
  `Meadow`, `Canopy` and `Bark` now lie between the two, nearer the first: a deep green in the shade, a bright green
  in the middle, a yellow-lime in the light. The crown's upper tones were then lifted to the owner's own spread of
  brightness (their crowns: a quarter under 66 of 255, half under 90, a quarter over 126, a tenth over 158).
- **The crown.** Eleven lumps where there were thirteen, bigger and rounder; each leaf ends in a round, so a lump's
  outline is gently scalloped and no longer spiked; **every lump has a cap of light of its own** on its upper left
  (the light fell on the top of the tree alone before, and the lumps below were one flat green); four rows of shade
  under a lump for the pockets. Shares of tone: 39 to 45 % in tones 0 to 2, 31 to 38 % in tones 4 to 6.
- **The trunk.** Twelve wide where it was ten, flaring to twice that over eleven rows, three boughs forking into the
  crown, in a warmer bark. A first bark was paler than the owner's; it was taken down to theirs.
- **The shade.** A deep green oval, 62 by 22, in place of the ink's plum, 46 by 16 (`Picture.ShadowTone`).
- **The grass.** A deeper, saturated body with a wider spread of tone; clover as rounded clumps of five pixels by
  four in cells of six, thickening fast inside a drift so that clumps lie side by side, and **the grass between them
  a tone down**, the owner's dark gaps; flecks two in a thousand where they were five; less grain, fewer blades.

**The passes, and what the eye said of each.**
1. The ramps alone: the tree no longer grey, but its lumps still one flat green under a pale top.
2. Round-ended leaves, eleven lumps, the stouter trunk, the green shade: a rounder tree, but stacked like pancakes.
3. A cap of light on every lump, then moved from the lump's upper-left rim towards its middle: lumps at last.
4. Clover at three tones over its body, in clumps of six by five: big pale hearts scattered on a lawn, and the share
   of the screen that is bright went past the owner's (7.5 % against 4.9 to 5.7).
5. Clover back to two tones over, smaller, in denser drifts with darker grass between: clumps on rich grass.

**What the lab said that the eye had missed.** That the first deeper grass had lost its contrast (the spread of
brightness in a stretch of ours was 34 of 255, the owner's 49 to 64): it was richer and flatter. The dark gaps and
the wider body brought it back (0.02 and 0.12 off B's two).

**What it cost, knowingly.** The lab scores colour against the owner's second picture, the one they called better
coloured, and by that our colour is further off than it was (the rows above: 0.96 to 0.80 for the tree, 1.00 to 0.87
for grass), while against the first it is within the lab's "same" (under 12 of 441). The tree's contrast against B's
is lower too: its tree stands lit against a dark wall, and ours on bright grass until the meadow has its light
(step 13). Which picture's colour the owner wants is theirs to say, and is asked in `owner.md`.

## Round 10: the broad tree (2026-12-18, pinned)

Milestone 17, step 3 (decision 0078). The meadow's tree in leaf repainted to the owner's: four tiles across, a crown
of thirteen lumps on a trunk that flares and forks, six designs grown by rule.

| Group | Round 9 | Round 10 |
| --- | --- | --- |
| terrain | 0.98 | 0.98 |
| creatures | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 |
| owner | 0.70 | 0.84 |

| The broad tree beside the owner's | Before | Now | Theirs |
| --- | --- | --- | --- |
| Width, height (A's middle tree) | 31, 41 | 68, 72 | 72, 71 |
| `shape-overlap` (A's two, B's one) | 0.21, 0.20, 0.20 | 0.79, 0.79, 0.75 | |
| `light-side` (A's middle tree) | 1.25 | 1.23 | 1.34 |
| `tone-spread` against B's tree | 0.64 of theirs off | 0.13 | |

(Corrected after review 1, M1: this table first held readings from a pass before the last two, which overstated the
round. These are the pinned run's.)

**The passes, and what the eye said of each** (`owner.png`, the tree rows; `build/shots/places/trees.png`):
1. The plan's rule as written, a round lump with leaf points along its underside: the right size and a crown of
   lumps at once, but flat and pale, stacked like hedges, its mid green the grass's own. The trunk was a post.
2. A light over the whole crown (a lump up and left stands in the sun, one down and right in the crown's shade), a
   deeper underside, the dark inside of the tree where lumps leave a gap, a stouter trunk with longer roots and a fork:
   a tree, but its lumps still flat discs beside the owner's leafy clusters.
3. **Each lump a rosette of eight leaves** round a lit middle, turned one of three ways, each leaf its own length
   with a rounded point, creases between: this is what the owner's second picture draws, and it is the pass that made
   ours read as theirs. Three rows of shade under each lump for the dark between.
4. Designs grown by rows of their own left a dark hole in the crown's middle. They are grown from the two proven
   crowns now: laid the other way round, stretched, every lump moved.
5. The edge towards the light a step up wherever it is not in deep shade (it was only where the lump was already
   lit): 63 to 84 % of the upper-left edge is tone 3 and up; all of the lower-right edge is tone 0 or 1.

**What the lab said that the eye had missed.** The shares of tone: the first rosettes were 53 to 55 % shade and one
grown design 39 % light. They are 47 to 53 % shade and 25 to 30 % light now (the owner's: about 45 and 20).

**Left as it is, knowingly.**
- Ours is a little darker and has fewer middle tones than the owner's (about a fifth of a crown, where theirs has a
  third). At the game's size it reads as leaf; the owner may want it softer.
- The owner's lumps are rounder clusters with a brighter heart; ours are rosettes all of one make. A second kind of
  lump is a round to come if the owner asks.
- `palette-away` against A's trees is 25 (shown): A is the more saturated picture, and ours takes B's colour.
- The tree's shadow is still an oval (46 by 16) until its dappled shade (step 13).

## Round 9: grass (2026-12-18, pinned)

Milestone 17, step 2 (decision 0079). Grass repainted to the owner's pictures: B's tones, A's clover.

| Group | Round 8 | Round 9 |
| --- | --- | --- |
| terrain | 0.98 | 0.98 |
| creatures | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 |
| owner | 0.65 | 0.70 |

**The passes, and what the eye said of each** (`build/shots/meadow/grass.png`, the lab's `meadow.png`):
1. The plan's leaves as written (single pixels round a dark middle) read as rings and wire, not leaves. Leaflets
   became fat, two pixels by two, the upper-left one in the sun.
2. A drift a tone darker under its leaves, with dark middles to the leaves, read as scabs with pepper on them. The
   shade went under and between the leaflets only, a tone under the body: now a drift reads lighter than plain grass,
   as the owner's does.
3. Rows of cells five high with a leaf moved a pixel or two showed as rows. Each row is moved across by a shift of its
   own and a leaf up to four across and two down in its cell.
4. Bare earth by a threshold on a smooth field was specks beside its blobs ("droppings"); with a slow gate, slivers
   along the gate. Now whole patches, one to a cell at most, lumpy and toothed, a tile or two across.
5. The first earth, the plan's first tones, was a bright salmon that read as clay or molehills. Muted to a dark warm
   soil, nearer the earth under the owner's birches.
6. Blades by a hash of cells two pixels by two left holes and islands in the edge: a blade changed length half way
   out. A blade is now one length, by its place along the line between two tiles.

**What the lab said that the eye had missed.**
- `no-repeat` broke at 6.6 % on one stretch: the blotches' lattice of eight pixels divides a tile. Read at thirteen
  sixteenths of the place it does not. (The lab's stretches of grass were also only 96 by 64, too few leaves to
  measure a repeat on: they are 160 by 96 now.)
- `texture-scale`, the distance at which grass is half as like itself: 0.7 to 0.8 pixels before, 0.8 to 1.1 now,
  against the owner's 0.9 (A), 2.4 and 3.5 (B). Ours is still finer than B's: its grain is single pixels where B's
  picture is smooth. Left: at the game's size the grain reads as grass.

**Read with care.** The palette matches were already 1.00 for round 8's grass (a part of grass is mostly one green).
The score moved by `tone-spread` (0.21 and 0.32 of theirs before; 0.16 and 0.28 now) and the screen's `bright`.

**Left as it is, knowingly.** The screen is brighter than the owner's two (`lit-brightness` 116 against 87 to 103):
theirs hold trees and a dark edge, and ours is still a lawn. The trees come next.

## Round 8: the owner's own pictures, and the art as it was (2026-12-18, pinned)

Milestone 17, step 1 (decision 0077). The owner drew the meadow they want, two pictures of their own, to be followed
closely. They are a reference group of their own, `owner`: 48 parts cut from them (each tree, bush, flower cluster,
stone, log, animal; three stretches of grass; the pond; two edges; a screen of each), and for these alone the lab now
sets ours beside theirs and **matches** the two. This round pins the group with the art as milestone 16 left it: the
"before". Nothing was painted.

| Group | Round 7 | Round 8 |
| --- | --- | --- |
| terrain | 0.98 | 0.98 (grass and the leaf tree now shown only) |
| creatures | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 |
| owner | | 0.65 |

**What the sheets say** (`owner.png`, `meadow.png`), before any number:
- **The broad tree** is the gap of the milestone. Ours is 31 by 41 against 72 by 71: a quarter of the area, five pale
  masses where theirs has a dozen lumps with dark between, a thin straight trunk where theirs flares and forks.
  `shape-overlap` 0.20 to 0.21 (it scores from 0.2).
- **Grass**: ours is grain and soft swaths with tufts; theirs is clover in drifts (A) and mottled, flecked with tiny
  bloom (B). Its colours are already near B's (`palette-away` 10, inside the 12 that scores 1), so the match will say
  little about the clover: `texture-scale` (ours 0.8 pixels, B's 2.4 and 3.5) and the eye must.
- **The screen**: ours is a lawn. `canopy-share` 9 % against 18 to 25 %, `bloom-share` 0.8 % against 1.1 to 2.6 %,
  and nothing on it is bright (2.8 % against about 5 %): no lit crowns, no pale flowers.
- 28 of the owner's 38 things and stretches have nothing of ours beside them yet (the list in `ArtLabTests`).

**Read with care.** The palette matches are lenient for greens on green: a part is mostly grass, and so is ours. A
match sees colour, contrast and outline; whether a crown reads as leaves is for the eye.

**Written down for the light** (step 13), measured from the pictures: the lit ground's brightness at its 90th centile
over its 10th is 2.04 on A's middle screen and 2.29 on the study's lit ground (`docs/work/m17-meadow-art/progress.md`).

## Round 7: the leaf trees' colour (2026-12-17, pinned)

Round M left terrain at 0.97 against its pin of 0.98: the leaf trees were too saturated (colour 63 % against reference
09's green trees' 43 to 61 %) and their edge a little dark against their inside (0.45 against 0.37 to 0.44). A tree's
leaf is now its own ramp, `Foliage`: the leaf ramp muted a fifth of the way towards the grey of each tone's lightness
(colour 54 %), and its crown lit a little more inside (lift 0.2: edge-to-inside 0.44). Every reading of the three leaf
trees scores 1.00. Terrain 0.981, creatures 0.978, cohesive 1.00: pinned as round 7, with round M's work.

## Round M: review 1 of natural places: the greatfern, a meadow's standing things, the oasis, the motewing (2026-12-17, for the owner)

Milestone 16, review 1 (M2, S1, S5, N6, and the lead's two points). Terrain 0.97 (pinned 0.98, within the slack of
0.03), creatures 0.98, cohesive 1.00; every rule kept, and a new one. Not pinned; round 7 above closes it.

- **The greatfern** (M2): mirrored halves lit alike, lower than the reeds. Redrawn from a line of action, 34 by 42, a
  bending scaled trunk and nine unequal fronds lit by their facing and their side; the lab's new rule
  `no-mirrored-halves` (a tree or standing plant's left half matches its right across the middle at most 60 %) holds it
  and every other. `build/shots/places/standing.png` shows it beside a figure and the reeds.
- **A meadow's middle** (the reviewer: "a flat lawn with nothing standing"): a tree in leaf (the blossom tree's trunks
  under a leaf crown), a bush, a boulder, tall grass. The leaf crown was first edged in the blossom's way: edge-to-inside
  0.47 against reference 09's green trees' 0.37 to 0.44. Its edge a tone lighter went the wrong way (0.61); its darkest
  tone made the contrast 139 against 108 to 122; lit a little more inside (lift 0.14) with the edge at tone 1, it is
  0.45, contrast 113, colour 63 against 61 at most. Left there: the lone tree reads in the meadow screen.
- **The oasis** (S1): the skywell now round (the depth's chamfer), a broader pool, its pale silt rim grown with
  fanleaves and reeds, greatferns round it; lit round, not a diamond (`places.png`).
- **Trees** (S5, N6): every design a third of a grove; the third design's gap closed with a mass behind.
- **The motewing**: sky-blue wings over a dark body, so that over grass and white flowers it reads as alive.

## Round 6: natural places against the references (2026-12-17, pinned)

Milestone 16, step 14c. Grass and blossom trees scored for the first time (step 14a's parts); both waters, silt,
petalfall, the bare tree and the greatfern shown. Terrain 0.98, creatures 0.98, cohesive 1.00, every rule kept.

- **What the eye said first** (the lead's look at the walk film): at the game's size the meadow was a flat, even green
  carpet with flowers. Grass out of doors has more to it. Now (`TerrainLooks`, `GroundColour`): long soft **swaths**
  a tone lighter and a tone darker, twice as long across as down, their edges dithered over a few steps so they come and
  go softly (`GroundLook.Swaths`); **blades**, strokes two pixels high lit at the tip and dark at the foot, seven pairs
  in a hundred (`GroundLook.Blades`); the tones a little wider apart; and among the details **tall tufts** with a
  shadow at their foot, **clover**, **low round leaves** and a **stone** half sunk, alternating in the list so either
  half of the chessboard holds each. Petalfall has the grass's tones, swaths and blades under its petals. It stays calm:
  nothing in it is brighter than a blade's tip in the sun.
- **What the lab said of the trees** (round K's readings): their edges were lighter than the references' (0.58 against
  0.37 to 0.44) and their contrast higher (161 against 108 to 122). Now the crown's edge is the blossom's plum all round
  (a darker shade of its own colour, not ink: edge-black 0 %), its body a tone deeper, its palest tone only for the
  brightest clusters in the sun, and the trunk lit a pixel in from its left edge rather than on it. Edge-to-inside 0.44,
  contrast 124, colour 45 %: all inside or at the targets. The count of colours and of lone pixels is left unscored: the
  reference is a JPEG.
- **What the film shows** (`docs/shots/places/walk-film.png`): no note of a level stands over its frames (the walking
  skill is raised before the window is); a still at the meadow's north rim shows the rays of the day
  (`meadow-north-rim.png`).
- **Left as it is, knowingly**: spring water against the one forest pool of reference 02 (turquoise against a dark
  green-blue): the skywell's spring holds the sky, by design; shown.

## Round K: the trees of natural places, measured (2026-12-17, for the owner)

Milestone 16, step 12. Before a tree was drawn, the trees of the three references were measured at their own scale
(their pixel read from the width of the smallest steps of their edges), against their figure where one shows and
against each other:

| Reference | Art pixels to a screen pixel | Crown across | Height | Crown of the height | Trunk and roots |
| --- | --- | --- | --- | --- | --- |
| `09-trees-sheet` (the pink one, top row) | 4 (by the least variance in blocks) | 56 | 72 | 70 % | 30 %, a flare of four roots |
| `10-blossom-trees` (a full one) | about 3 | about 60 | about 70 | 75 %, on a disc of grass | 25 % |
| `11-blossom-tree` | about 5 | about 48 | about 50 | 80 %, weeping | 35 % under the hanging blossom |

So a tree is two to three figures across in the references and about twice a figure high, its crown some three
quarters of it. The plan's 26 by 34 was a guess and small; ours is 34 across and 42 high (two figures and a little, one
and three quarters high) in a picture of 36 by 44, its crown 70 % of its height.

- **What was made** (`ObjectArt.Trees.cs`): a blossom tree in three designs, each a trunk that leans and bends (the lean
  mostly in its upper half), a flare of roots, two or three boughs, and a crown of five uneven masses back to front.
  Each mass is lit as a sphere from the upper left; its edge comes in clumps of two pixels; blossom in clusters of a few
  pixels a tone lighter, with darker gaps between, most on the shaded side; a front mass shades the one behind along
  its top; the edge of the whole a step darker, a darker rose, never under the blossom's plum. Three frames of sway:
  the crown a pixel left, in the middle and right over the same trunk. The bare tree is the same trunks and boughs with
  twigs and buds. The greatfern sways its fronds. Trees are not mirrored: that would light them from the upper right.
- **What was seen**: `build/shots/places/trees.png` (every design and frame, and the bare trees), `tree-grove.png` (one
  in a meadow under the day), `tree-behind.png` and `tree-before.png` (a figure behind the crown is hidden by it, one in
  front is drawn over the trunk). On the grass the crown reads as blossom, not as cloth, once its body was taken a tone
  down and the clusters made thicker; at first it was pale pink lumps like clouds.
- **Left for the round of step 14**: the crowns against the references in the lab, and whether the tree is large
  enough beside a figure at the game's size. Reference 09 shows no figure, so its size in our pixels says nothing of
  ours; reference 05, which does, has trees about two figures across.

**The parts (step 14a).** `parts.json` gains `tree-pink` and `tree-green` (reference 09, cut exactly at 4 to an art
pixel, its grey ground and its shadow keyed out), `grass-forest-a` and `-b` (reference 02, averaged at 6.3), `grass-lit-meadow`
(reference 05, averaged at 2.5) and `water-forest` (02). They are kinds of their own, `tree`, `grass` and `water`, so
their targets are for ours alone and move no other kind's. Ours are measured and shown, not yet scored. What they say:

| Ours | Reading | Ours | The references |
| --- | --- | --- | --- |
| a blossom tree | edge-to-inside | 0.58 | 0.37 to 0.44: their edges are much darker than the crown, a deep plum |
| | contrast | 161 | 108 to 122: ours has whiter highlights and darker gaps |
| | colour | 40 % | 43 to 61 %: theirs are more strongly coloured |
| | light-from-upper-left | 1.50 | 1.15 to 1.28 (shown only) |
| | colours, orphans | 8, 10 % | about 2,000 and 95 %: a JPEG's noise, which counts nothing; left unscored |
| sky grass under the day | lit-brightness, lit-colour, lit-hue | 125, 65 %, 103° | 124 to 211, 56 to 79 %, 36 to 112° |
| spring water under the day | lit-colour, lit-hue | 75 %, 177° | 40 to 44 %, 85 to 94°: the forest's water is a dark green-blue, from one part only |

## Round J: the root stump, a stub cut low (2026-12-17, for the owner)

From the first review of milestone 15 (S3): at the game's size, in the start room with the cut wood taken up, the
stump of round I read as a golden beetle: its oval cut face a body, two root ends hanging below it legs, and a small
second stub a head, all in the wood ramp's three lightest tones, brighter than the roots it replaced. Shown, not
scored; no group's score moved, so nothing was pinned.

- **What was made**: one stub, cut off low. Its face is the wood's middle tone with a ring one step lighter round a
  dark heart, in a rim of bark; under it a band of bark, lit on its left; at its foot the roots it fed run out sideways
  along the floor, lit on their tops as the roots are, and do not hang below. No second stub. The glowcap's teal is
  one ramp now (`Palette.Glowcap`), which the glowcap's caps and the clump's buds both take.
- **What was seen**: at the game's size beside the roots, the loose stones and the chips, in the film with the drops
  taken up (`docs/shots/m15/cut-and-taken.png`), it reads as a small cut stump with the roots spreading from it, darker
  than the roots, as wood cut and weathered is. Enlarged, it is close to a barrel; at the game's size that does not
  show.
- **Left for the owner**: whether it reads as what roots leave (`docs/work/m15-growing/owner.md` §3).

## Round I: what grows and comes back (2026-12-17, for the owner)

Milestone 15's four objects, shown and not scored: no reference shows a stump, chips or a plant growing, so each is
held to every rule (no ink outline, hard edges, no pure black) and shown. No group's score moved (terrain 0.98,
creatures 0.98, cohesive 1.00); nothing was pinned again.

- **What was made**: a **root stump** (two cut stubs, each a pale ring of cut wood round a darker heart in a rim of
  bark, with the short ends of root running from them), **stone chips** (a scatter of small chips and grit in the
  stone's lit tones), a **moss sprout** (a low tuft in the moss's own greens, `Palette.Leaf`, the same as the moss
  carried), all three flat and painted with the ground; and a **moss clump**, standing: a mound of moss with two
  closed buds of the glowcap's teal rising from it, dark, before they open into caps that shine. The flat ones step
  down their ramp in a wall's shadow, as roots do (`Palette.Leaf` joined the ramps).
- **What was seen, and changed**: the first stump, a checker of light and dark wood, read as a flower or a sun on the
  clay; redrawn as an ellipse of cut wood with a ring and a dark heart, lower than the roots were, it reads as wood
  cut flat. In the game (`docs/shots/m15/`), a row of clumps reads as moss come up out of the clay, and the glowcaps
  that follow are mossdeep's own.
- **Left for the owner**: the clump's bright green against the clay (it is the moss's own green, as the mossback's
  and the moss carried are); chips small enough to read as grit, not as stones to take; and the names (`owner.md`).

## Round H: the structures (2026-12-17, for the owner)

Milestone 13's structures, shown and not scored: they are laid from the tiles' own looks, which the lab already
holds to every rule, and no reference shows a structure. No group's score moved; nothing was pinned again.

- **What was made**: the art lab's sheet `structures.png` (`Subjects.Structures.cs`), a screen round the first of
  each kind of structure in each biome it stands in, as seed 1's plan places it, under a torch; a structure larger
  than a screen is shown whole, at twice. A film through a warren and through a gate (`StructureFilmTests`).
- **What was seen, and changed**: in mossdeep a hollow floored with its patch was a perfect disc of clay-orange earth
  in the loam, which read as made, not grown: mossdeep's hollows are loam. A warren with only a wall between its
  rooms and the cave blurred into the cave: its slots are cut into a mass of rock, and it reads as a den. A gate's
  torches stood on squares of clay in its stone hall: they stand on its stone floor (a letter of its own).
- **Left for the owner**: the gate's outer door, a tile of the first area's clay in the rimstone (a threshold); the
  barrow's guardians' places and lights, small plots of loam in its stone floor; a shrine's walls of the biome's
  rock (in mossdeep a ring of mossrock, like a ruin). `docs/work/m13-structures/owner.md`.
- **After the first review** (generation 28): the gate's `@` was still a square of clay under the player, and the
  barrow's places small plots of loam: a structure now names a floor of its own (`StructureKind.Floor`), stone for
  both, and the threshold went with it. The owner asked for open ground round structures: a clearing before each door
  and open ground round each in bays (`Gen/Clearing.cs`). Seen on the sheet: the first area's shrine stands in a
  dug-out pocket, the gate's hall in a clearing with a strip of clay beside it, the barrow and the mossdeep shrine in
  their open caverns as before; the warren, a block of basalt, gets a strip of open ash along its straight sides that
  reads a little like a moat where the bays are wide. Asked in `owner.md`. The film looks at the warren from the
  clearing before its door, and at the seal from two steps off, in the player's light.
- **After the second look** (generation 29): the open ground all round ran as a ditch along the warren's straight
  sides, lined with loose stones, and opened pockets the barrow walls in. Now a few bays, hollows of radius 2 or 3
  against a structure's edge at hashed places, the rock coming up to it between, and never in a pocket it walls in. Seen
  on the sheet: the warren with no ditch, a bay or two touching it; the first area's shrine with bays on one side and
  rock on the other; the barrow's courtyards rock again. A gate's way out lies on the rimstone of its way.

## Round G: cinderways a grey under the torch; bands shown by their faces (2026-12-17, for the owner)

From the first review of milestone 12 (S5). No group's score moved (terrain 0.98, creatures 0.98, cohesive
1.00); the kinds changed are shown, not scored, so nothing was pinned again.

- **What was made**: ash and basalt drawn cool in plain light (ash #6c7586 to #818a9c, a steel grey; basalt a
  blue charcoal), so that under a torch's warm light they are still greys. Under the torch the old ash was a
  khaki tan and the old basalt brown, a dim copy of clay's floor and earth walls. The cinderback's darkest tone
  a step lighter (#362d32), further from the near black the lab refuses. On the biome sheet, a band is shown
  where most faces of its rock stand over a cave: the rimstone from the ring (its inner border showed none, the
  first area closing in its own earth and stone), the great wall from the ring.
- **What the lab said**: every rule kept. A test holds the look: under a torch every tone of ash and basalt keeps
  its blue at 0.7 of its red or more, where clay's are under 0.45 (`TerrainTests.UnderATorchTheCinderwaysAreGreyAndNotClay`).
- **What was seen** (`biomes.png`): cinderways reads as grey stone at a glance beside the first area; the rimstone
  band's teal faces stand over cinderways' ash; the great wall's oxblood faces over mossdeep's loam. In plain light
  (the `borders` scene) ash is now a steel grey near slate's violet grey, lighter than it.
- **For the owner**: ash and basalt cool; whether cinderways' patches of slate still show on its ash.

## Round F: the ring's biomes and the great wall (2026-12-11, for the owner)

Milestone 12's new ground, walls, glowcap and cinderback (decisions 0046, 0047 and 0049). No group's score moved
(terrain 0.98, creatures 0.98, cohesive 1.00); the new kinds are held to every rule and shown, not scored, since
no reference has their like, so nothing was pinned again.

- **What was made**: loam, a dark olive mould, under mossrock, an olive rock darker throughout; ash, a pale warm
  grey, under basalt, a warm charcoal; deeprock, the great wall's, on rimstone's ground. The glowcap, three pale-stemmed
  mushrooms whose caps shine a cold sea-green; the cinderback, the mossback's figure with a shell of charcoal
  and embers, a dark red body and eyes of flame. A stress
  scene, `borders`, sets every kind of wall and ground beside each other; a new sheet, `biomes.png`, shows each
  biome of seed 1 as the game makes it, and the ring's borders.
- **What the lab said**: every rule kept; every wall stands off the ground of its own rock
  (`AWallStandsOffTheGroundOfItsOwnRock`).
- **What was seen**: deeprock, first a warm umber, read on the `borders` scene as clay's earth walls in shadow;
  it is now a dark oxblood, red toward violet, which no other rock is, at the same brightness. Mossdeep's
  patches of earth are clay's own orange on the loam, and stand out hard on the sheet (`biomes.png`, three of its
  screens). Cinderways is dim and close, as meant: nothing in it glows. A band seen from inside is black but
  for its edge, as any rock is.
- **For the owner**: the five looks (loam and mossrock, ash and basalt, deeprock), the glowcap's light, the
  cinderback's palette; whether mossdeep should keep its patches of clay.

## Round E: rimstone in a teal of its own; the moss pieces read in their wells (2026-12-11, for the owner)

From the second review. No group's score moved (terrain 0.98, creatures 0.98, cohesive 1.00); rimstone and the
items are held to every rule and shown, not scored, so nothing was pinned again.

- **What was made**: rimstone's floor and wall drawn in a deep teal, where slate is a violet grey: the floor
  #3d5759 to #506d70, the wall darker throughout. The moss hood, tunic and leggings a step lighter, in the
  moss's own lit greens, lightest along their tops; no outline.
- **What the lab said**: every rule kept. What is in a slot reads against it: the moss pieces from 109 to 111
  up to 157 to 160 (the least the rule asks is far below; they had been the lowest of all icons, and are now
  about the moss's own 144 and above it).
- **What was seen** (`build/shots/crafting/10-rimstone.png`): rimstone and slate meet in the middle of the
  picture and are told apart at a glance; the test holds rimstone darker than slate and greener and less red
  (`FirstCraftFilmTests`).
- **For the owner**: rimstone's teal; the moss pieces' greens.

## Round D of the interface: the crafting window beside the page (2026-12-11, for the owner)

After the interface's page of gear and skills came in. No art changed and no score moved; the lab's
interface sheet (`crafting-open`) shows the new placement.

- **What was made**: the crafting window stands in the strip beside the inventory and its page, as tall as
  the two, its top level with the page's; three rows of recipes with a thin bar beside them, lit for the rows
  shown; Make and Make 5 side by side at its foot. The skills page lays five skills out three to a row.
- **What the lab said**: every rule kept on the interface subjects; their measures are shown, not scored.
- **What was seen** (`build/shots/crafting/04-the-crafting-window-at-the-workbench.png`,
  `11-the-things-to-wear.png`, `12-the-skills-with-crafting.png`): taken at once, the first frames showed the
  room with the player still under the inventory while the camera eased; the film now waits for it, and the
  interface puts the player clear at once where easing would cover them. The workbench shows beside the player.
- **For the owner**: the window's place and its scroll bar; the interface a step smaller while it is open at
  640×360.

## Round C: roots and loose stones with body, what lies flat in shadow, rimstone shown (2026-12-11, for the owner)

From the review of round B. No group's score moved (terrain 0.98, creatures 0.98, cohesive 1.00), so nothing was
pinned again.

- **What was made**: roots drawn again as thick arches, lit along their tops from the upper left and dark on
  their undersides; loose stones in the stone's lighter tones, dark only along their feet, three of them, a
  large, a middling and a small. What lies flat steps down its own ramp where it lies in a wall's shadow, as
  the floor does. Rimstone's floor, face and block are in the lab, held to every rule and shown, but scored
  against nothing, since no reference has its like. The title is framed on the middle of the lit hall.
- **What the lab said**: every rule kept; rimstone reads no lighter than the stone beside it, and bluer
  (`FirstCraftFilmTests`).
- **What was seen** (`build/shots/crafting/01-roots-cut.png`, `10-rimstone.png`, the title): the roots read
  as roots now and the stones as stones on lit clay; a stone set north of the pillar seemed to sit on its top,
  so it was moved to the floor south-west of it. The crafting window has no title now.
- **For the owner**: the roots and stones again; rimstone; the title's framing.

## Round B: the first loop, the crafting window and the title (2026-12-11, for the owner)

New subjects for milestone 10 (decisions 0037 to 0039). No group's score moved (terrain 0.98, creatures 0.98,
cohesive 1.00), so nothing was pinned again; the interface's measures stay shown and not scored.

- **What was made**: roots (two arches of root and a small loop, in the wood's tones), loose stones (three
  stones lit from the upper left), a workbench (a top of planks with a stone on it, an apron, four legs); icons
  for wood (two split logs), the stone pick and the stone sword (the wooden ones' shapes in stone's tones);
  rimstone's tones, darker and bluer than slate; the crafting window beside the bag, and the title menu with
  its new-world page, in the interface's own wells, panels and buttons.
- **What the lab said**: every new thing keeps every rule: no ink outline, hard edges, no pure black, every
  icon at least 124 of 441 from its well's inside (the stone pick 129, wood 140). Rimstone keeps the rule that
  a wall stands off its own ground (`TerrainTests`).
- **What was seen** (`build/shots/crafting/`, `build/shots/title/`, `docs/shots/crafting/`): the first roots
  were a single pixel thick and read as scribbles, so they were drawn again two and three pixels thick; roots
  and loose stones drawn as things that stand covered the feet of whoever stood on them, so they lie flat now,
  painted with the ground; the crafting window, drawn above the bag at first, went beside it, clear of the
  player.
- **For the owner**: the look of the roots, the stones and the bench; the icons; the crafting window's place
  and size; the title's name, buttons and background.
## Round B of the interface: hearts, Glow, gear and skills (2026-12-11, shown to the owner)

The owner looked at round A and asked for hearts, a second store beneath them as droplets, no title on the
inventory, a place above it for gear and enchantments, and a click to swap it to skills (decisions 0033 to
0035). Measures shown and never scored: no score was pinned; the other groups are as round 5 left them.

- **What was made**: ten hearts in the flame ramp, part full cut from the right; ten droplets of Glow in the
  cloth ramp, part full filled from the bottom; both empty in stone. The page above the inventory with two tabs
  raised like buttons, the one shown lit; gear slots as wells with faint shapes of a hood, a tunic, legs, a
  charm and an enchantment's diamond; skills as a name, a level and a thin bar to the next. The name of what is
  pointed at moved beside the pointer, above it where there is no room below.
- **What the lab said**: the rules are now measured on what is drawn. A label written over lit clay and over
  black has no letter pixel touching what is under it, letters and ring 209 apart, the ring 94 from lit clay;
  no picture of the interface's own holds a tone within 8 steps of the unseen's black or gloom (Ink, its one
  dark, is named and let be), and no screen of it one of those tones.
- **What was seen** (`build/shots/interface/`): the hearts and droplets read over the dark and over the lit
  hall; the gear and the skills sit above the inventory, and the camera eases the player into the strip left
  of it so the player is never covered; the chat stops short of the middle.
- **For the owner**: the name Glow; the hearts' and droplets' colours; the gear's shapes; whether the skills
  page should say what each level gives; how dark the wells are (still Ink).

## Round A of the interface: wells, panels, labels (2026-12-11, shown to the owner)

The interface's first round (decision 0032), in the lab's new interface group. Its measures are shown and
never scored, so no score was pinned: the other groups' scores are as round 5 left them.

- **What was made**: slots as wells sunk into the screen (they were raised), the held slot's pale rim, a lighter
  inside under the pointer, indigo panels and raised buttons, labels ringed in Ink, warm corners for the
  gamepad's focus, a pale painted pointer.
- **What the lab said**: the hotbar's slots are 22 pixels apart, as the reference's are; ours are darker inside
  (20 of 255 against 66). The three rules are kept: letters and their ring 209 apart, letters and black 235,
  the ring and a lit clay floor 94; every item at least 124 of 441 from its slot's inside (earth, the nearest).
- **What was seen** (`build/shots/interface/`, `docs/shots/interface/`): the bag reads over the lit hall and
  over the dark; a count hid under the pointer's arrow, so a lifted stack now hangs below and right of the
  point; the chat's fading lines showed over the open bag, so they wait while it is open.
- **For the owner**: wells sunk or raised; how dark inside; the Ink ring on letters or none; where the notes
  and the chat sit.

## Round 5: a top is seen half a tile in from every edge (2026-12-11, pinned)

Round 4 went to the owner in pictures as it was made, and the owner steered it step by step. Decision 0023 is
where it ended.

| Group | Round 4 | Round 5 |
| --- | --- | --- |
| terrain | 0.98 | 0.98 |
| creatures | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 |

| Step | What changed | What the owner said |
| --- | --- | --- |
| a | Thin walls' crevices tried as separate hollows, then as a long line with a stepping edge, beside a plain top | Did not like the holes; liked plain more, for single blocks too; larger chunks keep the dark |
| b | The black kept black, with a line of the wall's darkest tone and three pixels of very dark grey before it | "keep black, but gradient it just a tiny bit with dark gray" |
| c | A top seen a tile in from open ground; stones in three rows; a wall's top lit all over by the room it borders | Loved the stones and wanted them on thin walls too; the black should begin further in on thick walls, as far in as a thin wall shows |
| d | Pebbles all over, as cells round scattered points | (Overtaken by e before it was shown.) |
| e | Half a tile seen from every edge, open ground or the top of a face, in two rows of stones, the inner row breaking off stone by stone | The band above a face "looks PERFECT"; every side should look like it |
| f | The black taken out of a block two by two, and the seam out of a thin wall, by asking whether a top deepens further on | "Noo- this was so goood!" Put back as in e, which is what is pinned |

**What the lab said.** Two of its measures disagree with the owner on purpose now, and are shown and not
scored: a block alone's top has no dark in it (`top-dark`, the references 3 to 24 per cent), and the whole band
above a face shows (`lip-rows` 8, the references 4 to 5). The strips it measures a top's edge in were moved to
where the black now begins; there the edge runs as the references' do (`edge-run` 2.8 to 2.9 against 2.6 to
4.4, `edge-alone` 6 to 8 per cent against 3 to 13).

**What the eye said.** A whole tile of top seen from the sides looked deeper than the band above a face,
because a face hides half of the top above it and nothing hides the sides: the owner saw it first, and the
rule now measures from the edge a top shows. In a lit frame the far half of a wide top went dark, because a
wall took light only from the open ground on each side of it; a wall's top is lit all over now.

**Left as it is, knowingly.** The seam down the middle of a wall a tile wide, and the little black in a block
two by two, are what the one rule gives, and the owner liked them. `face-slate/grain` 10.2 against 8.5 to 9.5.

## Round 4: rock is rounded and made of stones (2026-12-10, pinned)

The owner saw round 3 and said a block alone looked "more rectangular" than the references' blocks, which
are "more square", and asked for edges that are "more dynamic, round/fluid, and connecting", also "between
different block types". The references were gone through again for how edges run (`walls.md`), and the lab
was given measures of an edge. Decision 0022 is what it led to.

| Group | Round 3 | Round 3, measured as now | Round 4 |
| --- | --- | --- | --- |
| terrain | 0.96 | 0.91 | 0.98 |
| creatures | 0.98 | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 | 1.00 |

| The edge of a rim | The references | Round 3 | Round 4 |
| --- | --- | --- | --- |
| `edge-run`: a level stretch, in pixels | 2.6 to 4.4 | 1.7 to 2.3 | 2.7 to 2.8 |
| `edge-bumps`: the size of its bumps | 0.56 to 1.12 | 0.61 to 0.73 | 0.63 to 0.75 |
| `edge-alone`: pixels that stand alone | 3 to 13 % | 18 to 29 % | 5 to 8 % |

| Step | What changed |
| --- | --- |
| a | One shape for rock (`TerrainPainter.Shape.cs`): outer corners rounded, the outline swaying in long curves, the floor run on under a wall's edge. Stones scattered over a top gave its edge bumps. |
| b | The rim as flat tones in bands, nothing mixed pixel by pixel. Stones in rows along an edge, not scattered. A pixel left alone is taken away. |
| c | A small top (a block alone, a thin wall) as a lit surface with a hollow, not a rim round the dark. Lumps of a face that belong to their wall, so a wall's end is whole lumps. |
| d | Every kind of wall on the same lumps and stones; a stone is of the kind its middle is in. The ground's own edges lose their grit. |
| e | After the owner's notes on steps a to d: the side wall's rim turns into the lip at the corner of a room; a block's sides are straight; a wall ends in its own shade, slate is darker than its floor, and the ground has shadows. A round dimple on a block alone, different on each. |

**What the lab said that the eye had missed.**
- The bumps of round 3's edges were the right size (0.61 to 0.73 against 0.56 to 1.12). What was wrong was
  their make: one pixel in four or five stood alone. No amount of looking at the size of the roughness would
  have found it; counting the pixels out of line with both neighbours did.
- After step d the slate faces read busier than the references' (`details` 27 against 24 to 27, `grain` 10.5
  against 8.5 to 9.5): the darker tones had been set too far apart. Brought closer; `grain` is still a
  little high at 10.2 and is left.

**What the eye said that the lab had missed.**
- Scattered stones made teeth: a stone five pixels long, drawn in at both ends, is a spike. Stones went into
  rows, with a level middle.
- A hollow on a small top, drawn by the same rule as the dark of a big one, was a slot: it made a block look
  like a box with a lid. It is a small round dimple now, off the middle.
- The owner saw three things on the sheet that no measure did: a notch at the corner of a room, where the
  face ended in a hard cut; floor showing through nicks high on a pillar's side; and a block of slate lost
  on a floor of slate, because its top was painted in the floor's own tones. Each has a test now.

**Left as it is, knowingly.** Listed in `walls.md`, "What is not matched yet": our level stretches are at the
short end of the references'; our top is a little brighter than its face where theirs is a little darker;
`face-slate/grain` 10.2 against 8.5 to 9.5.

## Round 3: walls as blocks (2026-12-10, pinned)

The owner saw the first area and said the walls "look too much like thin wallpaper rather than blocks", sent
six more pictures of walls, and asked for every reference to be gone through. `walls.md` is that reading and
decision 0021 what it led to: a wall's top is drawn half a tile up the screen, over a face a tile high.

| Group | Round 2 | Round 3 |
| --- | --- | --- |
| terrain | 0.94 | 0.96 |
| creatures | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 |

New measures, each of ours inside what the references show: `block-height` 1.50 tiles (1.56 to 1.63),
`top-share` 33 % (32 %), `top-dark` 20 % (6 to 21 %), `lip-rows` 4 (4 to 5).

**What the lab said that the eye had missed.**
- The first block's top was 37 to 40 % dark against the references' 6 to 21 %. The measure was taking floor
  seen through the top's ragged outline for dark; measured as a block alone, and with thicker rims on a small
  top, it came to 20 %.
- Only three rows showed lit above a face where the references show four or five. The lip was widened.

**What the eye said that the lab had missed.**
- A lit room glowed over the top of its own north wall onto the floor behind. The band above a face now takes
  half the light at the face's foot.
- A rim ended in a comb of single black pixels. Its last pixel now breaks up through the wall's crack tone.
- Two models were painted and dropped before this one: a top with its whole surface lit, and a short face
  under a full top. Neither is what the pictures show (`walls.md`).

**Seen at the end of the round, and the next round's work** (the owner said the same on seeing it):
- A block alone is boxy: square corners with random nicks, and its top is the same tone as its face with a
  hard black slit across it, so the whole reads as one tall rectangle and not as a top over a square face.
- Edges are gritty, not flowing: every outline is a straight line roughened pixel by pixel.
- Two kinds of wall side by side meet at a straight seam.

## Round 2: a creature and the first items (2026-12-10, pinned)

Added with milestones 5 and 6: the mossback in three facings, and pictures for the pick, the sword, the bow,
earth, stone and moss. All are held to the rules; the mossback is also measured against the creature sheets.

| Group | Round 1 | Round 2 |
| --- | --- | --- |
| terrain | 0.94 | 0.94 |
| creatures | 0.98 | 0.98 |
| cohesive | 1.00 | 1.00 |

- The mossback is green because the floor is clay: the same reasoning as the player's blue. Its eyes are its
  glow picture, so they are the first thing seen of it in the dark.
- Nothing new broke a rule on its first run: the edges were drawn in a darker step of their own colour from
  the start, which is what round 1 taught.
- **Not yet art:** a walk has no frames, a swing is not drawn, and a creature rears by being lifted three
  pixels, not by a pose of its own. Each is a round to come, and each has a film test to look at it with
  (`tests/Game/PlayFilmTests.cs`, `FightFilmTests.cs`).

## Round 1: the look (2026-12-10, pinned)

The first art after the owner's references. Scores are the groups' against the references, 0 to 1.

| Step | What changed | Terrain | Creatures | Rules broken |
| --- | --- | --- | --- | --- |
| a | Terrain painted from the world for the first time: flat ground with patches and specks, faces with thin cracks and bevels, the first figure with its outline removed | 0.53 | 0.95 | ink outline (torch 27 %, fence 15 %) |
| b | Ground in four close tones with a grain; clay made pinker; an ochre rock for walls | 0.65 | 0.98 | ink outline; repeat (slate faces 8 %) |
| c | Face tones brought closer; lumps larger with a shaded lower part; the regular lattice of slate dropped | 0.80 | 0.98 | ink outline |
| d | Faces remade as a few large flat lumps with dark gaps two pixels wide, darker towards the top; rims wider, and narrower along the south of a room | 0.94 | 0.98 | ink outline |
| e | The player redrawn as a hooded delver in blue with a yellow scarf; torch and fence redrawn with no near-black edge; things given a shadow | 0.94 | 0.98 | none |

Cohesive, measured on two lit screens of the demo cave: 1.00. All four readings sit inside what the eight
reference screens show.

**What the lab said that the eye had missed.**
- Step a: the floor was too flat pixel to pixel (grain 2.1 % against 3.6 to 4.2 %) and the faces far too busy
  (23 % against about 9 %). On the sheet they had only looked "a bit plain" and "a bit harsh".
- Step a: faces were about a third as bright as the floor at their foot; the references' are a little over half.
- Step b: the slate faces repeated every tile. Their lumps were on a regular lattice 15 pixels wide, which is
  nearly a tile. Nothing designed had been wrong; the lattice had to go.

**What the eye said that the lab had missed.**
- The first figure had copper hair, which sank into the clay floor. No measure saw it. A rule was added for
  it (a figure stands out from the floor under a torch), and the figure was redrawn in blue.
- The references' faces are darker at the top, not lighter. The first faces had a lit cap, which looked like a
  shelf. It took the sheet, ours beside theirs, to see it.

**Left as it is, knowingly.**
- `figure-back/colour` 0.71: the back of the figure is all hood and tunic, so it is more strongly coloured
  than the creature sheets. That is the design.
- `face-slate/details` 0.65: slate's lumps are larger than ochre's, so it has fewer dark gaps. It is meant to
  look harder and plainer.
- Our demo cave is dimmer than the nearest reference (the lit cave room): middle brightness of what is lit is
  about 50 against 90. That room has four torches in it. It is a matter of how the first area is lit
  (milestone 7), not of the art.

**Next rounds, when their subjects arrive:** a creature (milestone 6) against the creature sheets; trees and
plants against the terrain sheets; the figure walking.
