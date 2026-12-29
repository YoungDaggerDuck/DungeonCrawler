// What the ores look like (decisions 0187 and 0203): copper with the green that time puts on it, tin, coal, iron, lodestone and the gems. The rock each lies in looks as that rock does (TerrainLooks.cs is the hub).

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static readonly OreLook copper = new() { Tones = Row("#4f1c16 #83321e #b4532c #d4713b #ec985e #ffe3c0"), Green = Rgba.Hex("#4c9079") };
    static readonly OreLook tin = new() { Tones = Row("#33344f #565a80 #858bb0 #aeb6d3 #d2d9ec #ffffff") };

    // Those that are carved: their glint is the last of their tones, and what of them lies in a top is of the tones of their lumps (tools/mockups/orerocks.py).
    static readonly OreLook coal = new() { Tones = Row("#14161f #1c1f2b #252937 #333950 #4a5272 #7681a6"), Top = (Rgba.Hex("#14161f"), Rgba.Hex("#1f222f"), Rgba.Hex("#373c50")), Carved = OrePictures.Coal };
    static readonly OreLook iron = new() { Tones = Row("#2c1c27 #41272c #5b3431 #78453a #a0aac3 #ccd4e6"), Top = (Rgba.Hex("#5b3431"), Rgba.Hex("#7f89a6"), Rgba.Hex("#78453a")), Carved = OrePictures.Iron };
    static readonly OreLook lodestone = new() { Tones = Row("#11131c #171a25 #232838 #3a4260 #6272a0 #9db0dc"), Top = (Rgba.Hex("#101219"), Rgba.Hex("#171922"), Rgba.Hex("#5a6385")), Carved = OrePictures.Lode };

    // The gems, in the tones they are carved in.
    static readonly OreLook[] gems = [.. GemPictures.Tones.Select(row => Row(row)).Select((t, gem) => new OreLook { Tones = t[1..7], Top = (t[1], t[3], t[5]), Carved = GemPictures.All[gem], Large = 2 })];

    /// <summary>What the ore in a wall looks like.</summary>
    public static OreLook Ore(ushort wall) => Tiles.OreOf(wall) switch { OreOf.Tin => tin, OreOf.Coal => coal, OreOf.Iron => iron, OreOf.Lodestone => lodestone, OreOf.Gem => gems[Tiles.GemOf(wall)], _ => copper };

    // Rock with ore in it looks as that rock does.
    static IEnumerable<(ushort Kind, ushort Of)> OresOfRock => Enumerable.Range(Tiles.StoneCopper, Tiles.LumpFirst - Tiles.StoneCopper).Select(k => ((ushort)k, Tiles.RockOf((ushort)k)));
}
