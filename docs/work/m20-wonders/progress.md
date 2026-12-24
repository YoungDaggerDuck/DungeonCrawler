# m20-wonders: progress

The lead's log. Branch `m20-wonders`, from `m19-temple`. Generation's versions from 140 to 159 are its own.

## Now

**In the game** (23 December): the two wands (0124), the Starwell (0125), the keepers' house (0126), two of each to a world, generation 140.

**Drawn for the owner to judge, not in the game**: the forest path, the hidden beach and the oasis, livelier (`forest.py`, `cove.py`, `oasis.py`; `docs/shots/m20/forest-path.png`, `hidden-beach.png`, `oasis.png`), after "Make my forest,
oasis, etc. AS LIVELY, INTERESTING, and less bare!". On the owner's word they are built in: the ground's patterns, the small things and the pools of light first, for every natural place.

Before that:

Third round, drawn and filmed for the owner to judge (23 December, 10:08); **nothing of it is in the game yet**. Their words: "I like 1 and 2. Keep those! Should give better items - maybe a spell each. The compass
shouldn't just point to the world. Have something else. Should give something nice. Not a compass maybe. Have better art for the whales, and better water physics/ripple effect. See core keeper. And better
whale 2.5 (almost 3d) look! Especially when jumping etc. Scrap the other 2 ideas. Then, next up some more chill/simpler ideas! Maybe a nice jungle path, a hidden beach with fossil, snow biomes, etc!"

- Kept: the keepers' house and the Starwell. The compass (a map of stars and a needle) is gone from the house. The Singing Geode and the Painted Cave are scrapped, and their files taken out; git has them (`85fb1c6`).
- On the owner's word: the house first, then the Starwell and the two spells, then calm places.

The owner's words: "Continue with ruins and then take your time working out natural wonders, enchanting, glowing and magical places for the player to find around the world! Some with chests, some with mini bosses,
and some just look magical! ... Really use your art skills too! And game physics, light, etc!" They sent a picture of another game's side chambers with it: only how such a place is built was learnt from (a chamber
with one theme, a decorated back wall, a floor picture under what matters), and nothing of how it looks. It is not in the repository.
While it was being drawn: "Started out amazing, art slowly becoming worse! ... Review fire and shrooms biomes a lot!": both were thrown away and drawn again (`docs/art/view.md`, last section).

## The places

Pictures: `docs/shots/m20/third-round.png`, `calm-places.png`; the first round's in `places.png`. Films: `python3 -I tools/mockups/<file>.py out film`.

