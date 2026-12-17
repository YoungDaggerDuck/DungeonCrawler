# sandbox

A top-down, tile-based pixel-art sandbox for one player: dig, build, fight and explore a dark, generated cave
world, lit by what you place. The game has no name yet; until it has one, its window and its data folder are
called `sandbox`.

It is written in C# on .NET 10 and FNA, with a small engine of its own. Every picture is painted in code, and
every sound and its music is synthesized in code.

How it looks now: the title (`docs/shots/now/title.png`), the start of a world (`docs/shots/now/window.png`)
and a meadow under the sky in the caves, motewings over it (`docs/shots/now/meadow.png`).

## To play

Download a build from the latest run of CI (`sandbox-win-x64` or `sandbox-linux-x64`), or build it
(`CLAUDE.md` says how) and start `build/bin/Game.Client/release/sandbox`.

The game starts at its title: Continue goes on with the world you played last, New world begins another (give
it a name and a seed, or keep the ones offered). Your world is saved as you play, every 45 seconds, when you
pause, when you leave for the title and when you close the window. It is kept in `%APPDATA%\sandbox` on Windows
and `~/.local/share/sandbox` on Linux (`--data folder` keeps it elsewhere). `--continue` skips the title;
`--seed n` plays a fresh world of that seed at once that is never saved. Each time a world is opened, fresh luck
is stirred in, so a fight lost is not the same fight when you load again; `--exact` opens it exactly as it was
saved, and the world's `luck.txt` says each opening's stir, for `--stir n` to play it again.

- W A S D walks. The pointer aims. The left button uses what is held. 1 to 0 and the wheel choose the slot.
- Tab opens your inventory. Click a stack to lift it and click a slot to put it down; the right button takes
  half or puts one; shift and a click moves a stack between the hotbar and the rest, or puts on what is worn;
  click outside to throw it. Above it, the Gear and Skills tabs: what you wear, and what you have got better at.
- C opens the crafting window beside the inventory: click a recipe, then Make; the wheel over it scrolls the
  recipes. Some things are made by hand, others at a workbench: aim at one and press E. The first things to
  wear (a moss hood, tunic and leggings, and a pebble charm) are made at the workbench, and making things
  levels up crafting, shown on the Skills tab.
- Your health is the hearts at the top left; the droplets beneath are your Glow.
- Enter opens the chat. Commands begin with a /: `/help` lists them (`/give`, `/spawn`, `/time`, `/find`,
  `/go`, `/felt`, `/glow`). `/felt` says which biome the place you stand in feels like, and what could come there. `/go mossdeep` or `/go cinderways` takes you to a biome of the ring past the rimstone,
  `/go shrine`, `/go gate`, `/go barrow` or `/go warren` to the nearest of those structures, `/go -83 112` to
  open ground near a place given in tiles, and `/go start` brings you back. `/find barrow` says where the
  nearest is.
- Two shrines stand in the first area, and two gates at its edge, sealed with rimstone: the next pick will open
  them onto the ring.
- Places of nature lie in the caves, some of them open to the sky: a glade in the first area and a pond in the dark,
  and in the ring meadows, groves of blossom trees, ponds and skywells. Walking in feels like stepping outside: the
  light comes up, the wind and the birds are heard and the song turns to daylight's; walking out, the cave closes
  round you again. `/go glade`, `/go meadow`, `/go grove`, `/go skywell` and `/go pond` take you to the nearest.
  Moths flutter over the meadows and frogs croak on the banks, from a couple of minutes into a world. Flowers
  picked and blossom trees gathered come back in some minutes.
- Escape pauses, and from there you can make the interface larger or smaller, turn the music and the sounds up
  (click) or down (right click), save and go to the title, or save and quit.
- A gamepad works too: Back opens the inventory, the d-pad and A, X, Y and B work it, the left shoulder swaps
  the gear and the skills, the right shoulder goes to and from the crafting window, Start pauses.
- You start in a torch-lit hall with a pick, eight torches, a sword and a bow.
- Hold the left button on earth to dig it, and walk over what falls. Stone is too hard for this pick.
- Cut roots with the pick for wood, and take up loose stones even with bare hands. Six wood and two stone make
  a workbench; at it, two wood and three stone make a stone pick, which breaks stone. Roots leave a stump and
  stones leave chips, and in some minutes there are roots and stones there again, whether you are near or not;
  a new click clears a stump or chips for good.
- Moss (a mossback leaves it) can be planted on earth or loam: hold it and click. In five to eight minutes it is a
  glowcap, which gives light, and one or two moss when taken up. `/time pass 8m` lets the time go by.
- Something lives behind the fence to the east. It cannot get out until you take a fence down.
- Three doors lead out into the dark. Set torches as you go. Creatures come of themselves in the dark, never
  on a lit tile or in a lit room you have closed: in the first area after a couple of minutes, sooner in the ring.

## To read

- `docs/engine-guide.md` is the specification for the engine and the code structure.
- `docs/roadmap.md` lists the milestones and how to try each one.
- `docs/art/style.md` says how the game is to look, and `docs/art/process.md` how its art is made and measured.
- `CLAUDE.md` says how to build, test and find your way around.
