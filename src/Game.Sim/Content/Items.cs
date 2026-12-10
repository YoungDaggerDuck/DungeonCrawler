// The table of item kinds (engine guide §8.2, §8.3). An id is a constant here. Content never reaches up: an
// item names the tile it places by string, and a tile names the item it drops by string. A test checks that
// every such name is answered, and that every item has its picture.
//
// A new item is a line here, an icon in the client's art (Game.Client/Art/ItemArt.cs), and whatever the
// system that uses it needs.

namespace Game.Content;

public static class Items
{
    public const ushort None = 0;
    public const ushort WoodPick = 1;
    public const ushort Earth = 2;
    public const ushort Stone = 3;
    public const ushort Torch = 4;
    public const ushort Fence = 5;

    /// <summary>What an empty hand does to what it strikes: enough to pick up a torch, and nothing to a wall worth the name.</summary>
    public const int BareHandHarm = 2;
    public const double BareHandSwing = 0.4;

    public static readonly ItemKind[] All =
    [
        new() { Id = None, Name = "none", Title = "Nothing", Stack = 0 },
        // Earth takes four strikes of it. Stone's threshold is 81, so it does nothing to stone.
        new() { Id = WoodPick, Name = "wood-pick", Title = "Wooden pick", Stack = 1, Harm = 50, Swing = 0.35 },
        new() { Id = Earth, Name = "earth", Title = "Earth", Places = "earth-wall" },
        new() { Id = Stone, Name = "stone", Title = "Stone", Places = "stone-wall" },
        new() { Id = Torch, Name = "torch", Title = "Torch", Places = "torch" },
        new() { Id = Fence, Name = "fence", Title = "Fence", Places = "fence" },
    ];

    static readonly Dictionary<string, ItemKind> byName = All.ToDictionary(k => k.Name);

    public static int Count => All.Length;

    public static ItemKind Of(ushort id) => All[id];

    /// <summary>The kind with this name, or nothing if there is none.</summary>
    public static ItemKind? Named(string name) => byName.GetValueOrDefault(name);

    static Items()
    {
        for (int i = 0; i < All.Length; i++)
            if (All[i].Id != i) throw new InvalidOperationException($"The item '{All[i].Name}' is at line {i} of the table but has id {All[i].Id}.");
    }
}
