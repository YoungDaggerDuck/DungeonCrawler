# 0066: What a place gives back: roots cut leave a stump, stones taken leave chips, and each comes back in time

- **Status:** accepted, at the owner's word (roots and loose stones taken come back after a random time, 11 December
  2026); the times, the looks and the hold that keeps off a stump are the owner's to judge by feel
- **Date:** 2026-12-17

## Context

Roots and loose stones are what the first loop is made of (decision 0037): wood for a workbench and its tools, stone
for a pick. Taken, they were gone for good, so a player who stayed in the first area could run out. The owner asked
that they come back, after a random time, whether the player is near or away, as in a farming sandbox, and that nothing
spread. Decision 0065 gives the means: a tile with a line of the growth table keeps the tick it is due.

## Decision

- **What an object leaves when taken is a field of its kind**: `TileKind.Leaves`, by name, "" for nothing. Roots leave
  a **root stump** and loose stones leave **stone chips**. `Digging.Strike` writes what is left in its place, through the
  one door, where it wrote nothing before; so the stump is timed as it appears.
- **Two lines of the growth table** (`Growths.cs`, the owner's numbers to judge):
  - `root-stump` becomes `roots` in 6 to 12 minutes;
  - `stone-chips` becomes `loose-stones` in 4 to 8 minutes.

  Each place draws its own time within the range, from the session's chance as it appears (decision 0065), so a row of
  roots cut together comes back one by one.
- **A stump and chips are flat objects** (`Flat`): painted with the ground, blocking nothing, giving nothing, and
  cleared at a stroke (health 1), even of bare hands. A place cleared gives nothing back: that is how a player keeps
  a floor clear. Their looks are first looks, shown in the art lab and not scored.
- **A hold of use keeps off what it left** (`Player.KeptOff`). Held on roots, a pick's first swing cuts them and the
  swings after it would clear the stump at once, so that nothing would ever come back for a player who digs with the
  button held, as most do. So the player keeps the tick the hold of use began (`heldSince`, nothing while use is let
  go), and a held use strikes no tile whose time began at or after it: the time a timed tile began is worked out from
  its timer (`Growth.Began`: its due tick less what its lot gives), so nothing more is kept for it. Every stump and chip
  a hold leaves is kept off, however many and in whatever order the hold goes over them, swept back and forth or not
  (review 1, M1); a new press, or another hold, clears them. A stump an earlier hold left is cleared by a held sweep, so
  a floor can be cleared by holding. What began to grow during the hold (a clump a sprout became) is kept off too,
  which only spares it. A leftover with no line in the growth table has nothing to come back, and is not kept off. The
  tick is part of the player's state that decides what happens next: saved (`heldSince`, none if a save does not say)
  and hashed, a single number however long the hold. It ends when use is let go and when the player dies; a button
  held through waking begins a new hold. A held pick still swings at a stump it keeps off, and nothing happens: the
  owner judges how that feels.
- **What is laid by generation is not timed** (decision 0065): the roots and stones of a new world are the end of their
  lines, and only those that were taken come back.

## Consequences

- A player who stays in the first area never runs out of wood or stone; a cleared floor stays clear.
- Cutting roots and taking stones now draw from the session's chance (a lot for what they leave, and the yield of
  roots, decision 0067), so scripts that do either draw more than before. The suite's scripts did not move: the tests
  that changed are those that looked at the tile after a cut (`FirstLoopTests`, `GrowthTests`) and the console's
  completion of `/find st`, which now offers `stone-chips`.
- The owner judges the times, the stump's and the chips' looks, and whether a held button should clear what it left.
