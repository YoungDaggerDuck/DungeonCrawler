// What lies frozen in the ice walls of Whitefell (milestone 30), a line each: an ice wall's state says which, 0 for none. It is seen through the ice, and lies there on the floor once the block is dug out.

namespace Game.Content;

/// <summary>One thing that may be frozen in a wall of ice: an item, by its name.</summary>
public static class InIce
{
    /// <summary>In the order of the state that names them: the first is 1.</summary>
    public static readonly string[] All = ["iron-sword", "blush-trout", "oak-chest", "old-boot", "lantern", "silver-coin"];

    static readonly ushort[] items = [.. All.Select(n => Items.Named(n)?.Id ?? Items.None)];

    /// <summary>What an ice wall of that state holds, or Items.None.</summary>
    public static ushort Of(byte state) => state > 0 && state <= items.Length ? items[state - 1] : Items.None;
}
