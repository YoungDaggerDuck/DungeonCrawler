# 0064: Fresh luck on opening: a stir from the operating system, into the session's chance alone, kept and said

- **Status:** accepted, at the owner's word ("I want a good degree of randomness in the game (like terraria)", and then
  "Fresh luck after reload sounds good!"); that a new world begun from the title is stirred too is recommended, and
  the owner's to judge
- **Date:** 2026-12-17

## Context

Until now a world saved and opened again went on exactly as if it had never been closed: the session's random state
is saved and hashed (decisions 0024 and 0025), so reloading replayed the same luck, and a fight lost could be had
again blow for blow. The owner wants the randomness of a living world: luck that is not replayed by loading. The lead
confirmed how: the stir comes from the operating system; it is recorded in the save and in the log, so that a session
can be played again; an exact mode, for tests, skips it; and it never touches the world's layout. The plan for
milestone 14 (`docs/work/m14-living/plan.md`, §5) and its review (`review-plan.md`, S2, S11, N11) shaped the rest.

## Decision

- **What is stirred: the session's chance alone** (`GameSession.Random`). Generation draws from the plan's own
  generators and salts (`Gen/Parts.cs`), never from the session's, so no chunk, plot or placement can move:
  `Luck.Stirred(state, stir) = Hash.Bits(state, stir, Luck.StirSalt)`, one to one in the state for a given stir.
- **Where:** `SavedGame.Open`, `Begin` and `Continue` take a stir (`uint?`), and `NewGame.Start` too, for `Begin`. With
  none, a world opens exactly as it was saved. Every test that opens through them opens as before unless it gives one.
- **Who stirs: the window.** `App.Open` (Continue, and the title's Continue) and `Running.Begin` (the title's New
  world) ask `App.StirFor(options, entropy)`: nothing with `--exact`, for the whole run; `--stir n`'s number, for the
  first opening of the run only (it is done with once the first world is left, as `--continue` is); else 32 bits from
  the operating system (`Engine.Platform.Entropy.Fresh`, `RandomNumberGenerator.Fill`), or from the entropy function a
  test gives. `App.Open` and `Running` take that function with no default (fix round 1): the window (`App`) is the one
  place that names `Entropy.Fresh`, and a test gives `TestLuck.Never`, which fails the test if it is drawn. `--seed n` stays exact always, and `--exact` or `--stir` beside it is refused, as
  are the two together and a stir that is not a whole number from 0 to 4,294,967,295 (`Options`). The simulation
  never reads the operating system, as it never reads the clock.
- **A new world begun from the title is stirred too** (recommended): two worlds of one seed are one place with two
  lucks. It is kept as save 0's opening, at tick 0.
- **Recorded three ways:**
  - **`luck.txt`** in the world's folder (`SavedGame.LuckFile`): at every stirred opening and new world, before the
    first tick, a line is added and flushed (`Storage.Append`): `save S, tick T, stir N, <UTC time>`. So a crash in
    the first 45 s, the case a replay is most wanted for, still leaves the stir. It is not part of a save: no save
    reads it, and it cannot tear one. If it cannot be written, the console says so and the world opens anyway. A
    world that is not opened (another version's, one held elsewhere) gets nothing written.
  - **`world.json`'s `stirs`**: `{save, tick, stir}` for each stirred opening, the newest 64 kept
    (`WorldJson.StirsKept`), read field by field with an empty default (`SavedWorld.Stirs`), carried by `Saving` as
    it carries `begunWith`, written from the next save on. Not hashed: the random state it made is.
  - **The console** (`OpenedWorld.Details`): "Luck was stirred with N at tick T (opening save S); --stir N opens it
    so again."
- **To play a session again exactly:** put the world's folder back as it was saved before that opening and open it
  with `--continue --stir N`. To play on exactly from the last save: `--exact`. An exact opening writes nothing of luck.
- Pausing and saving within a session stir nothing; only an opening does.

## Consequences

- Saved, loaded and played on is still played straight through for every test that opens without a stir
  (`SavingTests`). **Every test that opens or begins a world through the window's path does so exactly**, so that it
  plays the same every run (the guide's §8.2): its command line comes from `TestLuck.Exactly` (`--exact` unless it says
  `--seed` or `--stir`: `SavedWindowTests.With`, `SavingPicturesTests.With`, the game run as a process), from
  `TitleDriver.Start` (always `--exact`) or from `Options { Exact = true }`, and its entropy is `TestLuck.Never`. A test
  that forgets fails at once with a sentence saying so, instead of playing on with luck no one kept. Only `LuckTests`
  stirs, from numbers of its own, and it checks that no other file names `Entropy.Fresh`. (The first build gave the
  entropy a default, and about twenty window tests drew the operating system's luck unasked: review 1, S4.)
- A bug report needs the stir: it is in `luck.txt`, `world.json` (the newest 64) and the console. A replay of an older
  session needs the folder as it was before that opening; neither is automatic.
- Tests: `LuckTests` (a stir moves chance and not the world; kept in the save and the log, and not for a world
  refused; a given stir plays the same twice; an exact opening stirs nothing; the window stirs each opening with its
  entropy, a new world from the title too, `--stir` only the first opening of a run; no test draws the operating
  system's luck), `OptionsTests`.
