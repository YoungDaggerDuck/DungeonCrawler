# 0109. Wooden floors: a layer of their own over the ground, each tree its own floor

Status: accepted (the owner's choice, 22 December 2026).

## Context

The owner asked for wooden floors to build a house on, and of the five drawn (`tools/mockups/look_house.py`): "Regualr
trees can be turned into farmhouse boards. Palms into Parquet. And Cherry blossoms (added later) into Herringbone. Pines
(added later) into Cabin Boards. So add those for now!" Ground is a tile the game reads much from: whether it lies under
the sky (`Tiles.IsSky`), what grows on it, how it sounds. A floor put in its place would take the day from a house in a
meadow, and digging it up would leave a hole or need a memory of what was there.

## Decision

- **A floor is a tile of a fifth layer** (`TileLayer.Floor`, `Chunk.Layers` 5), over the ground and under what stands. The
  ground stays: the day still falls on it, and it shows again when the floor is taken up. An empty floor layer adds
  nothing to a chunk's hash or its record, so generation's version and its worlds are as they were.
- **Four floors** (`oak-floor`, `palm-floor`, `cherry-floor`, `pine-floor`), repeated pictures of 64 or 48 pixels
  (`FloorLook`, `BuiltTextures.g.cs`, exported by `tools/mockups/export_build.py`), read by the pixel's place in the world so
  that boards run on from tile to tile, with a lip along an edge that ends on ground (`TerrainPainter.Floors.cs`).
- **Each tree gives its own wood**: the meadow's trees `wood`, palms `palm-wood`, a blossom tree `cherry-wood`, a spruce
  `pine-wood`. A blossom tree stands in groves already. Spruces are drawn but grow nowhere yet.
- **A floor is laid on any footing with no wall and no floor** (`Building`), bare or under what the player put there; it is
  not laid under what grows, and nothing is planted in it.
- **A blow finds a wall, then what stands, then a floor** (`Digging`), and **a hold takes floors only if it began on one**
  (`Player.HeldFloor`, saved and hashed). Without it, holding the button to clear a table from a room would take the boards
  under it on the next blow. A blow too weak for a floor does nothing and says nothing.
- A step sounds as the floor does. Nothing spawns on a floor (`Spawning.Places.cs`).

## Consequences

Saves made before are read as they were. A floor keeps creatures from spawning in the light and in the dark alike: that is
what a home is for, and the owner may want it otherwise. Another floor is a tile, an item, a recipe and a `FloorLook`.
