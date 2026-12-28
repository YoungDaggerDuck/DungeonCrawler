# 0168: Finds on the shore

Status: accepted (the owner's asking and choosing); how thickly they lie and every number is his to judge by feel. Date: 27 December 2026. Adds to 0052 (what generation lays), 0065 (timers), 0075 and 0101 (what is the client's), 0138 (how something is given) and 0160 (the island).

## Context

The owner, of the coast (27 December 2026): "Maybe some chests and other cool finds too!" Of the twelve mocked up on the game's own beach: "Let's proceed with all"; "Some of it should give parts (i.e., not the suggested lamps straight away, but crafted with a torch"; "some of [it] (i.e. anchor) could just be wood and iron etc. Not everything has to have a unique "item" so to speak! But love that some do! Chests should be interesting and generally not just gold! E.g., like terraria!" Of their looks: "Bottle perfect! New anchor B firm! Clam a and c good!", and of the treasures: "Maybe 1-2 more items! And they also should contain maybe a few ores, some good, etc.! And also some currency", "pirates gun is perfect! And small bullets perhaps - these can be crafted from som ores in the future too", "Crab claw B".

## Decision

**Twelve things lie along the shore**, a table's lines each (`Content/Finds.cs`), drawn as the owner chose them (`tools/mockups/finds.py`, written out by `export_finds.py`):

| Find | Where | What comes of it |
|---|---|---|
| Sea chest | the sand, rarely; or sunk in the shallows | a treasure, an ore, something to eat, two things of use, coins |
| Letter in a bottle | the sand | tells of the nearest cross; it is on the map from then on |
| Cross | the sand, now and then | dug at four times, a captain's chest: their own things first, silver, a moon pearl, more coins |
| Clam, coral or violet | the shallows | a pearl, or a moon pearl, only while it stands open; it makes another, the coral one in 14 to 24 minutes, the violet one in 40 to 60 |
| Great shell | the sand | a shell horn |
| Net | the sand | glass floats, green, amber and blue: with a torch and driftwood each is a lamp |
| Driftwood, anchor, old boat | the sand | plain wood and old iron |
| Cask | the sand | food, torches, bullets, brews |

**Where they lie** is worked out from the seed as structures are (`Gen/Washed.cs`): the shore is told in squares of 24 tiles, and each has one find on its sand and one in its shallows, or none; which, by shares; where, by looking for a bare place that is so far from the water as that kind lies, with a bare tile all round. A pass between the structures' and what lies loose. So a tile knows its find whichever chunk is made first, and a letter can ask for the nearest cross without a world being made. An island has some 230, about 17 chests and 5 or 6 crosses among them. A thing two or four tiles long is one tile whose picture is all of it and a `find-side` on each of the others. Generation 204.

**Everything is taken with E or a click on it** (`Sim/Shore`, `WildThing.Washed`), never with a blow, and nothing happens by itself. A chest's lid goes up in steps, one sees what is in it, its treasure comes to the player's hands (0138) and the rest jumps out toward whoever opened it and lies there a moment. Then it stands empty and may be broken up for wood.

**One treasure in every chest, never the same twice until all have been had** (`Shore.Dealt`, saved), of nine:

| Treasure | What it does |
|---|---|
| Captain's hat | every other one its wearer beats drops coins; seen on them |
| Cutlass | three cuts where a sword gives two |
| Pirate's gun | five small balls in a fan for one bullet; slow, and pushes; found with sixteen bullets, more from old iron |
| Harpoon | on a line: what it hits comes back with it, and what lies on the way |
| Captain's compass | a needle floats on the side where the nearest thing lies that nobody has found |
| Jelly in a jar | floats along and lights the way |
| Gull whistle | three gulls dive at what is pointed at |
| Crab claw | everything swung a fifth faster |
| Sea chart | the coast within 260 tiles on the map; used up |

After all nine a chest has a chart or a moon pearl. Of pearls one makes a string (whoever trades gives a quarter more), of a moon pearl and iron a pendant (in water its wearer heals). Copper, tin and silver ore are the plan's; nothing melts them yet, and traders buy them.

**The sea brings the small things again** (`Shore.Washes.cs`): 18 to 34 minutes after a bottle, a cask, a net, a shell or driftwood was taken, something of that sort lies in the same square, somewhere else in it, laid while nobody is near. What somebody hid comes once.

**What is kept**: the treasures dealt, the crosses told of, the squares taken from, a chest that is opening, a chart being drawn (`shore` in `world.json`; hashed). Gulls in the air are hashed and not saved, as shots are.

**The shore's own life is the client's** (`Life/Gulls.cs`, `Life/Crabs.cs`), as the meadow's birds are: up to six gulls that sit on rocks, walk the wet sand and hang over the water in circles, each a point that can only turn so sharply, so its circles and its line down to a rock come of themselves; and crabs that come up out of the sand, run sideways and dig themselves in when somebody comes. They decide nothing and are saved nowhere.

**A sunk chest is no thing that stands**: it is seen through the water, laid on the painted sea at three fifths of its strength, blue, each row of it a pixel aside at times. Waves do not break on it (`TileKind.Sunk`). A clam stands in the water, and they do.

## Consequences

- A new find is a line in `Finds.cs`, a tile in `Tiles.Shore.cs`, a hoard in `Hoards.cs` and a drawing in `finds.py`. A treasure is an item with numbers on its line and a name in `Hoards.cs`. `Hoard` goes for any chest there will be.
- The explorer's file holds its colours in two bytes now (`FigureParts`): with the captain's hat there were more than 255.
- Not there: a use for ore, and iron as a metal (the next lands' step); a trunk to store things in; the boat; the hidden beach's own finds.
