# m14-living: a living world (spawning, felt biomes, growth and spread)

**The owner's words** (11 December 2026): "I do, however want to allow for some randomness in how creatures etc.
spawn! Not set spawn points etc. they just spawn based on biomes, criteria, etc. And eg. In the future, seeds,
etc. that is out of vision/far away from player should still function and grow - so we need to understand how -
think TERRARIA (also core keeper I think?). Also, it seems too static that biomes are determined only by
coordinates? Maybe this works for world gen? Not sure? But let's also look into terraria for how biomes work -
there they can change over time based on what blocks are there, moss is growing, etc.? Maybe we can allow for
some more "living world" in the feature? Please consider some of this - think about what I am going for - and
let's plan out and adapt to it!"

**What the owner is going for.** A world that lives:
- **Creatures** come and go by where you are and what is there, not from fixed points.
- **Things keep growing** when you are away: plants and seeds, moss, what regrows.
- **Biomes are felt from what is there,** not only from where on the map you stand. A biome can creep, and a
  player can make one.

Generation (milestone 12) still lays the world out by place. That is where things *begin*. From then on the
world changes by rules.

**Three systems, built to scale** (each rule a line in a table, as biomes are):

1. **Spawning.** A director in the simulation picks spawns at random from rules. A rule gives:
   - the creature;
   - the felt biome;
   - the ground or wall it needs;
   - how dark it must be;
   - its distance from the centre or depth;
   - the time, if any;
   - group size;
   - rate, and a cap for its area and for its own kind.

   Spawns come out of sight, within the active area, never on the player's screen or in a lit, walled-in home
   the player made. Creatures far away and unseen for a while are let go. Structures may still hold guardians
   and spawners. All of it draws from the session's own random source, so save, load and play on still equals
   playing straight through.
2. **Felt biomes.** The biome at a place is worked out from the tiles around it (kinds counted in an area, with
   a threshold per biome). Where nothing is felt, the generated zone is the fallback. It decides spawning, music
   and ambience. Kept up to date as tiles change, cheaply: counts are updated as tiles change, not counted again.
3. **Growth and spread.**
   - Near the player, random tile updates each tick: a handful of tiles a chunk, rules from a table. Moss
     creeps onto stone in the dark, glowcaps sprout on moss, roots and loose stones come back, a planted seed
     grows through its stages.
   - Away from the player, a chunk catches up when it comes back. It keeps the tick it was last updated, and on
     coming back the time that passed is applied:
     - growth by stages, worked out directly;
     - spread by a bounded number of updates from a generator of the chunk's own;
     - all of it with a cap.

     So a field far away has grown when you return, as if it had been near all along, and costs nothing while
     away.
   - One plantable thing (a seed of something the first biome already has) proves it.

**Not in scope.** Day and night beyond what `/time` already keeps, weather, liquids, machines, bosses, farming
beyond one plant.

**Read.** CLAUDE.md, `docs/structure.md`, `docs/work/process.md`, guide §8 in full (especially §8.4–8.6: creatures,
the active area), §8.9 and §11. Decisions 0024–0026 (saving, the world put away) and those of milestone 12 as
they land (`docs/work/m12-world/plan.md`, its `Life` pass of creatures put in a chunk when it is first made, which
this replaces or narrows). The code of `Mobs`, `Keeping`, `Generation`, `Saves` and the session's random source.
Read more whenever it helps.

**Plan first.** A planner (Opus, xhigh) writes `plan.md`. It gets one review before building, because it
changes what is saved and how the world is stepped. The plan must give:
- the three systems' types, files and layers;
- the tables;
- how each stays deterministic and is saved and hashed;
- the costs per tick, and their bounds;
- how catching up stays bounded after a long time away, and stays equal whether the chunk was near or away
  (as nearly as can be, and where it cannot be equal, why that is acceptable);
- how this fits milestone 12's zones and milestone 13's structures;
- whether this is one milestone or two, and where to cut;
- the steps, the tests, the decision records (from 0060), and what the owner judges.

**For the owner:** spawn rates and caps by feel, which creatures where, how fast moss creeps and things regrow,
how a felt biome shows (music, light, a name on screen?), and the plant.
