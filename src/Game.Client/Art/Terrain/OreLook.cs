// What an ore looks like in rock, as data (decision 0187): its tones from shade to light, once as they are on a wall's front and once on its top, where the light is, and what time has put on it. TerrainPainter.Ore.cs lays it.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record OreLook
{
    /// <summary>Seven tones, dark to light: on a front, and on a top.</summary>
    public required Rgba[] Front { get; init; }
    public required Rgba[] Top { get; init; }

    /// <summary>What lies in the hollows round it on a front, and runs down from it: the dark in the hollow, then the tear, from where it begins to where it ends. Empty for an ore nothing happens to.</summary>
    public Rgba[] Green { get; init; } = [];

    /// <summary>True for an ore that breaks in cubes, as tin does; copper lies in round nuggets, long the way the joint runs that they are in.</summary>
    public bool Cubes { get; init; }

    /// <summary>An ore from one row of tones: a front is a step darker than a top, as all rock is (decision 0188).</summary>
    public static OreLook Of(Rgba[] tones, Rgba[] green, bool cubes)
    {
        static Rgba Lit(Rgba c, double k) => new((byte)Math.Min(255, Math.Round(c.R * k)), (byte)Math.Min(255, Math.Round(c.G * k)), (byte)Math.Min(255, Math.Round(c.B * k)));
        return new OreLook { Front = [.. tones.Select(c => Lit(c, 0.906))], Top = [.. tones.Select(c => Lit(c, 1.098))], Green = green, Cubes = cubes };
    }
}
