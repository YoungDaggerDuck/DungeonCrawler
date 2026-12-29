# Milestone 29: twenty small places (step 7 of the plan)

"Pockets strewn by rule: geodes, hot springs, glowcap hollows, old mines, hermits' huts." The owner judges a sheet of all twenty first, then ten worlds.
Nothing of a look is built before he has picked.

## The twenty, as shown to him on 29 December (pictures 113 to 117)

| | Place | Where | What one finds |
|---|---|---|---|
| 1 | Geode | closed in rock, found by digging | crystals all round |
| 2 | Hot spring | the ash land | warm water under a fall; a bath gives hearts back; a beast may be in it |
| 3 | Glowcap hollow | moss land | one great glowcap lights the room; its dust fills Glow |
| 4 | Old mine | stone, slate | props, rails, a cart still full of ore |
| 5 | The hermit | moss land, a door in the rock | somebody who swaps things and knows a secret or two |
| 6 | The lonely tree | moss land, a hole in the roof | one tree in bloom, a bench |
| 7 | The weeping wall | moss land | water out of the rock into a pool; drink, fish |
| 8 | The nest | moss land | three eggs; the parents are near |
| 9 | The great shell | moss land | an empty shell, a light and a chest in it |
| 10 | Fire poppies | the ash land, warm ground | a flower for brews and dyes |
| 11 | The charcoal burner | earth | his mound smoulders; coal and wood |
| 12 | The cold forge | stone, a ruin | a famous smith's; something of his may lie about |
| 13 | The mother lode | slate | ore all at once |
| 14 | The blind lake | slate | black water, fish that live nowhere else |
| 15 | The bees | a green place | four hives; honey; Mo comes by |
| 16 | A camp in the valley | a green valley | whoever travels rests here |
| 17 | The stone circle | a green place | nine stones and a bowl that shines |
| 18 | The Keepers' garden | a green place, a ruin's paving | rare herbs among the flowers |
| 19 | The net-mender's landing | the coast | fish hung to dry, a place to fish from |
| 20 | The candles | stone | a miner's cairn; somebody still lights them |

## How they were drawn

- `tools/mockups/smallplaces.py`: what is new in them (great glowcap, rails, cart, prop, crate, nest, great shell, fire poppy, kiln, wood pile, hive, standing stones, candles, fish rack, swords,
  cairn, forge, bees, altar), exact shapes in flat tones as the chests and the ore are. `tools/mockups/hermit.py`: the hermit, one of the little folk.
- Tried in the game's own light: `stage/*.txt` are maps, `ZSmall.cs.txt` the test that lays each as a world by hand and paints it (a temporary test: put it into `tests/Game/` to use it, never commit it as `.cs`);
  a legend line may put a picture in place of a tile's own (`pic=`). `take.py.txt` hands it things that are drawn already, `pages.py.txt` lays the pages.

## How it would be built (waits for his yes)

**Laid by the tables there are.** Each place is a line of the structure table (`Structures.Small.cs`), nearly all of them grown in rings (`RingedRule`: lobes, a pool, patches, things strewn by rules), so that no two
are alike; the hermit's house and the cold forge are small stamps set into such a place. `In`/`Of` lines give a place its rarer sorts (a mine with a fork in its rails, a nest with one egg gone).

- Where: `StructureSite.OneIn` for the moss land and the ash land; the geode and the mother lode are hollows with no door (as in a mass, but in the land's own rock, so a site that says "closed"); the blind lake and the lode in slate
  are hollows of a mass (`InMass`); the camp, the bees, the stone circle and the garden stand under the sky beside a valley, joined to it (a site that says "beside a valley": a new sort of site); the landing stands on the strand
  (as the grottos are looked for: `Gen/Grottos.cs`).
- How often: together about one small place to two plots, each kind one plot in thirty to forty; the first of each sort near home (`Landmarks`) for what one should not miss: the hermit, the bees, the camp.
- A golden rule for each, reached from its door (`ReachTests`), ten worlds, their cost (`GenCostTests`).

**What stands in them** is kinds of tile over several tiles (`TileKind.Wide`, `Deep`, decision 0207), pictures written out from `smallplaces.py` by a script of its own.

**What one does there** is one system, `Sim/Nooks`, offered through `Wild` (E or a click): each a line of what it gives and how long until it gives again.

| Thing | What E does | Again after |
|---|---|---|
| Great glowcap | its dust: Glow whole | a game day |
| Hot spring | one sits in it (as in the Blushgrove); hearts come back while one sits | always |
| Weeping wall | a drink: a few hearts | some minutes |
| Cart, crates, casks | struck, they give what they hold | never |
| Nest | one egg (food, or for the hermit); its parents come | a game day |
| Great shell | a chest with a treasure (`Hoards`) | never |
| Hives | honey (food that mends slowly) | a game day |
| Kiln | charcoal for wood, as the furnace takes it | always |
| Bowl of the stone circle | one gift for a while, another each day | a game day |
| Candles | one lights the one that is out; luck in finding for a while | a game day |
| Hermit, Mo, whoever is at the camp | a talk, wares, news of a place not yet found (a pin on the map) | their own days |

**Order of work**: the things as tiles and the plain places (geode, glowcap hollow, lonely tree, weeping wall, nest, poppies, lode, lake, circle, garden, candles) → ten worlds → what one does there → mine, kiln, forge, shell →
the people (hermit, bees, camp, landing) → sounds, map pins, films, tests, records.
