# How work is done: a lead, builders and reviewers

**For now, the lead does the work itself** (the owner, 18 December 2026: "Let's for now to not using agents and having
you do the work in general! Just so we update our processes!"). No planner, builder or reviewer is started. The lead
keeps everything else below that still applies: a brief, steps, a progress log in the milestone's folder, each green
step committed and pushed, the board, its own check of the work against the brief, CI green before a pull request is
marked ready. The rest of this file is how it was done with agents, and will be again when the owner says so.

This is the standard way every milestone is made, since milestone 11. It was set up at the owner's asking after
milestones 8 to 10. Those were built by agents and checked by independent reviewers, round after round, and the
reviews found real bugs every time. Two things went wrong then: the work cost more tokens than it needed, and
work was lost to understanding when agents stopped at the usage limit. This file keeps what worked and fixes those
two things. `docs/work/board.md` says what is going on now; each milestone has a folder of its own beside it.

## The roles

| Role | Who | Model | Effort | What it does |
| --- | --- | --- | --- | --- |
| **Lead** | The main session | the session's own | the session's own | Cuts the work into milestones and steps, writes each brief, starts and steers agents, keeps the board, opens pull requests, decides when a milestone is done, and is the only one who talks to the owner. It reads reports, not code. It reads pictures the owner will see. |
| **Planner** | A read-only planning agent | Fable for the design of a new system (a new layer, a file format, generation); Opus otherwise | high | Turns a brief into a plan: types, files, seams, tests and the order of work. Only when the brief needs one. |
| **Builder** | A fresh agent with tools, in a worktree of its own | Opus | high; xhigh when the lead judges a step's determinism, file safety or concurrency hard | Builds one step at a time to the brief: tests first, then the code, then the docs. It commits and pushes each green step and keeps the progress log. |
| **Reviewer** | A fresh agent, never the builder | Opus | xhigh, at the least | Reads the step against the brief, the guide and CLAUDE.md, and builds and runs it. It hunts for bugs with probes and mutations and writes its findings to a file. It changes nothing. |
| **Art round** | A builder on art | Opus; Fable when a round that sets the look has stalled | high | One round in the art lab (`docs/art/process.md`): sheets, scores and a log entry. |

Fable has a usage limit of its own, apart from Opus's and often much shorter. When Fable is not available, the
work it would have done goes to Opus at effort xhigh, and nothing waits for Fable.

No agent is ever a fork of the lead. A fork carries the lead's whole conversation into every one of its turns,
which costs many times the tokens of a short brief. It also brings the lead's assumptions into a review that
should be independent. Every agent starts fresh from files.

## Where the work lives

Everything an agent knows that matters is in files, so that a stopped agent loses nothing a new one cannot read
back:

```
docs/work/process.md            this file
docs/work/board.md              what runs now, in which worktree, and what comes next (the lead keeps it)
docs/work/<id>/brief.md         the milestone: the owner's words, goal, scope, done-when, steps, decision numbers
docs/work/<id>/plan.md          the plan, when there is one
docs/work/<id>/progress.md      the builder's log: each step done, doing now, next, open questions
docs/work/<id>/review-<n>.md    a review's findings (the builder copies it in from /tmp/work/<id>/)
docs/work/<id>/answers-<n>.md   the builder's answer to each finding: fixed (commit, test) or why not
```

`<id>` is the milestone's branch name, such as `m11-sound`. The folder goes into the milestone's pull request,
so the review history is kept with the code.

## The loop

1. **Brief.** The lead writes `brief.md` from the template below: the owner's words as written, what is in and
   out, the guide's sections to read, what "done" means, the steps (each about an hour's work for one agent), the
   decision numbers the milestone may use, the branch and worktree.
2. **Plan**, if the brief asks for one. The planner returns the plan and the lead saves it as `plan.md`. The lead
   reads its summary and accepts it, or sends it back. A plan that sets a file format or the layers of a new
   system gets one review (xhigh) before anything is built.
3. **Build, a step at a time.** For each step, the builder:
   - writes the tests from the brief's "done when";
   - writes the code;
   - runs `tools/check.sh` until it is green;
   - looks at every picture it changed;
   - updates the docs;
   - commits and pushes;
   - adds the step to `progress.md`.

   When the brief's steps are all done, it reports to the lead in under 400 words.
4. **Draft pull request.** The lead opens it at the first push, so CI runs on every push after.
5. **Review.** A fresh reviewer (xhigh) reads the brief and the diff, builds, runs and probes. It writes its
   findings to `/tmp/work/<id>/review-<n>.md` with the rubric below, and answers the lead in under 150 words:
   the counts, and the gravest finding in a line.
6. **Fix.** The builder fixes every must and should, each with a test that fails without its fix. It answers
   every finding in `answers-<n>.md`, copies the review in beside it, pushes, and reports.
7. **Look again.** The same reviewer looks at the fixes only (`git diff` of the round) and closes or reopens each
   finding. It runs again until a round finds no must-fix. **At most three rounds**: if a third still finds
   must-fixes, the lead stops and rethinks the brief, or asks the owner.
8. **Gate.** The lead checks CI is green on the final commit, that the pull request's body is true (read back
   once it is stored), and that the owner's pictures are right. Then it marks the pull request ready and tells
   the owner, with pictures.

