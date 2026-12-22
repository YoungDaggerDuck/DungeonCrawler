// What a wall that is built looks like, as data (decision 0111): the tones of its stone, and of its beams if it is timbered,
// darkest first; and its face as rows of letters into them, four tiles long, a digit for the stone and a letter for the beams
// (BuiltTextures.g.cs). WallLook.Built holds one; TerrainPainter.Built.cs paints it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record BuiltLook
{
    public required Rgba[] Stone { get; init; }

    /// <summary>The beams that lie along its top and stand at its ends; none for a wall of stone alone.</summary>
    public Rgba[]? Timber { get; init; }

    /// <summary>The tones of the beams along its top, darker than those of its front so that its front edge stands out.</summary>
    public Rgba[]? Top { get; init; }

    public required string[] Face { get; init; }

    /// <summary>The colour of its face at a place along it, counted in pixels of the world, and a row down from its top.</summary>
    public Rgba At(int wx, int v)
    {
        string row = Face[v];
        char c = row[Engine.Num.FloorMod(wx, row.Length)];
        return c <= '9' ? Stone[c - '0'] : Timber![c - 'a'];
    }
}
