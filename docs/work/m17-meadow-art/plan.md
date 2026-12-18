# m17-meadow-art: the plan

Paths are relative to the repository root. The plan was written against `m16-natural-places` at 182e0b2
(generation version 63, decisions to 0076), in the worktree `/home/claude/dc-m17-meadow-art`.

The owner's words rule over everything here (`brief.md` has them in full):

- "I drafted some art of how I want the MEADOW to look … this tree variation, nice looking grass, shrubs, etc.
  stones, animals, etc."
- "You can get VERY close to this look, as it is my art - almost copy some places but adapt to the game."
- "I still want some natural variation, grass edges, etc. … Some nice randomness to it, but with rules etc. for what
  makes sense next to each other, close to each other etc."
- "First attached image for overall look - second has better coloring. I like the 'pond' from the second more."
- "This is of course more zoomed out than it will be in gameplay."

- Added at 23:24, with a third picture: "Also for lighting and foliage design really learn from and lean into this
  look! I want you to include that in the strategy."

In this plan **A** is `owner-art/meadow-overall.png` (1371 × 1147) and **B** is `owner-art/meadow-colour.png`
(1305 × 556). Shapes, kinds and spread are read from A; colour and the pond from B. **The study** is
`study/light-and-foliage.webp` (800 × 450), another game's screenshot: its principles of light and foliage are learnt
from, and nothing of it is copied, traced or matched (§1.3, §2.10, §7).

How the pictures were read: cropped and enlarged with Pillow, palettes taken by k-means over hue-masked boxes,
sizes read off contact sheets at one art pixel to a block. The scratch work is in `/tmp/work/m17-meadow-art/`
(crops, `sheet_*.png`, `a_screen.png`, `b_screen.png`, and two mock-ups, `mock/grass.py` and `mock/tree.py`). It
may be gone when the builder starts, so every number the builder needs is written here.

## Revised for the owner's word of 18 December

The owner (07:17, `brief.md`): what grows is **in** the grass, not part of it, and the player can take most of it
away; and a small leafy creature, after their picture. Taken in as follows (decision 0086 holds the table).

