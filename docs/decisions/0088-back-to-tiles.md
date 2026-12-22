# 0088: Back to tiles

- Status: accepted (milestone 18)
- Date: 18 December 2026
- Amends: 0013 (terrain from the world), 0079 (grass), 0081 (a pool's round shore), 0086 (what grows is in the grass)

## Context

The owner, on 18 December 2026, after seeing milestone 17's meadow: "This is really good progress! But I think we have
to take a step back for a while! Let's work on a more tile-based approach", with five new reference pictures (28 to
32 in `docs/art/references/`). Their points:

1. "We clearly see separate tiles - a repeatable tile as the ground - not exactly clones, but very similar with little
   variance and good blending!" And: "it should identify neighbors tiles and then either blend, natural SLIGHT
   variance".
2. "shrubs, bushes, clovers, rocks, etc. are also based on those tiles and placed on a tile. We have too much going on
   and need to go back to the roots of the game!"
3. "the pond should also work tile based and similar to our walls be a 'hole' - so opposite where you see sides".
4. Trees after the references. Lighting, animals and the rest come after.

They asked for it "almost identical" to the references, and the trees "basically 1:1". Pictures 28 to 31 are another
game's screenshots, and where 32 is from is not known. The rule this repository keeps (`CLAUDE.md`) is that nothing is
copied or traced from other people's work: only the owner's own pictures may be followed closely (0077). So we follow
the references in how the world is built: a tile repeated with slight variance, one thing to a tile, a pond sunk as a
hole with faces, the scale, the density and how few tones a thing has. Every picture is still our own, painted in
code. The trees are ours in the same build (a crown of clumps on a short split trunk), not copies of theirs.

## Decision

- **A ground may be a tile** (`GroundLook.Tile`, `TileLook`): one picture a tile wide, repeated. Its first design wraps
  round, so it lays side by side with no seam; its other designs are the first with a few tufts and specks moved inside
  a two-pixel margin, so every design meets every other along the same edge pixels. Half the designs go on the white
  squares of a chessboard of tiles and half on the black, so no two side by side are the same. With a tile, the
  ground's body is the tile and nothing else: no grain, patches, swaths, lie, blotches, clover drifts, bare earth or
  scattered details.
- **It still reads its neighbours**: where it meets another ground, the higher bulges in and grass ends in blades over
  the lower, as before; grass and grass under the sky are one material and one tile, so no line is drawn between them.
- **Water may be sunk as a hole** (`WaterLook.Sunken`): drawn by its tiles from which of the tiles round it are bank, a
  wall turned inside out: a face of stones over earth along its far bank down to a pale line at the water and the
  bank's reflection, a thin side of stone along its west and east banks, the near bank's lip over its foot. The meadow's
  pool is one; its outline is its tiles' (no longer round, 0081).
- Grass is the first ground drawn so (step 1). The cave's grounds follow; then the pond as a hole, what grows as one
  thing to a tile, and the trees.
- **Less going on**: a meadow holds about a third of the undergrowth and flowers it did (ferns, mushrooms, pebbles, tall
  grass, leaf clumps, the fringe's clumps, flower patches of every colour), so most tiles are grass and a thing stands
  on a tile with grass round it. Generation versions 100 to 119 are milestone 18's; 100 is this.
- The art lab's `no-repeat` rule does not ask a ground drawn as a tile, which is meant to repeat (`Subject.Tiled`).

## Consequences

- Grass has no clover drifts, no blotches, no bare earth showing through and no scattered tufts: clover, tufts and earth
  come back, if at all, as things on a tile of their own (step 3). The four tests of them are gone; `TileGroundTests`
  holds the tile.
- `GrassBare` and `SkyGrassBare` are kept for the looks that still read them, though grass now has none.
- For now the lead does the work without builders or reviewers (the owner, 18 December 2026); see `docs/work/process.md`.
