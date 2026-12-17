// What still water looks like by how far it lies from its bank (decision 0071; TerrainPainter.Water.cs paints it from
// this): a wet dark line under the bank, pale shallows, its body (the ground look's tones, patches and glints), and
// its deep further out. A ground look that holds one is water.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record WaterLook
{
    /// <summary>The wet line a pixel wide where the water meets its bank, darker than the body.</summary>
    public required Rgba Line { get; init; }

    /// <summary>The shallows, for the two or three pixels out from the line: paler than the body.</summary>
    public required Rgba Shallow { get; init; }

    /// <summary>The water furthest from any bank, more than Deep pixels out: a tone under the body's darkest.</summary>
    public required Rgba Deep { get; init; }

    /// <summary>How many pixels out from the bank the deep begins.</summary>
    public int DeepFrom { get; init; } = 12;
}