**The owner's review pack.** What only the owner can judge (pictures, sounds, names, numbers by feel, keys)
is gathered, not sent piecemeal. When a batch of milestones is done, the lead sends one summary that lists every
item waiting for the owner's eye, milestone by milestone. Each item has its file (a picture, a render) and the
question in a line, so that nothing is missed. Nothing is sent early: the owner's word (17 December 2026) is one
summary when the batch is done, with everything for their review and the progress at once. Until then the lead's
replies are a line or two. Each milestone keeps its list in `docs/work/<id>/owner.md`.

The builder and the reviewer stay the same for the whole milestone where they can, and are spoken to again
rather than started anew, because they already know it. When one cannot be reached (a session that restarted
forgets its agents), a new one is started from the brief, the progress log and the last review. Nothing else is
needed.

Once a milestone's branch exists, its folder belongs to that branch. The lead does not edit the brief on the
base branch, since two copies would conflict and stop CI. A change goes to the builder, who writes it into
the branch's copy.

## How many at once

- **One builder and one reviewer at a time, pipelined.** While the reviewer checks step or milestone A, the
  builder goes on with B in its own worktree. A planner, which only reads, may run beside them.
- A short fix round for one milestone may overlap another milestone's build; a second full build may not.
- Not more. Agents running side by side do not save tokens: they use the same 5-hour allowance faster, so the
  limit comes sooner and stops more at once. The machine has two cores, so two builds at once already make each
  slower.
- Each worktree belongs to one agent at a time: `/home/claude/dc-<id>`, with its submodules and a copy of
  `build/natives`. No agent ever touches another's worktree, pushes `main` or force-pushes.

## When the usage limit stops work

- Agents commit each green step and push it, and write `progress.md` as they go. A cut-off loses at most the
  step in hand, and that step's files are still in the worktree.
- There are two limits: one over five hours, and a weekly one. Fable has a limit of its own. The notice says which
  one was hit and when it resets.
- When an agent stops on the limit, the lead updates the board at once (who stopped, where, what was in hand).
  It then schedules a wake-up message to itself for the reset time the notice gives, so the work goes on without
  the owner having to say so.
- On waking, the lead speaks to the stopped agent again. If it cannot be reached, the lead starts a new one with
  "resume": the brief, `progress.md`, `git status` of the worktree, and the last review.

## The product first, then no waste

The owner's rule: the product comes first, and saving tokens never outranks it. Every agent is given all the
context it needs to build a coherent, professional game that grows out of what is already here. Savings come
only from cutting waste, never from reading less of what matters.

**What every agent reads.**
- CLAUDE.md, `docs/structure.md`, its brief and plan, and the guide's sections the brief names.
- Then whatever else it needs to fit in: the whole guide, the decision records the work touches, earlier
  milestones' folders in `docs/work/`, the art and sound docs.
- The code of the systems it builds on, to reuse their patterns and helpers rather than make a second kind.
  A builder of a new system reads how the nearest existing one is built first. Saving, orders, the art lab and
  the layout are the models to follow.

**What is waste, and avoided.**
- A fork: it carries the lead's whole conversation into every turn.
- Pasting the text of a brief, a review or a log into a message, where a path would do.
- Long build or test output read in full.
- A second look that re-reads what has not changed.
- The highest effort everywhere: effort is set by role, as in the table above.

**Reports.** Builders report in under 400 words and reviewers answer the lead in under 150, with the findings in
the file. These caps are for the lead's context, not the agents' thinking. The lead reads reports, the board
and pictures; it opens code when a report leaves a doubt.

## What a reviewer checks

Against the brief's "done when" first, then:

1. **Correctness.** Probe edge cases with throwaway tests, run the scenario, say what happened.
2. **The rules.** CLAUDE.md's rules not to be bent and its things that bite; the guide's rules (§2); layering;
   no changing statics; nothing allocated a frame where that is the rule.
3. **Determinism and saving.** The same bits on every machine; everything that decides the future saved, with a
   default, and hashed; save, load and play on still equal to playing straight through.
4. **Tests.** Each checks what its name says. Break the code it guards (mutation) and see it fail: a test that
   still passes is a finding. Nothing should flake on a slow two-core machine.
5. **Docs.** CLAUDE.md, the roadmap, the structure guide, the changelog, the README and the decision records
   true to the code.
6. **Coherence.** It fits the game as built: the patterns in `docs/structure.md`, the names already in use,
   helpers reused rather than duplicated, layers kept, and the structure guide updated with any new pattern. A
   second way of doing what the code already does somewhere is a finding.
7. **The look or the sound.** Open the pictures, listen to the renders, and say what is wrong.
8. **Cost.** Per frame and per tick.

Rubric: **must fix** (a bug, a broken rule or guide requirement, a false doc, a test that cannot fail on what it
claims), **should fix** (a risk, a missing test, a cost, a muddle), **nit**. Each finding has its file and
line, a concrete scenario, and a suggested fix.

## Templates

### brief.md

```
# <id>: <title>

The owner's words (verbatim, with the date).
Goal, in a few sentences.
In scope / not in scope.
Read: CLAUDE.md, docs/structure.md, guide §…, decisions …, docs/work/<id>/plan.md.
Done when: a numbered list, each a thing a test or a picture shows.
Steps: numbered, each about an hour's work, each ending green and pushed.
Decision records: NNNN to MMMM.
Branch <id> from <base>; worktree /home/claude/dc-<id>.
For the owner: what will be theirs to judge (look, sound, names, numbers by feel).
```

### progress.md

```
# <id>: progress
## Now
Step n: what is in hand, what is left of it.
## Done
- Step 1: what, commit id, tests added.
## Next
## Open questions for the lead
```
