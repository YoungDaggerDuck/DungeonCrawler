# 0024: Saving: a folder to a world, files written whole, region files that name their tiles

- **Status:** accepted; changed in part by 0038 (a world that cannot be opened now keeps the title, which says why, where this window played a new world never saved) and by 0050 (a world of another version, earlier or later, is refused on the title and left as it is, where a newer one had a new world begun beside it)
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
`world.json`, `regions/r.x.y.bin`, and `.lock`. A new world's folder is the first free `world-1`, `world-2`, …

**One copy of the game to a world.** While a world is open its `.lock` is held (`Storage.Hold`: opened for
reading, which is all a lock needs, so a lock file left by another user still serves, and with no sharing,
which on Linux and macOS is an advisory lock), and a second copy of the game cannot open it
(`WorldInUseException`). The lock is let go of when the world is (`Saving.Dispose`, which `Playing.Close`
calls after its last save, and `App.Dispose` for a window that closes without having run), and by the system
when the game stops however it stops; the file itself stays, and means nothing. The graphics driver's
fallback (guide §3) starts the game again before the world is opened: FNA logs a missing driver while the
window is made, in `App`'s base constructor, and throws from native code right after, which ends the process
on Linux and macOS before anything can catch it, so `Program` starts the game again with OpenGL from its log
hook and ends with that run's exit code. It does so unless OpenGL was the driver asked for. Any other failure
before the first frame is the driver's doing only if FNA could not make the window or the graphics device
(`NoSuitableGraphicsDeviceException`); anything else (a missing font, say) is said as it is, the world is let
go of unsaved, and the game ends without starting again.

**A world that cannot be opened now is left as it is.** If another copy holds it, if its folder cannot be
written (no lock can be made: a file where a folder should be, a read-only disk, no permission), or if the
file system will not let `world.json` be read, or the opening check move a region file, even after a few
tries a tenth of a second apart (`SavedGame.Tries`), the world is not opened, and nothing of it is changed:
`WorldUnavailableException`.
The window then plays a new world that is never saved, says why in a sentence, and leaves the settings alone,
so that the world is gone on with next time. Only a file that is there and cannot be read for what it holds
is taken for lost. Each step the file system refuses (the lock, `world.json`, the region check, the folder of
worlds) is tried for up to 0.4 s, so a world that cannot be opened can take about 1.6 s to give up on at
worst.

**Files are written whole** (`Storage.Write`): to `name.tmp`, flushed to the disk, then moved into place with
`File.Replace`, the old one kept as `name.bak` (an old `.bak` is let go first, since Windows may refuse to
replace one). On Linux and macOS the folder is flushed after the move (`FolderSync`, `fsync` on the folder),
so that a move is on the disk before anything written after it: a region file before `world.json`. Reading
(`Storage.Read`) tries the file, then the `.bak`; a reader throws `InvalidDataException` for bytes it cannot
read, and errors of the file system itself are not taken for unreadable files. What cannot be read is set
aside as `name.unreadable-yyyyMMdd-HHmmss`, which nothing writes to. When the `.bak` is read instead, the file
it stood in for is set aside, and the copy that was read is written back in its place: the next start reads
it there and says nothing, and the `.bak` is still the copy kept before. Files are read with sharing that
lets a save replace them meanwhile. `Storage.WriteOver` writes a file whole in place of one not worth keeping
as the copy before, and leaves the `.bak` as it is (see below).

**A region file** (`RegionFile.cs`) holds the chunks of 32 × 32 chunk places: a header with its format, the
number of the save that wrote it and its place, then the names of its layers and of its tiles (a record's
tile id is an index into these), the records, and an FNV-1a checksum of everything, so that a torn or
damaged file is known. A record (`ChunkRecord.cs`) is the version of generation that made the chunk
(`Chunk.MadeBy`), its tiles and states in runs, layer by layer, and the JSON of the creatures and drops kept
with it if it was put away (decision 0026). Reading maps the file's layers and ids to today's by name; a name
not known any more becomes nothing, and the player is told so once in the session, each name once in the
details for the console. A record written with older names is written again with today's at the next save. A
region file of a later format than this game reads is a newer game's (`NotSupportedException`), never
damage: the world is left exactly as it is (see "Which world").

**world.json** (`WorldJson.cs`, read field by field as decision 0025 says) holds the small state: the seed,
the number of the save, the version of generation and the time the world was begun, the clock, the tick, the
session's random state, the numbers the next creature, drop and shot will have, which chunks were in the
world, the player, and the creatures and drops in the world in the order they are stepped. Things go by name,
never by id. The seed and the save's number have no default: without either, or with one that is not a whole
number (or a save number below 0), the file cannot be read, and the copy before it is opened. A default seed
would open another world, and a default number would refuse every region file.

**What is not saved**, because it is worked out again or is gone within a second: the generation queue (the
chunks still to be made round the player are listed again in the same order on the first tick), where
things were a tick ago, the tile aimed at, whether the player walks, shots in flight (each lives under a
second and costs no item), and struck tiles' health (§8.3: it heals in five seconds). A save at a moment with
a shot in flight or a tile struck loses those, and nothing else. The session's `Hash` covers everything that
is saved; the test of save, load and play on saves at moments with none of the two.

**A save that did not finish is not trusted.** A save writes its region files first and `world.json` last,
each whole, and each carries the save's number; a session numbers its saves on from its `world.json`'s.

