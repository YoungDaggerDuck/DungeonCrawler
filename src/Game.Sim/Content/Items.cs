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
    public const ushort WoodSword = 6;
    public const ushort WoodBow = 7;
    public const ushort Moss = 8;

    public static readonly ItemKind[] All =
    [
        // An empty hand: enough to take up a torch, nothing to a wall worth the name, and a weak blow.
        new() { Id = None, Name = "none", Title = "Nothing", Stack = 0, Harm = 2, Swing = 0.4, Blow = "fist" },
        // Earth takes four strikes of it. Stone's threshold is 81, so it does nothing to stone.
        new() { Id = WoodPick, Name = "wood-pick", Title = "Wooden pick", Stack = 1, Harm = 50, Swing = 0.35, Blow = "pick" },
        new() { Id = Earth, Name = "earth", Title = "Earth", Plural = "Earth", Places = "earth-wall" },
        new() { Id = Stone, Name = "stone", Title = "Stone", Plural = "Stone", Places = "stone-wall" },
        new() { Id = Torch, Name = "torch", Title = "Torch", Plural = "Torches", Places = "torch" },
        new() { Id = Fence, Name = "fence", Title = "Fence", Places = "fence" },
        new() { Id = WoodSword, Name = "wood-sword", Title = "Wooden sword", Stack = 1, Swing = 0.6, Blow = "sword" },
        new() { Id = WoodBow, Name = "wood-bow", Title = "Wooden bow", Stack = 1, Swing = 0.3, Shoots = "arrow" },
        new() { Id = Moss, Name = "moss", Title = "Moss", Plural = "Moss" },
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
