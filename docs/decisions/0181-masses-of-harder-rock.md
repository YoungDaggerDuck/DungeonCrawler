# 0181: Masses of harder rock

Status: accepted (the owner's choice, 28 December 2026: the third map of `8-map-three-ways.png`, masses of all sizes); how much of the land they take is his to judge. Amends 0053 and 0165.

## Context

Harder rock has to lie somewhere. Of three maps (one great heart in each land, a belt, or masses of all sizes everywhere) the owner chose masses of all sizes. The plan calls them shells; he asked what was meant, so they are **layers**: the land's own rock outside, then rimstone, then slate, then deeprock.

## Decision

**A mass is a few discs run together, its edge restless** (`Gen/Masses.cs`, `Content/MassShape.cs`). Three sizes, laid the broadest first, each in a square of its own: up to 164 tiles across, up to 76, up to 36. Its broadest disc lies where there is the most room of some places tried; others run into it and into each other, each in the room it has, so it sends arms out between what it has to keep off.

**How deep a tile lies says which rock it is** (`Content/MassKinds.cs`): the smallest are rimstone alone, those 20 tiles deep have slate within, those 42 deep a heart of deeprock. A few are marble in place of slate, or navy marble in place of deeprock.

**They keep off** home, the coast, the valleys, the places a world has a set number of, and each other. So between two there is always the land's own rock with its caves, and nothing is closed off: whoever has a stone pick goes round.

**Places keep their room** (`Gen/HeldPlots.cs`). With the masses first, three meadows in four had no room any more. So a plot whose roll gives it a meadow, a grove or an oasis holds its middle for it, whether or not it finds room there in the end, and the masses lie between; of what somebody built, every other plot. That is told from the seed and the map alone, without planning the plot.

**Near home every world has** one mass that goes down to deeprock, one of white marble and one of rose, and one of each rare room (0182). They are told all at once for the island's sure land, so it is the same whichever tile asks first.

**A way in** leads to a hollow of the outermost layer from the nearest cave of the land, wherever there is one within some twenty tiles: about one mass in five. One sees what lies in there before one has the pick for it.

## Consequences

- Masses are a quarter to a third of the land (26.9 % over five seeds round home). Of the places under the sky at least seven in ten are where they were (`MassTests`).
- The pass comes first: a tile of a mass is the mass's, and no other pass is asked.
- What lies round home is laid when first asked after, some 30 ms once. Past it a mass is laid as a tile near it is asked.
- Generation is version 240 (this milestone takes 240 to 259).
