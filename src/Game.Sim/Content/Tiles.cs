// The table of tile kinds, and flat arrays made from it once for the inner loops (engine guide §8.3).
// An id is a constant here. Tiles are not entities and have no logic.
//
// A new kind of tile is a line here, a picture in the client's art (Game.Client/Art), and whatever its system
// needs. A test checks that every kind has its picture.

using Engine.Graphics;

namespace Game.Content;

public static class Tiles
{
    public const ushort None = 0;

    // Ground
    public const ushort EarthGround = 1;
    public const ushort StoneGround = 2;

    // Walls
    public const ushort EarthWall = 3;
    public const ushort StoneWall = 4;

    // Objects
    public const ushort Torch = 5;
    public const ushort Fence = 6;

    public static readonly TileKind[] All =
    [
        new() { Id = None, Name = "none", Title = "Nothing", Layer = TileLayer.Ground },
        new() { Id = EarthGround, Name = "earth-ground", Title = "Earth", Layer = TileLayer.Ground, Family = "earth", Rank = 1 },
        new() { Id = StoneGround, Name = "stone-ground", Title = "Stone", Layer = TileLayer.Ground, Family = "stone", Rank = 2 },
        new() { Id = EarthWall, Name = "earth-wall", Title = "Earth wall", Layer = TileLayer.Wall, Family = "earth", Blocks = true, Health = 150, Threshold = 1, Drops = "earth" },
        new() { Id = StoneWall, Name = "stone-wall", Title = "Stone wall", Layer = TileLayer.Wall, Family = "stone", Blocks = true, Health = 445, Threshold = 81, Drops = "stone" },
        new() { Id = Torch, Name = "torch", Title = "Torch", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "torch", Light = new LightKind(7.5, new Rgba(255, 214, 160), Flicker: 0.06) },
        new() { Id = Fence, Name = "fence", Title = "Fence", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 40, Drops = "fence" },
    ];

    static readonly Dictionary<string, TileKind> byName = All.ToDictionary(k => k.Name);

    public static int Count => All.Length;

    public static TileKind Of(ushort id) => All[id];

    /// <summary>The kind with this name, or nothing if there is none.</summary>
    public static TileKind? Named(string name) => byName.GetValueOrDefault(name);

    static Tiles()
    {
        for (int i = 0; i < All.Length; i++)
            if (All[i].Id != i) throw new InvalidOperationException($"The tile '{All[i].Name}' is at line {i} of the table but has id {All[i].Id}.");
    }
}
