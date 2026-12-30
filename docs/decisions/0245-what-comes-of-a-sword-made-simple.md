# 0245 What comes of a sword, made simple

- Status: accepted (the owner's picks of thirteen examples, 30 December 2026: "Fire 3 - but a crack in the ground on that strong hit follow the sword - so looks weird if player moves. Just remove that! / Water 1 / Whale 4 / Stone 1 but add one more stone/range in the end")
- Date: 30 December 2026
- Amends: 0238

## Context

"please simplify what comes out. Fire should just be more of a fire burst particles. same with water. Whale we rethink a bit", "Simple fireball type thing!"; and of the stones: "more 3d looking stones popping ACTUALLY up of the ground. So they fucking DIG OUT OF THE GROUND coming up clean - but then their shape is a tad simpler closer to our stones".

## Decision

- **One plain shape that parts**, few colours, brightest at once and soon gone (`Art/RelicPictures.Bursts.cs`): the Fifth Ember's third blow bursts three times along the ground, each time smaller and farther out; every second cut of Tidecutter throws a ball of water that flies and bursts, and splashes whoever stands close by.
- **Stones dig themselves up** (`tools/mockups/risingstones.py`, `Art/RisingStones.cs`): the ground lifts and breaks, a stone comes up through it a little too high, settles, what lay on it slides off, it stands clean, and goes down again. Four, each larger and farther out. The plates round it are of the ground it comes up out of, whichever that is.
- **The old whale calls** instead of leaping: a ring runs out and drives everybody away. It goes with whoever called: left where it began, two rounds with two middles looked like a slip.
- **Nothing on the ground goes along with a stroke.** The crack a blow left there was drawn with whoever struck and followed them; it is gone.

## Consequences

- What is drawn with somebody goes where they go; what lies on the ground stays where it is: ask which of the two a thing is before drawing it. `FeatTests` holds the rules of all four.
