# Milestone 16: what the owner judges

Each item is a picture or a sound, and the question in a line. Nothing here holds the work up: every look, sound and
number is a first try, held to the rules, and changes with a line of a table. Pictures are under `docs/shots/places/`;
sounds are made by the tests under `build/sounds/` (CI keeps them as the artifact `sounds`).

To try it in the game: begin a new world (worlds of earlier versions are refused), then in the chat `/go meadow`,
`/go grove`, `/go skywell`, `/go pond` or `/go glade` (the first area's); `/felt` says which place is felt where you
stand. Critters come two minutes into a world. `/time pass 10m` lets flowers and trees come back.

The questions, all at once:
1. Does walking out from under the rock feel like going outside, and walking back like going under again?
2. Is a meadow bright and open enough, and its grass rich enough without being busy?
3. Which ending of a place under the sky: the fringe, black tops, or turfed rock?
4. Should the crowns sway, and are the trees the right size beside a figure?
5. Is the wind too much or too little under the song? Are the birds birds?
6. Does the song of daylight sound like being outside, and sit beside the cave's as one world?
7. Is a pond's light enough to find it by, and does its water read as water?
8. Are the names right (Brightlea, Blushgrove, Skywell, Hushpool; motewing, mudhop; greatfern, pale lily)?
9. Are the places the right size, and do they come often enough?
10. Are the critters to be seen enough, and are there too many or too few?
11. Does the mudhop's croak sound like a small frog?
12. Are the times things take to come back right, and should a tree ever give wood?

## Going out and coming back under

The owner's words: "some places like groves, meadows, etc. should almost feel like you got outside! And the above then
maybe back 'under ground' feel!"

`docs/shots/places/walk-film.png` (frames in `build/shots/places/walk/` when the tests run): seed 1, from the cave into its nearest
meadow by one door, to its middle and out by the other, a frame every third of a second, with motewings over it as a
player past the first two minutes finds them. Heard as
`build/sounds/places/walk.wav`. The wind is heard first, from the side the meadow is on, while it is still off the
screen; the fringe of grass lights over six tiles; the name (Brightlea) shows about a tile and a half into the day and
the song turns to daylight's; going out, the wind falls behind on the side left, the light narrows to what the player
carries, and about seven tiles on the cave's name and song come back.
**Does walking out from under the rock feel like going outside, and walking back feel like going under again?**

## The meadow

`docs/shots/places/meadow-screen.png`: a screen at the middle of seed 1's meadow (49 by 34 tiles). Grass under the
sky with long soft swaths, blades, tall tufts, clover and a stone here and there, flowers in three colours, full warm
day, cloud shadow drifting over it. `meadow-north-rim.png`: the rays of the day at its north rim.
**Is it bright and open enough to feel out of doors, and is the grass rich enough without being busy?**

## How a place under the sky ends

`docs/shots/places/place-edges.png`: a meadow's north edge and its middle three ways, beside references 02 and 05.
The game's is a **fringe** of three tiles of grass: the day falls off over it and the rock beyond stands unlit, so the
brightest thing in the game never stands beside the blackest. **Black tops** run the sky to the rock, its faces lit in
the sun and its tops black beyond half a tile, as everywhere in the cave. **Turfed rock** puts a band of rock with
turf on its top round the sky. Each is one line of the meadow's definition. Choosing black tops or turf reopens bays
along the outline (the fringe is a place's open ground all round; without it a round place meets the cave only where
the bays reach).
**Which ending do you want: the fringe, black tops, or turfed rock?**

## Trees

`docs/shots/places/trees.png`: the blossom tree in its three designs, each in its three frames of sway, the bare
tree it becomes when its blossoms are gathered, and the greatfern. `tree-grove.png` one in a meadow under the day,
`petals.png` petals falling, `tree-behind.png` a figure behind a crown. A tree is about two figures across and one and
three quarters high; its crown sways a pixel either way, out of step with its neighbours (one line holds it still).
**Should the crowns sway, and are the trees the right size beside a figure?**

## How places sound

Ten seconds stood in each, at the default volumes: `build/sounds/places/meadow.wav` (daylight's song, wind over the
grass, birds far off), `grove.wav` (and leaves rustling, a bird singing in the boughs), `skywell.wav` (wind, and its
spring lapping), `pond.wav` (the cave's song, still water lapping; a pond lies in the dark). Each sound is now and
then, seldomer and fainter as fewer of its tiles are near.
**Is the wind too much, or too little, under the song? Are the birds birds?**

## The song of daylight

`build/sounds/music/daylight.wav`: in F major, the cave's D minor's relative, at the cave's 70 beats a minute, so the
change is of light, not of key or pulse; a flute over a plucked string, a pad and a bass, 16 bars.
**Does it sound like being outside, and does it sit beside the cave's song as one world?**

## The pond's screen

`docs/shots/places/pond-screen.png`: seed 1's pond, still water in the dark of the cave, and `lily.png`: a pale lily
lights the water round it, its small glow over it. The water is painted by how far it lies from its bank: a wet line,
pale shallows, its body and a deeper tone further out. `artlab-places.png` holds all five places of seed 1, lit as the
game lights them.
**Is the pond's light enough to find it by, and does the water read as water?**

## Names

`docs/shots/places/artlab-places.png`: the five places of seed 1. Their names are shown at the top as a place is
walked into, and are the owner's to change (each is one word of a table):
- the meadow, and the smaller glade of the first area, are **Brightlea**; the grove of blossom trees **Blushgrove**; the
  sunlit pool among ferns in cinderways **Skywell**; the pond in the dark **Hushpool**;
- the critters are the **motewing** (a pale moth) and the **mudhop** (a small frog); the skywell's tree the
  **greatfern**; the pond's light the **pale lily**; what flowers and trees give, a **bloom** and a **blossom**.
**Are these the names you want?**

## How big and how often

`docs/shots/places/artlab-places.png` shows their sizes beside each other. Under the sky a meadow is about 42 by 25
tiles (47 to 53 by 31 to 35 with its fringe), a grove 37 to 45 by 25 to 31, the glade 25 to 31 by 21 to 25, a skywell 17
to 24 across, a pond 11 to 21. The first area holds a glade (in 199 worlds of 200) and a pond (in all). Past it, over
12 seeds, a world holds on the mean 3.3 meadows and 3.7 groves in mossdeep, 9 ponds, and 7.5 skywells in cinderways:
about one plot of 64 tiles in eleven holds a meadow, one in eleven a grove, one in five a pond.
**Are they the right size, and do they come often enough, or too often?**

## Critters

`docs/shots/places/critters.png`: the motewing (wings open and beaten up, from the front, the side and behind) and the
mudhop, eight times their size. `meadow-alive.png`: the moment of the walk film when the window shows the most
motewings (five), hovering over their shadows among the flowers; `pond-alive.png`: seed 1's pond with mudhops on its
bank, their pale eyes catching the light. They are harmless: nothing strikes them and they strike nothing, and they
keep to their own ground. They come of themselves from two minutes into a world: walking into a meadow, a window
showed motewings about nine walks in ten (four at once at the most), and mudhops at a pond about nine in ten (two). A
place keeps at most twelve, and they go when the player is far away.
**Are they seen enough (the motewings are small and pale, like the white flowers), and are there too many or too
few? Should they be caught?**

## The mudhop's call

`build/sounds/effects/call.mudhop-1.wav` to `-4.wav`: two low, buzzing croaks, the second higher, half a second. Each
mudhop within hearing calls once every 6 to 14 seconds, each at its own pace; ten seconds at a pond are in
`build/sounds/places/pond.wav`.
**Does it sound like a small frog, and is it heard often enough?**

## What comes back

`docs/shots/places/grove-gathered.png`: seed 1's grove after three trees were gathered and some flowers picked: the
trees stand bare, the flowers are stems, and the blossoms and blooms are in the bag (a tree gives one to three, at
the gatherer's feet; a flower one or two). `grove-again.png`: the same, fifteen minutes on: in bloom again. Flowers
come back in 5 to 9 minutes, trees in 8 to 14. A bare tree cannot be felled, so a grove stands for ever, and reeds and
lilies cannot be taken, so a pond keeps its light. Blooms and blossoms are for nothing yet.
**Are the times right? Should a tree ever be felled for wood, and what should blooms and blossoms be for?**

## For later, yours to ask for

Day and night (daylight has one place to change); an echo in the caves and none under the sky; places behind rock that
only a better pick breaks; planting flowers; critters caught or kept.
