// The look of still water that lies in rimstone (decision 0182; painted by TerrainPainter.Pans.cs), as the owner approved it on 28 December 2026: its tones, those of the pale stone it has left along its edge and in thin rims just under its surface, and of the cut
// edge of the floor that shows at its far side.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record PanLook
{
    /// <summary>The water from where it is deepest to where light catches it, seven tones; the stone it leaves, seven; the floor's cut edge, four.</summary>
    public required Rgba[] Water { get; init; }
    public required Rgba[] Stone { get; init; }
    public required Rgba[] Cut { get; init; }

    /// <summary>The rims that part a larger pool into pans.</summary>
    public required Rgba Rim { get; init; }

    /// <summary>A pale stain about it.</summary>
    public required Rgba Stain { get; init; }
}
