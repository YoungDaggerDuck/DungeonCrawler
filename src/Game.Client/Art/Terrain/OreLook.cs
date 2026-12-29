// What an ore looks like in rock, as data (decision 0187): its tones from shade to light, and what time has put on it. TerrainPainter.Ore.cs lays it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record OreLook
{
    /// <summary>Six tones, dark to light: in the stone's shade, turned from the light, as most of it is, a grain in the light, the edge of a brim, and the white of a glint.</summary>
    public required Rgba[] Tones { get; init; }

    /// <summary>What lies in the corners of the hollows it is in: copper turns green. None for an ore nothing happens to.</summary>
    public Rgba? Green { get; init; }

    /// <summary>What of it lies level with the stone along the edges of a block's top: how it is at its far rim, and two tones of the rest. None: by its tones.</summary>
    public (Rgba Far, Rgba One, Rgba Other)? Top { get; init; }

    /// <summary>
    /// Pictures of it in the front of a block, carved with the piece of rock that is broken out round it (decision 0203, TerrainPainter.Carved.cs), and how many of them, at the end, are of one that is large: coal, iron, lodestone and the gems. None for one whose pieces
    /// lie along the grooves of its rock, wherever those run (TerrainPainter.Ore.cs): copper and tin.
    /// </summary>
    public Drawing[]? Carved
    {
        get => carved;
        init => (carved, CarvedPictures) = (value, [.. (value ?? []).Select(d => d.Colour())]);
    }
    readonly Drawing[]? carved;
    public int Large { get; init; } = 3;

    /// <summary>The same as pixels, made once with the look.</summary>
    public PixelCanvas[] CarvedPictures { get; private init; } = [];
}
