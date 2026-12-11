# 0024: Saving: a folder to a world, files written whole, region files that name their tiles

- **Status:** accepted
- **Date:** 2026-12-11

## Context

Step 7 of the guide's build order ends with saves: "the any-order test and the save-and-load test pass;
walking far generates and saves without a hitch". The guide's §8.9 says what a save is: derive, don't store;
small state as JSON with a default for every field; files written beside their old selves and moved into
place, the old kept as `.bak`; a save every 45 s of play, on pausing, on leaving for the menu and on closing;
an unreadable save falls back to the one before, and if that fails the game starts fresh and says why, having
set the unreadable one aside; settings in a file of their own; and each chunk kept once generated, with the
version that made it, run-length packed, in region files of 32 × 32 chunks, with a table of names in each
save so that ids can change and names never do (§8.3). The owner asked for saving now, before the interface.

## Decision

**Where.** The data folder is `%APPDATA%\sandbox` on Windows, `~/.local/share/sandbox` (or under
`$XDG_DATA_HOME`) on Linux and `~/Library/Application Support/sandbox` on macOS; `--data folder` puts it
elsewhere (`Engine.Platform.Storage`). It holds `settings.json` and `worlds/<name>/`, one folder to a world:
`world.json` and `regions/r.x.y.bin`. A new world's folder is the first free `world-1`, `world-2`, …

**Files are written whole** (`Storage.Write`): to `name.tmp`, flushed to the disk, then moved into place with
`File.Replace`, the old one kept as `name.bak` (an old `.bak` is let go first, since Windows may refuse to
replace one). Reading (`Storage.Read`) tries the file, then the `.bak`; a reader throws `InvalidDataException`
for bytes it cannot read, and errors of the file system itself are not taken for unreadable files. What cannot
be read is set aside as `name.unreadable-yyyyMMdd-HHmmss`, which nothing writes to; when the `.bak` is read
instead, the file it stood in for is set aside first, so the next save keeps the good copy as its `.bak`.
Files are read with sharing that lets a save replace them meanwhile.

**A region file** (`RegionFile.cs`) holds the chunks of 32 × 32 chunk places: a header with the number of the
save that wrote it, its place, the names of its layers and of its tiles (a record's tile id is an index into
these), the records, and an FNV-1a checksum of everything, so that a torn or damaged file is known. A record
(`ChunkRecord.cs`) is the version of generation that made the chunk (`Chunk.MadeBy`), its tiles and states
in runs, layer by layer, and the JSON of the creatures and drops kept with it if it was put away (decision
0026). Reading maps the file's layers and ids to today's by name; a name not known any more becomes nothing,
and is said. A record written with older names is written again with today's at the next save.

**world.json** (`WorldJson.cs`, read field by field as decision 0025 says) holds the small state: the seed,
the version of generation and the time the world was begun, the clock, the tick, the session's random
state, the numbers the next creature, drop and shot will have, which chunks were in the world, the player,
and the creatures and drops in the world in the order they are stepped. Things go by name, never by id.

**What is not saved**, because it is worked out again or is gone within a second: the generation queue (the
chunks still to be made round the player are listed again in the same order on the first tick), where
things were a tick ago, the tile aimed at, whether the player walks, shots in flight (each lives under a
second and costs no item), and struck tiles' health (§8.3: it heals in five seconds). A save at a moment with
a shot in flight or a tile struck loses those, and nothing else. The session's `Hash` covers everything that
is saved; the test of save, load and play on saves at moments with none of the two.

**A save that did not finish is not trusted.** A save writes its region files first and `world.json` last,
each whole, and each carries the save's number. A region file whose number is later than `world.json`'s is
from a save that stopped before its end: it is refused like a damaged one, and its `.bak`, which is from the
save that `world.json` belongs with, is read. So whatever moment the game stops at, the files on the disk
are one whole save.

**When.** `Saving` (`Game.Sim/Saves`) saves every 45 s of play (`Saving.Every`), and `Playing.Close` saves and
waits when the window closes. `Playing.Save` begins one for pausing (milestone 9), and `Close` serves for
leaving for the menu (milestone 10). A save copies what changed on the main thread (`Regions.Snapshot`): the
chunks marked changed since they were written, and `world.json`'s bytes. A worker packs and writes them.
One save at a time; closing waits for a running one and writes the last. A save that fails leaves what it did
not write marked as changed, says so, and the next save tries again.

**Which world.** `--seed n` plays a fresh world of that seed and never saves it (tests, screenshots, the art
lab). Without it, the window goes on with the world played last (`settings.json`'s `lastWorld`), or begins
a new one with a seed of its own and saves it at once. A world that cannot be read, nor its save before,
has what could not be read set aside, and a new world is begun in a folder of its own; one saved by a newer
version of the game (`format` later than this game reads) is left exactly as it is, and a new world is begun
beside it. A region file that cannot be read has its chunks made again from the seed. The player is told in
a short sentence at the top of the window (`Ui/Notices.cs`); the reasons go to the console.

**Settings** are `settings.json`: the world played last, and whether the screen is calm (`--calm` asks for it
too). The interface's menus will add to it.

## Consequences

- A change to generation shapes only chunks nobody has seen: saved chunks keep their tiles and the version
  that made them. The plan is made again from the seed, so a change to it moves only what is not yet made.
- A chunk whose region file is lost is made again from the seed, and what lived in it is put there again,
  even if it had died: the player is told part of the world could not be read.
- Region files once read are kept in memory for the session. For an endless world that will want trimming by
  distance; the first area touches four regions.
- Anything new that decides what happens next must be saved (a field with a default) and hashed
  (`Hashing.cs`), or `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough` fails.
- `tools/check.sh` takes its window shot with `--seed 1`; `tools/package.sh` starts the package with a data
  folder of its own and checks that it saved its world there.
