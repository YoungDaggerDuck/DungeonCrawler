# 0267: Nobody is held where they stand by a fast sword

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0171 (how each bears itself in a fight), 0263 (goblins one can lose to)

## Context

Every creature was measured against somebody with a stone sword and nothing on. A goblin brute, one of the strongest that roam, cost them nothing. Followed state by state, the cause was the same for all: a stone sword strikes every 0.33 s and a hit stopped a creature for 0.30 s; the player's stroke comes before a creature's turn in a tick, so what was left to it was one or two ticks, and then it reeled anew. Whoever only held the button down was never struck back. The owner had said of goblins "need to be way harder", and of the dead "skeletons seem too easy": a part of both was this.

## Decision

- Struck again while it still reels, a creature does not begin to reel anew (`Mob.WasHit`). Each hit still shows, still pushes, still harms.
- As its reeling ends it is after them again in that same tick (`Stagger.Step`), so that one that is rested and near strikes back before the next stroke is there.
- A heavy weapon (`BlowKind.Breaks`) still puts off a blow that is being made ready, as before.

What had been given its strength while they were held was measured again and made milder: the mummy, the drowned, the old miner, the crab in its jar and the pots hit less hard and rest longer.

## Consequences

- Against a stone sword and no armour: a goblin costs half a heart to two, three of them four to five, a brute up to twelve for somebody careless and nothing for somebody who steps aside, an old miner ten, a pair of mummies six to eight.
- The camps, in metals: lost in copper, lost more often than not in bronze, won in iron by whoever reads the signs. That is where 0263 and 0264 wanted them.
- `MannerTests.NobodyIsHeldWhereTheyStandByAFastSword` holds it for everybody who strikes.
