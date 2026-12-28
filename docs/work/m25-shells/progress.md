# Milestone 25, layers of rock and picks: progress

**28 December 2026.** The plan's step 3. Pictures first, then his choice, then the game.

What the owner said, as it came:

- 08:01 "Can you quickly explain to me what is meant by 'shells of rock' in the initial plan": say **layers** to him, not shells.
- 08:18 on the first pictures (`tools/mockups/shells.py`):
  - the great dripstone in the middle of the water "looks a tad much like a water fountain.. and a bit too round compared to tiles";
  - the pans: "Floor looks to raised and not scattered enough around the room": water level with the floor, small pools here and there, edges close to the tiles;
  - "shells in slate should be a little 'in the ground' and large [one] maybe too big";
  - "not every room needs a 'treasure' point in middle": most rooms have none; draw ordinary rooms first, a rare one beside them;
  - the folds of stone down the walls in rimstone "are not it right now";
  - "The geodes, crystals, opals, etc. you drew earlier also looked amazing": leave them.

Done so far: the stage (`stage_maps.py shells`), what stands there (`caveforms.py`), the picks in the owner's own shapes (`picks.py`), the three caves as pictures (`shells.py`). Nothing is in the game.
- 08:27 "Love progress but for the fossil shells I want them to be 'in the ground' more - as in - in the stone! Tree progress looks amazing though!": a shell is a relief in the rock, level with it, partly covered still; none stands up out of the floor.
- 08:35 "Some rimstone plants grow a little weird on the water? Maybe we can do a little here! And review the foliage plant here just a little bit!": ferns stand at the water's edge, never on it; what grows on the water floats; the fern drawn again.
- 08:39 "Don't think the new foliage reads very well in game! Ultrathink, iterate, and try again! Also in the long run, we likely need more and harder to mine than just these 3 - is that in the plan? Like magma pockets, mythical/magical, etc etc?" Told him: nine picks are in the plan (steel, emberite, wakesteel after iron). New, for later steps: **magma pockets** in the masses (the wall glows before it breaks, lava runs out, cools to obsidian) and a few rocks that behave magically.
- 08:43 of plants in the game's own yellow green: "No, I liked the color style of the old ones really fitting to rimstone environment? Maybe we can go a bit closer to that again? And a few flowers with that same rimstone vibe for stalk and leaves but a colorful flower! That's a natural way to blend color into it": **all leaves and stalks in rimstone are its own cool mint; colour comes from few flowers.** (What he means for every land: its plants take the land's tones, and a flower may be a colour of its own.)
- 08:45 "the other foliage looks a tad too dense up against wall in rimstone area? And few things extending over the wall? I want you to really perfect and iterate!": in every picture a thing stands on a tile of its own as in the game (`Shells.settled`), nothing reaches over a wall at its side or before it, no two overlap, and there is air along the walls.
- 08:53 "If we have it, then softer and more blurred reflections in crystal room on ground! The fossilized tree rock walls can get a better art too": a reflection is soft and blurs more the farther it is from its thing; slate's walls drawn again with thickness, and in the stone forest wood that turned to stone lies in them.
- 08:56 "No woods in the slate walls! Just a perfected, iterated well done perfect detail level slate wall": the wood is out of the walls; slate's wall is worked on alone, close up, against the walls of the game he likes.
- 09:10 "New deeprock suggestion is nice but nowhere near as good as slate! Try to really iterate, perfect, ultrathink! Right level of detail and 3d look": flat facets are not enough. Deeprock is built as slate is, from what it is: great blocks that stand out of the wall by different depths, their tops seen, corners cut off, small pieces in the gaps, worked out in relief and lit.
- 09:20 "Edges between top and sides are too straight and flat - think this is what ruins the immersion. Should still be clear what is top or side, but we need more ruggedness and randomness": the blocks make the edge. Each front block has a height and a slant of its own, some over the line and some under it; the foot and the outline at the sides go by the blocks too; the top stays lighter and more level than the front.
- 09:25 "I think you have the idea of semi-3D, finding right level of detail, etc. but think we need to start fresh. Top and sides don't really match, looks unnatural! Iterate, perfect, and try again! Show me 3-5 options to choose from - all given care and love!"
- 09:26 "And the actual 3d should only be very subtle..! Maybe even less than slate (although keep slate as is)": slate is not to be touched. Deeprock begins again, five ways: one rock that goes on from the top over the edge and down the front, light above and a little shade below and hardly any relief; an edge that is uneven by the rock's own pieces.
- Then: deeprock's wall in five ways for the owner to choose from (`tools/mockups/deepwall.py`: `ROCKS`): cracked, banded, fitted, garnets, glass. One rule for all: the rock is told from its place on the picture, so it runs on over the edge; top and front differ by the light alone; corners are worn round, and every edge goes by the rock's own pieces.
- 09:43 "Cracked! Maybe some of the largest very dark cracks just a tiny bit lighter. But save banded for a sandstone wall (new colors of course) and glass for a marble wall! These should be two additional "blocks" biomes / mini-biomes depending on how we fit them into the game!": deeprock's wall is `cracked`. `banded` becomes sandstone, `glass` marble, each with colours and a ground of its own.
- 09:47 "Marble way closer to the "glass" and sheen you showed! Sandstone is pretty close! Also iterate and really work on suited flooring.. for sandstone - maybe a sandstone ground works - but we also already have good sand tiles! But I do think sandstone is a good addition too! Remember tile based and detail level and uniqueness when creating ground as well! Give me options to choose from!"
- 09:48 (the oasis with sandstone round it) "Although this looks fucking amazing! TBD with sandstone floor? Maybe sand is fine? Let's see and discuss how we could potentially have both": said to him: sand is what the wind leaves, sandstone what lies under it; sand in the open, stone in patches along the walls, stone wherever a block of it is dug out.
- 09:54 Sent: the oasis with sand and stone together, four floors for sandstone, marble's wall in four colours, four floors for marble; deeprock and the stone garden with the cracked wall, the picks, the map three ways. Open with him: which floors, which marble (or a colour to each marble place), which map (1, 2, 3), the picks, the colour of rimstone's flower (coral, lilac, yellow), and his yes to build it into the game.
- 09:56 "I like slabs most - but prefer them to look like a mix of c and d slabs rather than b. Not seen through sand though. Just this softer look! And working on tiles - in mind! White and rose both work - different marble biomes. Floor needs significant reworking for marble though. More tile-based too.": sandstone's ground is soft plates laid by the tiles, faint ripples in some; marble is two places, white and rose; marble's ground begins again, by the tiles.
- 10:00 "I mean not entirely square like this maybe? Can spand multiple tiles and look nice etc. like our existing sand does.. but eg our dirt, ash, basalt are amazing! So maybe learn what is allowed, have it somewhat tiled, but still natural and fluid! Slabs can be "non-square" (also within tiles fx). But I can see you are already learning that and going that direction actually. Give me some nice options!"
  - What the loved grounds (earth, ash, loam, basalt, sand) have in common, and what the new floors are made by: one colour and no more
    than a tone up and a tone down from it; what there is to see comes and goes, and between it the ground is calm; pieces of every
    shape, the light on their upper left and never all round; the tiles are felt only in the patches of another shade that lie in it;
    a piece is of a patch whole or not at all where one sees its joints (`stonefloors.laid`, `MIDDLE`).
  - Drawn so, four each (`stonefloors.NATURAL_S`, `NATURAL_M`): sandstone in plates, shelves, an old seabed, bands; marble, white and
    rose, in broad pieces, crystals, clouds, shards. The oasis has the plates bare along its walls and in a dug room, sand in the open
    (`sandstone_oasis.py`). Sent: 10, 12, 12b, 13.
