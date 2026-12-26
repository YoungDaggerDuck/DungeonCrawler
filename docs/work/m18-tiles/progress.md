# m18-tiles: progress

The lead's log. The brief is `brief.md`; decision 0088 holds the choices.

## Now

Steps 1 and 3 are done (the pond came first: it shows the change most); step 2 next.

## Done

- **Step 1, grass as a tile** (`TileLook`, `GroundLook.Tile`): one tile of tufts with a speck of shade at each foot,
  in four designs that meet along a two-pixel margin, laid by a chessboard so no two side by side match. Grass and
  grass under the sky are the one tile, so no line between them; grass still ends in blades over lower ground. Clover
  drifts, blotches, bare earth and grass's scattered tufts are gone from the grass (the four tests of them too);
  `TileGroundTests` holds the tile. The lab's `no-repeat` passes a tiled ground. Looked at: `build/shots/meadow/grass.png`.
- **Step 3, the pond as a hole** (`WaterLook.Sunken`, `SunkenLook`, `TerrainPainter.Sunken.cs`): the meadow's pool is
  drawn by its tiles alone, reading which of the tiles round it are bank. Along a far (north) bank: the bank's lip, a
  course of stones with dark gaps, a band of earth, a pale line at the water broken here and there, and the bank's dark
  reflection for two rows; a side of stone along a west or east bank, a dark line inside it; the near bank's lip over
  the water's foot. Its body is one flat tone with its ripples. It is no longer round (`Round` off): its outline is its
  tiles'. `TileGroundTests.APoolIsAHoleInTheGround`; looked at: `build/shots/tiles/pool.png`.
- **Step 4, first part: less going on** (generation version 100, goldens pinned; m18 takes 100 to 119): a meadow's
  ferns, mushrooms, pebbles, tall grass, leaf clumps, the fringe's clumps and flower patches about a third of what they
  were; the trees as round 25 left them. Looked at: `build/shots/places/meadow-alive.png`.
- **The owner's rounds on grass and the pond, 19 December, 00:00 to 00:25** (they watched and steered each picture):
  - Research: tile games pick each tile's picture from its eight neighbours (Terraria's framing, the 47-piece blob
    sets), with a few random variants per tile; terrains are layered by priority, the higher lapping over the lower. Our
    `TerrainPainter.Autotile.cs` does that in code: quarter tiles read the three tiles they face, which gives every blob
    case; the higher ground's own tile runs on where it laps, its outermost pixel its darkest tone, the lower ground in its
    shade to the south and east.
  - `TileLook` paints three styles (`TileStyle`): tufts (step 1), motifs, weave. `Look.GrassStyle` chooses (a constant:
    nothing static changes after start-up); `tools/grass-styles.sh` paints the test stretch in each. Eight designs a
    ground, each strewn afresh inside the shared two-pixel margin.
  - The owner chose motifs and steered it to their picture of a pale floor: a flat body, small flowers of four petals
    round an empty middle (some with the lower petal in shade, some fainter, one petal fallen), a short dash of light and
    a speck of shade or two a tile. No lie of its own: the light is to do the rest (next step).
  - The pond's far bank after the owner's own pond (now `owner/32-pond.jpg`): a block a tile wide on each tile, a cap of
    stone with moss over a face of earth, dark gaps between, a wave of light at the water, the reflection under it; sides
    of stone blocks along its west and east banks.
  - The owner's tile sheet is `owner/33-tile-styles.jpg`, theirs to follow closely; 34 and 35 are kept for study.
  - The lab's owner score fell to 0.71 against the meadow drafts, whose grass the owner has moved away from; pinned as
    round 26. `GrassOfNoiseScoresWorseThanOurs` is gone (plain grass is the owner's choice); the lit meadow's pools are
    held at 1.6 at the least until the step of light.
- **The pond the owner chose, built with variation (19 December, 08:55 onward)**: after rounds of mock-ups
  (`tools/mockups/look_pond.py boxy`, `clear`, `dark`, `pads`, `floor`; the owner picked `floor` 1), the look is built
  into `TerrainPainter.Sunken.cs` and `ObjectArt.LilyPads`, and the pool's shape is a run of blobs (decision 0089,
  generation 101). Research on how a cave sandbox varies its world is in the decision. `PoolTests` (shape, smoothing,
  that pools differ), `TileGroundTests.APoolIsAHoleInTheGround` (the look, the wander, that the same pool elsewhere
  differs); looked at `build/shots/tiles/pool.png` and `build/shots/worlds/ponds.png`, `meadows.png`.
