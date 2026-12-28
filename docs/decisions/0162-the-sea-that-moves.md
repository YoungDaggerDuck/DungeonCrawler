# 0162: The sea as water that moves

Status: accepted; the look is the owner's choice of 27 December 2026 ("mix between clear lagoon and rolling surf"; where the world ends, "Dark deep (but of course more tile-focused than mock-up)") and still his to judge in the game. Date: 27 December 2026. Builds on 0128 (water that moves), 0130 (the hidden beach's surf) and 0161 (the sea's kinds); adds to 0075 (ambient sound) and 0151 (nothing comes into view all at once).

## Context

The island's sea was six grounds in flat tones (0161). The look the owner chose is the fourth of `tools/mockups/coast.py`: clear shallows over pale sand with weed, shells and stars on the bed, lines of surf coming in, a shelf that goes down in two steps to a bluer deep with a long swell, and three kinds of dark where the world ends.

The game's waters that move (`OpenWater`, 0128) are each one whole body, at most 120 tiles across, kept in arrays as large as the body; and the hidden beach's surf (0130) runs up the land north of it, counted by the column. A sea goes on past any window, and its shore faces every way.

## Decision

**An open sea is drawn by `OpenSea`** (`Rendering/Sea/`), the client's alone: nothing of it is saved, hashed or decides anything. It is kept by the chunk as it lies still (`SeaChunk`) and painted a window at a time. Its numbers are a `SeaLook` (`TerrainLooks.HomeWater` for the island's): the grounds it is made of from the shore out, its twelve tones, its bed, its surf.

**As it lies still, by the chunk.** A chunk reads the tiles ten past its own and holds for each of its pixels:

- *How far it lies from the shore.* The shore is the terrain painter's own rounding of the tiles (`TerrainPainter.RoundSea`: `RoundShore` at the tight reach of 0108, with rock that stands in the sea taken for the water it stands in), so what is water to the eye is water to the feet: of 876 tiles of sea on seed 1's strand the least is 71% water, and of 2,845 of land the most 7% (`SeaTests`). Near the shore the distance is counted pixel by pixel (1 across, 1.4 corner to corner, as every water's); past 26 pixels it eases into the tiles' own count, which reaches nine tiles and a half.
- *The still water's colour.* The bed is the strand's sand going on under the water, with weed in beds that lean, the game's shells and two sea stars of the mock-up's one tile in five, stones at the foot of rock, and a bar of pale sand here and there along the shore. The depth is 0.02 at the shore to 0.26 at 136 pixels out; it goes down to the shelf (0.60) in two steps, at 5 and 12 pixels past the line where the shelf's tiles begin, and to the deep (0.84) in two more. The tone is by the depth; how much of the bed is seen is in twelfths. Each of the three kinds of dark takes the water a third of the way to night, which keeps 0.16 of its light.
- *Where two kinds of sea meet* the line follows the tiles, its corners rounded by a bell six pixels broad, and wanders by a pixel or two, as the shore does: every kind is still a tile's own.
- *How open the sea is* (for the swell), *how near something stands in it* (for foam), and where the sea may run up the land: two tiles from the water, never onto or past a wall or a floor.

**A frame of it is by the clock and the place alone**, so the same sea is seen through any window (`SeaTests.TheSameSeaIsSeenThroughAnyWindow`: half a million pixels, none differing; `InSightTests` has the strand). Over the still water:

- a chop that crosses itself (`DeepWater.Chop`), the waves that come in to a shore (`OpenWater.Rollers`), and past the shallows a long swell of its own sheet. The last two come **from where the open sea lies**: each corner of a tile knows that way (away from the shore where it is near, away from the middle of the world where it is far), and a pixel has the two of eight ways nearest to it, each by its share, so the waves turn with the shore and no line shows where;
- the bed bent by whole pixels, a net of light on the bed of the shallows, the waves' light and shade in steps, the long swell's own long shade out at sea. The measures are the mock-up's (a lean of 1 is the open sea's on the whole);
- **the water's own tone by the wave's slope**: every pixel keeps the depth its tone was picked by (`SeaChunk.Tone`), and a side that leans to the light is a tone lighter, one that leans away a tone darker (`SeaLook.ToneBy`: the small waves' leaning in the shallows and on the shelf, the long swell's in the deep). It is what gives the mock-up's sea its shape, light patches on a rich blue, and the first build left it out: the still colour was only made a little lighter or darker, and the shelf lay flat and dull;
- **glints along a crest only**: a pixel that leans far enough to the light glints if it is the highest along the line its water slopes by (across, down, or either way aslant: `OpenSea.Tops`), so the lines are thin and run with the waves whichever way the sea lies, and make no lattice; fewer in the dark, none in the night. A white cap is a line along the edge of the long swell's steepest water that faces the open sea, with a lace of foam behind it;
- **the surf, as the hidden beach's, for a shore that runs any way**: a wave comes up the land in two seconds and runs back in four, a second and lower one between; where one has been the land is wet and dries from the top (worked out from the clock, with nothing kept); lines of foam roll in from 118 pixels out. Where a wave is in its coming and going differs softly along any shore (two fields that cross), and what is said of a line along the shore is said of the foot of each place on it, so a line of foam keeps its shape as it comes in.

