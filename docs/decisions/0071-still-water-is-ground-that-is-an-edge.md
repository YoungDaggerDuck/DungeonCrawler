# 0071: Still water is ground that is an edge

- **Status:** accepted (milestone 16); how water looks is the owner's to judge
- **Date:** 2026-12-17

## Context

The owner asked for natural places in the caves: a pond, a meadow, a grove of blossom trees, an oasis (17 December
2026). A pond and an oasis need water. The brief keeps liquids that flow or spread out of scope: "a pond's water is
still, a tile of its own". The engine guide (§8.3, §8.5) gives a cell a layer for liquid, lying where there is no
ground, and says that a pit or a liquid is `Edge`: it stops feet that cannot cross it, and nothing else.

The liquid layer is not built. A tile has three layers (ground, wall, object), and every part of generation writes
those three: `Cell`, the letters a structure is written in (`Letters`, `Laid`), the text maps tests are written in
(`TextMap`), and the golden worlds kept as text.

## Decision

- **Still water is ground** with a field of its kind, `TileKind.Edge`: ground no feet stand on. `Tiles.IsEdge` is
  the flat array of it, and `Tiles.NoFooting(ground)` is the one question for "a pit, or an edge".
- **Two waters**: `still-water`, a pond's, dark and mossy; and `spring-water`, a skywell's, open to the sky (decision
  0072), clear, the sky lying in it. Both rank 0, lowest of every ground, so every bank bulges over them with its own
  rim, and the shore is a curve with no code of its own.
- **What asked "is this a pit" asks "is this an edge" too**: `Collision.At` (a body stops at the water as at a pit's
  lip, and a shot flies over), `Building.CanPlace` (nothing is built on water), `World.IsOpen` and `ChunkGen.OpenNear`'s
  open tiles (so `/go` never lands in water, and the console's spawning, through `IsOpen`, never puts a creature in it).
  A drop's body is stopped by an edge, as by a pit, so nothing slides onto water.
- **Two fixed letters**, `~` still water and `=` spring water, beside the five grounds of natural places (`_` silt,
  `-` sky silt, `"` grass, `^` sky grass, `'` sky petalfall), so that tests of feet, light and paint can be written as
  text maps. They were free: no test map used them as marks.
- **Its sounds** are the family `water`, silent at a step (no feet stand on it) and to a strike. What it sounds of
  itself, lapping, is the client's ambience (decision 0075).
- **How it is painted** (`TerrainPainter.Water.cs`): a `GroundLook` like any ground, holding a `WaterLook`. Water ranks
  lowest, so every bank bulges over it with its own darker rim, and the shoreline is the curve every meeting of grounds
  is. Out from that curve a pixel takes its tone by how far it lies from the nearest tile within two that is not water,
  in eighths of a pixel through the bank's bulge (the shape's table of roots, which reaches two tiles): along a north
  bank, the bank's rim and shade for two pixels, its cut edge, so the bank stands above the water (never `Void`); a wet
  line a pixel wide; pale shallows for two to three and a half pixels, as a slow drift says; the body, with the look's
  patches, grain and glints (its decals, on the body alone); and past `DeepFrom` pixels the deep, the body's patches
  and grain a tone down. So no tile's square shows in it (`ArtLabTests.WaterIsNeverBlackAndShowsNoGrid`: the lab's
  repeat is 0 for both). It reads the 24 tiles within two of its own, within `Reads` (`TerrainTests` holds that no painter reads further). Still water
  is dark and green with few glints; spring water is bright, with broad pale patches and more glints, the sky in it.
  The spring's glints were thinned from 260 tiles in a thousand to 120: at one a tile, they lay at the tile's pitch
  and the lab read a grid in them.

## Why not the liquid layer now

A fourth layer goes through `Cell`, every pass, `Letters`, `Laid`, `TextMap`, the chunk's arrays, region files, the
census and the golden worlds, for water that does nothing a ground that is an edge does not. A pond is still, and
the brief rules out flowing.

## Consequences

- A pond is laid by letters like any structure's ground, needs no new pass, and costs nothing to keep.
- When liquids come to flow, a pond is not one of them. Turning ponds into liquid would be a change of generation (a
  new version, decision 0050): the letters `~` and `=` would lay ground `none` and a liquid, and still water's tiles
  would be taken out. Nothing that ships now stands in its way.
- Still water cannot be dug, filled or built on. Whether a player may fill a pond is for when liquids come.
