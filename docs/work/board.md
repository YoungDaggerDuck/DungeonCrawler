# The board

What runs now, where, and what comes next. The lead keeps it, and updates it whenever an agent starts, stops
or finishes. A session that finds work in hand reads this first (`docs/work/process.md`, "When the usage limit
stops work").

## Now

| Milestone | Brief | Step | Agent | Worktree | Pull request |
| --- | --- | --- | --- | --- | --- |
| work-process | `docs/work/process.md` | written by the lead | lead | `/home/claude/dungeoncrawler` | 13 |
| m11-sound | `docs/work/m11-sound/` | done: three review rounds, the last with no must or should; CI green at 0337e4e | — | `/home/claude/dc-m11-sound` | 14, ready |
| m12-world | `docs/work/m12-world/` | built (12 steps, version 6, 406 tests); review round 1 (Opus, xhigh) runs | reviewer | `/home/claude/dc-m12-world` | 15 (draft) |
| m13-structures | `docs/work/m13-structures/brief.md` | building, the plan's m13 steps, from m12-world | builder (Opus, xhigh) | `/home/claude/dc-m13-structures` | at its first push |
| m14-living | `docs/work/m14-living/brief.md` | planning (Opus, xhigh), read only | planner | none | — |

## Next

- m12-world builds once its plan is reviewed, after m11-sound's builder hands over to its reviewer (one
  builder and one reviewer at a time, pipelined).
- Then content, a milestone each: things to find, more creatures, the next pick, what lies past the rimstone.

## Stopped agents

None.
