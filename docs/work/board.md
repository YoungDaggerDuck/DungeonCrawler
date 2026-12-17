# The board

What runs now, where, and what comes next. The lead keeps it, and updates it whenever an agent starts, stops
or finishes. A session that finds work in hand reads this first (`docs/work/process.md`, "When the usage limit
stops work").

## Now

| Milestone | Brief | Step | Agent | Worktree | Pull request |
| --- | --- | --- | --- | --- | --- |
| work-process | `docs/work/process.md` | written by the lead | lead | `/home/claude/dungeoncrawler` | 13 |
| m11-sound | `docs/work/m11-sound/` | done: three review rounds, the last with no must or should; CI green at 0337e4e | — | `/home/claude/dc-m11-sound` | 14, ready |
| m12-world | `docs/work/m12-world/` | review 2: no must or should; closing the nits and the pull request's description | builder | `/home/claude/dc-m12-world` | 15 (draft) |
| m13-structures | `docs/work/m13-structures/brief.md` | building, at step 3 of 8 (version 22), resumed 17 December | builder (Opus, xhigh) | `/home/claude/dc-m13-structures` | at its first push |
| m14-living | `docs/work/m14-living/brief.md`, `plan.md` (revised after its review) | waits for m13-structures, then builds from it | — | — | — |
| m15-growing | `docs/work/m15-growing/brief.md` | waits for m14 | — | — | — |

## Next

- m12-world builds once its plan is reviewed, after m11-sound's builder hands over to its reviewer (one
  builder and one reviewer at a time, pipelined).
- Then content, a milestone each: things to find, more creatures, the next pick, what lies past the rimstone.

## Stopped agents

- 11 December, about 21:00: the weekly usage limit stopped the m12 fixer, the m13 builder and the m14 plan
  reviewer. All three were resumed on 17 December from where they stood; nothing was lost.
