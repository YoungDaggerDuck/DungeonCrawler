# Milestone 26: what was said and what was done, in order

## THE APPROVED WALL (read this before touching any wall; the owner, 28 December, 22:15: "Why is the height etc. suddenly messing up? We had landed on this ... Look at our approved walls please. Understand how we structure it!!!!")

One structure for every natural rock, and nothing of it changes without his word:

- **Every front is as high as every other**, `Look.FrontRise` over its tile, whatever is behind it. Never a lower front for thin rock: where it met a deeper one the edge sloped, and he marked that in two pictures ("in the middle" blocks).
- **Six rows of top over every front** (`BandHigh`), a single block's too: that is its real top. (He, 22:00: "some of these solo nubbins now dont have a real top etc.? ... We cant have those issues".) The front is 18 rows, two fewer than in pictures 48 and 49, so that this holds for every block.
- **The top is always the lighter surface** (22:09: "for most blocks/walls, they are lighter on top - these seem to be darker on top? ... make sure they also play into the same principles as other walls ... We want a coherent game!"): lit by the brightest floor beside it, whichever side that is on (ending softly a tile and a bit away), and at the least as its own front is (`LightField.LightTops`, `ReliefLight.Brighter`). `EveryLoneRockByTorchlight` measures it for every rock.
- **The black inner is in every rock** (22:29: "And the black inner is gone? Please review what is approved and in game. These are old walls, but at least the tops worked relatively well"): some five pixels of top in its full light, then five steps of a pixel each down to black (`TerrainPainter.Tops.cs`, `Shown`), the same in every rock (`SeenOf`). Four blocks together have a little black; a wall one block broad gets no darker than a seam (0.6), or it looks like a trough.
- **A top is painted in the language of its front** (22:29: "Tops still need a fat overhaul"): slabs some nine pixels by seven, each a little aslant and of its own tone, a crack between some; its outline goes in and out and is round at its corners; the light line over the front follows the front's own edge. No flat slabs in a row, no frame of lines.
- **The edge between top and front never jumps** (22:29, a notch in the marble: "wtf is this glitch"): the mean over five places; marble's is a hardly uneven line (`LineOf`).
- **No black line round a top** (22:16: "And what with the black on top etc?"): its far side is only a shade darker.
- **Rock never runs together with the floor** (22:11: "blending with floor"): marble's top is a tone darker than its floor and its outermost pixel darker still.
- Corners: rock that is one (marble, deeprock, sandstone) is broken off aslant at a free end (`TerrainPainter.Corners.cs`; 21:50: "Not as natural and rugged as it can and does on other corners ... Particularly the marble"). The top of a wall beside a front hangs over it a little (`TopBeside`).
- Grass on rock has a green of its own, deeper and bluer than the floor's, and hangs over the sides in blades (21:50: "gras especially on that corner can be more natural and look different than the floor grass to show depth better").
- **Show him finished states only**: he sees every picture that is opened, and half-done ones upset him ("this is also a very slow process").

Times are the owner's (Copenhagen), 28 December 2026.

- 15:59 "For the ores, I want them 1) where they are in wall blocks to show visually! Should be able to see from all sides, ie also top and 2) nubbins in caverns (see core keeper)"
- 16:00 "TBD if ores are "in" other blocks (walls) or their own blocks you can find in clusters etc. (more terraria style) can you ultrathink and show me both options?"
- Sent at 16:11: `1-ore-three-ways.png`, `2-ore-close-up.png`, `3-ore-in-other-rocks.png` (`tools/mockups/ores.py`): the same cave, the game's own ground and walls, with A ore in the rock's own blocks, B blocks of its own in clusters, C both, the cluster its own blocks and thin veins of it in the rock round it. The lead's own choice: C.
  - How it is made: nuggets sculpted (`lump`: copper in grapes, tin in cubes, iron with edges), laid by the tile alone, the largest first, on front and top, none over the edge between the two; the joints of the rock filled with metal; into the dark a little farther than the rock is seen. The lumps on the floor are one skin (`nub`).