- *On opening*, before anything of the world is read, every region file and `.bak` is looked at
  (`RegionFile.Peek`, `SavedGame.Sweep`). A region file from a save later than `world.json`'s was written by
  a save that stopped before its end: it is set aside, and its `.bak`, if that is of `world.json`'s save or
  before, is put back in its place; a `.bak` from such a save is set aside too. So a session finds only
  region files of its `world.json`'s save or before, and a number a lost save had can be taken again by a
  later save without the lost save's files being trusted.
- *While playing*, a region file is read from the disk only if this session has not written it (what it
  writes, it keeps as written), and one of a save later than `world.json`'s at opening is refused like a
  damaged one.
- *Within a session*, a save that fails after writing some region files leaves files of a save that did not
  finish. The next save writes over each of them in place (`Storage.WriteOver`), so its `.bak` stays the copy
  that belongs with `world.json` until a save finishes. The worker says which files it wrote whatever stops
  it, the file system or a fault of the game's own, so that none is mistaken for a file of a finished save.
- The opening check's moves, and every file set aside, are flushed to the disk with their folder.

So whatever moment the game stops at, the files on the disk hold one whole save: `world.json`'s, in its
region files or their `.bak`s. A region file that is *damaged*, not unfinished, is another matter: its `.bak`
is the copy from before the save that last wrote it, which may be older than `world.json`. Its chunks come
back as that copy has them, so what changed in them since is lost; what stood in the chunks `world.json`
lists is taken from `world.json` alone, and anything else read back whose number is already in the world is
left out, so that nothing is in the world twice (`Regions`).

**When.** `Saving` (`Game.Sim/Saves`) saves every 45 s of play (`Saving.Every`), and `Playing.Close` saves,
waits, and lets go of the world when the window closes. `Playing.Save` begins one for pausing (milestone 9),
and `Close` serves for leaving for the menu (milestone 10). A save copies what changed on the main thread
(`Regions.Snapshot`): the chunks marked changed since they were written, and `world.json`'s bytes. A worker
packs and writes them. One save at a time; closing waits for a running one and writes the last. A save that
fails leaves what it did not write marked as changed, says so, and the next save tries again.

**A file that cannot be read just now is never taken for lost.** A region file the file system will not let
be read (another program holds it, a permission) is tried once, and then once every half second of play
(`Regions.RetryAfter`, 30 ticks); nothing ever waits for it on the main thread. Meanwhile nothing of it is
made, kept or written: its chunks are not made from the seed but wait in the world's queue (decision 0026),
and a save that would write the region waits too, since a file is never written over unread; a waiting save
is asked for again half a second of play later, and tries the file itself. The player is told once that part
of the world cannot be read just now, and after six tries in a row (`Regions.TriesBeforeUnreachable`) that
it cannot be reached. The wait is counted in ticks, not by the clock, so that what a tick does never hangs on
the time of day. A file that cannot be read *at all* has been set aside, and its chunks are made again from
the seed.

**Which world.** `--seed n` plays a fresh world of that seed and never saves it (tests, screenshots, the art
lab); it reads whether the screen is calm from `settings.json` and writes nothing. Without it, the window goes
on with the world played last (`settings.json`'s `lastWorld`); if the settings do not say which (missing,
unreadable, or naming a world not there), with the world saved most lately (`SavedGame.MostRecent`: the
newest `world.json` or its `.bak`); and only if there is none, it begins a new world with a seed of its own
and saves it at once. A world that cannot be read, nor its save before, has what could not be read set
aside, and a new world is begun in a folder of its own; one saved by a newer version of the game (`format`
later than this game reads, in `world.json` or any region file) is left exactly as it is, and a new world is
begun beside it. The player is told in a short sentence at the top of the window (`Ui/Notices.cs`, which
keeps the last hundred); every notice goes to the console as well, with the reasons where there are some.

**Settings** are `settings.json`: the world played last, and whether the screen is calm (`--calm` asks for it
too). The interface's menus will add to it.

## Consequences

- A change to generation shapes only chunks nobody has seen: saved chunks keep their tiles and the version
  that made them. The plan is made again from the seed, so a change to it moves only what is not yet made.
- A chunk whose region file is lost is made again from the seed, and what lived in it is put there again,
  even if it had died: the player is told part of the world could not be read.
- A recovery is said once: what was read from a `.bak` is back in its place afterwards, so the next start
  finds nothing wrong.
- Region files once read are kept in memory for the session. For an endless world that will want trimming by
  distance; the first area touches four regions.
- While a region file is held by another program, its chunks are missing from the world, and the player
  cannot walk into them (a place with no chunk stops a body). If the player's own chunk is among them, the
  player stands in the dark until the file can be read; the screen says why.
- Opening a world can take up to 0.4 s longer for each step the file system refuses, about 1.6 s at worst.
- A file set aside, and a copy read from a `.bak` put back in its place, flush their folder to the disk. Both
  can happen on the main thread during play, when a region file read as the player comes near turns out
  damaged. That is rare, and costs a frame then; it is accepted.
- Anything new that decides what happens next must be saved (a field with a default) and hashed
  (`Hashing.cs`), or `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough` fails.
- A test that opens a world again must let go of it first (`OpenedWorld.Dispose`), as the window does.
- `tools/check.sh` takes its window shot with `--seed 1`; `tools/package.sh` starts the package with a data
  folder of its own and checks that it saved its world there.
- Each way a save can go wrong that review found is a test in `SaveRecoveryTests`.
