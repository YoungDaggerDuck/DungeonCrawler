// Fences (decision 0110, the owner's choice of the mock-ups in tools/mockups/look_fences2.py): the ranch's boards with
// crosses, white pickets, and withies woven round stakes. ObjectArt.cs is the hub; the parts are ObjectArt.Fences.g.cs.
//
// A fence joins whatever fence or wall stands on each of its four sides. So its picture is chosen by its neighbours, and
// not by its place alone: a shape, worked out from the world when a chunk is baked (FenceShape.At, ChunkBaker) and kept
// with the tile (StandingTile). A shape is the number of its picture, as a design is of another kind's. Shape 0 is a fence
// alone: a post.
//
// A run of one kind goes without most of its posts: a picket and a wattle have one at each end, corner and crossing; the
// ranch has one every other tile across the screen besides, and every third up and down it.
//
// The view is a block's (docs/art/walls.md): a fence stands twelve or thirteen pixels, about half of a block's top and face,
// and shows the top of all it is made of. Its shadow is not in its picture nor under it: it is painted into the ground
// (TerrainPainter.Fences.cs), so that the shadows of a run never lie doubled.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    // How far a fence's picture reaches over its own tile.
    const int FenceOver = 5;

    /// <summary>True for a kind whose picture is chosen by its neighbours (TileKind.Joins): a fence.</summary>
    public static bool Joins(ushort kind) => Tiles.Of(kind).Joins;

    static FenceParts PartsOf(ushort kind) => kind switch
    {
        Tiles.PicketFence => PicketParts,
        Tiles.WattleFence => WattleParts,
        _ => RanchParts,
    };

    /// <summary>A fence in one of its shapes.</summary>
    public static Picture FencePicture(ushort kind, int shape)
    {
        // A palisade is drawn whole for each of the sides it can join, and once more for tiles at odd places.
        if (kind == Tiles.Palisade) return PropPicture(kind, (shape & 15) + (FenceShape.Of(shape).Odd ? 16 : 0), 0);
        FenceParts parts = PartsOf(kind);
        var picture = new PixelCanvas(Look.TS, FenceOver + Look.TS);
        FenceShape s = FenceShape.Of(shape);
        void Lay(string name)
        {
            if (parts.Parts.TryGetValue(name, out FencePart? part)) Sprites.Stamp(picture, part.Rows, parts.Colours, part.X, part.Y + FenceOver);
        }
        int odd = s.Odd ? 1 : 0;
        if (s.Bare)
        {
            Lay(s.East ? $"Along{odd}" : "Away");
        }
        else
        {
            if (s.North) Lay("North");
            // A kind with no spans of its own has only the one.
            if (s.West) Lay(parts.Parts.ContainsKey($"West{odd}{s.WestSpan}") ? $"West{odd}{s.WestSpan}" : $"West{odd}1");
            if (s.East) Lay(parts.Parts.ContainsKey($"East{odd}{s.EastSpan}") ? $"East{odd}{s.EastSpan}" : $"East{odd}1");
            if (s.South) Lay("South");
            Lay("Post");
            if (s.West || s.East) Lay("Bolts");
        }
        return new Picture(picture, Look.TS / 2, FenceOver + Look.TS);
    }

    /// <summary>A fence as an item: a stretch of it a tile long. The ranch's is a whole cross, from the middle of one post to the next.</summary>
    public static PixelCanvas FenceIcon(ushort kind)
    {
        bool cross = kind == Tiles.Fence;
        PixelCanvas west = FencePicture(kind, (cross ? new FenceShape { East = true } : new FenceShape { East = true, West = true, Bare = true }).Number).Colour;
        PixelCanvas east = cross ? FencePicture(kind, new FenceShape { West = true, Odd = true }.Number).Colour : west;
        const int half = Look.TS / 2;
        Rgba At(int x, int y) => !cross ? west.GetPixel(x, y) : x < half ? west.GetPixel(x + half, y) : east.GetPixel(x - half, y);
        int top = 0;
        while (Enumerable.Range(0, Look.TS).All(x => At(x, top).A == 0)) top++;
        var icon = new PixelCanvas(Look.TS, FenceOver + 13 - top);
        for (int y = 0; y < icon.Height; y++)
            for (int x = 0; x < icon.Width; x++)
                if (At(x, y + top) is { A: > 0 } c) icon.SetPixel(x, y, c);
        return icon;
    }
}
