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

    /// <summary>
    /// For a water that lies on top of its bank, not sunk under it (decision 0106, the skywell's spring on its sand): a pale
    /// rim in place of the dark wet line, and no bank's rim nor shade along a north bank. Nothing for a water below its bank.
    /// </summary>
    public Rgba? Rim { get; init; }

    /// <summary>
    /// For a water whose shore is drawn round: how far either side of a pixel its tiles are weighed, in tiles. 2.3 rounds a
    /// pool into an oval; 0.9 keeps its tiles and rounds their corners as a block's are (decision 0108). Only the reaches
    /// TerrainPainter knows (RoundReaches).
    /// </summary>
    public double RoundReach { get; init; } = 2.3;

    /// <summary>
    /// For clear water (decision 0108, the skywell's spring): the floor seen through it, things on the floor, its colour
    /// deepening with its depth, the rim, and ripples and glints moving on it (Rendering/Ripples.cs). Its shore is round.
    /// </summary>
    public ClearLook? Clear { get; init; }

    /// <summary>True for a water that wets the ground at its shore, some six pixels of it, and leaves a little chalk there where it has dried (decision 0176): the warm lagoon.</summary>
    public bool Wets { get; init; }

    /// <summary>For one that shines (milestone 30, magma): the light it throws on the ground at its shore, in three flat steps, in place of the wet. Nothing for water.</summary>
    public Rgba? Warms { get; init; }

    /// <summary>For a water that wets its shore and lies a little under it (milestone 30, the marsh): its bank as one sees it north of the water, four pixels high: its foot, two tones of its face, and the light along its brink. Nothing for a shore that goes down flat.</summary>
    public Rgba[]? Bank { get; init; }

    /// <summary>For a water that moves and mirrors what stands by it (decision 0128): how it shows. Rendering/Water/OpenWater.cs draws it.</summary>
    public LivingLook? Living { get; init; }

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
/// What a water sunk into the ground shows (decisions 0088 and 0089, TerrainPainter.Sunken.cs, after the owner's choice of
/// the mock-ups): its far bank a face of cobbles above a pale line, the cobbles going on down under the water; its sides'
/// cobbles going down likewise; its body shallow to deep, its floor seen faintly; and round it the owner's lip of grass
/// (decision 0098): leafy tufts hanging over the far bank and the sides, a middle way at the near bank.
/// </summary>
public sealed record SunkenLook
{
    /// <summary>The cobbles, dark to light: the joint between two, the shade below one, two tones of its body, and the light along its top.</summary>
    public required Rgba[] Cobble { get; init; }

    /// <summary>The water at its bank and at its deepest.</summary>
    public required Rgba Shallow { get; init; }
    public required Rgba Deep { get; init; }

    /// <summary>The line where the far bank's face meets the water: its pale and its blue.</summary>
    public required Rgba[] Line { get; init; }

    /// <summary>The pale line at the brink of a side.</summary>
    public required Rgba SideLight { get; init; }

    /// <summary>A ripple's light and a glint's.</summary>
    public required Rgba Ripple { get; init; }
    public required Rgba Glint { get; init; }

    /// <summary>The ground seen on the floor through the water: our own earth.</summary>
    public required ushort Floor { get; init; }

    /// <summary>A pebble on the floor, dark to light.</summary>
    public required Rgba[] Pebble { get; init; }

    /// <summary>The grass's lip over the water (decision 0098): its tufts, lightening to their tips (four tones).</summary>
    public required Rgba[] Lip { get; init; }

    /// <summary>A tuft's underside in its own shade, then the darker under it on the far bank's face (two tones).</summary>
    public required Rgba[] Under { get; init; }

    /// <summary>A dark speck in the grass behind a gap between two tufts.</summary>
    public required Rgba Speck { get; init; }
}
