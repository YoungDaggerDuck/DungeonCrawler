# Milestone 16: what the owner judges

Each item below is a picture or a sound, with a question. Nothing here holds the work up: every look, sound and
number is a first try. Each is held to the rules and changes with a line of a table.

- Pictures are under `docs/shots/places/`.
- Sounds are made by the tests under `build/sounds/`; CI keeps them as the artifact `sounds`.

**To try it in the game:**
- Begin a new world (worlds of earlier versions are refused).
- In the chat, `/go glade` takes you to the first area's glade; `/go meadow`, `/go grove`, `/go skywell` and
  `/go pond` take you to the nearest of each.
- `/felt` says which place is felt where you stand.
- Critters come two minutes into a world.
- `/time pass 10m` lets picked flowers and gathered trees come back.

**The questions, all at once:**
1. Does walking out from under the rock feel like going outside, and walking back like going under again?
2. Is a meadow bright, open and alive enough: its grass, its lone trees, boulders, bushes and tall grass?
3. How should a place under the sky end: with the fringe, black tops, or turfed rock?
4. Are the trees right: the blossom tree, the tree in leaf, the greatfern? Should their crowns sway, and are they the
   right size beside a figure?
5. Does the skywell read as an oasis?
6. How bright should the day be, how blue under the rim, and how strong the cloud shadow?
7. Is the wind too loud or too quiet under the song? Do the birds sound like birds?
8. Does the song of daylight sound like being outside, and does it sit beside the cave's song as one world?
9. Is a pond's light enough to find it by, and does its water read as water?
10. Are the names right?
11. Are the places the right size, and do they come often enough?
12. Are the critters easy enough to see, and are there too many or too few?
13. Does the mudhop's croak sound like a small frog?
14. Are the regrowth times right? Should a tree ever give wood?

## Going out and coming back under

The owner's words: "some places like groves, meadows, etc. should almost feel like you got outside! And the above then
maybe back 'under ground' feel!"

**The film.** `docs/shots/places/walk-film.png` is a frame every third of a second; the frames are in
`build/shots/places/walk/` when the tests run.
- It walks from the cave into the nearest meadow of seed 2 by one door, to the middle, and out by the other.
- The walk begins where the meadow is still off the screen, and ends where it is out of sight again.
- Its sound is `build/sounds/places/walk.wav`.

**What it shows and sounds like:**
- Stood a moment where the walk begins, the wind is heard from the side the meadow is on, before it is seen.
- Going in, the fringe of grass lights over six tiles. About a tile and a half into the day the name (Brightlea)
  shows and the song turns to daylight's.
- Going out, the wind falls behind on the meadow's side and the light narrows to what the player carries. About
  seven to nine tiles on, the cave's name and song come back.

**Question 1:** Does walking out from under the rock feel like going outside, and walking back feel like going under
again?

## The meadow

**The pictures:**
- `docs/shots/places/meadow-alive.png`: in a meadow by its motewings.
- `meadow-screen.png`: a screen at the middle of a meadow.
- `meadow-north-rim.png`: the rays of the day at its north rim.
- `standing.png`: what stands in a meadow, beside a figure and the reeds.

**What is in it:**
- Grass under the sky, with long soft swaths, blades, tall tufts, clover and a stone here and there.
- Flowers in three colours, in full warm day, with cloud shadow drifting over them.
- Since the review, a few things stand on it, far apart, so that it reads as open land and not a lawn:
  - a lone tree in leaf, or two;
  - one to three boulders;
  - a few low bushes, which shots fly over;
  - clumps of tall grass, which a figure walks through.
- A lone tree rustles, and a bird sings in it.

**Question 2:** Is it bright, open and alive enough? Is the grass rich enough without being busy, and are the
standing things too many or too few?

## How a place under the sky ends

`docs/shots/places/place-edges.png` shows a meadow's north edge and its middle three ways, beside references 02 and 05.

