# The board

What runs now, where, and what comes next. The lead keeps it, and updates it whenever an agent starts, stops
or finishes. A session that finds work in hand reads this first (`docs/work/process.md`, "When the usage limit
stops work").

## Now

| Milestone | Brief | Step | Agent | Worktree | Pull request |
| --- | --- | --- | --- | --- | --- |
| work-process | `docs/work/process.md` | written by the lead | lead | `/home/claude/dungeoncrawler` | 13 |
| m11-sound | `docs/work/m11-sound/` | done: three review rounds, the last with no must or should; CI green at 0337e4e | — | `/home/claude/dc-m11-sound` | 14, ready |
| m12-world | `docs/work/m12-world/` | done: two review rounds, the last with no must or should; CI green at df57798 | — | `/home/claude/dc-m12-world` | 15, ready |
| m13-structures | `docs/work/m13-structures/` | done: three review rounds, the last with no must or should (48fde40, version 29, 438 tests) | — | `/home/claude/dc-m13-structures` | 16 (ready) |
| m14-living | `docs/work/m14-living/` | done: three review rounds, the last with no must or should; `m11-sound` and `m13-structures` merged in (00a8e4f, version 41, 532 tests) | — | `/home/claude/dc-m14-living` | 17 (ready) |
| m15-growing | `docs/work/m15-growing/` | done: two review rounds, the last with no must or should; its three nits fixed (74b0b04, version 41, 552 tests) | — | `/home/claude/dc-m15-growing` | 18 (ready) |
| m16-natural-places | `docs/work/m16-natural-places/brief.md`, `plan.md` | steps 1 to 14 done (a256334, version 61, 595 tests); review 1 of them: 2 must (a light test that cannot fail; the greatfern), 5 should (round places square, the skywell no oasis, the flat meadow, docs), 8 nits, for a fix round after step 19; steps 15 to 19 build | builder | `/home/claude/dc-m16-natural-places` | — |

## Next

- m13's review 3 left one nit for the next change to generation: the first bay of a structure draws its place,
  distance and radius from one hash (`Clearing.BaysOf`). m16 changes generation, so its builder takes it.
- Sound (m11) is in the line since m14's fix round 1 (merge 7d65e11).
- `work-process` (this board, process.md, and CLAUDE.md's "one cohesive world" note of 17 December) is not in the
  line m12 → m16. Merge it into `m16-natural-places` as its first step, so the builder's CLAUDE.md holds the owner's note.
- m16-natural-places (`docs/work/m16-natural-places/brief.md`), at the owner's asking: ponds, meadows,
  groves, an oasis, each a definition placed like structures, with light, sound, critters and growth. Planned now;
  built after m15.

- m12-world builds once its plan is reviewed, after m11-sound's builder hands over to its reviewer (one
  builder and one reviewer at a time, pipelined).
- Then content, a milestone each: things to find, more creatures, the next pick, what lies past the rimstone.

## Stopped agents

- 17 December, 17:30: the five-hour limit stopped the m16 builder in step 10 (7f31d62 pushed, the film test uncommitted); resumed at 17:34 from its own transcript.
- 11 December, about 21:00: the weekly usage limit stopped the m12 fixer, the m13 builder and the m14 plan
  reviewer. All three were resumed on 17 December from where they stood; nothing was lost.
