# 0053: Where structures stand: the first area's by the plan, by cost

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
- **The lists are the plan's** (decision 0019): `Plan.Placed` holds what the plan places, as laid. A list says what
  generation placed, never what is there now, which is read from the tiles.
- Two shrines stand in the first area of every world (checked over 600 seeds, with every rule above).

## Consequences

- A structure of the first area is seen from the start of a game: the first loop is untouched, the start room is
  laid last and the structures keep 12 tiles from it.
- Every part that places a structure draws from a generator named for it, so one added later moves none before it.
