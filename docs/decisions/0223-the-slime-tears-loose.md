# 0223 · The slime tears loose

Status: in the game; the owner has not seen it yet
Date: 30 December 2026
Adds to: 0218

## Context

The owner on the slime that ate a chest (30 December): "For the slime, make that a bit more interesting." It sat where it lay from the first blow to the last.

## Decision

- **With 64 % of it left it tears itself off the floor** (`Gulps.Loose.cs`): a little less than it was, no tiles any more, and it comes after whoever did it. Two leaps, each to where they are going, with a round on the floor that says where; then up under the roof, from where only its shadow is to be seen, following them; bits of it rain down as it strikes the roof; and it falls. Each time it lies flat for a moment: that is when to strike it.
- **Whoever is under it is inside it.** They go nowhere and it squeezes them, but a blow from in there tells twice, and with E they take what still hangs in it, a thing at a time: what is left of its supper, and then they pull at the chest, which hurts it. After 3.6 s, or six pulls and blows, it spits them out the way they aim. To be swallowed is a danger and a way to win: one may let it happen.
- Its supper comes out in another order, the sword last, so that there is mostly something worth taking from inside.
- **Left alone it goes back to where it lay** and is tiles again, asleep and whole; so it does if the player leaves for good.
- It holds 400 instead of 340. Measured (hearts lost, careful and careless, without armour): stone sword 4.6 and 5.8 in some 50 s; copper 2.6 and 2.7 in 23 s; bronze 2.5 and 1.2 in 22 s; iron 2.8 and 2.7 in 18 s.

## Consequences

- `Player.SwallowedBy` may be `Gulps.Within`, which is no creature's number: ask `Gulps.HasSomebody`.
- While somebody is inside it, what hangs there is all that `Wild` offers.
- A struck slime of this size is tinted, not turned all white.
