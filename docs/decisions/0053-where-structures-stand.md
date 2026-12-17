# 0053: Where structures stand: the first area's by the plan, by cost; past it, by plots of 64 tiles

- **Status:** accepted; how many structures and how often, and how much open ground round them, are the owner's to
  judge by feel
- **Date:** 2026-12-11; the owner's rule of reaching by digging and the clearings, 2026-12-17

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
- **Reached by walking and digging, never through what no pick breaks** (the owner's rule, 17 December 2026: "structures
  can definitely be behind 'minable' walls from start, so player has to develop to get there"). Every structure and
  every gate is reached from the start by walking and digging only rock the player's tools of the time break: earth,
  stone, mossrock and basalt with a stone pick; never rimstone (but a gate's seal, which is there to be broken by the
  next pick), nor deeprock. A structure may stand behind solid rock; nothing it needs stands behind rock that cannot
  be dug. `ReachTests` makes 200 whole worlds inside the great wall and searches each, digging at a cost (a tile dug a
  step): every structure of the first area and every gate's hall is reached with the seals whole and nothing past the
  band is; with the seals broken, every structure of the ring and each of its places for a creature, and every gate's
  end, is. (In those 200 worlds every one of 5,242 structures can in fact be walked to: what joins them is passages.)
- **No passage is cut** (`Gen/Joining.cs`). A passage is taken only if it can be walked: every tile of its centre line,
  and both tiles beside each step it takes across a corner, is one the Ways pass opens for it (in the first area and
  not its closing edge; past it, ground plots plan, never a band or the great wall), a tile off the start room and off
  what any structure writes, and its bend lies inside the caller's bounds (the first area's square; the plot). For
  each place, from the joined places nearest first, the bend chance chose is tried, then the other, then the two
  unmoved; the first that can be walked is taken. A first-area chamber that no bend joins is joined by a way found tile
  by tile through tiles that open (so a chamber is never left out of the cave); a structure's door, a plot's door or
  hollow that no bend joins is left to the pick, and in a plot becomes a place of its own for those after it to join.
  `ReachTests` walks every passage of the plan, the plots and the gates' ways from one end to its bend and its other
  end in those 200 worlds: 83,264 passages.
- **Their doors are joined to the cave.** Each door has a stub `Plan.DoorStep` (3) tiles out of it, as the start
  room's doors have, and every stub's end is joined by the joining to the nearest of the start room's doors and the
  chambers, from a generator of its own (`centre-ways`).