- **A fringe** (the game's now): three tiles of grass. The day falls off over it and the rock beyond stands unlit, so
  the brightest thing in the game never stands beside the blackest.
- **Black tops:** the sky runs to the rock. The rock's faces are lit in the sun and its tops are black beyond half a
  tile, as everywhere in the cave.
- **Turfed rock:** a band of rock with turf on its top runs round the sky.

Each is one line of the meadow's definition. Choosing black tops or turfed rock reopens bays along the outline: the
fringe is the open ground round a place, and without it a round place meets the cave only where the bays reach.

**Question 3:** Which ending do you want: the fringe, black tops, or turfed rock?

## Trees

**The pictures:**
- `docs/shots/places/trees.png`:
  - the blossom tree and the tree in leaf, each in its three designs and three frames of sway;
  - the bare tree a blossom tree becomes when its blossoms are gathered;
  - the greatfern.
- `standing.png`: each tree beside a figure.
- `tree-grove.png`: a blossom tree in a meadow under the day.
- `petals.png`: petals falling.
- `tree-behind.png`: a figure behind a crown.

**What changed:**
- A tree is about two figures across and one and three quarters high.
- A crown sways a pixel either way, out of step with its neighbours. One line holds it still.
- Since the review, every design is a third of a grove, and the third design no longer shows a gap.
- The greatfern was redrawn: a bending scaled trunk and unequal arching fronds, lit from the upper left, a figure and
  three quarters high. Before, it was even halves, lower than the reeds.

**Question 4:** Are the trees right? Should the crowns sway, and are the trees the right size beside a figure?

## The skywell, the oasis

`docs/shots/places/artlab-places.png` holds the skywell lit as the game lights it.

- A round spring of clear water lies under the opening of the sky.
- Round it is a rim of pale silt, grown with fanleaves (its own plant) and reeds.
- Greatferns stand round that on the grass, in a pool of daylight in the dark of cinderways.

**Question 5:** Does it read as an oasis?

## The day

**The pictures:**
- `meadow-screen.png`: the middle of a meadow.
- `meadow-north-rim.png`: a meadow's north rim.
- `artlab-places.png`: every place, lit.

**How it is lit:**
- Full day is a warm white.
- Under the rim of an opening the day is a cool blue at about a third of full day.
- A slow cloud shadow takes up to a seventh of the day away as it passes.
- Round an opening the day falls off by half a tile at a time, for three tiles.
- Since the review, places are lit round, never as diamonds.

**Question 6:** Is the day bright enough, is the blue under the rim right, and is the cloud shadow too strong or too
faint?

## How places sound

There are ten seconds stood in each place, at the default volumes:
- `build/sounds/places/meadow.wav`: daylight's song, wind over the grass, birds far off.
- `grove.wav`: the same, with leaves rustling and a bird singing in the boughs.
- `skywell.wav`: wind, its spring lapping, and a mudhop calling.
- `pond.wav`: the cave's song, still water lapping, and two mudhops calling. A pond lies in the dark.

Each sound comes now and then. It comes less often and more faintly as fewer of its tiles are near.

**Question 7:** Is the wind too loud or too quiet under the song? Do the birds sound like birds?

## The song of daylight

`build/sounds/music/daylight.wav` is in F major, the relative of the cave's D minor, at the cave's 70 beats a minute.
So the change is one of light, not of key or pulse. It is a flute over a plucked string, a pad and a bass, 16 bars long.

**Question 8:** Does it sound like being outside, and does it sit beside the cave's song as one world?

## The pond

**The pictures:**
- `docs/shots/places/pond-screen.png`: a pond, still water in the dark of the cave.
- `lily.png`: a pale lily lighting the water round it, its small glow over it.
- `pond-alive.png`: a pond's bank, its mudhops' pale eyes catching the light.

The water is painted by how far it lies from its bank: a wet line, pale shallows, its body, and a deeper tone further
out.

**Question 9:** Is the pond's light enough to find it by, and does the water read as water?

## Names

The name of a place is shown at the top as you walk into it. Each name is one word of a table, and is yours to change.

**The places:**
- The meadow is **Brightlea**.
- The glade of the first area is **Dayglade** to `/find`. It is felt and named as a meadow, so it too shows as
  Brightlea.
- The grove of blossom trees is **Blushgrove**.
- The sunlit pool in cinderways is **Skywell**.
- The pond in the dark is **Hushpool**.

**The critters and plants:**
- The critters are the **motewing**, a moth, and the **mudhop**, a small frog.
- The skywell's tree is the **greatfern**, and its plant at the water is the **fanleaf**.
- The meadow's tree is the **leaf tree**.
- The pond's light is the **pale lily**.
- What flowers and trees give is a **bloom** and a **blossom**.

**Question 10:** Are these the names you want?

## How big and how often

`docs/shots/places/artlab-places.png` shows the places beside each other.

**Sizes:**
- A meadow is about 42 by 25 tiles under the sky, or 47 to 53 by 31 to 35 with its fringe.
- A grove is 37 to 45 by 25 to 31 tiles.
- The glade is 25 to 31 by 21 to 25 tiles.
- A skywell is 19 to 26 tiles across.
- A pond is 11 to 21 tiles across.

**How often:**
- In 200 seeds, every first area had a glade and a pond.
- Past the first area, the mean world over 12 seeds holds 3.4 meadows, 3.8 groves, 8.9 ponds and 7.0 skywells.

**Question 11:** Are they the right size, and do they come often enough, or too often?

## Critters

**The pictures:**
- `docs/shots/places/critters.png`: eight times their size, the motewing (wings open and beaten up, from the front, the
  side and behind) and the mudhop.
- `meadow-alive.png` and `pond-alive.png`: as a window shows them.

**How they look:**
- The motewing hovers over its shadow and bobs, its wings beating.
- Since the review its wings are sky blue, so that over grass and white flowers it reads as alive.
- A mudhop hops as it goes.

**How they come:**
- They are harmless: nothing strikes them, they strike nothing, and they keep to their own ground.
- They come of themselves from two minutes into a world.
- Walking into a meadow, a window of 1920 by 1080 showed motewings about nine walks in ten, up to three or four at
  once.
- Arriving at a pond, it showed mudhops about nine walks in ten, one or two at once.
- A place keeps at most its share of them, over the whole of it: six wings at a meadow, five in a grove, three
  mudhops at a pond or a skywell. They go when the player is far away.

**Question 12:** Are they easy enough to see? Are there too many or too few? Should they be caught?

## The mudhop's call

`build/sounds/effects/call.mudhop-1.wav` to `-4.wav` are two low, buzzing croaks, the second higher, half a second in
all. Each mudhop within hearing calls once every 6 to 14 seconds, each at its own pace.

**Question 13:** Does it sound like a small frog, and is it heard often enough?

## What comes back

**The pictures:**
- `docs/shots/places/grove-gathered.png`: seed 1's grove after three trees were gathered and some flowers picked. The
  trees stand bare, the flowers are stems, and the blossoms and blooms are in the bag.
- `grove-again.png`: the same, fifteen minutes on, in bloom again.

**What is given and when it comes back:**
- A tree gives one to three blossoms, at the gatherer's feet. A flower gives one or two blooms.
- Flowers come back in 5 to 9 minutes, trees in 8 to 14.
- A bare tree cannot be felled, so a grove stands for ever.
- Reeds and lilies cannot be taken, so a pond keeps its light.
- Blooms and blossoms are for nothing yet.

**Question 14:** Are the times right? Should a tree ever be felled for wood, and what should blooms and blossoms be for?

## For later, yours to ask for

- Day and night: the daylight has one place to change.
- An echo in the caves and none under the sky.
- Places behind rock that only a better pick breaks.
- Planting flowers.
- Critters caught or kept.