- **Trees (19 December, 09:50 to 10:40)**: three rounds of trees drawn by rule (`look_trees.py`, `look_trees2.py`,
  `look_trees3.py`), then the owner's licensed picture taken 1:1 and varied (`look_trees_licensed.py`, `look_birch.py`,
  `look_birch_minor.py`); the owner chose ten broadleaves and nine birches. Built in (decision 0090): exported to
  `ObjectArt.Trees.g.cs`, each kind to a side of a place, colourings by a slow field; the other trees gone from meadows.
  Tests rewritten for the new trees; art round 27 pinned; 691 tests pass. Looked at `build/shots/worlds/`.
- **Rocks, flowers and trunks (19 December, 10:45 to 14:30)**: mock-ups of ten each (`tools/mockups/look_foliage.py`); the
  owner asked for natural shadows from the light, grass and earth breaking round them, a tile each and logs over two; round
  2 chosen ("This is so fucking good!"). Built in (decision 0091, generation 103): exported by `export_foliage.py` to
  `ObjectArt.Foliage.g.cs` with more versions from moved seeds; `Picture.Ground` and `Picture.Cast` drawn in pass 2;
  flowers and pebbles stand; the meadow's logs are short. Tests rewritten (`TheSmallThingsAreTheOnesTheOwnerChose`,
  `ALogsPiecesMeet`); 690 tests pass. Looked at `build/shots/worlds/meadows.png` and close crops.
- **Flowers as single blooms (19 December, 14:30 to 15:30)**: twenty species drawn (`tools/mockups/look_flowers.py`); the
  owner kept eight, then had the glints and the grass on the blooms taken away, and chose the starbloom and the sunburst
  for the meadow. Built in (decision 0092, generation 104): a species to a kind, four ways each; the meadow's and glade's
  flower lines cut to the two, in patches of three to five. 690 tests pass; looked at `build/shots/worlds/`.
- **Darker trunk edges (19 December, 15:20)**: the owner asked for darker brown edges on stumps and logs, each end of a log
  most; `darken_rim` in the mock-up, exported; 690 tests pass.
- **Tall grasses (19 December, 15:40 to 16:20)**: twenty tufts drawn (`look_tallgrass.py`); the owner circled five (the
  first numbers had been read off the wrong cells: every cell is framed now), asked that they blend with the grass; round
  two grows them out of the ground's own green. Built in (decision 0093, generation 105): four new kinds and their stubble,
  a shadow cast from the foot alone, sedge at the water. 690 tests pass; looked at `build/shots/worlds/`.

## The owner's grass (decision 0094)

