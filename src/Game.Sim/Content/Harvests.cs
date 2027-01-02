// What grows in the far lands and is picked there (decision 0282): each leaves something of its own, and grows again from that (Growths.cs takes its lines from here, Tiles.Harvest.cs its tiles; what is seen of them is ObjectArt.Harvest.cs). What each gives is on its own line (Tiles.Far.cs).
//
// New ones only at the end: the numbers of their tiles go by this order.

namespace Game.Content;

public static class Harvests
{
    const double Min = 60;

    static readonly Harvest[] all =
    [
        // Whitefell.
        new("frostberry", "picked", "Holly", 6 * Min, 10 * Min), new("crocus", "cut", "Crocus leaves", 5 * Min, 9 * Min), new("blue-crocus", "cut", "Crocus leaves", 5 * Min, 9 * Min), new("rime-grass", "cut", "Cut grass", 3 * Min, 6 * Min),
        // Reedmere.
        new("cattails", "cut", "Cut cattails", 3 * Min, 6 * Min), new("marsh-tuft", "cut", "Cut grass", 3 * Min, 6 * Min), new("marsh-dock", "cut", "Cut dock", 3 * Min, 6 * Min), new("loosestrife", "cut", "Cut loosestrife", 5 * Min, 9 * Min),
        new("blue-flag", "cut", "Cut iris", 5 * Min, 9 * Min), new("marsh-marigold", "cut", "Cut marigold", 5 * Min, 9 * Min), new("cotton-grass", "cut", "Cut cotton grass", 5 * Min, 9 * Min),
        // The Underglow.
        new("blue-small-caps", "cut", "Stubs of caps", 6 * Min, 10 * Min), new("violet-small-caps", "cut", "Stubs of caps", 6 * Min, 10 * Min), new("teal-small-caps", "cut", "Stubs of caps", 6 * Min, 10 * Min), new("rose-small-caps", "cut", "Stubs of caps", 6 * Min, 10 * Min),
        new("puffball", "cut", "Burst puffballs", 6 * Min, 10 * Min), new("lantern-stalk", "cut", "Cut stalk", 8 * Min, 14 * Min), new("lantern-stalk-violet", "cut", "Cut stalk", 8 * Min, 14 * Min), new("pale-fern", "cut", "Cut fern", 3 * Min, 6 * Min),
        // The palm isle.
        new("banana", "picked", "Banana plant", 8 * Min, 14 * Min) { Stands = true }, new("shield-leaf", "cut", "Cut shield leaf", 3 * Min, 6 * Min), new("pineapple", "cut", "Pineapple leaves", 8 * Min, 14 * Min),
        new("hibiscus", "cut", "Cut hibiscus", 5 * Min, 9 * Min), new("gold-hibiscus", "cut", "Cut hibiscus", 5 * Min, 9 * Min),
        // The quiet isles.
        new("apple-tree", "picked", "Apple tree", 8 * Min, 14 * Min) { Stands = true }, new("pear-tree", "picked", "Pear tree", 8 * Min, 14 * Min) { Stands = true }, new("plum-tree", "picked", "Plum tree", 8 * Min, 14 * Min) { Stands = true },
    ];

    public static ReadOnlySpan<Harvest> All => all;
}
