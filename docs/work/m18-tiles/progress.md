# m18-tiles: progress

The lead's log. The brief is `brief.md`; decision 0088 holds the choices.

## Now

Steps 1 and 3 are done (the pond came first: it shows the change most); step 2 next.

## Done

- **Step 1, grass as a tile** (`TileLook`, `GroundLook.Tile`): one tile of tufts with a speck of shade at each foot,
  in four designs that meet along a two-pixel margin, laid by a chessboard so no two side by side match. Grass and
  grass under the sky are the one tile, so no line between them; grass still ends in blades over lower ground. Clover
  drifts, blotches, bare earth and grass's scattered tufts are gone from the grass (the four tests of them too);
  `TileGroundTests` holds the tile. The lab's `no-repeat` passes a tiled ground. Looked at: `build/shots/meadow/grass.png`.
- **Step 3, the pond as a hole** (`WaterLook.Sunken`, `SunkenLook`, `TerrainPainter.Sunken.cs`): the meadow's pool is
  drawn by its tiles alone, reading which of the tiles round it are bank. Along a far (north) bank: the bank's lip, a
  course of stones with dark gaps, a band of earth, a pale line at the water broken here and there, and the bank's dark
  reflection for two rows; a side of stone along a west or east bank, a dark line inside it; the near bank's lip over
  the water's foot. Its body is one flat tone with its ripples. It is no longer round (`Round` off): its outline is its
  tiles'. `TileGroundTests.APoolIsAHoleInTheGround`; looked at: `build/shots/tiles/pool.png`.
- **Step 4, first part: less going on** (generation version 100, goldens pinned; m18 takes 100 to 119): a meadow's
  ferns, mushrooms, pebbles, tall grass, leaf clumps, the fringe's clumps and flower patches about a third of what they
  were; the trees as round 25 left them. Looked at: `build/shots/places/meadow-alive.png`.
