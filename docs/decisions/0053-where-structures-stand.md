# 0053: Where structures stand: the first area's by the plan, by cost; past it, by plots of 64 tiles

- **Status:** accepted; how many structures and how often are the owner's to judge by feel
- **Date:** 2026-12-11

## Context

A structure is a definition laid into letters (decision 0052). The guide (§8.8) chooses a site by cost: gather
candidates, give each a cost with a little `Hash2` noise to break ties, sort stably. The plan for milestones 12 and
13 (`docs/work/m12-world/plan.md`, §3) places the first biome's structures in the plan, the ring's by plots of 64
tiles, and key places (the gates) at bearings.

## Decision

- **The first area's structures are the plan's** (`Gen/Plan.Sites.cs`). A kind with a site in a biome of the first
  area (`StructureSite.Count`) is placed that many times, in the order of the table and its sites, after the
  chambers and passages:
  - each from a generator of its own, `Mulberry32(Hash.Bits(Hash.Mix(seed, "centre-sites"), Hash.Text(name), n))`,
    the n-th of its kind, which lays its letters (a stamp's turning) and moves its candidates about;
  - the candidates are one to a square of a grid of 12 tiles, moved by up to 4, with every tile inside
    `Plan.SitesWithin` (88) tiles of the centre, clear of the zone's closing edge;
  - the cost is how far its middle is from a ring at `Plan.SitesFar` (64 tiles, past the chambers at 50), times
    ten, and `Hash.Below` of its middle with the salt `centre-sites.cost` below 60; sorted stably;
  - the first that fits is taken: every tile of its edge in its site's biome; `Plan.SitesFromStart` (12) tiles from
    the start room's rectangle; `Plan.SitesFromWays` (3) tiles from every chamber and passage as far as their edges
    can wander (a chamber's radius and 1.1, a passage's half width and 0.68), measured exactly from its rectangle
    (`Plan.FromRect`, `SegmentFromRect`); and `Plan.SitesApart` (32) tiles from every structure placed before it.
- **Their doors are joined to the cave.** Each door has a stub `Plan.DoorStep` (3) tiles out of it, as the start
  room's doors have, and every stub's end is joined by version 3's joining (`Gen/Joining.cs`) to the nearest of the
  start room's doors and the chambers, from a generator of its own (`centre-ways`), by passages that keep a tile off
  the start room and every structure. So every structure of the first area has a way in that can be walked from the
  start: the golden rules check its `@` is reached, for every golden seed.
- **Past the first area the world is planned in plots** (`Gen/Plots.cs`, `Gen/Plot.cs`): squares of 64 tiles
  (`Plots.Size`, four chunks: the model's piece of 64 survives as the unit of planning; the chunk stays the unit of
  making). A plot is planned from the seed and its place alone, by a generator of its own,
  `Mulberry32(Hash.Bits(px, py, Hash.Mix(seed, "plots")))`, when first asked for:
  - **doors**: each edge it shares has one, at a place hashed from the edge alone (`plots.doors.across`,
    `plots.doors.down`), and from there along the edge the first place where the tiles on both sides are ground plots
    plan (`Plot.Ground`: a biome that opens, past the first area, not in a closing edge), 8 tiles off the corners; so
    both plots agree on it, and an edge of band or wall has none;
  - **hollows**: the biome at its middle (or the first of its quarters' middles that is ground a plot plans) says
    how many and how large (`BiomeKind.Hollows`, `HollowRule`), and how many are floored with its patch; each lies
    wholly inside the plot, and one whose middle is not ground a plot plans is left out. Mossdeep has three of radius
    4 to 7 on its loam (a disc of its earth patch read as made, not grown); cinderways two of 3 to 5, one in three on
    its slate;
  - **structures**: each kind that stands in the plot's biome by plots (`StructureSite.OneIn`) is a candidate one plot
    in so many, by `Hash.Below` of the plot with the kind's own salt (`structures.<name>.plots`); the candidates are
    sorted by a cost hashed the same way (`structures.<name>.cost`), stably; each is laid by a generator of its own,
    `Mulberry32(Hash.Bits(px, py, Hash.Mix(seed, Hash.Text("structures." + name))))`, which gives its size, and given
    up to four places inside the plot by `Plots.Reach`, the first that fits taken: every tile of its edge in a biome
    it stands in, ground a plot plans where the passage to each door ends, and 4 tiles clear of every structure taken.
    One larger than a plot holds (56 tiles) is a key place's, not a plot's. The plot's biome is the one at its middle
    (or at the first of its quarters' middles that is ground a plot plans), and its structures are laid in it;
  - **hollows** keep 2 tiles off its structures, as far as they wander;
  - **passages**: a stub out of each structure's door, then its doors, its structures' doors and its hollows are
    joined, nearest first, by the plan's joining, every bend kept inside it and every passage a tile off its
    structures.
  The Ways pass opens what the plots within `Plots.Reach` (4) of a tile plan, as it opens the first area's chambers
  and passages, and never in a band of solid rock; so nothing a plot plans reaches more than 4 tiles past its edge,
  a tile asks at most four plots and a chunk with its apron at most four, and plots agree on nothing but their
  shared doors. A plot off the ring plans nothing, at once.
- **Plots are a cache, never a decider.** They are kept by the plan (`Plan.Plots`), an instance's, never iterated
  to decide anything and never saved. `Generation` plans ahead, at most two a tick (`Generation.PlotsPerTick`), the
  plots the chunks waiting to be made will need, nearest first; a chunk whose turn comes is made then whatever is
  planned, planning any plot it needs. So nothing about when a chunk enters depends on the cache: a world opened again
  (its cache empty) is made as one played straight through, and a game that forgets its plots every tick
  (`Plan.ForgetPlots`, a seam for tests) is the same game, tick for tick (`PlotTests`). While walking no tick plans
  more than four (`WorldWalkTests`; two, measured); a plot takes 0.007 ms on the mean and no more than 5 ms (0.05,
  measured over 2,000).
- **The lists are the plan's** (decision 0019): `Plan.Placed` holds what the plan places, as laid, and each plot what
  it places (`Plot.Placed`); `Plan.PlacedIn(x0, y0, x1, y1)` gives those in a rectangle, the plan's first, then the
  plots' in reading order, planning the plots it touches. A list says what generation placed, never what is there now,
  which is read from the tiles. The `Lay` pass lays the plan's structures and those of a tile's own plot (a plot's
  structures lie inside it), never asking a plot of a band's tile.
- Two shrines stand in the first area of every world (checked over 600 seeds, with every rule above).
- Generation version 21: plots, without structures yet. Version 22: a shrine in one plot of mossdeep in six (about
  one in seven is placed: a few find no place that fits).

- **The console finds them** (`Sim/Commands.Structures.cs`). `/go` and `/find` take a structure's name or title in
  full: the nearest of its kind that generation placed, by where it stands the player (`@`), among the plan's own and
  those of the plots within five plots of the player's (the plan had two: at five, from the centre, the whole ring is
  in reach, at most 121 plots planned once, a few milliseconds). `/go` stands the player there as it does at a biome
  (decision 0048); `/find` names it and, where all its chunks are in the world, says how many of its tiles are not as
  it laid them: the list says what was placed, the tiles what is there.
- **The map outlines them** (`Rendering/WorldMap`): every structure placed in the map's square, in a colour no tile is.

## Consequences

- The walk of decision 0051 now goes from the start by a shrine of the first area, through a gate (its seal broken,
  as the next pick will), by the nearest shrine, barrow and warren of the ring, to the great wall's face and home,
  saving and reopened at the far end, every chunk a fresh plan's but for the seal: no tick plans more than four plots
  (two, measured) nor does more than its bound.
- With plots the ring's caves changed, and the walk of decision 0051 at step 2 came home diagonally to the centre, where
  the four region files of the world inside the great wall meet: there one tick brings back in their turn two chunks
  of two regions neither yet read, and reads both. The walk holds reads to the chunks a tick brings back in their
  turn (two), not one. Holding them to one by putting a chunk off would make when a chunk enters depend on what was
  read, which a world saved and opened again must not; a region file is read once a session, so this happens at
  most a few times.

- A structure of the first area is seen from the start of a game: the first loop is untouched, the start room is
  laid last and the structures keep 12 tiles from it.
- Every part that places a structure draws from a generator named for it, so one added later moves none before it.
