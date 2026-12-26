# m12-world: world generation, biomes and structures, built to scale

**The owner's words** (11 December 2026): "Now please work on structural and scalable setups for sound, biomes,
structures, world generation."

**Goal.** World generation becomes a pipeline that scales. A new biome is a definition in a table: its rock,
ground, litter, light, creatures and the share of the world it holds. A new structure is a definition: its
shape or rules, where it may stand and how often. A new generation pass is a part with a generator of its own.
None of these is a change to the code around it. The guide's [model] for the shape of the world (§8.8: a world
with no edge, made in pieces as the player nears, a first biome round the centre, a ring shared by two more,
a great wall, outer biomes in sectors that the seed turns, key places fixed when the world is made) is followed
as far as this milestone takes it. Just enough content proves every part: the first area as the first biome, at
least two more biomes, a few structures of different kinds.

**Not in scope.** Bosses, quests, liquids that spread, machines, new creatures beyond what a biome needs to show
it works (a biome may reuse the mossback with its own tints and numbers), new items beyond what a structure's
contents need.

**Read.** CLAUDE.md, `docs/structure.md`, `docs/work/process.md`, and guide §2, §8.1–8.3, §8.6 (the active
area), §8.7–8.8 (generation), §8.9 (saving: what a change to generation means for kept chunks), §11 and §13. Also
decisions 0024–0026 (saving, the world put away), 0036–0037 (the first loop, rimstone, generation versions), and
the code under `src/Game.Sim/Gen/` and `tests/Game/GenTests.cs`.

**Plan first.** A planner (Opus, effort xhigh, as Fable's limit was reached) has written `plan.md`. Because it sets the layers of a new system and
what is kept in saves, it gets one review (Opus, xhigh) before building. The plan must give:
- the pipeline: passes, their order, what each reads and writes, and how a pass may look past its chunk (two
  tiles? a structure's footprint?) without breaking "the same in any order";
- the biome map: how a tile's biome is worked out from the seed alone, edges and blends between biomes, and how
  the [model] rings and sectors map onto our chunks of 16;
- structures: the forms they come in (hand-laid stamps written as text like the test maps, rules that grow
  rooms, a few pieces joined) and how one that crosses chunks is placed the same whichever chunk is made first.
  Placements are recorded as lists in the world (§8.8);
- what is saved: kept chunks keep their makers; how the plan and lists are rebuilt or saved; and what a raise of
  `GenVersion` does to worlds already begun;
- the edge of the world: whether this milestone makes the world without edge (the guide's [model]), or a larger
  bounded one first, and why;
- costs: time per chunk on the main thread or a worker, the bound on what a frame may spend;
- the steps (about an hour each), the tests, the decision records, and what the owner will judge (each biome's
  look in the art lab, the names).

**Done when** (the plan adds to this list; these stand whatever it says)
1. Chunks come out the same in any order and on every machine, with the new passes and structures. Generation
   takes no sine, cosine or power; each part draws from a generator of its own.
2. Golden worlds are re-pinned with a raised `GenVersion`, and include a structure and a border between biomes.
3. A test adds a biome and a structure from definitions alone (test content), and they appear where their rules
   say, with no code changed outside the table.
4. Every start room still holds its first loop (the guarantee of decision 0037), over 600 seeds.
5. A world begun before this milestone is refused on the title with a clear sentence, and is never written to
   or crashed on. The owner's word (11 December 2026): "I'm fine with older worlds no longer working! I will
   create new world!"
6. Walking from the start through every biome made, and back, keeps "the same in any order", saving and putting
   away. Each frame stays within the plan's bound.
7. The art lab paints each new biome's walls and ground under its rules: no wall tone is a tone of its own ground,
   rock has one shape, hard edges, no outlines. Sheets for the owner.
8. `--overview` shows the biomes and structures of a seed.

**Split, by the plan (§10).** This milestone is the pipeline and the biomes: the plan's m12 steps 1–10,
decisions 0045 to 0051, and the "done when" items the plan's §10 gives it. Structures are milestone
`m13-structures` (`docs/work/m13-structures/brief.md`), built after it on its branch.

**Decision records:** 0045 to 0051.

**Branch** `m12-world`, from `work-process`. **Worktree** `/home/claude/dc-m12-world`.

**For the owner:** each biome's look, the names of biomes and structures, how big and how often by feel, and
whether the world has an edge yet.
