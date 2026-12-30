// What the sites are made of that nothing else is (milestone 29, decision 0213; Structures.Sites.cs lays them, Game.Sim's Sites says what comes of them; Tiles.cs is the hub): flowers that spit fire, hives, warm water in the rock, the black water of a lake nobody sees, and the shell of
// a geode. Whatever is used with E, or with a click on itself, says from how far off (TileKind.Handy).

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>A flower of hot ground that spits when it is brushed; and shut, once it has.</summary>
    public const ushort FirePoppy = Bedroll + 1, FirePoppyShut = Bedroll + 2;

    /// <summary>A hive of straw with honey in it, and one that has none.</summary>
    public const ushort Hive = Bedroll + 3, HiveEmpty = Bedroll + 4;

    /// <summary>Warm water in the rock, to the shins: one wades in, and it heals (Game.Sim's Sites.Spring.cs); and water that no light has ever been on.</summary>
    public const ushort HotSpring = Bedroll + 5, BlindWater = Bedroll + 6;

    /// <summary>The shell of a geode, in the four colours of crystal (Hues.cs): a rock that a stone pick goes into.</summary>
    public const ushort GeodeWallFirst = Bedroll + 7;

    /// <summary>The lagoon's black sand where it lies in the rock and not under a sky: round a hot spring.</summary>
    public const ushort HotSand = GeodeWallFirst + 4;

    /// <summary>The last of the sites' tiles.</summary>
    public const ushort LastSite = HotSand;

    /// <summary>True for water that is warm: steam rises off it, and beasts lie in it.</summary>
    public static bool IsWarm(ushort ground) => ground is LagoonWater or HotSpring or ScaldWater;

    static TileKind[] SiteKinds() =>
    [
        new() { Id = FirePoppy, Name = "fire-poppy", Title = "Fire poppy", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "ember", Leaves = "fire-poppy-shut", Light = new LightKind(2.6, new Rgba(255, 150, 70), Flicker: 0.05) },
        new() { Id = FirePoppyShut, Name = "fire-poppy-shut", Title = "Fire poppy", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Hive, Name = "hive", Title = "Beehive", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 40, Drops = "honey", Handy = 28 },
        new() { Id = HiveEmpty, Name = "hive-empty", Title = "Beehive", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 40, Drops = "wood" },
        new() { Id = HotSpring, Name = "hot-spring", Title = "Hot spring", Layer = TileLayer.Ground, Family = "warm", Wade = true },
        new() { Id = BlindWater, Name = "blind-water", Title = "Black water", Layer = TileLayer.Ground, Family = "water", Edge = true },
        .. Hues.Names.Select((hue, k) => new TileKind { Id = (ushort)(GeodeWallFirst + k), Name = "geode-wall-" + hue, Title = "Geode", Layer = TileLayer.Wall, Family = "stone", Under = "deeprock-ground", Blocks = true, Health = 260, Threshold = StoneThreshold, Drops = "stone", Also = hue + "-crystal", AlsoOneIn = 2, Light = new LightKind(3.2, Hues.Lights[k]) }),
        new() { Id = HotSand, Name = "hot-sand", Title = "Black sand", Layer = TileLayer.Ground, Family = "earth", Rank = 6 },
    ];

    /// <summary>By tile id: from how far off it is used with E, in art pixels; 0 for what is not.</summary>
    public static readonly double[] Handy = [.. All.Select(k => k.Handy)];
}
