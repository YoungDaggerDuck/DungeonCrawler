# 0273: Who lives in the pots, and where whoever flees looks

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0259 (one rule for where an enemy looks), 0265 (pots that live), 0266 (the pitcher's sap)

## Context

The owner, 1 January 2027: "Beets looking at the player when fleeing - fix. Stacked pots shouldn't turn into many large when killed. Redesign the spirit in the pots when it's released. Purple acid blobs from acid shooter plant."

## Decision

**Whoever says where it looks is heard, whatever it is doing.** The one rule of 0259 asked a list of states whether their word counted, and running away was not on it, so a beet ran one way and went on looking the other. Now `Mob.Looks` counts in every state but for the dead, the blind and those shut up in themselves; only *looking at whoever it is after* is still a matter of a few states. A state that stands still while it flees shows its back.

**A pile comes down pot by pot.** `CreatureKind.Stacked` says how many things stand one on another, `Mob.Pieces` how many still do, by its health. Each that is struck off goes to pieces where it stood; the picture is of those that are left. When the last one breaks, one spirit is out, and nobody else.

**The spirits are a little mist with a light in it, and each has kept something of its pot**: the lower half of a clay pot, as in a pair of trousers; the same in red clay, out of a flowerpot; and the lid, held on with both hands, out of the good vase. They come out with a leap, leave mist behind and give a little light as they run. Three kinds of one family (`Creatures.IsPotling`), all of one habit.

**The pitcher's acid is violet**: what flies, what lies on the floor, what it has in it, and what one takes home in a flask.

## Consequences

- A new state that looks elsewhere only sets `Mob.Looks`; `Gaze` needs no word of it. `OddTests.WhoeverRunsShowsTheirBack` holds it for all that flee.
- A pile costs as much as three pots did, in one fight and not in three.
