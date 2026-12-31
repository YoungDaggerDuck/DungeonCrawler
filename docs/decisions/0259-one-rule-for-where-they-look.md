# 0259: One rule for where they look, and a witch who is somewhere else

- **Status:** accepted
- **Date:** 31 December 2026
- **Amends:** 0171, 0256 and 0257 (each state of a creature turned it by itself)

## Context

The owner, 31 December 2026, with a recording: "Sometimes enemies don't look at the player? They look down? Can you carefully review and understand why and fix? For all goblins! But also evaluate if it happens for skeletons!" (21:04) and "Can you explain to me why this is happening? Didn't seem to happen for other enemies? Can we fix nicely without some clunky one-off logic? Just a robust setup?" (21:22). And: "Mage goblin can teleport to safety when you get too close - shooting homing mage shots".

Which way a creature looked was set in each of its states, by some twenty lines in nine files, and three states never set it: struck, springing back, coming out of a blow. There it kept the way it had last had, and whoever had gone round it in the meantime saw its side or its back.

## Decision

**`Gaze.Step` is the one place that turns a creature that is after somebody**, once a tick, after its state has done what it does: it looks at whoever it is after. It looks elsewhere only while its blow is on its way (from when that can no longer be turned until 0.16 s after it has landed), where it says so itself for that tick (`Mob.Looks`: a beast looks where it walks, whoever really runs shows its back, one that mends somebody looks at them, one that runs to the bell looks there), or if it can look at nothing (blind, dazed, shut up). Nothing it does turns it any more, and so nothing can forget to.

**A picture for being struck** (`FoePose.Hurt`): arms up, its face to whoever struck it, in place of the end of a blow, which was drawn from the front and looked down.

**The witch is somewhere else** (`States/Blink.cs`, `CreatureKind.Blinks`): somebody within 2.6 tiles, and she goes up in green light and is there again half a second later, some six tiles off, behind them if she can, in a clear line. For a moment after that she only stands there; then it takes her five to six seconds until she can again. With nowhere to go she stays. Her fire turns after them (`ShotKind.Seeks`, two radians a second), slowly enough to be stepped out of.

## Consequences

- Share of a fight in which each looks more than some 60 degrees past whoever it fights, before and after: goblin 18.3 and 1.8 %, brute 25.0 and 1.0, runt 14.5 and 6.7 (it runs), chief 13.9 and 5.5, raven thief 23.4 and 9.7 (it runs), raven captain 21.7 and 6.9, rattler 4.9 and 1.8. `MannerTests.TheyLookAtWhomTheyFight` holds them.
- A new state never calls `Turn` or `Face`. One that must look elsewhere sets `Looks`, each tick.
