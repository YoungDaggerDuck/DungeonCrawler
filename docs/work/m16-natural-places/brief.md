# m16-natural-places: natural places in the biomes

**The owner's words** (17 December 2026):
- "Perfect! This also allows for some structures being accessible later in game if we later decide to have them
  in biomes players can only access with a pick of level x or above for example!"
- "In addition to structures let's have some natural phenomenon occurring in their respective (or new) biomes!
  Eg an oasis, a cherry blossom forest, a meadow, a pond, etc."

**Goal.** The caves hold natural places, not only built ones: a pond, a meadow, a grove of blossom trees, an
oasis and the like. Each belongs to a biome (an existing one, or a new one where it fits). Each is placed by the
same machinery as structures (m13: a line in a table, planned by plots from the seed alone, the same whichever
chunk is made first, reachable by walking and digging only what the player can break at that stage, with open
ground round it). A new natural place is a definition, not new code: its shape grown by rules (rings of water,
shore, grass, flowers; trees scattered by rule; light where it glows), its tiles, its creatures and its sound.

The owner, again (17 December 2026): "While the game is 'underground' per se, some places like groves,
meadows, etc. should almost feel like you got outside! And the above then maybe back 'under ground' feel! It's
like a cohesive world containing it all!" So some of these places feel almost out of doors: broad, bright with a
light from above, green, with open-air sound. Walking out of them feels like going underground again. That is at
the heart of this milestone.

They should make the world feel alive and varied:
- light of their own where it fits (a glowing grove, a shaft of light at an oasis);
- ambient sound (water at a pond, wind in blossoms), through m11's soundscape;
- critters that belong there (butterflies in a meadow, a frog at a pond), through m14's spawner, which spawns by the
  biome felt at a place: a meadow can be felt as a small biome of its own;
- growth that comes back (flowers, blossoms), through m15's time written down.

**Later, not now** (the owner's note): places, structures or whole biomes that need a better tool to reach. The
plan should leave room for a rule such as "behind rock that only a pick of tier N breaks".

**In scope:** at least four natural places, among them a pond, a meadow, a grove of blossom trees and an oasis
or the owner's equivalent underground. It covers their tiles, art, placement, light, ambient sound, critters
(a line each in the spawn table) and what grows back. A new biome only if one is needed for them to fit.

**Not in scope:** liquids that flow or spread (a pond's water is still, a tile of its own), swimming, fishing,
weather, farming beyond m15's one plant.

**Read.**
- CLAUDE.md, `docs/structure.md`, `docs/work/process.md`, and guide §6 (art in code), §8 in full and §10 (sound).
- The plans and briefs of m12 to m15 (`docs/work/m1*/`), and the code they built: structures and plots, the
  biome table, the soundscape and the sound library, the spawn director, felt biomes and timed things.
- `docs/art/style.md` and `docs/art/process.md`.

**Plan first** (a planner; Fable where it is available, else Opus at xhigh). The plan gives:
- how a natural place is defined and grown;
- the new tiles and how each is drawn under CLAUDE.md's art rules (water that is still, grass and flowers that lie
  flat, trees that stand with hard edges, petals, and light);
- how it ties into sound, spawning, felt biomes and growth;
- what it costs;
- the steps, tests and decision records (from 0070);
- what the owner judges: each place's look and sound, names, how big and how often by feel.

**Branch** `m16-natural-places`, from the latest milestone in hand when it starts. **Worktree**
`/home/claude/dc-m16-natural-places`.