| Place | File | What it is, and what is done there | What it gives |
| --- | --- | --- | --- |
| **The keepers' house** (ruin) | `keepers.py`, `murals.py` | Three rooms wake a stone flower nine tiles across in the hall's floor, each its own petals: turn a mirror and flowers grow where the daylight passes; strike a lid and the sand runs out; open a sluice and the water sinks. Then the hatch in its middle turns open, flat as it lies | **Bloom**; the chest in the water court |
| **The Starwell** | `wonder_starwell.py`, `water.py`, `whale.py` | Still water full of stars. Stand still and a whale comes up from far down; she follows ripples. Led over the five stars that sleep on the bottom, she has her calf again, and the two leap over whoever led her | **Breach** |
| **Calm places** (new) | `calm.py` | The jungle path (plants lean aside, a fawn), the hidden beach (surf that takes footprints; a whale's bones), the snow hollow (tracks stay, ice one slides on), the warm spring (sitting in it gives hearts back) | to be there |
| The Moonlit Grove | `wonder_grove.py` | A glade with a night of its own; a pale stag wakes each tree it passes | first round, not judged |
| Old Glowback's hollow | `wonder_hollow.py`, `caps.py` | A small hill that is a very old mossback: it is dazed by running into the giant caps | first round, not judged |
| The Ember Garden | `wonder_ember.py` | A lake of fire with the keepers' slabs, which sink under whoever stands on them | first round, not judged |

**The two spells** (`spells.py`; proposals, the owner's to judge; both would cost Glow, decision 0033). *Bloom*: the house's flower opens in light under whoever casts it; what is hostile on its petals is rooted
fast, whoever is friendly is mended, then it bursts. *Breach*: a pool of the night sky opens on any ground, the whale comes up out of it, over, and down on what is aimed at, and the wave throws the rest aside.

`wonderkit.py` is the stage they stand on (lights that walls stop, bloom, shafts, films), `stage_maps.py` writes their caves, `StageShots` has the game paint them. A cave's stage says `under j` at its end: what its
floor lies on.

## Not decided

How often each stands and where, what the chest holds; what the spells cost and do in numbers, and how long before each can be cast again; whether the snow and the jungle are biomes of their own or places in one.

## 23 December, afternoon: the second round of the lively places, built

The owner on the second round of mock-ups: "Love it! But some "tiles" are maybe a bit too fluid? ... For the water in the oasis etc. I LOVE the new look ... Add physics so it reflects ... Then for foliage, bushes, shrubs, etc. in general, redraw entirely ... Then show me again, then implement."
Built since, each filmed in the real window (`WaterFilmTests`): the plants (0127), the water and the sand (0128), the camp and the landing (0129), the hidden beach (0130), the forest path (0131). Generation 142.
Not in the game: the snow hollow, the warm spring, plants that lean aside, footprints the sea takes, a reward on the beach or in the forest.

The owner of it, 14:00: "This is so fucking good! But these new foliage things can be improved drastically." All the low plants painted a third time in five rounds, by the owner's tree and palm (`greenery.py`, 0132), and put into the game the same afternoon.

14:29: "Maybe generally a tad too wide/overlap blocks next to them etc.?" The reference game's plants measured at their own pixels, and all eight kinds drawn a fourth time in seven rounds, a tile wide each (0133). 15:22: softer inside the bushes, in the game; and the same plants without the dark rim (`PLANT_EDGE=soft`), shown to the owner beside these. 16:12: chosen, and in the game. Then the old foliage: mushrooms in three looks (`fungi.py`), the rest in two (`oldleaf.py`), mock-ups first. 16:37: B and C mixed for the mushrooms, B for the rest, A for the lily; built into the game (0134), generation 142. 17:06: most of the mushrooms small, one in five large. 17:26: ten blossom trees to choose from (`blossoms.py`; `docs/shots/m20/blossom-*.png`), mock-ups alone, the owner to choose; `python3 tools/mockups/blossoms.py out.png [scene 2,1,8 4.9]`. 17:34: "stick with 1, but soften the edge just a little bit"; 17:36: the trunk "just a little different", "VERY minor changes to leaf structure": `cherry`, three trunks A to C (`blossoms.py out.png trunks`), shown, not in the game. The owner wants cherry blossom in "cozy/aesthetic mini-biomes": the grove (Blushgrove) is the place for it. 17:44: A approved, C with a crown of its own; both in the game (0135). Next: the cosy grove, drawn first.

## 23 December, evening: the Blushgrove as a mock-up

The owner, 18:03: "Be creative for blushgrove! Make it so fucking insanely cozy! Go above and beyond for this! Mission critical task!" Drawn, not built: `tools/mockups/blushgrove.py` (the place, on whole tiles, from the stage `blush`), `cozy.py` (its things) and `blushgrove_sound.py` (a tune of our own and what is heard).
In it: the old cherry, its crown laid from the approved cherries' own; a warm table under it; a tea house; a pond of koi that come to whoever stops, with a red bridge laid flat and a bamboo that tips; a hot spring with capybaras; a hammock, a swing, a cat; petals that lift as one walks; gold by day, then dusk, when the lanterns come on one after another.
Pictures: `docs/shots/m20/blushgrove-*.png`. Film: `python3 -W ignore tools/mockups/blushgrove_film.py out film`, then `blushgrove_sound.py film.mp4 out.mp4 23`. Waits for the owner's word before any of it goes into the game. Not decided: whether dusk comes by a clock or when one sits down; what resting and bathing give; how many such places stand in a world.

**Second round, 19:14**: "This is a very good start but we can improve a lot! More dispersed leaves on the ground also further away from trees. Being able to go into the house - maybe an NPC there - see how core keeper does - no roof. ... Also want the area to be like double the size and more content!! Also more mechanics!!" The place twice as large (80 by 56 tiles), petals everywhere, a house open from above, and things to do.
**Third round, 19:40** (while the second was being drawn): "We are getting there but think more top-down and 3D look for everything! Also, think cozy, lively, warm interiors! Think nice tiles and blocks! ... Do better!! Stress test everything! And drop the frog. More like old man NPC vibe". Everything that stands was built again as a solid (`block.py`; `docs/art/view.md`, "Things built of cubes").

What it is now, **still a mock-up**: `blushgrove.py` the place; `teahouse.py` the house (walls that are blocks, four floors that are tiles, who lives there), laid from a map of letters; `tearoom.py` what stands in it; `garden.py` what stands out of doors; `blushgrove_film.py` the film, ten scenes and a look back over all of it; `blushgrove_sound.py`; `blushgrove_stress.py` the stress test.

| What | What one does there | Built in the game it would be |
| --- | --- | --- |
| The old man's tea house | walk in; he brews what one brings, sits by his fire of an evening; a flame can be taken from the hearth | a place with an NPC, the first |
| The tea garden, his vegetable beds | pick new leaves; they grow back | the growth table (0065) |
| The koi pond | stand still at the water and they come | the client's, as birds are (0101) |
| The hot spring | a soak keeps one warm for a while | an effect with a time |
| The fox's shrine | leave dumplings; a fox of light shows the way to something hidden | the torn map's kin |
| The bells | ring the tune, and the mosaic gives up a chest | a system, as the keepers' rooms are (0126) |
| The lanterns | light every one with a flame; then the old cherry wakes and all gather at the table | a system; what waking gives is not decided |

Nobody is an enemy there, and nothing comes of itself. The frog is gone; Hazel the badger stays as the old man's guest unless the owner says otherwise.
Stress test: each thing by day, at dusk unlit and by lamplight; the walls and floors in four other houses (every way walls can meet); the explorer on each side of what stands; no edge near black; 4 to 11 % of a screen over 200 by day (the farmstead in the game: 11), under 3 % at dusk.
Found and put right: lanterns that read as stacked balls, and shone white by night; a rug too red; a teapot before the old man's face; shoes hidden by the wall's top; windows of broken bars, that glowed inward by night; cords tied to nothing; crowns over beds and lanterns; petals thrown up like confetti.
Not decided, the owner's: whether it goes into the game; what the soak, the fox, the chest and the waking give; whether dusk comes by a clock or by lighting the first lantern; one to a world, or more.

**Fourth round, 21:09**: "LOVE how far we have come! A few things seem like they went a little too fast! E.g., the fox, e.g., the trunk of the main tree - make it not many shapes - ONE COHERENT NICE TWISTED TRUNK. I also want the player to have to interact instead of things happening by themselves. Click E to pick up fire, click E to light alter (og click the thing itself?) Then, too many cherry blossom leaves fly up when walking around even where they are not. Reduce this animation, make sure we get it right so it doesnt appear above eg arch etc. And scatter more and not as hbig lumps where they are now".

Still **a mock-up**. What changed:

- **The trunk** is one solid that turns round itself once from its roots to its boughs (`trunk.py`, by the new `solid.py`; `docs/art/view.md`, "What grew, and what lives"). The crown is as it was, a little higher.
- **The fox** is one body (`fox.py`): two of stone that look at one another over the way, and one of light that sits, walks slowly in eight steps and leaves lights where its feet were.
- **Gone over again, since they were hasty too**: stone lanterns, stepping stones (set into the grass by its own blades), boulders, tea hedges (leaf by leaf), the bells, the parasol, the hammock, the quilt, the drying trays, the round of tiles, the papers in the gates, the sign, the chest (its lid opens). New: an altar with a bowl for a flame, a crock of crumbs.
- **Nothing happens of itself.** Whatever one can use has a line of light round it and the key over it; `E` uses the nearest thing one faces, a click the thing itself (both, the answer to the owner's question). Doors go on opening by themselves (0117).
- **Petals** lie singly and in handfuls everywhere, each one known; a few lift where they lie, and none is seen over a gate, a wall or a lantern.

| Press E (or click) at | What comes of it |
| --- | --- |
| the old man | he thinks of what he would like: tea leaves |
| a tile of tea | its young leaves are picked; they grow back |
| the old man, with leaves | he brews; then `E` at the cup drinks it |
| the crock on the bridge | crumbs on the water, and the koi come to them |
| the hot spring | one steps in; `E` again gets out |
| each bell | it rings, and stays lit while the tune is right; the last one brings up the chest, which `E` opens |
| the hearth | a flame to carry |
| a lantern, a pole's cord, a lantern under the tree | it burns; along a cord the flame runs from one to the next |
| the altar, with a flame | it burns, and the fox of light comes and shows the last dark lantern |
| the old cherry, when all burn | it wakes |

The lights on the pond are set there by the player too, from the crock's side of the bridge (not in the film). Open still, the owner's: what each of these gives; whether Hazel stays; whether it goes into the game now.

**Fifth round, 22:36**: "This is very nice! Last few things! Please fix: 1. Pebbles near river - better 3D and quality art 2. Bushed - I LOVE THE LEAVES - but better 3D near top 3. Chest from bell flowers - better design in general! The place should also be rewarding, so doing some of the quests should provide something useful. Maybe an armor set or something". Then, at 22:54, seeing the new armour beside the old: "New armor way better than old! Fix old in a better style like the new one!"

Still **a mock-up**, but for the old armour's pictures, which are in the game (0136). What changed:

- **Stones**: boulders and pebbles cut by planes, after the owner's own rock, strewn as a river leaves them (`garden.stone`, `blushgrove.strew`).
- **Bushes**: the same leaves on real round shapes (`leafy.py`): the tea is a bush to a tile, side by side, and the round flowering bushes of the place are drawn so too. The game's own bushes are as they were until the owner says.
- **The chest**: red lacquer, a round lid that turns back on its hinges, brass bands with nails, a blossom on the lid, a lining of rose, light in it.
- **What it gives** (`gear.py`, `gifts.py`; proposed, the numbers the owner's to judge):

| What | From whom, for what | What it does |
| --- | --- | --- |
| Blossom hat | the old man, for his tea | 3 armour, light 2 tiles further |
| Blossom robe | the bells' chest | 5 armour, Glow fills twice as fast |
| Blossom sandals | the fox, when the last lantern burns | 4 armour, a tenth faster on foot |
| all three worn | | a heart back every ten seconds, petals in one's steps |
| Koi pearl | the koi, for their crumbs | a trinket: what is dug or falls flies to one from 4 tiles |
| Heart of the old cherry | the old cherry, once it wakes | one more heart, for good |
| Flask of tea | the old man, each time after the first | 4 hearts, drunk anywhere |
| the hot spring | | all hearts, while one sits in it |

For comparison: the moss set is 2, 4 and 3. Nothing in the game gives hearts back yet, so the spring, the tea and the set would be the first.
- **The film** shows each being given and put on, 111 seconds.

Built in the game it needs, besides what the table of the third round says: worn things on the figure; a set's bonus; hearts that come back, and more than ten of them; a pull on drops; speed and Glow by gear; a drink. Open still, the owner's: whether Hazel stays.

**Sixth round, 23:47**: "This is so fucking good! My only issue is the look when the player holds the torch that can be improved. And the river source the watercomes from/initial waterfall can look better! Besides that it is perfect!!" With that it is approved whole, and goes into the game.

- **The torch** (`torch.py`): the arm raised, the sleeve hanging from it, the hand closed about the stick; a flame of eight drawn frames, that leans back from the way one goes; its light on whoever carries it, in three soft steps, and round them on the ground.
- **Where the brook begins** (`waterfall.py`): water comes out of the dark on top of the rock in a channel one looks down into, goes over the edge between great stones, falls the height of the wall in strands, parted by a stone, and breaks white at the foot. A loop of sixteen frames, twelve a second.

Pictures: `docs/shots/m20/blushgrove-torch.png`, `blushgrove-source.png`. Film of the four scenes that changed: `blushgrove_film.py out scene source` (and `evening`, `lanterns`, `shrine`).

**In the game, 24 December** (decisions 0137 and 0138; generation 143): all of the sixth round, thing for thing, and what it needed.

- *The place*: `export_grove.py` writes its map, its ground and its pictures out of the mock-up; laid over two plots, one to a world. 2,000 of its 2,012 open tiles can be walked to from its gate.
- *What one does*: `Sim/Blushgrove`; E or a click, one list of what can be used behind both.
- *What it gives*: `Sim/Giving`, held up in light, a card each; a set, a trinket, a drink, an eleventh heart. Worn things are seen on the explorer from every side, the old ones too.
- *Its evening*, its waters with koi that come for crumbs and lights that float, its petals, its sounds and its song.
- *New since the mock-up*: the old cherry is seen whole as it wakes, light runs up its trunk and out through its boughs, and it sheds its blossom; the old man, his guest and the cat walk round whoever stands in their way; crickets of an evening; rabbits, a fawn, birds and butterflies live there.
- *Played through* in the real window by keys alone, a film in fifteen scenes (`GroveFilmTests`).

**The shade and the petals, 24 December, 08:57** (decision 0139): "This is so good! Only thing is the shadow that changes under large tree - not a big fan! Next thing is I would maybe like a few more blossom petals in the air!"

- *The shade* is one still tone. What had changed it: a picture of three that took turns, a cloud, the explorer's own light going along with them, and the crown thinning over them. A test looks at the same grass for twenty seconds, by day and of an evening.
- *Petals* go by on the wind all over the place, some thirty in sight in the open and some fifty round the old cherry (there were ten or so), none past a gate or over the house. `GroveFilmTests.PetalsOnTheWind` films them.

**Two things out of place, 24 December, 09:43**: "It's amazing! Two minor things. Dirt looks like it is behind tea plants - not under? What is that small rectangle yes lined?"

- *The rectangle* was the light in a paper window of the tea house. `export_grove.py` told those five pieces from the top of the whole mock-up and the game drew them from the foot of their walls, so they lay as many pixels too far south: two in the grass by day, one there of an evening and two in the rock. The windows themselves stayed dark. Now they shine, by day within and of an evening out.
- *The tea* stood up to ten pixels south of where the mock-up had it, since a row stands on its tiles, and its earth stayed where it was. The earth is laid about the game's own feet now, and drawn again: heaped before each bush, grass over its edge (`garden.tea_bed`). The plan is the same tile for tile, so generation stays 143.
- *The whole place* was then laid beside the mock-up, by day and of an evening: nothing else is out of place. That picture is a test's now (`GroveViewTests.AllOfItInOnePicture`), and both faults have tests (`GroveTests`).

Open, the owner's: the numbers; whether Hazel stays; whether the game's other bushes are drawn round like these; whether the shade under the meadow's trees, which stirs with their crowns, is to hold still too. Not yet: how one comes to know there is such a place (petals on the wind, perhaps, the nearer the more).