- Sent at 16:45: `6-following-a-vein.mp4` (the same dig all three ways, a block at a time: every block that goes shows what is behind it), `4-furnaces-and-anvils.png`, `5-furnaces-at-work.mp4` (`tools/mockups/smithy.py`): furnaces 1 field stone, 2 clay, 3 an open bowl with a gutter and moulds; anvils 4 bronze on a stump, 5 a basalt column, 6 a boulder with a copper plate. The lead's own choice: 3.
- 17:02 "Furnace 3 / Anvil work with 4 but better. / For the ores.. I think I like it in the Blocks! But we have to model it better visually. Don't quite like this.. aaaand, the torch shows above the tile below it? When it should be half hidden. / Let's give the ores in blocks another spin! Maybe smaller nubs? More lodged into it and less poking out? Give me 5 options. / Nubbins on the ground can also look better! Iterate a ton on those"
  - So: **ore lies in the rock's own blocks (A)**, no block of its own; **furnace 3** (the open bowl with its gutter and moulds) as it is; the anvil on the stump, better.
  - The torch: the mock-up had it wrong, the game has it right (`tests/Game/BehindWallsTests.cs`, `build/shots/behind/`). `ores.py` cuts what stands by the wall before it from now on.
- 17:25, of a sheet of lumps he saw while they were being drawn: "Important for the nobbins on the ground - they are lodged into the ground and rise naturally with a "breakup" from the ground! / For example i like this version best, but maybe some more stone in there." The version: copper grown in round lumps run together, green (what time puts on copper) in the hollows between them, a few stones of the land at its foot.
- Sent at 17:34: `8-ore-in-the-blocks-close.png`, `9-ore-in-the-blocks-cave.png` (five ways: 1 small nubs close together, 2 nuggets wedged between the stones, 3 run into the cracks, 4 cut flush, 5 broken up in small stones; the lead's own choice: 2) and `10-lumps-on-the-floor.png` (copper lumps with stones among them, the floor's slabs lifted and split round them; tin in pale blocks).
  - What was learnt on the way: metal must never lie *over* the joints between the rock's stones, or it looks glued on; it is in the stones or in the joints. The rock's lip shades its upper left side and is lit on the other. What lies at the brim of a block goes over it, and is brightest there. Green in the hollows ties wall and lump together and says copper from far off.
