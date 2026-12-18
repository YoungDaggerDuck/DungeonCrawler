# m13-structures: structures, built to scale

**The owner's words** (11 December 2026): "Now please work on structural and scalable setups for sound, biomes,
structures, world generation."

**Goal.** A structure is a definition, not new code. It comes in three forms: a stamp written as text, rooms
grown by rules, and pieces joined at doors. All three are laid into the biome's own letters, and every chunk
stamps its own part, so a structure is the same whichever chunk is made first. Structures are placed by the plan
in the first biome, by plots of 64 × 64 tiles in the ring, and as key places (the gates through the rim). This is
the second half of `docs/work/m12-world/plan.md`: its §3, §11 "m13-structures" steps 1–7, and tests 30–42.

**Read.** CLAUDE.md, `docs/structure.md`, `docs/work/process.md`, `docs/work/m12-world/plan.md` (all of it) and
its review, m12-world's `progress.md`, the code m12-world built, and guide §8.8. Read more whenever it helps the
work fit.

**Done when.** The m12-world brief's "done when" 2, 3 and 6 with structures, and 8 with structures. Also:
1. Every structure is whole, with a way in that can be walked from the start.
2. The gates stand on the rim at their bearings.
3. Every plan test from 30 to 42 passes.

**Steps:** the plan's m13 steps 1–7, each about an hour, each ending green, committed and pushed, and logged.

**Decision records:** 0052 to 0054.

**Branch** `m13-structures`, from `m12-world`. **Worktree** `/home/claude/dc-m13-structures`.

**For the owner:** how each structure looks, their names, how often they appear by feel, and whether the gates'
seals open now or with the next pick.