**What stands in it.** Under boards the sea is not painted (they lie in the ground's picture). Under rock it is, and the rock's own picture is over it; the sea breaks white at the foot of both, lifting and falling, shades the water down and to the right of rock, and holds a rock's dark picture for twelve pixels below its foot.

**Whoever stands in the shallows wades** (`Mover.Sunk`, `Scene.Wades`): a row of their picture under the water for each three pixels out from the shore, four at the most (to the shins), standing two pixels lower, with no shadow; those rows are not drawn with them but seen in the water, bent as the bed is (`OpenSea.Sink`), and rings go out from them. Creatures wade too, a quarter of their height at the most. On boards nobody wades.

**Its sounds.** The sea's tiles are of a family of their own, `sea`: a step in the shallows is `step.wade`, and the sea gives `wash.surf` of itself (a wave on the shore every 2.4 to 4.2 seconds, full at 90 tiles within hearing, two voices). The ambience may hold 9 of the mixer's voices now, not 7 (0075). The sea no longer laps as still water does.

**Its colours are the mock-up's on the screen.** The tones are the mock-up's own (the mean of its first two waters), but the owner chose them as they looked under the mock-up's light, which was brighter and whiter than the game's day (and a light in the game only ever takes away). So two things were needed to bring the game's sea to what was chosen: the sea is painted lighter than its tones from some way out (`SeaLook.Lift`, a tenth, a little more of it blue), and **the island's coast has a day of its own** (`Daylight.OnCoast`, laid by `LightField` on every ground `Tiles.IsCoast` names, the strand and every kind of sea): there is no rock far overhead, so the day is whole and nearly white (the meadow's is warm, and has a standing shade as of leaves far above), a cloud's shadow passes in broad pools twelve tiles across that take up to 18 %, a little cool, and under the rock at a beach's back the shade is the rock's, cool and deep, not the green of leaves. Measured on the screen after it: the shelf (25 to 31, 86 to 102, 126 to 145) under cloud and in the sun, the mock-up's (30, 99, 141); before it (28, 89, 117). `DaylightTests.TheCoastsDayIsTheWholeSkys` holds the day.

What lies on the bed lies by handfuls (`SeaLook.Handfuls`): in two squares of five, of three tiles by three, every other tile has a shell, a stone or a star, and elsewhere one tile in fifteen.

**It is there before it can be seen, and costs little.** Chunks within `Rings.Ready` of the player are made two steps a frame, a chunk in some fourteen steps, and let go past four chunks (a chunk with sea in it holds some 700 KB); one that is in sight and not made (a leap) is made at once. On a walk of 53 tiles along seed 1's shore 22 chunks were made, none in sight. It is painted 20 times a second; where frames come faster than that a painting is spread over two, the leaning of the waves in one and the colours in the next. On the machine the tests run on, a window of 427 by 240 takes 6.1 ms a painting on the strand and 9.4 ms where it is all water, some 5.5 ms in one frame (the hidden beach's sea, which is painted 30 times a second, takes 8 to 17 there). A frame makes nothing new.

**A change of tiles**: a wall or a floor changed makes the bed of the chunks it stands in or beside again, their shore kept; a ground changed makes every chunk that reads so far again. A chunk made while one beside it was not in the world is made again when that one comes.

`Overview.Paint` draws the sea too, so the art lab's sheets and every still of the world have it.

## Consequences

- From the shallows' edge a window shows the shelf and, across, the deep: the three kinds of dark begin 26 tiles from the shore, and are seen only in the broadest windows and on the map until there is something to go out on.
- A rocky shore is the land's cave meeting the water, dark as a cave is but for the day that falls in from the sea. Rock that stands in the sea, pockets of sand, and what the sea brought (the owner: "Maybe some chests and other cool finds too!") are the next step, in generation.
- Nothing of the shore is seen upside down in the sea but rock's dark picture, and nobody who moves is: a pool mirrors, the sea does not.
- The wash that is heard is not in time with the wave that is seen.
- Rings go out from where somebody stands in the water, and are with them as they walk; there is no wake.
- The hidden beach keeps its own sea (0130): another picture of the same water, by the older way.
