# 0124: Two wands, one click each

Status: accepted. Date: 23 December 2026.

## Context

The mock-ups of the two spells (0117 and after) grew a whole meadow and a whole sea round the player. The owner: "simplify the spells a bit more - think core keeper or terraria style! I love how cool they look, but too complex for regular use!"

## Decision

- A spell is a **wand**: held, aimed, one click, one thing thrown, one effect. Its cost is Glow (`ItemKind.Glow`); with too little, nothing is thrown and it ticks once for the press.
- **The Bloom wand** (3 Glow, a use each 0.42 s) throws a seed that falls where it is aimed, seven tiles off at most. A flower opens there: whoever stands on it is hurt (9) and held for 1.2 s.
- **The Breach wand** (5 Glow, a use each 0.60 s) looses a small whale that leaps three times, 2.6 tiles a leap. Whoever is where it comes down is hurt (11) and thrown away from the splash. It crosses water and low things in its leaps, and a wall brings it down before it.
- Both are **shots that leap** (`ShotKind.Leaps`, `Leap`, `Aimed`, `High`, `Burst`, `Holds`): they touch nobody on their way and act in a circle where they land. Another wand is a line in `Shots` and one in `Items`.
- A creature **held** (`Mob.Held`) goes nowhere and does nothing until it is let go. It is saved and hashed.
- Glow comes back faster: 1.25 a second, not 0.5, so that a wand is a weapon and not a treat.
- The small whale is the whale of the Starwell in small and stouter (`StarWhale`), painted in sixteen ways and nine moments, once each. What is still under the ground as it comes up is not drawn.
- Where it lands it leaves a puddle for 1.8 s, laid thin and see-through on the ground, whose waves are the game's deep water (decision 0125). A drawn ring was tried first; the owner: "not just circles".

## Consequences

The great versions of the spells stay in `tools/mockups/spells.py` only. The numbers are first guesses for the owner to judge.
