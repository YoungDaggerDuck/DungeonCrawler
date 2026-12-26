# 0137: The Blushgrove

Status: accepted; how much each thing gives is proposed (decision 0138), the owner's to judge. Date: 24 December 2026. Adds to 0052 and 0053 (structures), 0072 (daylight), 0120 (landmarks) and 0128 (water). Amended by 0139 (the shade under its trees, its petals).

## Context

The owner, 23 December 2026: "Be creative for blushgrove! Make it so fucking insanely cozy! Go above and beyond for this! Mission critical task!" Six rounds of mock-ups followed (`tools/mockups/blushgrove.py`; `docs/work/m20-wonders/progress.md` has each). What they asked for on the way:

- twice as large, more in it, more to do; a house one can go into, open from above; no frog, an old man;
- everything seen from above and in the round, and built on tiles;
- "I also want the player to have to interact instead of things happening by themselves. Click E to pick up fire, click E to light alter (og click the thing itself?)";
- petals that lie wide and single, and lift only where they lie;
- "The place should also be rewarding".

And then: "This is so fucking good! ... Besides that it is perfect!!" So the sixth round is what is built, thing for thing.

## Decision

**The place.** One to a world, in the mossdeep: a clearing of 74 by 52 tiles with one way in, at its southern foot. It is broader than a plot of 64, so it lies over two (`StructureKind.PlotsAcross`): the landmark is chosen with both plots free, and each plot lays its own part of it.

- Its map is letters for the ground alone (`BlushgrovePlan.Rows`), a number a tile for the petals (`Petals`), and a list of what lies and stands, tile by tile, with the state that says which picture (`Sets`). Nearly every tile is a picture of its own, so letters would not do.
- All of it is written by `tools/mockups/export_grove.py` out of the mock-up, so that what was approved is what is built: the plan, the ground's pictures (`GrovePatches`), the drawings (`GroveDrawings`) and where everything is that moves (`GrovePlaces`).
- Its grass, water, spring, bridge and boards are kinds of ground of their own, which no other place has: the place is felt from them (decision 0073) wherever one stands in it, in the spring and on the bridge too.
- Nothing of it can be broken but the round bushes; nobody comes there to fight; small animals live there.

**What one does there** is `Game.Sim`'s `Blushgrove`, a system with a state of its own (`GroveState`: one to a world, made when somebody first comes in, then kept, saved as `grove` in `world.json`, and hashed). What is lit, picked or opened is in the tiles.

| | What comes of it |
| --- | --- |
| The old man | thinks of tea leaves, in a bubble; goes home; brought four he pours a cup, then has a hat for his guest, and from then on a flask each time |
| The crock on the bridge | crumbs: the koi come, and the first time one leaps with a pearl. With a flame in hand: lights set out on the water, one of which lights the lantern on the island |
| The hot spring | one sits in it, and a heart comes back every half second |
| Five bellflowers | rung in their tune, which the wind plays to whoever listens and the song begins with, they bring up a chest with a robe |
| The cushion under the old cherry | the day goes by in seven seconds |
| His fire, or any lantern that burns | a flame to carry, while any is dark; with the first one the evening falls |
| Nineteen stone lanterns, two cords of paper ones, those in the tree, the altar | take the flame |
| The fox of light | comes out of the altar's flame and goes before to the nearest lantern still dark, and waits for whoever follows; when all burn it gives its sandals |
| The old cherry | wakes when all burn, and gives a heart for good; from then on evening and day come and go, the lanterns light themselves, and all sit at the table under it of an evening |

- **E uses the nearest thing, what one looks at before what is behind one; a click uses the thing it falls on.** Both come out of one list of offers (`Blushgrove.Uses.cs`), each with its foot, its size and how far it reaches, so the two cannot come to differ. The client puts a line of light round what E would use, and the key over it, but not for a moment after it was used.
- One thing at a time: whoever carries a flame can do nothing else with their hands. It goes out when something else is taken in hand, when they leave, or back in the fire.
- **Nothing can be done wrong.** The first evening does not end before the old cherry is awake; a wrong bell only darkens the others.
- The fox works out its way afresh from where it is, at each tile it comes to and on a beat while it sits, so nothing of a way has to be saved, and a world opened again goes on as it would have. It never sits behind what it goes to, where nobody would see it.
- What is heard there of itself (the fall, the fire, the bamboo that knocks, crickets) comes round by the session's clock and draws no chance (`Blushgrove.Breath.cs`).

**The evening** is a number from 0 to 1 (`GroveState.Dusk`) that the light, the water and the pictures read; it is the grove's alone. Its ground takes another day (`Daylight.InGrove`): full sun, then gold, then a deep blue in which lamps are warm. Nothing else of the world has an hour.

**What is seen.** The old cherry is 224 by 180 pixels, cut into pieces of sixteen, each lit at its four corners (`Mover.Broad`, `Renderer2D.Corners`), so that light lies over it without a step and only the pieces before a figure behind it thin out. What hangs is lit, and lies in water, by the line on the ground it belongs to. Petals are a cover over the ground like moss (`PetalCover`): each is known, a few lift as somebody walks there, and what lies there is the tile's state.

**Waking it** is the one moment the view leaves the player: they stand still for four seconds, and it goes up so that the tree is seen whole while light runs through it.

**Its name.** The small groves of cherries were titled "Blushgrove" since milestone 16. That is this place's name now; those are "Petalwood". `/go blushgrove` finds it from anywhere, as `/go` now does all there is a set number of.

**Its song** is the one under the approved film (`Music.Blushgrove.cs`), in D major. All its bells, chimes and gifts sound in its five notes.

## Consequences

A place's things can be laid tile by tile with `Sets`, and a landmark may be several plots broad. Generation 143.

The place is played through in the real window by keys alone (`GroveFilmTests`), which is the test that it can be; `GroveStoryTests` holds each rule. A picture of each part by day, of an evening and awake: `build/shots/blushgrove/window/`.

Open, the owner's: whether Hazel, the old man's guest, stays; whether the game's other bushes are drawn round like these; what the numbers of 0138 are to be.