| What | Where it changed |
| --- | --- |
| The grass holds no flower and no coloured speck | §2.3: the flecks are gone (`GroundLook.Flecks` removed, with review 1's fixes). Every flower is an object (§2.7, as planned) |
| Every plant and thing in the grass can be taken | Each kind gets its health, its tool, what it gives and what it leaves when the kind is built: trees and the stump at step 5, tall grass, bush, boulder, fern, mushrooms, pebbles and leaf clumps at step 8, flowers at step 9, logs at step 10 (a log is taken whole; decision 0084 changes with it), reeds at step 12. Tests at each step: struck with the tool it falls, gives what the table says, leaves what the table says; what comes back keeps its footing (`GrowthRules`); `ReachTests` holds with everything standing |
| New kinds for what is left behind | `tree-stump` (already planned, now also what a felled tree leaves), `cut-grass`, `cut-fern` and, at step 12, the like for reeds and the fanleaf (stubble, flat: one kind a plant, so each grows back as itself), `cut-bush` (low, stops feet), `mushroom-spawn` (flat). Growth lines for each (§3, `Growths.cs`) |
| A bare tree can be felled | Step 5, with the trees |
| Planting a tree | Not in this milestone: put to the owner (§10) |
| The leafy creature | §5.2 and steps 14 and 15: a seventh kind, `leaf-creature` (a placeholder name: the owner's to give), a shy critter of the meadow that wanders slowly and stops often; painted after `owner-art/creature.jpg` with idle and walk frames, its edge dark green and brown where the picture's is black. One more question in §10: its name |
| Step 7 | Not cuttable (review 1, S7): with 12 to 30 broad trees to a meadow a figure is hidden for three tiles north of each |

## Revised after review

`review-plan.md` (4 must, 19 should, 12 nits) and the owner's third picture were taken in as follows.

| Finding | What changed |
| --- | --- |
| **M1** the pond | A wide shallow oval, 7 to 11 tiles by 3 to 5, by a squash of 2 on the pool's lobes. §1.2 reads B's pond as 9 by 2.5. Pads fit its middle row only (§4) |
| **M2** north bias | A line is strewn over its eligible tiles: a `OneIn` line in an order shuffled by its own generator, a count line with its tries among them. Two tests (§3.3, step 4) |
| **M3** the study | §1.3 (measured), §2.10 (the strategy), step 13 "The meadow's light", decision 0085, a sheet and one question (§10) |
| **M4** never matched | Only a picture flagged `mayBeFollowedClosely` may be named by `Subject.Against`; a test and a sentence in decision 0077 (§7.1, §7.3) |
| **S1** crown edges | Edge pixels facing up or left keep their lit tone or a step up; only those facing down or right are dark. Bush, fern and spruce tiers too. A test (§2.4) |
| **S2** pools, dappled shade | A tree's shade is a dappled picture with sun flecks; rim rays longer, one tile in two, each landing in a warm pool; cloud shade stronger and smaller (§2.10) |
| **S3** green shade | `Daylight.Shade` becomes a deep green, (84, 104, 75), by default; one line back. Three rows on the edge sheet; a measure `shade-hue` (§2.10, §6) |
| **S4** warm halos | `amber-caps`, a flat glowing mushroom on the fringe, cuttable behind one line (§2.10, §3.4) |
| **S5** motes | Single warm pixels in the rays and near the rim, from the clock and a hash, at most 20 a screen (§2.10) |
| **S6** ground cover | A flat `leaf-clump` strewn near trees and on the fringe; bare earth showing through grass (`GroundLook.Bare`), most on the fringe (§2.3, §2.5) |
| **S7** the lab and the study | Five parts cut from the study, measured and never matched; the lab's lit screen gains rays, halos, motes and shade; a sheet `light.png` (§7) |
| **S8** strewing on the pool | `On` may name the pool's letter (§3.3) |
| **S9** golden birches | Generation decides: a kind `golden-birch`, strewn as its own stand. `ObjectArt.Golden` is dropped (§2.4, §3.4) |
| **S10** mirroring | Mushrooms, pebbles and pads are not mirrored; six designs each. The new standing kinds join the lab's `Growing` list (§2.6, §4) |
| **S11** the flee | A flight is a wander longer than 1: its length carries the speed, so nothing new is saved. The side-step is for a flight only (§5.1) |
| **S12** the perch | The lift is worked out from where the body is in the tile, and a perched bird takes its perch's base line and one (§5.2) |
| **S13** logs | Four kinds with a fixed offset to the west end, so `PictureAt` needs no world; logs and stumps stand for ever (§2.6) |
| **S14** flower patches | 30 to 45 groups of 1 to 2; colour by a grid of 4 tiles, one tile in four taking the second-nearest point's (§2.7, §3.4) |
| **S15** animals' scale | Three quarters stays the default; the sheet shows both sizes beside the delver, a boulder, a bush, a mushroom and a flower (§5.2, §10) |
| **S16** shape-overlap | Scored only for a part with a checked polygon mask; shown until then. `texture-scale` for grass. The quantisation is said (§7.3) |
| **S17** the tuning test | Restated so that it can pass and fail (step 4) |
| **S18** the owner's pack | Three sheets and the film lead; six questions, each answered from one picture; the rest is "we chose this; say if not" (§10) |
| **S19** the glade's animals | Butterflies, bluebirds and rabbits; the fawn and the fox in meadows only (§5.3) |
| **N1** | The drift's lattice is 64 pixels (§2.3) |
| **N2** | A birch may stand alone (`GroupLeast` 1) |
| **N3** | `PlaceFilmTests` is named among the tests that change (§5.3) |
| **N4** | Said: the glade's and the grove's flowers change (§2.7) |
| **N5** | **Not as written.** The study is byte for byte the reference already kept as `cohesive/04-dark-forest.webp` (the same SHA-256). So no file is added and none is numbered 28: the owner's two are 26 and 27, and the README counts twenty-seven (§7.1) |
| **N6** | Said in decision 0083: shots fly over boulders |
| **N7** | The side margin's wider light field and `GpuImages.Restarts` are held (§8) |
| **N8** | The cuts are points for review, not ends, and the first one after the plants falls after the pool (step 12) |
| **N9** | Colours are binned at 4 bits a channel, each bin its mean (§7.3) |
| **N10** | A sparse flower line on the fringe (§3.4) |
| **N11** | One design of `young-spruce` is squat and round (§2.4) |
| **N12** | The study's edge joins `place-edges.png`; no default changes for the owner's question (§6) |

## In short

- **Scale: 2 picture pixels are 1 art pixel, and 32 picture pixels are a tile.** A game screen (480 × 270) is 70 %
  of A's width and 47 % of its height; B is one screen high and a screen and a third wide. So a screen of ours
  should look like B, cut to 16:9 (§2.1).
- **Everything rooted is drawn at that scale.** A broad tree becomes 64 to 72 across and 68 to 76 high (ours now:
  36 × 44). **Animals are sized to the delver instead**, at three quarters of that, or the fawn would stand taller
  than the player (the owner's to judge).
- **Colour follows B**: warmer and less saturated than A, yellow in its lights and blue-green in its shade. Twenty-three
  ramps are given in hex. No edge tone is near black: the pictures' darkest greens are darker than our rule allows,
  so each ramp's darkest step is lifted just clear of it.
- **New kinds of thing:** one ground (`pool-water`); seventeen objects (`birch`, `golden-birch`, `spruce`,
  `young-tree`, `young-spruce`, `log-west`, `log-middle`, `log-east`, `log-short-east`, `tree-stump`, `fern`,
  `blue-spikes`, `mushrooms`, `pebbles`, `lily-pads`, `leaf-clump`, `amber-caps`); six creatures (`fawn`, `fox`,
  `rabbit`, `white-rabbit`, `bluebird`, `butterfly`). Redrawn: grass, `leaf-tree`, `bush`, `boulder`, `tall-grass`,
  `flowers` and their stems.
- **Light, from the study** (§2.10): dappled shade under every tree, longer rays that land in warm pools, cloud
  shade that passes as pools, shade that is deep green and not blue, warm halos at the edge, motes in the light.
  All painted: no shader, soft things on the ground or added in the light's pass, hard edges for what stands.
- **Rules of nature** live in two places: in generation, as new fields of a strewn line (stands, patches, near,
  clear of, depth, a stamp of several tiles, at the water) and a pool inside a place; and in painting by place
  (clover drifts, bare earth, a flower's colour, the blades at a grass edge).
- **18 steps**, grass at step 2 and the broad trees at step 3. Points for review after steps 3, 6, 12 and 15.
- **Decisions 0077 to 0085.** Generation versions 80 to 84, of a new range, 80 to 99.

---

## 1. What we see

### 1.1 The two pictures, measured

Neither picture has a clean pixel grid: both are smooth (edge energy has no period from 1 to 12 pixels). Their
blocks are about 2 picture pixels, seen on the fawn, the fox and the rabbit. So a part cut from them is *averaged*,
never *exact* (`docs/art/process.md`), and only colour, size and layout can be measured from them, not grain.

Both pictures are mostly dark round a bright middle: 28 % of A and 22 % of B is near black, 42 % and 40 % dark, and
the middle brightness of what is lit is 90 (A) and 99 (B) of 255.

**How B's colouring differs from A's, and why it is the better.**

| | A (overall) | B (colour) |
| --- | --- | --- |
| Grass body | `#37841b` `#48951d` `#5da423`: hue 95 to 105, 75 to 80 % saturated | `#4d8234` `#568e35` `#5e9535`: the same hue, 55 to 65 % saturated |
| Grass lights | `#7cb52e` `#8cbb3d`: green | `#77a73a` `#b7be59`: yellow-olive, hue 64 to 86 |
| Grass darks | `#256b1b` `#1a5a1a`: green | `#3d6b34` `#27442c`: blue-green, hue 109 to 132 |
| Crowns | `#123f17` to `#a2cf27` | `#1c3e27` to `#ccda4d`: a wider span, yellower on top, bluer below |
| Trunks | hue 34 to 38 (olive brown) | hue 27 to 30 (red brown), `#3e2d1e` to `#c09459` |
| Stone | olive grey, `#9c9970` | warm grey, `#95907e`, with moss |
| Flowers | yellow and white only | yellow, white, pink, magenta, peach, lilac and blue, about one cluster to ten tiles |
| Water | `#20685f`, green-teal | `#2b6669` `#377775`, bluer, with pale ripples |

A is one saturated green all over, so its trees and its grass differ mostly in brightness. B turns the hue with the
light (yellow where the sun falls, blue-green in shade), which is the engine guide's own rule for a ramp (§6), and
it spends its saturation on the flowers instead of the grass. That is why it reads warmer and richer, and why its
flowers stand out. **Ours takes B's colour everywhere**, and A's shapes: A's clover, A's lumped crowns, A's spread.

### 1.2 Each kind of thing

Sizes are in art pixels (picture pixels halved). Hex values are as sampled, so *as shown* under the pictures' own
light. "Lit from" is the upper left in every case, as ours is.

**Broad round trees** (A: three large, five smaller; B: four).
- Size: 70 × 68 (A, middle), 80 × 80 (A, north-east), 55 × 72 (A, west), 62 × 75 (B, right). The crown is about
  70 % of the height and hides the trunk's upper part.
- Crown: nine to thirteen lumps, each 18 to 24 across and 14 to 18 high, laid like shingles. Each lump has a light
  cap towards the upper left, a dark lower half, and a serrated underside of leaf points 2 to 3 pixels long and
  about 4 apart. Dark gaps show between lumps. In B each lump is a rosette of six to eight pointed leaves round a
  lit middle. About 45 % of a crown is its three darkest tones and 20 % its two lightest.
- Trunk: 8 to 9 wide, 18 to 22 showing, lit on its left third, furrowed. It flares to 16 to 20 at the foot in root
  fingers, and splits in a Y into the crown's underside.
- A shadow of dark green lies on the grass to its lower right, about 40 by 14.
- Palette, crown: `#1c3e27` `#28562d` `#3a7231` `#549033` `#76a12d` `#9fc133` `#ccda4d` (B).
  Trunk: `#3e2d1e` `#593e28` `#755231` `#94693e` `#c09459` (B).
- Spread: far apart, 7 tiles or more from the next broad tree; in A they ring the meadow, with one near the middle.

**Birches** (A: three, green; B: three together, golden).
- Size: 42 × 78 (A), 40 × 84 (B). The trunk is white, 6 wide, with 30 to 45 showing, and two white boughs rise in
  a Y under the crown.
- Marks: dark dashes 2 to 3 pixels long, every 3 to 5 pixels down, on alternate sides.
- Crown: four or five separate round lumps 16 to 24 across, one on top, with trunk showing between them. Lighter
  than a broad tree's.
- Palette, bark: `#4c4e41` `#716a5b` `#988b7c` `#bdb0a2` `#e0d7cd`. Green crown: the broad crown's ramp a step
  lighter. Golden crown (B): `#3c3e1f` `#616128` `#82802c` `#a19a2f` `#c1b236` `#decc3f` `#f4e755`.
- Spread: B's three stand within 5 tiles of one another and are all golden. A's stand alone.

**Spruces** (A: nine, of three sizes; B: one).
- Size: 40 to 45 × 66 to 80 (tall), 30 × 45 (middle), 22 to 25 × 34 to 40 (young).
- Shape: a point on top and four or five tiers (three or four when young). Each tier is a skirt of drooping boughs
  ending in points, a lighter rib down each bough, dark under each tier. A short trunk, 5 wide and 6 high, with roots.
- Palette (B): `#0f251e` `#173727` `#214930` `#2d5d35` `#3b703a` `#4a863f` `#629b38`. Bluer and darker than a broad
  crown, and the darkest thing in the meadow.
- Spread: in A, one tall with one or two young within 3 tiles; stands 8 or more apart.

**Young trees.** Round ones are 30 to 38 × 38 to 50 with five or six small lumps and a trunk 4 wide (A: five; B:
three, bushier and darker). Young spruces are above. In A one young spruce stands right in front of a round tree, so
the two overlap: stands may.

**Bushes and shrubs** (A: about eight, mostly at the dim edge; B: about eight).
- Size: 24 to 26 × 20 to 22. Round and dense, four to six small lumps, darker than a tree's crown with a light top.
  Grass tufts at the foot.
- B has two in flower: one with five white blooms 4 × 4 on top, one with pink rose-like blooms.
- Spread: along the edge and beside trees; in B, in twos and threes at the south edge.

**Ferns** (A: about twelve). 24 × 26. Seven to nine fronds fan from one root, each a rib with ladder leaflets,
light yellow-green at the tips (`#9dcc2e`), dark between (`#124117`). Near trees and at the edge.

**Tufts of tall grass.** About 10 × 10: five to eight bright blades. At the foot of boulders, logs and trunks, and
loose in the grass.

**Grass.**
- A, at game size: a flat mid green with clover laid over it. A clover is three leaflets of 2 × 2 or 3 × 3 pixels,
  a tone or two lighter than the body. Clover grows in drifts 3 to 6 tiles across, a leaf every 5 or 6 pixels
  inside a drift and almost none between drifts.
- B, at game size: mottled. Dark blue-green blotches 4 to 8 pixels across, light yellow-green flecks of 1 to 2
  pixels, and single pixels of pink, white, yellow and blue: tiny flowers in the grass.
- Light and dark patches run 3 to 6 tiles across in both.
- Palette (B): `#27442c` `#3d6b34` `#4d8234` `#568e35` `#5e9535` `#77a73a` `#b7be59`. Its sunlit middle reaches
  `#6d9c32`.
- Edges: where grass meets the pond, blades hang over the bank raggedly, in clumps 2 pixels wide and 1 to 3 long.
  Where it meets the cave it does not end: it dims.

**Flower clusters.**

| Colour | Where | Size | Blooms | Palette |
| --- | --- | --- | --- | --- |
| Yellow | A (about 22), B | 22 × 22 with leaves | five or six, 5 × 5, four petals round an orange heart, on leafy stems | `#907816` `#caa324` `#ecc637` `#fae658` |
| White | A (about 22), B | 16 × 12 | four, 4 × 4, a tan heart | `#d1cfa0` `#ede5be` `#faf4d5` `#fdfcef` |
| Pink | B | 16 × 13 | five or six, round, 4 to 5 | `#ae6168` `#c57c85` `#dc9ea3` `#e9c4c8` |
| Magenta | B | 16 × 13 | five | `#8f5367` `#b5647c` `#e169a0` `#f396bd` |
| Peach | B | spread over several tiles | 4 × 4, a red heart | `#ab7245` `#c48154` `#dfa054` `#f0c35e` |
| Blue spikes | B (five groups) | 20 × 24 | three spikes, each 4 to 5 wide and 14 to 18 tall, tapering, lighter at the tip | `#30476c` `#445f8e` `#657eb0` `#94a9d7` `#b5d1ea` |

A cluster is one colour. Clusters of one colour lie near one another; here and there two colours meet (pink beside
white in B). Leaves: `#1c5716` `#317e19` `#4b8f1d` `#76b024`.

**Mushrooms** (A: about fourteen). A large one is a cap 10 × 6 on a pale stem 3 × 5; small ones are 5 × 5. In twos
and threes at the foot of trees and boulders, and two on a log. `#4f3f1b` `#785e27` `#9a7833` `#bf9b45`, stem `#d7c290`.

**Fallen logs** (A: two; B: one).
- A's are 60 × 22 to 30, lying a little aslant (one end 8 pixels higher). B's is 40 × 16.
- One end is hollow: a ring of pale wood round a dark hole. The top is lit, the underside dark. Mushrooms, moss,
  stones and white flowers grow on and round them.
- `#37281f` `#513627` `#6e4b33` `#8c6540` `#b28d52` (B).

**Cut stump** (B: one). 20 × 18. A pale oval top 16 × 8 with a ring and a dark heart, bark 10 high, roots flaring to
24. `#443121` `#63452c` `#825b38` `#a67c47`, top `#c99c59` `#e3bd72`.

**Boulders** (A: six; B: two clusters).
- A's are single, 25 to 27 × 20 to 22, with moss on the upper left, a crack, and grass blades across the foot.
- B's are clusters of two to four stones, 34 × 24 to 30, with three or four pebbles of 3 to 4 pixels round them,
  moss on the tops, and in one case small pink flowers.
- `#383d32` `#545449` `#6f6d5d` `#95907e` `#b9b297` `#d6cebd` (B).

**Animals.**

| Animal | Size | What it is | Palette |
| --- | --- | --- | --- |
| Fawn (one in each) | 23 × 29 | Stands side on, head turned. Ears 7 tall, white spots on its back, pale muzzle and belly, a white tail, thin legs | `#473217` `#6f4e24` `#92602a` `#a8763b` `#c4955c` `#e4c28e` |
| Fox (A) | 22 × 18 | Pointed ears, white chin, chest and tail tip, dark legs | `#4a2e12` `#77471d` `#a45821` `#c36d2d` `#df7f35` `#dbaa6a` |
| Brown rabbit (A) | 11 × 14 | Sits facing us, ears up | `#5b4320` `#815e2f` `#a87d43` `#cb9a55` `#e9bc70` |
| White rabbit (B) | 14 × 13 | Side on, grey shading, pink inner ear | `#848173` `#b0aa9b` `#d2cabb` `#eee9de` |
| Bluebirds (A: three; B: two) | 10 × 9 | A blue back, a pale belly, a dark eye. One on a stone, the rest on the grass | `#263845` `#324e6a` `#416893`, belly `#d9c9a6` |
| Orange butterflies (one in each) | 10 × 8 | Four wing lobes with dark veins and a dark body | `#695023` `#946524` `#c48d35` `#edb541` `#f9d765` |

They are edged in dark brown. Ours end in a darker step of their own colour (style rule 1).

B also has one warm glint in the grass at its left edge, a 3 × 3 light in a halo about 12 across. It is not in the
brief. It is noted for the owner (§10) and not built.

**The pond of B.**
- Size: its water is 279 by 75 picture pixels, so about 9 tiles by 2.5: a wide, shallow oval, three times as wide
  as it is deep, in one piece, at the north of the place. It takes about a sixth of a screen's height.
- North bank: grass, then a cut of earth 2 to 3 pixels high (`#685d38`, `#50482d`, `#3d3723`), then a pale wavering
  water line a pixel wide (`#6b9789`), then water.
- Water: `#264442` `#2c5956` `#2b6669` `#377775`, with short pale level strokes (`#498379`).
- Other banks: grass and flowers run to the water, with tall blades and reeds standing in front of it.
- On it: five or six pads, each 8 to 10 × 4 to 5 with a notch (`#3a6733` `#4d7e37` `#67943c` `#88ae4a`), in one
  group away from the bank; one pink lily 8 × 6 (`#d78495` `#e9a2ad` `#ecc1ca`) and a peach bud.
- A's pond adds what B's lacks: grey-brown stones 6 to 8 across set in the north bank's cut, a group of stones in
  the water, and reeds with yellow heads.

**The edge.** Along a line outward from A's middle, tile by tile, the grass's brightness runs 95, 93, 73, 59, 48,
23, 11, 5, 0. So it halves about every tile and a half and is gone in six. It stays green all the way
(`#226717`, `#113f10`, `#09200b`) with no blue in it. Bushes, ferns, flowers and two trees stand in the dim part.
B's fall is steeper (130, 75, 32, 3: three tiles) and ends at rock walls whose tops carry turf.

### 1.3 The study: light and foliage

`study/light-and-foliage.webp` is, byte for byte, the picture already kept as reference 04
(`docs/art/references/cohesive/04-dark-forest.webp`: the same SHA-256, `216b7a0c…f62b`, 800 × 450). So it is a study
reference as 01 to 08 are, and its whole screen is already measured as `scene-dark-forest`. Its scale is 800 / 480,
1.67 picture pixels to an art pixel.

Measured (the reviewer's figures, checked against the picture):

- **Dark.** 71 % of it is near black and 86 % under a brightness of 64. The lit ground's middle brightness is 63;
  a tenth of it is over 113.
- **Pools.** Light lies in pools 3 to 6 tiles across, with soft columns of light slanting down into them from the
  top of the screen.
- **Shade keeps its hue.** The ground is hue 90 to 97 at every brightness. Darker foliage turns only 10 to 20°
  cooler (102 to 112) and grows *more* saturated (65 to 90 %); the lights are less saturated (about 50 %). Teal or
  blue is 3 to 5 % of any band. Dark over lit is about (0.44, 0.42, 0.36). So its shadow is a deep, saturated green.
- **Lit top edges.** Where light reaches a plant, its upper edge is its lightest part. Nothing has a dark rim on
  its lit side.
- **Warm against cool.** Orange mushrooms glow and pool warm light on the ground for about a tile and a half round
  them. Warm earth and orange are 3.3 % of the lit pixels.
- **Motes.** Single pale pixels float in the lit air.
- **Ground cover.** Large separate clumps of three or four round leaves, 12 to 15 art pixels across, scattered and
  overlapping, dark ones set against light ones; ferns; short round conifers; pebbles; and pinkish-brown earth
  showing through the green in patches.
- **Framing.** Masses of near-black rock stand close round the lit ground.

What is taken from it is these principles, in §2.10. No shape, sprite or colour of it is taken.

### 1.4 Ours beside theirs

Ours is `docs/shots/places/meadow-screen.png`, `meadow-alive.png`, `trees.png` and `standing.png`.

| Element | The owner's | Ours now | The gap |
| --- | --- | --- | --- |
| Grass | Clover in drifts, blotches, flecks of tiny bloom | Grain, swaths, a tuft or leaf decal on 6 tiles in 10 | No clover, no blotches; cooler and flatter |
| Grass edge | Ragged blades over the bank | A smooth bulge with a dark rim | No blades |
| Broad tree | 70 × 68, a dozen lumps, dark gaps, a flared trunk | 36 × 44, five pale masses, a thin trunk; one or two a meadow | Half the size, a quarter of the tones, a twentieth of the number |
| Birch, spruce, young trees | Three kinds in several sizes | None | All missing |
| Bush | 25 × 21, dense and dark, some in flower | 20 × 13, pale and flat | Small and pale |
| Fern | 24 × 26 | None (the skywell's fanleaf is another plant) | Missing |
| Tall grass | A tuft 10 × 10 at the foot of things | A clump 13 × 17, with brown seed heads, strewn evenly | Too tall and too brown |
| Flowers | One colour to a cluster, up to 22 across, six colours and blue spikes | 12 × 10, three colours mixed tile by tile, one tile in five | Small, mixed, evenly spread |
| Mushrooms, logs, stumps | Brown mushrooms, three logs, a stump | None in a meadow | All missing |
| Boulder | 26 × 21, warm grey, mossy, pebbles round it | 16 × 12, violet-grey (`Palette.Stone`), alone | Small, the cave's colour, alone |
| Animals | Fawn, fox, rabbits, bluebirds, butterflies | Sky-blue motewings | Five missing |
| Pond | A rounded pond in the meadow under the day | None in a meadow (the dark Hushpool is a place of its own) | Missing |
| Spread | About 22 trees, 45 flower clusters, 12 ferns, 14 mushrooms, 6 boulders and 2 logs on about 860 tiles | 1 or 2 trees, 1 to 3 boulders, 2 to 4 bushes, flowers one tile in five | A lawn against a wood's edge |
| Edge | Dims over six tiles, green | Dims over six tiles (three of rim, three of fringe), blue under the rim | The same shape; ours is bluer |
| Light (the study, and both drafts) | Pools, shafts, dappled shade, lit top edges, warm glow, motes | An even day with a faint cloud shadow, short faint rays, an oval shadow | Even and cool |
| Ground cover (the study) | Leafy clumps, bare earth showing through | None | Missing |

---

## 2. The look at game scale

### 2.1 The scale

**2 picture pixels are 1 art pixel. 32 picture pixels are a tile.** Three things say so:

- the animals' blocks are 2 picture pixels;
- the glowcaps in A's cave rooms are 12 × 15 at that scale, and ours are 13 × 10;
- the owner says the pictures are more zoomed out than play. At 2 to 1 a screen shows 960 × 540 of a picture,
  which is less than either picture. At 3 to 1 it would show 1440 × 810, more than the whole of B.

So A is 43 tiles by 36 and its lit meadow about 39 by 28, which is our meadow's size already (39 to 45 by 23 to 27
of sky). B's lit ground is about 37 tiles by 14.

**Rooted things are drawn at 2 to 1.** A tree four tiles across is the largest change of the milestone.

**Animals are drawn at three quarters of that.** At 2 to 1 the fawn is 23 × 29, and the delver's figure is about 20
high in a frame of 16 × 24: the fawn's ears would stand over the player's head. At three quarters it is 17 × 21,
with its back at the delver's waist. This is the one place the plan leaves the pictures' proportions, so the lab
shows both sizes beside the delver and the owner chooses (§10).

**Flowers that lie flat keep inside a tile** (16 × 16), so A's leafy yellow cluster (22 × 22) is drawn at 16 × 15.
The blue spikes are tall and stand.

### 2.2 Ramps

Art is painted as it looks in full white light (guide §5.9). Under the day a meadow is multiplied by
`Daylight.Sun` (255, 248, 226) and by the cloud shadow, 0.93 on the mean. So an art tone is a shown tone divided by
(0.93, 0.905, 0.824). The table gives the **art** tones for `Palette.cs`, each derived from the tones sampled in
§1.2. The lab compares ours *under the day* with the owner's (§7).

Every ramp's darkest step has a brightness of 49 or more, clear of the lab's near black (38). The pictures' own
darkest outline greens (`#0d290e`, `#0f251e`) are 28 to 30 and would break rule 1, so they are not used.

| Ramp (`Palette`) | For | Art tones, dark to light |
| --- | --- | --- |
| `Meadow` | grass | `#2a4b35` `#42763f` `#508c3e` `#5c9d40` `#6aaa40` `#85bb46` `#a8d154` `#c5d26c` |
| `Canopy` | broad crowns, bushes, ferns, leaves of flowers | `#1e452f` `#2b5f37` `#3e7e3b` `#5a9f3e` `#7fb237` `#abd53e` `#dbf15d` |
| `Needle` | spruces | `#193d2f` `#23513a` `#306740` `#3f7c46` `#50944c` `#69ab44` |
| `Gold` | a golden birch | `#505229` `#737532` `#9a9837` `#c3ba3e` `#e9db4a` `#ffff67` |
| `Bark` | trunks, logs, stumps | `#433224` `#604531` `#7e5b3b` `#9f744b` `#cea46c` `#f4d18a` |
| `Birchbark` | a birch's trunk; step 0 is its marks | `#52564f` `#83807c` `#b4acac` `#dcd7dd` `#fdfeff` |
| `Fieldstone` | boulders, pebbles, bank stones | `#3c433d` `#5a5d59` `#777871` `#a09f99` `#c7c5b7` `#e6e4e5` |
| `Pool` | the meadow's water | `#294b50` `#2f6268` `#2e717f` `#3b838e` `#4e9193` `#73a7a6` |
| `Bank` | the cut of earth at a pool's north bank | `#423d2a` `#565037` `#706744` `#9a8b5f` |
| `Buttercup` | yellow blooms; heart `Fox[3]` | `#9b851b` `#d9b42c` `#fedb43` `#fffe6b` |
| `Daisy` | white blooms; heart `Poppy[2]` | `#dcd3cc` `#f7f3f0` `#ffffff` |
| `Rose` | pink blooms, the pink lily | `#bb6b7e` `#d489a1` `#fbb3d2` `#ffd1ee` |
| `Campion` | magenta blooms | `#9a5c7d` `#c36e96` `#f274c2` `#ffa6e5` |
| `Poppy` | peach blooms; heart `Copper[2]` | `#b87e54` `#d38f66` `#f0b166` `#ffd772` |
| `Spire` | blue spikes | `#344e83` `#4969ac` `#6d8bd6` `#9fbbff` `#c3e7ff` |
| `Pad` | lily pads | `#3e723e` `#538b43` `#6fa449` `#92c05a` |
| `Mushroom` | caps; step 4 is the stem | `#554621` `#81682f` `#a6853e` `#cdab54` `#e7d6af` |
| `Fawn` | the fawn | `#4c371c` `#77562c` `#9d6a33` `#b58248` `#d3a570` `#f5d6ac` |
| `Fox` | the fox, a butterfly's inner wing | `#503316` `#804e23` `#b06128` `#d27837` `#f08c40` `#ebbc81` |
| `Hare` | the brown rabbit | `#624a27` `#8b6839` `#b58a51` `#daaa67` `#fbd088` |
| `Frost` | the white rabbit | `#666967` `#8e8f8c` `#bdbcbc` `#e2dfe3` `#ffffff` |
| `Bluebird` | the bluebird; step 4 is its belly | `#293e54` `#365681` `#4673b2` `#779edf` `#e9dec9` |
| `Wing` | the butterfly | `#71582a` `#9f702c` `#d39c40` `#ffc84f` `#ffee7b` |

- Violet blooms keep `Palette.Bloom`. `Palette.Leaf`, `Stone`, `Wood` and `Water` do not change, so reeds, the
  greatfern, the fanleaf, moss, the mossback and the dark pond keep their colours.
- Six or seven steps is more than the guide's "two to five tones to a material". The owner's crowns use seven.
  Decision 0078 says so. A picture uses at most five of a ramp's steps in any one lump or body.
- Each new ramp is named in `Palette.Ramps`. Each that a flat picture uses is added to `TerrainPainter.FlatRamps`,
  or a flower at a wall's foot will not step down into its shadow.
- These are first tones. The lab's rounds move them (§7).

### 2.3 Grass

Grass is the ground look of `grass`, and `sky-grass` shares it (`TerrainLooks.SkyOf`). `sky-petalfall` takes the
same tones. So **the glade's, the grove's and the skywell's grass change with the meadow's**: one grass in the world.

`GroundLook` gains what the painter needs (all off by default, so no other ground moves):

| Field | Meadow grass | What it does |
| --- | --- | --- |
| `Tones` | `Meadow[1..4]` | shade, dark, body, light, as now |
| `Edge`, `Shadow`, `DeepShadow` | `#3a6a38`, `Meadow[0]`, `#213a30` | as now |
| `Swaths`, `SwathShift` | 130, 6 | as now: long soft patches a tone either way |
| `Blotches` | 120 | **new**: small dark patches a tone down, from two lattices of 8 and 4 pixels |
| `Clover`, `CloverLit` | `Meadow[5]`, `Meadow[6]` | **new** |
| `CloverThick` | 96 | **new**: where the drift is under this, no clover grows |
| `Blades`, `Grain` | 70, 95 | fewer than now (the clover carries the texture) |
| `Flecks`, `FleckTones` | 5 in a thousand; `Daisy[1]`, `Buttercup[2]`, `Rose[2]`, `Spire[3]` | **new**: single pixels of tiny bloom |
| `Fringe` | true | **new**: its edge over lower ground is blades (below) |
| `Decals`, `DecalTiles` | tufts and a sprig only; 180 | the clover and stone decals go; large leaves are the flat `leaf-clump` (§2.5) |
| `Bare`, `BareTones`, `BareEdge` | 26 for `grass`, 6 for `sky-grass`; a warm earth ramp | **new**: bare earth showing through (below) |

`GroundColour`, for a look with clover, in this order:

1. **Body.** As now from the swaths. Then a blotch: where `Lattice(wx, wy, 3) + Lattice(wx, wy, 2) / 2` plus a
   dither of 0 to 39 is under `Blotches`, the body goes a tone down.
2. **Clover.** `drift = (2 · Lattice(wx, wy, 6) + Lattice(wx, wy, 4)) / 3`: how thick clover grows here, over 64
   pixels, so that a drift is 3 to 6 tiles across. Cells are 5 pixels across and 5 down, each second row moved 2 across. A cell holds a leaf if its hash,
   under 256, is under `(drift − CloverThick) · 3`. The leaf sits at a jitter of 0 to 2 across and 0 to 1 down, and
   is one of four shapes:

   ```
   .C.c.    Cc.    .Cc    Cc
   CcdCc    cdC    Ccd    cd
   .c.c.    .cc    .c.
   ..c..
   ```

   `C` is `CloverLit`, `c` is `Clover`, `d` is two tones under the body (the shade between leaflets). A pixel looks
   at its own cell and the cells west, north and north-west: four hashes at most.
3. **Blades**, then **grain**, as now.
4. **Flecks.** Where `Lattice(wx, wy, 5)` of its own salt is over 140, 5 pixels in a thousand are a fleck. Its
   colour is by an 8 by 8 pixel cell, so flecks near one another match.

- Cells are 5 pixels and never 4 or 8: a lattice that divides a tile would show in the lab's `repeat`.
- In a wall's shadow or a rim, clover steps down with the ground (the `Shaded` pixels take no clover).
- Dark and light are set against each other: a clover leaf is always two tones over the body it lies on, and a
  blotch always lies a tone under, so the texture keeps its contrast in a dark swath as in a light one.
- The mock-up (`mock/grass.py`) showed that these rules give clover that reads at game size. Its first tones were
  too grey and its clover too even; the tones above are lifted, and `CloverThick` is what makes bare ground between
  drifts. Expect two or three rounds.

**Bare earth showing through** (the study; B shows earth at the foot of its birches and round its stump).
- A field of blobs two tiles and more across: `bare = (2 · Lattice(wx, wy, 5) + Lattice(wx, wy, 3)) / 3`, of its
  own salt. Where it is under the look's `Bare`, and the clover's drift there is under `CloverThick`, the pixel is
  earth and not grass.
- `Bare` is the one field in which `grass` and `sky-grass` differ: 26 on the fringe's grass and 6 under the sky.
  They stay one material in every other way.
- Earth is a warm pinkish brown, `Palette.Earth`, four tones measured from B's earth at step 1 (first try:
  `#6b4a3c` `#86604c` `#9c745a` `#b48a6c`), with a grain and no clover, blades or flecks.
- Its edge with the grass is the grass's own fringe of blades: the field's value stands in for the distance, with
  the same teeth, the outermost grass pixel `Edge`.
- It reads the place alone, so no tile and no neighbour.

**The grass edge.** Where grass lies over a lower-ranking ground (loam, earth, silt, water), `OpenTile` now draws a
smooth bulge with a rim a pixel wide. For a look with `Fringe`:

- the bulge gains teeth: `Hash.Below(wx >> 1, wy >> 1, salt, 4)` pixels more, in cells of 2 by 2, so blades poke
  out 0 to 3 pixels in clumps 2 wide;
- the outermost pixel of grass is `Tones[3]` (a lit tip) where the lower ground lies north or west of it, and
  `Edge` where it lies south or east (the blades hang over, their underside in shade);
- the lower ground takes its own `Shadow` for one pixel south and east of the grass.

This is grass's edge only. Rock's edge is still never roughened by a hash (decision 0022); the fringe touches no
wall and reads the same eight neighbours `OpenTile` already reads, so `Reads` stays 2.

### 2.4 Trees

All trees: a picture anchored at the middle of its trunk's foot, never mirrored, three frames of sway
(`ObjectArt.Sways`), a foot of grass blades in `Meadow[4]` and `Meadow[5]` across the lowest two rows of the roots.
`Blocks`, family `bough`, no health: they stand for ever, as `leaf-tree` does now.

**Designs are grown by rule from a design number, not written out as tables**, so variety is cheap. A kind has six
designs unless said. `PictureAt` picks one by a hash of the place, as now.

**The crown painter** (`ObjectArt.Crowns.cs`, new; the blossom tree keeps the old `Crown`).

A crown is lumps, back to front. For each pixel of a lump with middle (cx, cy) and half sizes (rx, ry):

```
nx = (x + 0.5 − cx) / rx      ny = (y + 0.5 − cy) / ry      r = √(nx² + ny²)

edge, on the underside (ny > 0.1): leaf points, 4 pixels apart
    t = (x + phase) mod 4
    e = 1.0 + (t is 1 or 2 ? 0.20 : 0) − (t is 0 ? 0.10 : 0) + (a hash of the tooth in −1, 0, 1) · 0.06
edge, above: clumps of 2 by 2
    e = 1.0 + (a hash of (x >> 1, y >> 1) in −2 … 2) · 0.05
outside if r > e

z   = √(1 − min(1, r²))
lit = −(0.55 · nx + 0.83 · ny) · 0.75 + 0.3 · z
tone = lit > 0.74 ? 5 : lit > 0.50 ? 4 : lit > 0.22 ? 3 : lit > −0.12 ? 2 : 1

leaves: cells 3 by 3, each second row moved 2 across; a hash of the cell under 100
    under 20, and tone ≥ 2: a tone up (6 at most: the glint)
    over 62, and tone ≥ 2:  a tone down
underside: where ny > 0.1 and r > e − 0.30, tone 1 at most; where r > e − 0.12, tone 0
a lump shades the lump behind it for two rows under its lower edge: 2 at most, a tone less in the first row
the edge of the whole crown:
    a pixel whose lower or right neighbour is empty: tone 0, or tone 1 where its upper or left is empty too
    any other edge pixel (it faces up or left): its lump's own tone, a step up where that is 3 or more
```

**Top edges catch the light** (B's crowns and the study; review S1). The first rule put a dark ring all round, which
read as an outline. Now only the side away from the light is dark, and the lit side ends in a rim of light. The same
goes for a bush, a fern's tips, and the top edge of each tier of a spruce (`Needle[5]` along it). And **leaves in
shade are cool and dull**: tones 0 to 2 of `Canopy` and `Needle` are the bluer, deeper greens, tones 4 to 6 the
yellow ones, so a crown turns hue with the light as B's do.

Sway moves each lump's cx by −1, 0 or +1; the trunk stays.

**The trunk.** From the foot to where the crown begins, bending by `lean · t²`. Its half width is `wide / 2`, and
in its lowest 7 rows it flares by `(flare − wide) / 2 · f^2.2`. Tones across: `Bark[1]` at the left edge, `Bark[3]`
from −0.7 to −0.2 of the half width, `Bark[2]` to 0.35, `Bark[1]` beyond, `Bark[0]` at the right edge. Furrows: one
cell in seven of (x, y / 3) a tone down, one in eleven of the lit strip a tone up. Four root fingers 3 to 5 long
step down and out from the flare. Two boughs 2 to 3 thick run from the trunk's top to lumps on either side.

The mock-up (`mock/tree.py`) showed on its second pass that this reads as the owner's tree at game size: a round
lumped crown with dark gaps and a serrated underside. Two faults were left for the builder's first round: **the
trunk was too long and too straight** (the numbers below shorten it), and **the lights were too few** (raise the
share of tones 4 and 5 towards a fifth of the crown).

| Kind | Picture | Crown | Trunk | Designs by rule |
| --- | --- | --- | --- | --- |
| `leaf-tree` | 76 × 80 | 64 to 72 × 48 to 54, `Canopy`, 11 to 13 lumps of rx 8 to 12, ry 6 to 8: one or two on top, then rows of three, three or four, three or four, and two, each moved up to 2 | `Bark`, 9 wide, flare 16 to 20, 18 to 22 showing, lean −3 to 3 | six |
| `young-tree` | 38 × 50 | 30 to 36 × 26 to 30, `Canopy` a step lighter (tones 1 to 6 for 0 to 5), five or six lumps of rx 6 to 8 | `Bark`, 4 wide, flare 8, 10 to 14 showing | four; two are bushier and a step darker (B's) |
| `birch`, `golden-birch` | 46 × 86 | four or five lumps of rx 8 to 12, apart, one on top, with trunk between. `birch`: `Canopy` a step lighter. `golden-birch`: the same shapes in `Gold` | `Birchbark`, 6 wide, flare 9, 30 to 44 showing; dashes of step 0, 2 to 3 long, every 3 to 5 rows, on alternate sides; a Y of two boughs | four shapes, the same for both kinds |
| `spruce` | 46 × 80 | see below, `Needle` | `Bark`, 5 wide, 6 showing, flare 9 | four: two tall, two middle (30 × 46 in the same picture) |
| `young-spruce` | 30 × 46 | three or four tiers | `Bark`, 3 wide, 4 showing | three; one is squat and round, about 28 × 32 in three round tiers, as the study's short conifers are |

Seeds for the first two `leaf-tree` designs, which the mock-up used (cx, cy, rx, ry in a picture of 72 × 76, back
to front); the rule should grow others like them:

```
(37,11,11,8) (24,14,10,8) (50,16,10,8) (13,24,10,8) (36,22,12,8) (60,27,9,8) (24,31,11,8)
(48,32,11,8) (11,38,8,6)  (36,41,12,8) (61,40,8,7)  (22,46,10,6) (50,47,10,6)

(33,10,11,8) (47,13,10,8) (20,17,11,8) (58,23,10,8) (34,21,12,8) (10,28,8,7) (46,31,12,8)
(24,32,11,8) (60,37,8,7)  (13,41,9,7)  (36,42,12,7) (52,46,9,6)  (25,47,9,6)
```

**A stand of birches turns gold together, and generation says so.** `golden-birch` is a kind of its own with the
birch's shapes in `Gold`, strewn as its own stand (§3.4). A jittered grid in the client would split one stand in
ten (review S9), and the owner's three golden birches stand together.

**The spruce.** Tiers from the top down. Tier k of n is a skirt: half width `3 + k · (base − 3) / (n − 1)`, height
`total / n + 3` so that each overlaps the one below by 3 rows. Its lower edge is points every 5 pixels, 2 to 4
long, longest at the middle. Boughs droop: a rib of `Needle[4]` every 5 pixels across, slanting out and down, lit
(`Needle[5]`) on the upper left third. Between ribs `Needle[2]` and `[3]`. The lowest 2 rows of a tier are
`Needle[1]`, and the tier below is `Needle[0]` for 2 rows under it. The whole leans up to 1 pixel. Its tip is 2
wide. Sway moves the top two tiers.

### 2.5 Undergrowth

| Kind | Picture | How it is made | Feet |
| --- | --- | --- | --- |
| `bush` (redrawn) | 26 × 22 | Four to six lumps of rx 5 to 7 by the crown painter, `Canopy` tones 0 to 4 with a lit top lump. Five designs: three green, one with five white blooms (`Daisy`, 4 × 4) on its upper lumps, one with pink (`Rose`). Blades at its foot | `Blocks`, `Low`, as now |
| `fern` | 24 × 26 | Seven to nine fronds from one root, by the greatfern's method (a stalk with leaflets either side), fanned from 25° to 155°, 9 to 14 long, drooping 0.2 to 0.5. `Canopy`: stalk 2, leaflets 3 to 5 by the way they face, tips 6. Three designs | walked through |
| `tall-grass` (redrawn) | 12 × 12 | Five to eight blades, 6 to 11 long, `Meadow` 2 to 7, no seed heads. Three designs | walked through, as now |
| `leaf-clump` | 12 × 12, flat | Three or four round leaves, each 4 to 6 across, from one middle, in `Canopy`: two designs in tones 1 to 3 (dark), three in 3 to 5 (light), each leaf lit along its upper edge. Six designs, not mirrored. Dark ones lie beside light ones by the chessboard | lies flat |
| `blue-spikes` | 20 × 24 | Two or three spikes on leafy stems. A spike is 4 to 5 wide and 12 to 18 tall, tapering to one pixel, of florets 2 × 2 in `Spire` 1 to 3 with tip `Spire[4]`, lit on the left. Leaves `Canopy` 2 to 4. Three designs | walked through |

### 2.6 Stones, logs, stumps, mushrooms

- **`boulder`** (redrawn), in `Fieldstone`. Four designs: two single (24 to 27 × 19 to 22), two clusters of two or
  three stones (34 × 26). A stone is the present boulder's method, larger: an uneven round, lit as a sphere, tones 1
  to 5, its edge 1 on the lower right and 2 on the upper left. Moss: over the upper-left third, `Canopy[3]` and
  `[4]` in clumps of 2 by 2 on two pixels in five. One crack of `Fieldstone[1]`. Blades across the foot. One
  cluster carries three pink blooms (`Rose`, 3 × 3) in its moss, as B's does. `Blocks`. **Now also `Low`**: a shot
  flies over, and a bird may sit on it (§5).
- **`pebbles`**, flat. Two to four stones of 3 to 5 pixels in `Fieldstone` 1 to 5. Six designs. Not mirrored: a
  thing lit from one side is never mirrored (decision 0076), so it has more designs instead.
- **`mushrooms`**, flat, within a tile. Six designs, not mirrored: one large (cap 10 × 6 over a stem 3 × 5); one
  large with one small, twice; three small (5 × 5); two middling, twice. Caps `Mushroom` 0 to 3, lit upper left, a dark underside of one
  row; stems `Mushroom[4]`.
- **`amber-caps`** (the name is the owner's), flat: two or three small mushrooms whose caps glow a warm orange
  (`Flame` 2 to 4; the caps are its glow picture). It is a light: `LightKind(3, (255, 170, 80))`, listed in the
  chunk's `Lights` as the pale lily is, with a halo of radius 10 in the same colour (`ObjectArt.Halo`). Three
  designs. It is the meadow's warm light against its cool edge (§2.10). With `Look.AmberCaps` off, one
  line, it gives no light in the client and shows as plain mushrooms; the tile stays, so generation does not move.
- **A fallen log is three tiles in a row**: `log-west`, `log-middle`, `log-east`, each `Blocks` and `Low`, family
  `wood`. A short log is `log-west` and `log-short-east`. **Logs and stumps stand for ever**, as trees do: they have
  no `Health`, so nothing takes a piece and no log is ever seen cut, and `Reach.Breaks` refuses them.
  - The art paints one whole log (58 × 24, or 40 × 18 short) into one canvas and cuts it at the tile lines into
    pictures 21, 16 and 21 wide. Each is anchored on its own tile, so the pieces meet exactly, and the log may lie
    aslant (its east end up to 6 higher) without a seam.
  - A cylinder in `Bark`: tones 3 and 4 along its top, 2 on its side, 1 and 0 under it; furrows along its length;
    moss of `Canopy[3]` on the top of one design. The hollow end is an oval 9 × 12 of `Bark[4]` and `[5]` round
    `Bark[0]`.
  - Three designs, chosen by the place of the west tile: hollow at the west with two mushrooms on top (A's), hollow
    at the east with a broken bough (A's second), plain with moss. Each piece's kind says how far west the log's
    west end is (`log-west` 0, `log-middle` 1, `log-east` 2, `log-short-east` 1), so the design is
    `Hash.Below(x − offset, y, …)` and `PictureAt` stays a function of the kind and the place, with no world.
- **`tree-stump`**: 22 × 19. A top oval 16 × 8 of `Bark[5]` with a ring of `[4]` and a heart of `[2]`; bark 10
  high of `Bark` 1 to 3, lit on the left; roots flaring to 22. Two designs (one with moss). `Blocks`, `Low`.

### 2.7 Flowers

**Changed by decision 0087 (step 9): a colour is a kind of its own, with stems of its own; a clump is laid by rule;
no `BloomOf`. What follows is the plan as it was.**

`flowers` and `flower-stems` stay one kind each, flat, picked as now (decision 0076).

- **Arrangements**: five, each up to 16 × 16, drawn as rows of letters as now: three to six blooms of 4 × 4 or
  5 × 5 on stems 4 to 9 long, with broad leaves at the foot (`Canopy` 1 to 4).
- **Colours**: yellow, white, pink, violet, magenta and peach. So thirty designs, mirrored.
- **A cluster is one colour, and like colours lean together.** In both pictures a cluster is one tile, rarely two,
  with the next 2 to 4 tiles off; neighbours often differ, but over a screen one colour gathers in one part.
  `ObjectArt.BloomOf(x, y)` gives a tile's colour: that of the nearest point of a jittered grid of 4 tiles, and for
  one tile in four (by its own hash) that of the second nearest. A point's colour is drawn by its hash with the
  weights yellow 28, white 28, pink 18, violet 10, magenta 8, peach 8. `PictureAt` takes the colour from it and the
  arrangement from the chessboard as now.
- **The glade's and the grove's flowers change with this**: the same kind, so the new arrangements and colours.
- Flowers picked come back in the colour they had, since the place gives it. Stems take their arrangement's stalks.

### 2.8 The pool's own things

In §4.

### 2.9 What a taller thing needs of the renderer

- **A side margin.** What stands is gathered from the view and one tile either side. A crown 72 across reaches 36
  pixels from its tile's middle. `WorldRenderer.SideMargin = 3`, beside `NorthMargin` and `SouthMargin`; 6 tiles
  south still covers a birch 86 high.
- **Shadows.** A tree's is its dappled shade (§2.10). For the rest, `ShadowWidth` 22 for a boulder, 20 for a bush,
  and `Picture` gains `ShadowHeight` (half the width if not said). A log's pieces carry one each.
- **Light.** A thing is tinted whole by the floor at its foot (`LightField.FloorAt`), as now. A tree in the fringe
  is a dark shape, as A's edge trees are.
- **A crown thins when the player is behind it** (step 7, decision 0082; `Look.CrownsThin`, one line to turn off).
  A crown four tiles across hides a figure for three tiles north of the trunk. A tree has a second picture for each
  frame in which every other pixel of the crown is dropped (those where x + y is odd), the trunk whole. It is shown
  while the player's figure overlaps the crown's box and stands behind the tree's base line. Each pixel is still
  wholly there or not, there is no shader, and nothing is made in a frame. Critters are still hidden. The owner
  judges it on the film.

### 2.10 Light and foliage, from the study

The owner: "for lighting and foliage design really learn from and lean into this look". What §1.3 found, turned into
what is painted. Everything here keeps the rules: no shader of our own; what is soft lies on the ground (pass 2) or
is added in the light's own passes (the light picture, and pass 7 with `Lighter`, where rays and halos are now); what
stands has hard edges. Decision 0085 holds it. Step 13 builds the light; the foliage parts are in the steps their
things are in.

**Light.**

| Principle | What is painted | Where |
| --- | --- | --- |
| **Dappled shade under trees** | A tree's shadow is a picture the size of its crown's footprint, to its lower right (a broad tree 60 × 26, a birch 34 × 16, a spruce 36 × 18, a young tree 26 × 12). It is the crown's own lumps flattened, in a deep green (`#123a1c`) at two strengths, a checked edge between them as a halo has. One cell in six of 3 × 2 pixels is a hole: a sun fleck, placed by a hash of the design and moved with the sway frame, so the shade stirs as the crown does | Pass 2, on the ground. `ArtLibrary.Shade(kind, picture)`, painted once a design and frame |
| **Pools of light** | (a) Cloud shade that reads as pools passing: `Daylight.Drift` 0.14 → 0.22, `DriftTiles` 9 → 6. (b) Each ray lands in a warm pool: a soft oval 2 to 3 tiles across in the sun's colour, in steps with a checked edge, added where the ray's foot is | (a) the light picture; (b) pass 7 |
| **Shafts** | Rays at the rim are longer and broader (3 to 5 tiles long, 14 to 20 wide), on one rim tile in two, breathing as now | Pass 7, as now |
| **Shade is deep green, not blue** | `Daylight.Shade` (78, 98, 140) → **(84, 104, 75)**, which is the sun times (0.33, 0.42, 0.33): the rim and the fringe dim towards a deep green, as A's edge and the study's shade do. `Look.GreenShade`, one line back to m16's blue | The light picture |
| **Warm against cool** | `amber-caps` on the fringe: a warm light of reach 3 and a warm halo, pooling orange on the dim grass (§2.6, §3.4) | Its light stamp and halo, as the pale lily's |
| **Motes** | Single art pixels of a warm white, added. They drift slowly up and across inside each ray and over sky ground within 3 tiles of the rim. Where each is comes from the clock and a hash of its ray's place alone, as `ObjectArt.PetalAt` places a petal; each is hidden for part of its loop. At most 20 a screen (`MotesDrawn`); `Look.Motes` turns them off | Pass 7 |
| **Top edges lit; shade cool and dull** | The crown painter's edge rule and the ramps' turn of hue (§2.4) | The pictures |

- The cloud shade and the green shade are the day's, so **the grove, the skywell and the glade change with them**.
  The dark pond has no day and does not.
- The rays' and pools' numbers are the owner's by feel, as decision 0072 says of the rays there are.
- The meadow's middle stays bright: none of this darkens it towards the study's 71 % of black. What the study
  teaches is contrast inside the lit part and at its edge.

**Foliage.**

| Principle | What is painted | Where |
| --- | --- | --- |
| Ground cover of leafy clumps, scattered and overlapping | `leaf-clump`, flat, strewn near trees and on the fringe, sometimes two side by side | §2.5, §3.4 lines 24 and 25 |
| Dark and light set against each other | Dark and light designs of the clump by the chessboard; clover two tones over its body; a spruce beside a broad tree by the strewing's stands | §2.3, §2.5 |
| Bare earth showing through | `GroundLook.Bare`, most on the fringe | §2.3 |
| Ferns | `fern`, near trees and on the fringe | §2.5 |
| Short round conifers | One design of `young-spruce` | §2.4 |

**Tests** (step 13, but for the foliage's, which are in their own steps):
- `LightTests.AMeadowsLightLiesInPools`: on a meadow's middle screen, lit, the ground's brightness at its 90th
  centile over its 10th lies within the span that A's middle and the study's lit ground show (both measured at step
  1 and written into the test). It fails with `Drift` at 0.
- `ATreesShadeIsDappled`: 10 to 25 % of the cells inside a broad tree's shade are holes, and the holes of two sway
  frames differ. `TheShadeAtTheRimIsGreen`: the fringe's lit grass is within 25° of the hue of full day's and is
  not bluer (fails at m16's shade).
- `MotesAreFewAndMakeNothing`: 1 to 20 on a rim screen, none on a screen with no ray or rim, and 240 frames
  allocate nothing. `AmberCapsPoolWarmLight`: the ground a tile from one is redder than it is blue, and it is in
  the chunk's `Lights` and in no list of what stands.
- The quads this adds (a shade a tree, a pool a ray, the motes) are counted in
  `PlaceCostTests.AMeadowsScreenDrawsABoundedNumberOfThings`.

---

## 3. The rules of nature

### 3.1 Where each rule lives

| Rule | Where | Why there |
| --- | --- | --- |
| What stands on which tile: trees, logs, stones, bushes, ferns, flowers, mushrooms, the pool | Generation: the ringed form's strewing | It stops feet, or is picked, or the simulation counts it |
| Stands, patches, near, clear of, how deep in, at the water | Generation: new fields of `RingStrewn` | They decide tiles |
| A flower's colour | Painting by place: a jittered grid, hashed | Nothing in the simulation turns on it, and a picked flower comes back the same |
| A stand of birches' gold | Generation: a kind of its own | A stand must agree, and a grid would split it |
| A thing's design | Painting by place: `PictureAt`, as now | The same |
| Clover drifts, blotches, flecks, bare earth, the grass edge | Painting by place: the ground painter | It is texture |
| Blades at the foot of a stone, a trunk, a log | Painted into the thing's own picture | They must overlap it |

Generation's rules are in tiles, so the simulation, the saves and the goldens hold them. Painting's rules read only
the place and the tiles within two, through `Hash` and `Noise`, so they are the same on every machine and whichever
chunk is painted first, and nothing of them is saved.

### 3.2 A place's own numbers

A place is laid whole from its structure's own generator when it is placed, before any chunk asks (decisions 0052,
0053 and 0070), so it is already the same whichever chunk is made first. Two changes keep it tuneable:

- **Lobes and doors are drawn as now**, in the same order, from the same generator. So a place's shape and its
  doors are what version 63 drew for it.
- **Then one number is drawn, the place's `nature`**, and everything else draws from generators of its own:
  the pool from `Mulberry32(Hash.Mix(nature, Hash.Text("pool")))`, and strewn line i from
  `Mulberry32(Hash.Mix(nature, Hash.Text($"strewn.{i}.{letter}")))`. `Parts.cs` names them, and its test holds that
  none is shared.

So tuning one line in an art round moves nothing another line strews, as `Parts.cs` asks of every part. Nothing
takes a sine, a cosine or a power; distances are the most of across and down, in whole tiles.

**Where a ringed place stands moves once, at version 80, and then never for a change to what it strews.** A place's
position is drawn from the same generator straight after its letters (`Plot.cs`, `Plan.Sites.cs`). Today strewing
takes a number of draws that depends on its lines, so any change to a line would move the place. From version 80
strewing takes exactly one draw, so the position's draws no longer depend on what is strewn. At 80 itself every
ringed place (glade, pond, meadow, grove, skywell) is drawn to a new spot, with its old shape and doors, and what is
strewn in it falls on other tiles. Their rules do not change.

### 3.3 The new fields of a strewn line

`RingStrewn` (`Content/RingStrewn.cs`), each off by default:

| Field | Meaning |
| --- | --- |
| `GroupLeast`, `GroupMost`, `Spread` | Each thing placed brings a group: so many of its letter in all, the others within `Spread` of the first. A stand, or a patch |
| `GroupsApart` | No two groups' first tiles nearer than this. `Apart` is still between any two of the line |
| `Near`, `Within` | Only on a tile within `Within` of a tile holding one of the letters `Near` |
| `Off`, `Clear` | Never on a tile within `Clear` of a tile holding one of the letters `Off` |
| `From`, `To` | Only on tiles this deep in their band, counted from the band's outer edge (1 is its outermost ring); 0 is no bound |
| `Rows` | A stamp of several letters laid together, such as `["123"]`: all its tiles must be free, and it is laid whole or not at all |
| `Where` | `Anywhere`, `AtWater` (a tile of the band with pool water on one of its four sides) or `OffShore` (a tile of water with water on all eight) |

`On` may name the pool's letter as well as a band's: the line's tiles are then the pool's, and `StructureRules`
takes it only where the place has a pool.

How a line is strewn (review M2: in reading order a capped line filled the north and left the south bare, 99 % of
line 11's bushes in the northern half):

- **The eligible tiles**, a list made once a line: its band's (or the pool's) tiles that pass what does not change
  while the line is laid: `From` and `To`, the `Near` and `Off` maps, `Where`, and not reserved for a way in.
- **With `OneIn`**: the list is shuffled by the line's own generator (one draw a tile), then a roll for every tile
  of it in that order, used or not. So a line that reaches its `Most` has taken from all over the place.
- **With a count**: the count is drawn; each group's first tile gets `Tries` (8) draws among the eligible list, not
  the whole band, so a narrow rule (within 3 of a spruce, the deep middle, a free stamp) is not starved; the group's
  size is drawn; each further member gets `Tries` draws of a step of up to `Spread` across and down from the first.
- `Free` still checks, tile by tile, what changes as the line is laid: `Apart`, `GroupsApart`, what is taken, and
  the guard.
- **Nearness** is read from a map made once a line: for the letters of `Near` (and of `Off`), a sweep that gives
  every tile its distance to the nearest such tile, capped at 8. Two sweeps of the rectangle a map.
- **The guard, cheaper.** Before a thing that blocks is written, the walk from `@` must still reach every tile feet
  stand on (decision 0070). Now: if all eight tiles round it (round a stamp, the whole ring round it) are tiles
  feet stand on, it is kept with no flood, since the ring joins them. Only otherwise is the place flooded, with the
  thing's tiles taken out. `floods` counts floods as now.

`StructureRules` refuses, with a sentence: a `Near` or `Off` letter that is not of the legend; a `From` over a `To`;
a stamp whose letters are not of the legend or whose rows differ in length; `AtWater` or `OffShore` in a place with
no pool; a `GroupMost` under its `GroupLeast`.

### 3.4 The meadow's lines

The legend (letters are the meadow's own):

```
m  grass                       a  sky-grass                    w  pool-water
u  leaf-tree     y  young-tree     B  birch     N  spruce     n  young-spruce
1  log-west      2  log-middle     3  log-east  T  tree-stump z  boulder
c  bush          X  bush on grass (the fringe)
F  fern          E  fern on grass (the fringe)  i  tall-grass V  blue-spikes   q  reeds
v  flowers       M  mushrooms      s  pebbles   l  lily-pads on pool-water
4  log-short-east              D  golden-birch
K  leaf-clump    H  leaf-clump on grass          A  amber-caps on grass      I  flowers on grass
```

The lines, in order. Trees come first and far apart, then what grows by them, then the pool's own, then flowers.
`trees` is `uyBDNn`; wherever a rule below names `B`, it names `D` too.

| # | Letter | On | How many | Rules | The owner's rule it keeps |
| --- | --- | --- | --- | --- | --- |
| 1 | `N` spruce | a | 2 to 3 stands of 1 to 2, spread 3 | apart 3, stands 10 apart, depth 1 to 7 | spruces in small stands |
| 2 | `n` young spruce | a | 2 to 5 | near `N` within 3, clear of `N` by 2, apart 2 | the young beside the old |
| 3 | `B` birch | a | 1 to 2 stands of 1 to 3, spread 2 | apart 2, stands 12 apart, depth 1 to 6, clear of `Nn` by 4 | birches alone (A) and in twos and threes |
| 3b | `D` golden birch | a | 0 to 1 stand of 2 to 3, spread 2 | apart 2, depth 1 to 6, clear of `NnB` by 5 | a golden stand, all gold (B) |
| 4 | `u` leaf tree | a | 3 to 5 | apart 7, depth 2 to 7, clear of `NnB` by 4 | trees spaced |
| 5 | `u` leaf tree | a | 0 to 1 | depth 8 and deeper, clear of `uNnBw` by 6 | one lone tree in the middle, at most |
| 6 | `y` young tree | a | 3 to 6 | apart 3, depth 1 to 8, clear of `uBN` by 3 | |
| 7 | `123` log | a | 1 to 2 | a stamp, apart 10, depth 2 to 9, clear of `trees` and `w` by 2 | |
| 8 | `14` short log | a | 0 to 1 | a stamp, depth 2 to 9, clear of `trees`, `123` and `w` by 2 | |
| 9 | `T` stump | a | 0 to 2 | apart 8, depth 2 to 9, clear of `trees`, `123` and `w` by 2 | |
| 10 | `z` boulder | a | 3 to 5 | apart 6, clear of `trees`, `123T` and `w` by 2 | |
| 11 | `c` bush | a | 1 tile in 9, 12 at most | depth 1 to 3, apart 2, clear of `trees` by 2 | bushes along the edge |
| 12 | `X` bush | m | 1 in 10, 10 at most | apart 2 | bushes along the edge |
| 13 | `F` fern | a | 1 in 6, 14 at most | near `uyBNn123T` within 2, apart 2 | ferns in shade |
| 14 | `E` fern | m | 1 in 14 | apart 2 | ferns at the dim edge |
| 15 | `M` mushrooms | a | 1 in 9, 12 at most | near `uBN123T` within 2 | mushrooms by trees and logs |
| 16 | `s` pebbles | a | 1 in 3, 10 at most | near `z` within 1 | boulders with pebbles round them |
| 17 | `i` tall grass | a | 1 in 4, 8 at most | near `z123T` within 1 | tufts at the foot of things |
| 18 | `i` tall grass | a | 1 in 40 | | |
| 19 | `q` reeds | a | 1 in 3, 8 at most | at the water | reeds at the bank |
| 20 | `s` pebbles | a | 1 in 5, 4 at most | at the water | a few stones on the bank |
| 21 | `l` lily pads | w | 1 in 2 | off shore | pads away from the bank |
| 22 | `v` flowers | a | 30 to 45 groups of 1 to 2, spread 1 | groups 2 apart | clusters of a tile or two, a few tiles apart |
| 22b | `I` flowers | m | 1 in 30 | apart 2 | flowers in the dim part |
| 23 | `V` blue spikes | a | 3 to 6 groups of 1 to 2, spread 1 | groups 6 apart | |
| 24 | `K` leaf clump | a | 1 in 8, 30 at most | near `trees`, `123T` within 3 | leafy ground cover under trees |
| 25 | `H` leaf clump | m | 14 to 24 groups of 1 to 2, spread 1 | | ground cover at the dim edge |
| 26 | `A` amber caps | m | 2 to 4 | apart 8 | a warm light at the cool edge |

- **The open middle.** A meadow's sky band is 12 deep at its middle line. Trees stand at depths 1 to 8 and the
  rest of the big things to 9, so the middle, a lens about 28 tiles by 8, holds flowers, tufts, a boulder, the pool
  and at most the one lone tree of line 5.
- **Counts.** About 20 to 30 trees of all kinds, 2 or 3 logs, up to 2 stumps, 3 to 5 boulders, 15 to 22 bushes,
  some 20 ferns, 12 mushrooms and 40 to 65 flower tiles on about 800 tiles of sky grass. A has about 22 trees, 45
  flower clusters and 12 ferns on about 860. Flowers were one tile in five and are now about one in fifteen, as
  A's are; B is thicker, and the meadow sheet says which reads better.
- Capped lines (11, 12, 13, 15, 17, 24) now reach their caps from all over the place, not from its north (§3.3).
- About 65 things block, 8 % of the ground. A count is a wish: a thing that finds no tile is left out.
- These numbers are a first try from A's counts. The lab's meadow sheet and the film tune them (§7).

**The glade** (the first area's, about 230 tiles of sky; felt and named as a meadow) takes the same legend and a
short table: one spruce with a young one beside it or one pair of birches (two lines, each 0 to 1, the second clear
of the first by 6); one leaf tree; one or two young trees; its one blossom tree kept, as a foretaste of the grove;
0 to 1 short log; one boulder with pebbles; three or four bushes at its rim and two on its fringe; ferns and
mushrooms by rule; 8 to 12 groups of flowers; 1 to 2 groups of blue spikes; leaf clumps by rule; one amber-caps on its fringe; and a
pool in one glade of three.

**The grove and the skywell** keep their lines as they are.

### 3.5 What still holds

- **Reach.** `ReachTests` walks every tile feet stand on in every natural place from its door, in 200 worlds. The
  guard holds it by construction, for stamps too.
- **Nothing lies loose inside a structure but on its `?`**, as before.
- **Felt.** The meadow is felt from 12 tiles of sky grass within 8. A pool takes at most 40 tiles of 289, so the
  line holds; `FeltTests` probes it beside the water.
- **Sound.** Trees are family `bough`, and `rustle.bough` and `bird.song` are full at 6 tiles. A meadow will rustle
  and sing as a grove does. With bluebirds in it that is right, but the builder listens to `places/walk.wav` again
  and the owner judges (§10).

---

## 4. The pond, as in the second picture

**A pool is a part of a place, not a place.** The dark Hushpool stays what it is. The meadow's water is new:

- **`pool-water`**, a ground: `Edge`, `Sky`, rank 0, family `water`. It is still water under the sky. It is an edge
  as every still water is (decision 0071), so feet stop at it, shots fly over, nothing is built on it and `/go`
  never lands in it. It is sky ground, so the sky of the place stays whole (`StructureRules` refuses a ground not
  under the sky inside one that is) and a screen at a meadow's middle is still all sky ground.
- A fixed letter for text maps, `&`, after a grep shows no test map uses it as a mark (`Gen/Letters.cs`).
- Its family is `water`, so `lap.water` is heard beside it with no new line.

**How it fits the ringed form.** `RingedRule.Pool` (`Content/RingPool.cs`):

```
Letter 'w'      On 'a'          In 2, Of 3        (two meadows in three have one)
Lobes 1 to 2    Smallest 3, Largest 4    Step 2 to 3    Strays 0    Lies Across
Squash 2        (a tile is in a lobe if (2dx)² + (2 · Squash · dy)² < (2r + 1)²: half as deep as it is wide)
Inset 5         (at least five tiles of its band between it and the band's outer edge)
```

So a lobe of radius 3 is 7 across and 3 down, one of radius 4 is 9 by 5, and two lobes side by side give **7 to 11
across and 3 to 5 down**: the wide, shallow oval of B (9 by 2.5 there), "simple, not long", and a fifth of a screen's
height at the most where a disc would be two fifths.

Laid after the doors and before anything is strewn, from the pool's own generator, every number drawn first:
whether there is one, the lobes, and a number that picks its middle among the tiles of the band deep enough for it
(`Inset` and the lobes' depth). Then:

1. Its tiles are the lobes' squashed discs.
2. A spur, a tile of water with no more than one of its four sides water, goes back to grass, until none is left.
   The two end tiles of a lobe's middle row are spurs and go, which rounds the ends. If that leaves an end cut
   square (its last column three tiles deep), the builder widens the lobes a step; `PoolTests` holds that each
   end column is shorter than the pool's deepest.
3. It is given up whole if any of its tiles is not of its band, is reserved for a way in, or is nearer the band's
   edge than `Inset`; or if the walk from `@` no longer reaches every tile feet stand on. A pool inside a band at
   least five deep is no island, so the last cannot happen; the flood is the proof, once a place.

Lines 19 to 21 of §3.4 give it reeds, a few stones and its pads. In a place with no pool they find no tile.
**Pads lie only where water is on all eight sides**, which in a pool three deep is its middle row: one group of
pads in the middle, as B has. A pool five deep has room for two groups.

The glade's sky is only 7 deep, so its pool is one lobe of radius 3 with the squash, 5 to 7 by 3, `Inset` 3, in one
glade of three. It is given up where it finds no room, so fewer than a third of glades will have one; the test
prints how many.

**How it is painted.** A `GroundLook` with a `WaterLook`, by `TerrainPainter.Water.cs` as every water is. Grass
ranks above it, so the grass's fringe of blades hangs over the water on every bank.

| Part | Still water now | Pool water |
| --- | --- | --- |
| Under a north bank | The bank's rim and shade, a pixel each | **A cut of earth**: the grass's `Edge` for a pixel, then `Bank[1]` and `Bank[2]` for 2 pixels (in cells of 2 by 2, and one cell in five a stone of `Fieldstone[3]` over `Fieldstone[2]`), then `Bank[0]` for a pixel |
| The line | Dark | **Pale**: `Pool[5]` |
| Shallows | `#3b6c60` | `Pool[4]` |
| Body | Four dark greens | `Pool[1]`, `#2e6a74`, `Pool[2]`, `Pool[3]` |
| Deep, from 12 pixels out | `Water[2]` | `Pool[0]` |
| Glints | Few | Level strokes of `Pool[4]` and `Pool[5]`, on 150 tiles in a thousand |

`WaterLook` gains `Cut` (the bank's tones, or none). It reads two tiles and no further, as now.

**`lily-pads`**, flat, on `pool-water`: six designs, not mirrored (they are lit from the upper left). Two or three pads, each 8 to 10 × 4 to 5 with a
notch, in `Pad`, lit on the upper left, a rim of `Pad[0]` on the lower right. Two designs carry a pink lily 8 × 6
(`Rose` 1 to 3, a heart of `Buttercup[2]`), one a peach bud (`Poppy`). It gives no light: the day lights this water.

**`reeds`** are the kind the pond and the skywell have, unchanged, laid on sky grass at the water.

**The reach tests still hold**: water is never stepped on, the pool is not an island and cuts no walk, and every
tile feet stand on round it is walked to from the door. `PoolTests` holds each (§9).

---

## 5. The animals, as critters

They come and wander as critters do (decision 0074): harmless, on `Side.Critter`, struck by nothing, saved and
hashed as any creature by their kind's name. Decision 0083 amends 0074 in three small ways.

### 5.1 What a critter may now do

- **`CreatureKind.Shy`** (tiles; 0 for none), with `FleeFor` (seconds) and `FleeSpeed` (art pixels a second). A
  critter still never looks (`Mobs.Sees` is never asked) and is only ever `Idle`. In `Idle.Step`, a shy critter
  whose middle is within `Shy` of the player's sets its wander straight away from the player for `FleeFor`.
  - **A flight is held in the wander itself.** A wander's vector is of length 1 or 0 today. A fleeing wander's is
    of length `FleeSpeed / (0.4 · Speed)`, so the push, `Wander × Speed × 0.4`, is unchanged and comes out at
    `FleeSpeed`. A wander longer than 1 is a flight, on the tick after the player is out of reach as on the tick
    before, and after saving and loading: `Wander` is saved and hashed already, and nothing new is.
  - Every flee speed is over the 72 a player of no skill walks at. It draws no chance to flee.
  - **Only a flight side-steps.** If the ground half a tile ahead of a fleeing critter is none it keeps to, it
    takes the way to one side (the side further from the player; east or south where they are as far), and stands
    if neither will do, so it never jitters at the meadow's edge. A plain wander still turns back as now, so the
    motewing and the mudhop walk as they did.
- **`CreatureKind.Restless`** (0.5 if not said): the chance that a wander is a walk and not a stand. The draws are
  the same in number and order, so every creature there is now draws as it did.
- **`boulder` is `Low`**, so what flies crosses it and may come to rest on it. It is a change to play: a shot now
  flies over a boulder, as over a bush. Decision 0083 says so.

### 5.2 The kinds

Sizes are three quarters of the pictures' (§2.1). Each has three facings, the side one mirrored, as every creature
has.

| Kind | Size | Frames | Moves | Numbers |
| --- | --- | --- | --- | --- |
| `fawn` | 17 × 21 (side); front and back 11 × 21 | Stand; two of a walk (legs crossed, legs apart), a step every 0.18 s while it moves | Wanders slowly, stands long. Trots off when you come near | radius 0.35, speed 40, shy 3, flees 1.4 s at 92, restless 0.35 |
| `fox` | 17 × 14 (side); front 10 × 14 | Stand; two of a trot | Wanders more than it stands. Slips off sooner than the fawn | radius 0.3, speed 48, shy 4, flees 1.6 s at 96, restless 0.6 |
| `rabbit` | 11 × 10 (side); front 9 × 11, sitting, ears up | Sit; stretched in a hop | Hops in arcs 4 high every 0.35 s while it moves (as the mudhop's `Lift`). Bolts | radius 0.25, speed 40, shy 2.5, flees 1.0 s at 100, restless 0.4 |
| `white-rabbit` | the rabbit's figure (`Figure = "rabbit"`) in `Frost`, a pink inner ear | | as the rabbit | as the rabbit |
| `bluebird` | 8 × 8 on the ground; 11 × 7 in flight | Stand; a peck (head down); two of flight (wings up, wings down), 8 beats a second | Hops on the grass, pecks. **Flies up when you come near** | flies; radius 0.2, speed 30, shy 2.5, flees 1.2 s at 120, restless 0.3 |
| `butterfly` | 9 × 7 | Wings open; wings closed (3 wide), 5 beats a second | Flits: hovers 5 over its shadow, bobs, turns often | flies; radius 0.2, speed 44, restless 0.85; not shy |

All keep to `sky-grass`. None has a call but the bluebird (below). Family `critter`.

**What the client does, from the clock and what it sees** (`CreatureArt`, `Scene`; nothing kept):

- `CreatureArt.FrameAt` and `Lift` take how far the body moved this tick. A bluebird moving faster than a walk of
  its own is in flight: it shows its flight frames, and it is lifted 16 pixels times the share of its flee speed it
  moved at. A body speeds up and slows down by its drag, so the bird rises as it takes off and comes down as it
  lands, and nothing is kept.
- **A bird sits on things.** A flying creature standing still on a tile that holds a `Low` thing is drawn on that
  thing's top (`ObjectArt.PerchHeight`: a boulder 14, a stump 13, a log 10, a bush 15). `Scene` reads the tile
  under it.
  - Its lift is worked out from where it stands in the tile: the perch's top on the screen is the tile's south
    edge less the perch's height, and the lift is the body's own place less that. So it neither floats nor sinks,
    wherever in the tile it stopped.
  - Its depth is the perch's base line and one more, so the stone never hides it.
- A butterfly's wings beat and it hovers, as the motewing's do.
- The fawn's spots, the fox's white, the rabbit's ears are in the rows. Each ends in step 0 or 1 of its own ramp.
- **The scale is shown both ways.** At three quarters a fawn (17 × 21) is as tall as a boulder and a bush, and a
  rabbit the size of a mushroom, where in A the fawn stands over the boulder. `critters.png` shows each animal at
  both sizes beside the delver, a boulder, a bush, a mushroom and a flower, and the owner chooses (§10).

**A call** (cuttable): `call.bluebird`, two short rising chirps, a recipe in `SoundLibrary` and a name in
`SoundNames`, heard by `Soundscape.Calls.cs` as the mudhop's is.

### 5.3 How they come

Lines of `Spawns.cs`, each a line of the place `meadow` (so each is aimed at its grounds and counted over the
place's breadth), on `sky-grass`, in any light, after the two minutes of calm. The rarest come first, since the
first line that passes wins.

| Creature | Group | One in | Cap (the world) | Crowd | Place most |
| --- | --- | --- | --- | --- | --- |
| `fawn` | 1 | 40 | 2 | 2 | 1 |
| `fox` | 1 | 60 | 1 | 2 | 1 |
| `rabbit` | 1 to 2 | 14 | 4 | 3 | 2 |
| `white-rabbit` | 1 | 40 | 2 | 3 | 1 |
| `bluebird` | 1 to 2 | 9 | 5 | 4 | 3 |
| `butterfly` | 1 to 2 | 6 | 8 | 5 | 3 |

- **A meadow's share is 11 at the most.** A shows seven animals in a whole meadow and B five in a screen.
- **The glade holds the small ones only**: butterflies (2 at most), bluebirds (2) and rabbits (1). The fawn's, the
  fox's and the white rabbit's lines say `Structure = "meadow"`, so they come to meadows alone; the other three
  have a second line each with `Structure = "glade"` and those smaller shares, counted over the glade's own breadth.
  So a new player's first glade is alive, and a fawn is something found further out.
- **The critters' purse goes from 12 to 16** (`Spawning.MostCritters`), so that a meadow with a grove (5 wings) or
  a pond (3 mudhops) near it starves neither. The other purse is untouched.
- **The rolls are measured, not guessed**, as m16's were (`CritterSpawnTests.AWalkInFindsAPlaceAlive`, 200 lucks):
  walking in to a meadow's middle, a window of 1920 × 1080 should show some animal 9 walks in 10, three or four at
  once on the mean, a fawn about one walk in three and a fox one in six. The builder moves the rolls to that.

**Should orange butterflies replace the sky-blue motewing in meadows? Yes.**

- The owner drew orange butterflies, and no blue moth.
- The motewing was made sky blue so that it would not read as a flower (decision 0074, review 1). The meadow now
  has blue spikes, blue flecks in its grass and bluebirds, so blue no longer sets it apart there.
- Orange is near the buttercup's yellow. The butterfly is told from a flower by its dark body and veins, by its
  wings opening and closing, and by hovering over its own shadow.
- **The motewing stays in the grove**, over pink petalfall, where blue reads well and nothing else is touched. Its
  meadow line goes; its kind, pictures and grove line stay.

m16's tests that change, named: `CritterSpawnTests.AWalkInFindsAPlaceAlive` and
`APlaceTakesNoMoreThanItsShareOfThePurse` count the meadow's animals and not wings; the purse of 12 becomes 16
wherever a test says it; `SpawningTests.TheGamesLinesBringTheirCreaturesWhereTheySay` takes the new lines;
`PlaceFilmTests` counts and asserts motewings at the meadow (its lines 259 and 302 to 308) and counts the meadow's
animals instead; the walk in is measured for a glade too;
`CritterTests`' ten minutes on a meadow are played with the new kinds, and motewings on a grove.

---

## 6. The edge

**The fringe stays the default**, as the brief says: three tiles of grass the day does not reach, over which the
day falls off (decisions 0070 and 0072). The owner's question, how a place under the sky ends, is still theirs.

What the pictures show, for that question:

- **A agrees with the fringe.** Its grass dims over about six tiles and is gone, with no wall in sight, which is
  our three of rim and three of fringe. Bushes, ferns, flowers and two trees stand in the dim part. Lines 12, 14,
  22b and 25 of §3.4 put bushes, ferns, flowers and leaf clumps on the fringe for that reason.
- **B shows rock close round.** Along its south and west the grass runs to wall tops that carry turf, with the dark
  of the cave straight behind. That is nearest the third way of `place-edges.png`, turfed rock.
- **The study frames its lit ground with near-black rock close round**, as B does.

`place-edges.png` gains A's, B's and the study's edges beside the three endings, as evidence. No default changes.

**What does change at the edge is its colour and its light** (§2.10, decision 0085), which is light and not how the
place ends:

- **The shade is deep green.** A stays green to the last and the study's shade keeps its hue; ours was a strong
  blue. `place-edges.png` shows three rows, m16's blue, a neutral (88, 104, 96) and the green, beside A's edge and
  the study's. The lab's `shade-hue` scores our edge screen against those two (§7.3).
- **Warm light at the cool edge**: amber caps on the fringe, and the rays' warm pools at the north rim.
- **Bare earth** shows through the fringe's grass, so the grass has edges of its own as it dims.

---

## 7. The art lab

### 7.1 The owner's pictures as a reference group

- **Files.** `docs/art/references/owner/26-meadow-overall.png` and `owner/27-meadow-colour.png`: the two pictures,
  byte for byte (the copies in `docs/work/m17-meadow-art/owner-art/` stay, since the brief names them).
- **`references.json`**: a group `owner` ("The owner's own art: how a meadow is to look. It may be followed
  closely."), and two entries:

  | id | file | width × height | bytes | sha256 |
  | --- | --- | --- | --- | --- |
  | 26 | `owner/26-meadow-overall.png` | 1371 × 1147 | 2906018 | `06c775b4c0c3062d43bdbde3bd92f691bfc8031eddf2824cfd1efcf088a594ce` |
  | 27 | `owner/27-meadow-colour.png` | 1305 × 556 | 1259094 | `badd9429c68e7eddef4432af03e22a64141fdfc6463931197779213f137c33fb` |

  Each with `"source": "the owner's own art, given on 17 December 2026"`, `"screenPixelsToArtPixel": 2.0` and
  `"mayBeFollowedClosely": true`. The test that checks every picture's SHA-256 covers them.
- **The study is reference 04 already** (`cohesive/04-dark-forest.webp`, the same bytes). No file is added. Its
  entry gains `"study": "light and foliage: the owner's words of 17 December 2026, 23:24"` and
  `"screenPixelsToArtPixel": 1.667`; its source stays as recorded. It is never `mayBeFollowedClosely`. The copy in
  `docs/work/m17-meadow-art/study/` stays, since the brief names it. So the references are twenty-seven pictures,
  and the README's "They are other people's work" is said of all but the group `owner`.
- **Only the owner's two may be matched.** `Subject.Against` may name a part only of a picture flagged
  `mayBeFollowedClosely`. The study and every other reference are measured picture by picture, as they always
  were, and nothing of ours is ever set against one of their parts to be pulled towards it: a match against
  another game's sprite would be a machine for tracing it. `ArtLabTests.NoMatchAgainstAStudyReference` fails if any
  subject's `Against` names a part of a picture without the flag. Decision 0077 and the README say so.
- **`README.md`**: a line in the table of groups, and a paragraph with the owner's words: these two are the owner's
  own work and may be followed closely ("almost copy some places but adapt to the game"), unlike every other
  picture there, which is for study only. They are still in no build or package.
- **`CLAUDE.md`**'s rule about the references says the same in one clause, and `docs/art/style.md` gains a section,
  "The meadow, from the owner's own pictures": the scale, the ramps and the sizes of §2.
- **Decision 0077** says all of it, and one thing more: **where the owner's pictures and an older reference
  disagree about a meadow, the owner's pictures win.** Our grass and our leaf tree are scored against references
  02, 05 and 09 today. They will leave those on purpose, so `floor-grass` and `tree-leaf-*` become shown only in
  the group `terrain` and are scored in the group `owner`. The blossom tree stays scored against reference 09.

### 7.2 The parts

`parts.json`, all of group `owner`, scale 2, averaged (never `exact`: the pictures have no pixel grid). A box is
[x, y, width, height] in the picture's own pixels. The builder looks at each cut on the sheet and moves a box that
clips its thing.

| Part | Picture | Box | Kind |
| --- | --- | --- | --- |
| `owner-tree-broad-a` | 26 | [470, 490, 200, 180] | `owner-thing` |
| `owner-tree-broad-b` | 26 | [980, 220, 170, 170] | `owner-thing` |
| `owner-tree-broad-c` | 27 | [990, 100, 180, 180] | `owner-thing` |
| `owner-tree-young` | 26 | [828, 340, 80, 92] | `owner-thing` |
| `owner-tree-bushy` | 27 | [650, 210, 80, 90] | `owner-thing` |
| `owner-birch` | 26 | [516, 132, 104, 168] | `owner-thing` |
| `owner-birch-gold` | 27 | [192, 40, 96, 200] | `owner-thing` |
| `owner-spruce-a` | 26 | [632, 172, 96, 152] | `owner-thing` |
| `owner-spruce-b` | 27 | [948, 216, 100, 128] | `owner-thing` |
| `owner-spruce-young` | 26 | [576, 444, 60, 84] | `owner-thing` |
| `owner-bush` | 27 | [552, 284, 72, 68] | `owner-thing` |
| `owner-bush-white` | 27 | [764, 320, 80, 68] | `owner-thing` |
| `owner-fern` | 26 | [1132, 456, 72, 72] | `owner-thing` |
| `owner-boulder` | 26 | [544, 640, 72, 64] | `owner-thing` |
| `owner-boulders` | 27 | [264, 280, 96, 68] | `owner-thing` |
| `owner-boulders-mossy` | 27 | [290, 340, 96, 80] | `owner-thing` |
| `owner-log-a` | 26 | [700, 276, 132, 72] | `owner-thing` |
| `owner-log-b` | 27 | [1144, 244, 96, 64] | `owner-thing` |
| `owner-stump` | 27 | [928, 372, 68, 60] | `owner-thing` |
| `owner-mushrooms` | 26 | [500, 624, 52, 52] | `owner-thing` |
| `owner-flowers-yellow` | 26 | [296, 416, 64, 60] | `owner-thing` |
| `owner-flowers-white` | 26 | [360, 464, 52, 44] | `owner-thing` |
| `owner-flowers-pink` | 27 | [372, 116, 68, 56] | `owner-thing` |
| `owner-flowers-magenta` | 27 | [996, 208, 76, 60] | `owner-thing` |
| `owner-flowers-peach` | 27 | [592, 340, 88, 56] | `owner-thing` |
| `owner-flowers-blue` | 27 | [380, 344, 72, 80] | `owner-thing` |
| `owner-fawn-a`, `owner-fawn-b` | 26, 27 | [464, 396, 64, 72], [464, 224, 64, 76] | `owner-thing` |
| `owner-fox` | 26 | [1080, 424, 60, 52] | `owner-thing` |
| `owner-rabbit-brown`, `owner-rabbit-white` | 26, 27 | [816, 696, 40, 44], [836, 272, 52, 52] | `owner-thing` |
| `owner-bluebird-a`, `owner-bluebird-b` | 27, 26 | [280, 280, 48, 44], [416, 216, 44, 36] | `owner-thing` |
| `owner-butterfly-a`, `owner-butterfly-b` | 26, 27 | [872, 224, 36, 32], [888, 364, 36, 32] | `owner-thing` |
| `owner-grass-a` | 26 | [660, 560, 150, 70] | `owner-grass` |
| `owner-grass-b`, `owner-grass-c` | 27 | [520, 300, 120, 50], [880, 250, 70, 60] | `owner-grass` |
| `owner-pond` | 27 | [756, 132, 140, 80] | `owner-water` |
| `owner-pond-bank` | 27 | [720, 112, 120, 48] | `owner-water` |
| `owner-pond-pads` | 26 | [744, 512, 120, 100] | `owner-water` (shown: A's pads, reeds and stones) |
| `owner-edge-a`, `owner-edge-b` | 26, 27 | [0, 560, 360, 80], [100, 290, 240, 70] | `owner-edge` (shown) |
| `owner-screen-overall` | 26 | [300, 320, 960, 540] | `owner-scene`: one screen, 480 × 270 |
| `owner-screen-colour` | 27 | [240, 8, 960, 540] | `owner-scene`: one screen |
| `owner-whole-overall`, `owner-whole-colour` | 26, 27 | the whole | `owner-whole` (shown) |

**Parts of the study** (picture 04, group `cohesive`, scale 1.667, averaged; measured, never matched):

| Part | Box | Kind | What is taken |
| --- | --- | --- | --- |
| `scene-dark-forest` | the whole (there already) | `scene` | as now |
| `study-ground-lit` | [330, 175, 150, 100] | `study-ground` | `lit-colour`, contrast, `earth-share`, `texture-scale` |
| `study-edge` | [560, 150, 240, 200] | `edge` | `shade-hue`, and how fast it falls off |
| `study-halo` | [230, 215, 200, 90] | `halo` | shown: how far warm light reaches round a glowing thing |
| `study-shafts` | [280, 0, 120, 160] | `shafts` | shown |

`owner-edge-a` is kind `edge` too, so the target for `shade-hue` comes from A's edge and the study's.

### 7.3 How ours is measured against a part

The lab's measures are each a number from one picture, scored against the span the references show. That cannot
say "this tree is like that tree". So the group `owner` adds **a match**: a measure of two pictures.

- `Subject.Against` names the owner's part a subject of ours is set beside.
- **Ours is painted in its setting**: the thing on our grass, in a canvas the size of the owner's part, its foot
  where the owner's is (a mark `foot` in the part, in art pixels), under the mean day (`Daylight.Sun` × 0.93). An
  animal is shown at our size and, beside it, at the picture's.

| Match | What it says | Scored |
| --- | --- | --- |
| `palette-away` | The mean distance from each of our pixels to the nearest of the owner's 24 commonest colours (of 441). Do we use tones the owner does not? | 1 at 12 or under, 0 at 60 |
| `palette-missed` | The same the other way round: have we the owner's tones? | 1 at 12 or under, 0 at 60 |
| `tone-spread` | How far our contrast (the 95th centile of brightness less the 5th) is from theirs, as a share of theirs | 1 within a tenth, 0 at six tenths |
| `shape-overlap` | Their thing's shape is a polygon drawn by hand in `parts.json` (`mask`), cut by the prepare script; ours is known. The share of the two shapes that both cover | 1 at 0.6, 0 at 0.2, **only for a part whose mask is there and was looked at on the sheet**; shown until then |
| `size` | Ours and theirs, across and down, theirs from the mask | shown |
| `light-side` | The upper-left half against the lower-right, ours and theirs | shown |

- A green thing cannot be cut from green grass by colour: by distance from the border colour the cut keeps 17 to
  36 % of a tree, a bush or a fern and picks up clover outside it (review S16). So the shape is a drawn mask, which
  is allowed for pictures that may be followed closely. The builder draws masks for the trees first.
- "The 24 commonest colours" are of the part binned at 4 bits a channel, each bin's colour the mean of its pixels.
- Grass is a surface: `palette-away`, `palette-missed` and `tone-spread`, with `grain` and `repeat` shown, and
  `texture-scale`: the distance at which the brightness's likeness to itself halves. It survives the averaging
  and tells clover from noise.
- **Measures of one picture, new, for the light** (targets from the references' parts, as every such measure):
  `shade-hue` (kind `edge`: the hue of the lit ground's darkest quarter less that of its brightest; ours is the
  screen `meadow-north-rim`, scored); `earth-share` (warm earth among lit ground; ours is the fringe's ground, shown
  beside `study-ground-lit`); `pool-contrast` (the 90th over the 10th centile of the lit ground's brightness, shown
  for our middle screen beside A's middle and the study's ground). Our middle screen is not scored against the
  study: its 71 % of black would push a meadow's middle into night.
- The two screens: the scene measures (`dark`, `lit-brightness`, `lit-colour`, `bright`), and two shares, shown:
  `canopy-share` (dark and middle greens under 45 % bright) and `bloom-share` (strongly coloured pixels that are
  not green, brown or teal). They say whether there are as many trees and flowers on a screen of ours as of theirs.
- `Lab.Groups` gains `owner`; its score is the mean of its matches, pinned in `scores.json` like any group.
- Each match has a small test that it sees what it is meant to (`ArtLabTests.TheMatchesSeeWhatTheyAreMeantToSee`):
  a picture against itself scores 1; against itself in another hue, or half the size, it scores under 0.5.
- The existing rules hold every new thing: no ink outline, hard edges, no pure black, no mirrored halves, no repeat.

### 7.4 The sheets

- **`owner.png`**: every element, a row each: the owner's part enlarged four times, ours in its setting beside it,
  then ours alone on our grass at the game's size and four times. Every design of a kind is in the last column.
- **`meadow.png`**: a screen of ours beside `owner-screen-colour` and `owner-screen-overall`, each 480 × 270 at two
  times; under them the two whole pictures. Ours is a meadow's middle in the first seed whose meadow has a pool,
  lit by the game's own light field (`Subjects.LitScreen`), with the animals stood in by the lab.
- **`place-edges.png`** gains A's, B's and the study's edges, and three rows of our rim: blue, neutral, green (§6).
- **`light.png`**: ours beside the study: the rim with its rays and pools, a tree's dappled shade, an amber cap's
  halo, the fringe's ground cover and earth. `meadow.png` gains the study beside our middle and our edge.
- **What is measured is what is shown.** `Subjects.LitScreen` lit a screen with the day and the stamps and left rays
  and halos to the film. It now adds the dappled shade, rays, pools, halos and motes by the renderer's own
  painters, at a fixed clock.
- `places.png` and `creatures.png` change of themselves. The critters' sheet shows every frame of every animal.

### 7.5 Rounds, and what to pin

Rounds are numbered on from 7. Each is run, looked at, logged in `docs/art/log.md` and pinned
(`tools/artlab.sh --pin "…"`).

| Round | After step | What is pinned |
| --- | --- | --- |
| 8 | 1 | The group `owner` with the art as it is: the "before". `terrain` again, with grass and the leaf tree shown only. The study's and A's figures for the light written down |
| 9 | 2 | Grass |
| 10 | 3 | The broad tree |
| 11 | 5 | Birches, spruces, young trees |
| 12 | 8 to 10 | Undergrowth, stones, flowers, logs, stumps, mushrooms |
| 13 | 12 | The pool |
| 14 | 13 | The light: `shade-hue`, the edge, `light.png` |
| 15 | 15 | The animals |
| 16 | 18 | The whole: the meadow screen, the densities, the last tones |

A round is pinned when its sheet reads as the owner's at game size, not when a number says so. A match is a guide:
it sees colour and outline, and misses whether a crown reads as leaves. If a round stalls on the look, the lead may
give it to an art round at higher effort (`docs/work/process.md`).

---

## 8. Cost

Decision 0051's way: counted where it can be, timed with bounds far above what it takes, and the figures printed.

**To strew** (`PlaceTests.LayingAPlaceVisitsABoundedNumberOfTiles`, changed on purpose):

- A meadow's rectangle is about 53 × 35, 1,855 tiles.
- Depth: 3 visits a tile, as now.
- Nearness: two sweeps a map, at most two maps a line, 29 lines: 4 × 29 visits a tile at most.
- The eligible list: one pass a line, and a shuffle of it for a `OneIn` line.
- The pool: one flood.
- The guard: a flood only where the eight tiles round a thing do not all stand. Blockers are at most 5 + 5 + 6 + 6 +
  6 + 9 + 2 + 5 + 22 = 66; the new bound counts every one as a flood of the rectangle.
- So the bound is the rectangle × (3 + 6 × lines + 8 × blockers + 1): about 1.3 million visits at the very most.
  Expected: under 250,000, with under ten floods a lay (the test prints both, and holds floods a lay under 20 on
  the mean).
- Laying happens once a place, when its plot is planned, a few plots a tick ahead (decision 0053). The test times
  500 lays of each place and holds the worst under 20 ms (expected: under 2).
- `PlotTests`' bounds (`MostAsked` 4,000) do not move: strewing asks no map. `GenCostTests`' 2 ms a chunk does not
  move: a chunk stamps letters as before.

**To paint the ground** (`PlaceCostTests.AMeadowsChunkIsPaintedInBounds`, new):

- A pixel of grass now costs at most 9 lattice readings (swaths 2, blotches 2, the drift 2, bare earth 2, the flecks' field 1)
  and 9 hashes (four clover cells, blades 2, grain 1, two dithers), where it cost 4 and 3. The drift is read once a
  pixel, not once a cell.
- Held by time, far above: the median of 30 chunks of meadow baked is under three times the median of 30 chunks of
  clay, and under 40 ms. Printed. A frame still paints one strip (the film tests already count it).

**To draw** (`PlaceCostTests.AMeadowsScreenDrawsABoundedNumberOfThings`, new):

- What stands on a screen at a meadow's middle, with its margins (36 × 25 tiles): at most 220 quads in every one of
  40 meadows (expected about 90: flowers, mushrooms, pebbles, clumps and pads lie flat and are baked). Printed.
- The light's quads on a rim screen: a shade a tree (it takes the oval shadow's place, so none more), a pool a ray
  (at most 16), at most 20 motes, a halo an amber cap (at most 4): under 60 more, counted in the same test.
- The side margin widens the tiles gathered by two a side, and with them the light field (41 → 45 tiles across)
  and the rays gathered. `LightTests` counts the field's tiles a frame and holds them under 45 × 33.
- `GpuImages.Restarts` stays 0 through the walk film with every new picture in the atlas.
- 240 frames of it, walking, make nothing (`InterfaceCostTests`' way).

**To keep pictures** (`ArtTests`): every picture of every new kind is painted once (`ArtLibrary.Painted`), and all
of a meadow's kinds together are under 400 pictures. The largest is 76 × 80 (a thinned copy doubles a tree's), far
under the atlas's 256 × 256.

**Critters**: the purse is 16; `SpawnCostTests` holds a beat's tries as now.

---

## 9. Steps

Each step is built, tested, looked at and pushed green on its own (`docs/work/process.md`). Tests name the mutation
that fails them. **The points for review (after steps 3, 6, 12 and 15) are where the builder stops for the lead and
the reviewer, not where the milestone may end**: the owner named the pond and the animals, so nothing before step 15
is whole. What may be cut outright is the bluebird's call, and the amber caps and motes of step 13 alone. (Step 7, crowns
that thin, was cuttable and is not: review 1, S7. Step 13, the light, is not: the owner asked for it by name.)

**Step 0.** `progress.md` begun. (The plan's review is folded in already: the table at the top.)

**Step 1. The owner's pictures in the lab.** *(decision 0077)*
- The two files, `references.json`, `README.md`, `parts.json`, the parts cut and committed
  (`python3 -I tools/artlab/prepare_references.py`).
- `Subject.Against`, the matches, the group `owner`, the sheets `owner.png` and `meadow.png` with the art as it is.
- `floor-grass` and `tree-leaf-*` shown only in `terrain`. Round 8 pinned.
- Tests:
  - the SHA-256 test covers the two (fails if a byte differs);
  - `TheMatchesSeeWhatTheyAreMeantToSee` (fails if a match scores a hue-turned or halved copy as a match);
  - `EveryOwnerPartHasOursBesideIt` (fails for a part of kind `owner-thing` or `owner-grass` with no subject of
    ours against it; a list of those not yet painted is kept in the test and must only shrink);
  - `prepare_references.py --check` in the lab's test.

**Step 2. Grass.** *(decision 0079)*
- `Palette.Meadow` and `Earth`; `GroundLook`'s new fields; clover, blotches, flecks and bare earth in
  `GroundColour`; the fringe in `OpenTile`; grass's and petalfall's looks.
- Tests:
  - `TerrainTests`' own hold: every kind has a look, nothing reads past two tiles, repainting after a change;
  - `MeadowArtTests.CloverGrowsInDrifts`: over 64 × 64 tiles of sky grass, the share of clover pixels by 4-tile
    block runs from under 2 % to over 12 % (fails if `CloverThick` is 0, an even carpet);
  - `EarthShowsThroughAtTheEdge`: earth is 2 to 8 % of the pixels of plain `grass` and under 2 % of `sky-grass`,
    and none lies under a clover leaf (fails with `Bare` alike on both);
  - `GrassEndsInBlades`: along 200 pixels of a straight edge of grass over loam, the edge's line steps at least 40
    times and no run is longer than 8 (fails with `Fringe` off);
  - `OtherGroundsAreAsTheyWere`: a hash of clay, slate, loam, ash, silt and both old waters painted, pinned from
    before the step (fails if a default moved);
  - the lab: `no-repeat` kept; round 9 pinned.
- Look at: `meadow-screen.png`, the lab's `owner.png` grass row, and the glade, the grove and the skywell in
  `places.png`, which change with it.

**Step 3. The broad tree.** *(decision 0078)*
- `Palette.Canopy` and `Bark`; `ObjectArt.Crowns.cs`; `leaf-tree` by rule, six designs, three frames; the side
  margin; `ShadowHeight`.
- Tests:
  - `MeadowArtTests.ATreeIsFourTilesAcross`: every design's crown is 64 to 72 across and its picture 68 to 76 high;
  - `ACrownIsMostlyShade`: tones 0 to 2 are 35 to 55 % of a crown and tones 4 to 6 are 15 to 30 %;
  - `ACrownIsLitAlongItsTop`: of the edge pixels facing up or left, 60 % or more are tone 3 and up; of those facing
    down or right, 80 % or more are tone 0 or 1 (fails with the dark ring);
  - `NoTwoDesignsAreAlike`: any two designs differ in over a fifth of their pixels;
  - `WorldRendererTests.ATreeAtTheScreensEdgeDoesNotPop`: a tree whose trunk is two tiles off the left of the view
    has its crown drawn (fails with `SideMargin` at 1);
  - `ACrownSwaysByTheClockAndNothingIsBakedAgain` holds as it is;
  - the lab's rules; round 10 pinned.
- **A point for review.** Grass and the tree are the look: the lead may send `owner.png` and a screen to the owner.

**Step 4. Strewing by rules.** *(decision 0080; generation version 80)*
- `RingStrewn`'s fields, `Ringed.cs`'s rule engine, the place's `nature` and each line's own generator, the cheaper
  guard, `StructureRules`' refusals, `Parts.cs`. No line of the game's table changes yet.
- The version's range for milestone 17 is 80 to 99 (the decision amends the list in `CLAUDE.md`). Goldens pinned
  again: the first area's glade and pond stand on new spots (§3.2), so their passages move with them.
- Tests (`NatureTests`, on tables of their own in `TestTables`):
  - each field, one test: a stand is its size and within its spread; `Near` and `Off` are kept by every thing
    laid; `From` and `To`; a stamp is whole or absent; groups keep `GroupsApart`. Each fails with its condition
    dropped from `Free`;
  - `TheCheapGuardAgreesWithTheFlood`: over 500 lays, every thing kept without a flood would have been kept by one
    (fails if the ring test reads four neighbours and not eight);
  - `TuningOneLineMovesNoOther`: changing line k's count leaves every line before k exactly as it was, and every
    line after k whose letters and band share nothing with k's (another band, and no `Near` or `Off` on k's
    letter) as well (fails if lines share a generator);
  - `ACappedLineIsSpreadOverThePlace`: for every `OneIn` line with a `Most`, over 200 lays, the mean row of what it
    laid is within a tenth of the place's height of the mean row of its eligible tiles (fails in reading order);
  - `ACountLineFindsItsTiles`: every count line reaches its `Least` in 95 % of the lays where it has at least four
    times `Least` eligible tiles (fails with tries drawn over the whole band);
  - a line `On` the pool's letter lays on water in a place with a pool, and is refused in a rule with none;
  - `EveryShapeAndDoorIsAsItWas`: 500 lays of each place, from the same generators, give version 63's rows once
    strewn letters are taken back to their bands (hashes pinned from the code before the step);
  - `StrewingTakesOneDraw`: after `Ringed.Lay`, the generator's next number is the same whatever the lines are
    (fails if a line draws from the structure's own generator);
  - each refusal says its sentence;
  - `LayingAPlaceVisitsABoundedNumberOfTiles`, with the new bound; `ReachTests`, `PlaceTests`, `GenTests`.

**Step 5. Birches and spruces; trees that can be felled.** *(decision 0086)*
- Every tree of a natural place gets a health, wood to give, and leaves a `tree-stump` (a first picture now, its own
  at step 10); a bare tree too; a stump gives wood and is gone. Tests (`TakingTests`): a pick fells each kind in its
  strokes and a bare hand does not; the wood falls at the striker's feet; the stump stops feet and lets a shot over;
  a stump struck is gone and the tile open; saved and loaded mid-felling plays on the same.
- `Palette.Needle`, `Gold`, `Birchbark`; the kinds `birch`, `golden-birch`, `spruce`, `young-tree`, `young-spruce`
  and their pictures. Not strewn yet; the lab shows them.
- Tests: every kind's sizes as §2.4; a golden birch has its birch's shape in another ramp; one young spruce is
  squat; each tier of a spruce is lit along its top; `ASpruceIsTheDarkestTree` (its mean brightness is under a leaf
  tree's); `PlayTests.EveryNameInTheTablesIsAnswered`; the lab's rules; round 11.

**Step 6. Trees by rule.** *(version 81)*
- Lines 1 to 6 and 3b of the meadow's table, and the glade's trees. Milestone 16's lines for boulders, bushes, tall grass
  and flowers stay as they are until step 11 takes their place.
- Tests (`NatureTests`, 200 lays of each):
  - every young spruce is within 3 of a spruce;
  - no two trees of any kind are nearer than 2, and no two leaf trees than 7;
  - every birch within 5 of a golden birch is golden, and no golden birch stands alone;
  - the middle is open: at depth 8 and deeper there is at most one tree;
  - a meadow has 12 to 30 trees;
  - `ReachTests`; `PlaceTests`' sky screen; goldens.
- Look at: a meadow from `--overview` and on a screen. **A point for review.**

**Step 7. A crown thins when you are behind it.** *(decision 0082; not cuttable: review 1, S7)*
- The thinned pictures; `WorldRenderer` choosing one; `Look.CrownsThin`.
- Tests: `AFigureBehindACrownIsSeenThroughIt` (of the figure's pixels behind the crown, 40 to 60 % show; none with
  the flag off); `ACritterBehindACrownIsStillHidden`; a frame makes nothing; `hard-edges`.
- Look at: `tree-behind.png`, retaken, and frames of walking round a tree.

**Step 8. Undergrowth and stones.**
- `Palette.Fieldstone`, `Mushroom`; `bush`, `boulder` and `tall-grass` redrawn; `fern`, `pebbles`, `mushrooms`,
  `leaf-clump`; `boulder` made `Low`. The new standing kinds join the lab's `Growing` list (`fern-`, `blue-spikes-`,
  `tree-stump-`, `log-`, as each arrives), so `no-mirrored-halves` holds them.
- Tests: sizes; `ABoulderIsWarmAndMossy` (its mean hue is 40° to 100°, where the cave's stone is over 220°; a
  tenth to a third of it is moss); a shot flies over a boulder and a body still stops at it; flat kinds stay in
  their tile; the lab's rules.

**Step 9. Flowers.**
- The petal ramps and `Spire`; the five arrangements in six colours; `ObjectArt.BloomOf`; `blue-spikes`; the stems.
- Tests: `LikeColoursLeanTogether` (of pairs of tiles within 2, 45 to 75 % share a colour; within 8, over 25 %; of
  all tiles, every colour is 4 % or more; fails with colour by a plain hash, and with one colour to a wide cell); `FlowersPickedComeBackTheSameColour` (`PlaceGrowthTests`' bed, by picture);
  `TwoFlowersSideBySideNeverMatch` holds; `FlatRamps` holds every ramp a flat picture uses (a flower at a wall's
  foot steps down).

**Step 10. Logs and stumps.**
- `log-west`, `log-middle`, `log-east`, `log-short-east`, `tree-stump`; the log painted whole and cut; each
  piece's offset to its west end.
- Tests: `ALogsPiecesMeet` (the three pictures drawn on three tiles in a row are, pixel for pixel, the whole log;
  fails if a piece's anchor is a pixel off, or a piece takes another design); a short log; each piece stops feet
  and lets a shot over; a pick struck on a log or a stump for a minute takes nothing, and `Reach` never digs one.

**Step 11. Undergrowth, flowers and logs by rule.** *(version 82)*
- Lines 7 to 18 and 22 to 25, and the glade's.
- Tests (`NatureTests`): every fern and mushroom on sky grass is within 2 of a tree, log or stump; every pebble
  tile is within 1 of a boulder (or at the water, after step 12); no bush on sky grass is deeper than 3; a log is
  whole; no flower group is more than two tiles, and nine in ten have another within 4; every leaf clump on sky
  grass is within 3 of a tree, log or stump; counts within the spans of §3.4;
  `PlaceCostTests.AMeadowsScreenDrawsABoundedNumberOfThings`; `ReachTests`; goldens. Round 12.

**Step 12. The pool.** *(decision 0081; version 83)*
- `pool-water` and its letter; `RingPool`; `Palette.Pool`, `Bank`, `Pad`; `WaterLook.Cut`; `lily-pads`; lines 19 to
  21; the pool in the meadow and the glade.
- Tests (`PoolTests`):
  - of 300 meadows, 55 to 78 % have a pool (two in three); of 300 glades, 15 to 40 % (printed);
  - a pool is one piece, 6 to 11 across and 3 to 5 down, at least twice as wide as it is deep, with no spur, each
    end column shorter than its deepest, and at least `Inset` from its band's edge (fails with `Squash` 1);
  - pads are laid in a meadow with a pool: in 9 pools in 10 at least one tile of them;
  - every pad has water on all eight sides; every reed has water at a side; no pad without a pool;
  - feet stop at it, a shot crosses it, nothing is built on it, `/go meadow` never lands in it;
  - every tile feet stand on in a meadow with a pool is walked to from the door (`ReachTests`' flood);
  - a screen at such a meadow's middle is all sky ground;
  - `FeltTests`: beside the pool the place is felt as the meadow, never as the pond;
  - `WaterIsNeverBlackAndShowsNoGrid` for pool water; `TerrainTests` reads no further than two;
  - lapping is heard at a pool (`AmbienceTests`).
- Round 13. Look at: `meadow-pool.png` beside `owner-pond`.
- **A point for review**: the meadow's plants, stones and pond are whole. The work goes on.

**Step 13. The meadow's light.** *(decision 0085; version 84; not cuttable: the owner asked for this look by name, 17 December 23:24)*
- `ArtLibrary.Shade` and the dappled shade in pass 2; the rays' new numbers and their pools; `Daylight`'s drift and
  its green shade (`Look.GreenShade`); motes (`Look.Motes`); `amber-caps` and line 26 (`Look.AmberCaps`), which is
  the version; the study's parts; `Subjects.LitScreen` whole; `light.png`; the three rows on `place-edges.png`.
- Tests: those of §2.10; `shade-hue` scored; `ArtLabTests.NoMatchAgainstAStudyReference`;
  `CensusTests`: an amber cap makes the fringe round it lit, and over 30 seeds no line of the cave's brings a
  creature onto a meadow's grass with or without it (they name loam, earth and stone); the loam within two tiles
  outside a fringe by a cap counts lit, which only ever brings fewer mossbacks to a meadow's very edge;
  `DaylightTests` and `PlaceLightTests` hold; the grove, the skywell and the glade looked at in `places.png`,
  since their day changes too.
- Round 14. Look at: `light.png`, `meadow-north-rim.png`, and frames of the film at the rim.

**Step 14. The animals in the simulation.** *(decision 0083)*
- `CreatureKind.Shy`, `Flees`, `Restless`; the six kinds; `Idle.Step`'s fleeing.
- Tests (`MeadowCritterTests`):
  - a fawn put to flight and saved a tick later is still in flight when the world is opened, and the two plays
    hash alike (fails if a flight is kept in a field that is not saved);
  - a motewing and a mudhop at their ground's edge turn back as they did (their paths over a minute, pinned);
  - a fawn the player walks straight towards for a minute, at a walk of no skill, is within 1.5 tiles of them on no
    tick, and is still on sky grass (fails with `FleeSpeed` under the player's 72);
  - a bluebird approached moves at least 4 tiles in a second and a half, and one not approached does not;
  - a rabbit driven to the meadow's edge turns along it and never leaves sky grass, nor stands shaking (its
    heading changes fewer than 6 times in 3 seconds);
  - a butterfly is moving over 70 % of the time; a fawn under 45 %;
  - a sword swung through each lands nothing;
  - **every creature there was draws as it did**: a session with mossbacks and a motewing has the hash it had
    (fails if `Restless` adds or moves a draw);
  - `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough` with a fleeing fawn in the world.

**Step 15. The animals' pictures, and how they come.**
- The fur ramps; rows for every facing and frame; `FrameAt` and `Lift`; the perch; the spawn lines; the purse at 16;
  the motewing's meadow line gone; `call.bluebird` (cuttable).
- Tests:
  - `CritterArtTests`: every kind has its three facings in every frame, hard-edged; a fawn's walk frames differ; a
    bluebird fleeing shows its flight frames and is lifted over 10 pixels; one stopped on a boulder's tile, at
    three places in the tile, shows every one of its pixels and stands within a pixel of the stone's top; a rabbit hops no higher than 4; frames of them make nothing;
  - `CritterSpawnTests`: the walk in (200 lucks) finds the meadow alive 9 times in 10; never more than a line's
    `PlaceMost` of a kind at a meadow, nor more than 11 animals; a meadow's animals leave a grove's wings and a
    pond's mudhops their room in the purse; no motewing comes to a meadow and they still come to a grove; no fawn
    or fox comes to a glade, and the walk into a glade finds it alive 8 times in 10;
  - `SoundTests` reads the call both ways.
- Round 15. Look at: `critters.png` (both sizes, beside the delver and the plants), `meadow-alive.png`.
  **A point for review.**

**Step 16. The edge sheet.** A's, B's and the study's edges beside the three endings on `place-edges.png`; what
stands and lies on the fringe looked at under the rim's light. How a place ends does not change.

**Step 17. Cost, gathered.** `PlaceCostTests` whole (painting, drawing, pictures kept), the laying times, the
figures printed into `progress.md`.

**Step 18. The meadow whole.**
- Round 16: `meadow.png` beside the pictures; the densities and tones tuned once more; pinned.
- The film taken again (`PlaceFilmTests`: `walk-film.png`, its frames and `places/walk.wav`); every picture under
  `docs/shots/places/` retaken; `meadow-pool.png` and `meadow-trees.png` added.
- `docs/art/style.md`, `docs/art/log.md`, `docs/structure.md`, `docs/roadmap.md`, `CHANGELOG.md`, `CLAUDE.md`,
  `docs/work/m17-meadow-art/owner.md`.

### Decision records

| No. | Title | Step |
| --- | --- | --- |
| 0077 | The owner's pictures are a reference that may be followed closely; where they and an older reference differ about a meadow, they win; a match measures ours against a part, and only a part of a picture that may be followed closely: a study reference is measured and never matched | 1 |
| 0078 | The meadow at game scale: two picture pixels to an art pixel; trees four tiles across; animals sized to the delver; ramps of six and seven, none near black; the side margin | 3 |
| 0079 | Grass: clover in drifts, blotches, flecks, and an edge of blades (adds to 0013; grass's edge is not rock's, 0022) | 2 |
| 0080 | Strewing by rules of nature: stands, patches, near, clear of, depth, stamps; a place's lines draw from generators of their own; the cheaper guard; versions 80 to 99 (amends 0070 and 0050's list) | 4 |
| 0081 | A pool in a place: pool water, the ringed form's pool, its bank's cut (adds to 0070 and 0071) | 12 |
| 0082 | A crown thins when the player is behind it | 7 |
| 0083 | The meadow's animals: shy critters and a flight held in the wander, how restless one is, a bird's perch, boulders that shots fly over, the purse at 16, butterflies for motewings in meadows, the glade's share (amends 0074) | 14, 15 |
| 0084 | Things of more than one tile: a log in pieces, painted whole and cut; logs and stumps stand for ever | 10 |
| 0085 | The meadow's light, from the study: dappled shade, rays into warm pools, cloud shade as pools, a deep green shade (amends 0072's blue), warm glow at the edge, motes; all painted, within the rules; and its foliage: lit top edges, leafy ground cover, bare earth | 13 |

### Risks

- **The look stalls.** Code has no eye. The crown painter is the likeliest place: it must read as leaves, not as
  cloth or scales. The plan gives the rule and what its first pass got wrong; the rounds do the rest.
- **Big crowns hide too much.** Step 7 answers it for the player. If the owner dislikes the thinning, the other
  answer is smaller crowns (the designs' numbers), not another renderer.
- **A meadow reads as a wood.** About 25 trees is A's count, but our screen is closer in. The meadow sheet and the
  film say; the counts are one line each.
- **The day changes for every place under the sky.** The green shade and the stronger cloud are the grove's, the
  skywell's and the glade's too. Each is one line back, and `places.png` shows them.
- **The goldens move five times.** Each is a version of the new range, pinned as `CLAUDE.md` says.
- **The older references.** Grass and the leaf tree stop being scored against them. Decision 0077 says so plainly,
  so that the pinned score's fall is chosen and not slipped in.

---

## 10. For the owner

The owner asked for something "easier to relate to", and to "keep and refine the summary". So what goes to them is
**a few pictures to look at, theirs beside ours, and the film**, with only the questions that need them.

**As the work goes** (after steps 3 and 6): the grass and broad-tree rows of the first sheet, and one screen.

**When it is done, three sheets and the film** (copied from the lab into `docs/shots/places/`):

1. **`artlab-meadow.png`: a screen of ours beside each of your two pictures**, and beside the study.
2. **`artlab-owner.png`: each thing, yours beside ours**: trees, bushes, ferns, flowers, stones, logs, the pond,
   the animals.
3. **`artlab-light.png`: the light**, ours beside the study: the rim, the pools, the shade under a tree, the warm
   glow.
4. **The walk film**, taken again: `walk-film.png`, with its sound `walk.wav`.

**Six questions, each answered by looking at one picture** (`docs/work/m17-meadow-art/owner.md`):

1. Does our meadow read as the same place as yours? (sheet 1)
2. Which thing is furthest from yours? (sheet 2)
3. In your meadow the delver is small. Should the animals keep your proportions to the plants, or be smaller, as
   we drew them? (`critters.png`: both sizes beside the delver, a boulder, a bush and a flower)
4. Is the pond yours? (`meadow-pool.png` beside your second picture's)
5. The edge: is the shade right now that it is deep green, and should the meadow end in dim grass as your first
   picture does, or with rock close round as your second and the study do? (`place-edges.png`)
6. The light: do the pools, the shade under trees and the warm glow at the edge lean far enough into the study?
   (sheet 3)

**We chose this; say if not** (a line each, no answer needed):

- Trees are four tiles across, as your pictures have them.
- A crown thins when you walk behind it, so you are never lost under one (`tree-behind.png`).
- Orange butterflies have taken the blue motewing's place in meadows; the motewing stays in the grove.
- Two meadows in three have a pond.
- Fawns and foxes come to meadows only; the first glade has butterflies, bluebirds and rabbits.
- A meadow now rustles and sings as a grove does, having trees.
- The warm mushrooms at the edge are called amber caps for now; the animals are Fawn, Fox, Rabbit, Bluebird and
  Butterfly; the blue flowers are blue spikes.
- Shots fly over boulders now.
- The grove's, the skywell's and the glade's grass, flowers and daylight changed with the meadow's.

m16's questions about the meadow are replaced by these; its others stand. Then, with the owner's word, the other
places' looks: the grove, the skywell and the pond are the next rounds of the overhaul.

### Critical files for implementation

- `src/Game.Client/Art/Palette.cs`, `ObjectArt.cs`, `ObjectArt.Trees.cs`, `ObjectArt.Places.cs`, new
  `ObjectArt.Crowns.cs`, `ObjectArt.Flowers.cs`, `ObjectArt.Logs.cs`; `CreatureArt.cs`
- `src/Game.Client/Art/Terrain/GroundLook.cs`, `WaterLook.cs`, `TerrainLooks.cs`, `TerrainPainter.Ground.cs`,
  `TerrainPainter.Water.cs`
- `src/Game.Client/Rendering/WorldRenderer.cs`, `Scene.cs`; `src/Game.Client/Art/Look.cs`, `Picture.cs`
- `src/Game.Sim/Content/RingStrewn.cs`, `RingedRule.cs`, new `RingPool.cs`, `RingWhere.cs`; `Structures.cs`,
  `Tiles.cs`, `Creatures.cs`, `CreatureKind.cs`, `Spawns.cs`
- `src/Game.Sim/Gen/Forms/Ringed.cs`, `StructureRules.cs`, `Letters.cs`, `Parts.cs`, `Plan.cs` (`GenVersion`)
- `src/Game.Sim/Sim/States/Idle.cs`, `Spawning.cs`
- `tools/ArtLab/Subject.cs`, new `Matches.cs`, `Lab.cs`, `Lab.Report.cs`, `Subjects.Places.cs`, new
  `Subjects.Owner.cs`
- `docs/art/references/README.md`, `references.json`, `parts.json`, `owner/`
- `src/Game.Client/Rendering/Daylight.cs`, `LightField.cs`; `ArtLibrary.cs` (shade, pools, motes)
- Tests: new `MeadowArtTests`, `NatureTests`, `PoolTests`, `MeadowCritterTests`, `PlaceCostTests`; changed
  `PlaceTests`, `CritterSpawnTests`, `CritterTests`, `CritterArtTests`, `ArtLabTests`, `GenTests` and
  `tests/Golden/`
