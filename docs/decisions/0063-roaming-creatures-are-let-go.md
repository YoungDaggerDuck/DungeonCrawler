# 0063: Roaming creatures are let go far away and with their chunk; guardians are kept

- **Status:** accepted; how far (48 tiles) and how soon (20 s) are the owner's to judge by feel; a dying creature is
  let go too since fix round 1 (review 1, N1)
- **Date:** 2026-12-17

## Context

Decision 0026 kept every creature with its chunk, never letting one go, because every creature then was put by the
plan when its chunk was first made, and one let go would be gone for good. It foresaw this milestone: "When creatures
come from their own ground near the player, those that came so can be let go far away, as the guide says." The guide
(§8.6 [new]) lets wild creatures far away simply go, as the reference does past 110 tiles. The spawn director
(decision 0062) now brings ordinary creatures as the player plays, so a world that kept them all would fill its region
files with passing creatures, and keep the ring of loaded chunks crowded with ones the player will never meet.

## Decision

- **A creature the director brought roams** (`Mob.Roaming`), and is let go far from the player. Generation's creatures
  (the chambers' guardians, a structure's `C`) and the console's (`/spawn`) never roam, and are kept with their chunks
  as decision 0026 says.
- **Far away for 20 s** (`Spawning.LetGo.cs`): each tick every roaming creature in the world is looked at, stepped or
  not (those in the ring of chunks loaded and not stepped too, the review's S5). One more than `LetGoBeyond` (48)
  tiles from the player's tile, across or down, adds a tick to `Mob.FarFor`; any other has it set to 0. At
  `LetGoAfter` (1,200 ticks) it is taken out, leaving nothing (`Mobs.LetGo`: no drop, no sound). **One dying goes as
  well** (fix round 1): in the ring that is not stepped it would never end its dying, and would count to the most and
  to its cap for as long as it stood there. Its drop, if it was stepped at all, came at its first dying step, so
  nothing is lost. (The first build let a dying creature be, and could strand one so: review 1, N1.) The list is walked from last to first, as `Mobs.Step` walks it. It runs whether or not the director is
  quiet: quiet means nothing comes.
- **With its chunk.** A chunk put away (`Keeping.Away`) lets its roaming creatures go instead of keeping them, so region
  files never hold a passing creature.
- **Nothing asks whether it is seen.** At 48 tiles no creature notices the player (`Notices` is 8), and no window shows
  the world past 28 tiles (decision 0062).
- `FarFor` counts whole ticks, as the codebase counts waits. `Roaming` and `FarFor` are saved (`ThingsJson`: `roaming`
  with a default of false, `farFor` with 0) and mixed into `Hashing.Mob`, so a world saved and loaded lets go the same
  creatures on the same ticks.

## Consequences

- This changes decision 0026's "creatures far away are kept, not let go" for roaming creatures alone, as 0026 itself
  foresaw. A guardian is still kept wherever it stands.
- A creature that wanders back within 48 tiles starts its count again.
- `Spawning.LetGo` counts what was let go, far away or with a chunk: a session's own counter, for tests.
- Tests: `SpawningTests.ARoamingCreatureFarAwayIsLetGo` (at 1,200 ticks past 48 and not before; kept within 48; one in
  the ring not stepped too, and one dying there; with its chunk put away; guardians and `/spawn`'s kept; both fields through a save).
