# Roadmap

Each milestone ends in something to try, with a line saying how. One branch and one pull request a milestone.
The order is the engine guide's build order (§13), steps 1 to 6, and then a first area. One milestone, "the look",
was added by the owner after the third and comes before play; another, walls as blocks, after the seventh.
Saving then finishes the guide's step 7.

| # | Milestone | Status | How to try it |
| --- | --- | --- | --- |
| 1 | **Foundations.** The four projects, FNA and StbTrueTypeSharp as submodules, the native build script, a window, the test runner, one build-and-test script, CI on Linux and Windows, `--shot`. | Done: pull request 1 | `tools/check.sh`, then open `build/shots/window.png`: an empty window in the ink colour. |
| 2 | **The renderer.** The CPU canvas, the GPU renderer with its blend modes and three depth modes, the atlas, text. | Done: pull request 2 | `tools/check.sh Renderer Images Text`, then open `build/shots/m2/`: every blend mode, the depth test, a thousand sprites in one batch, and the font's review sheet. |
| 3 | **The world on screen.** Tile tables, chunks, the one door for change, the camera, the ground pass and the standing pass. | Done: pull request 3 | `tools/check.sh`, then start `build/bin/Game.Client/release/sandbox`: a small hand-made cave with a figure in it. `build/shots/m3/` has the figure hidden behind one wall and in front of another. |
| 4 | **Light.** Stamps along lines of sight, the bounce, glow and halos. | Done: pull request 4 | `tools/check.sh`, then start the game: the cave is dark but for its torches. `build/shots/m4/torch-room.png` shows the floor behind a wall staying dark. |
| + | **The look.** Asked for by the owner after milestone 3, with reference pictures: walls on their own tiles with dark tops, as the references have them; terrain painted from the world so that neighbours match; no ink outlines; a figure of the references' proportions; and an art lab that stress-tests, measures and scores the art against the references. | Done: pull request 5 | `tools/check.sh`, then `tools/artlab.sh`, and open `build/artlab/terrain.png`, `creatures.png` and `cohesive.png`: ours beside the references. Start the game to see the cave. `docs/art/log.md` has the rounds. |
| 5 | **Play.** The fixed tick, the session, intents from keyboard, mouse and gamepad, bodies, digging and placing with wall health, drops, a hotbar. | Done: pull request 6 | Start the game. W A S D walks; hold the left button on earth to dig it (four strikes of the wooden pick), and see it ring off stone; walk over what falls; press 3 and click to put the earth back; press 2 and click to set a torch. `build/shots/play/tunnel-film.png` is a scripted run, frame by frame. |
| 6 | **Fighting.** Shapes and layers, blows, shots, the one function that lands a hit, a first creature with its states, the player's health, dying and waking again. | Done: pull request 7 | Start the game and go south-east: a mossback waits there. It rears up before it bites. Press 3 for the sword and click to strike it; press 4 for the bow and shoot over the fences. Let it kill you, and wake where you began. `build/shots/fight/fight-film.png` is a scripted fight, frame by frame. |
| 7 | **A first area.** A cave made from a seed, about 200 × 200 tiles, made chunk by chunk as the player walks, with a start room that holds one of everything, and golden worlds. With it the first playable is done. | Done: pull request 8 | `build/bin/Game.Client/release/sandbox --seed 1`, and do what the list below says: dig the earth in the hall, try the stone, shoot over the fences, set a torch by the dark closet, take down a fence of the pen and fight what comes out, then leave by a door and walk until the cave kills you. `build/shots/first-playable/` is a scripted run of all of it, a frame for each. `sandbox --overview out.png --seed n` paints a seed's whole area. |
| + | **Walls as blocks.** Asked for by the owner on seeing the first area, with six more reference pictures: a wall stands a tile and a half tall on the screen, a top half a tile up over a face a tile high, and reads rightly in a room, a dug tunnel and alone. Then, on seeing the first blocks: rock is rounded and made of stones, a block alone has a top over a square face, edges run in curves, two kinds of wall join with no seam, and walls throw shadows. Then, the owner's choices: a top is seen half a tile in from every edge, in two rows of stones, so thin walls are stones all over, and the black fades in through dark greys. All twenty-five references gone through for walls, twice (`docs/art/walls.md`). | Done: pull request 9 | Start the game and look at the hall's walls, the pillar and the earth beside it; dig a tunnel one tile wide east and then north. `tools/check.sh`, then open `build/shots/walls/cases-lit.png`: every case of a wall under torches. `tools/artlab.sh`, then open `build/artlab/terrain.png`: ours beside the references. |
| 8 | **Saving.** The world kept in the data folder: the player's own (`%APPDATA%\sandbox`, `~/.local/share/sandbox`) or `--data`. Files written whole beside their old selves, the old kept as `.bak`, and what cannot be read set aside, never written over. A world's small state as JSON with a default for every field; its chunks in region files of 32 × 32 that name their tiles, with a checksum, and a save that did not finish not trusted; one copy of the game to a world, which it holds while it plays. The world put away beyond five chunks of the player and brought back as it was left; creatures beyond four not stepped. Saves every 45 s of play and on closing, copied in a moment on the main thread and written by a worker. Without `--seed` the game goes on with the world played last (or saved last); `--seed n` is fresh and never saved. A settings file of its own. A short notice on screen when something could not be read. | Done: pull request 10 | Start the game (no `--seed`): a new world is begun and saved. Dig the earth in the hall, set a torch, close the window, start the game again: it is as you left it. `tools/check.sh Saving` plays a run straight through and saved, loaded and played on at five moments, and walks forty chunks and back saving as it goes; `build/shots/saving/` has the same place before closing and after opening, a tunnel left far behind and come back to, and the notice of a world that could not be read. `tools/check.sh SaveRecovery` plays each way a save went wrong in review. |
| 9 | **The interface.** One layout at a scale of its own; the heads-up display (health in hearts, Glow in droplets beneath, the hotbar as wells, the name of what is held, notes); the inventory of forty slots with no title, worked by mouse and gamepad, its moves orders carried out at the next tick; above it a page of gear (head, body, legs, trinkets, enchantments; armour where hits land) or skills (digging, melee, ranged, walking, levelled by use); chat with the developer's console (`/give`, `/spawn`, `/time`, `/find`, `/glow`, `/help`); pausing, saved once; no window but the pause menu over the player. The art lab's interface group. | Done: pull request 11 | Start the game. Tab opens the inventory: click a stack to lift it, click a slot to put it down, right click for half, shift and a click to move it across or to put on what is worn, a number key over a slot to swap it with the hotbar; click outside to throw it. Try `/give moss-hood` and shift and a click on it; click the Skills tab. Enter opens the chat: try `/give stone 20`, `/glow 10` and `/find mossback`. Escape pauses. With a gamepad: Back, the d-pad, A, X, Y, B, the shoulders and Start. `build/shots/interface/` is a scripted run, a frame for each. |
| 10 | **Crafting, and the title menu.** Recipes as a table, made by an order at the next tick, at a workbench within four tiles or by hand; a crafting window in the strip beside the inventory and its page, its recipes scrolled, by mouse, keys and gamepad; crafting a skill that levels by making and locks nothing; a moss hood, tunic and leggings and a pebble charm made at the workbench. The first loop: roots cut for wood and loose stones taken up, a workbench, a stone pick that breaks the stone a wooden pick rings off; rimstone past the first area (generation version 2). A title menu (Continue, New world, Quit) over the start room; the pause menu's "Save, go to title"; `--continue`. With it the guide's step 10 is done: a scripted test crafts a pickaxe by clicking. | Done: pull request 12 | Start the game: the title shows. New world, then Begin. Cut the roots by the earth in the hall with the pick, take up the loose stones by the pillar, and find more in the cave. Press C: choose the workbench and click Make. Hold it, set it down, aim at it and press E: make a stone pick, and dig the pillar. Try `/give moss 13` and make the things to wear (the wheel over the window scrolls to them), then look at the Skills tab. Escape, then "Save, go to title", then Continue. `build/shots/crafting/` is the loop played by a script, a frame for each moment. |