- **Open ground round a structure** (`Gen/Clearing.cs`; the owner: "ideally they have some openness near opening
  and/or around them to look more 'alive' and natural with people being there"). Before each door whose way out is
  ground that opens there (all but a gate's way out) is a clearing: a blob of radius 3 round the tile 3 out of the
  door and a lobe of radius 2 a step further and 2 to one side (the side hashed from the door with the salt
  `clearings`). And round it a few bays (`Laid.Bays`, `Clearing.BaysOf`): hollows of radius 2 or 3, one to every 24
  tiles of its edge (one at least), each at a place along the edge hashed from the structure and the seed (salt
  `clearings.bays`), its middle one or two tiles out; so they touch it in a few places and the rock comes up to it
  between them. (At first the ground was open all round, 1.5 tiles on the mean, which ran as a ditch along a warren's
  straight sides, lined with loose stones: the second look.) A bay opens a structure's `?` only where it reaches its
  edge, never a tile it writes nor a pocket it walls in (`Laid.Shuts`). The clearings are chambers in the plan's or
  the plot's list, the bays the structure's own (`Laid.Hugs`); the Ways pass opens both as it opens chambers and
  hollows, wandered by the same noise, so none is a disc, and the structure is laid over them. A structure fits only
  where its door's clearing is ground that opens: the tiles out to it and every tile round its middle. Caves may come
  near a structure without joining it. The numbers are by feel, in `owner.md`. `ReachTests` checks every door's
  clearing is open, three tiles out and round, and every bay whose middle is ground there (17,611 in 200 worlds);
  `StructureTests` that bays open 0.05 to 0.35 of the tiles beside structures' walls (0.17), and that no run of open
  ground along a side is longer than 16 tiles (13).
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
    it stands in, its doors' clearings on ground a plot plans, 4 tiles clear of every structure taken, and clear of
    every gate's way out. One that may be larger than a plot holds (56 tiles: a stamp's rows, a grown structure's
    slots, a joined one's spread) is refused with a sentence when the plan is made (`StructureRules`). The plot's
    biome is the one at its middle (or at the first of its quarters' middles that is ground a plot plans), and its
    structures are laid in it;
  - **hollows** keep 2 tiles off its structures, as far as they wander;
  - **passages**: a stub out of each structure's door and the clearing before it, then its doors, its structures'
    doors, its hollows and a gate's end are joined, nearest first, by the joining, every passage inside it, on ground a
    plot plans and a tile off its structures; a place no bend joins is a place of its own for those after it.
  The Ways pass opens what the plots within `Plots.Reach` (4) of a tile plan, as it opens the first area's chambers
  and passages, and never in a band of solid rock; so nothing a plot plans reaches more than 4 tiles past its edge,
  a tile asks at most four plots and a chunk with its apron at most four, and plots agree on nothing but their
  shared doors. A plot off the ring plans nothing, at once.
- **Plots are a cache, never a decider.** They are kept by the plan (`Plan.Plots`), an instance's, never iterated
  to decide anything and never saved. `Generation` plans ahead, at most two a tick (`Generation.PlotsPerTick`), the
  plots the chunks waiting to be made will need, nearest first; a chunk whose turn comes is made then whatever is
  planned, planning any plot it needs. So nothing about when a chunk enters depends on the cache: a world opened again
  (its cache empty) is made as one played straight through, and a game that forgets its plots every tick
  (`Plan.ForgetPlots`, a seam for tests) is the same game, tick for tick (`PlotTests`). The walk of decision 0051
  finds its way with a plan of its own, so the session's plots are planned as it comes to them: no chunk it makes has
  to plan a plot in its own turn (`Generation.PlannedInTurn`, 0; with no planning ahead it is not), and no tick plans
  more than two. A plot's work is counted, not timed (a time flakes on a busy or slow machine, and a test run alone
  runs cold): over 2,000 plots of the ring, the tiles a plot asks of the biome map (`BiomeMap.Asked`; 175 on the mean,
  919 at most) and those its joining tests for passages (`Plot.TilesTested`; 195 and 1,081) are held to about twice
  that (350 and 2,000; 400 and 2,500), so a change that doubles a plot's work is seen, and the bounds are raised on
  purpose with generation when they must be; about 0.05 ms a plot warm, printed for the eye. Plots are
  planned ahead for every chunk waiting, also one the keeper will bring back: which those are is known only by
  reading region files, which a tick must not wait for, and a plot planned that nothing uses costs a few hundredths of
  a millisecond.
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
  in reach, at most 121 plots planned once: 20 to 30 ms cold, once, which a typed command may take). `/go` stands the player there as it does at a biome
  (decision 0048); `/find` names it and, where all its chunks are in the world, says how many of its tiles are not as
  it laid them: the list says what was placed, the tiles what is there.
- **The map outlines them** (`Rendering/WorldMap`): every structure placed in the map's square, in a colour no tile is.

## Consequences

- The walk of decision 0051 now goes from the start by a shrine of the first area, through a gate (its seal broken,
  as the next pick will), by the nearest shrine, barrow and warren of the ring, to the great wall's face and home,
  saving and reopened at the far end, every chunk a fresh plan's but for the seal: no chunk plans a plot in its own
  turn, no tick plans more than two, nor does more than its bound.
- Region files read while walking: a tick brings back at most `Generation.PerTick` chunks in their turn (those next to
  the player are already there when walking), so it reads at most as many region files it has not read; the walk
  holds it to that. At step 2 of this milestone the walk came home diagonally where the four region files of the world
  inside the great wall meet and read two in a tick; at generation 28 it reads one. Holding it to one by putting a
  chunk off would make when a chunk enters depend on what was read, which a world saved and opened again must not; a
  region file is read once a session, so this happens at most a few times. (Decision 0051 says one: this is why the
  bound is the chunks a tick brings back.)
- The first review (`docs/work/m13-structures/review-1.md`) found passages bent through the first area's closing edge,
  the band and the great wall, and through a structure's own walls where no bend went clear, and so structures that
  could not be walked to in about one world in twenty; and the owner's rule came while it was being fixed. Generation
  version 28 makes passages only where they can be walked, the clearings, and the rest of the review's fixes; version
  29, after the second look (`review-2.md`), the bays and a door on the floor inside it.

- A structure of the first area is seen from the start of a game: the first loop is untouched, the start room is
  laid last and the structures keep 12 tiles from it, their clearings too.
- Every part that places a structure draws from a generator named for it, so one added later moves none before it.
