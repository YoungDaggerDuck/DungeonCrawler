// What the ores look like (decision 0187): copper with the green that time puts on it, and tin. The rock each lies in looks as that rock does (TerrainLooks.cs is the hub).

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static readonly OreLook copper = new() { Tones = Row("#4f1c16 #83321e #b4532c #d4713b #ec985e #ffe3c0"), Green = Rgba.Hex("#4c9079") };
    static readonly OreLook tin = new() { Tones = Row("#33344f #565a80 #858bb0 #aeb6d3 #d2d9ec #ffffff") };

    /// <summary>What the ore in a wall looks like.</summary>
    public static OreLook Ore(ushort wall) => Tiles.IsTin(wall) ? tin : copper;

    // Rock with ore in it looks as that rock does.
    static IEnumerable<(ushort Kind, ushort Of)> OresOfRock => Enumerable.Range(Tiles.StoneCopper, Tiles.RimstoneTin - Tiles.StoneCopper + 1).Select(k => ((ushort)k, Tiles.RockOf((ushort)k)));
}
