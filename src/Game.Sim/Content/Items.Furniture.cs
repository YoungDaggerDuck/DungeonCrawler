// What a home is furnished with, in the bag (decision 0207; Items.cs is the hub, and has their numbers): the chests, one to a kind (HomeChests.cs).

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheHome() =>
    [
        .. HomeChests.All.Select((c, k) => new ItemKind { Id = (ushort)(OakChest + k), Name = c.Name + "-chest", Title = c.Title, Places = c.Name + "-chest", Stack = 20, Worth = 30 + 8 * (c.Room - 30), Says = c.Room == 30 ? "Choose a logo for its lid" : $"Holds {c.Room} things. Choose a logo for its lid" }),
    ];
}
