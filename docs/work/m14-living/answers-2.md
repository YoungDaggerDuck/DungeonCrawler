# m14-living: answers to review 2

The review is `review-2.md` (of 0ef706a). This round has three commits:
- a8ef84d: the must and the nits;
- b1b165c: the merge of `m13-structures` at 48fde40, which the lead asked for;
- the commit that holds this file and the progress log.

The full `tools/check.sh` passes: **532 passed, 0 failed**. Generation is **version 41**.

## Must fix

### M1. Decision 0063 says a dying creature is not let go: fixed

0063 now says that one dying goes as well, and why. In the ring that is not stepped, a dying creature would never end
its dying, and it would count to the most and to its cap while it stood there. Its drop, if any, came at its first
dying step. The decision also gives the history (review 1, N1), adds "and one dying there" to what its test checks,
and marks the change in its status line.

I then read the other m14 documents for sentences that round 1's fixes had made false:

| Document | What it said | Now |
| --- | --- | --- |
| 0060 | the place's band is in `Layout.Covers` | in `Covers` and among `Layout.Parts` |
| 0062 | its tests stopped at the first build; the crowd was described loosely | lists round 1's tests; says a creature comes only where fewer than its crowd stand, as `Holds` does |
| 0064, CLAUDE.md, `structure.md` | — | already said what S4 made true (the reviewer found the same) |
| `owner.md` | the arrival film's numbers | carry the new generation's numbers (see the merge) |

## Nits

- **R2-N1** (0044's status): fixed. The status now reads "changed in part by 0060 (in a world the song is the felt
  biome's, the cave's where it names none)". The "By place" line says the same.
- **R2-N2** (`owner.md` §1 says more than its table): fixed, against this build's numbers at generation 41.
  - Each cell of the table gives the seconds at which a creature came, how many were let go, and how many roamed at
    the end. Each row names its cap.
  - The prose says what the table shows:
    - the first creature comes one to two and a half minutes after the calm;
    - then they come irregularly, sometimes several within a minute;
    - a place fills towards its cap, and the start does not always reach it in ten minutes;
    - a creature that wanders more than 48 tiles off for 20 s is let go and replaced even while the player stays put.
      In three of the six runs one was, and in two of them another came after.
  - The owner's question now says that only a creature that wanders off makes room.
- **R2-N3** (the song line is outside the cost tests): fixed.
  - The line is now `Playing.FollowSong`.
  - `InterfaceCostTests.AFrameNamingAPlaceMakesNothingNew` counts it each frame. The test gives mossdeep the title's
    song and hears it through a soundscape over an offline mixer.
  - A new test, `InterfaceCostTests.ChangingTheSongMakesNothingNew`, counts 240 changes of song.
  - `SongBook.Named` is a plain loop now.
  - Checked by mutation:
    - a song line that allocates fails the first test;
    - `Named` with its old lambda fails the second.
- **N5** (m13's): closed by the merge. The merged `PlotTests.NoPlotDoesMuchWork` is m13's version byte for byte, and
  it counts work, not time.

## The merge of `m13-structures` (48fde40)

The merge is b1b165c, a merge commit with no rebase and no force.

**Generation**
- m13's fixes change what generation makes, so `Plan.GenVersion` is now **41**, the first number above m14's 40.
  This follows decision 0062's rule for m13's changes, and 0062 now records it.
- I pasted the golden hashes the failing test printed and copied `build/golden/*.txt` over `tests/Golden/`. The text
  files git merged were already identical to what the build wrote.

**Conflicts.** Both sides were kept:
- `Plan.GenVersion`'s history;
- the walk's counters (m13's plots planned in a chunk's turn, beside m14's creatures counted by felt biome);
- CLAUDE.md and the roadmap.

**`LifeTests`**
- m13 added a check that a biome's life rules, set to teem, pass over a structure's place for a creature. It could
  not compile here, because m14 retired those rules (decision 0062).
- Its meaning is kept as it now holds: in four ring structures' chunks, every creature generation puts stands on a
  structure's place for one.
- The check above it, that each place holds exactly one creature, is m13's own and passes.

**m14's tests that lean on generation**
- All pass, and what they print still means what they say:
  - felt biomes (the bands are felt as rimstone at 117 to 119 of 120 places);
  - the game's lines bring each creature where its line says;
  - the barrow's guardians are put once and kept;
  - the director's cost beside a barrow;
  - `/go`;
  - the walk.
- The walk's rates moved a little: mossdeep 1.7 creatures a minute, cinderways 2.6. `owner.md` gives the new numbers.

**Screenshots and films.** I compared each committed shot with this run's, and opened and looked at every one that
changed:
- **The arrival film**: the mossback now comes 44 tiles off at 113 s, off the window, and is walked to until it stands
  in the carried light. Every caption reads true. `owner.md` §4 says it.
- **The structure films and stills** (`docs/shots/structures/`, and `docs/shots/now/gate.png`, which is
  `gate-1-hall.png`):
  - The tiles are as m13 left them.
  - What changed is m14's: the felt biome's name at the top ("Cinderways", "Rimstone"), and creatures in other places,
    now that only guardians are put and the rest come of themselves.
  - Taken again and committed.
- **The view sheet and the 32:9 frame**: byte-identical, since mossdeep's start room is unchanged.

The other differences under `docs/shots/` are older milestones' records, which no milestone re-takes, so I left them
as they are.
