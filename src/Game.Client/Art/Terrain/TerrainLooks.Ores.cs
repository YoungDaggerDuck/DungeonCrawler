// What the ores look like (decision 0187): copper with the green that time puts on it, and tin. The rock each lies in looks as that rock does (TerrainLooks.cs is the hub).

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static readonly OreLook copper = OreLook.Of(Row("#3a1a1c #6a2f26 #9c4a31 #c86d42 #e99a62 #ffcf9c #fff3da"), Row("#1c3f3b #44806c #2b6153"), cubes: false);
    static readonly OreLook tin = OreLook.Of(Row("#333a52 #586683 #8a9ab6 #bac9dc #dfe9f3 #f7fbff #ffffff"), [], cubes: true);

    /// <summary>What the ore in a wall looks like.</summary>
    public static OreLook Ore(ushort wall) => Tiles.IsTin(wall) ? tin : copper;

    // Rock with ore in it looks as that rock does.
    static IEnumerable<(ushort Kind, ushort Of)> OresOfRock => Enumerable.Range(Tiles.StoneCopper, Tiles.RimstoneTin - Tiles.StoneCopper + 1).Select(k => ((ushort)k, Tiles.RockOf((ushort)k)));
}
