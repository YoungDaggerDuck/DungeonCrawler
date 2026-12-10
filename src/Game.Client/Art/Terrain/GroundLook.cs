// What a kind of ground looks like, as data: its tones, how speckled and patchy it is, and the small drawn
// details scattered over it. TerrainLooks.cs is the table; TerrainPainter.Ground.cs paints from it.
//
// A ground is not painted tile by tile. Every pixel takes its tone from its place in the world, so texture
// runs across tile borders with no seam and no repeat (docs/decisions/0013-terrain-from-the-world.md).

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record GroundLook
{
    /// <summary>The ground's main tone, and the tone of the single lighter pixels strewn over it.</summary>
    public required Rgba Base { get; init; }
    public required Rgba Speck { get; init; }

    /// <summary>The tone of the darker patches that drift across it, and of the specks within those.</summary>
    public required Rgba Patch { get; init; }
    public required Rgba PatchSpeck { get; init; }

    /// <summary>The tone of its rim where it lies over a lower-ranking ground.</summary>
    public required Rgba Edge { get; init; }

    /// <summary>Pixels in a thousand that are specks.</summary>
    public int Specks { get; init; } = 70;

    /// <summary>How much of the ground is patch, from 0 (none) to 255 (all), and how large patches are (2^shift pixels).</summary>
    public int Patches { get; init; } = 96;
    public int PatchShift { get; init; } = 4;

    /// <summary>Small drawn details, and how many tiles in a thousand carry one.</summary>
    public Decal[] Decals { get; init; } = [];
    public int DecalTiles { get; init; } = 140;
}

/// <summary>A small drawn detail on the ground: rows of letters in the tones of the ground it lies on.</summary>
public sealed record Decal(string Name, string[] Rows, Pal Palette)
{
    public int Width { get; } = Rows.Max(r => r.Length);
    public int Height => Rows.Length;

    /// <summary>Its pixels, row by row, packed as a canvas holds them. 0 is empty.</summary>
    public uint[] Pixels { get; } = Pack(Rows, Palette);

    static uint[] Pack(string[] rows, Pal palette)
    {
        int width = rows.Max(r => r.Length);
        var pixels = new uint[width * rows.Length];
        for (int j = 0; j < rows.Length; j++)
            for (int i = 0; i < rows[j].Length; i++)
                if (rows[j][i] is not ('.' or ' ')) pixels[j * width + i] = palette[rows[j][i]].Packed;
        return pixels;
    }
}
