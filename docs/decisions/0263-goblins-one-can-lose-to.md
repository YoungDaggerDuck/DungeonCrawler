# 0263: Goblins one can lose to, and a chief with several moves

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0257 and 0258 (their numbers, their chief), 0171 (one creature, one blow)

## Context

The owner, 31 December 2026, of the films of the goblin camps: "This is so good! But goblins need to be way harder! A camp and a boss should be an actually tough fight that people can lose." A camp cost somebody in copper some three hearts, and the chief was a goblin with more health: one blow, again and again, that any hit put off.

## Decision

**Each goblin is worth more** (`Creatures.Goblins.cs`, `Blows.Goblins.cs`, `Manners.Goblins.cs`): more health, harder blows, shorter rests, and three of them at somebody at once where two were (`MannerKind.Throng`). A heavy blow glints on the blade as it can no longer be turned (`BlowKind.Glints`): that is when to step aside.

**A creature may have several moves** (`CreatureKind.Moves`, `MoveKind`, `States/Repertoire.cs`). Each time its turn comes it picks one that fits how far off whoever it is after is; what it has just done it picks a quarter as often. What it has picked it keeps to while that fits, so chance is asked once a blow. What it means to do, what it did last and how often it has called are saved and hashed (`Mob.Moves.cs`).

**The chief has four**: a cleave, up to three in a row; a leap to where one stands, with a ring on the floor that fills until he lands; jars of fire, three at a time; and, hurt, round and round with the blade held out, which follows slowly and leaves him dizzy for a second and a half: the time to get at him. No blow stops him (`Reels = 0`). At two thirds and at one third of his health he throws his head back and roars (`States/Mustering.cs`): whoever stands by is thrown back, and two come to his help, out of the doors of the huts that still stand, else out of the dark (`Camps.Musters.cs`). **He comes last**: out of his hut only once no more than two of his folk are left (`CampPost.Last`).

**What is about to happen on the floor is drawn on the floor** (`Art/WarnArt.cs`): a ring that fills, in flat steps, never a shape that flashes.

## Consequences

- Measured with somebody who fights by what can be seen, in fourteen worlds, with the time it takes them to notice a sign going from a fifth of a second to three quarters: the camp and the chief cost 17 to 43 hearts in copper (12 to 14 of 14 lost), 12 to 20 in bronze (7 to 14 lost), 7 to 13 in iron (2 to 8 lost). Before, three.
- Goblins that roam are harder too: three of them cost a beginner two to five hearts.
- A new great foe gets moves, not health: a line of `MoveKind` each, a sign one can read, and a moment after the worst of them in which one can get at it. `ChiefTests` holds that each is done, lands on whoever stands still, and is seen coming at least 0.45 s before.
- Measure a change with `SANDBOX_MEASURE=1`, by metals, against a careful and a careless one.
