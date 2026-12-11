# 0010: How the world is stored and how it gets on screen

- **Status:** accepted
- **Date:** 2026-12-10

## Context

The guide fixes the shape (§5.5 to §5.8, §8.3): tiles in chunks of 16 x 16, four layers to a cell, one door for
change that raises events, a ground pass of baked chunks, and a standing pass in which a depth buffer does what
sorting would. It marks most of the drawing as a new design, and leaves the details open.

## Decision

**The world (`Game.Sim`)**

- A chunk holds, for each of its four layers, an array of `ushort` tiles and an array of state bytes. Tile ids
  are constants in `Tiles`; a kind's lasting name is a string, for saves to key on later.
- `World.SetTile` is the one door, in the guide's order: nothing if nothing would change, `TileChanging`, the
  write, `TileChanged`. A place with no chunk cannot be changed. Generating and loading write straight into a
  chunk before it is added.
- `World.Hash` is a sum of a hash of each chunk, each of which holds its own place, so the order chunks were
  added in does not matter. Tests compare worlds by it.
- `TextMap` is a piece of world written as rows of letters. Tests build their worlds from it, and generation
  will stamp its hand-made rooms from it.

**The picture (`Game.Client`)**

- `ChunkBaker` paints a chunk's ground on the CPU and lists its walls and objects. It reads the world through
  the same questions anyone asks, up to two tiles past the chunk's edge, and a change that near makes the chunk
  dirty. It knows nothing of the GPU.
- The ground under a wall is painted, plainly, because a wall's rounded corners let a pixel of it show.
- A wall is in its chunk's list with its finished picture (a tile wide, a tile and `WallH` tall). It is drawn as
  two quads on one base line, the top and the face, so that each can take its own light later. The face is
  skipped when the tile to the south is a wall, which would cover it.
- An object is in the list by kind and place only. Its picture comes from the clock when it is drawn, so a
  torch flickers without anything being stored.
- `WorldRenderer` gathers the standing pass into one list each frame, kind by kind (walls, objects, then what
  moves, by order and id), and draws it with one depth for each quad from its base line. A test shuffles that
  list and gets the same pixels.
- What stands is drawn from two tiles north of the view to six south of it, and the depth runs over that span.
- Baked chunks are kept for the view, a ring round it and 24 more; past that the one unseen the longest is
  reused, picture and all, so the atlas does not grow.
- `Overview` paints the same thing on the CPU by sorting from north to south. A test compares it with the GPU's
  depth buffer, pixel for pixel. It is what `--overview` saves.
- The camera, the scale `S` and the pointer's tile are the client's (`Camera`, `View`). The simulation never
  asks about them.

## Consequences

- Rule 6 holds by construction: a renderer can be thrown away and made again, and a test checks that one kept
  up to date through random changes draws the same pixels as one made fresh.
- Every wall top is a quad of its own, about 400 in a screenful of solid rock. They share an atlas page, so they
  are one batch.
- Until the world is generated (milestone 7), the window shows a small hand-made cave, `DemoWorld`.
