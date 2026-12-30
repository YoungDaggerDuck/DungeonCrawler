# 0225 · A slow lock, and the dark

Status: in the game; the owner has not seen it yet
Date: 30 December 2026
Adds to: 0219

## Context

In the hall of the watchers (0219) somebody who looked round now and then lost nothing and was out again in eight seconds; and the hall lay in the dark from the first, so that nothing of it was to be seen from its door.

## Decision

- **Six lamps burn in it**, two by the way in, two in the middle, two by the chest: all of it is seen from the door, and all six of them.
- **The chest has a slow lock** (`ChestLock.Turns`): each press of E turns it once, five times in all, and for that moment one looks at the lock, wherever one points. So they come nearer behind one's back, a tile or two for each turn, and between two turns one looks round. Small lights over the chest say how far it is.
- **As its lid goes up the lamps go out**, two by two from the far end to the way out. In the dark one sees 6 tiles instead of 15, and they are quicker by then.
- **Whoever leans on one shoves it a tile**, if there is room behind it: nobody is ever walled in.
- Measured, hearts lost: looking round four times a second none, once a second 1.5, never 4.4.

## Consequences

- They were sculpted anew (`tools/mockups/watchers.py`): a robe that flares, a mantle, a hood cut aslant so that the dark in it is seen from beside too, sleeves; hands in them, one arm put out, both raised. Each is told apart from any side.
- `Watchers.Sees` says how far somebody sees in there; the light of their look on the floor is as long.
- The lamps are temple lamps that become dead ones: a hall whose chest has been opened stays dark.
