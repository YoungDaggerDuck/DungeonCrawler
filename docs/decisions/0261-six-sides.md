# 0261: Whoever keeps its eyes on somebody is drawn from six sides

- **Status:** accepted
- **Date:** 31 December 2026
- **Amends:** 0170 ("we just have 4 directions"), for the goblins, the dead and the raven thieves; 0259

## Context

The owner, 31 December 2026: "I think what confused me is that some of the also (when looking sideways) look side-down - as we agreed, so not your fault! If the player is standing side-up but slightly more side than up, it can be a tad confusing looking! ... Let's consider if it is worth to have side up, side down - or just one straight side??" (21:56). Of three ways drawn for him: "I suggest c - and only for enemies for now! Not bats etc.!" (22:23), "Maybe just side up side down" (22:27), and of a film of two views against three: "this approach for the side views works! Up and down versions just" (22:35).

## Decision

**The nine goblins, the five skeletons and the four raven thieves have two pictures for a side**: half toward us, as before, and half from behind (`tools/mockups/foes/aslant.py`). There is none straight from the side. It is the same sculpture turned on: the body 124 degrees round, the head 102, so that the near eye, one amber pixel broad and two high, is the last thing there is of the face, and a raven's beak points up the screen. A goblin's ears, which stand out to either side, are laid back there, or one would point straight at us and be nothing.

**In the simulation** it is `Mob.Upward` beside `Mob.Heading`, set by `Mob.Side6` alone: the front for somebody within 28 degrees of straight below, the back within 26 of straight above, the two sides between, split at level. Each line is crossed only some degrees past it, or two pictures would flicker. It is saved and hashed, since a shield is where one sees it (`Mob.LooksAlong`).

Everybody else, beasts, bats, the people of the tavern, the player, keeps four sides.

## Consequences

- `MannerKind.Eyes` is what says that a creature has them. Its pictures are asked for with `Of(way, pose, up)`; one that has none from there shows its side again.
- They are seen from the right one of the six for 94 to 99.9 % of a fight (`MannerTests.ToASideTheyLookUpTheScreenOrDownIt`), and their colours lie as still as from the other sides (`WalkTests`).
- `export_foes.py` and `export_wildfolk.py` write six ways; the first two bytes of neither say how many.
