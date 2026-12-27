// What the border of Mossdeep and the Cinderways gives (milestone 24, decisions 0172 to 0176; Items.cs is the hub): its rock in columns, and what else is its own. They come after what the shore gives; their numbers are in the hub, since tables kept in two files of one class are made in no set order.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheBorders() =>
    [
        new() { Id = BasaltColumn, Name = "basalt-column", Title = "Basalt column", Places = "column-wall", Worth = 2 },
        new() { Id = SpringStone, Name = "spring-stone", Title = "Spring stone", Places = "spring-wall", Worth = 12, Says = "Set in a wall, warm water runs out of it" },
        new() { Id = Emberheart, Name = "emberheart", Title = "Emberheart", Places = "emberheart", Worth = 9, Says = "It has an ember in it, and does not burn" },
        new() { Id = Moonheart, Name = "moonheart", Title = "Moonheart", Places = "moonheart", Worth = 9, Says = "A cold light, as of the moon" },
    ];
}
