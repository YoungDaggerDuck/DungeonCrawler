# 0038: The game starts at a title menu; leaving a world saves it; --seed and --continue go straight in

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The guide saves "on leaving for the menu" (§8.9), which needs a menu to leave for. Saving (decisions 0024 to
0026) keeps worlds in folders and continues the one played last, but a player had no way to begin another or
to choose. The window played one world from start to close.

## Decision

- **`Running`** (`Program/Running.cs`) is the game without its window from its first screen: the title, or a
  world being played (`Playing`), and the moves between them. The window owns one and draws whichever is shown;
  tests drive it with frames of plain input, as they do a `Playing`.
- **The title** (`Ui/TitleMenu.cs`, `TitleView.cs`, `Layout.Title.cs`) shows the game's name large ("sandbox"
  until the owner names it) and three buttons: **Continue** (the world played last, as saving opens it:
  `App.Open`), veiled when no world is kept; **New world**, a page with a free name and a seed of its own,
  both editable (the seed takes digits and a sign only), and **Begin**, which makes the world and saves it at
  once, or says what will not do (no seed, a name that is no folder's, a name taken); and **Quit**. The mouse,
  the keys (Up, Down, Tab, Enter, Escape) and the gamepad (d-pad, A, B) work it.
- **Its background** (`Program/Front.cs`) is the start room of a world of seed 1, never saved and never stepped
  after it is made, lit by its torches, with no player in it (`Scene.Build(showPlayer: false)`), the camera
  drifting slowly, a tile and a half each way, round the middle of the lit hall between its torches (not of the
  whole room, whose closet and pen are dark), under the menu's veil.
- **The pause menu gains "Save, go to title"**: the world is saved, waited for and let go (`Playing.Close`), so
  its lock is released and it opens again; Continue then opens it as it was left. A save that fails is said on
  the title. Once the first world is left, `--seed` and `--continue` are done with: Continue then goes on with
  the world played last, and the interface's size is kept again.
- **A world that cannot be opened now keeps the title** (this changes decision 0024's window, which played a
  new world, never saved, in its place). Another window has it, its folder cannot be written, or a file of it
  cannot be read just now: `App.Open` throws `WorldUnavailableException`, a data folder that cannot be used
  too, and the title stays, or is shown for `--continue`, and says why; the settings are left alone. Begin
  says "The world could not be made." for any such failure. Every sentence on the title goes to the console
  as well, with the file system's words.
- **A new world's name** is letters of the English alphabet, digits and dashes, 64 at most, and no name Windows
  keeps for a device (CON, NUL, COM1…), so that its folder is the same on every system; the fields keep only
  what may go in them, typed or pasted. A name any folder or file under the worlds has is taken
  (`SavedGame.Taken`), and `SavedGame.Begin` never begins a world into a folder that holds one, whole or not.
- **A press begun on the title** (Continue, Begin) is the new world's interface's until it is let go, so a
  button still held never uses what is in the hand.
- **The command line:** `--seed n` still plays that seed's world at once, never saved; `--continue` goes past
  the title as Continue does. `tools/check.sh` shoots the title in a data folder of its own, which the title
  only reads; `tools/package.sh` starts the package with `--continue` so that it still begins and saves a world.

## Consequences

- A world is left in only three ways, and each saves: the pause menu's two, and the window closing.
- The title's notices have their own band above the name; a world's notices stay with that world.
- Choosing among many worlds (a list) is not built: Continue and New world cover one player's first needs. A
  list goes with a later interface milestone if the owner wants one.
