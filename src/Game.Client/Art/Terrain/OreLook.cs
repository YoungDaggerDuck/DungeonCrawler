// What an ore looks like in rock, as data (decision 0187): its tones from shade to light, and what time has put on it. TerrainPainter.Ore.cs lays it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record OreLook
{
    /// <summary>Six tones, dark to light: in the stone's shade, turned from the light, as most of it is, a grain in the light, the edge of a brim, and the white of a glint.</summary>
    public required Rgba[] Tones { get; init; }

    /// <summary>What lies in the corners of the hollows it is in: copper turns green. None for an ore nothing happens to.</summary>
    public Rgba? Green { get; init; }
}
