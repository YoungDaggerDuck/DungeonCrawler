// What a kind of wall looks like, as data: the tones of its front face, the size and cut of the lumps the
// face is made of, the tones of the thin rim its top shows, and the rubble it leaves on the floor at its foot.
// TerrainLooks.cs is the table; TerrainPainter.Walls.cs paints from it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record WallLook
{
    // The front face, from its cracks to its glints.
    public required Rgba Crack { get; init; }
    public required Rgba Shade { get; init; }
    public required Rgba Mid { get; init; }
    public required Rgba Light { get; init; }
    public required Rgba Glint { get; init; }

    /// <summary>The thin lit rim that a wall's top shows where it meets open ground.</summary>
    public required Rgba RimDark { get; init; }
    public required Rgba RimLight { get; init; }

    /// <summary>The rubble at a wall's foot, painted onto the ground beside it.</summary>
    public required Rgba Rubble { get; init; }

    /// <summary>The size of a lump of the face, in art pixels.</summary>
    public int LumpWidth { get; init; } = 10;
    public int LumpHeight { get; init; } = 9;

    /// <summary>Square-cut lumps (blocks of stone) or round ones (clods of earth).</summary>
    public bool Blocky { get; init; }
}
