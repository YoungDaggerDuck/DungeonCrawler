// What a home is furnished with, in the bag (decisions 0207 and 0209; Items.cs is the hub, and has the first number of each): the chests (HomeChests.cs) and the beds (Beds.cs), one to a kind.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheHome() =>
    [
        .. HomeChests.All.Select((c, k) => new ItemKind { Id = (ushort)(OakChest + k), Name = c.Name + "-chest", Title = c.Title, Places = c.Name + "-chest", Stack = 20, Worth = 30 + 8 * (c.Room - 30), Says = c.Room == 30 ? "Choose a logo for its lid" : $"Holds {c.Room} things. Choose a logo for its lid" }),
        .. Beds.All.Select((b, k) => new ItemKind { Id = (ushort)(MossBed + k), Name = b.Name, Title = b.Title, Places = b.Name, Stack = 20, Worth = 30, Says = "Sleep in it, and you wake there" }),
    ];
}
