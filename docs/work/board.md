# The board

What runs now, where, and what comes next. The lead keeps it, and updates it whenever an agent starts, stops
or finishes. A session that finds work in hand reads this first (`docs/work/process.md`, "When the usage limit
stops work").

## Now

Nothing is in work. Milestones 11 to 22 (pull requests 14 to 25, and 13, the way of working) went into `main` on 26 December 2026, by the owner's word: "Accept and merge the other two quest lines and make sure game is up to date!". The next milestone is what the owner names, on a new
branch from `main`.

Since 18 December the lead does the work itself, without agents, at the owner's asking.

## Before that

| Milestone | Brief | Step | Agent | Worktree | Pull request |
| --- | --- | --- | --- | --- | --- |
| work-process | `docs/work/process.md` | written by the lead | lead | `/home/claude/dungeoncrawler` | 13 |
| m11-sound | `docs/work/m11-sound/` | done: three review rounds, the last with no must or should; CI green at 0337e4e | — | `/home/claude/dc-m11-sound` | 14, ready |
| m12-world | `docs/work/m12-world/` | done: two review rounds, the last with no must or should; CI green at df57798 | — | `/home/claude/dc-m12-world` | 15, ready |
| m13-structures | `docs/work/m13-structures/` | done: three review rounds, the last with no must or should (48fde40, version 29, 438 tests) | — | `/home/claude/dc-m13-structures` | 16 (ready) |
| m14-living | `docs/work/m14-living/` | done: three review rounds, the last with no must or should; `m11-sound` and `m13-structures` merged in (00a8e4f, version 41, 532 tests) | — | `/home/claude/dc-m14-living` | 17 (ready) |
| m15-growing | `docs/work/m15-growing/` | done: two review rounds, the last with no must or should; its three nits fixed (74b0b04, version 41, 552 tests) | — | `/home/claude/dc-m15-growing` | 18 (ready) |
| m16-natural-places | `docs/work/m16-natural-places/brief.md`, `plan.md` | done: three review rounds, the last with nothing to fix (182e0b2, version 63, 610 tests) | — | `/home/claude/dc-m16-natural-places` | 19 (ready) |
| m17-meadow-art | `docs/work/m17-meadow-art/` | all 18 steps built and art round 25 (ee9f75f, version 87, 688 tests, CI green); draft PR 20; review 5 not to run: the owner asked for no agents for now (18 December, 23:38), and the review wake-up was removed | lead | `/home/claude/dc-m17-meadow-art` | 20 (draft) |
| m18-tiles | `docs/work/m18-tiles/` | back to tiles (decision 0088): step 1, grass as a tile, done; next the cave's grounds, the pond as a hole, one thing to a tile, trees | lead (no agents) | `/home/claude/dc-m18-tiles` | none yet |

## Next

- 17 December, 22:50: the owner sent two meadow pictures of their own and asked for the meadow to look like them before answering more questions; the review pack is kept and refined after the art. Merging 13 to 19 waits for their word.
- 17 December, evening: the batch m11 to m16 is done, PRs 13 to 19 ready with CI green. The owner's review pack (one page: progress, 60 numbered questions with pictures, the meadow film and sounds) went to the owner; their answers come back as numbers in the chat. Waiting on the owner: the answers, and a word on merging 13 to 19 in order.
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

- 18 December, about 22:00: Opus's weekly limit (until 24 December, 03:00) stopped the m17 reviewer (review 5) and the Opus builder half way through art round 25. The owner chose that the lead finish the round (22:30); a wake-up at 24 December, 03:05 starts review 5.
- 18 December, 17:17: Fable's own weekly limit (until 24 December, 03:00) stopped the m17 builder again at once; the lead backed up its uncommitted work and started an Opus builder from the files (the process's fallback).
- 18 December, about 14:10: the five-hour limit stopped the m17 builder in steps 16 to 18, with 46 files uncommitted (kept in its worktree); resumed at 17:16 and told to commit at the next green point.
- 18 December, about 10:50: the five-hour limit stopped the m17 builder again in step 12 (steps 8 to 11 pushed); resumed at 12:12.
- 18 December, about 02:00: the five-hour limit stopped the m17 builder (Fable) after art round 11, pushed, and the server restart stopped the reviewer; both resumed at 07:13 from their transcripts.
- 17 December, 17:30: the five-hour limit stopped the m16 builder in step 10 (7f31d62 pushed, the film test uncommitted); resumed at 17:34 from its own transcript.
- 11 December, about 21:00: the weekly usage limit stopped the m12 fixer, the m13 builder and the m14 plan
  reviewer. All three were resumed on 17 December from where they stood; nothing was lost.
