# 0172: Basalt in columns

Status: accepted (the owner, 27 December 2026: "Love the BASALT suggestion - that is 100% a go!"). Adds to 0021 to 0023.

## Context

Where Mossdeep meets the Cinderways the plan for the whole game wants something of its own. Of three mock-ups of that border (`tools/mockups/borderland.py`) the owner chose basalt, and said of it: "I like that basalt is unique. Not all new biomes/borderlands have to have a new 'shape' could easily just be a texture btw. So let's not overuse this!"

## Decision

Basalt is one thing in four forms, and all of them stand on one lattice laid over the whole world, a column to each eight pixels, every other row half a step lower: four to a tile.

- **The rock** (`column-wall`): a block as every wall is (decision 0021), a tile high on its own tile, dug out tile by tile. What is its own is that it is drawn column by column, the farthest first, each to a height of its own, and that a mass of them ends in the shape of its columns.
- **The ground** (`column-ground`): the same columns broken off level. It is laid over the ground under it, which shows in its gaps and past its edge. So rock that is dug out leaves the floor it stood on.
- **What stands about**: a stub on one tile, a stand on two, and one great stand on eight, each broken as a boulder is, whole.
- **How green its heads are, how much ash lies on them and how much still glows between them** is the tile's state (`Content/Basalt.cs`): nearer the moss it is green, nearer the ash dusted and hot. Generation gives it. What a player sets down is bare and cold.

It is the only rock of the game with a shape of its own. A new land has the game's own rock in tones of its own, unless the owner asks for a shape.

With it come ferns that have turned gold (`gold-fern`).

## Consequences

- `Terrain/TerrainPainter.Columns.cs` draws rock and floor, `ColumnLook` holds what there is to say of them, and `ObjectArt` the stands. A column reads no farther than two tiles, as every painter does.
- `Tiles.PartOf` says which part of a stand a tile is; the stroke that breaks one takes them all.
- `/go stillfire` goes to the nearest of it. The name is the owner's to change.