- Sent at 17:37: `11-furnace-and-anvil-at-work.mp4`, `12-anvil-close-up.png` (the anvil redone: a flat face, a horn, a waist, on a cut stump in the browns of the owner's own stumps; the corner of a cave with furnace 3, the anvil, lumps, and number 2 in the walls).
- 17:39 "Love it! Maybe give the ores more of a "white star" little sheen like we did marble. Abd tge ub wakks we beed ti vetter be able to differentiate top vs side of wall with ores. visually. Think lighting, angle, etc. Looks a little muddy now! And actually, both furnace and anvil need to fit within one tile, so redo furnace"
  - So: the lumps and the corner as shown are liked; stars on ore as on marble; ore on a wall's top told apart from ore on its front by light and by angle; **furnace and anvil one tile each**. No number was named for the walls: the lead goes on with 2, which is in the film he loved, and told him so.
- Sent at 17:45: `13-top-and-side.png`, `14-one-tile-each.png`, `11-furnace-and-anvil-at-work.mp4` (new): stars on ore as on marble; on an ore block's top the rock is lighter (1.20) and the ore flat and bright, on its front the rock darker (0.88) and the ore taller, green tears on the front alone, nothing over the brim; furnace 3 on one tile (the bowl as broad as the tile, a thread of metal into one mould, fire between the stones), the anvil on one tile. The lead starts building on these.
## 28 December 2026, 17:55 to 18:25: the owner on the film, and into the game

- 17:55 (with a picture of the rock that stands alone, its top circled): "This is amazing! Although the animation for the furnace is not "circular" but has a hard reset. Also love the rest, but still a little difficult to tell top of wall apart from side? Is there a way to make that clearer?
  Maybe goes beyond just the ores not sure? Either way, I think we can make the anvil a tad better looking as well! then its really good!"
- 18:14, of the new walls, whose small rocks showed all of their top: "Love the direction and new drawing etc. but still want to keep the black ridge on top - seems like you worked with such iteration too? Finalize that".

What came of it (all in the game's own painter, so for all plain rock; slate, deeprock, marble and sandstone are as they were):

- **Why one could not tell them apart**: the stones of a top and the lumps of a front had almost the same tone (87 against 80 for stone). Now a top is 1.6 to 1.9 times as light as its front, the edge between them is uneven (each stone hangs over by a pixel, or two, or not at all) and lit, and the front is in
  its shade for two or three pixels (`TerrainPainter.Faces.cs`, `Hangs`; `WallLook.Lip`). The black in the middle of a top stays as it always was: that is the owner's word, twice now (decision 0023, and this).
- **The furnace's fire**: the skin on the melt turned by less than a full turn in a loop, so it jumped back (a step of 6.7 where the others were 1.2). Now every place of it swings about its own middle (`firstsmithy.py`, `melt`), and the last picture leads into the first.
- **The anvil**: bronze and cut wood had one hue, so they ran together, and it looked like a bird's head. Now duller, paler wood under it, a flat face whose edges catch the light, a horn a little lower than the face, a narrow neck, feet that show.
- Learnt: a thing small enough to stand on one tile is read by its flat surfaces: one tone to each, and light along the edges.

## 28 December 2026, 18:34 to 19:20: walls with depth, and light that knows which way a pixel faces

The owner, in order:

- 18:34 (our block with its top left corner circled, and a picture of another game): "This corner blends too much into ground ruining depth perception. Lets make sure that cant happen. / Think nubbins also blend too much into grounbd? / Also, let's make the rock wall a tad more 3D like inspiration image. Also notice, there can easily be rock walls where there is dirt ground.. And rock ores with copper nubbims etc. I think this creates much more variation! / I do, also think we can still make it easier to see and understand depth and height perception of orus walls. Please see reference image! Not sure if it is lighting, shading, etc. Please analyze, evaluate, research, and iterate and show me current vs. some new options!"
- 18:35 (a second picture): "Because the reference doesn't even have those hard outlines and still its easy to see."
- 18:37 "Maybe for the light, we update the engine entirely? So torches etc. make that dynamic 3d lighting? Maybe blocks etc. are in the engine understood as 3d? Not sure, let's analyze what makes sense!!"
- 18:39 "some of our walls still look at bit flat compared to reference - especially the rocks and dirt I think I also suggest we generally make walls a tiny bit taller than they are here! And then the area you can see on top slightly smaller"
- 18:40 "show me before after of overhauled walls! We can revise nad update engine to make the game and blocks more ACTUAL 3D if needed. as long as game still is efficient and optimal etc. Could maybe also helpt with e.g., snow and ashe landing on player etc."
- 18:44 "Research other engine structured too such as actual 3d but shown i 2.5d etc. ... what is scalable, robust and can also work with other mechanics later! But still keeping it simple and scalable"
- 19:03 (a picture, the dark ring round the walls circled): "seems like the walls are "radiating" shadows? this doesnt seem like or like the reference? Did you actually consider the 3d option or what happened here?"
- 19:12, of the film with today's light, the first try and a true 3D light under each other: "both are for sure better than today! I think the art of "first try" is for sure better than real 3D light... There is a world where we go with the "first try" version due to the charm of the style"
- 19:17, of the first try and the first try's look over true 3D shadows: "What are the benefts of each? Because I like first try the most still"

**Chosen: the first try.** What it is, and what was found on the way:

- Measured on both pictures: a floor is some three times as light as anything on the rock, and a top goes black almost at once; there is no outline. In ours the edge of a top was exactly as light as the floor beside it (108 against 107): that was the corner. So: rock dark, floor light, everywhere; no line drawn round anything.
- A front 20 pixels high instead of 16, the top above it 4 instead of 8: as high in all as before, so nothing more is hidden behind a wall and nothing else in the game moves.
- Every pixel of a wall knows which way it faces and how shut in it is; the light of a place has a direction. A stone's tone is set in flat steps by both. (Smooth shading of the same stones looked like a render: he saw that at once.)
- **Nothing darkens the floor but the light itself**, and a thin line where a wall meets it: a soft shade painted round every wall "radiated".
- Each rock has a shape of its own: stone broken blocks with ledges, dirt crumbled earth with clods and stones in it, mossy rock boulders with moss over their brim, rimstone dripped folds, basalt sharp and dark.
- How others do it (read, not copied): flat pictures with a map of which way each pixel faces (most), a world of 3D models seen from a fixed angle (one, whose makers found the modelling the hard part), sprites laid out in 3D. Ours are made by code from shapes, so what they face is known without drawing it again.
- A true 3D light by the pixel was built and timed too (C#, one core of a slow machine: 0.2 ms a lamp at 640 by 360); kept in mind for single great moments. What was chosen works light out every four pixels and is about the same however many torches there are.

Sent: `17-light-now-and-new.mp4`, `18-today-first-try-real-3d.mp4`, `19-first-try-and-both-together.mp4`, `20-stone-today-and-new.png`, `21-dirt-today-and-new.png`, `22-five-rocks.png`, `23-by-day.png`. The lab they were made in: `tools/mockups/relief/`.


## 28 December 2026, 19:25 to 19:50: round two of the walls

- 19:25, of the five new rocks: "I like it but there is a consideration! Correct that some walls needes revampt! But they still have to fit with the flooring/ground, and they can't be "too" realistic. Still that charmy style from before a bit!"
- 19:26 "and for all but dirt and rockleverage old style a lot!!" So: stone and dirt have new shapes; mossy rock, rimstone, basalt and every other rock keep the old drawings, and get only the taller front, less top, and light from the side the torch is on (sheet `26-the-others-in-the-old-style.png`).
- 19:33, of three takes on each (A as he saw, B the same calmed down, C the old round stones with a body): "I like it but noine of them really stand nice on the ground? "merging" into it. Rock a dirt b still best..but try some versions where detail level tuned down just a tad to match floor etc. better"
- 19:34 "And let's finish lighting and new walls before proceeding to anything else so milestones reviews etc."
- 19:44, of `27` and `28`: "I think 2 for stone and 2 for dirt (although dont like this top nubbies for dirt). The last thing for calmer would be to reduce contrast a bit so the grooves seem a TAD less deep/dark vs. other facets. This is what makes it a bit "too realistic" so to speak. Those as well as light shoul have a little bit of a softer effect I think - matches flooring and soft floor grooved better"
- 19:47, of `30-softer-stone-and-dirt.png`: "Perfect! Revised versions are amazing for both! Now lodge the ores a bit more IN the stone. It sits too much as a plaster on top" and "Also torches way smaller actually".
- Sent at 19:58: `31-ore-in-the-stone.png` (ore in hollows) and `32-smaller-torches.png` (A half as tall, B tiny; the lead's own choice: A).

**What makes rock stand in the ground** (measured on his second reference: a front 20 to 30 light, the floor before it 31, 39, 47, 53, 60, 66, 75 going out from its foot, a pixel a step):

- its foot is no line: each block goes its own depth into the ground, by some two pixels, and its lower corners are off;
- the floor before it, and only before it, gets darker toward it over six pixels, in steps; no ring round it, no line along it;
- the rock is well darker than the floor also beside a torch: its lit sides no lighter than the floor, its middle two thirds of it;
- a stone here and there sits half sunk before it.

**What makes it calm**: grooves half as light as the stone's face and not black, the shaded sides lifted, steps of a tenth, no single light pixels.


## 28 December 2026, 20:00 to 21:30: every other rock

- 20:00, of `31-ore-in-the-stone.png`: "Love the new ores. Ensure it fits to the natural grooves of eg. the stone. This is somewhat good in the seond picture! for lighting u asked something with before and after of sun with new lighting. Let me see". 20:01 "The grass is too light in the new - can you plaese soften a bit? and this seems like old foliage too?" 20:03 "Grass seems a bit too washed out in new still". So: under the open sky grass and plants keep their own colours to the tone; only walls, shades and the light's side change.
- 20:13: "All the old walls naturally have to be revised. We have landed stone and dirt relatively well! For the rest lets review and iterate together! Some of them: Basalt, slate were VERY good already (basically keep exactly.. art.. 3d feel.. - just taller), some need more tweaking." (This takes back 19:26 for the rocks that still had the old flat stones.)
- 20:27, of `33` and `34`: "Something with how much top you can see? Should match across different blocks! Middle between these and the new dirt/rock". So six pixels of top are seen of every rock (`Seen`), and the dark breaks off slab by slab the same way on all of them.

Sent: `33-only-taller-basalt-slate-deeprock.png`, `34-only-taller-sandstone-marble.png` (before and after, from the game), `35-the-same-top-on-every-rock.png` (from the game), and from the lab (`tools/mockups/relief/kinds.py`, `kinds.c`) three takes each of: `36` mossy rock, `37` rimstone, `38` the ash land's dark rock, `39` the coast's rock, `40` the rock under turf. The lead's own picks: 1, 1, 1, 2, 1. **His word is awaited.**

What each take is made of: `gen` 0 the masses of stone and earth with other numbers, 1 ledges (also rows of boulders), 2 dripstone, 3 lava in tongues; and a cover that lies along every line that looks up: moss, ash, turf (with blades), salt from the foot up; blades of grass over the foot where grass is before it.

## 28 December, 20:48 to 21:30

- The owner on the takes of 36 to 40: mossy rock 1; the ash land's dark rock 1 ("I love 1"); the coast 2 ("I love 2"); rock under turf: all three ("FUCKING LOVE all 3"), which stand nowhere in the world yet; rimstone "something like
  1 but better, more natural shapes". Sent since: 41 and 42 (every wall block), 43 (rimstone, A and B), 44 (basalt and slate).
- 20:53: "Overhaul slate, rimstone and basalt shading and deeprock and sandstone and marble a little bit. Just because many of the new ones are so good, I want these to keep up! For basalt, the darkness between should almost follow that
  6-edged shape a little bit and not straight line."
- 21:04, on 44: "Slate closer to old one with coloring and shape etc. can be much better". So slate is the old drawing again, in the game's own painter: longer plates, a head that steps, ends that break bed by bed, each plate told which
  way it faces; and painted as blue as it takes to be blue by torchlight, its floor with it.
- Deeprock, sandstone and marble keep their drawing; each piece now lies a little aslant and turns down at its edge (`RockSheet.Told.East`, `South`), deeprock's great plates break along flats.
- The light in the game (`LightField.Points.cs`, `LightStamp.Fine.cs`, `ReliefLight.cs`): four points a tile, each with the way its light comes from; walls lit pixel by pixel. A lamp's light is softened (`Soften`), and light keeps its
  hue where there is too much of it (`Clipped`), so two torches no longer make a yellow-green spot.
- Sent: 45 (slate), 46 (deeprock, sandstone), 47 (both marbles), before and now, from the game by torchlight (`ReliefTests.EveryRockByTorchlight`).

## 28 December, 21:30 to 22:00

- Every rock is in the game's painter in its new shape: `MassLook` (stone, dirt, Mossdeep's, the ash land's dark rock, the coast's, turf's), `DripLook` (rimstone, take A of picture 43 for now), `CobbleLook` (not used by a wall yet), `CoverLook`
  (moss, ash, turf that lie on rock, and the skirt of grass at any rock's foot in a meadow); basalt's columns take the light side by side and go dark a whole column at a time. The old flat lumps (`TerrainPainter.Faces.cs`) are gone.
- A lamp in a cave lights as in the mock-ups he chose (`LightField.Points.cs`): more light by a flame than a floor is painted for (`BlendMode.Overlight`, the pictures say half), the air about it a little blue, nothing pale burnt out (`Knee`, told by
  the mean of the ground, `TerrainLooks.BodyOf`; a wall pixel by pixel). Where there is daylight of any kind (`cave` is 0) light is as it was.
- The small torch (`torches.small`, exported), the flame in the hand and both glows smaller with it.
- Slate's colours once more, against the picture approved this morning (`3b-slate-wall-close-up`): deep blue by torchlight, floor and wall.
- Sent: 45 again, 48 and 49 (every rock, out of the game).
- To write anew: five wall tests taken out of `TerrainTests` (kept in /tmp/probe/TerrainTests.old.cs): dark within and lit beside open ground; a thin wall is seen whole; the black fades in by steps; a room's corner; two rocks meet.

## 28 December, 22:30 to midnight: every place looked at in the new light

- 22:47, on the new tops: "Much much better already! What is our next step? And how is this structured vs old setup? You mention something on per-frame array allocation etc? What is it that we are working on now and need for this to simply work in the game?" Told him: walls know which way they face, light knows where it comes from, put together each frame; what is left is a film, what it costs, the places that had
  not been looked at, the full tests; then the lumps, rock on dirt floors, and gear to choose from.
- 22:49: "Amazing! This is great! Then also show me videos from many different places in the game etc. to get a feel for the improved version!"

What was found by walking through 28 places before and now (`TourFilmTests.RoundTheWholeGame`, the old version in a checkout of its own), and mended:

- The far side of a wall two blocks thick was lit out in the dark, a bright strip with black before it. Light on a top now ends softly and round, a tile and a bit from the floor that gives it (`LightTops`, `Lend`), and a front's light fades over the top behind it (`Behind`).
- Halls of marble had the sun's hard shade in them. They have no sun; nor have a silver meadow or a lagoon (`SunOn`).
- On sand rock's shade was grey and hard; it is the warm brown that everything on sand throws (`GroundLook.Sunless`), and there is no lit gap between rock and its shade.
- Pale rock had a dark line round its top on sand: its outermost pixel is hardly darker now.
- Upright stripes of light on marble by a torch close by: part of a front's light was the same all over a tile and jumped at the next. It runs evenly now (`Foot`).
- The tavern, the Blushgrove by day and evening, the temple, the keepers' house, the Starwell: as they should be, nothing to mend.

**A torch in hand that lights the way** is built and off (`Look.TorchInHand`): asked him, with the film that shows it.
- Sent: 54 (a torch past every rock, 66 s, close up), 55 (the caves), 56 (the harder rock), 57 (under the sky), 58 (where people live), all from the real game with sound.
- 23:36: "Yeah so this is fucking good, what is next?" Told him the order: the films, the last checks and the full tests, copper on the ground with stone walls on dirt floors, gear of copper and bronze to choose from, a film and a build.
- 23:40, of the torch in hand: "The thing is - light in hand makes sense - and I like the art and all.. but it puts the arm far out of the tile and often messes up in front of and behind walls etc.? I am not sure exactly how we solve for this. The character honestly feels a little large, but I love the style! I think we backlog this as next up after walls and lighting works".
  - So it stays off. Next up after walls and light: the torch held close, arm and flame inside the figure's own tile; and the figure carved a little smaller from the same sculpture, both shown beside today's first.

## 28 December, 23:47: what he saw in the films

"Alright amazing progress! Three initial things:

1) sometimes you can see tops of walls behind the current wall? Even when you shouldn't be able to see that room?
2) something with the pickaxe swing animation looks off?
3) something with what is shown on front? I think we need to make sure foliage always is at the very bottom of its tile - if it is standing tall at least? There is this issue now where character is both further down (feet) yet still behind?

Also, can you give all shrubs etc. a nice shake when player walks through? Analyze core keeper - they also have it! Also trees and flowers need to move just a little bit in the wind to make it feel more alive.

I suggest we manage those, then redo character a tad slimmer and smaller"

With two pictures: a faint strip of top on the far side of rock two tiles thick, out in the black; and the explorer at the lagoon, his feet lower than a fern's foot and yet behind it.

So the order is: these three, then plants that shake and move in the wind, then the character slimmer and smaller (with the torch in hand); the lumps and the gear after that.

### Done of it, 29 December

- Rock two tiles broad is lit from this side alone (0190; `LightTests.TheFarEdgeOfRockTwoTilesBroadStaysDark`, every rock).
- The pick's stroke (0193), all four ways; the bug to the west was every tool's.
- What one walks through stands on the bottom row of its tile (0191).
- Plants that give way and swing back, wind in grass, flowers and trees (0192). A leap in the wind after hours of play was found by its test and is gone.
- The full run at dd5fd2d (1,109 tests) found ten to mend, all mended: four of the golden worlds (pinned anew at version 260, with letters for ore and lumps), the coast's rock with copper in its seams, the grounds by a wall, what lies in a wall's shade, the console's names; and two that were faults: a lump could stand on the end of a way (they keep off the line of every way now), and a chunk planned plots in its own turn to look for lumps (`Plots.For` asks for them ahead).

## 29 December, 00:56: after film 59 (digging, and walks among plants)

"Very good progress! 3 minor things:

Can picking/hacking up and down not be more that direction pickaxes instead of sideways pickaxe? Like overhead?

Some weird shadows with sharp pixels etc. under trees? They should go?

Remove trunk after felling tree

Berry bushes and that similar bush are outdated visually. Remove for now."

00:58: "Doesn’t have to be both hands - likely just one? I just wanted narrow side and that angle you know?"

00:58, with a crop of film 59 (the forest path): "And for tree shade see reference for what u don’t like": under each tree the jagged dark-green patch, and south-east of it the dark shade with flecks of sun and checked edges, on the grass and on the path.

01:03: "Great! I am going to bed now! Please fix the agreed, suggest the new character designs, then proceed with the next task! Have a summary and progress status and questions/decisions/options ready for me by 07.00 in the morning"

01:04: "Amazing! If you have time continue with what is after that as well! Include in summary if that is the case of course"

01:05: "But don’t rush anything! Take your time! Quality is better"

### Done of it by the morning of 29 December

- The four fixes (0193 amended, 0194) and more mixing of rock and floor are on `m26-metal`, which is pull request 30 (draft): every test passed on Linux and on Windows, and both builds are its artifacts.
- **The explorer in three sizes** (0195): `m26-figure` has the second, whole and tested.
- **What is worn and swung of copper and bronze** (0196): `m26-gear`, on top of both, has all of it in the game, to be tried on: six sets of three pieces, sixteen weapons, what a whole set gives, the bag's pictures, recipes, tests.
- Sent to him: 60 and 61 (sizes), 62 and 63 (lumps, three ways), 64 (mixing), 65 and 66 (the sets, three ways each), 67 (weapons), 68 to 71 (the next step), 72 (film of the four fixes), 73 (film: the six sets worn), 74 (film: how each weapon fights, and what a whole set gives), 75 (all of it in the bag).

### Once he has chosen

1. **Size.** The second: merge `m26-figure`. Another: its numbers are in decision 0195; the figure with all the gear is written out at every size already (`EXPLORER="size=…" INTO=… python3 -W ignore tools/mockups/export_figure.py` takes two minutes, the sculptures are kept under `build/sculpt/seen`), then `FigureArt`'s frame, `Lab.cs`'s bounds and `tests/Golden/figures.txt` go with it.
2. **Lumps**: `LUMPS=clear|boulder|heap python3 -W ignore tools/mockups/export_ores.py ores`.
3. **Sets and sword**: take the ones he did not choose out of `metalgear.py` (`HATS`, `E.LAYERS`, `E.SETS`), `FigureWears.cs`, `Items.cs` and `Items.Metal.cs` (their numbers close up), `Recipes.Metal.cs`, `ItemArt.cs`, `gearbag.py`, `export_arms.py` and `ToolArt.cs` (the kinds count in the order of `Items.Arm`), `ArmsTests`; write the figure out again; merge into `m26-metal`; every test; film it from ore to sword.

## 29 December, 05:46: the night's work sent

Sent in order, pictures 60 to 79, with nine choices on one page (`79-what-to-choose-on-one-page.png`, `what I would take` in yellow frames): 1 the explorer's size (2), 2 lumps (2, a rock with a vein), 3 the Miner's set (A), 4 the Guard's (B), 5 the sword (A), 6 the torch seen in the hand (yes), 7 the four small things of decision 0197 (yes), 8 walls under turf (earth round meadows, cobbles round groves and ponds, blocks along valleys), 9 the Knight's set (A). Beside those: do the weapons fight the way he likes; a bellows beside the furnace in place of a new one; and whether to merge pull request 29.

- On `m26-metal` (draft pull request 30, green on both systems at 7f40b31) since the first push: moss goes on where loam meets the lagoon's black sand.
- On this branch: everything proposed. Every test but one passes (1129 of 1130): `/give mo…` completes to the mole cap too, which goes or stays with his choice.
- Every pair of grounds that meets in three worlds was looked at (a sheet of each), and every tile's edge in them searched for cuts along the tiles: none is left.
- The figure with all of the gear is written out at every size, in `/tmp/probe/fig/` (`gear3.g.cs` for size 2, `gear-size0`, `1` and `3`), if that machine is still there; else `EXPLORER="…" python3 -W ignore tools/mockups/export_figure.py` with the numbers of decision 0195.

## 29 December, 09:13: the owner on the night's work

"This is really good progress!!

1. Go with the second smallest character design
2. I agree with he look of holes in the ground suggested edges and loose stones in slate
3. Crystals in deeprock can look much better, more varied, more lodged in and 3d almost
4. I want trees etc. to just have regular transparency when behind them instead of this pixel stuff
5. Bow animation is off and backwards
6. Ore nubbins on the ground are good but can be better! See other rocks on the ground and boulders at the beach! Catch a nice 3d look and exciting to find them!"

With pictures: 77 (the small things); the gems of 68; a frame of 72 where the explorer stands behind a birch whose crown is dots; way 1 of the lumps ("as now, darker stones"); film 74 at the bow, the body turned to the west and the bow to the east; size 2. And: "Then we go to the jewelry and armors after - let me know once we are there".

- 1 and 2 are in (0195 and 0197 accepted).

## 29 December, 09:22 to 10:20: the six points

- **Bow** (0198; "New bow animation good! ... Have string stretch more and wood only a tiny bit", 09:22): done, `80-the-bow-and-the-trees.mp4`.
- **See-through trees** (0199; 09:40: "Also transparent trunk - just whole tree - looks better"): done, the whole of whatever is taller than the player, not trees alone.
- **Lumps of ore** (0200, proposed): made anew as rocks (`orerocks.py`), then smaller, lower and calmer at his word (10:21), shown in `81-ore-on-the-floor-as-rocks.png`; accepted at 10:43 ("This is really good!"). In this branch.
- **Crystals in deeprock**: drawn anew (`82-gems-in-deeprock.png`), only drawn: they come with the next step (`docs/work/m27-ores`).
- Then jewelry and armour, as he said: "let me know once we are there".

## Armour and rings, his word of 29 December, 10:43

- "why the animal heads hahah.. it's fucking great for unique armors and boss drops etc. leather armors, etc. but metal should just be the basic baseline of armor progression! And then I want it to be more visually clear! Cover the character better, incl arms and legs etc." (with two pictures of another game's armour, for study only).
  So **metal is plain**: copper, bronze, iron, steel, from head to foot (`tools/mockups/plate.py`; `83-metal-armour-the-four-metals.png`, and three helmets to choose from for each, `84-metal-armour-three-helmets-each.png`). The mole, the owl, the bear, the lamp, the candle and the tower stay in `metalgear.py` for unique armour, leather and what bosses leave.
  A whole set of plain metal gives a little more armour and nothing else (asked, not answered); what is special is kept for the unique ones.
- "For rings it is mostly the stats. I want them to be a tad more useful.. buff magical damage, melee, ranged, mana regen, hp regen, etc.": one number a ring, stronger by the metal of the band (`tools/mockups/jewels.py`, `85-rings-and-what-they-give.png`): ruby melee, emerald ranged, amethyst magic (10, 15, 20, 25 %), topaz hits that count double (8 to 20 %), aquamarine a heart every 20 to 10 s, sapphire Glow 25 to 70 % faster, moonstone 1 to 3 hearts.
  Worked out from the game's own numbers (fourteen creatures, seven weapons): +10 % saves some 5 to 11 % of the blows, +20 % some 14 to 20 %, +25 % some 17 to 23 %. Asked: whether rings get two slots of their own.

## 29 December, 10:58 to 11:20: chosen, and in the game

- "This is great! I think for the armors I generally like c the most." So the third helmet of each metal. Copper and bronze are in the game (`87-copper-and-bronze-armour-in-the-game.mp4`), iron and steel wait for their ores; the older six sets are out of it (they were whole at 1fe186d). Swords: the leaf (A) for copper and bronze, the broad one and the hook are out; he has not said a word of them.
- "For the rings. I like them, but perspective is weird. Seems like ring I facing away (top further away than bottom - you can see inside - but gem is facing the player?) Let's give these another round! And they should be cut gemstones in the ring - not wild like amethyst": drawn anew, band and stone seen from one spot, every stone cut and held by two claws (`85-rings-and-what-they-give.png`, second round).
- 11:11: "Can leg piece icons be more front view? Iterate on that": the leggings in the bag are drawn straight from the front (`86-armour-in-the-bag.png`).

## 29 December, 11:30 to 12:36: a wall is tall

- 11:30, of digging to a side: "There is something with the pick sometimes hiding behind block when mining sideways. Think it should amost always be on top?"; 11:58, of the pick drawn over the rock: "pickaxe above walls now looks like you are above them ruining depth a bit.. What are some other alternativs?"; 12:11, of
  four ways (`91`, `92`): "the wall should be relatively tall so to speak? So maybe it is behind the wall, but just the tip". So decision 0201 (`93-mining-sideways-only-the-tip-goes-in.mp4`); 12:36: "Looks great! Let's run with this!"
- The same morning, of coal, iron and lodestone on the floor for the step after (`90`): "This is good!" (`docs/work/m27-ores/`).
- 12:37: "there were also these grass covered walls that looked amazing of different sorts! We have to remember those as well": they stand in the world from milestone 27 on (decision 0202).
