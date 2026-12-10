# 0018: Fighting: layers, blows, shots, the one Land, and a first creature

- **Status:** accepted; numbers marked "by feel" are the owner's to change once they have played
- **Date:** 2026-12-10

## Context

Milestone 6 is the guide's build step 6 (§8.5, §8.6): shapes and layers, blows, shots, the one function that
lands a hit, a first creature with its states. The brief adds the player's health, dying and waking.

## Decision

**Layers and shapes** (§8.5)

- `Layers` is the guide's flags enum. Tiles answer from their tables through `Collision.At`: a wall, or the
  outside of the world, is `Terrain`; an object marked `Low` (a fence) is `Low`; a pit is `Edge`. A body is
  stopped by `Terrain | Low | Edge` (`Layers.Feet`), less whatever it crosses; a shot by `Terrain` alone. So
  feet stop at a fence and a shot flies over it, from one question.
- A `Being` is what can be hit: a body, a side, health, armour, and a circle round its middle. The player and
  every creature are beings. `Sides.Hostile` is the one table every hit asks.
- Each tick `Fighting.Gather` puts the beings into buckets four tiles a side; a reach asks only the buckets it
  touches, and gets what is there in the order of their numbers, so ties go the same way every time.

**A blow** is three times and a shape, in a table (`Blows`): a wind-up, a time at which it lands, how long it
lasts; and a circle a little way in front. At the landing time `Fighting.Blow` places the circle towards the
aim and hits every hostile being whose circle it touches and who is in front of the striker, once.

- The creature's bite uses the model's numbers: 0.35 s of winding up, lasting 0.35 s, landing 0.05 s in, a
  circle of radius 0.6 tile, 0.3 tile in front, with a lunge.
- The player's blow also strikes the tile aimed at, if it is within reach and no creature was hit. So one use
  of a pick fights or digs, and digging keeps its timing: a tool's blow lands at once.

**A shot** is a thing of its own (`Flight`). Each tick its circle is swept along its step. The first thing met
wins: a tile on `Terrain`, found by walking the grid along the step, or a hostile being's circle not yet on the
shot's own list. A piercing shot goes on; one with bounces left mirrors its direction in the surface met and
flies the rest of its step; any other ends. Its life counts down. Bursts and lobbed shots are not built yet.

**`Fighting.Land(target, hit)`** is the one function for blows and shots alike, in the guide's four steps:
refuse the dead, friends, the airborne and those inside their moment of safety; harm is `base − 0.75 × armour`,
never under a quarter of the base, times a chance from 0.9 to 1.1; take it, push, flash, let the target do
what it does of its own, remember who did it; raise one event (`Landed`). Tiles are struck through the world's
door, never through `Land`.

**Creatures** (§8.6)

- A kind is a line in `Creatures`. One system, `Mobs`, spawns, steps, moves and removes them all.
- A creature is its states, and a state is a file with one function that gives back the state to be in next:
  `Idle`, `Chase`, `Attack`, `Stagger`, `Die` (`Sim/States`). What only one state needs is in that state's own
  record on the creature.
- The first is the **mossback**, our own: a beetle of the cave with moss on its shell and eyes that shine in
  the dark. It notices the player within 8 tiles with a clear line, chases, attacks within 1.5 tiles, rests 1
  to 3 s after a blow, gives up after 5 s out of sight, and leaves moss.

**The player** has 100 health, 0.6 s of safety after a hit, and a bar in the corner. At nothing they lie where
they fell for 2.5 s and wake where they started, with all their health and what they carried.

## By feel, and the owner's to change

- The sword: 14 harm, a swing every 0.6 s (the model's), landing 0.08 s in. The pick as a weapon: 6.
- The bow: an arrow every 0.3 s (the model's), 15 tiles a second for 0.8 s, 9 harm. Arrows are not counted.
- The mossback: 40 health, 12 harm a bite, 44 pixels a second.
- What dying costs: nothing yet.

## Not done yet

- **A swing is not drawn.** The striker turns and the target flashes; a weapon in the hand is art for a round.
- **Creatures do not block each other**, and do not find their way round walls: they go straight (the guide's
  flow field comes with more creatures).
- **Creatures are put in the world by hand.** Spawning from their own ground comes with generation.
- **The active area, bursts, lobbed shots, winding up a weapon, critical hits, the number that floats up.**