- 10:15 "I like A best for sandstone - but make the plates take up significantly more and ripples should be very limited/muted. Few "non-plate" areas a fine but should blend better with the plates. / For marble i think a is best - but let's improve veins a lot."
- 10:21 (of the marble with its new veins) "I like it but maybe soften the veins a bit? And somehow (not sure how) make a tiny bit more tile-based? Let me know if possible and what it would look like. Show me options. This is a tough one to get right! / Also soften cracks in sandstone walls just a tiny both to match softer flooring a bit more"
- 10:21 "But still veins across more tiles for marble! Strike a good balance"
  - Sandstone's floor (`stonefloors.stone_plates`): plates nearly everywhere; a joint wears away whole, so a smooth spot is plates that
    have become one; a trace of layers in one plate of six. The wall's cracks a touch softer (`deepwall.sandstone`).
  - Marble's veins from scratch (`stonefloors.web`, `grown`): the edges of long cells, only those that run with the net; they swell, thin
    out, are stained on one side as with smoke, finer ones leave them; gold runs beside some. Softer after his word.
  - Marble by the tile is a dial (`by_tile`, `loose`): each piece is begun in a tile, and strays the more the higher it is. The veins ask
    nothing of the tiles. Three settings sent, white and rose: A a hint 0.80, B in between 0.52, C clear 0.26. Sent: 13, 14, 15, 16.
