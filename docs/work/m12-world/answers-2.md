# m12-world: answers to review 2

The review is `review-2.md` beside this. It found no must or should, and two new nits. Both are fixed, each with
a test that fails without its fix. The mutations named here were run.

- **N10. `/find` of a biome said to be truly nearest.**
  - The fix makes it nearer and makes the docs true.
  - `BiomeMap.NearestOf` now keeps looking past the first square that holds one, until no further square can
    hold a nearer tile (`Engine.Nearest`'s stop). It then looks over the tiles round the best, within the gap it
    found it with. Far out it still reads the map four tiles apart, so a poke of the biome between those tiles
    may be missed: it is nearest to within that gap.
  - `Nearest.cs`, CLAUDE.md, structure.md and the CHANGELOG now say so.
  - Test: `BiomeTests.TheNearestTileOfABiomeIsFoundToWithinAFewTiles` covers seeds 1–30 × mossdeep and
    cinderways from the start, against every tile of the map. Now: the nearest in 30 of 60, and 1.54 tiles
    further at worst, within the gap.
  - Mutation: stopping at the first square that holds one fails the test (seed 3: 116.7 where the nearest is
    112.3).
- **N11. `RingRockTests` counted strikes by sound name.**
  - It now counts by what each tick did to the wall: its health left (`Digging.HealthLeft`) going down, or the
    wall gone. "Too hard" still comes from the session's notes. Merging m11's sound names cannot change it.
  - Mutation: a basalt threshold of 140 still fails it.
- **The cost test, found on the way.** Run several times beside other tests, `GenCostTests` put the first area at
  0.15 ms on some runs and 0.67–0.80 ms on others. The build was the same, and the timing was interleaved and
  steady across passes.
  - With `DOTNET_TieredPGO=0` it stays near 0.2 ms. So it is the JIT's profile-guided code for the first area's
    loop over the plan's chambers, which turns out well or badly from run to run.
  - The three-times ratio I added in round 1 therefore flaked. I took it out. Every biome is still held to the
    2 ms bound, and decision 0051 says what was seen.
  - A spatial index of the plan's ways would make the first area cheap whatever the JIT does. That belongs to
    milestone 13, which plans by plot anyway; it is not done here.
- **N7** is the lead's. `owner.md` notes it for the summary: CI never built generation versions 4 and 5. It also
  now holds every question for the owner, including deeprock's colour, basalt and the pick, and the console's
  tools.
