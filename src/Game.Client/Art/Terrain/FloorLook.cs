// What a floor of boards looks like, as data (decision 0109): the tones of its wood, darkest first, and its boards as rows of
// digits into them, which come round again every so many pixels (BuiltTextures.g.cs). TerrainPainter.Floors.cs lays it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record FloorLook
{
    public required Rgba[] Wood { get; init; }

    public required string[] Boards { get; init; }

    /// <summary>The tone of its boards at a place in the world, counted in pixels.</summary>
    public int At(int wx, int wy)
    {
        string row = Boards[Engine.Num.FloorMod(wy, Boards.Length)];
        return row[Engine.Num.FloorMod(wx, row.Length)] - '0';
    }
}
