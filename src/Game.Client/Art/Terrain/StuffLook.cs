// What a rock is made of, as light finds it (decision 0190): its tones with no light in them, which Relief lights; what the stones are that lie in it, if any do; and what is in its grooves. Both sorts of natural rock have one: rock that is one mass and has broken (MassLook.cs), and rock of stones that lie among each
// other, as they always were (TerrainPainter.Faces.cs).

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record StuffLook
{
    /// <summary>Three tones, dark to light, one to a block or a stone.</summary>
    public required Rgba[] Own { get; init; }

    /// <summary>The same of stones of another rock that lie in it and before it (dirt has some). Empty for none.</summary>
    public Rgba[] Other { get; init; } = [];

    /// <summary>Three tones of where it lies flat on a wall's top and has lain so for long, if they are not its own; the tones of its worn edges, dark to light, where those are paler than the rock (the coast's); and those of where it is
    /// palest of all, the tips of what drips (rimstone's). Empty for none.</summary>
    public Rgba[] Top { get; init; } = [];
    public Rgba[] Rim { get; init; } = [];
    public Rgba[] Pale { get; init; } = [];

    /// <summary>A row of tones, dark to light, for what is clear and hard and has no colour between them: ice. One to each RampStep of light. Empty for none.</summary>
    public Rgba[] Ramp { get; init; } = [];
    public float RampStep { get; init; } = 0.26f;

    /// <summary>How light a groove is beside the stuff to either side of it, from red to blue.</summary>
    public required (float R, float G, float B) Groove { get; init; }
}
