# 0224 · The singing stones

Status: in the game; the owner has not seen it yet
Date: 30 December 2026

## Context

The owner on the small places (30 December): "carefully go over each one, see what works, what is nice, and what can be improved - functionally, mechanically, interestingly". The geode was lovely to look at, every crystal like every other, and there was nothing to do in it.

## Decision

- **In the heart of a geode grows a great crystal with something shut up in it, and round it stand five crystals of colours of their own**: red, amber, green, blue, pale, the lowest note the largest (`tools/mockups/chimes.py`, by the hand that carved the crystals of the deep rock).
- **It hums three notes, and asks for them back** (`Sim/Chimes`): each time the crystal whose note it is lights up, and a spark goes over to it. Rung in that order with E, a click or a pick, it hums them again with one more, then with another; and then it springs open. A wrong one jars and it begins again. Nothing hurts, nothing hurries.
- What was in its heart: gems, coins, and the first time the **echo stone**.
- **Nothing of it can be broken before it is open.** Then all of it can: the five are taken home whole, set down in any order, and played.
- Its song is drawn when somebody first comes near and forgotten when they are gone; what is under way is saved and hashed.

## Consequences

- `Digging` asks `Chimes.Whole` whether a pick only rings what it strikes.
- The great crystal takes the colour of its neighbourhood as the rest of a geode does (`Masses.InColour`).
- The geode is a tile broader each way.
