# m18-tiles: progress

The lead's log. The brief is `brief.md`; decision 0088 holds the choices.

## Now

Step 1 is done; step 2 next.

## Done

- **Step 1, grass as a tile** (`TileLook`, `GroundLook.Tile`): one tile of tufts with a speck of shade at each foot,
  in four designs that meet along a two-pixel margin, laid by a chessboard so no two side by side match. Grass and
  grass under the sky are the one tile, so no line between them; grass still ends in blades over lower ground. Clover
  drifts, blotches, bare earth and grass's scattered tufts are gone from the grass (the four tests of them too);
  `TileGroundTests` holds the tile. The lab's `no-repeat` passes a tiled ground. Looked at: `build/shots/meadow/grass.png`.