- Birds: looks (ten), animations (four rounds) and behaviour (filmed) as mock-ups; the owner approved them ("This is really
  really good!") but they are not yet built into the game.
- Grass: four rounds of mock-ups; round 4 rebuilt the owner's licensed picture's two tiles (`look_grass4.py`). Built in:
  `TileStyle.Drawn`, `TileLook.Drawn.cs`, darker grass and bare earth by tiles' corners; `TileGroundTests` measures their
  shares (about 13 % and 4 %).
- Decision 0095: darker grass and earth as grounds laid in patches (`RingedRule.Patches`), the grass lapping over them;
  the meadow's undergrowth set aside for now; the two flowers recoloured; generation 106.

- Decision 0096: rare details in the grass. Round 5 of mock-ups (`look_grass5.py`); the owner: "No twigs - rest stay!
  Closer to 10-15". Built in as `TileLook.Details` on the painter's plain path, one plain tile in 30: 12.6 a meadow on the
  mean over the ten worlds (7 to 21).
  Then doubled at the owner's word ("maybe we double amount"): one in 15.
- Edges: mock-ups of the pond's shore and of the bases (`look_edges.py`); the owner then drew a rock of their own.
  Decision 0097: their rock read from the drawing and nine more by its grammar (`look_rock.py`), no blue; the same foot under
  stumps and logs, new moss; exported by `export_foliage.py`, no shadow cast. The pond's shore is still to choose.
- Decision 0098: the owner's lip round a pond, after their picture and four rounds of `look_pond2.py`, in the pond painter.
- Decision 0099: the owner's licensed turkey, its sheet exported as code, a critter of broad meadows.
- Decision 0100: the owner's licensed water lotus, exported as code, a design of the pads that stands.
- Decision 0101: birds in the game, the client's ambient life (`Game.Client/Life`), exported from the film rounds by
  `export_birds.py`; `BirdTests` films a meadow (`build/shots/film/meadow/`), sent to the owner with the turkey and lotus.
- Decision 0102: the owner on the film: fewer pads (generation 107), the lotus a bloom on a little pad at 91 %, and leaves
  falling from the birds' trees, shaken loose by birds leaving a perch; a close-up of the film sent beside it.
- Trees and palms for the oasis, after the owner's pictures 05 to 08 (`look_palms*.py`, `look_trees_*.py`): the owner chose
  four palms (all of `08-palms.png` 1:1) and three trees, each its own leaves with the softer outline: jungle (tree 1 of
  `07-trees.png`), regular (tree 3's leaves in tree 2's dark greens) and birch (tree 2 in our birch greens, white bark).
  Variants grown from them by seams, then by tiles (`look_trees_grown.py`), were not chosen; a study moving whole leaf
  bursts (`look_trees_bursts.py`) was stopped when the owner chose to draw the variants themselves (10:32). The three went
  to them as plain pixel art (`export_tree_pixels.py`). Not yet built into the game.
- Decision 0103: "for now just use htose approves trees": the regular tree and birch in the meadow, the four palms at the
  skywell (generation 108), each its patch as ground; six oases painted by `TenWorldsTests`.
- Sand: six mock-ups (`look_sand.py`); the owner chose the ripples. Decision 0104: the skywell's shore is rippled sand,
  merged with the grass and a round spring, the palms on it (generation 109).
- Decision 0105: the spring laid as a pond of blobs in the sand, flat, by tiles, the palms round it (generation 110).
- Decision 0106: the spring on top of its sand, a pale rim, no cut under its bank.
- Decision 0107: a palm's shade on sand a warm oval, not dappled.
- The skywell's fanleaves and reeds taken off (the owner: "Remove the shrubs"; generation 111).
- Living water: mock-ups A, A2 (no net of light), A3 (natural still edges, `look_water_alive.py`), then ten oases
  (`look_oasis10.py`); the owner: "Implement but have grass patches specifically closer to the water ... so may more sand
  around!" Decision 0108, generation 112: built, ten oases of real worlds and the spring's film by `TenWorldsTests`.
- 22 December, 12:20: the owner asks for better art of what is there (items, fences, the character), then enemies. Fences
  first. Mock-ups: `kit.py` (the drawing kit: boxes in the game's view, cast shadows), `look_fences.py` (four of wood, four of
  stone, sixteen pieces each by neighbours, posts spaced along a run), `look_house.py` (four walls, five wooden floors),
  `look_build_scenes.py` (a farmstead and a keep, by day and torchlight), `look_build_sheets.py` (the templates). The owner
  to pick; nothing of it is in the game yet.
- 12:58: the owner: "I LOVE IT!!!" Floors: boards from the meadow's trees, parquet from palms, herringbone from cherry
  blossoms, cabin boards from pines (both trees to come). Fences: braided, white, the one with X's, without the see-through
  line, as low as the game's walls are seen. Walls: castle stone, stone and timber. Then recipes. Fences redrawn at the
  game's height (`look_fences2.py`, `angle.png`), all exported (`export_build.py`) and built: decisions 0109 (floors), 0110
  (fences), 0111 (walls), 0112 (recipes, proposed). A house played up by clicks in the window (`BuildKitShots`). Next: the
  items' art, the character's, then enemies and creatures, mock-ups first; asked of the owner: gates, doors, windows.
- 13:34: the owner sent their own drawing of tools (`docs/art/licensed/09-tools.png`: five tools, three sizes): "Let's work a lot
  with that and go that direction more!", and of the items: the blossom branch "looks fucking amazing", the logs too noisy,
  "Let's simplify some a tad". Mock-ups: `owner_tools.py` (their drawing, read pixel for pixel), `look_tools.py` (theirs in wood,
  stone, copper, iron and gold; a bow, a hammer and a spear by its rules), `look_items.py` (all else in a few flat tones, a
  log to a tree with its own sprig, and all of it in the real inventory), `look_player.py` (four looks for the character, a walk
  of four steps, a blow, the tools in hand). Sent to the owner; nothing of it is in the game yet. Then enemies and creatures.
- 14:07: the owner: "I like the explorer character the most!", then "a few enemis and what they can do! Try to work on some
  different slime enemies based on this (i have license)", with a free pack of three slimes (craftpix.net). Its licence allows
  games and reworked versions and forbids passing its source files on, and this repository is public: **the pack is not in
  the repository and must not be**, nor is any frame of it written out as code. Our slimes are our own drawing, the pack read
  only for how a slime moves: `slimes.py` (one body, seven kinds and a mother), `look_slimes.py` (each one's trick played out
  with the explorer in rooms the game painted, `StageShots`). Sent to the owner to choose from. To build next: the explorer
  (`look_player.py`, look 2) with its walk; the tools and items once the owner says they may go in as drawn.
- 15:40: the owner likes the moss, puddle, petal, ember and bone slimes, wants them closer to the pack ("take that as a base
  please"), ours kept too ("dont just forget these"), and "character sahould never idle hold weapon". `look_slimes_pack.py`
  builds the five from the pack's frames, read from a folder outside the repository (our colours, a sprout and a flower on the
  head, their tricks from its attacks); nothing of the pack is in the repository, which was still public at 15:41. **Before
  the pack's frames can be built into the game the owner must make the repository private.** A tool is shown only in a blow
  (`look_player.py`, `figure`).
- 15:44: having seen both, the owner: "ours were as good! Maybe go back closer to ours - just improve a little!" So the slimes
  are ours again (`slimes.py`, `look_slimes.py`): an edge all round in their own dark, taller eyes with one glint, a leap from
  the side drawn as a stroke with a tail, fatter drops, the ember's fierce face, its cracks and spouts. Nothing of the pack
  is used, so they may be built into the game as they are (the script that read the pack is gone, `a59a603` has it). The
  five are moss, puddle, petal, ember and bone; glowcap, geode and the mother wait.
- Built: the explorer and the owner's tools (decision 0113), `FigureTests` with a film of the window. Next: the five slimes in the
  game, each its trick in the simulation; then the simpler items once the owner says they may go in as drawn.
- 16:34: the owner: "This is nice! fix eyes on the magma slime though (dont like the squares around it! And then plaese remove
  "swing" swoosh from items - like terraria! Then implement". Built: tools that turn round the hand (decision 0116), the ember's eyes
  straight on its crust, the five slimes with their tricks (decision 0114), the simpler items (decision 0115). Films of the window:
  `build/shots/slimes/film/`, `build/shots/figure/film/`. The owner's to judge: the numbers, how one gets out of a puddle slime, where each comes.
  Waiting: the glowcap, geode and mother slimes; gates, doors and windows; metal tools; armour seen on the figure.
- 17:46: the owner: "This is great! Do doors please. And then let's discuss world structures such as temples, ruins, enchanted
  forests, etc. as well as mini bosses etc." Built: five doors (decision 0117), drawn in `look_doors.py`. Then the talk about structures
  and mini bosses: nothing of it is built until they have chosen. Waiting still: gates in fences, windows.
- 18:52: the owner: "This is GREAT!", and of a house's walls: "the 'vertical' pieces are thicker than the horizontal ones ... I would
  ideally like it to be the same (so thicker top on the horizontal ones". Built (decision 0118): 16 and 16, from `look_walls2.py`, which has
  three ways beside how it was. Still open with them: which structures and mini bosses first (asked 18:4x: the ruins and the overgrown
  temple proposed), whether a boss comes back, whether there are hints.
- 19:11: the owner agrees to all three (the ruins and the overgrown temple first; a boss called again by a crafted offering; a torn map in the
  ruins that points to the temple). First: "examine how core keeper handles covering of tiles with walls - can we learn anything?" Read in
  `docs/art/walls.md`, "What stands behind a wall"; three ways drawn (`look_walls3.py`), sent, theirs to pick. Then the mock-ups of both places.
- 19:22: the owner on the three ways: "I prefer then go back to our thicker and thinner - just our old version! And refine top texture of the
  wooden one - don't like that too much! Then we move on". 0118 taken back; the timbered top is whole beams (decision 0119, `look_walls4.py`,
  B). Next: mock-ups of the ruins, and of the overgrown temple with the Moss Mother.
- 19:27: the owner, before the ruins: "Try some more tops! Give me 10 to choose from" (`look_walls5.py`). Number 1, the big beams, is in the game
  meanwhile; theirs to pick. A top that is another colour (3 and 7: the face's timber too) or hangs over the front (2, 8, 9, 10) is a little more than two functions.
- 19:32: the owner picks 1: "Big beams pegged - but darken it a bit more". Built: the top a quarter darker (`Palette.BeamTop`), the front as it was. The
  ruins and the temple are next.
- 19:36: "A little too dark now": an eighth darker than the front instead of a quarter, halfway between the two they had seen.
- 19:40: "Actually back to first! Then proceed with next tasks": the beams are the front's own oak again. The ruins are being drawn
  (`places.py`, `look_ruins.py`), then the temple.
- Drawn for the owner to judge, nothing built: three ruins (`look_ruins.py`: a fallen watchtower, a broken hall where bone slimes live, an old
  courtyard with a camp and the torn map), the overgrown temple asleep and awake, and the Moss Mother with her three tricks, her offering and the
  map (`look_temple.py`, `mother.py`; parts in `places.py`, the caves painted by `StageShots` from `tools/mockups/stages/`).
- 19:56: the owner of the first round: "Love it but we have to really ultrathink, review, stress test, and iterate on the art - also vs reference art ... for
  sure need to keep the top down and semi 3d ... in mind! Then we need to improve boss look as well as fighting to make it super unique and engaging!!" Second
  round, drawn and filmed, nothing built. The view was measured in the references and written down (`docs/art/view.md`). Every piece was drawn again in it on
  whole tiles (`view.py`, `stonework.py`), the three ruins and the temple laid again (`look_ruins.py`, `temple_set.py`, `look_temple.py`), a thousand ruins laid
  by rule and checked (`ruin_rules.py`, `look_stress.py`). The Moss Mother is no longer a slime: she is bound by three stones and is freed with the pick
  (`mother.py`, `temple-fight.md`, then called `moss-mother.md`; the film is `film_temple.py`). Waiting for them: her look, the fight, what she gives. Then the ruins are built first.
- 20:37: the owner: "I REALLY love how creative the boss fight is! But not quite a fan of the look of the boss unfortunately! Similarly goes for the roots across the
  ground near the temple ... the foliage/shrubs and shrooms around the temple we can improve looks on as well! ... for the statues and face-rocks, we can make this
  more engaging and better as well!" Third round, drawn freely with a painting kit of its own (`brush.py`): plants and roots (`flora.py`), statues (`idols.py`), five
  looks for the boss (`bosses.py`), the temple grown over with all of it (`temple_overgrown.py`, `stages/temple-overgrown.txt`).
- 21:17: the owner of that: "I like it a lot.. But a lot of the foliage and addons deviate too much from our standard tile-structure and trees, etc. I like these two
  figures but let's start with a simpler layour and a simpler boss design! And really work on getting that 2.5D feel with shading etc.", with a crop of a hooded lamp
  keeper. Taken to mean the two keepers beside the altar: they stay. Fourth round (`glade.py`, `look_glade.py`): everything round the temple is the game's own, handed
  over in layers (`StageShots.StagesInLayers`), the walls are the game's built walls in a new stone, the hall is a raised floor with a stair, an altar, two keepers, two
  columns and a square of sign tiles, and there are four simple bosses to choose from (`simple_bosses.py`). What was learnt about depth is in `docs/art/view.md`. The third
  round is set aside, not thrown away. Nothing of ruins, temple or boss is in the game. **Waiting for them: which boss, and whether the hall is right.** Then: that boss
  refined and the same fight filmed in the simple hall; the ruins' statues and plants brought to the same standard; then the ruins are built into the game first.
- 22:08: the owner of the simple temple: "This is great! I think we can add some more complexity though! And instead of reusing grass tiles have some broken tiles/moss
  etc. And then not just a square! And then the "square" boss looks nice for now!", and at 22:10: "Don't use stairs please - don't work with height like that". Fifth
  round: a hall with an apse and two wings, flat on the ground (`sanctuary.py`, `masonry.py`, `stages/sanctuary.layers`); slabs that break and moss that grows, a number
  to a tile each (`overgrowth.py`); the stone boss finished (`waking_stone.py`) and the fight filmed with it (`film_sanctuary.py`, its rules in `temple-fight.md`; what films share is `filmcraft.py`); where roots broke through, the floor's own blocks shoot up.
  The altar's water runs in the floor to the lock and to a basin in the west wing; the east wing's wall has come down. The rules are in `docs/art/view.md`. Nothing of it is in
  the game. **Waiting for them: whether the temple and the fight are right, and whether to build.** Then the ruins to the same standard, built into the game first.
- 22:41: the owner of the temple and the film: "This is fucking amazing! Just improve pots (better 2.5D effect and top down look please). Then implement! Also, have a pathway to
  the ruins giving hints about torches removing moss (not like in text, but showcasing)." The pots are turned shapes now, worked out slice by slice and looked down into
  (`masonry.py`, `pot`), four kinds, sent. **To build into the game now**: the temple, the fight, and a path up to it that teaches the torch without a word: a torch
  with a bare ring round it in deep moss, a failing lamp that the moss draws back from and creeps up to, then a way choked with moss, a dead lamp and a pot of torches beside it.