## The first playable is done when

Started with `--seed 1`, a new player can do all of this, and a scripted play test does each of them too:

- walk a figure with three facings round a torch-lit starting room, by keyboard and mouse or by gamepad;
- dig through earth, fail to dig stone with a weak tool, pick up what falls, and place it again;
- set a torch, and see the floor behind a wall stay dark;
- loose an arrow that flies over a fence and stops at a wall;
- be noticed, chased and struck by a creature; strike it back, see it flash and be pushed; kill it and take
  what it leaves;
- die, and wake where they started.

`tests/Game/FirstPlayableTests.cs` is that test. It plays with keys, a pointer and a gamepad through the game's
own frame, and takes about 65 seconds of play.

## Not now

The endless world, saving, sound, the full interface and crafting, liquids that spread, farming, machines,
bosses, co-op. The seams the guide describes for them are left (the simulation raises its sound events, with
nothing listening yet), and none of them is built.

## After the first playable

- **Walls as blocks** came first (the table above), then **saving** (the guide's step 7, which the first
  playable had left).
- Then, in the owner's order: **the interface** (the guide's step 10, first half: the layout, the HUD, the bag,
  chat commands, pausing) and **crafting** with a **title menu** (step 10's second half: recipes, crafting by
  clicking, a menu that saving leaves for): the table above.
- Next, at the owner's asking (11 December 2026): structural and scalable setups for **sound** (the guide's
  step 9 and §10) and for **world generation, biomes and structures** (§8.8), each a milestone made by the way
  of working in `docs/work/process.md`; `docs/work/board.md` says where each stands. Then content, a milestone
  each (11): things to find in the cave, more creatures, the next pick, and what lies past the rimstone.
- From the walls work, when its turn comes (`docs/art/walls.md`, "What is not matched yet"): the grain of
  the stones of a top, walls of other makes (strata, planks, brick), and a fence that is drawn by which way
  it runs.
