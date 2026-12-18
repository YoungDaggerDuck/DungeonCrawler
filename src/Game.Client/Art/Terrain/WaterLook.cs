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

    /// <summary>
    /// The water sunk into the ground as a hole (decision 0088), by its tiles: drawn with no regard to how far a pixel is
    /// from its bank, but by which of the tiles beside it are bank (TerrainPainter.Sunken.cs). Nothing for water drawn by
    /// its distance from the bank.
    /// </summary>
    public SunkenLook? Sunken { get; init; }
}

/// <summary>
/// What a water sunk into the ground shows of its banks (decision 0088, after the owner's own pond): along its far (north)
/// bank a block a tile wide on each tile, a cap of stone with moss on it over a face of earth, a wavy pale line where it
/// meets the water and the bank's dark reflection under that; a side of stone blocks along its west and east banks; and
/// the near (south) bank's lip over it.
/// </summary>
public sealed record SunkenLook
{
    /// <summary>The stones of the face: their gap, their shade, their body and the light along their tops.</summary>
    public required Rgba[] Stone { get; init; }

    /// <summary>The earth under the stones, dark to light: three tones.</summary>
    public required Rgba[] Earth { get; init; }

    /// <summary>The moss along the top of a block's cap, and its lighter tufts.</summary>
    public required Rgba[] Moss { get; init; }

    /// <summary>The pale line where the face meets the water, and the bank's reflection under it.</summary>
    public required Rgba Foam { get; init; }
    public required Rgba Reflection { get; init; }
}
