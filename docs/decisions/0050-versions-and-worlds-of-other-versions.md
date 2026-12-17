# 0050: A world opens only in the version that began it; worlds of other versions are refused on the title, untouched; generation's versions come from ranges

- **Status:** accepted, at the owner's word; it holds until the game's first release (see "After the first release");
  its ranges amended by 0062 (milestone 13 takes 20 to 39, milestone 14 40 to 59) and 0070 (milestone 16 60 to 79)
- **Date:** 2026-12-11

## Context

Milestone 12 changes generation many times over: passes, biomes, new kinds of rock, a ring and a great wall
(decisions 0045 to 0049). The guide's design for saves (§8.9 [new]) keeps each chunk with the version of
generation that made it (`Chunk.MadeBy`), so that a change to generation shapes only ground nobody has seen.
Kept so, a world begun before this milestone would meet the new world at seams: squared rimstone where the
ring should be, chunks of the old first area beside chunks of the new. The plan for the milestone, and its
review, weighed what that would cost: a frozen copy of the old generator in the tests, a fixture of an old
world, and seams to be guarded at every later change.

The owner settled it on 11 December 2026: "I'm fine with older worlds no longer working! I will create new
world!"

Two more things shaped the rule. Decision 0024 began a new world beside one saved by a newer version of the
game, which made two rules where one will do. And CI publishes a build at every push (decision 0037), which
the owner plays: an older build that opened a world it did not understand would turn the tiles it did not
know into nothing and save it, damaging it for good (the review's S1).

## Decision

- **A world opens only in the version of the game that began it.** `world.json`'s `format` is now 2
  (`WorldJson.Format`), and in format 2 its `begunWith`, the version of generation the world was begun with
  (`Plan.GenVersion`), is required, as its seed and save are. A world opens only if its format is 2 and its
  `begunWith` is this build's `Plan.GenVersion`, and only if no region file of it is of a later format than
  this build reads.
- **Anything else is another version's** (`AnotherVersionException`, a `NotSupportedException`): an earlier
  one (format 1, or a lower generation) or a later one (a later format of `world.json` or of a region file, or
  a higher generation). `SavedGame` turns it into `WorldUnavailableException`, so the title stays and says
  why, as decision 0038 does for a world held elsewhere:
  - "The world 'name' was made by an earlier version of the game, and cannot be opened. Begin a new world."
  - "The world 'name' was made by a later version of the game, and cannot be opened by this one."
- **Such a world is never touched.** Its lock is let go of. Nothing is written, nothing is set aside, no copy
  before is read in its place (`Storage.Read` passes `NotSupportedException` through, so a torn `world.json`
  whose copy before is another version's is not set aside either), no new world is begun in or beside its
  folder, and the settings are left alone. Continue offers it still, and says the sentence each time; New
  world begins another.
- **Later worlds go the same way** as earlier ones. This changes decision 0024, which began a new world beside
  one saved by a newer version: there is now one rule for both.
- **Older builds** see format 2 as a newer game's and leave the world as it is, by their own rule. So a world
  of this version is never damaged by opening it in an older build.
- **Nothing else changes in the files.** The region format stays 1, and every chunk record still keeps the
  version that made it (`Chunk.MadeBy`). Today it always equals the world's `begunWith`.
- **Versions of generation come from ranges**, so that one number never names two generators even while two
  milestones are built side by side: milestone 12 takes 4 to 19, and milestone 13 starts at 20. Each push that
  changes what generation makes takes the next number in its milestone's range, review fixes included, and the
  golden worlds are pinned again with it. When a milestone merges, its last number is final. A world begun by a
  preview build of one is refused by the other.

## After the first release

This rule is for a game nobody has yet been given to keep. It holds until the game's first release. A release
needs a policy that keeps players' worlds across updates, and this record says what such a policy would need,
so that the choice is ready when it is due:

- **Chunks already made stay as they were made.** That is the guide's §8.9 design, and the files already allow
  it: every chunk record keeps `MadeBy`. Opening would accept any `begunWith` up to this build's generation,
  and make only chunks not yet made with today's.
- **Seams.** Where old chunks meet new, the ground changes at a chunk's edge. Generation would want a way to
  close a seam cleanly (rock that meets rock), and the plan's lists (structures, key places) would have to be
  checked against the tiles before anything trusts them (`/go` and `/find` already read the tiles, decision
  0048).
- **The plan.** The plan is made again from the seed by today's code. A world begun with an earlier generation
  would need that generation's plan for whatever its kept chunks depend on, or a rule that nothing in the plan
  changes once released (each new part drawing from a generator of its own, as §8.8 already says).
- **Refusing only what cannot work.** Only a world whose format this build cannot read, or a later one, would
  still be refused.
- **A test** of an old world opened and played on, made by the old generator, not rewritten by the new one.

That would be a decision of its own, which relaxes this one.

## Consequences

- Every change to generation, from now until the first release, asks the owner to begin a new world. The pull
  request's "how to try it" says so.
- A preview build of one milestone refuses a world begun by another's.
- No world of this version is ever opened, written or set aside by an older build, and none of an older
  version by this one.
- Tests: `VersionTests` (earlier and later worlds through the title, the files compared byte for byte, the
  lock let go of; a world saved now says its version and opens again), `SaveFormatTests`, `SavingTests` and
  `SaveRecoveryTests` (a later game's world and region file refused and left alone).
