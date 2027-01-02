# CLAUDE.md

What a fresh session needs to carry on with this repository. Keep it true: when a change makes a line here
wrong, fix the line in the same pull request.

## What this is

A top-down, tile-based pixel-art sandbox for one player: dig, build, fight and explore a dark, generated cave
world, lit by what you place. It is written in C# on .NET 10 and FNA, on a small engine of its own.

- **`docs/engine-guide.md` is the specification.** Read all of it before writing code. Unmarked text is proven:
  build it as written. **[model]** is behaviour to match. **[new]** is a starting design: it may be improved,
  with a decision record first. If something cannot work as written, do the nearest thing that keeps the
  guide's rules (§2) and record why.
- **One cohesive world, mostly underground.** The owner's words (17 December 2026): "While the game is
  'underground' per se, some places like groves, meadows, etc. should almost feel like you got outside! And the
  above then maybe back 'under ground' feel! It's like a cohesive world containing it all!" So some places are
  open, bright and green, as if out of doors, and leaving them feels like going under again. Light, sound and
  music carry the change.
- The game it should look and play like most is a top-down cave sandbox (the guide's "model"); the owner also
  names side-view and farming sandboxes as inspiration. Inspiration only: nothing is copied from any game.
- **Where a decision record changes what the guide says, the record is what the code follows.** So far:
  walls (§5.1, §5.5: decisions 0012, 0021, 0022 and 0023), terrain art (§6: 0013, 0022 and 0023), light on
  walls (§5.9: 0014 and 0021), outlines (§6: 0015). Saving follows §8.9 with decisions 0024 (the files, what
  is and is not saved, a save that did not finish), 0025 (JSON read field by field) and 0026 (the world put
  away: §8.6's active area, and a keeper of chunks). The interface follows §9 with decisions 0027 (one layout,
  its scale, the player never covered), 0028 (orders, what the interface takes), 0029 (the bag), 0030 (chat
  and the console), 0031 (pausing) and 0032 (how it looks: proposed, the owner's to judge); the owner's
  asking with 0033 (hearts and Glow), 0034 (gear, armour, enchantments) and 0035 (skills). Crafting follows
  decisions 0036 (recipes, a making is an order, stations by nearness), 0037 (the first loop: roots, loose
  stones, a workbench, a stone pick; rimstone; generation versions 2 and 3), 0038 (the title menu, `Running`) and
  0039 (the crafting window beside the inventory). Sound follows §10 with decisions 0040 (made offline, the
  mixer, its voices, fades and limiter), 0041 (SDL3's stream, no device), 0042 (the three layers, the
  soundscape), 0043 (volumes: proposed, the defaults the owner's to judge) and 0044 (songs as text, the
  instruments, music by place; the two pieces placeholders for the owner). Generation follows §8.8 with decisions 0045 (passes), 0046
  (biomes in a table), 0047 (the biome map), 0048 (the edge, `/go` and `/find`), 0049 (life and light by
  biome) and 0051 (what it may cost); structures with 0052 (laid into letters), 0053 (where they stand) and 0054
  (gates). Milestone 14 follows decisions 0060 (the biome felt at a place), 0061 (the simulation's light, a yes
  or no), 0062 (the spawn director), 0063 (roaming creatures let go, which changes 0026 for them) and 0064 (fresh luck
  on opening); milestone 15 decisions 0065 (a time written down: timers in chunks, region format 2), 0066 (what a
  place gives back) and 0067 (the plant, and luck in yields); milestone 16 decisions 0070 (natural places are
  structures grown in rings; amends 0050's ranges), 0071 (still water is ground that is an edge), 0072 (daylight:
  ground open to the sky; amends 0061 and guide §5.9), 0073 (a place is felt from its tiles; amends 0046 and 0060),
  0074 (critters: harmless creatures of natural places, two purses and a try aimed at a place, their frames and call), 0075 (ambient sound is the client's, and the song of daylight; extends 0042) and 0076 (pictures by place and by the
  clock: designs, trees that sway; and what natural places give back); milestone 18 decisions 0088 (back to tiles: a ground is a tile repeated, one thing to a tile, the pond a hole; amends 0013, 0079, 0081 and 0086) 0089 (ponds that differ: a pool a run of blobs, its shore wandering by place, the look and the pads the owner chose; amends 0081 and 0088), 0090 (the owner's broadleaf and birch from a licensed picture, still, each kind to a side of a place, colourings by a slow field; amends 0076, 0078 and 0080) and 0091 (the owner's rocks, flowers, stumps and logs, set into the turf, their shadows cast by the light; flowers and pebbles stand; logs over two tiles; amends 0078, 0084, 0086 and 0087) 0092 (the owner's flowers, a single bloom each, a species to a kind; the meadow's the starbloom and the sunburst; amends 0087 and 0091) and 0093 (the owner's tall grasses grown out of the meadow's own green, their foot alone casting; sedge at the water; amends 0078 and 0086) and 0094 (the owner's grass as tiles, from a licensed picture; amends 0088) and 0095 (the meadow's darker grass and bare earth are grounds laid as patches, the grass lapping over them; its undergrowth set aside for now; amends 0094) and 0096 (rare details painted into the grass: trios of flowers, sprouts, flat pebbles, about 25 a meadow; amends 0086) and 0097 (the owner's rocks from their drawing, and the foot of what stands in the grass, a skirt of blades, no shadow; amends 0091) and 0098 (the owner's lip of grass round a pond, softer cobbles; amends 0089) and 0099 (the owner's licensed turkey, a critter of broad meadows) and 0100 (the owner's licensed water lotus, a design of the pads that stands; amends 0089) and 0101 (birds are the client's ambient life, as sound is in 0075: seen, never saved) and 0102 (fewer pads, the lotus its bloom on a little pad, and leaves falling from the birds' trees; amends 0089 and 0100) and 0103 (the owner's regular tree and birch in the meadow, their palms at the skywell, each with its patch of grass as ground; amends 0090) and 0104 (the skywell's shore of rippled sand, a drawn tile the grass laps over, palms on the sand) and 0105 (its spring laid in the sand as the pond is, flat, its edge by tiles; amends 0104) and 0106 (the spring on top of its sand: a pale rim, no cut under a bank, `WaterLook.Rim`) and 0107 (a palm's shade on sand: a warm oval, not dappled) and 0108 (the oasis in the desert: sand to its rock, its spring in the middle, clear and moving, patches of grass near the water; amends 0104 to 0106) and 0109 (wooden floors, a layer of their own over the ground, each tree its own floor) and 0110 (fences that join by their neighbours, as low as the walls' view lets them be; three kinds) and 0111 (walls that are built: castle stone and timbered stone, lit whole; adds to 0014, 0021 and 0023) and 0112 (what they cost: proposed, the owner's to judge) and 0113 (the explorer, their walk by strides, hands empty but in use, the owner's own tools; changes guide §6's figure) and 0114 (five slimes: hops, leaps, and a trick each; adds to guide §8.5 and §8.6) and 0115 (what is gathered and worn drawn with less in it) and 0116 (a tool turns round the hand, no swoosh; amends 0113) and 0117 (doors: two tiles, opening by themselves; adds to 0061 and 0111) and 0119 (built walls as they were, 8 of top across and 16 down, after a day of 0118; the timbered top is whole beams); milestone 19 decisions 0120 (the temple: one stamp in three maps, three to a world, a floor of slabs that grows old by breaks and moss; adds to 0052 and 0053), 0121 (moss draws back from fire and grows again, and the way up to the temple shows it) and 0122 (the waking stone: a fight that is a system of its own, won with a pick and a torch) and 0123 (the stone carved, its fight longer and harder; amends 0122); milestone 20 decisions 0124 (two wands, one click each), 0125 (the Starwell, and water that moves as deep water does), 0126 (the keepers' house), 0127 (the low plants drawn again; amends 0086, 0093 and 0095), 0128 (water that moves and mirrors, sand of dunes; amends 0089, 0107 and 0108), 0129 (a camp and a landing at the oasis), 0130 (the hidden beach), 0131 (the forest path) 0132 (the low plants painted as the trees are; replaces the drawing of 0127) 0133 (each a tile wide, by the reference game's proportions; amends 0132) and 0134 (mushrooms, the headed grasses, moss, roots and stubs drawn the same way, and standing; amends 0071, 0076, 0085, 0086 and 0093) and 0135 (the cherry of the groves: the owner's tree in bloom on trunks of its own; amends 0076) and 0136 (what is worn drawn again, three materials to a piece; amends 0115 and 0120) and 0137 (the Blushgrove: one great place over two plots, laid tile by tile, what one does there by E or a click on the thing itself, its own evening) and 0138 (what is given to the player and how, sets, what is worn seen on the explorer, hearts beyond ten; amends 0033, 0034 and 0136) and 0139 (the shade in the Blushgrove holds still, petals on its wind; amends 0137); milestone 21 decisions 0140 (Amberhollow, the hollow of the Sleepy Mole), 0141 (people who live: a calendar, visits, what one does next), 0142 (the little folk: how people look), 0143 (what they say, songs, voices), 0144 (the explorer in that style; replaces the figure of 0113 and what is worn of 0136), 0145 (the player at the tavern: sitting, talking, sleeping), 0146 (wares and coins), 0147 (the notice board), 0148 (a friend for some days), 0149 (the Stranger gets up), 0150 (dice), 0151 (the rings round the player), 0152 (the Stranger is not done), 0153 (a whirlwind for his white feather, and twice the harm) and 0154 (the tavern's great things carved anew, and the cloak); milestone 23 decisions 0163 (the coast's own rock, saltstone, on the beach's sand under the sky and under the roof; caves closed toward a shore with no beach; rock and rocks in the shallows; loose things by handfuls) and 0164 (the coast's rocks the chosen mock-up's own: sculpted boulders, crags over two tiles, a loose rule for a thing two tiles long; amends 0163) and 0165 (valleys: ways nobody built, open to the sky, walked out of the seed; one from each gate, some down to the sea; strewn as a meadow is; no structure in one) and 0166 (the foam of a wave is spent toward the sand; amends 0130 and 0162) and 0167 (waves break on what stands in the sea: a wave map; where a thing meets the water its own picture says; the water in the air is worked out, never drawn beforehand; amends 0162 and 0164) and 0168 (finds on the shore: a table of what lies there and one of what a hoard holds, laid by squares of the shore out of the seed; treasures dealt once each; gulls and crabs the client's) and 0169 (chests that open as chests do, slots and all, and are kept at home; what else lies on the shore is struck to pieces; grottos behind the beaches, where chests stand, none in the water; amends 0168) and 0170 (the backs: four beasts of Mossdeep and the same four of the Cinderways, each with a habit; and how anything walks; amends 0018, 0049 and 0062) and 0171 (how each bears itself in a fight: a manner to a creature, turns, room round the player, a bite a short run; amends 0018, 0114, 0148 and 0170) 0160 (the world is an island: its shore from the seed, biomes with no rock, its lands to either side of a border that goes by home, what a world has a set number of near home; replaces the ring's sectors and the great wall of 0047 and 0048) 0161 (the sea in kinds a tile can be told as, the shallows waded; adds to 0071) and 0162 (the sea as water that moves: kept by the chunk and painted a window at a time, its surf for a shore that runs any way, wading, its sounds; adds to 0075, 0128 and 0130); milestone 24 decisions 0172 (basalt in columns: rock, ground and what stands about on one lattice; the one rock with a shape of its own), 0173 (lands run together: what a tile is made of near a border is told apart from whose it is; a border's own things a line in a table; places by handfuls; amends 0053, 0070 and 0160),
  0174 (earth, loam, stone, ash and rimstone drawn again as sheets; amends 0013), 0175 (the silver meadow), 0176 (the warm lagoon, and springs that are blocks), 0177 (the explorer in nine layers; amends 0144), 0178 (what settles on somebody, worked out from their picture) and 0179 (roots wholly inside their tile; amends 0134); milestone 25 decisions 0180 (rock that lies in layers: slate, deeprock, sandstone, marble), 0181 (it lies in masses, round the broad places; amends 0053 and 0165), 0182 (hollows in it), 0183 (marble halls, and stone that is polished), 0184 (copper, bronze and iron picks, and ore by luck for now; amends 0036 and 0037), 0185 (sandstone round an oasis; amends 0052) and 0186 (the torch); milestone 26 decisions 0187 (ore in the rock's own blocks, and lumps come up through the floor; amends 0184), 0188 (one build for every rock: fronts of one height, six rows of top over each, black within; amends 0021 to 0023), 0189 (furnace, anvil and bars), 0190 (light with a direction, and walls that know which way they face; amends 0014), 0191 (what one walks through stands on the foot of its tile), 0192 (wind, and plants that give way; amends 0076), 0193 (a pick's stroke; amends 0113 and 0116) 0194 (a plain shade under trees, no stump, no bush for now; amends 0085, 0086, 0103 and 0127), 0195 (the explorer slimmer and smaller, the owner's choice of three sizes), 0196 (armour of plain metal from head to foot, and weapons of copper and bronze), 0197 (holes have depth; sand's edge, a pool's mud, slates), 0198 (shooting with a bow: one faces what one is at; ten poses, the string stretches), 0199 (what one stands behind is seen through; replaces 0082) 0200 (ore on the floor as rocks; amends 0187) and 0201 (a wall is tall: what one holds goes into it, a pick by its tip; amends 0193); milestone 27 decisions 0202 (rock that grass grows on, a sort to a place, and the roof open over it; amends 0070, 0072 and 0165), 0203 (coal, iron, lodestone and gems in the harder rock, carved; a bellows beside the furnace; amends 0184 and 0187), 0204 (iron and steel; adds to 0196), 0205 (rings in two slots of their own, a charm, a compass, and a crafting window that lists what can be made where one stands; adds to 0034, 0039 and 0138) and 0206 (a spring takes the rock it is set in, and the forest's brook; amends 0131 and 0176); milestone 28 decisions 0207 (chests for a home, two tiles broad, with a logo one chooses; adds to 0169), 0208 (what lies in chests nearby is at hand), 0209 (beds, and where one wakes; adds to 0141 and 0145) and 0210 (the bag waits where one fell); milestone 29 decisions 0211 (accessories, four worn at once), 0212 (chests out in the lands), 0213 (the sites: small places), 0214 and 0232 (the old mine, rails and a cart), 0215 (people out in the world: the hermit), 0216 (raven camps that live), 0218 and 0223 (the slime that ate a chest), 0221 (light that sleeps in water: the blind lake), 0227 (the house of yesterday), 0228 and 0243 (the drowned room), 0229 and 0241 (the old shell, woken with a pick), 0233 (bees, poppies that look), 0235 (what one sees of an accessory), 0236 (useful things out of chests: odd weapons, things used once, five draughts), 0237 (the places made plain after the owner's second look, the leaf wand, who is struck shows it; amends or withdraws 0220, 0222, 0224, 0230, 0231, 0233, 0234), 0238 (twelve swords there is only one of), 0240 (five fires in waves; amends 0226), 0242 (nothing is thrown out of a chest), 0244 (strokes worked out, in rows, whichever way one aims; amends 0113, 0116 and 0196 for swords), 0245 (what comes of a sword made simple) 0246 (a blade hits each as it gets there; amends 0244), 0247 (five things that shoot which there is only one of), 0248 (what the first play test said: the camera on the player, what is dug, no light of one's own, a first cave that is grown; amends 0037, 0075, 0193 and 0201), 0249 (what flies turns freely), 0250 (arrows, three coins, one bag; amends 0029, 0034, 0039, 0146 and 0205), 0251 (the bag's window a mirror in oak), 0252 (nothing is made in the frame it is met in), 0253 (great foes have health bars; amends 0122, 0149 and 0152), 0254 (out with what one does once; creatures leave something worth coming for; withdraws 0226, 0227 and 0240) and 0255 (a chest's window stands over the bag, the hearts make room; amends 0169), 0256 (small bats and the dead, and what a blow may leave in one: fire, poison, slowness), 0257 (goblins; and whoever strikes from their feet aims until just before the blow), 0258 (goblin camps: clearings that are nobody's own, a lookout, boats ashore; adds to 0216), 0259 (one rule for where an enemy looks, and a witch who is somewhere else; amends 0171), 0260 (the hall of watchers goes out; withdraws 0219, 0225 and 0239), 0261 (the goblins, the dead and the raven thieves are drawn from six sides; amends 0170), 0262 (shades fade out, and are warm on sand; amends 0091), 0263 (goblins one can lose to, and a creature with several moves; amends 0171, 0257 and 0258) 0264 (the raven thieves the same way, and a captain who lets others go first and comes up behind one; amends 0216 and 0259) 0265 (pots that live, an eye, mummy, drowned, old miner and the lantern's keeper), 0266 (living plants, clouds, what comes of standing still) 0267 (nobody is held where they stand by a fast sword), 0268 (spiders: one under the roof, one that fetches you on a thread, one on the water, one in a flower; and one that lies in wait sees farther once it is up) 0269 (a hare with antlers, a small cloud, and rain) and 0270 (insects and small animals, a net, glass, and Linnea who counts them; amends 0074 and 0083) 0273 (who lives in the pots, and where whoever flees looks; amends 0259, 0265 and 0266) 0274 (wraiths, ghosts and dragons of stone), 0275 (the gleaner lives off others, and wraiths one can lose to; amends 0274); milestone 30 decisions 0271 (three far lands on the great island; amends 0160), 0272 (isles out at sea, each a land of its own), 0276 (the trees anew: crowns built in space, trunks of strands, all seen from high up; amends 0078, 0090, 0103 and 0135), 0277 (lava, kept in squares), 0278 (a land may have a shore of its own, and snow keeps off sand), 0279 (the low plants drawn again, and the lotus; amends 0132 to 0134), 0280 (where fire meets the sea), 0281 (the far lands move: wind, caps that answer, a slip on the ice) 0282 (what the far lands give, and that it grows again; adds to 0066), 0283 (what their chests hold and no others; adds to 0212 and 0236), 0284 (what only one kind of creature leaves, and one wades a little slower; adds to 0254), 0285 (arms for every way of fighting from the first day to steel, and what a gun or a crossbow keeps of what is put in it; adds to 0250) and 0286 (ten useful things for iron and steel, and what is used up is seen in the hand; adds to 0211 and 0236, mends 0187); milestone 17 decisions 0077 (the owner's own
  pictures of a meadow may be followed closely, and only they are matched), 0078 (the meadow at game scale: two picture pixels to an art
  pixel, trees four tiles across grown by rule, ramps of six and seven, the side margin) and 0079 (grass: clover in
  drifts, blotches, bare earth in whole patches, an edge of blades; adds to 0013), 0082 (replaced by 0199), 0080 (strewing by rules of nature: stands, near, clear of, depth, stamps, by the water; a place's
  nature and a generator a line; versions 80 to 99), 0086 (what grows is in the
  grass: every plant is an object the player can take away, and the grass holds no flower nor coloured speck), 0087
  (a flower's colour is its kind), 0084 (a fallen log lies over three tiles and is taken whole), 0085 (the meadow's
  light, after the owner's study), 0083 (the meadow's animals: critters that are shy) and 0081 (a pool is
  a part of a place: `RingedRule.Pool`, `pool-water`, laid before anything is strewn from a generator of its own; a
  line may be strewn on it, off its shore, or at the water).
  Worlds of another version are refused (0050, which changes 0024's newer worlds).
- **`docs/art/style.md` is how the game is to look**, from the owner's reference pictures, and
  **`docs/art/process.md` is how its art is made**: in rounds, in the art lab. **`docs/art/walls.md`** is what
  the references show of walls, picture by picture, and what is drawn in each case. **`docs/art/view.md`** is how anything that
  stands is seen: from high up, its top 0.8 as deep as it is wide, on whole tiles. Read it before drawing one.
- The game has no name yet. Until the owner names it, the window, the executable and the data folder are
  called `sandbox`. (The repository is called DungeonCrawler; that is not yet the game's name.)

## Where the work stands

`docs/roadmap.md` says which milestone is done, which is in review and which is next. `docs/ideas.md` is what the owner wants remembered for later, and where it belongs. `CHANGELOG.md` says what
each one added. `docs/decisions/` holds every choice that shaped the code.

## Build and test

Needs: the .NET 10 SDK, git, bash (Git Bash on Windows), CMake and a C compiler. On Linux also xvfb, Mesa and
the packages SDL3 builds against (the list is in `.github/workflows/ci.yml`).

```
git submodule update --init --recursive     # once: FNA and StbTrueTypeSharp, at their release tags
tools/check.sh                              # builds the native libraries (once), builds, runs every test
tools/check.sh Png Options                  # only the tests whose names contain one of these words
tools/check.sh --plain                      # no GPU tests and no window
tools/check.sh --list                       # names the tests
tools/package.sh                            # the build players download; starts it once
tools/artlab.sh                             # the art lab: measures the art against the references (no window)
tools/artlab.sh --pin "what changed"        # pins a round's scores, once the art is judged better
```

- Warnings are errors. There are no NuGet packages, and the build works with no network: `nuget.config` names
  no package source at all, so a package reference added by mistake fails at once.
- `tools/check.sh` is the one script that builds and tests. On Linux it runs everything that opens a window
  under `xvfb-run` with OpenGL, so no screen is needed. CI runs the same script.
- Tests save screenshots to `build/shots/`. **Open them and look**: a test that passes can still look wrong.
  For anything that moves, save frames and look at them in order. `build/shots/first-playable/` is the whole
  first playable, played by a script: a frame of the window for each thing a new player does.
- Tests render every sound, every song, a stretch of play and ten seconds in each natural place to `build/sounds/`,
  with `list.md` saying what each is (the walk through a meadow is `places/walk.wav`). **Listen to them**: a test that passes can still sound wrong. CI uploads them as the artifact `sounds`.
- The tests run the art lab too and write its report and sheets to `build/artlab/`. They fail if the art breaks
  one of the owner's rules or scores worse against the references than it was pinned at (`docs/art/scores.json`).
  `places.png` and `place-edges.png` show the natural places lit by the game's own light, and how a place
  under the sky ends, as it is and as it was, beside the owner's two pictures' edges, the study and references 02 and 05. `owner.png` and `meadow.png` set ours beside the owner's own pictures of a meadow, part by part and screen
  by screen (decision 0077); `beside.png` is every pair at a glance, `light.png` the light beside the study, and
  `colourings.png` grass and a tree in each of the owner's pictures' colours. `python3 -I tools/mockups/owner_pack.py`
  sets the owner page's side-by-sides together from them (`docs/shots/meadow/`).
- To play: W A S D walks, the pointer aims, the left button uses what is held (a pick digs, earth and torches
  are placed, a sword strikes, a bow shoots), 1 to 0 and the wheel choose the slot. Tab (or C, or I) opens the
  one bag, crafting to its left, whoever plays in a glass with all they wear to its right, ammunition and coins in two pockets on its head: a click lifts a stack and puts it down, the right button takes half or puts one, shift and a
  click moves it between the hotbar and the rest (or puts on what is worn), a number key over a slot swaps it
  with the hotbar, a click outside throws. A click on a recipe makes one, shift and a click five, a press held goes on (the wheel scrolls them, small tabs sort them, a button turns pictures into a list); E aimed at a
  workbench opens it there. A bow takes an arrow for each shot (ten from a branch and a stone, by hand). E at a chest (or a click) opens it over the bag: shift and a click sends a stack across, R takes everything; Q puts what is in the bag's rows into the chests nearby that hold some of the same. E at a bed sleeps, and one wakes there from then on; E at the rucksack one left where one fell gives it all back; a workbench makes one of twelve wood. A furnace, a bellows beside it, an anvil and a jeweller's bench make bars, tools, armour and rings: E at one lists what is made there, the bag what can be made where one stands. M takes out the map (a click marks, a drag or the keys that walk move it, the wheel goes
  nearer, Space goes back to the player). Roots give wood to a pick, loose stones give stone to bare hands; they leave a stump and
  chips, which grow back in some minutes unless cleared with a new press. Moss held is planted on earth or loam, and
  grows into a glowcap in 5 to 8 minutes (`/time pass 8m` to wait). Enter (or /)
  opens the chat; `/help` lists the console's commands (`/go mossdeep` takes you to a land of the island, `/go valley` to the nearest valley, `/go strand` to its beach and `/go shallows` into its sea, `/go grotto` to a room in the rock behind a beach with a chest in it, `/go cross` to where the captain dug,
  `/go stillfire` to the basalt where two lands meet, `/go rimstone-pools`, `/go slate-hollow`, `/go stone-forest`, `/go deeprock-hollow`, `/go stone-garden`, `/go white-marble-hall` and `/go rose-marble-hall` into the masses of harder rock, `/go silverlea` and `/go warmwater` to the two places of that border, `/go barrow` to the nearest barrow, `/go meadow`, `/go grove`, `/go skywell`, `/go pond` or `/go glade` to the nearest
  natural place, `/go -83 112` near a place in tiles, `/go start` back; `/felt` says which biome is felt where you stand, and how strongly). Escape shuts what is open, else pauses (and saves);
  the pause menu turns the music and the sounds up (a click) or down (the right button); leave for the title
  or quit from it, or close the window. A press begun on the title is the new
  world's interface's until it is let go, so it never reaches the world. A gamepad works too: the sticks walk
  and aim, the right trigger uses, Back opens the inventory, the d-pad, A, X, Y and B work it, the left
  shoulder swaps the page, the right shoulder goes to the recipes and back (with the bag shut they
  step the hotbar), the left stick pressed down takes out the map, Start pauses.
- The game: `build/bin/Game.Client/release/sandbox`. It starts at the title menu: Continue goes on with the
  world played last in the data folder (`%APPDATA%\sandbox`, `~/.local/share/sandbox`, or `--data folder`), or
  the one saved most lately if the settings do not say; New world begins one of a name and a seed. A world is
  saved every 45 s of play, on pausing, on leaving for the title and on closing. `--continue` goes past the
  title as Continue does; `--seed n` plays a fresh world of that seed at once, never saved. A world opened or begun
  from the window has fresh luck stirred in (decision 0064): `--exact` opens it exactly as saved, `--stir n` with the
  stir `luck.txt` and the console say an opening had.
  Also `--calm`, `--shot out.png --frames n`, `--overview out.png` (a map of the seed's world, a pixel to a
  tile, its biomes named and its structures outlined; seed 1 if none), `--help`. With no screen on Linux, start it as
  `SDL_AUDIO_DRIVER=dummy FNA3D_FORCE_DRIVER=OpenGL xvfb-run -a -s "-screen 0 1280x720x24" build/bin/Game.Client/release/sandbox --seed 1 --shot out.png`.
- A test is a public static method marked `[Test]`, or `[GpuTest]` for one that takes the `Renderer2D`.
  Checks are `Check.That(ok, "…")` and `Check.Equal(expected, actual, "…")`, the message a sentence saying
  what should be true.

## Where things go

```
src/Engine.Core/    numbers, noise, colour, the CPU canvas, PNG, fonts, sound made and mixed (Audio), storage,
                    JSON fields, the test runner                                         (.NET only)
src/Engine.Fna/     the GPU renderer, GPU pictures, text on the GPU, input, sound out    (Engine.Core, FNA)
src/Game.Sim/       Content · Worlds · Gen · Sim · Saves                                 (Engine.Core only)
src/Game.Client/    Art · Rendering · Ui · Audio · Input · Life · Program                      (all of the above)
tests/              one executable: plain tests, then GPU tests in one small real window; Golden/ holds two
                    seeds' golden areas and border windows kept in full as text
lib/                FNA and StbTrueTypeSharp: submodules at release tags, never edited
assets/fonts/       the only asset files: fonts under an open licence, each with its licence beside it
tools/              build, test and packaging scripts; tools/mockups/ holds design mock-ups (Python, Pillow)
tools/ArtLab/       the art lab (C#, in the solution); tools/artlab/ holds the script that prepares the references
docs/               the engine guide, decisions/, structure.md, roadmap.md
docs/art/           style.md (how it is to look), process.md (how art is made), log.md (the rounds), scores.json
docs/art/references the owner's reference pictures (other people's work: for study only, never shipped)
build/              everything that is built (not in git): bin, obj, natives, shots, package
```

`docs/structure.md` is the structure guide: where each kind of thing goes and the shared patterns, with the
files that show them. A new pattern is written into it in the same pull request.

## Rules that are not to be bent

- C# on .NET 10 and FNA. No NuGet packages. No shaders of our own. Warnings are errors.
- FNA and StbTrueTypeSharp are submodules at release tags. Never edit them. Never send FNA an issue or a
  change (FNA does not accept AI-written contributions).
- The simulation project (`Game.Sim`) never references the client or FNA.
- Everything is original, apart from following the owner's own pictures and pictures licensed to them
  (`docs/art/licensed/`, each with the owner's word). Every picture is painted in code. No art,
  text, name or code is taken from any other game. The only asset files are fonts under an open licence, with the licence beside them.
- The pictures in `docs/art/references/` are other people's work, kept at the owner's wish (they state that
  each is from a public source or licensed to them). They are for study and measurement only: nothing is
  copied or traced from them, and no build or package includes them. The two in `owner/` alone are the owner's own
  art, their drafts of a meadow, and may be followed closely (decision 0077): only a part of those is ever set beside
  ours and matched (`Subject.Against`), and the lab refuses any other.
- One first commit on `main` with a README. After that nothing is pushed to `main`: one branch and one pull
  request for each milestone.

## How the work is done

- **For now the lead does the work itself** (the owner, 18 December 2026: "not using agents and having you do the work
  in general"): no builders, reviewers or other agents. The lead still works in steps on a milestone's branch, keeps
  `docs/work/<id>/progress.md`, commits each green step, and checks its own work against the brief before the gate.
  The rest of this bullet is how it was done, and will be again when the owner says so.
- **By a lead, builders and reviewers** (`docs/work/process.md`): the main session cuts the work into briefs and
  steps and keeps `docs/work/board.md`; a fresh builder (Opus, effort high) builds a step at a time in a worktree
  of its own, commits and pushes each green step and keeps `docs/work/<id>/progress.md`; a fresh reviewer (Opus,
  effort xhigh, never the builder) reviews against the brief, probes and mutates, and writes its findings to a
  file; fixes and second looks until a round finds no must-fix, three rounds at most. One builder and one
  reviewer at a time, pipelined. No agent is a fork of the lead. A session that finds work in hand reads the
  board first.
- **Decide, and write it down.** Details are ours to decide, with a decision record
  (`docs/decisions/NNNN-title.md`: status, date, context, decision, consequences) for each choice that shapes
  the code. Change a decision with a new one. Ask the owner only about what is theirs: how the game looks,
  what it is called, and anything that publishes or costs money.
- **A pull request has**: what was built, how to try it, screenshots (committed under `docs/shots/`), the
  decisions made, and what is unsure. CI must be green and must publish a Windows and a Linux build.
- **A new look is made with the owner first** (`docs/art/process.md`, "Looks first"): mock-ups alone in
  `tools/mockups/`, several numbered versions; the owner picks and steers; only then is it built into the game, with
  variation by rule and by place, and shown in ten random worlds (`TenWorldsTests`).
  **A place is staged among the game's own things** (`docs/art/view.md`): the game hands over its ground, trees, flowers,
  shadows and daylight in layers (`StageShots.StagesInLayers`, from `tools/mockups/stages/*.layers`), and only what is
  built there is drawn (`tools/mockups/sanctuary.py`). **What stands is built of cubes with `tools/mockups/block.py`, what grew or lives is one skin (`solid.py`), and a bush is leaves on such a skin (`leafy.py`)**, never drawn from the front (`docs/art/view.md`, "Things built of cubes", "What grew, and what lives"). Never draw trees or plants again for a place. **The ground is flat: no
  stairs, no raised floors** (the owner, 22 December). A built floor grows old by broken slabs and moss, not by grass tiles.
- **Art** is made in rounds in the art lab (`docs/art/process.md`): run it, look at the sheets, read what is
  furthest from the references, change the art, run it again; pin and log a round that is better. It goes to
  the owner as the lab's sheets in the pull request, ours beside the references. Work carries on while they look.
- **What is drawn plays to the tiles, and is never done at the first try** (the owner, 27 December 2026: "for artwork and world gen, generally play towards our tile setup - but with potential for larger structures (eg trees, sunken boats) but not random roots etc. stretching many blocks"; "we always iterate, aim for that 3D look,
  fitting coloring, shading, etc. nice top down - detailed design, and perfect!"). What is there is a block, a patch of ground, a plant or a thing on tiles of its own; a few great things are larger (a tree, a wreck, a skeleton), and no root, seam or stream runs over many tiles. **A patch has random, curved edges, close to its tiles**, and stones at
  its edge lie whole. **A ground is alive by patches of others that make sense there**, now and then, as in the meadow and on the beach. **A new land, or a border of two, brings a set of its own**: a ground, plants, small things, one great thing, a light; its rock in the game's own shape, for a new shape is rare (basalt's columns are the one) (`docs/art/process.md`, "A land's own set"). Grass, meadows, sand and water are as they are to be.
- **Do not wait between milestones.** If the last pull request is still open, branch from it.
- Keep this file, `docs/roadmap.md`, `docs/structure.md` and `CHANGELOG.md` up to date with each change.
- **Files**: one type to a file. A big type is split by subject into partial files, `Type.Subject.cs`, and the
  file with the bare name is the hub. Every file opens with a comment in prose: what it holds and where the
  rest of the thing is. Generated files (`*.g.cs`) are never edited by hand.

## Things that bite

- **Build through `sandbox.slnx`** (as `tools/check.sh` does), or from inside the repository so that
  `Directory.Build.rsp` is picked up. FNA's project targets .NET 8; `FNA.Settings.props` moves it to .NET 10,
  and that file is only found when `SolutionDir` is defined. Without it the build tries to download a .NET 8
  pack (decision 0003).
- **The namespace `Game` hides FNA's class `Game`.** Write `Microsoft.Xna.Framework.Game` in full.
- **The .NET SDK looks for updates on nuget.org when first run.** The scripts switch that off
  (`DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=1`); it has nothing to do with our build.
- **A self-contained package cannot be made offline**: the SDK downloads the .NET runtime for it. Use
  `tools/package.sh --local` to try the script with no network (decision 0005).
- **Inside `Game.Sim`, name other layers with `using` lines only** (`using Game.Worlds;`), never as
  `Worlds.World`: a test reads the source to check that no layer names one above it.
- **What stands must have hard edges.** Each pixel of a wall, an object or a figure is wholly there or wholly
  not, because the cut-out depth mode keeps a pixel or drops it. Soft things go on the ground or, later, in
  the see-through pass.
- **A shade fades out in flat steps, and never frays** (decision 0262; the owner, of every other pixel left out at its edge: "The tacks etc. don't seem natural!"): `ObjectArt.Cast` does it for whatever stands. On bright sand it is warm by itself (`ArtLibrary.OnSand`). What is hollow (a hut) has its shade worked out from its shape, or its door throws a dark band before it (`tools/mockups/foes/sunk.py`).
- **Nothing has an outline**, and pure black (`Palette.Void`) is only for what is not seen. The art lab fails a
  thing whose edge is near black.
- **A wall is a block** (decision 0021). Its top is drawn `Look.TopRise` (8) up the screen from its tile, so
  a wall hides half a tile of what is north of it; its front is 18 rows high (`TerrainPainter.FrontHigh`), two of them over its own tile, with six rows of
  top over it (`BandHigh`), **for every rock the same: the owner approved it so after a long evening, and `ApprovedWallTests` holds it** (decision 0188). The ground's
  picture is floor alone. Ask `TerrainPainter.IsFaced` which walls have a face; do not work it out again.
- **Rock is carved, then painted, and lit last** (decisions 0188 and 0190; `docs/structure.md`): a front is worked out in depth by one of a few hands (`TerrainPainter.Carving.cs`), and the painter writes two pictures, the stuff's own colour and a
  `Relief`, a word a pixel that says which way it faces. **Never paint light or shade into a rock's picture**, and never lower the front of thin rock or take away the black inside: he asked for both back at once. A new rock is a look with one of the hands, tones of its own
  (flat steps, not too realistic: "that charmy style"), and a line in `ApprovedWallTests` and `ReliefTests`. Rock never blends with the floor; before a front the floor has less light on it (`.Foot.cs`), and nowhere else round rock (he saw at once that a soft ring "radiates").
- **No tone of a wall is a tone of the ground of its own rock**, and its top and face are darker than that
  ground. `TerrainTests.AWallStandsOffTheGroundOfItsOwnRock` says so when a new kind breaks it.
- **Of a top some six pixels are seen, in from the edge it shows** (decisions 0023 and 0188, `TerrainPainter.Tops.cs`): five full, then five steps of a pixel each down to black; a wall one block broad has only a dark seam. The top is always the lighter surface. It is lit by the
  brightest floor within a tile and a half (`LightField.LightTops`), whichever side that is on, so the far edge of rock two tiles broad stays dark (`LightTests.TheFarEdgeOfRockTwoTilesBroadStaysDark`): a line of light there gives away a room nobody can see.
- **A tile is not always under the pointer where its square is.** A wall is aimed at where it is drawn: ask
  `View.TileAt`. In a test, `Hands.PointAtTile` points at a part of the tile that shows.
- **The cracks in what is dug are part of it** (the owner, 28 December: "Cracks when mining sometimes appear above player head though!"; `WorldRenderer.Cracks.cs`): in a wall right after the walls, pixel for pixel over what is painted of it and as deep as it; in what stands, in its own picture (`ArtLibrary.Cracked`); in boards and a shell in the stone, on the ground. Never a
  mark (`Scene.Marks` is drawn over everything, for what is aimed at and what somebody says). `CrackTests` plays it from every side.
- **Walls are drawn before the light and things after it.** The light has four points a tile, each with where it comes from (`LightField.Points.cs`), and `ReliefLight` lays it on the walls that can be seen by which way each pixel faces; a thing is tinted by `LightField.FloorAt`
  and, in a cave, lit from its light's side (`Art/LitSides.cs`). A test of light on screen reads `ShownAt`.
- **Daylight is no stamp** (decision 0072). Ground open to the sky (`TileKind.Sky`, `Tiles.IsSky`) takes the day in
  `LightField.AddDaylight` by its depth under the opening (`SkyDepth`), from the numbers in `Rendering/Daylight.cs`;
  the ground round an opening takes the rim's day halved a tile out, for three tiles, laid after the bounce. Both
  distances are a chamfer in thirds of a tile (3 across, 4 corner to corner, `LightField.Straight`, `Corner`), so a
  place is lit round, never as a diamond; the one outside goes round walls. Sky and walls are read from the ground
  alone, `Daylight.Deep` tiles past the field, so a wall on sky ground leaves the sky open, and the day round an opening
  needs no margin. The field begins `WorldRenderer.LightMargin` (6) tiles past what can show, two for the top of a built
  wall (one for the blend elsewhere) and three for the bounce, which carries any light on the floor three steps (a torch's round a corner, from past the view), so a
  tile's light is the same in any view (`LightTests.ATilesLightIsTheSameWhicheverViewShowsIt` fails at any margin under
  4, and a built wall needs the fifth). The simulation takes sky ground for lit at once (`Census.Lit`).
- **The island's coast has a day of its own** (decision 0162, `Daylight.OnCoast`): on the strand and every kind of sea (`Tiles.IsCoast`) the day is whole and nearly white, with no standing shade; a cloud's shadow passes in
  pools twelve tiles across, and takes 18 % at the most (`Daylight.CoastLeast`); under the rock at a beach's back the shade is cool. A light only ever takes away, so the sea is painted lighter than its tones (`SeaLook.Lift`)
  to look on the screen as the owner chose it: measure a change to the sea's colours on the game's own frame, in the sun, against the mock-up.
- **The day lies in pools** (decision 0085): `Daylight.At` is the sun less a passing cloud (`Drift`) and less a standing
  shade that does not move (`Dapple`), each over only part of the ground (`CloudFrom`, `DappleFrom`), so an open tile
  has `Daylight.Least` of the day at the least; a test of the
  day's light bounds by that, never by full day. The day is four tiles deep (`Deep`). A line of a place may ask for
  broad ground (`SpawnRule.AtLeast`): the big animals keep to meadows, and a glade has the small ones alone.
- **A shy critter's flight is its wander, longer than 1** (decision 0083, `Mob.Fleeing`, `Idle.Step`): nothing new is
  saved or hashed, and it draws no chance. A flight holds its way until its time is up and turns aside at the edge of
  its ground; a plain wander turns back. `CreatureKind.Restless` must leave the draws as they are. The animals'
  pictures are in `CreatureArt.Meadow.cs`; a palette is found by `PaletteOf`, a function, since tables kept in two
  files of one class are made in no set order.
- **A tree's shade is one plain round in the ground's own picture** (decision 0194, the owner's word: no flecks, no jagged patch under a tree; `ObjectArt.CrownShade` says how broad each kind's is, `TerrainPainter.Trees.cs` lays it, neighbours' as one). It never moves.
- **The meadow's light is the light's own passes** (decision 0085): a ray lands in a pool (`ArtLibrary.Pool`) and holds motes, all added
  in pass 7 from `WorldRenderer.GatherRays`, so `HalosDrawn` is two a ray; the day's shade is green (`Daylight.Shade`).
  `Look.GreenShade`, `Motes` and `AmberCaps` turn each back. The lab's lit screen draws the same (`Subjects.Lit`).
- **A round shore** (`WaterLook.Round`, decision 0081): `TerrainPainter.RoundShore` says of each pixel of a water tile
  and of the tiles beside it which side of the shore it lies on, weighing the water two tiles each way. The skywell's spring
  uses it with a tight reach (`RoundReach` 0.9, weighed over pixels, read back by the table `Tight`; decision 0108), which
  keeps its tiles and rounds their corners; the meadow's pool is sunk (decisions 0088 and 0089, below). Feet still go by tiles.
- **A terrain pixel may depend on tiles two away and no further** (`TerrainPainter.Reads`). A painter that
  reads further breaks repainting after a change; `TerrainTests` will say so.
- **A pond is a run of blobs and a wall turned down** (decision 0089). Its tiles: `Ringed.PoolShape` lays squashed discs along
  a path whose heading wanders, then `Ringed.Smoothed` makes it read as water (every tile in a square of four, no bay a
  tile wide, no hole, one piece); `PoolTests.NoTwoPoolsAreAlike` holds that pools differ. Its picture
  (`TerrainPainter.Sunken.cs`, `SunkenLook`): the bank reaches in over the water by `ShoreReach`, a field of the place, so
  the shore never runs along a tile's edge; a face of cobbles on the far bank going on down under the water, the sides
  likewise, the floor of earth and pebbles seen faintly; round it the owner's lip of grass (decision 0098: `Lip` in the bank, by
  `ShoreBank` after `OpenTile`, and `WaterLip` over the water), a middle way at the near bank, and no darkening of the bank. It reads the five by five tiles round a water tile, the ring by its
  tiles alone, so `TerrainPainter.Reads` holds. Its pads are `ObjectArt.LilyPads`: five groups of small pads and the owner's
  licensed lotus (decision 0100, `tools/mockups/export_lotus.py`), which stands though the pads lie flat (`ObjectArt.Stands`); since decision 0102 its bloom alone on a little pad, 20 by 15, and a pool has one group of two or three pad tiles. `TenWorldsTests` paints ten worlds' meadows and ponds to `build/shots/worlds/` for the owner.
- **A ground may be a tile repeated** (decision 0088, `GroundLook.Tile`, `TileLook`): its designs meet along the same
  two-pixel margin, no two alike side by side (`TileLook.DesignAt`), and with a tile the body is the tile alone. Grass is
  one; it still blends where it meets another ground. The lab's `no-repeat` does not ask a tiled ground (`Subject.Tiled`).
  **Grass is the owner's tile** (decision 0094, `TileStyle.Drawn`, `TileLook.Drawn.cs`): rows of tone numbers rebuilt from
  `docs/art/licensed/02-grass.jpg` by `tools/mockups/look_grass4.py`. The meadow's darker grass and bare earth are grounds
  of their own (decision 0095, `sky-dark-grass` rank 7, `sky-earth` rank 6, grass 8), laid by generation as patches
  (`RingedRule.Patches`, shaped as the pond is), so the grass laps over them by the same edge as over the cave's ground.
  A ground's `Rank` says only whose edge is drawn over whose. **The grass holds rare details** (decision 0096,
  `TileLook.Details`, `TileDetail`, `TerrainLooks.GrassDetails`): a trio of flowers, a sprout, flat pebbles, painted flat into
  one tile of plain grass in `GrassDetailsOneIn` (15), by the tile's place alone, only on the painter's plain path, so never at
  an edge; about 25 a meadow (`TenWorldsTests` prints it).
- **Grass had fields no other ground has** (decision 0079, now drawn only by a ground with no `Tile`; `TerrainPainter.Grass.cs`, `GroundLook`, `CloverLook`):
  clover in drifts, blotches of shade and of light, bare earth, and an edge of blades where it lies over lower ground
  (none between two grounds that both end in blades: fallen petals lie on the grass itself, `TerrainLooks.Texture`).
  **Nothing in it is a flower or a coloured speck: whatever reads as a plant is an object on a tile of its own, which
  the player can take away** (decision 0086, the owner's word), but for the drawn grass's rare details (decision 0096). Each is off
  unless a look says otherwise; `MeadowArtTests.OtherGroundsAreAsTheyWere` holds a hash of every other ground. A lattice
  for a texture must not divide a tile (cells of six, lattices read at thirteen sixteenths), or the lab's `no-repeat`
  finds a grid. A blade is one length all the way out (`Tooth`, by the pixel's place along the line between two tiles,
  never by a cell of two by two, which leaves holes). A patch of earth is whole: its middle's tile says whether it is
  there (`Earth`), so it is never cut along the line between grass and grass under the sky, which differ in `Bare`
  alone. A test tells a clover leaf from a blade by `TerrainPainter.GrassAt`, not by its tone.
- **Every tree with leaves is drawn in `tools/mockups/leafcrowns.py`** (decision 0276, six rounds with the owner), its trunk in `stems.py`, the spruces in `crowns.py`, and written as code by `python3 -W ignore tools/mockups/export_trees.py` into `ObjectArt.Trees.g.cs` and
  `ObjectArt.Blossom.g.cs` (never edited by hand); `ObjectArt.Trees.cs` is their hub. **A crown is built in space: a few rounds, the small ones in front, and leaves laid over them like shingles, calm and bushy, neither frizzy nor shiny**, three to a kind; trunks are as he wants them: never change one. Never a line round a crown; what a tree bears hangs under its leaves. The bare cherry is the
  blossoming one and the golden birch the birch, tile for tile; amber, deep, gold and silver trees are the same pictures in other colours. `TreeArtTests` holds their rules. A palm stands on the skywell's sand (decision 0104), its shade a star on the sand (`SandShade`, decision 0107). The wind bends them all (decision 0192).
  The palm is the tile `greatfern`. The skywell's sand is the ground `sky-silt` (`TileLook.SandRows`, `Palette.Sand`), its
  spring a `RingPool` laid in it as the meadow's pond is, painted flat (decision 0105), on top of the sand with a pale
  rim (`WaterLook.Rim`, decision 0106). The skywell is sand to its rock; its spring is clear (`WaterLook.Clear`, `ClearLook`,
  `TerrainPainter.Clear.cs`: the sand and shells seen through it), ripples and glints moving on it by the clock
  (`Rendering/Ripples.cs`, the client's alone, never within `TerrainPainter.ShoreKeep` pixels of its shore), and patches of
  grass lie in the sand within two tiles of it (`TileLook.DetailsNearWaterOneIn`, decision 0108). A tree's design is
  `ObjectArt.DrawnTreeDesignAt`, by the tile. A ringed place is parted in two (`Strewing.Part`) and a strewn line may keep to a side
  (`RingStrewn.Side`, `Mix`): broadleaves one side, birches the other. The lab exempts them from `no-ink-outline` alone
  (`Subject.Licensed`).
- **The meadow's rocks, flowers, stumps and logs are the owner's** (decision 0091): written as code by
  `python3 -I tools/mockups/export_foliage.py` into `ObjectArt.Foliage.g.cs` (never edited by hand) from
  `tools/mockups/look_foliage.py`'s second round and more made from moved seeds; drawn by `ObjectArt.Foliage.cs`. Each
  stands set into the turf: grass over its foot in its picture, the earth broken round it its `Picture.Ground` (drawn in
  pass 2 under all that stands, before any shadow), and **its shadow cast by the light from its own pixels**
  (`ObjectArt.Cast`, `Picture.Cast`: down and to the right, never drawn into the picture; a thing with one has no oval).
  **The rocks are the owner's own drawing** (decision 0097, `tools/mockups/look_rock.py`, `game_things`): ten lavender models
  with no blue, and the foot of every rock, stump and log is theirs, a deep green down its sides and a skirt of pale and dark
  blades along its foot, wider than it; these cast no shadow (`Foliage.Reach` -1) and have no earth round them.
  So flowers of every colour and pebbles stand now (not `Flat`) and stop nothing, and may rise over the tile north. A
  boulder's design is grey, warm or mossy by a slow field (`BoulderDesignAt`). A short log is two tiles, cut at the line
  between them picture, ground and shadow alike (`ShortLogPiece`, `WholeShortLog`); the meadow lays only short logs.
  **A flower is a single bloom** (decision 0092, `tools/mockups/look_flowers.py`), a species to a kind, exported the same
  way four ways each: sunburst `flowers`, a small starbloom `flowers-white` (the meadow's and the glade's two), veilorchid `-pink`,
  nightshade `-violet`, bloodthorn `-magenta`, dewbud `-peach`, aurora lotus `blue-spikes`; the lanternflower is kept
  (`ObjectArt.Lanternflower`) for a place of its own. Leaf and stalk tones stay above the lab's near black (38).
  **The tall grasses** (decision 0093; drawn since 0134 with the low plants, `ObjectArt.Plants.cs`): `tall-grass`, `seed-grass`, `pampas`,
  `foxtails`, `sedge`; each leaves a stubble of its own and grows back as itself. In the meadow's letters `6 7 8 0` are
  sedge, pampas, foxtails and seed grass (`9` is the art lab's own band), `*` and `Z` its darker grass and earth (decision
  0095); `NatureTests.Walked` lists what feet pass through. **The meadow strews its undergrowth
  again** (decision 0127): ferns, tall grass, mushrooms and reeds as drawn anew; the older kinds stay, not strewn there. **No bush is laid anywhere** (decision 0194: he finds them outdated; the tiles stay for when one is drawn again; the Blushgrove keeps its own).
- **What the player stands behind is seen through** (decision 0199, `WorldRenderer.SeeThrough.cs`, `Look.SeesThrough`): the whole of whatever is taller than they are, a tree with its trunk, a crag, a pillar, drawn after all that stands at two fifths of itself, never by dropped pixels; for the player
  alone; a critter behind a tree is hidden still. What stands is drawn if any of it touches the view, however broad it is
  (`Picture.Reaches`, decision 0151), so no crown pops in at the screen's edge.
- **The art lab's reference parts are committed PNGs.** Only `tools/artlab/prepare_references.py` needs Python
  and Pillow, and only when `parts.json` or a reference picture changes; run it then (`python3 -I
  tools/artlab/prepare_references.py`) and commit the parts with `parts/cut.json`, or a test says the parts are not
  of `parts.json` as it is.
- **The owner's own pictures are matched; no other reference is** (decision 0077). A thing of ours that follows a part
  of them is a line of `Subjects.Beside` (`tools/ArtLab/Subjects.Owner.cs`) and leaves the test's list of parts not
  yet painted, which only shrinks. Grass and the meadow's tree are scored in the group `owner`, shown in `terrain`.
  Matches see colour, contrast, outline, the lit side and the scale of lumps and of grass, not leaves: where the eye
  and the score differ the eye is right and the measure is mended (`docs/art/process.md`).
- **The window runs a `Running`** (`Game.Client/Program`): the title menu, or a world being played, and the
  moves between them. Continue opens a saved world (`App.Open`: the one played last, or a new one, `SavedGame`
  in `Game.Sim/Saves`), made chunk by chunk as the player walks; New world begins one (`SavedGame.Begin`).
  With `--seed` it plays `NewGame.Start(seed)` at once, never saved; `--continue` skips the title. Leaving a
  world goes through `Playing.Close()`, which saves and lets go of its lock. A test of the title drives
  `Running` with frames of plain input (`TitleDriver`, `TitleTests`). `DemoWorld` is only the art lab's fixed scene now.
- **Tests never touch the player's own data folder.** A test that saves uses a `TempFolder` (under
  `build/tmp`) and `--data`; `App.Open` takes the seed a new world gets, so a test plays the same world every
  time. Tests play far faster than real time: a test of a save on the worker waits for it (`Saving.Busy`),
  and ends with `SaveNow`; a test of what happens while a save is being written holds the worker
  (`Saving.HoldWrites`) and lets it go in a `finally`, never counting on it being slow. An open world is
  locked (`.lock`): a test lets go of it (`OpenedWorld.Dispose`) before opening it again, as the window does
  on closing.
- **Luck is stirred on opening, never in a tick** (decision 0064). `SavedGame.Open`, `Begin`, `Continue` and
  `NewGame.Start` take a stir, mixed into the session's `Random` alone (`Luck.Stirred`), never the plan's; with none
  they are exact, as every test's opening is unless it gives one. The window gives one (`App.StirFor`: none with
  `--exact`, `--stir n` for the run's first opening, else the entropy function); `--seed` is always exact. `App.Open`
  and `Running` take the entropy with no default: only `App` names `Entropy.Fresh`; a test gives `TestLuck.Never`,
  which fails if drawn, and opens exactly (`TestLuck.Exactly`, `TitleDriver`, `Options { Exact = true }`). Only
  `LuckTests` stirs. A stirred opening adds a line to the world's `luck.txt` before the first tick, says it in `Details`,
  and is kept in `world.json`'s `stirs` (newest 64, not hashed).
- **Everything that decides what happens next is saved and hashed.** A new field of the player, a creature,
  a drop or the session goes into `ThingsJson`/`WorldJson` with a default and into `Hashing`, or
  `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough` fails. Shots in flight and struck tiles are not
  saved (decision 0024): that test saves only at moments with none.
- **Long waits are a time written down** (decision 0065). A tile whose kind has a line in the growth table
  (`Content/Growths.cs`, `WorldTables.Growths`, resolved by `GrowthRules`) keeps in its chunk the tick it is due and
  its lot (`TileTimer`, `Chunk.Timers`), set by `Growth` when the tile comes through the one door (a lot from the
  session's `Random`) and dropped by any other change to it; a tile written without the door (generation, a text map,
  loading) is not timed. `Growth.Step` (after the drops) fires what is due in the chunks in the world, and
  `Keeping.BringBack` catches a chunk up as it comes back (`Growth.CatchUp`: what is due by the last tick whose growth
  step ran, so *before* this tick within a tick, through the tick just played as a world opens), before anything acts
  in it. A chain's next due is counted from the last due, its lot hashed from the last (`Luck.ChainSalt`):
  a firing draws no chance, so near or away is the same tile for tile and timer for timer. A test of growth plays
  tables of its own with growths of seconds; count firings (`Growth.Fired`, `CaughtUp`), never time them.
- **How far off the world is there, alive and painted is in `Rings.cs` alone** (decision 0151): seen 28 tiles from the player at the
  most, ready 48, made 64, active 80, kept 96. Nothing has a distance of its own: a place's people live within `Rings.Ready` of it, a scene
  leaves a thing out only if it is `Far`, a speck if it is `OffScreen`, and the renderer draws whatever touches the view (`Picture.Reaches`).
  `InSightTests` compares the rim of a window with the same place in the middle of a broad one, pixel for pixel; a new place is added there.
  A large place is found from the plan (`PlaceFinder`), never by a tile of its own, whose chunk may come late.
- **The world is put away** (decision 0026). Chunks more than `Keeping.Loaded` (6) chunks from the player's
  leave the world, with their creatures and drops, and come back as they were; creatures and drops beyond
  `Keeping.Active` (5) are not stepped. A roaming creature (one the director brought) is let go instead: with its
  chunk put away, or after `Spawning.LetGoAfter` (1,200) ticks running more than 48 tiles from the player, stepped or
  not (decision 0063); guardians and `/spawn`'s never roam. Count chunks made with `Generation.Made`, not `World.ChunkCount`.
  `Game.Sim` knows only `IChunkKeeper`; `Game.Saves.Regions` is the keeper of a saved world. A chunk kept
  but not to be read just now comes back `Brought.Later`, and is never made in its place.
- **A save copies on the main thread and writes on a worker** (`Saving`). The worker sees only copies and
  region files as read, which never change; `Regions` is touched on the main thread alone. Region files are
  written first, `world.json` last. Opening sets aside every region file from a save later than
  `world.json`'s before anything is read, and puts its `.bak` back (`SavedGame.Sweep`); a session reads from
  the disk only region files it has not written, of its `world.json`'s save or before; and a save that failed
  has its region files written over in place by the next (`Storage.WriteOver`). So the files on the disk are
  one whole save, whenever the game stops (decision 0024). A file that could not be read is never written
  over: a region file that cannot be read just now makes its chunks and the next save wait, and is tried
  again every 30 ticks of play. Nothing in a tick ever sleeps or reads the clock to wait for a file.
- **A world that cannot be opened now is not lost.** Another window has it, its folder cannot be written, or
  the file system refuses a file of it for longer than a few tries: `SavedGame` throws
  `WorldUnavailableException`, and so does `App.Open` (a data folder that cannot be used too); the title stays,
  or is shown for `--continue`, says why, and leaves the settings alone (decision 0038). Only a file that is
  there and cannot be read for what it holds is set aside and taken for lost. A new world is never begun into
  a folder that holds a world, whole or not (`SavedGame.Begin`), and the title takes any folder of a name as
  taken (`SavedGame.Taken`); a new name is letters, digits and dashes (`SavedGame.IsNewName`).
- **A world opens only in the version of the game that began it** (decision 0050, the owner's word, until the
  first release). `world.json` is format 3 and says `begunWith`, which must be `Plan.GenVersion`; region files are
  format 2, their records holding their chunks' timers (decision 0065), so milestone 14's worlds (`world.json` 2,
  region files 1) are refused. A world of another format or generation, or with a region file of another format
  either way (`SavedGame.Sweep`), throws `AnotherVersionException` (a
  `NotSupportedException`, which `Storage.Read` passes through, so no `.bak` is read in its place) and then
  `WorldUnavailableException`: the title says an earlier or a later version made it, and nothing of it is
  written, set aside or begun over. Generation's versions come from ranges (m12: 4 to 19; m13: 20 to 39; m14: 40 to
  59, decision 0062; m16: 60 to 79, decision 0070; m17: 80 to 99, decision 0080; m18: 100 to 119, decisions 0088 to 0105; m19: 120 to 139, decision 0120; m20: 140 to 159, decisions 0125 and 0137; m21: 160 to 179, decision 0140; m23: 200 to 219, decision 0160; m24: 220 to 239, decision 0173; m25: 240 to 259, decision 0181; m26: 260 to 279, decision 0187; m27: 280 to 299, decision 0202; m29: 300 to 319, decision 0213; m30: 320 to 339, decision 0271), a new number for each push that changes what generation makes.
- **FNA throws from native code right after it logs a graphics error**, which ends the process on Linux and
  macOS. So `Program` restarts the game with OpenGL from its log hook when no driver starts, before `App` has
  opened the world; after that, only `NoSuitableGraphicsDeviceException` is the driver's doing, and any other
  failure before the first frame is said as it is, with no restart. `App.Dispose` lets go of a world it opened
  and never played. Tests run the game itself, and a copy of it without its font (`SavedWindowTests`). Every
  notice goes to the console as well.
- **Generation must give the same bits on every machine.** Nothing in `Game.Gen` takes a sine, a cosine or a
  power: a test allows of `Math` only `Sqrt`, `Abs`, `Min`, `Max`, `Floor`, `Clamp` and `Sign` there and in the
  world's tables. Each part draws from a generator or a salt of its own (`Gen/Parts.cs`; a rule of the tables
  from its own salt or the hash of its role name, `mossdeep.open`), and a test checks none is shared. A name is
  hashed with `Hash.Text`, never `GetHashCode`, which changes from run to run. The golden worlds (`GenTests`: their tiles and what `Life.In` puts in their chunks) fail if
  a hash moves. To change generation on purpose: raise `Plan.GenVersion`, paste the hashes the failing test
  prints into `GenTests.Golden`, and copy `build/golden/*.txt` over `tests/Golden/`.
- **A passage is laid only where it can be walked** (`Gen/Joining.cs`, decision 0053): every tile of its centre line
  and both tiles beside each diagonal step are ones the Ways pass opens for it (`Plan.PassageOpens` in the first
  area: not its closing edge, a tile off the start room and off what a structure writes; in a plot, ground plots plan
  and off its structures), its bend inside the caller's bounds. A place no bend joins is left to the pick (a first-area
  chamber is joined tile by tile instead). `ReachTests` walks every passage of 200 whole worlds end to end.
- **The interface acts first, and its changes to the world are orders** (decisions 0027, 0028). Positions come
  only from `Layout`; the interface shows the bag through `Orders.Preview`; an order runs at the start of the
  next tick, so a test that clicks steps a frame before it looks. Bag slots 0 to 9 are the hotbar. A press
  belongs to where it began. In a test, `Hands.ClickAt(layout.Slots[i])`, `Hands.Say("/give stone 5")` and
  `Hands.Type` play the interface; `Play.Ask(order)` and `Play.Command(line)` give orders straight. Tapping the
  same key twice running lets it go for a frame between (`Hands.Tap`).
- **A making is an order too** (`Order.Craft`, decision 0036), shown by the preview. Whether a station is
  near is worked out from the tiles whenever it is asked (`Crafting.StationNear`); nothing about it is kept.
  A making trains crafting only once the tick's orders are done (`Crafting.Settle`), so the preview, which
  trains nothing, sees the reach the tick does; crafting's level opens no recipe. A making never takes what is
  worn (`Bag.CountInSlots`, `TakeOut`). Crafting is part of the open bag (decisions 0250 and 0251), whose layout is `Layout.For(…,
  forBag: true)` and whose scale may be a step smaller: always take positions from the interface's `Layout`,
  which follows what is open. Bag, crafting and the mirror are placed in `Layout.Bag.cs` and `Layout.Crafting.cs`, framed by `BagView.Frame` in the oak of `OakArt`; what all that is worn adds up to is `GearSums`: a new thing it can give wants a line there, or nobody is told. Its recipes scroll (`Layout.RecipeTop`, kept by the layout and carried to the
  next): a recipe's well is pointed at and drawn only when `RecipeShown`, and in a test the wheel is
  `Hands.Turn`. The gamepad's focus keeps to the window it is in while it can (`Navigation`).
- **What a place gives back** (decision 0066): an object's `TileKind.Leaves` is written in its place when it is taken
  (roots a `root-stump`, loose stones `stone-chips`), each timed by the growth table back to what was taken (6 to 12 and
  4 to 8 minutes); cleared at a stroke, nothing comes back. A held use strikes no tile whose time began since the hold
  began (`Player.heldSince`, saved and hashed; `Growth.Began` from the tile's timer), so every stump and chip a hold
  leaves waits for a new press, swept over or not; one an earlier hold left is cleared. **The plant** (decision
  0067): moss held is planted as a `moss-sprout`, only on the grounds its growth line names (`GrowthRule.On`, asked by
  `Building.CanPlace`: earth and loam), then a `moss-clump` (2 to 3 min), then a glowcap (3 to 5 more), which lights and
  gives 1 to 2 moss. How many a thing gives is drawn by `Luck.Count` alone (`TileKind.DropsUpTo`, creatures' drops too),
  only when there is a range. **Natural places give back** too (decision 0076): flowers picked leave stems that flower
  again in 5 to 9 minutes, and a blossom tree gathered is a bare tree that blooms again in 8 to 14. **What grows is
  in the grass and can be taken away** (decision 0086, the owner's word; `TakingTests`): a tree of any kind, a bare
  one too, is felled with a pick (`Tiles.TreeHealth`: five strokes of a stone pick; a bare hand rings off), gives wood
  and leaves nothing (decision 0194, the owner's word; a `tree-stump` stands only where generation strews one); no tree grows back of itself. The undergrowth follows (step 8): tall grass and a fern are cleared by hand and
  leave their own stubble (`cut-grass`, `cut-fern`, flat), the same plant again in 3 to 6 minutes; mushrooms give
  `mushroom` and leave `mushroom-spawn`, which fruits in 6 to 10; pebbles (one stone) and a leaf clump are picked up
  for good; a bush is cut with a pick to a `cut-bush` (it stops feet as a bush does), a bush again in 8 to 14 minutes,
  and cut twice is gone; a boulder, now low (a shot flies over it), is broken by a stone pick alone for 2 to 4 stone.
  Reeds and a fanleaf are pulled likewise (`cut-reeds`, `cut-fanleaf`); a pale lily and lily pads are never taken.
  Stubble or spawn cleared is gone for good. **A fallen log is a row of pieces** (decision 0084: `log-west`,
  `log-middle`, `log-east`, `log-short-west`, `log-short-east`; `TileKind.Piece` says how far west its log's west end
  is), painted whole and cut (`ObjectArt.WholeLog`), and the stroke that breaks one piece takes them all
  (`Digging.TakeTheRest`). What a thing leaves stops feet as it did but may be lower. `GrowthRules` refuses a line whose tile and result stop feet differently (`Blocks`, `Low`), so a timer
  never traps a body nor opens or closes a way; and where what a strike leaves blocks, its drop bursts at the striker's
  feet (`Digging.Strike`'s `striker`), never inside what stands.
- **An object that lies flat** (`TileKind.Flat`: roots, loose stones, a stump, chips, a moss sprout, the stems that flowers
  picked leave (a colour is a kind, `Tiles.FlowerKinds` and `StemKinds`, decision 0087: a patch of one kind is a patch of one
  colour, and stems flower again the colour they were; the flowers themselves stand, decision 0091), a pale lily, mushrooms and their spawn, a leaf clump, the stubble of cut grass, a cut fern, cut reeds and a
  cut fanleaf, lily pads on the pool, amber caps and their spawn) is walked over; **only loose stones, chips, lily pads, sherds and the whale's bones are still painted so: the rest stand** (decision 0134, `ObjectArt.Stands`). What is painted so is painted with the ground, inside its
  own tile (`TerrainPainter.FlatObjects`), and is in no list of what stands; one that gives light (the lily) is in the
  chunk's `Lights` all the same, its halo where its glow lies (`ObjectArt.Halo`, decision 0076). It blocks nothing; in a wall's
  shadow its pixels step down their own ramp as the floor's do. A kind may have several designs (`ObjectArt.Designs`; none is mirrored now, which would light it from the
  upper right: `Mirrors` is 1): a tile's picture is `ObjectArt.PictureAt(kind, x, y, frame)`, by its place, for a kind
  strewn side by side (`ObjectArt.SideBySide`: flowers, stems) by a chessboard as the ground's details are, so two side by
  side never match, for any other from all its designs alike; ask it, never work it out again. What stands
  may have frames by the clock too (`WorldRenderer.ObjectFrame`: a flame's); trees have designs but are never mirrored,
  which would light them from the upper right (`ObjectArt.Trees.cs`), nor is what else stands in a place (a bush, a
  boulder, tall grass, a fern: `ObjectArt.Plants.cs`; what lies in the grass: `ObjectArt.Undergrowth.cs`); the lab's `no-mirrored-halves` fails a tree or plant built of
  mirrored halves. A blossom tree's petals fall in the standing pass,
  placed by the clock alone (`ObjectArt.PetalAt`), on the base line of where they land. In a text map, `r` is roots, `o` loose stones
  (`O` on slate), `%` a rimstone wall and `;` its ground, `k` a mossrock wall and `j` loam, `b` a basalt wall
  and `h` ash, `d` deeprock (on rimstone ground), `g` a glowcap on loam, `~` still water, `=` spring water and `&` pool water, `_` silt
  and `-` sky silt, `"` grass, `^` sky grass and `'` sky petalfall. These fixed letters are one table
  (`Gen/Letters.cs`), which structures are written in too, with upper-case letters relative to the biome they are
  laid in (`W S G P L C`), `+` a door, `@` where `/go` stands the player and `?` the cave; a new fixed letter goes
  there, after a grep shows no test map uses it as a mark.
- **The world is an island** (decisions 0160 and 0161; `Content/IslandShape.cs` its numbers, `Gen/Island.cs` its shore, `BiomeMap.Islanded` and `Landed`
  its biomes, `Content/Tiles.Island.cs` its sand and sea). The last zone has no end and no sectors: never loop to `zone.Outer` nor measure the world by
  `Zones[^1]`; a test of what lies round home goes by `RoundHome.Far` (320), one of a whole island by `plan.Map.Island!.Reach`.
  - **How far a tile lies from the shore is a coarse field, worked out when the shore is first asked after** (`Island.Field`: some 50 ms, once a plan).
    Within `IslandShape.HomeLand` (380) of the centre there is land whatever the seed, and `Island.Home` answers without it: nothing that only looks
    round home may ask `Reach`, `Shore`, `Bay` or `Beach`, or every test that makes plans by the thousand pays for an island each (`KeyPlaceTests`
    took seven minutes when a plan's gates did).
  - **A biome with no rock is `Flat`** (the strand, each kind of sea) and has no `Open`: to tell a band of solid rock ask `!Flat && Open == null`,
    and whether feet stand anywhere in a biome, `BiomeRule.Stands`. Plots and structures never lie in one.
  - **A field of noise is read turned out of line with the tiles** (`Island.Turned`, `Aslant`): value noise runs level along the lines of its own
    grid, and a shore or a border along one is dead straight for thirty tiles. A new field of the island takes a salt of its own in `Parts.Salts`.
  - **The lands** lie to either side of a border through the centre (`Island.Land`), which wanders the more the further from home, with pockets
    (`Island.Pocket`); both tell tiles, and `BiomeMap.Landed` blends within `LandsBlend` of either. It is made for two lands of equal shares: a third wants a layout of its own.
  - **The sea is ground**: `sea-shallows` is waded (`TileKind.Wade`, `Tiles.IsWade`: only a floor is laid on it, what is built stands on that floor, no fire),
    `sea-shelf`, `sea-deep`, `sea-dusk`, `sea-dark` and `sea-night` are edges as still water is. The painter gives each a flat tone; what is seen of them is the sea's own picture over that (the next bullet).
  - **The coast has a rock of its own** (decision 0163): `BiomeAt.Coast` says a tile's rock is saltstone, on the beach's sand under the open sky for its first tiles from the water (`BiomeMap.CoastOpen`) and on `drift-sand`, the
    same sand under the roof, after them (`CoastRoofed`); in the shallows, that it stands in the sea. Toward a shore with no beach the caves blend toward solid rock (`BiomeAt.Other` may be `BiomeMap.Solid`, no biome: ask before indexing by it).
    A cave's floor among the coast's rock is that sand, so a rule that asks "is this the biome's ground" asks for it too (`GenTests`, `IslandTests`).
  - **What lies loose may lie by handfuls** (`LooseRule.ClumpAcross`, `ClumpOneIn`; in another rule's handfuls with `ClumpsWith`), **and may be two tiles long** (decision 0164: `LooseRule.East`; such rules come first, name their ground and lie
    anywhere; the pass is handed the tiles west and east of its own). The island's rocks are things and no walls: `sea-rock`, a crag (`sea-crag-west`, `sea-crag-east`: painted whole and cut at the line between, taken whole, too high for a
    shot), on the strand `strand-boulder` and `shore-pebbles` (`shore-rock` is the hidden beach's alone). **Their pictures are the chosen mock-up's own**, written by `python3 -I tools/mockups/export_coast.py` into `CoastDrawings.g.cs` (never
    edited by hand), and where each meets the water its picture says (`Waterlines.At`, below); the sea is told of a thing set down or taken away only where that changes whether feet are stopped.
  - **What a world has a set number of stands within `HomeLand`**, 24 tiles from each other and from every other structure (`Landmarks.Apart`).
  - **Valleys** (decision 0165; `Content/ValeShape.cs` where they run, `ValeKinds.cs` what one is made of in each land, `Gen/Vales.cs` the walker and its pass, `Gen/Forms/ValeStrewing.cs` what a plot strews over them): lines walked out of
    the seed, open to the sky, at their narrowest broad enough for the whole day to reach their middle (the day is four tiles deep). Ask `plan.Vales.In(kind, x, y)` whether a tile is of one (a test: `GenTests.InAVale`); `At` says how deep and how
    far from the nearest middle line. **Those of home's sure land are laid at once and never ask the shore; none crosses the edge of that land; past it a tile's are those begun in the squares round its own**: so the same valleys whichever tile
    asks first, and what lies round home still asks nothing of the island's field. A walk uses no angle: a turn is a step across the way, then the way made a tile long again. **The way down a valley is always clear**: nothing strewn within
    `Vales.WayClear` of its middle, nothing on a plot's outermost tiles, and on a planned way nothing that stops feet and no water (a log lies whole or not at all). **No structure stands within `Plot.OffAVale` of one** (`InAVale`, asked before the
    map). A valley is felt as its ground is (a meadow's, a skywell's). Its strewing is the meadow's own engine (`Strewing` takes a `RingedRule`); a letter of a valley's legend must not be one of the fixed letters (`Letters.Fixed` wins). `/go valley`.
  - In `Game.Gen` and the tables, `Math.Ceiling` and `double.IsPositiveInfinity` are refused with the sines: `IslandShape.Endless` is a large number.
  - The golden worlds' second window lies at the strand's nearest place to the centre (`GenTests.WindowCorner`); the letters of sand and sea are Greek.
- **An open sea is `OpenSea`, not `OpenWater`** (decision 0162, `Rendering/Sea/`; the look is `Art/Terrain/SeaLook.cs`, the island's `TerrainLooks.HomeWater`): a sea goes on past any window, so it is kept by the chunk as it lies still
  (`SeaChunk`: how far each pixel is from the shore, the still water's colour over its bed, how open the sea is, how near something stands in it) and painted a window at a time. `CoastShotsTests` saves the game's own frames of it to `build/shots/coast/`
  (a wave in eight frames, the shores that face each way, boards and rock in it, and a strip from the shore out to the night), `CoastFilmTests` a walk down the strand and out to the shelf (`build/shots/coast/film/`; `SANDBOX_FILM=1` and `tools/film.sh` for one to send); `SeaTests` holds its rules with no window, since it is painted on the CPU.
  - **Its shore is the painter's** (`TerrainPainter.RoundSea`: `RoundShore` with rock that stands in the sea taken for water). Where two kinds of sea meet the line is `SeaChunk.Soft`, by the tiles too.
  - **The water's tone goes by the wave's slope** (`SeaChunk.Tone`, `SeaLook.ToneBy`, `OpenSea.Toned`): a side turned to the light is a tone lighter, one turned away a tone darker; that, more than any shading, is the sea's shape. A glint is
    the highest pixel along the line its water slopes by (`OpenSea.Tops`), never along the screen's own rows and columns, which makes a lattice of a sea that faces east.
  - **Foam is spent toward the sand** (decision 0166, the owner's word; `SeaLook.Dies`, `OpenSea.Rolling` and `Foamed`): a line of foam falls in from 60 pixels out, breaks into lace and is gone before the edge; on the sand a wave's foam is faint
    at its front. No white line and no dark one runs along the edge of the water, and wet sand is lighter toward its top. The hidden beach's surf does the same (`OpenWater.Surf.cs`): change both.
  - **Everything that moves in it is by the clock and the place alone**: nothing is kept for a wave, not even how wet the sand is, so the same sea is seen through any window (`SeaTests.TheSameSeaIsSeenThroughAnyWindow`, and the strand in `InSightTests`). The
    waves come from where the open sea lies, by the corner of a tile (`SeaChunk.WayX`): the two of eight ways nearest, each by its share. What is said of a line along a shore is said of a place's foot on the shore (`Rolling`), never of a column.
  - **A painting is spread over two frames** where frames come faster than `OpenSea.Rate` (20 a second): the leaning in one, the colours in the next. One asked for now and then (a test's shot, a film at four frames a second, a leap) is painted at once.
  - **Whoever draws with a `WorldRenderer` of their own hands it the scene's sea** as they do its waters (`drawn.Sea = scene.Sea`); `Playing.DrawWorld` and `Overview.Paint` do.
  - **Wading is `Mover.Sunk`**: how many rows of a picture, up from its feet, are under water. The scene asks `Scene.Wades(x, y)` for whoever walks (the player, creatures); the renderer leaves those rows out and the sea shows them (`OpenSea.Sink`). On boards nobody wades.
  - Under boards the sea is not painted (`SeaChunk.Covered`); under rock it is. A chunk is made again only as far as a change touches it (`SeaChunk.Stale`): a ground, its shore and all; what stands in it, its rocks and its bed; rock within `SeaChunk.Reads` (a chunk)
    of it, its wave map alone.
  - **Waves break on what stands in the sea** (decision 0167; `SeaChunk.Rocks.cs`, `SeaChunk.Waves.cs`, `OpenSea.Strikes.cs`, `WaterSheet.cs`, `Scene.Spray.cs`). **Where a thing meets the water its own picture says** (`Art/Waterline.cs`): the lowest pixel of
    each column in front, true to the pixel, and behind it hidden by the thing. Never write a foot down beside a picture, and never go by the tile. The wave map says how much of a wave comes to a place (`Comers`) and how much later (`Late`), and how near before rock it lies (`Ahead`): there a wave
    that will strike is seen to rise, or it seems to break on nothing (the owner saw it at once). `Shore` ends nine tiles out, since the water's look goes by it; how far out rock really stands is `Shore` and `Farther`. With nothing in reach
    there is no map (`Meets`), and the sea is painted as it was, pixel for pixel. When a wave strikes is a pixel of an edge's own moment (`OpenSea.Since`), by the clock and the place; nothing of it is kept.
  - **The water in the air is worked out from the edge it strikes, never a picture of a splash** (the owner's word: "careful with the predrawn splashes"). What moves takes its edge along (`OpenSea.ShapeOf`, `Throw`): whoever wades today, a boat later, whose hull
    needs only its picture, and then a lee and a wake of its own.
  - `WaveTests` plays a sea made by hand, its shore 1,024 tiles from the middle of the world as an island's is: farther than nine tiles from a shore the waves come from away from that middle, so a sea made round it has them come aslant.
  - The sea's tiles are of the family `sea`: `step.wade` underfoot, `wash.surf` of itself. The ambience holds nine voices with it (`SoundTests`).
- **Generation is version 320** (decisions 0037, 0046, 0047, 0049, 0052 to 0054, 0062, 0070, 0080, 0081, 0084, 0085, 0087, 0088 to 0093, 0095, 0120, 0137, 0140, 0154, 0160, 0161, 0163, 0164, 0165, 0168, 0169, 0172, 0173, 0175, 0176, 0181, 0182, 0185, 0187, 0202, 0203, 0206, 0212 to 0234, 0236, 0248, 0254, 0258, 0260, 0271, 0272, 0278, 0280): the first area with its roots and
  loose stones from the rock beside them, a glade under the sky, a pond and two shrines, placed by cost in the order of
  the table (a broad place may find no room; a glade stood in every first area of 200 seeds measured) and joined to its passages, and two gates at
  its edge, sealed with rimstone, whose ways out cut the band onto the island; a band of rimstone to 116 tiles; then an island some 2,000 tiles across
  and its sea without end (the zone is still named `ring`; the bullet on the island below): its lands mossdeep (mossrock
  caverns over loam, lit by glowcaps, where mossbacks come) and cinderways (narrow ways in basalt over ash, by a ridged
  field: dark, where cinderbacks come), to either side of a border that goes by home, joined by the zone's own ways (`Zone.Ways`), which cross
  it; valleys open to the sky, one from each gate; a strand; six kinds of sea. Generation runs on the main thread (decision 0051): a chunk's
  median is under 2 ms in every biome (`GenCostTests`), a walk through every biome keeps every tick's work and
  time in bounds (`WorldWalkTests`), and `Generation.Farthest` stays within the island's reach and its shallows. **It is passes over a tile** (decision 0045, `ChunkGen.cs`): `BiomeMap`, `Cave`, `Ways`, `Vales` (decision 0165),
  `Pits`, `Lay`, then `Loose`, each a file, each writing a `Cell`. A pass never reads the world; one that reads past its
  tile reads its neighbours' earlier passes worked out again, within `ChunkGen.Apron`. Their precedence is kept
  by rules a test holds: a planned torch stands on any tile open once the ways are done, on its floor (a torch
  beats a pit: 2,000 seeds); a pit only in the cave's own pockets; the first cave (`Gen/StartRoom.cs`, decision 0248: lobes grown from the seed, three ways out) overrules all in its
  tiles, and nothing lies loose anywhere in it but its own (600 seeds); a loose rule applies when its condition
  and its roll both pass, the first winning. `ChunkGen.Make` and `ChunkGen.Tile` must agree. What generation puts
  living in a chunk is `Life.In(plan, chunk)`, when it is first made: only what a place is built to hold, the plan's
  creatures in its chambers, then its structures' guardians (decision 0062; ordinary creatures come of themselves);
  a biome's light is what it lays loose that glows. A creature may wear another's
  figure (`CreatureKind.Figure`) in a palette of its own name (`CreatureArt`). **A biome is a line in a table** (decision 0046,
  `Content/Biomes.cs`) naming its zone, rock, grounds, rules, native creature and felt line by string; a wall's own ground is its
  tile's `Under`. `new Plan(seed, tables)` resolves the tables once (`BiomeRules`), refusing a name not answered
  with a sentence; the passes read only the resolved rules. **The biome map** (decision 0047, `BiomeMap`): zones
  from the centre out (`WorldShape`), the first area an exact disc, every other edge moved by a warp clamped to
  8 tiles; (in the tests' own tables, and in the game's until decision 0160 made its last zone an island) sectors by a whole-number bearing (`Bearing`: never `Math.Atan2`, which differs by machine), turned
  by the seed, wobbling, and blending the cave's openness within 10 tiles of a border. The map is where things
  *begin* (what generation makes); what happens at run time reads the biome *felt* from the tiles round a place
  (below). Tests of the map use
  `tests/Support/TestTables.cs`, tables of kinds the game already has. The first cave has five to seven roots and six to eight loose stones,
  more than a workbench and a stone pick need, so no new player is ever stuck: `GenTests` checks it against the
  recipes over 600 seeds. A test asks the plan where they are (`Beginning`), and never counts on a place.
- **Far lands and isles** (decisions 0271 to 0281; `Content/FarLand.cs`, `IsleShape.cs`, their lines in `WorldShape.cs`; `Gen/Island.Far.cs`, `Island.Isles.cs`, `IsleMarks.cs`, `City.cs`; `Biomes.Far.cs`, `Structures.Far.cs`, `Spawns.Far.cs`, `Tiles.Far.cs`): Whitefell, Reedmere and the Underglow past the lands round home, five isles at sea. `FarLandTests`, `FarShoreTests`, `FarLivesTests`. `/go whitefell`, `/go isle-of-ruins` and so on; there is no boat yet.
  - **Nothing that looks round home asks where they lie**: they are of the island's coarse field, which takes a tenth of a second and is worked out on a quiet thread as a world opens (`Island.Foresee`). Where a thing lies in such a land is asked of the map (`plan.Map.At`), how far inside its edge with `BiomeAt.Inside`.
  - **Warm sand keeps off snow** (`FarLand.Shore`, `BiomeMap.OffSand`, `Tiles.IsWarmSand`): a new cold land takes a shore of its own.
  - They lie open, so what grows is strewn in drifts and stands apart (`LooseRule.In`, `InWith`, `Apart`, `ApartWith`), never evenly; a rule for a thing two tiles long comes before those for things of one. A structure's letter that is not its band's ground must be an object.
  - Their pictures are `tools/mockups/far/*.py`, built in space (`space.py`: whole rounds and limbs looked at with the game's own camera), written out by `export_far.py` into `FarDrawings.g.cs`. **All seven are approved: change nothing he has called good, the horned skull and the colour of the lava least of all.** Nothing lies inside ice.
  - Each has a light (`Daylight.OnSnow`, `OnMarsh`, `OnFire`, `OnRuins`, `OnPalms`), weather or something that lives in its air, all by the clock and the place (`Scene.Snow.cs`, `Scene.SnowWind.cs`, `Scene.Answers.cs`, `Scene.Seafire.cs`, `Scene.Marsh.cs`); small things that happen there are what he likes most (a fire flickering in a house of snow, a penguin that slips).
  - **What may go on without end is kept in squares** (`LivingLook.Vast`, `OpenWater.Square`; lava): `VastWaterTests`.
- **What the far lands give** (decision 0282; `Items.Harvest.cs`, `Harvests.cs`, `Tiles.Harvest.cs`, drawn in `tools/mockups/harvest.py`): every stuff is its land's own, never plain stone or wood, and **what is picked comes back**: a line of `Harvests` (at the end only: tiles' numbers go by it) makes the tile that is left, its growth and its stubble. What somebody loses without being hurt is `CreatureKind.Loses`
  (`Sim/Shedding.cs`); what is cold makes slow (`ShotKind.Chills`, `Mob.ChilledFor`), but not who is `OfTheCold`. `HarvestTests`.
- **What their chests hold and no others** (decision 0283; `Items.FarFinds.cs`, drawn in `tools/mockups/farfinds.py`, `export_farfinds.py`): a thing that lies in one land's chests alone is a line there and its name in that land's hoard (`First`). What it does is a number or a trick, asked where it matters (`Player.Far.cs`, `Trinkets.Far.cs`,
  `Crafting.Takes`); what is seen of it is `Scene.FarFinds.cs`. `FarFindTests` has one for each, `FarFindFilmTests` films them in their lands (`SANDBOX_SCENES=02,06`). What a making takes is `Crafting.Takes(bag, recipe, k)`, never the recipe's own number.
- **What only one kind of creature leaves** (decision 0284; `Content/Rares.cs` says whose each is and how seldom, `Items.Rares.cs`, `Blows.Rares.cs`, `Shots.Rares.cs` what it is; pictures `tools/mockups/rarefinds.py` through `export_rarefinds.py`): a new one is a line in each, in one order, and a test in `RareFindTests`. What is as strong as the far
  lands has `Beyond`. What goes on by itself and has to wait is a field of `TrinketWaits` (saved, hashed); who is seen from how far is `Player.SeenFrom` alone; what is seen of them is `Scene.Rares.cs`. `RareFindFilmTests` films them (`SANDBOX_SCENES=05,18`; `Stands` more health than the creature has, or there is nothing to see but that it falls).
- **Arms** (decision 0285; `Content/Items.Arsenal.cs`, `Shots.Arsenal.cs`, `Recipes.Arsenal.cs`; seen in `Scene.Arsenal.cs`, pictures `tools/mockups/arsenal.py` through `export_arsenal.py`): a new one is a line in each, a case of `AddArsenalShot` (or it flies as a plain arrow) and a line of `ArsenalTests.measure`, which holds what each does in a second to what its stage is meant to do. A bow
  sends the arrow; a gun and a crossbow (`KeepsLoad`) send their own with what the load has of cold, fire, spores or weight laid over it (`Bowshots`): so a new load needs a shot and nothing for any arm. What is shot leaves from what is held (`AsideOf`, `EndOf`). **A table that grows has tests that list all of it** (`CommandTests`, `FirstLoopTests`, `ArmsTests`, `FigureTests`): run the whole
  suite before a push that adds to one. `tests/Support/Showing.cs` is how a film of many things is made: a scene to each, its ground, who comes and what one does.
- **Useful things** (decision 0286; `Items.Aids.cs`, `Trinkets.Aids.cs`, `Scene.Aids.cs`, pictures `tools/mockups/aids.py` through `export_aids.py`). **What is used up is seen in the hand** (`Art/SipArt.cs`, `Scene.Sips.cs`): a new drink or meal has its picture there by itself, in the tones of its own icon; say in `SipArt.Of` only
  whether it is a bottle, a jar or a flask. A new pose of the explorer goes at the end of `poses()` in `explorer.py` and of `FigurePose`, in the same order, and wants the sculptures kept in `build/sculpt/seen` (copy the main checkout's by hard links, `cp -alu`), or the export takes an hour.
- **A base line of 0 means that none was said, and north of the middle of the world every true one is under 0** (`Mover.Depth`): ask `Depth != 0`, never `Depth > 0` nor the larger of it and `Y`.
- **Places that are painted and laid nowhere yet** (`Tiles.Places.cs`, at the end of the table; `ObjectArt.Open.cs`, `OpenDrawings.g.cs` from `tools/mockups/export_open.py`, `TerrainLooks.Places.cs`, `PlainLook.Places.cs`, `WorldRenderer.Nets.cs`, `.Rift.cs`, `.Stars.cs`, `DragonPlan.cs`): a farm, a graveyard, a ring of stones, the bones of a dragon, a red wood, an empty village, a river of stars, a rift, a reed water, a carver's hall, a reef. They wait for the owner's word; each he wants becomes a structure. (`ObjectArt.Places.cs` is another, older file: the camp and the beach.)
- **Lands run together** (decisions 0172 to 0176; `Gen/Meeting.cs`, `Content/Borders.cs`). Which land a tile is of goes by its side of the line, as before, and all that is planned goes by that; what it is made of near the line is told apart: `BiomeAt.Of` its rock, `On` its floor, `Cave` how its caves open, `Strewn` that it lies in the belt at all, `Border` whose own thing it is. So a
  test that asks "is this mossdeep's ground" near a border asks `Of` and `On`. Only loam, ash and basalt lie there (the owner's word). A border's own things are a line of `Borders`; two lands with no line run together all the same.
  - **Basalt** is one lattice over the world, four columns to a tile, for rock, floor and stands alike (`TerrainPainter.Columns.cs`); a tile's state says how green, dusted and hot it is (`Basalt`), and what a player sets down is bare and cold. It is the one rock with a shape of its own: a new land gets tones, not a shape, unless the owner asks.
  - **The two places of the border** are structures grown in rings whose site is `OnBorder`, one or two of each near home in every world: `Structures.Silver.cs`, `Structures.Lagoon.cs`, their tiles `Tiles.Silver.cs`, `Tiles.Lagoon.cs`. Each has a dim sky of its own (`Daylight.OnSilver`, `AtLagoon`). What moves in them is the client's: `Scene.Silver.cs` (a step blows ash up, embers sink from the tree),
    `WorldRenderer.Trail.cs` (grass green for a while where one trod), `Scene.Lagoon.cs` (steam, the beasts that bathe, which are pictures and no creatures), `Scene.Springs.cs`.
  - **A spring is a block** (`spring-wall`): the water that falls down its front is worked out from which tiles are springs (`SpringArt`), so it can be dug out and set down anywhere; no fall is ever painted over several tiles. The owner: "imagine player wants to mine that block".
  - A creature of either place keeps to its grounds (`CreatureKind.Keeps`), so a new ground a critter is to walk on is added there, or it turns back at once. A letter may stand rock on ground open to the sky if it says so.
  - A place that is nothing without its water says so (`RingPool.Always`): pools are drawn until one fits. Without it one lagoon in twenty, and now and then an oasis, lay dry (`BorderPlaceTests.EachIsWholeWhateverItIsGrownFrom`, `NatureTests.NoTwoOasesAreAlikeAndEachHasItsSpring`): measure a new place over some hundred lays, not over three.
  - Light in the game only ever takes away, so what the owner approved in a mock-up's brighter light (the lagoon's water, the falls, the ember tree) is painted as much lighter as it takes: measure the game's own frame against the approved picture.
  - `BorderLookTests` paints both places (`build/shots/borders/`, `whole-*.png` all of one in a picture), `BorderFilmTests` films the walk over the border, `BorderCostTests` holds that they make nothing new in a frame.
- **Rock under grass** (decision 0202; `Tiles.Turf.cs`, `Girdle`, `Gen/Girdles.cs`; the owner: "amazing", "We have to remember those"): earth round a meadow, a glade and the forest path, cobbles round a grove and a dark pond, blocks along a green valley. **The ground under it is open to the sky** (`Girdle.Under`), and that alone lets the day
  reach its front: a place under the sky that is to have it has no rim of grass under the roof. A new green place gets a line of it. A structure's letter `W` is the rock it has round it. Only a ray must be told that a wall may stand on sky ground (`ChunkBaker`). `TurfTests` holds it.
- **Rock in layers** (decisions 0180 to 0185; `Gen/Masses.cs`, `HeldPlots.cs`, `MassHollow.cs`, `Girdles.cs`; `Content/MassShape.cs`, `MassKinds.cs`, `Structures.Masses.cs`; say **layers** to the owner, never shells). `MassTests` holds the numbers and prints them; `--overview` draws the map.
  - **A tile of a mass is wholly the mass's** (`Masses.Apply`, the first pass). `ChunkGen.OpenNear`, the golden rules and the tests of feeling ask `plan.Masses.At` first: a new test that walks the land does too.
  - **What was there first knows of no mass**: landmarks, and a plot's broad place (`Plot.Broad`, `HeldPlots`), planned as if there were none; all else asks `Plot.Ground`. Never ask a mass while one is being laid (`Room`), but through those.
  - **A square of masses is of the land round home or of the land beyond, by its middle** (`Masses.Inner`), and so is its mass; what is asked of home's land never lays one beyond, or it asks where the shore is (`ValeTests.WhatLiesRoundHomeNeverAsksWhereTheShoreIs`).
  - **A hollow is shaped by its layer before anything is laid in it** (`Masses.Shut`, `Room.Lay`). A block left standing in a room is never two by two: its top goes dark in the middle and it looks like a well.
  - The hollows' ground has a state (`Tiles.OfAHollow`): its own faint light (`Glimmer`). What of crystal has which colour is the neighbourhood's (`Masses.HueAt`; tiles come in fours, `Hues`).
  - A hollow is felt from its rock (`Biomes.InRock`), rimstone's not in the band round home (`FeltRule.Unless`).
  - **Polished stone** (`Tiles.IsMarble`, deeprock): what stands there is drawn once more upside down before the walls (`WorldRenderer.Polish.cs`), so whoever draws a scene of their own calls it too. The owner chose it as it is: no stripes of light, no shading, no line between tiles.
  - **Sand and sandstone lie in each other by whole plates** (`GroundLook.Over`, `TerrainPainter.Blown.cs`): the painter asks tiles two away and no farther.
  - The rare rooms that are out: "the other you", "tiny town", and anything one has to do something in (the owner, 28 December). Fallen trunks lie alone.
- **Ore** (decisions 0187 and 0203; `Content/Ores.cs`, `Gen/Veins.cs`, `Gen/Lumps.cs`, `Tiles.Ores.cs`) is rock with ore in it, a kind of tile for each rock and each ore in it: whatever asks what rock a wall is asks `Tiles.RockOf(wall)`, never the tile itself (what lies beside "stone", a creature's place, a rule of a golden world); which ore, `Tiles.OreOf`. A rock may have several (`BiomeRules.OresIn`), and a gem's
  vein has the kind of its neighbourhood. Copper and tin are laid along the grooves of their rock (`TerrainPainter.Ore.cs`); **what lies in the harder rock is carved**, a small sculpture to a block with the rock broken out round it (`tools/mockups/gemrock.py`, `orewall.py`, written out by `export_gems.py`; `TerrainPainter.Carved.cs`): the gems are as he approved them, leave them.
  A lump keeps off the line of every way and has open floor all round it; lumps are looked for by squares of their own, and `Plots.For` asks for the plots those squares read, so that no chunk plans one in its own turn.
  **What a lump looks like is `tools/mockups/orerocks.py`** (decision 0200): a low cluster of a few stones, rock and metal alike boulders as the beach has them, cut by planes and looked at exactly, a flat tone to a side; in the land's own shapes; written out by `export_ores.py ores`. A new ore is a row of tones there and, if it grows another way, a form. **He found the first of them "over the top": low, small, few.**
- **A station may be of use beside another alone** (`TileKind.Beside`, decision 0203): the bellows, beside a furnace; ask `Crafting.StationNear`, never whether the tile is there. The crafting window lists what can be made where one stands (decision 0205, `Interface.ListRecipes`, `Layout.List`): in a test set the station down first, take a recipe's well only when `RecipeListed`, and rows from the layout, never from the table.
- **Rings** (decision 0205; `Content/GemRings.cs`) are lines of one number each; what they give is asked with `Bag.FromRings(gift)`, both together. Their slots are 49 and 50. Health is `MaxHealth` with the hearts a ring lends; more than twelve hearts go in a second row (`Layout.HeartCell`), and all under them moves down (`Layout.HeartsShown`). `Player.Home` is where a compass points.
- **A spring is set in a rock** (decision 0206): its state says which (`Tiles.SpringIn`, `RockOf(wall, state)`), and the painter reads it as that rock. The forest's brook, its springs and stones are lines at the head of `tools/mockups/export_forest.py`.
- **What one walks through stands on the bottom row of its tile** (decision 0191, `ObjectArt.Foot.cs`, worked out from the picture), and **what grows bends by whole rows** (decision 0192): how much in the wind and how much when it is pushed is a line in `ObjectArt.Pliant.cs`, never a second picture. The wind is by the place and the clock (`Rendering/Breeze.cs`); nothing in it may be
  multiplied by the clock and by something that changes, or it leaps after an hour of play. A test that wants plants still makes its renderer with `Wind = 0`.
- **A pick has a stroke of its own** (decision 0193, `Scene.PickAt`): down in four frames, a moment there, and lifted again; to a side it goes round the hand; up and down the screen over the head, in one hand, its narrow side to us (`FigurePose.Chop`, `ToolArt.Chopped`, from `tools/mockups/chop.py`, which makes the pick as the round thing it is).
  **A wall is tall** (decision 0201, his word): of what one holds, all that is past the edge of a block beside them is in the rock and not drawn (`Scene.Player.Room.cs`, `Mover.InRock`); nobody is pushed back by what they dig (decision 0248), their stroke stops where the tip meets the rock (`FigurePose.Dig`, `explorer.py`'s `DIG`), and in a passage a tile broad they have strokes of their own (`FigurePose.Peck`). Never lay an arm or a tool over a wall, and never
  hide all of it. `StrokeTests` holds it for every tool, way and height of the feet. **What is got at is `Sim/Reaching.cs`** (decision 0248): what one points at if a side of it can be seen from one's feet, else the first block on the line to it; whoever works on a block turns to the block, not to the pointer.
- **One faces what one is at until it is done** (decision 0198, `Player.Busy`), whichever way one walks: whoever backs off and shoots looks at what they shoot at. A bow has poses of its own (`FigurePose.Nock`, `Aim`: five of the sixteen ways to a side), its string stretches and its wood hardly gives (`ToolArt.Bows.cs`;
  the same two numbers in `explorer.py`), and its arrow leaves from it (`Scene.FromTheBow`).
- **A sword's stroke is worked out, not drawn** (decision 0244; the owner: "This is fucking great!", so the swords, their size and their arcs stay as they are): `Content/Blows.Swords.cs` has each sword's row (right, left, and seven a third of their own), `Rendering/Scene.Swings*.cs` where the sword is at each moment, `Art/SwingPainter*.cs` its arc, painted afresh for any angle in the look of `SwingLook`. The sword is seen
  only drawn back and at rest; between the two there is its arc alone. It is felt just where the arc is seen (`SwordRowTests`), and **each is hit in the tick in which the blade gets to them**, once a stroke
  (decision 0246; the owner chose this middle way over a blade moved by forces; `BladeTests`). Where a blade is at any moment is `Content/BladeWay.cs` alone, asked by the picture and the rules both: never work it out again in either. As it meets the first it stands still for a moment, in the rules too (`BlowKind.Now`, `Player.StruckMet`).
  - **A sword for the hand is a relief** (`tools/mockups/swordart/hand.py`, written out by `export_swordart.py` into `SwordDrawings.g.cs`; `Art/SwordRelief.cs`): what it is of and which way it faces, place by place, and the explorer's own light falls on it whichever way it points. No rim. In the bag it is another picture (`swordart/bag.py`). `ember` and `tide` have several pictures: they live.
  - **What a sword does beside its strokes** comes with the last of its row: `Feat`, `FeatKinds`, `Sim/Feats` (what goes on by itself), a shot that is `OfABlade` (what flies); seen in `Scene.Feats*.cs`, painted by `Art/RelicPictures*.cs`. **One plain shape that parts, few colours, brightest at once, soon gone** (decision 0245). Stones: `tools/mockups/risingstones.py`, `export_stones.py`, `Art/RisingStones.cs`, in the
    colour of the ground they come out of. **What lies on the ground stays there; what is drawn with somebody goes where they go**: a crack drawn with the stroke followed the player and he saw it at once; a ring round somebody goes with them.
  - Each is found in one place (`RelicPlaceTests`), once (`Shore.First`). `RelicFilmTests` films each in a fight, `SwingTests` paints every sword every way.
  - **So are the five that shoot** (decision 0247; `Items.Shooters.cs`, `Art/ShooterArt.cs`, `tools/mockups/export_shooters.py`): what each does is numbers on its shot's line (`Nails`, `Skips`, `Binds`) or on its own (`FullAfter`). `ShooterFilmTests` (`SANDBOX_SCENES=02,04`).
  - What shines for a moment lies in `TempleView`: `Burning` on the floor after the light, `Soft` over everything, `Points`; `Laid.Moves` for what goes with somebody.
- **The torch** (decision 0186) is `TorchDrawings.g.cs`, from `python3 -W ignore tools/mockups/export_torch.py`: burning in eight pictures, out, in the bag, and the flame alone for the one that is carried.
- **Finds on the shore** (decisions 0168 and 0169). What lies there is a line of `Content/Finds.cs`; what a chest, a cask or a boat holds a line of `Content/Hoards.cs`; where, `Gen/Washed.cs` alone says, by squares of 24 tiles of the shore, one on the sand and one in the shallows (ask `plan.Washed`, never the tiles: `Nearest` finds a cross no
  chunk was made for). `Sim/Shore` is what comes of them: only a letter, a clam that stands open and a chest are used with E or a click (`Shore.Offers`, `Use`); all else is struck to pieces (`Shore.Breaks.cs`), a cross dug at four times. A thing over several tiles is one tile and `find-side`s that say where it is (`Tiles.RootOf`); take it with `Shore.Clears`. A cross's state is how often it was dug at.
  - `Shore.Flings` throws what a hoard holds toward the player and lets it lie a moment; `Deals` gives each treasure once until all are had. What a treasure does is numbers on its item's line (`SwingsFaster`, `Coins`, `Points`, `Jelly`, `MendsInWater`, `SellsFor`: `Bag.Shore`; `Calls`: once a press, `Shore.Calls`; `Loads`: a bullet a shot).
  - A sunk thing (`TileKind.Sunk`: the clams) does not stand: its picture is its `Ground`, half see-through, laid over the painted sea, and waves pass over it. A clam is open by the world's clock (`Finds.Openness`): client and simulation ask the same. A cross lies flat: one walks over it, and only its flag stands.
  - Their pictures: `tools/mockups/finds.py` and `treasure.py` through `export_finds.py`; the gulls `export_gulls.py`. **The pirate's gun, the bottle, the anchor and both clams are as the owner chose them after several rounds: leave them.** `ShoreFilmTests` films all of it (`SANDBOX_SCENES=03,07`).
  - The explorer's file (`FigureParts`) has two bytes to a colour: low bytes, nearness, high bytes, a field each.
- **What lies over several tiles is one thing** (decisions 0207 and 0209; `TileKind.Wide`, `Deep`, `Tiles.IsBroad`): each tile's state says which part it is in its low three bits (`Tiles.PartOf`, `PartState`), and what is the thing's own over them (`OwnOf`, 0 to 31). It is set down and taken up whole; only its front row is drawn, cut where the tiles meet, each piece lit by its own tile.
  A kind whose picture goes by its state is named in `ObjectArt.ByState`, or it shows one piece by its place.
  - **A home** (`Content/HomeChests.cs`, `Beds.cs`, `Logos.cs`; `Sim/Rest`, `Sim/Packs`, `Sim/Chests/Chests.Nearby.cs`; drawn in `tools/mockups/chests.py`, `logos.py`, `beds.py`, written out by `export_home.py`). His words on how they look: darker than the floor, clear light and shade, each blanket with light along its left edge and shade on its right, every bed as long and as wide as the patchwork one,
    a blanket raised over whoever sleeps. A logo is chosen, never told from what a chest holds. A new blanket is a `dress` for `cover`; a pattern of single pixels is `woven` or `sewn`, which bend with the cloth.
  - Hours slept away at home are `Rest.Slept`, at the tavern `TavernState.Slept`; ask `Tavern.Hours`, never either. Whoever falls wakes by `Player.Step`: the tavern's bed, their own, or where they began.
- **The sites** (decision 0213 on; `Content/Structures.Sites.cs`, `Structures.Sites.Halls.cs`, `Structures.Sites.Folk.cs`, `Structures.Mine.cs`; `Sim/Sites`, and a system of its own for each that needs one: `Riding`, `Hermit`, `Camps`, `Gulps`, `Drowned`, `OldShells`). The owner, 30 December: "see what works, what is nice, and what can be improved - functionally, mechanically, interestingly".
  - **A place is worth finding because of what lives, grows and drops there, so that it is worth coming back to** (decision 0254; the owner, 31 December: "games like terraria have limited "one-off" world structures. Eg you go here - do one thing, then it's basically useless ... I don't want that"). The house of yesterday and the five fires went for that; no new place has a thing to do once as its reason.
  - **A place without a trick is as good as one with** (decision 0237): he took out more tricks than he kept. It must be worth finding for its look and its light. No bouncy caps, no stones that sink, no falling roof, no thing to throw into a spring.
  - One of each stands near home in every world (`SiteTests.OneOfEachStandsNearHomeInEveryWorld`): a new one is a line with `Small = true` and `InBothLands(1, …)` or one `Sites`, a picture in `MapArt.Sites.cs`, a word of the hermit's (`HermitLines`), a scene in `SiteFilmTests` or `SiteFolkFilmTests` (`SANDBOX_SCENES=05,20`) and a look in `SiteLookTests` (`SANDBOX_SITES=bees`).
  - **What is used is a tile with `Handy`**, offered by `Sites.Offers` and used in `Sites.Use`; anything else through `Sim/Wild`. A new system of the session is named in `GameSession` (made, stepped, hashed), `SavedWorld`, `SavedGame`, `WorldJson` and its own `…Json`, and attached and drawn by the scene (`Scene.Temple.cs`, `Scene.Sites.cs`). What is under way in a site that has no system goes into `SitesKept`, `SitesJson` and `Sites.Mixed`.
  - **Their pictures** are scripts with a list `WRITTEN`, named in `tools/mockups/export_props.py` (`FROM`), written into `PropDrawings.g.cs`; `ObjectArt.Props.cs` says which tile is which. What moves is drawn by its `Scene.….cs` over a tile that is `Unseen`.
  - Whoever draws with a `WorldRenderer` of their own hands it the scene's `Drowned` (the water that sinks) and `Watched` (whom fire poppies look after), as `Playing.DrawWorld` does.
  - The player in the air or carried: `Player.Toss.cs`, `Player.Hook.cs`, `CarriedUp`, `Washed`. Nothing harms somebody who is `Airborne`: harm first, then throw.
  - **Camps** (decisions 0216 and 0258; `Sim/Camps`, `Content/CampPlan*.cs`, `CampSetting.cs`): a clearing is nobody's own; who sits in it, ravens or goblins, is its state, and what stands there is laid when they come. A clearing's rows never change once a world has it. On the strand they lie where `Gen/Landings.cs` says, from the map alone. `/go raven-camp`, `/go goblin-camp`, `/go shore-camp`.
  - `Riding` goes through boards and flies over holes on any rails (`Ride.Flies`).
  - **A place needs a light of its own, or nobody sees what was built**: look at it whole and in the game's light (`SiteFilmTests`) before anything else; candles at the bell, torches in the mother lode and water that gives light (`ChunkBaker.WaterLights`) each did more for a place than a better picture had.
  - Two lines that strew the same letter each keep their own `Apart`: name the letter in the second's `Off`, or two lie side by side (`PlaceTests.WhatIsStrewnKeepsItsRule`).
- **Useful things out of chests** (decision 0236): what one does is data, on its shot's line (`ShotKind`: `Slows`, `Chains`, `Fuse`, `Blasts`, `Burns`, `Sets`, `Litters`), its `Trick` or its `Draught` (`Content/Draughts.cs`, `Player.Draughts.cs`); only what lasts is a case in `Sim/Kit` (saved and hashed). **Water stops feet apart from a hole**: ask `Layers.Water` for the one, `Layers.Edge` for the other,
  and `World.IsOpen` for whether somebody may stand there; a floor that `Bears` carries one over water. A small hall is paved with `hall-paving`, never `old-paving`, or it is felt as the temple. Whoever is put somewhere (`Player.StandAt`) is no longer in the air nor pulled. A test that uses a thing lets the press go for a tick before the next.
- **No floor behind rock two tiles deep lights the edge over its front** (`LightField.Points.cs`, `far`; `LightTests.TheEdgeOverAFrontNobodySeesIsDarkToo`): it would give away the room before it.
- **A chest is a tile that `Stores`** (decisions 0169 and 0242, `Sim/Chests`; the owner: "dont have chests just drop items": every chest, coffer and casket of every place opens its window, none throws its things out): thirty slots, the bag's own numbered on (`Bag.Chest.cs`, from 60), reached while its lid is up (`Chests.Shown`), so whatever works on the bag's slots works on them and the preview shows it. What is in one is kept by its tile, not in the chunk, saved (`ChestsJson`) and hashed; whatever takes a chest away, what is in it falls out.
  One nobody has opened has `Tiles.Sealed` in its state, and its kind's `Hoard` is drawn as its lid first goes up. Its window: `Layout.Chest.cs`, `ChestView.cs`, `Interface.Chest.cs`. **The camera stays where it is for it** (the owner's word): the chest at the head of the screen, the bag at its foot, the player and the chest between.
- **Grottos** (decision 0169, `Gen/Grottos.cs`) are looked for ahead of the player a little a tick (`GrottoLook`, `Generation.LookForGrottos`), since to find a place for one costs up to 40 ms; a chunk that asks first finds the same one at once. A tile asks its own square and no more (`Grottos.At`).
- **The temple is one stamp written in three maps** (decision 0120, `Content/TemplePlan.cs`: `Rows` its ground and walls, `Things`
  what stands, `Moss` a digit a tile; `StructureKind`), neither turned nor mirrored. A letter may carry a `State` (which picture of a kind a tile
  is). **There are three in every world** (`StructureSite.InWorld`, `Gen/Landmarks.cs`): their plots are chosen once from the seed, when the
  first plot is planned, and a plot that has one lays it before anything else; `plan.Landmarks.Everywhere()` lists them. Ground that is
  one picture over several tiles (`TileKind.Across`, `Down`: the star, the basin) has its part as its state; an object with
  `Unseen` is a part of a thing drawn from another tile. Which slab lies where on the temple's floor is the tile's place alone (`TerrainPainter.Slabs.cs`).
  Its pictures (`TempleDrawings.g.cs`, `SlabDesigns.g.cs`) are written by `tools/mockups/export_temple.py` from the mock-up; change them there. The grass on the
  waking stone is the game's own grass tile (`waking_stone.lawn`), never one drawn for it. A test
  that wants the temple alone calls `TempleTests.Alone()`; in the game, `/go temple`.
- **Moss draws back from fire** (decision 0121): `moss-carpet` is a layer over a floor, as boards are, whose state is how far it has grown and how far it would
  (`Content/Moss.cs`: ask `Moss.Now`, `Moss.Kept`). `Sim/Overgrowth.cs` moves it every 6 ticks round the player. Only `TileKind.Fire` drives it back (a torch, a fire lamp), never light.
  A `moss-thicket` blocks the way until fire is near, and never closes on a body. It is drawn apart from the baked ground (`Rendering/MossCover.cs`), since it moves:
  whatever puts pictures of the ground together (the overview, the lab) has to draw it too.
- **The waking stone is a system, not a creature** (decision 0122, `Sim/Waking/`): `Waking.State` is there only while it is awake or stirring; asleep or freed it is tiles (`waking-stone`,
  `freed-stone`). It is saved (`waking` in `world.json`) and hashed: a new field of `WakingState` goes into `WakingJson` and `Waking.Mixed`. What is seen and heard of it goes through
  `Waking.Told`; the light it drinks is `TempleView`'s. Nothing comes of itself while it is awake (`Spawning`). A tile it puts down for a moment (`floor-block`, `spent-torch`) is taken up again however
  the fight ends. `tests/Support/TempleFighter.cs` plays the fight by what can be seen, for the tests and the film (`TempleFilmTests`: `build/shots/temple/`); told how late it notices a sign, it measures how
  hard the fight is: measure a change to it so, against a careless one, since longer is not harder (decision 0123). `Waking.Pieces` has a face of `StoneFace` for each. While it is awake its song plays
  (`Playing.FollowSong`), whatever place is felt.
- **Water that moves** (decision 0128, `Rendering/Water/OpenWater.cs`): any ground whose `WaterLook` has a `Living`, one `OpenWater` to a connected body near the player, the client's alone. Its shore is the painter's own by the tiles, never a line of its
  own (the owner: "the game always can track and tell... WATER TILE, SAND TILE"); `LivelyPlacesTests` asks it of every tile. A sea has `Surf`, a brook `Flows` and `Banks`. A `landing` and a `stepping-stone` are grounds that stand in water: ask
  `TerrainPainter.WaterUnder(ground)` when what matters is where water is. `WaterFilmTests` walks the oasis, the pond, the beach and the forest (`build/shots/waters/`).
- **The low plants** (decisions 0127, 0132 and 0133: each a tile wide, and `ALowPlantKeepsToItsOwnTile` holds it) are `ObjectArt.Plants.g.cs`, drawn by `tools/mockups/greenery.py` and exported by `export_plants.py`: seen as the trees are, standing on one foot, each leaf's edge a step deeper than itself (no dark rim: the owner's choice), no tone of the grass's; the camp, the beach and the forest path are `export_places.py`, `export_beach.py` and `export_forest.py`. The last two write their maps too (`BeachPlan.cs`,
  `ForestPlan.cs`): change them there. No leaf is near black, and reeds never stand one right behind another.
  **So are mushrooms, glowcaps, the headed grasses, leaf clumps, the pale lily, moss, roots, flower stems and every stub** (decision 0134; `oldleaf.py`, `fungi.py`): one table each in `ObjectArt.Plants.cs`, whose colours in `Shines` are the glow. A kind of them that is `Flat` is
  walked over as before, but its picture stands (`ObjectArt.Stands`): only loose stones, chips, lily pads, sherds and the whale's bones are still in the ground's picture.
- **The wonders of milestone 20** (decisions 0124 to 0126) are systems as the waking stone is: `Sim/Starwell`, `Sim/Keepers`. What is done for good is tiles; what is under way is saved and hashed. Their plans are
  written by scripts (`tools/mockups/export_house.py`); change them there. **Deep water** (`Art/DeepWater.cs`) draws no ring: press the water and let it run; what is seen is only the glints of its slopes. A wand is a line in
  `Shots` that `Leaps`, and one in `Items`. In Python and in C#, a random `Between(0, 1)` of whole numbers gives 0 or 1 alone: write `0.0, 1.0`.
- **A film to send is made on purpose**: `SANDBOX_FILM=1 tools/check.sh TempleFilmTests` saves a frame each thirtieth of a second and the sound (`tests/Support/Film.cs`; in the suite it is four a second and silent), then
  `tools/film.sh build/shots/temple/film fight.mp4` (it needs ffmpeg). A long story is filmed in scenes (`Film.Scene`, `Cut`), a folder each, which `tools/film.sh` lets dissolve into each other; `SANDBOX_SCENES=04,12` makes those alone.
- **A place is felt from its counted tiles** (decision 0060). The census (`Sim/Census.cs`) counts every tile of
  every layer of each chunk in the world and lists its lights, through `ChunkAdded`, `ChunkRemoved` and
  `TileChanged`; it is made first in the session, counts a hand-made world's chunks as it is made, and is never
  saved: kept equals counted afresh (`CensusTests`). A biome's felt line (`BiomeKind.Felt`) weighs tiles over the
  3 × 3 chunks round a place, or its own chunk for a band (`FeltOver.Own`, ranked first); `Felt.At` gives the highest
  rank, then the strongest, then the first in the table, else the map (else −1 with no plan). It reads which chunks
  are in the world, so it is asked of the session's census, never worked out from the map. **A natural place is felt
  from its own ground** (decision 0073): a biome of places has no zone (`Zone = ""`, `BiomeRule.OfPlaces`), so no map
  holds it and `/go`, `/find`, the map's names and the lab leave it out (its name is a structure's); its felt line is
  gated by the ground underfoot (`FeltRule.Underfoot`) and counts the tiles within `Reach` (8) of the tile
  (`FeltOver.Near`), read from the world only where a gate passed, ranked 4 and 5 over the map's. The spawn director
  asks without them (`Felt.Strongest(…, gated: false)`). `FeltTests` probes 30 seeds: no tile of a place is felt as
  another, nor any off them as one; it prints each line's least score beside its `AtLeast`. Whether a tile is lit
  is a yes or no from the same census (`Census.Lit`, decision 0061: within `LightKind.LitShare` of a light's reach,
  with a clear line, or on ground open to the sky, decision 0072), never the client's
  `LightField`. A world made by hand is
  played by the tables `Play` is given (`GameSession.Tables`, `Rules`), else the game's.
- **Birds are the client's** (decision 0101, `Game.Client/Life`): a `Flock` in `Playing`, moved each frame by the game's
  clock (`Session.Clock` and the part of a tick between), from a `Mulberry32` of its own, perched on the crowns of
  broadleaves and birches under the sky within 20 tiles (perches found from the picture's top), six at most. They decide
  nothing, so they are not saved, hashed nor in the simulation. A bird is a `Mover`: `Depth` sets its base line (just in
  front of its tree, or over all that stands in flight), `Cast` a shadow picture of its own off by its height. Their 27
  frames a kind are `BirdArt.g.cs`, from `python3 -I tools/mockups/export_birds.py` (the owner's film rounds). The shore's gulls and crabs (decision 0168, `Life/Gulls.cs`, `Crabs.cs`) are the same way; a gull on the wing is a point that turns only so sharply. Tables split
  over two files of a class are made in no set order: `BirdArt` makes its pictures lazily. In a test walk with
  `Hands.Follow(way)` at its own pace; a faster one fails and goes nowhere. **Leaves fall from the birds' trees** (decision 0102,
  `Life/Leaves`): from a green pixel of a crown (`Roost.Leaves`), once in `Leaves.OneEvery` (50) s a tree, and shaken loose by a
  bird leaving its perch (`Flock.TookOff`, cleared each frame), more in fright; they are the client's too.
- **A critter** (decision 0074, `CreatureKind.Critter`: the motewing, the mudhop and the meadow's eight animals, decisions 0083 and 0099: the
  turkey is the owner's licensed sheet, `tools/mockups/export_turkey.py` into `CreatureArt.Turkey.g.cs`) is on `Side.Critter`, which is
  hostile to none and none to it, so nothing strikes it and it strikes nothing; it is only ever `Idle`, never looks,
  and turns back where the ground ahead is none it keeps to (`Creatures.KeepsTo`). One that flies crosses water and
  fences (`Body.Crosses`). It is saved and hashed as any creature, by its kind's name. A creature may have frames and a
  height by the clock (`CreatureArt.Frames`, `FrameAt`, `Lift`: the motewing's wings beat as it hovers, a mudhop hops
  while it moves), asked by `Scene`; and a call (`CreatureKind.Call`), which the soundscape hears from each one within
  hearing once a wait of its own, from its id alone (`Soundscape.Calls.cs`).
- **Creatures come from rules** (decision 0062): a line of `Content/Spawns.cs` each, resolved once
  (`SpawnRules`, refusing with a sentence). The director (`Sim/Spawning.cs`, last in the tick) beats every 20 ticks
  and tries up to three places drawn from the session's `Random` in a band **30 to 44 tiles from the player**
  (`Spawning.Near`, `Far`; the most of across and down), never the window's; the first line in table order whose
  conditions hold (felt biome, ground, wall beside, `Census.Lit`, distance from the centre, wait, structure, cap,
  crowd) and whose roll passes brings its creature, `Roaming` (saved and hashed). Caps count every roaming creature of
  the kind in the world; there are two purses (decision 0074), `Most` (10) for every roaming creature but critters and
  `MostCritters` (16) for critters, and a line's crowd counts only its own sort; a line of a place keeps at most its
  `PlaceMost` of its kind on its grounds within its `PlaceReach` of the place (the breadth its structure may be laid,
  `StructureRules.Across`, so the whole place counts wherever the try falls), so no place takes the whole purse. A line of a place names its grounds,
  and if a beat's tries brought nothing, one more is aimed at them (`Spawning.Aimed.cs`: a chunk of the band's square
  whose census counts them, then a tile of it), counted by `Spawning.Aimed`. A beat that no line could pass (wait,
  cap, purse, no chunk within `Far` felt as its biome, or for a line of a place none counting its grounds) draws
  nothing, so the first area's two minutes of calm move no one's chance. A
  world made by hand is quiet (`Play.Spawning()` turns it on); a script a creature would disturb sets
  `Spawning.Quiet`, and its assertions are never loosened for a spawn. **No window shows the world as far as the
  band:** `Camera.ScaleFor` never goes under `Camera.Floor` (28 tiles each way from the middle, `Spawning.Shown`), and
  past 28 tiles from where the player is drawn the world is dark (`WorldRenderer.ShownAround`, set by
  `Playing.DrawWorld`, which the window and `WindowShots` go through; a film that draws the renderer itself is drawn
  whole). The name of a felt biome come into shows at the top after a second there (`Ui/PlaceName.cs`, in
  `Layout.Covers` and `Layout.Parts`); a world begun is not named. Its song (`BiomeKind.Song`, "" for the cave's)
  plays as the name settles (`PlaceName.Biome`, `Music.For`); a song a biome names must be in `Music.Songs`. Daylight's
  (`Music.Daylight.cs`, F major at the cave's pulse) is the meadow's, the grove's and the skywell's; both change within about 9
  tiles of the rim of the sky, 9.5 leaving by a door, whose sill is grass (`PlaceNameTests`).
- **A structure is a line in a table** (decision 0052, `Content/Structures.cs`): its form (a stamp written as text; rooms
  grown over a grid of slots by `GrownRule`, the warren; pieces joined at their doors, `StructurePiece`, the
  barrow; or a natural place grown in rings, `RingedRule`, decision 0070: lobes in a row, bands from the outline in by a
  round depth (a chamfer, two tiles of a band meeting only at a corner joined, a one-tile spur of an inner band given
  up to the band outside), things strewn by rules of nature (decision 0080, `RingStrewn`, `Gen/Forms/Strewing.cs`: in
  stands and patches, near some things and clear of others, so deep in a band, as a stamp laid whole, at the water or
  off its shore; **the place draws one number, its nature, and each line strews from a generator of its own**, so
  tuning a line draws nothing from another line's chance or another place's (a later line that reads the place as it
  stands, by `Near`, `Off` or what is free, still follows what an earlier one put there); nearness is read as the place stands when a line begins, so the
  order of the lines is the order things grow in; a line that strews what blocks has a `Most`; a group that does not reach its `GroupLeast` is taken
  back whole; the meadow's and the glade's trees are its first lines by rule, `NatureTests`), its floor its outermost
  band feet stand on, `StructureRules.Across` its true bound, no island inside water), its letters
  and where it stands, by string, resolved once (`StructureRules`, refusing with a sentence). When placed, its form
  gives a rectangle of letters from the structure's own generator, resolved in the biome there into a `Laid`; the
  `Lay` pass stamps every placed structure into each chunk it touches, after the plan's torches and before the start
  room, which is laid last. Nothing lies loose inside a structure but on its `?`. Where structures stand is decided
  from the seed alone before any chunk asks (decision 0053: the first area's by the plan, by cost, `Plan.Sites.cs`,
  their doors joined by `Joining`), and the plan's lists (`Plan.Placed`) say what was placed, never what is there
  now. A `C` is a place for a creature, a guardian; the creature it holds is the
  biome's native one (`BiomeKind.Native`, resolved as `BiomeRule.Native`), resolved in `BiomeRules` and nowhere else, put there by `Life.In` when its
  chunk is first made, after the plan's creatures (a guardian: it never roams). `/go` and `/find` take a
  structure's name too (`Commands.Structures.cs`): the nearest of its kind that generation placed, within five plots;
  `/find` says when its tiles are not as it laid them.
- **Past the first area the world is planned in plots** (decision 0053, `Plots`, `Plot`): squares of 64 tiles, each
  from the seed and its place alone: doors on its edges that both neighbours agree on, its biome's hollows, passages
  joining them, bends inside it, and the structures that stand in its biome by plots (`StructureSite.OneIn`: a shrine
  in one plot of mossdeep in six, a warren in one of cinderways in three, a barrow in one of mossdeep in four; natural
  places: a pond in one of mossdeep in three, a meadow in four, a grove in five, a skywell in one of cinderways in four;
  counts by kind in `PlaceTests.EveryPlaceStandsWhereItsRulesSay`), each inside it by `Plots.Reach`; nothing reaches more than `Plots.Reach` (4) past
  its edge, so a chunk asks at most four. `Plan.PlacedIn` lists what was placed in a rectangle, the plan's and the
  plots'. The plan keeps them as a cache (`Plan.Plots`) that is never saved, never iterated and never decides anything:
  `Generation` plans a few a tick ahead of the chunks that need them, and a chunk is made in its turn whatever is
  planned (no chunk of the walk plans one in its own turn: `Generation.PlannedInTurn`). A test forgets them every tick
  (`Plan.ForgetPlots`) and plays the same game. The Ways pass opens what they plan, never in a band. The golden rules
  check laid tiles against their letters.
- **Every structure and gate is reached by walking and digging what a stone pick breaks** (decision 0053, the
  owner's rule): a structure may stand behind rock, never behind rimstone (but a gate's seal) or deeprock; the hollows in a mass are the one exception, and are found by digging. Before each
  door is a clearing and round each structure bays that touch it in a few places, never opening a pocket it walls in
  (`Gen/Clearing.cs`: the plan's `Clearings`, a plot's, and `Laid.Hugs`; the numbers by feel in
  `docs/work/m13-structures/owner.md`); a structure fits only where its
  doors' clearings are ground that opens. `ReachTests` makes 200 worlds round home, four of them whole islands out past their shores (more if `REACH_SEEDS` asks), a few at a time side by side and
  searches them (`tests/Support/Reach.cs`, the one flood fill the tests share, digging at a cost, never onto water nor
  through a thing that leaves a thing that blocks): nothing past the band with the seals whole, everything with them
  broken, every door's clearing open, every tile of a natural place feet stand on walked to from its door. A structure may name a floor of
  its own (`StructureKind.Floor`: the gate and the barrow are stone) for its ground letters.
- **What a player builds with** (decisions 0109 to 0112; drawn in `tools/mockups/look_fences2.py` and `look_house.py`, whose
  parts and faces are exported by `python3 -I tools/mockups/export_build.py` into `ObjectArt.Fences.g.cs` and
  `BuiltTextures.g.cs`, never edited by hand). `BuildKitShots` builds a farmstead and a keep, and plays a house up click by click in
  the window (`build/shots/build/`); `BuildKitTests` holds the rules. None of it but the ranch
  fence has a letter in a text map: a test sets it with `World.SetTile`.
  - **A floor is a tile of `TileLayer.Floor`**, over the ground, which stays: `IsSky`, footing and the feel of a place are the
    ground's still. An empty floor layer adds nothing to a chunk's hash or record. A blow finds a wall, then what stands,
    then a floor, and a hold takes floors only if it began on one (`Player.HeldFloor`, saved and hashed). Nothing spawns on one.
  - **A fence (`TileKind.Joins`) has its picture by its neighbours**: `FenceShape`, a number of 256 worked out by the baker
    (`StandingTile.Shape`), reading two tiles out; it joins any fence and any wall. `ObjectArt.PictureAt` does not know it: ask
    `WorldRenderer.ObjectFrame` with the standing tile. Its shadow is in the ground's picture (`TerrainPainter.Fences.cs`), a run's at
    once, never a `Cast`.
  - **A built wall (`TileKind.Built`) is a block like any other but is not rock**: ask `TerrainPainter.RockLook` for the rock
    round a place, never the look of any wall. It has no `Under`, no rubble, and its top is lit whole
    (`LightField.LightBuilt`), never black. A timbered wall's top is whole beams half a tile broad (decision 0119: `BeamAcross`, `BeamDown`): one where it
    runs across, two where it runs down, no grain, the front's own oak (darker tones were tried and taken back). Its top is 8 across and 16 down, the owner's choice after seeing it even. **What is built is as high as the game's own blocks**: a tile high is a face of
    16 pixels under 8 of top, a fence 12 to 13; `look_fences2.py`'s `angle.png` sets a new one beside them.
  - **A door is two kinds of tile, shut and open** (decision 0117: `TileKind.Opens`, `Shuts`; `Tiles.IsShut`, `OpenOf`, `ShutOf`, `IsDoor`), and
    `Game.Sim`'s `Doors` turns one into the other before the player moves: which are open is found from the tiles and never saved. What asks
    whether light passes a tile asks for a wall *and* `Tiles.IsShut` (`LightStamp`, `LightField`). Its picture is by what is round it (`DoorShape`:
    from the front, end on, half of a double door), from `tools/mockups/look_doors.py` by `export_doors.py`; its paper or glass glows
    only while the room behind is the lighter (`Picture.Through`). `DoorFilmTests` films them (`build/shots/doors/film/`).
  - Each tree gives its own wood (`wood`, `palm-wood`, `cherry-wood`, `pine-wood`), and `TakingTests` lists them.
- **Key places are lines in a table** (decision 0054, `KeyPlace`, `WorldTables.Keys`): the gates, placed by the plan
  first (`Plan.Keys.cs`) at bearings the seed draws, turned to face out, their outer door in the band; their way out
  (`Key.Way`) is the one way the Ways pass opens through a band, and the plot it ends in joins its end. A gate's seal
  of rimstone is the one `%` across its way (the owner may have it open now: one letter).
- **Still water is ground that is an edge** (decision 0071, `TileKind.Edge`, `Tiles.IsEdge`): feet stop at it as at a
  pit's lip, a shot flies over it, nothing is built on it, and `/go` never lands in it. Whatever asks "is this a pit"
  asks `Tiles.NoFooting(ground)`, never `ground == Tiles.None` alone. The liquid layer stays empty, for liquids that flow.
  A ground whose look holds a `WaterLook` is painted by how far it lies from its bank, two tiles out at most
  (`TerrainPainter.Water.cs`).
- **A gear slot is a slot of the bag** (decision 0034): slots 40 to 50 (`Bag.FirstGear`: head, body, legs, four accessories, two artifacts, of which there are none yet, two rings), each taking only what
  is worn there (`ItemKind.Wear`); `Bag.SlotOf` looks in the forty only. After them six small ones for what is shot (51 to 56) and three for coins (57 to 59), `Bag.Purse.cs` (decision 0250): what is picked up goes there by itself, and is worth the same anywhere. **Every amount of money is in coppers** (`Money`: ten to a silver, a hundred to a gold); ask `Bag.Coins`, pay by `Bag.Pay`. A bow `Loads` arrows and what flies is the arrow's (`Bowshots`). **Enchantments will be laid on the item itself**, never in a slot (the owner's word). Worn armour is the player's from the
  next tick (`Player.Step` sets it after the orders). Skills are experience given by `Player.Train`; Glow's name
  and numbers are in `GlowStore` alone (the owner may rename it).
- **No window but the pause menu and the map covers the player** (decisions 0027 and 0155; the world stands still behind both:
  ask `Interface.Still`, not `Paused`). **The camera is on the player, every frame, to the pixel** (`Camera.Follow`, decision 0248: a camera that lagged moved what the pointer lay on), and opening the bag or a chest does not move it; a window for talk or trade that cannot keep off the middle still puts them
  where they are seen (`Layout.Covers`, `Camera.SnapLead`): a new window is named there. `CoverTests` checks every frame.
- **The map is the player's, always** (decision 0155): `Sim/Chart` sees what a window shows from where they stand, a tile kept for
  each tile; it decides nothing, so it is not hashed, and its tiles are in `map.bin`, which may be lost with no harm to the world. A new
  kind of place wants a picture in `Art/MapArt`; grounds, walls and trees get theirs from the game's own tones (`MapInks`).
- **Lines of errands** (decision 0156): the words are `Content/ErrandLines.<Who>.cs`, what is under way `Sim/Errands` (saved and hashed), what the world does for them beside it. A leaf has four lines of some 25 letters, titles are short:
  `ErrandTests.AllThatIsSaidFitsItsWindow` says so. A deed is told with `s.Errands.Did("…")`; a line is played through whole in a test with `LinePlay` (`tests/Support`), and filmed in `ErrandFilmTests` (`SANDBOX_FILM=1`, `SANDBOX_SCENES=02,03`).
  - What lies out there for an errand is a `Lead` (decision 0158): `Thing` and how it `Lies`; the tile is chosen once the world there is made (`Errands.Lies.cs`, `Spots`), and it lies there again if it was lost. What is to be used in the open world is offered in `Sim/Wild`.
  - A recipe somebody teaches has `RecipeKind.Learnt`. What was only lent (`TakesBack`) is lent again by asking about it.
- **Fishing** (decisions 0157 and 0159) is `Sim/Angling`, its table `Content/Fishes.cs`: forty kinds in five grades; what a fish may bite in is water, hour and place on its line. **A fish is one skin** (`tools/mockups/oneskin.py`): a body as one field, never parts put
  together, and none but the pond dragon has a mouth (the owner's words). `export_fish.py` writes them. Fish live in bowls (`Sim/Bowls`); there is no fish tank.
- **The eight flowers** (decision 0158) are `Sim/Herbal`: where each settles, what it does and how it is won; pictures `greenbook.py` and `herbals.py` through `export_herbals.py`; `Scene.Flowers.cs` shows them.
- **A press goes on only with what it began with**: once the last of a stack is used up, the rest of that press does nothing (`PlayerState.HeldSpent`), or a thing just set down would be dug up again by the same click.
- **Walking makes nothing new either** (`PlaceCostTests.AFrameInAMeadowIsBoundedAndKeepsWhatItPaints`): what the world's
  drawing makes as the view moves is kept by its size (`WorldRenderer`'s light pictures), and a walk down a meadow seen
  makes no byte.
- **Nothing is made in the frame that first wants it** (decision 0252, `Program/Rehearsal.cs`; the owner: "Moving from one area to another ... sometimes cause a like 1 frame drop?"): as the game starts, a quiet thread works out the patterns and tables that painting needs (`WorkOut`) and has every method compiled. A new sheet, table or set of pictures that is made when first
  asked for is `Lazy` or has a `MakeReady`, and gets a line in `WorkOut`.
- **A great foe has a bar at the head of the window** (decision 0253; `Ui/BossBars.cs`, `BossView.cs`, `Art/BossArt.cs`): `Boss = true` on a creature's line, a face, a line in `BossBars.Read`; a fight with a system of its own is a method there. Notices and names of places stand under them (`Layout.BossesShown`).
- **What a creature leaves now and then that is worth coming for** is `Treasure` on its line, one in `TreasureOneIn` (`Sim/Spoils.cs`, decision 0254), for certain once it has been in vain twice as often; a relic once in a world.
- **What is off the screen is asked in the world's own pixels** (`Scene.OffScreen`), in the grove and the tavern in the place's (`PlaceOffScreen`). Asked the wrong way round nothing is seen past the middle of the world, and nothing says so (`FarFromHomeTests`): look at anything new far from home too.
- **The player gives no light** (decision 0248): the dark is dark without a torch set down, but they themselves are never drawn darker than `WorldRenderer.LeastOfPlayer`. A torch in the hand that lights is ready and stays off until the owner says so.
- **What flies is turned by its true angle as it is drawn** (`Mover.Turn`, `Scene.Tilt`, decision 0249); what is held keeps to its sixteen ways.
- **A frame of the interface makes nothing new.** Test a flag with `&`, never `Enum.HasFlag` (it boxes until the
  JIT optimises the method); keep what is drawn each frame (`Figures`, `Lettering.Wrap`); a line of text is laid
  out into a struct (`IGlyphSink`); a lambda that captures a parameter is made as its method begins, even on a
  path that never runs it, so a method run each frame has none. The window's reading of the hardware fills two
  kept frames in turn (`InputState.Read`). `InterfaceCostTests` fails 240 frames, or readings, that allocate a
  byte in all.
- **The console draws no chance, and notes are never read back.** A command that needed chance would make two
  runs differ; a note is for the interface alone. `/go` (decision 0048) refuses bands, asks the keeper whether
  the world there can be read before it makes anything (`IChunkKeeper.WaitsFor`, a question that changes
  nothing), makes the world round the place with `Generation.EnsureAround`, and lands on the nearest tile the
  world has open now; the ground it asks generation for has room to walk (`ChunkGen.OpenNear(…, Commands.GoRoom)`,
  400 tiles), never a pocket of rock and pits; the camera is put on the player at once after any jump past 16
  tiles (`Camera.JumpsPast`). The nearest tile to a place is always `Engine.Nearest`'s, one rule; `/find` of a
  biome (`BiomeMap.NearestOf`) looks a few tiles apart far out, so it is nearest to within that gap, and reads only
  the map.
- **`Playing` is the game without its window** (`Game.Client/Program`): `App` and the tests both run it. A test
  that plays with keys is `new Hands(NewGame.Start(seed))` (`tests/Support/Hands.cs`); it never writes an intent.
- **The simulation reads intents, never a key.** A test of the simulation is `new Play(map)` and steps by
  intents (`tests/Support/Play.cs`). To drive `Controls` alone in a test, feed `InputState` frames of plain data.
- **A wait in the simulation is over when less than half a tick of it is left**, so that 0.35 s is 21 ticks
  and never 22 by the last bit of a sum (`Player.Step`). `Ticker` does the like for frames.
- **Sound is in three layers** (decision 0042). The simulation says `s.Sounds.At(name, x, y, loudness)`, which only
  raises an event and draws nothing; the name comes from a content table (`TileSounds`, `BodySounds`, a blow's
  or a shot's `Sound`, `Cues`), never from quotes in code, and the interface's from `UiSounds` through
  `Interface.Cue`. A new name goes into `SoundNames.All` (or `UiSounds.Names`) and its recipe into
  `SoundLibrary`; `SoundTests` reads both ways and fails on either side alone. `Soundscape` (client, its own
  `Mulberry32`) hears it; a test of the game's sound gives `Hands` a soundscape over an offline `Mixer`. **What a
  place gives of itself is the client's** (decision 0075): the lines of `Content/Ambience.cs` (wind over grass under
  the sky, birds, rustling, lapping) are played by `Soundscape.Frame` from a scan of the tiles within hearing twice a
  second, each at most once a wait, with the chance and strength of how many of its tiles are near, and not at all
  under `Soundscape.AmbientFloor`; the simulation says and draws nothing for them. A creature's call (decision 0074) is
  the soundscape's too, once a wait by its id. A line's tape at its slowest is no longer than its `Most` times its shortest wait,
  so no voice gives way (`MixCounters.GaveWay`).
- **The mixer's thread never waits and makes nothing** (decision 0040). Orders are plain structs through a ring
  of one writer and one reader, and only events go through it: a bus's volume and the song wanted are settings
  the mixer reads at each block, the latest winning, so a full queue never loses them; counters are volatile fields; no lock, sleep or wait anywhere in `Engine.Audio`
  (`MixerTests` reads the source). Anything the mixer reads (the bank, the song book) is made before it plays
  and never changes. The same orders before the same blocks give the same samples: test offline, with
  `Mixer.Render`, and compare a live mixer's `Logged` orders.
- **Nothing in sound starts or stops dead.** A take is finished by `Tape.Peak`; a voice fades in, out at its
  tape's end, and over 5 ms when it gives way; buses glide; every note of a song that gives way fades on its
  own over 2 s, however many songs come after; closing the window fades the sound first. A click test measures the
  largest step between samples (`Measure.LargestStep`) against a steady tone's own.
- **A song is checked as it loads** (decision 0044): every bar counted, a slip thrown naming the part and the
  bar, and the game makes its song book as it starts, so a broken song stops the game and every test of music.
  `#` begins a comment only at the start of a word (`F#5` is a note).
- **The player is the explorer, and holds nothing but while using it** (decisions 0113 and 0144, the owner's words). `Scene.Player.cs` says which
  picture shows: standing, a step of the walk (eight, by `Player.Stride`, the scene counting the feet), or using something, its arm at one of nine
  places of a swing or held out (`Scene.ArmOf`, from `Player.SinceUse` alone). **The tool is a mover of its own** (decision 0116: the player's `Order`,
  `Id` 1), its picture turned round the hand sixteen ways (`ToolArt.Turned`), and nothing is drawn after a blade. Never take the player's size from a
  mover's picture: ask `FigureArt.FrameWidth` and `FrameHeight`. The tools are the owner's own drawing, exported by `python3 -I tools/mockups/export_tools.py`
  into `ToolArt.g.cs` (never edited by hand); one points up and to the left as drawn. The other items are drawn in `tools/mockups/look_items.py` in a few flat
  tones and exported by `export_items.py` into `ItemArt.g.cs` (decision 0115), the tavern's in `export_wares.py`; what is worn has three materials and one thing to look at (decision 0136).
  - **The figure is a sculpture** (`tools/mockups/explorer.py`, one of the little folk), written out by `export_figure.py` into `FigureDrawings.g.cs` in **nine layers** (decision 0177, `FigureLayer`: feet, legs, body, neck, pack, face, hair, hat, cloak), each in everything there is of it and in every `FigurePose`, every pixel with how near us
    it lies. `FigureParts` lays them together, the nearest seen, for a `FigureLook`; no list says what lies over what. `Wardrobe` keeps the pictures of the last six outfits. **A new thing to wear is** a shape in `explorer.py`, its name in that script's `LAYERS`, a run of `python3 -W ignore tools/mockups/export_figure.py`, and a line in
    `Art/FigureWears.cs` that names its pieces; a hat says there what it does to the hair (`UNDER`). Skin, hair colour and eyes are rows of tones. What was sculpted in as one (`SETS`) has a small touch that keeps it to the pixel as it was: `FigureLayersTests` holds all 169 outfits there were to `tests/Golden/figures.txt`, which changes only when the owner has said a look should.
  - **Metal is plain, the baseline of all armour, and covers from head to foot** (decision 0196, the owner's words; `tools/mockups/plate.py`, its pictures for the bag `platebag.py`): copper, bronze, iron, steel, a whole set only a little more armour. Heads of animals, lamps and powers are for armour that is found or won (`metalgear.py`). A plate is a stuff with a `#` and a name (`copper#chest`; what comes
    after a `/` says which layer a part of it is of), looked at harder than cloth is: few and large plates, cloth of the metal's own colour between them.
  - **What settles on somebody is worked out, never drawn** (decision 0178, the owner's asking): `Art/Settling/` finds from the finished figure where ash can lie (flat, and nothing above it) and in which order; `Life/Settlings.cs` how much lies on whom, by steps alone. A new kind is a line in `SettleKinds`, a ground that throws it up one in `ThrownUpBy`. It is the client's, saved nowhere. `SettlingTests` paints it on
    every hat and coat (`build/shots/settles/`).
  - `WornTests` saves every piece from every side
    (`build/shots/worn.png`), `FigureTests` the whole figure (`build/shots/figure/sheet.png`) and a film.
- **The little folk** (decision 0142: the people of the tavern, `tools/mockups/little_folk.py`, `sculpt.py`; `FolkAct`, `FolkPictures`) are sculpted from rounds and cut to pixels, so any pose from any side is the same person. **The owner has
  approved how they look: change nobody but at the owner's word**, and then only what was asked for (once lighter faces went along with new eyes, and had to go back).
  - An eye is told in pixels (`EYE`: `wide` for most, `round` for those with something up their sleeve, `three` for the big beards) in a colour of the person's own (`IRIS`: all as dark as each other, never black), and each person's are set by eye (`eyes(colour=, eye=, fit=, up=, tilt=)`): from a side the far one is the last pixel of the face, one pixel higher. A face has no mouth and no brows of its own; there is no room for them.
  - `export_folk.py` writes everybody (`FolkDrawings.g.cs`), `export_faces.py` the portraits, `export_friends.py` who fights beside the player, `export_stranger.py` the Stranger. What a sculpture looks like is kept on disk by its shape
    (`SHELF`: `build/sculpt/seen`), so eyes, colours and shading are redrawn in a minute; a change to a shape takes some twenty for all.
  - `FolkAct` in C# and `ACTS` in `export_folk.py` are the same list in the same order. A new act means writing everybody out again, or all pictures are misread.
- **Amberhollow and the tavern** (decisions 0140 to 0149; `/go amberhollow`) are one place laid whole, one to a world. Its map and pictures are written by `tools/mockups/export_tavern.py` from `tavern.py`: change that, never `AmberhollowPlan.cs`,
  `TavernPatches.g.cs`, `TavernDrawings.g.cs` or `TavernPlaces.g.cs`. All places there are art pixels from the hollow's corner. A **spot** (`AmberhollowPlan.Spots`) is a place where somebody can be; it is saved by its place in the list, which grows only at its end.
  - `Sim/Tavern` is one system in files by subject (its hub says which): one `TavernState` to a world. Who is there is worked out by the day and the person (`Lot`), never kept; its people are there only while the player is near, so **what outlasts a visit
    goes into the state apart from its people**, into `TavernJson` and into `Tavern.Mixed`. Hours are `Calendar`'s; an evening is long and a night short.
  - All one can do there is offered in `Tavern.Uses.cs`, as in the Blushgrove. What is said to the player is a list of answers (`TavernChoice`), and an answer is an order (`Order.Say`). What they say to each other is `TavernTalk`, and the client's own chance.
  - The windows for talking, trading and the board have a layout of their own (`Layout.For(…, forWide: Open.…)`), and are named in `Layout.Covers`.
  - Whose things lie on a stall is `TavernState.Stalls` (`Tavern.Stalls.cs`; the pictures `tavern_wares.py`, in the order of `TavernArt.WaresOf`). A friend who sits with the player is a `Guest` for that while (`Tavern.Along.cs`, `FriendAct.Sits`): ask `Tavern.Find`, not the friend's body, where they are drawn.
  - The notice board asks for places far off: `Generation.ForeseeAround` plans the world there a plot every other tick before any note is pinned (`TavernState.PinsIn`), or one tick would plan a dozen.
  - **A friend for hire** is `Sim/Company` (decision 0148), one at a time; **the Stranger's fight** is `Sim/Dare` (0149), there only while he is up. `tests/Support/DareFighter.cs` plays it by what can be seen; `SANDBOX_MEASURE=1` measures how hard it is (`DareTests`). It is five parts, the last two his second form (0152 and 0153: `raven_king.py`, `export_king.py`, `KingArt`, `Scene.Dare.King.cs`, `Scene.Dare.Whirl.cs`). He is meant to be prepared for: with a stone sword and nothing on nobody beats him but by luck, so a test that plays him through wears the Blushgrove's set. A new trick is an act of `DareAct`, warns on the floor (`Scene.AddZone`), and is taught to the fighter; what it leaves in the hall goes into `DareState`, `DareJson`, `Dare.Mixed` and `Clears`.
  - `TavernTests.Alone()` lays the hollow alone; `TavernFilmTests`, `FriendFilmTests` and `DareFilmTests` film it (`build/shots/tavern/`).
- **The Blushgrove** (decision 0137; `/go blushgrove`) is one place over two plots (`StructureKind.PlotsAcross`), its things laid tile by tile with a state that says which picture (`BlushgrovePlan.Sets`). **Its map and pictures are written by a script from the
  mock-up**: `python3 -W ignore tools/mockups/export_grove.py plan patches drawings` (some three minutes); change `blushgrove.py`, never `BlushgrovePlan.cs`, `GrovePatches.g.cs`, `GroveDrawings.g.cs` or `GrovePlaces.g.cs`. All places there are art pixels from the place's corner. **After writing it out, look at `build/shots/blushgrove/whole/` (`GroveViewTests.AllOfItInOnePicture`) beside the
  mock-up's own whole picture (`blushgrove.py out whole`)**: a window's light among the tea, and the tea off its earth, were seen by nobody but the owner. What lies on the ground under something that stands is laid by the foot the game gives that thing (`ObjectArt.GroveTeaFoot`, `TEA_FOOT` in the script), not by the mock-up's.
  - What happens there is `Sim/Blushgrove` with one `GroveState` to a world, made when somebody first comes in; a new field of it goes into `GroveJson` and `Blushgrove.Mixed`. What is lit, picked or opened is tiles.
  - **What can be used** is offered once, in `Blushgrove.Uses.cs` (`Offers`): E takes the nearest, a click the one it falls on. A new thing is a `GroveSpot`, an offer, a case of `Use`, and a case of `Scene.Grove.Use.cs`'s `Shape` for its line of light. The key keeps away from a thing for a moment after it was used.
  - Seen things are `Scene.Grove*.cs`: `Put` stands a picture on a line, `Hang` hangs one over the line it belongs to (so its light and its reflection are right); a broad thing cut into parts is `Mover.Broad`, lit at its corners. Its petals are a cover over the ground (`PetalCover`), as moss is: whatever
    puts pictures of the ground together draws it too. Its evening is `GroveState.Dusk`, read by `Daylight.InGrove`, `OpenWater.Dusk` and `TempleView.Dusk`; nothing else in the world has an hour.
  - **The shade under its trees never changes** (decision 0139, the owner's word): one flat tone, no cloud over it, no light of the explorer's own by day (`UnderGroveSky`), the crown always whole, and whoever is behind it drawn once more over it (`Mover.Seen`). `GroveViewTests` measures it. Petals in the air are `Scene.Grove.Petals.cs`, one to a square of the wind's (`Drifts`): never past a gate, over the house or over rock, nor past the place's own bounds (a grove beside it is under the sky too).
  - `GroveTests.Alone()` lays it alone; `GroveStoryTests` holds the rules; `GroveFilmTests` plays all of it in the window with keys alone (`build/shots/blushgrove/film/<scene>/`).
- **A gift is a moment** (decision 0138): `s.Giving.Give(item, x, y)`, from a place; the player holds it up, then wears it, bags it, or takes it in. What an item does while worn is numbers on its line (`Light`, `GlowSooner`, `WalksFaster`, `Draws`, `Drinks`, `Hearts`, `Set`), and `Says` is the one line said of it on its card and in the bag. A set is a line in
  `WornSets`. Hearts beyond ten are `Player.HeartsGiven`; a test that wants full health asks `MaxHealth`, never 100.
- **Whoever walks keeps their colours, and has four sides**, but for the goblins, the dead and the raven thieves, who have six (decisions 0170 and 0261, the owner's words: "Think it was the pixels changing too much before! Remember this! And also that we just have 4 directions!"). A walk is a body that moves, never a picture shaded afresh a step at a time: tones are settled once, on the body as it stands, and go with it; the whole of it moves, legs and all (never a still body with
  legs sliding under it); few steps, each held, a walk as long as its legs; and its step goes by where it is on the ground, not by the clock. South, east, west and north; no diagonals. `WalkTests` counts how often a pixel changes its colour in a second and holds everybody to it: add whatever new walks.
- **The backs** (decision 0170) are sculptures (`tools/mockups/mossback.py`, written out by `export_backs.py`; the owner has approved all eight: change none but at the owner's word), drawn by poses (`BackPose`; `Scene.Backs.cs` says which), not frames. Their habits are data on their lines: `Hides` with `Rises` and `Wakes`, `Steady`, `KeepsOff`; a blow that `Runs` is `States/Charge.cs`.
  Rarer ones stand first in `Spawns`, since the first line that passes wins. `BackFilmTests` films all eight in the window (`build/shots/backs/film/`).
- **How they fight** (decision 0171, the owner's words: "they shouldn't necessarily just run towards player - they will all end up in a big clump on top of each other! ... Much more engaging fights with personalities by enemy!"). Who each creature is, is a line of `Content/Manners.cs` (its words are the design; `MannerKind` says what
  each number does); what it is up to between its blows is a `Ploy` (`States/Ploys.cs`), kept in `Mob.Mind`, saved and hashed. Chances are drawn once for each mind it makes up, never each tick, or it trembles (`MannerTests.NobodyTrembles`).
  - **They take turns and keep apart** (`Crowd.cs`): two at the most at a blow at once, whoever is most due next (`Crowd.Due`: ready longest, but for the way it has to come); each goes round to where there is most room; no hop comes down on another. A bite is a short run at whoever it is after, any way (`Charge.cs`).
  - **Once one has begun to make ready it goes through with it** (the owner: "once triggered they try - although may miss!"); only a heavy weapon in hand puts it off (`BlowKind.Breaks`: the frying pan; nothing that is shot), and never one that is `Steady`. **And it is never quiet for long**: `MannerTests.ItIsNeverQuietForLong` measures the seconds until the next of them makes ready, with somebody who stands, walks about or fights.
  - `tests/Support/BeastFighter.cs` fights by what can be seen. `SANDBOX_MEASURE=1 tools/check.sh MannerTests` says how many hearts each costs a careful and a careless one: measure a change so. `FightStage` is where the films of them are made (`BackFilmTests`, `SlimeFilmTests`).
  - A test never counts on a creature walking straight up to the player: let it come (`StepUntil`).
- **The enemies of the wide world** (decisions 0256 and 0257: small bats, five skeletons, goblins; more to come) are lines in `Creatures.<Family>.cs` with habits as data (`Flutters`, `Heaps`, `GetsUpAfter`, `CallsUp`, `Shielded`, `TurnsEvery`; `BlowKind.Hovers`, `Ails`), a manner, a blow, lines in `Spawns.Caves.cs` (rare ones first; `With` for who comes along), and **pictures by poses**: a figure of
  `tools/mockups/foes/poses.py`, written out by `python3 -W ignore tools/mockups/export_foes.py [figure]` into `FoeDrawings.g.cs`, shown by `Scene.Foes.*.cs`. **The owner has approved how they look: change none but at his word**, and never let one he liked become less than it was.
  - A skeleton struck down is a heap (`MobState.Fallen`, `States/Heap.cs`): not `Alive` unless its light is on. Whoever asks "is anybody left" asks `Alive`; what lies there is still in `Mobs.All`.
  - A blow from the feet turns after them until `SetFor` before it lands, presses on by `Presses`, and leads by `Leads` (`Attack.Follows`; the owner: "hit and face the wrong ways too often"): say all three for a new one, a heavy one's `SetFor` a third of a second. `Eyes` in a manner keeps its face to them; `Reels` says how long a hit stops it.
  - What one does for another of its own (calls it up, mends it, makes it furious, blows a horn) is `MobState.Calls` (`States/Calling.cs`, `Helping.cs`): it takes a while and any hit puts it off.
  - What burns, poisons or slows the player is `Player.Suffer(Ailment, seconds)` (`Player.Ailments.cs`), from a blow's or a shot's `Ails`; its harm is a `Hit` that is `Within`. Seen in `Scene.Ails.cs` and beside the droplets.
  - **Which way one looks is `Gaze`'s alone** (decision 0259; the owner: "Just a robust setup?"): once a tick, after its state, at whoever it is after. A state never turns it; one that must look elsewhere sets `Mob.Looks`, each tick, and is heard whatever it is doing (decision 0273: whoever flees shows their back).
  - **A creature may have several moves** (decision 0263; `CreatureKind.Moves`, `MoveKind`, `States/Repertoire.cs`): ask `mob.Blow`, `mob.Shoots`, `mob.StrikesWithin`, never its kind's line. A great foe gets moves, not health: each seen coming (a glint on the blade, `BlowKind.Glints`; a ring on the floor that fills, `Art/WarnArt.cs`, `Scene.Foes.Chief.cs`), and after the
    worst of them a while in which one can get at it. Calls for help are `States/Mustering.cs` with `Camps.Musters`; round and round is `States/Whirl.cs`. One that leaves it to the others first has `LetsOthers` and a manner for that, `Aside` (ask `mob.Manner`, never its kind's); one that is suddenly behind somebody, `MoveKind.Behind` (`CaptainTests`). **A camp is to be lost by whoever comes unprepared** (the owner: "an actually tough fight that people can lose"): measure by metals with `SANDBOX_MEASURE=1`. `ChiefTests`.
  - Whoever has `Eyes` is drawn from six sides (decision 0261, `tools/mockups/foes/aslant.py`): ask for its picture with `Upward` too, and which way it is seen to look of `Mob.LooksAlong`. There is no view straight from the side: he chose "just side up side down".
  - Points of light (`Temple.Lights`, `Temple.OnFloor`) are let go once, as a frame is begun; whoever moves may add its own.
  - **What only one of them does is a habit on its line** (decision 0265): `Brittle` with `BlowKind.Cracks`, `Flees` (`States/Flee.cs`), `Tunnels` (`States/Tunnel.cs`), `Rouses` (`Sim/Rousing.cs`), `BlowKind.Stuns`; drawn with `tools/mockups/foes/living.py`; `OddTests`, `OddFilmTests`. A pile is `Stacked` (decision 0273): `Mob.Pieces` says how many still stand.
  - **What grows** (decision 0266): `Rooted` never moves; `Tether` hangs on its root (`Mob.Root`), and only what goes out can be struck; `Files` go one behind another (`States/Line.cs`). What hangs in the air or lies on the ground for a while and does something is a **cloud** (`Content/CloudKinds.cs`, `Clouds.Begins`), begun by a blow or a shot that `Clouds`; roots, or what else comes up in a row, is a blow that
    `Drives`. Clouds, fires and shots are hashed and not saved, and no picture's number goes into a hash. A line of `Spawns` may say who comes `Last`. `LivingPlantTests`, `PlantFilmTests`.
  - **Spiders, a hare, a cloud** (decisions 0268 and 0269; `Creatures.Webs.cs`): `Hangs` is out of reach up under the roof until it comes down, `Climbs` goes up again when hurt, `Scuttles` runs and stops, `Skims` keeps to water, `Glides` is off over one's head and lies dazed where it lands, `HopKind.Zigs` hops from side to side, `Forgets` says how soon it gives up
    and `Hunts` how far it sees once it is up (5.5 tiles for whoever `Hides`). `BlowKind.Above` comes down on a ring on the ground (`States/Thunder.cs`), `ShotKind.Hauls` draws whoever it gets to the thrower (`Player.Drawn.cs`). `SpiderTests`, `SpiderFilmTests`.
  - **Rain is asked for by place** (`s.Rain.At(x, y)`; decision 0269): it puts out fires and torches (a `wet-torch` burns again by itself: a growth line that is `Dry` goes on only where no rain falls), hastens what grows, and fish bite sooner in it. Whoever wears the skater's bubble wades through still water over their head (`Player.Under`), never the sea.
  - **Wraiths, ghosts, dragons of stone** (decision 0274; `Creatures.Haunts.cs`): `Sinks` falls flat and goes along the floor to be behind somebody (`States/Sink.cs`, the move `Behind`), `Haunts` goes through rock, where nothing reaches it, `LetsBe` is after nobody until it is struck, `OfStone` is stone while it lies in wait or is shut up: a pick does three times, a blade a fifth; `BlowKind.Through` does not stop at whom it meets. `BlowKind.Drains` gives whoever struck a share of what they took, `Reaps` holds somebody by a green thread that draws on them until it is stretched too far or he is struck himself (`States/Reap.cs`, `Scene.Foes.Reaps.cs`, decision 0275), `Trails` leaves something along the floor. They are to be lost to by whoever is not in metal: `MannerTests.HowHardAWraithIs`.
    **Draw a new creature with the little folk's own kit** (`little_folk.One`, as `foes/wraiths.py`, `ghosts.py` and `stonedragons.py` do), never with a light, a grain or a size of its own: that was all that was wrong with five rounds of them (the owner: "shading and details way different than other characters"). Hoods are round. `HauntTests`, `HauntFilmTests` (`SANDBOX_SCENES=51,61`).
  - **A hit never begins somebody's reeling anew, and as it ends they may strike in that same tick** (decision 0267): so nobody is held by striking fast, and every creature is as strong as its numbers say. Measure a new one (`MannerTests.HowHardEachOfThemIs`) before it is done.
  - Films of all of them: `FoeFilmTests` (`SANDBOX_SCENES=05,09`; `SANDBOX_FPS=60` for it and `tools/film.sh` makes one that moves as the game does; a film that is looked at closer is cropped, never made smaller first, or everything snaps to the art's own pixels); who comes in each land, counted: `SANDBOX_MEASURE=1 tools/check.sh FoeTests.WhoComes`.
- **Insects and small animals** (decision 0270; `Creatures.Small.cs`, `Netted.cs`) have a round and a purse of their own (`Spawning.Small.cs`), since a dozen fireflies must never keep a fox away: a line is in it by its creature (`CreatureKind.Small`; the sun butterfly and the motewing are older, and in the critters'). A line of a place gets tries of its own there, and one over water is felt from its bank (`FeltAshore`).
  - What each does is a habit on its line: `Fancies` (from flower to flower, to lights it can see: `States/Flit.cs`; where to is its `Root`, how long it sits its `Rest`), `Curls`, `Darts`, `Pauses`, `Hushes`, `Begs`. They are shown by `Scene.Small.cs`.
  - A net is a sword with `BlowKind.Nets`: it takes whoever `Nets.Holds` and hurts nobody; any other stroke of the player ends one, and no blade stops at it. So a test that wants a critter nothing strikes takes a mudhop or an animal of the meadow.
  - A new one is a line of `Creatures.Small.cs`, one of `Netted.cs` (the page of Linnea's book; the item in the bag is made from it, named `caught-` and the creature's name), one or more of `Spawns.Small.cs`, and a figure of `tools/mockups/foes/critters.py`. `NetTests.EachOfTheirLinesBringsThem` says whether it comes.
- **A slime's tricks are data on its line** (decision 0114): `CreatureKind.Hops`, `Shoots`, `Burns`, `Hides`, `Splits`; `BlowKind.Leaps`, `Leads`, `Round`,
  `Swallows`, `Ends`; `ShotKind.Returns`. A hopper's state pushes as any creature's and `Hopping` turns that into hops (`Mob.Hop`, saved and
  hashed). Held in a puddle slime (`Player.SwallowedBy`, `MobState.Hold`), the player goes nowhere and strikes it whichever way they
  aim. `Fires` are hashed and not saved, as shots are; a fire's harm is `Hit.Slight`, which gives no moment of safety. A creature in
  a place that is no critter needs its `Cap` as low as its `PlaceMost`, since it leaves its grounds. Slimes are drawn by poses, not frames:
  `SlimeArt` paints (`tools/mockups/slimes.py` pixel for pixel), `Scene.Slimes.cs` says which pose, `CreatureArt` has only one standing.
  `SlimeFilmTests` films all five in the window (`build/shots/slimes/film/`). **No dark ring round one** (the owner's word): its rim is its own jelly, by where it faces (`SlimeArt.RimAt`). **The craftpix slime pack must not come into this repository
  while it is public.**
- **A step falls at each stride walked** (the owner's word; decision 0042): `Player.Stride`, a tile, from the
  walking skill's own count. The figure's bob goes by the same stride, so it comes down as the step is heard,
  and only while the body moves (`Player.Striding`), so pressed into a wall it stands on the ground.
  Never time a step or the bob by the clock: a faster walk must step faster (`StepTests`).
- **Plain tests that open sound name the driver** (`AudioOut.Open(mixer, "dummy")`), which wins over the
  environment; the window uses SDL's own choice, `SDL_AUDIO_DRIVER=dummy` under `tools/check.sh`.
- **`Game.Sim.Strike` is an enum and `Digging.Strike` a method.** Inside `Digging`, the enum is `Sim.Strike`.
- **`Body` is a struct.** A copy moved is not the body moved: step `being.Body` in place. Made with nothing
  said, a body is stopped by walls, low things and edges (`Body.Crosses` is what it is let through).
- **A creature hit inside its own step may already have changed state.** `Mobs.Step` checks before it enters
  the state its step gave back.
- **Tables in `Game.Content` and systems in `Game.Sim` share a few names in spirit** (`Shots` the table,
  `Flight` the system; `Creatures` the table, `Mobs` the system). The table is data; the system does.
- **Inside `Renderer2D`, `Blend` is the painter's property**, so FNA's enum of that name is used through the
  alias `Factor`.
- **All GPU tests share one renderer and one window.** A test draws into a `GpuCanvas` of its own between
  `Begin` and `End`, and must not count on the atlas being empty.
- **A test that reads pixels back exactly** uses colours in steps of 25 and alphas in fifths, so that nothing
  depends on how a GPU rounds (`docs/structure.md`).
- Changing `tools/build-natives.sh` rebuilds the native libraries (about three minutes), because its stamp
  includes the script itself.