- 10:25 "Maybe also fewer larger slabs on both marble walls and floor? And something about the veins and their coloring is bothering me! Iterate"
  What was wrong with them: a dark line with a shade on one side of it reads as a ledge or a crack; and wine on rose reads as blood vessels.
- 10:29 "This is much better - and maybe some sort of sheen? Or cleaner way to imitate real marble better? Think our "plates" are maybe not quite it as I imagine marble as larger coherent chunks? Not sure, helt me evaluate and draw many options!"
- 10:32 "One somewhat tile based! I am a little afraid we are going too much off the rails and losing the "tile feel" of the game! Just keeping mind"
- 10:33 (with a picture of SUGAR: one calm mass, fine grains that glint, hardly a vein, streaks of light) "Although k think this one got really fucking close! / So start from this point"
- 10:36 "What concerns me the most is how out of place the torch looks. Now doubt touch needs a new look too! But that flowing has lost a bit of its pixel tile game charm. / You are starting to get some of it back in your iterations! Perfect even more"
  Learnt: a ground keeps its pixel charm by few flat tones, clean edges and calm between; noise on every pixel, blur and soft gradients make it a photograph, and everything drawn in pixels looks out of place on it.
  - Marble in pixels (`marble.py`: `flat_mass`, `laid_flat`, `PIXELS`): great slabs, tiles, one mass, white and rose; two walls
    (`deepwall.marble`, `sugared`). Sent: 14, 15, 16, 17.
  - Torches (`torches.py`): bound, basket, branch, tripod, with the flame the explorer carries, seen from high up, each with a foot that
    stands on any floor; beside the one there is now on five grounds. Sent: 18, 19 (the halls with the basket and the tripod in them).
- 10:45 "B and B seem best to be - but maybe we can make a tiny bit more rigid? A little too square maybe? Just a TINY bit to still keep that marble structure / Keep existing and show vs that! Sandstone is great! / Torch C is best bust show a tad more from top-down and a tad more 3d look"
  So: marble's floor is TILES and its wall GREAT BLOCKS, a touch more rugged; sandstone approved as it is (plates, softer cracks).
- 10:45 "Actually a for walls" (so: the floor is TILES, the wall LARGE SHARDS)
  - The tiles a tiny bit rugged (`marble.p_tiles_a`, loose 0.10) and a touch more (`p_tiles_b`, 0.19) beside them as they were; the wall's
    edges uneven in themselves (`deepwall.ROUGH`), and its shade on the floor by where the rock is, not by the tiles. Sent: 20, 21.
  - The branch torch built as a body (`torches.fork`, `burl`, `log_`: `solid.py`), seen from as high up as the walls. Sent: 22.
