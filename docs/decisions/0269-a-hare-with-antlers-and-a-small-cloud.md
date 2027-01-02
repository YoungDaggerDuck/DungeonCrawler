# 0269: A hare with antlers, a small cloud, and rain

- **Status:** accepted
- **Date:** 1 January 2027
- **Adds to:** 0114 (hops), 0171 (how each bears itself), 0186 (the torch), 0236 (useful things), 0254 (treasures)

## Context

The owner, 31 December 2026: "love wolpertinger"; "drizzle also nice"; on 1 January, after the last round of drawing, "65 and 54 good now!". On their cards: a hare with antlers and small wings that "zigzags, kicks, and glides off. Strike as it lands"; and "a small sulky cloud. Rains on you, puts out fires, and now and then a bolt. Move on when it darkens. Lead it over your crops and it waters them."

## Decision

- **Wolpertinger**, rare, in broad meadows. It comes by hops, each to another side (`HopKind.Zigs`; the side is its own number, `Mob.Zig`, saved), kicks with both hind feet, and is off over one's head on two wings that are not up to it (`Glides`, `States/Glide.cs`). It comes down flat on its belly every time and lies there for a second: that is when to strike.
- **Drizzle**, a small cloud, in meadows and on the beach. It keeps over one's head. What burns within a tile and a half of it goes out. Every few seconds it goes dark, and a ring on the ground fills: the ring stays where it is for the last half second before the bolt (`BlowKind.Above`, `States/Thunder.cs`), so whoever goes on walking is not there.

**Rain is a thing of its own** (`Rain.At(x, y)`): under the cloud, and where a bottle of it was broken. A torch in it is a **wet torch**, out, and burns again by itself after some twenty seconds: it is a tile with a line in the growth table which only goes on where it is dry (`GrowthRule.Dry`). Fires and whoever is on fire go out. What grows, grows twelve times as fast. Fish bite sooner.

**What they leave:**

| From | What | What it does |
| --- | --- | --- |
| Wolpertinger | an antler | thrown, it comes back, and strikes twice as hard on its way home |
| Wolpertinger, one in six | its lucky foot, worn | what creatures leave only now and then they leave half as often again |
| Drizzle | rain in a bottle | broken, half a minute of rain, some three tiles about |

## Consequences

- In hearts, as in 0268: the hare 2.0 and 2.4, the cloud 0.7.
- "Lead it over your crops" is true from the day there are crops: rain hastens whatever has a line in the growth table.
- Luck is asked of `Spoils.Oftener`, which every line of "one in so many" goes through; it makes nothing certain, and the promise that a treasure comes in the end stands beside it (0254).
- A creature that goes by hops is measured by its hops in `WalkTests`, four pictures to one.
- The pictures: `tools/mockups/foes/hare.py`, `drizzle.py`. Tests: `SpiderTests`, `SpiderFilmTests` (scenes 55 to 57).
