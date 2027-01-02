# 0262: Shades fade out, and a hut stands on its ground

- **Status:** accepted
- **Date:** 31 December 2026
- **Amends:** 0091 (the edge of a cast shade was frayed); adds to 0107 and 0258

## Context

The owner, 31 December 2026, of the half boats on the beach: "some shadow for the boat thing sand pile looks off?", "for the shadow, I meant this piece" (the dark band before the door), "Shadow still off. Please ultrathink. The tacks etc. don't seem natural! Soften and improve". Of one driven deep into a bank of sand and leaning: "No closer to before! Just a little sand and shading up the edges". And: "Please iterate and improve more! Ultrathink! Perfect it!"

## Decision

**No shade in the game has a frayed edge.** Every other pixel of it was left out, which on dark ground read as soft and on bright sand as a row of tacks. A cast shade is laid in flat steps now, deep at the foot, lighter, and two more in which it goes out, a pixel past what is in shadow (`ObjectArt.Softened`).

**On bright sand a shade is warm**, whatever throws it (`ObjectArt.IsSand`, `ArtLibrary.OnSand`).

**What a hut throws is worked out from its shape** (`tools/mockups/foes/sunk.py`): what it is like at each height, seen from above, pushed over to the right and a very little down. By the rule for everything else each column of its picture throws a shade of its own, and that of an open door is a dark band on the ground before it.

**The foot of the three boats is set by hand**, pixel by pixel, as everything fine should be in the end: a clean line before the door with a lit lip of sand, and a small heap at each post, bright on its upper left and in shade on its lower right, in the strand's own five tones, as the finds' sand is (0168).

## Consequences

- A new thing that stands in sand gets its heaps from `finds.py` or, if it is worth it, by hand.
- Thin things (a rope, a ring, a line of light half a pixel broad) are left out of a sculpture that is cut to pixels: they come out as noise.
