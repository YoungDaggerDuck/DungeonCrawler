# 0242 Nothing is thrown out of a chest

- Status: accepted (the owner, 30 December 2026: "plaese dont have chests just drop items. You open them like chests in terraria and can take what you want")
- Date: 30 December 2026
- Amends: 0120 (the temple's coffer), 0126 (the keepers' house), 0168 and 0169, 0223, 0226, 0227, 0228

## Decision

- Every chest, coffer and casket in the world opens as a chest does: a window with slots, take what one wants, take all, put things in. That goes for those of a place as well: the temple's coffer, the house's, the slime's, the five fires', the house of yesterday's, the drowned room's.
- What is in one is dealt when its lid first goes up, by its kind's hoard or its place's own list, and what is left in it stays there.
- What is struck to pieces (a cask, driftwood, a pot) still drops what it held: that is no chest.

## Consequences

- A place that gives a treasure gives it a chest of its own kind with a `Hoard`; it never calls `Drops.Burst` for one. `ChestTests` asks it of every kind that is dealt.
