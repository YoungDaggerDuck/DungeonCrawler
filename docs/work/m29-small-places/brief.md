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

## The owner on the first sheet (29 December, 17:50)

> These are very good! Of course still need a lot of polish! I want some more that are also leaning into - enemy camps - more chests around these with eg accessories and other stuff (think of terraria many accessories and
> natural chests). More stuff that sort of not only looks like someone has been there but feels alive - can be interacted with. I want you to ultrathink these and come up with unique mechanics, engaging content and ideas - that
> make for a game you WANT TO explore. Not just to find another random camp but there is randomness and magic to it! Some perhaps also a tad larger etc! And are we adding larger world stuff later? Because let's not forget that!

Told him: larger world stuff is steps 11 to 15 (four lands and the volcano), 17 and 18 (the first great bosses' places) and stage 2 (the islands).

## What makes one want to explore: five dials, rolled for each place

1. **The sign**, what one notices first: light through a crack, smoke, a tapping in the rock, music, tracks, things that fly one way, a torch flame that leans, a scrap of a map. *The same sign never promises the same thing.*
2. **The place**: some forty kinds. No name on the screen when one comes in: one finds out.
3. **What is going on** as one arrives: asleep, at dice, a quarrel, a feast, packing up, somebody else was here first, beasts have moved in, somebody shelters here, it is golden (one in fifty).
4. **The catch**: how its chest opens, or what is asked (take or leave, sneak or fight, wake or let sleep).
5. **Where it leads**: a key, half a map, a name, somebody who turns up at the tavern afterwards. There is always one more question mark on the map.

A place is plain four times of five, so that one learns it; the fifth time it is not.

## The new places

| | Place | Size | What is new in it |
|---|---|---|---|
| 21 | Raven camp | small | thieves (the Unkindness, brought forward from step 25). Fight; or lift the key off the sleeping captain's belt; or open the cage and stand back: the beast in it is angry with them, not with you; or put on one of their masks and sit down at their dice |
| 22 | Raven hold | large | stakes, lamps, a bell. Cut the bell's rope first, or they all come. Somebody from the tavern sits in the cage. Three chests, the captain's own accessory |
| 23 | The light thieves | small | little ones who love light. A torch of yours is gone, a light bobs off down the tunnel; at its end a heap of everything that ever shone. Bring them something brighter and take what you like |
| 24 | The slime that ate a chest | small | one sees it hang in there, with a sword and a boot |
| 25 | The larder | middling | bundles on threads. Cut one down: a chest, a beast, a pedlar who thanks you, or her |
| 26 | The five fires | middling | light one, or all five: each brings worse things and a better chest. One's own choice how hard |
| 27 | The house of yesterday | large | an old lantern: in its light the ruin is as it was, walls, table, people, and doors that are rubble now. Carry it through |
| 28 | The pool with a room in it | small | the water mirrors a room that is not there, with a chest in it. Step in |
| 29 | The watchers | middling | stone figures that move only where it is dark. Torches hold them |
| 30 | The door with nothing behind it | small | two doors somewhere in the world that are one door |
| 31 | The well that swaps | small | throw something in, something else comes up |
| 32 | The night market | large | an empty clearing by day; on some evenings lamps, stalls, odd traders, a snail race one can bet on |
| 33 | The old shell gets up | event | feed it glowcaps; it walks off through the rock and leaves a tunnel behind it. Follow |
| 34 | Take it and run | long | a golden mole on a stone; the way out comes down behind you |
| 35 | The drowned room | middling | pull the plug: the water goes down ring by ring, and what lay under it is dry |
| 36 | Somebody knocks back | in the rock | strike a wall and hear three knocks. Dig toward them |

And chests that lie about by themselves, one kind to a land, each opening in its own way; a chest with legs that runs.

## What answers in each of the first twenty

1 the crystals ring when struck, each a note, and hum before one finds them · 2 whoever bathes there lets the others be, beasts too · 3 its dust makes *you* glow for some minutes · 4 get into the cart and ride ·
5 give him three things for the kettle and drink what comes of it · 6 sit down, and now and then somebody sits down beside you · 7 there may be a room behind the fall: walk through it · 8 an egg kept by a fire hatches at home ·
9 it gets up (33) · 10 they spit sparks when brushed: lead a beast through them · 11 mind his mound while he sleeps · 12 light the forge again, and the old smith works one more time, on something of yours ·
13 one of the lumps is not a lump · 14 something down there has a light too · 15 follow one bee home · 16 whoever sits there marks something on the map · 17 stand in the middle: another gift each day ·
18 plant a seed there and see what it becomes by morning · 19 pull up his nets: something else in them every morning · 20 light the one that is out, and the miner gets up, nods, and walks into the rock: dig where he went

## The owner on camps (29 December, 18:09)

> For eg camps. Maybe they come with either tents, campfires, benches, etc. whatever makes sense as for the type of enemies. If you slay them but don't remove their camp, they / it their type may reappear after some in game days.
> If you remove camp, maybe new camps can appear on the world where certain criteria are met.. to keep the work alive and not turn stale over time! This also makes sure they are not one offs eg if they drop items the player wants to farm!

**A camp lives** (told him so):

- Each kind of enemy has a camp of its own, and its camp has a *heart*: the thieves' fire, the beetles' nest, the slimes' pool, the light thieves' heap, the weaver's webs. Later lands bring theirs.
- Slain, but its heart stands: after two to four days one comes back and looks, the day after the others; the fire burns again, and its chest holds something again (its one special thing is given once, then what can be had again and again).
- Its heart and what stands round it taken away: nobody comes back there. The world keeps so many camps of each kind to a land; when there are fewer, a new one is founded after some days where it suits them: open floor enough, their own land, well away
  from the player's home, lights and beds, out of sight, near what they like (water, ore, a way the player has dug).
- Left alone it grows by the days: a fire and one tent; two tents, benches, a second and a third; a cage and somebody or something in it; a palisade, a bell, the captain and the better chest. More to fear and more to gain.
- What the simulation needs: a list of camps (place, kind, how far grown, the day of the last change), saved and hashed; a camp laid onto open floor at runtime tile by tile through the world's one door, never on what the player built; a purse of its own for those who live there.

## The owner's choice (29 December, 18:32 and 18:37)

> I like some of these! Suggest the "best ones" from the old and this new batch, and we can proceed with those for a start! Love a lot of what we are creating here!

> Replace somebody knocks bac kwit hdrowned room. I dont understand the watchers (more than you have torches? you can have as many as you like?) But let's make that work sure! Also have fire poppies, hot spring, The bees and the mother lode and the blind lake!
> Dont think we need this many chest mechanics! But sure some can require keys, some open at night etc. But dont feel like every chest should be a puzzle! Most are just fine, and some rarer ones can be!
> Love the video btw!
> Accessories. These are nice effects! Some should also just give e.g., move speed and defense, etc. Think more terraria accessories. Fine we can easily be creative etc. and have some nice mechanics, but in that case explain better!

**Seventeen places for a start:** raven camp (that lives), light thieves, slime that ate a chest, house of yesterday, five fires, watchers, old shell, drowned room; geode, glowcap hollow, old mine, hermit, fire poppies, hot spring, bees, mother lode, blind lake.
The night market waits for day and night (step 21), the hold and the larder until camps work; the rest is kept.

- **The watchers** (told him so): they move only when one is not looking. One looks where one points; whoever is before one is stone, whoever is behind comes nearer. Torches have nothing to do with it.
- **Chests**: most just open (oak everywhere, mossy in Mossdeep, ember in the Cinderways, deep in the harder rock, golden one in fifty). Three rare ones have a catch: strongbox (the captain's key), moon chest (by night), chest with legs (catch it).
- **Accessories**: sixteen plain ones with a number, fourteen with a trick, each said outright (`tools/mockups/trinkets.py`, `PLAIN` and `TRICKS`). Four worn at once.
- For later (step 8): two accessories made into one at a bench of the smith's.

> (18:45) Out with grasshopper leg - the strange cape already has that! Homeward bell is amazing - though not accessorie just item (but this is good, also for chests). Skipping boots too OP. Mole mitts too op. Firefly jar is good, but should be one-time use (otherwise too op). Bottled gale out.

So: sixteen plain ones, eight with a trick (magpie's hook, lamplighter's glove, canary, echo stone, thorn collar, slime button, grey feather, raven mask), and two plain things to use, the homeward bell and the firefly jar, which is used up.

> (18:48) Not smoke pot. Yes roll-out bridge. (maybe useful in some structures where chest is surrounded by water? Lets have that! Otherwise pretty good!
> I feel like we have a lot on our plate now! But once you have created, iterated on, perfected, and really polished every "site", then you can work on those items and accessories as well! Once they are done, pause and give me a summary of everything to evluate so we can approve etc.

**Order of the work** (told him so): 1 every site, built and polished (the seventeen, and a chest on a small island in the water); 2 the items and the accessories (seventeen items: the list in `docs/ideas.md` without the smoke pot); 3 then stop, and one summary of
everything with pictures, films and a build, for him to approve piece by piece.
