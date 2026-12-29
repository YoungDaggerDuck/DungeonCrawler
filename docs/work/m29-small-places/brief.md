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
