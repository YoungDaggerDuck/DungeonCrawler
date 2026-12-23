# m19-temple: progress

The lead's log. The brief is `brief.md`; decisions 0120 to 0122 hold the choices.

## Now

Built, played through by script and filmed in the real window; pull request 22 (a draft), its checks green on Linux and Windows; the films are with the owner (23 December). Next, unless they say otherwise: the
ruins to this standard, with the torn map in them that points to a temple.

## With the owner now (23 December, 06:57: "This is amazing!")

- Asked for and done: no lotus in the basin (nor the pads beside it), no young tree in the fallen wing (generation 121), the game's own grass tile on top of the stone.
- Asked for: five versions of the stone "a little more detailed", with Core Keeper's bosses to learn from. `tools/mockups/stone_versions.py`, set in the hall by `look_stone.py`
  (`docs/shots/m19/stones-by-day.png`, `stones-in-the-dark.png`): carved, overgrown, crystal, horned, gatehouse. Only how such bosses are built was taken (an outline that breaks the square, one thing that shines, two or
  three materials, detail in clusters), nothing of how any looks. They pick; then its faces, its hands and its freed self are drawn for the pick and exported.

## Done

- **Pots** (`tools/mockups/masonry.py`): five shapes seen from high up, a dark mouth with an inner wall and a rim of thickness, one lying on its side; sent to the owner first.
- **The place** (decision 0120): `TemplePlan` in three maps, written by script from the approved mock-up with the way up drawn below it; letters with a state; ground of several tiles in one picture;
  tiles 107 to 150; pictures exported to `TempleDrawings.g.cs` and `SlabDesigns.g.cs`. Looked at beside the mock-up: `build/shots/temple/plain.png` and `lit.png`.
- **Moss** (decision 0121): `Moss`, `Overgrowth`, `MossCover`. Found on the way: a chunk's list of mossy tiles was not made again when a tile changed, which left bare rectangles; and pictures painted so many a
  frame starved the last chunk. `MossTests`.
- **The way up** (decision 0121): a torch in the moss, a failing lamp, a way that is choked with torches in a pot beside it. The lamp's chamber went black when it died, so that the lesson could
  not be seen; its embers light it now, and glowcaps the rest. Filmed: `TempleFilmTests.TheWayUp`, `build/shots/temple/way/`.
- **The fight** (decision 0122): `Sim/Waking/`. `TempleFighter` plays it knowing only what can be seen: ten turns of luck, 39 to 40 seconds each. Found on the way: lines of blocks overlapped
  so that it never came for a torch; a line could run through the stone; the stone flashed wholly white when struck; flowers stood in rows. `WakingTests`; filmed: `TempleFilmTests.TheFight`,
  `build/shots/temple/film/`.
- **Three to a world** (decision 0120): by plots, some worlds had none (seed 1 was one of them, which a test of saving found). `Landmarks` chooses their plots once.
- **Again**: an altar mask, its recipe, and what is found the second time.
- **A song** for the fight (`Music.Waking.cs`) and films with sound (`tests/Support/Film.cs`, `tools/film.sh`): daylight's calm song had played on under the fight.
- **Looked at in a world as it is played** (seed 1, `TheWayUp`): the choking moss stood in the dark at the end of the last room, the one thing there that has to be seen. It shines a very little now, and two
  glowcaps stand nearer. The glade's edge had notches a tile high in it, now bays.
