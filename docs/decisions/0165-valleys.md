# 0165: Valleys: ways nobody built, open to the sky

Status: accepted for how they are laid; their look, how many there are, how broad, the worn trail down their middle and what they are called are proposed, the owner's to judge from the game. Date: 27 December 2026. Adds to 0045 (a pass), 0053 (what a plot plans; where a structure may stand), 0080 (the strewing a meadow is strewn by, used outside a place), 0160 (the island).

## Context

The owner, of the plan for the whole game (26 December 2026): "Make sure there some places are natural pathways, open areas, etc. as well!" And of roads, the same day: "not roads like that! The player builds his own path by mining and exploring!" The coast he chose from the mock-ups shows a green valley, open ground under the sky with a way worn down it, coming out on the beach between rock.

Until now everything past home was cave: rock to dig, or a cavern's floor in the dark, with places under the sky here and there, each walled round and a door to it. Nothing led anywhere.

## Decision

**A valley is a line walked out of the seed** (`Gen/Vales.cs`; the numbers are `Content/ValeShape.cs`). It is laid a step of six tiles at a time from where it begins: it keeps its way, turning a little at each step by a soft field, so that it winds; it is as broad at each step as another soft field says, 4 tiles from its middle to the edge of its sky at its narrowest and 13 in a dell; it closes at its ends and goes in under the rock. Only + − × ÷ and square roots: a turn is a step across the way it goes, the way then made a tile long again, never an angle.

- **One leads away from each gate of home**, from where the gate's way out ends, 230 to 280 tiles long: leaving home there is somewhere to go. It turns away from the middle of the world a little at every step (`GatePull`): without that, in two of the ten worlds drawn (seeds 3 and 10) one wound round and came back to the wall it had left.
- **The rest begin by chance**, one to a square of 256 tiles of the island at the most, in 62 squares of a hundred, anywhere in the square and heading any way, 160 to 620 tiles long.
- **Some come down to the sea**: of those begun 120 to 420 tiles from the shore, half turn toward the water as they go and come out on a beach, through the coast's rock. Any valley turns toward the shore a little once it is near.
- They are no net. Between one and the next the player digs, or takes a cave. Over eight islands: 13 to 23 valleys an island, 256 tiles long on the mean, 66 of 149 down to the sea.

**The day is four tiles deep** (0072): the game's own frames of a valley three tiles broad showed a dim cleft, no way under the sky. So a valley is at its narrowest eight or nine tiles broad, and the whole day reaches its middle.

**What a valley is made of is its land's** (`Content/ValeKinds.cs`, `BiomeKind.Vale`): in Mossdeep a green valley, the meadow's grass under the sky inside a rim of grass under the rock; in the Cinderways a dry one, the skywell's sand. Where a valley crosses from one land into the other it changes with it.

**It is strewn as a meadow is** (`Gen/Forms/ValeStrewing.cs`): each plot strews the pieces of valley that lie in it by the rules of nature of 0080, with the same engine (`Strewing`, which now takes a ringed rule and no structure): broadleaves to one side and birches to the other, bushes along the rim, ferns in the shade, tall grass and flowers in patches, a log, a boulder with pebbles, darker grass in patches, now and then a pond; in a dry valley palms, agaves, dry grass, boulders, now and then a spring. By chances where a meadow has counts, since a valley is as long as it is. Every thing is one the meadow or the skywell has: nothing new is drawn.

**The way down it is always clear.** Nothing is strewn within a tile or so of its middle line; nothing on a plot's own outermost tiles, so that what two plots lay can never close the valley between them; within a plot the strewing's own guard keeps every piece walkable; and where a passage, a hollow or one of the zone's own ways was planned across a valley, nothing that stops feet and no water is laid on it (a log, which is two tiles, lies whole or not at all).

**A trail is worn down its middle** in a green valley: bare earth a tile or two broad, for stretches (`ValeKind.Way`, `WayShare`). It is what the chosen mock-up shows; the owner may have it fainter or gone: one number.

**A pass of its own** (`Vales.Apply`, after the ways and before the pits): a tile of an island's land that lies in a valley is open ground of its land's kind of valley, whatever the cave made of it. No pit is dug in it and nothing lies loose in it.

**No structure stands in a valley, nor across one** (`Plot.InAVale`): a place is tried only where no valley comes within six tiles of it, so that a way nobody built is not walled off by what somebody did. What a world has a set number of keeps off them the same way.

**Whichever tile asks first, the valleys are the same.** Those of home's sure land (0160: `IslandShape.HomeLand`) are laid at once, when a tile there first asks, with nothing asked of the shore; no valley crosses the edge of that land, from either side, so a tile there never asks where the shore is. Past it a tile's valleys are those begun in the squares round its own, as far as one reaches, laid when a tile of a square first asks. A tile further than six tiles from any valley's sky is told nothing, whatever lines happen to be kept.

**A valley is felt as what its ground is** (0073): open grass under the sky is a meadow's, and is named and sounds as one, with the meadow's small animals; sand is a skywell's. Nothing hostile comes there, as none does in a meadow.

`/go valley` takes the player to the nearest valley within 512 tiles.

Generation is version 203.

## Consequences

- Planning a plot costs more: 669 tiles of the map asked on the mean where it was 476, about 1.0 ms where it was 0.6; choosing what a world has a set number of asks 12,400 on the mean where it was 9,200 (the valleys are asked before the map). A chunk's median is 0.30 ms in Mossdeep where it was 0.27.
- A green valley is named Brightlea as the meadows are, and a dry one Skywell: a name of their own would want grounds of their own, so that a tile can tell. The owner's to say.
- Where things stand moved with the version, and three tests that went by one meadow or one pond were found to: the meadow walk's bound of quads of light (110 at the meadow now nearest the start of seed 1), the light at the foot of the rock beside it, and a film that walked to the south of a flower that now has a pond there (`FlowerLooksTests.By` finds where a body fits). And one thing in the game: the emberwort might settle within reach of a torch a structure had, and never be found asleep; it keeps off fire now.
- Rivers are not built: a later step.
- A strand's boulder lies in dry valleys too. A valley has no light of its own at night, as nothing has an hour but the Blushgrove.
- `ValeTests` holds: a valley from each gate, walked down its middle; nothing round home asks the shore; the same valleys whichever tile asks first; their numbers; what they are made of. `GenTests`, `FeltTests`, `IslandTests` and `ReachTests` were taught them. `ValeShotsTests` saves the game's frames of them.
