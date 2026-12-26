// What a kind of fence is put together from (ObjectArt.Fences.cs, decision 0110): its colours by letter, and its parts by
// name. Written by tools/mockups/export_build.py into ObjectArt.Fences.g.cs.
//   North, South    what runs away from the post to the tile's edge, up and down the screen
//   Away            a tile of a run up and down the screen that has no post
//   Along0, Along1  a tile of a run across the screen that has no post, on an even and on an odd tile
//   West01, East12  from the tile's side to the post: on an even (0) or odd (1) tile, the next post one tile off or two
//   Post, Bolts     the post, and what it has more when a neighbour stands beside it

namespace Game.Art;

public sealed record FenceParts(Pal Colours, IReadOnlyDictionary<string, FencePart> Parts);
