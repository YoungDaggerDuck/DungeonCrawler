# 0207: Chests for a home, two tiles broad, each with a logo one chooses

Date: 29 December 2026. Status: the owner's choice, built ("This is amazing!"). Adds to 0169 (chests that open as chests do), 0184 and 0189 (what they are bound with).

## Context

Step 6 of the plan: "A chest to store in." Until now a chest was found on the shore and carried home. The first drawings of one's own were a tile broad and had what they hold most of painted on their lids. The owner: "Love the chests! Once they are open, in the UI you can choose a logo to put on it if any! … They blend a tad too much with e.g., floor and could have a little darker color maybe and a little better shading"; and: "Maybe chests take up two tiles? closer to the flower chest already in game - but refine!"

## Decision

**Nine kinds, a line each in `Content/HomeChests.cs`**: one of each wood (oak, palm, cherry, pine, driftwood) and one bound in each metal (copper, bronze, iron, steel). Those of wood hold thirty things as any chest does; the bound ones forty, fifty, sixty and eighty, and their window is scrolled where it has more than three rows.

**One stands over two tiles and is one thing**: `TileKind.Wide`, with `Tiles.PartOf` and `PartState` for any thing over several tiles (what is its own lies over the three bits that say which part a tile is). It is set down whole or not at all, opened from either tile, and a pick on either takes up all of it, once it is empty.

**The logo is chosen, never told from what is inside**: a well beside the chest's name brings out thirty places where its things were, one for none. The number is kept in its west tile, how far the lid is up in its east one. It is laid into the lid, and is seen standing up as the lid does.

**They are drawn as the chest of the Blushgrove's bells is** (`tools/mockups/chests.py`): exact shapes looked at from where the game looks, wood darker than any floor, a flat tone to each board, the light from the upper left, and each kind bound and shut in a way of its own. The window is of the chest's own wood and metal.

## Consequences

- A new kind is a line in `HomeChests`, a line in `chests.py` (`KINDS`), and a run of `export_home.py`. A new logo is rows of letters in `logos.py` and its name in `Content/Logos.cs`, in the same order; there is room for one more (thirty-one in all).
- `Tiles.Sealed` is a bit such a chest uses for its logo: ask `Tiles.IsSealed(tile, state)`.
- What it takes to make them and how much they hold is proposed, the owner's to judge.
