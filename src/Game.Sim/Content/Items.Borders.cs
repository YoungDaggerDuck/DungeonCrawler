// What the border of Mossdeep and the Cinderways gives (milestone 24, decisions 0172 to 0176; Items.cs is the hub): its rock in columns, and what else is its own. They come after what the shore gives; their numbers are in the hub, since tables kept in two files of one class are made in no set order.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheBorders() =>
    [
        new() { Id = BasaltColumn, Name = "basalt-column", Title = "Basalt column", Places = "column-wall", Worth = 2 },
    ];
}
