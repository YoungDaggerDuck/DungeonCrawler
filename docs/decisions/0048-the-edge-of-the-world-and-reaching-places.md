# 0048: The edge of the world, and reaching places: no edge in the machinery, an endless great wall; /go and /find read the tiles

- **Status:** accepted; changed in part by 0151 (how far ahead it is made); whether the world has an edge yet is the owner's to judge
- **Date:** 2026-12-11

## Context

The guide's [model] (§8.8) has a world with no edge: a first biome, a ring, a great wall, and outer biomes
beyond it in sectors. This milestone brings in two ring biomes. The world must stay closed by the game's own
rules (decision 0019), not by an invisible edge, and a developer and a tester need to reach a biome without
digging through bands no pick yet breaks.

## Decision

- **No edge in the machinery.** Chunks are a dictionary by place and region files are by place; sums are in
  `long` or `double`; the biome map is a function of any tile.
- **An edge in the content: the great wall**, from 320 tiles out (moved by the warp) without end, of deeprock,
  which has no health and so no strike digs (`TileKind.Health` 0). Why not outer sectors now: only two ring
  biomes are in scope, and more of them again would be filler every world walked into would keep; the region
  files a session holds stay a handful (decision 0024 noted an endless world wants them trimmed); tests can
  walk the whole world. Rejected: endless outer sectors now; a hard edge where chunks stop (a black cut, not the
  model's world); a great wall of rimstone, which the next pick, rimstone's key, would dig.
- **How far generation reaches.** From the farthest open ground of the ring, 328 tiles out (320 and the clamped
  warp of 8), generation makes chunks out to `Generation.Around` chunks each way: (3 + 1)·16 − 1 = 63 tiles on
  each axis, about 89 diagonally, so to about 418 tiles from the centre. Outer biomes that one day begin past 440
  would never have been made from the ring. A test keeps this arithmetic from the code's own constants
  (decision 0051).
- **`/go` takes a biome, a place, or `start`** (`Sim/Commands.Go.cs`):
  1. A place is two whole numbers of tiles, west to east and north to south (`/go -83 112`): for seeing a border,
     and for the border's film. It goes to the biome the map has there. A biome with no open rule, a band, is
     refused, by name or by place: "The Great Wall is solid rock: there is nowhere to stand." So no place past
     the ring, however far, is ever reached: the great wall has no end.
  2. The target is the biome's middle (`BiomeMap.MiddleOf`: halfway across its zone, at the middle bearing of its
     first run of sectors), or the place, moved to the nearest tile generation makes open of that biome within 32
     tiles from which at least 400 open tiles can be walked to (`ChunkGen.OpenNear` with `Commands.GoRoom`, which
     the art lab shares): never a pocket sealed by rock and pits, which cinderways' narrow ways made of one tile
     on seeds 3 and 32 (the review of milestone 12, M2; a hundred seeds are tested); or the player's waking place.
     Nearest is `Engine.Nearest`'s rule, the one /find and the landing below use too.
  3. Before anything is made, if any of the 3 × 3 chunks round the target waits on a region file that cannot be
     read just now, it is refused, and nothing changes. `IChunkKeeper.WaitsFor` asks that and changes nothing:
     `KeptAside` always says no; `Regions` says yes for a chunk not in the world nor in memory whose region file
     has not been read and was refused before, or is held now (it opens the file as reading does and lets go at
     once, reading nothing).
  4. The world round the target is made whole by `Generation.EnsureAround`, the one way a jump is made.
  5. The player stands on the nearest tile within 24 that the world has open to feet (`Collision`), ties by row
     then column: what is there now, not what generation made, for the player may have built or dug there; so
     here a pocket the player made is taken as it is. If
     there is none, it is refused and the player stays; the chunks made stay, as any made chunk does.
  It draws no chance.
- **The camera goes with a jump.** Further than 16 tiles from the player it is put on them at once
  (`Camera.JumpsPast`), where it had eased: after `/go`, or waking at the start, easing swept the view over all
  the world between, painting a screen of it a frame (the border's film found 960 tiles in a frame).
- **`/find` names the nearest ground of a biome** by its name or title in full (never by a beginning, so `moss`
  stays the item), from the plan's map, in squares growing outwards to 480 tiles: it reads the map, never the
  tiles, and makes nothing. Of the listed places structures will add (milestone 13), it is to say when the tiles
  there are not what the list says.

## Consequences

- Inside the great wall the world is about 40 × 40 chunks, in four region files round the centre.
- A world's content can grow outwards later (outer biomes past the wall, and a pick for deeprock) with nothing
  in the machinery changed.
- `/go` and `/find` are developers' tools as the console is (decision 0030); they are how the owner can see each
  biome now, before gates (milestone 13) give a way through the bands.
