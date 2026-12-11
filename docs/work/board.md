# The board

What runs now, where, and what comes next. The lead keeps it, and updates it whenever an agent starts, stops
or finishes. A session that finds work in hand reads this first (`docs/work/process.md`, "When the usage limit
stops work").

## Now

| Milestone | Brief | Step | Agent | Worktree | Pull request |
| --- | --- | --- | --- | --- | --- |
| work-process | `docs/work/process.md` | written by the lead | lead | `/home/claude/dungeoncrawler` | 13 |
| m11-sound | `docs/work/m11-sound/` | done: three review rounds, the last with no must or should; CI green at 0337e4e | — | `/home/claude/dc-m11-sound` | 14, ready |
| m12-world | `docs/work/m12-world/brief.md`, `plan.md` (revised after its review) | building, the plan's m12 steps | builder (Opus, xhigh: determinism) | `/home/claude/dc-m12-world` | at its first push |
| m13-structures | `docs/work/m13-structures/brief.md` | waits for m12-world | — | — | — |

## Next

- m12-world builds once its plan is reviewed, after m11-sound's builder hands over to its reviewer (one
  builder and one reviewer at a time, pipelined).
- Then content, a milestone each: things to find, more creatures, the next pick, what lies past the rimstone.

## Stopped agents

None.
