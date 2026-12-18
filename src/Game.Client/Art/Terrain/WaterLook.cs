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

    /// <summary>
    /// Under a north bank, a cut of earth in place of the bank's rim and shade (decision 0081): its foot, the darkest,
    /// then its two tones, laid in cells of two pixels; and the two tones of a stone, which one cell in five is. Nothing
    /// for a water whose bank has only its rim.
    /// </summary>
    public Rgba[]? Cut { get; init; }
    public Rgba[]? Stones { get; init; }

    /// <summary>A short stroke of light on the line at the bank, on one stretch in five; nothing for a plain line.</summary>
    public Rgba? LineGlint { get; init; }

    /// <summary>
    /// True for a water whose shore is drawn round (decision 0081): not along its tiles' edges with the bank bulging
    /// over, but where the water's tiles, weighed round each pixel, come to half. So a corner of the pool is an arc
    /// some two thirds of a tile in radius, and a step of one tile in its outline a slope. It reads one tile out.
    /// </summary>
    public bool Round { get; init; }
}
