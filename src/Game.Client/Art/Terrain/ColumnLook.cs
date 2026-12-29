// What basalt in six-sided columns looks like, as data (decision 0172, the owner's choice of tools/mockups/basalt.py): its own tones, darkest first; the moss on the heads of those the damp has reached; what glows low down between those that are
// near the fire; and for the same columns broken off level with the ground, their heads, the joints between them, and the ash that lies on some. TerrainPainter.Columns.cs paints from it; WallLook.Columns holds it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record ColumnLook
{
    /// <summary>Its heads as they stand; and what its sides are made of, as light finds it (decision 0190).</summary>
    public required Rgba[] Stone { get; init; }
    public required StuffLook Stuff { get; init; }

    public required Rgba[] Moss { get; init; }

    /// <summary>What glows, from an ember's red to nearly white.</summary>
    public required Rgba[] Glow { get; init; }

    /// <summary>The heads of a floor of them, the joints between, and the ash on some.</summary>
    public required Rgba[] Paving { get; init; }
    public required Rgba[] Joint { get; init; }
    public required Rgba[] Ash { get; init; }
}
