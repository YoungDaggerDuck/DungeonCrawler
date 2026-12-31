# 0256: Small bats and the restless dead, and what a blow may leave in one

- **Status:** accepted
- **Date:** 31 December 2026
- **Adds to:** 0018, 0062 and 0171 (creatures, where they come, how they fight), 0170 (how a creature that is a sculpture is drawn), 0250 (arrows)

## Context

The owner, 31 December 2026, after playing for himself: "we need more "regular" enemies, in my play test 90% of what I met was slimes and beetles. ... let's think of some basic ones - et like terraria's eyes, zombies, skeletons in caves." He then chose from sheets drawn over the day: small bats, one coat to a land ("front and back views of bats are VERY good!"), and five skeletons
("Really good!"). His order of work puts enemies before everything else. This record is the first group of them in the game; goblins, spiders, plants and the rest follow the same way.

## Decision

**Bats** (`Creatures.Bats.cs`): of every cave, of the moss, of the ash, of the slate. They fly, over water and fences, and never straight (`Flutters`: thrown about by the world's clock and their own number, so nothing of it is kept). The first and the last of them dart through whoever they are after; the one of the moss lies about as a leaf until somebody is beside it; the one of the ash sets whoever it
touches alight; the one of the slate goes up under the roof, where nobody gets at it, over whoever stands still, and lets itself fall (`BlowKind.Hovers`), and then lies there with stars about its head.

**The dead** (`Creatures.Bones.cs`): five, each with one thing to be learnt about it.

- Struck down they fall apart where they stand and lie there as a heap (`MobState.Fallen`, `States/Heap.cs`), then crumble. What they had about them bursts out of them once.
- One with a candle gets up again after some seconds, as often as it is struck down, until somebody strikes the heap.
- One with a shield stops what comes from the front (`Mob.Wards`), swords and arrows alike; it is open from the sides and from behind, turns slowly, has its shield down while its axe is up, and something heavy goes through it.
- One with a bow keeps away and shoots its ribs.
- One with a crown calls the fallen up (`States/Calling.cs`): a second of it, and any hit puts it off. Whoever it has called has its cold light in their eyes, leaves nothing more, and falls for good as it does. It never comes alone (`SpawnRule.With`).

**What a blow may leave in one** (`Ailment`, `Player.Ailments.cs`): one burns, is poisoned, or goes slowly, for so many seconds. Each is laid on afresh and never on top of itself; its harm goes past armour and gives no moment of safety; water puts a fire out; poison never takes the last of anybody. It is seen on the player and beside their droplets. (Poison and slowness wait for the plants.)

**They come of themselves in the wide world** (`Spawns.Caves.cs`), rare ones first in the table, more the farther from home, and none in the first minutes; slimes and beetles come less often than they did. Counted over long stands at twelve places, some half of all who come are slimes and beetles now, where it was nine in ten.

**What they leave is good for something**: bones for arrows that go on through the first they hit, wings for drops that let one see in the dark; the guard now and then its shield, the hexer its staff.

**They are drawn by poses** as the backs are, from the scripts the owner's sheets were made with (`tools/mockups/foes/`, `export_foes.py`, `FoeDrawings.g.cs`): four sides, eight steps to a walk by where they are on the ground, a blow in five pictures, a fall in twelve, which played backwards is how they get up. A pixel on an edge that is near black is lifted as they are written out.

## Consequences

- A heap that lies still is nobody: it is not alive, stops nobody's feet and takes no place in the purse of roaming creatures. One with its light on is alive with next to no health, so everything that strikes strikes it.
- Generation makes nothing new: no version is raised. A save has a `bones` of a creature and an `ailing` of the player, both left out when there is nothing in them.
- A new enemy of this sort is a line in a `Creatures.<Family>.cs`, its manner, its blow or shot, its lines in `Spawns`, a figure in `foes/poses.py`, and a case in `Scene.Foes.cs`. `FoeTests`, `WalkTests`, `MannerTests` take it in by its kind.
- `SANDBOX_MEASURE=1 tools/check.sh FoeTests.WhoComes` counts who comes in each land; the same with `MannerTests` says how hard each is.
