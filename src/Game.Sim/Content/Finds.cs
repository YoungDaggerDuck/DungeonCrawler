// What the sea has brought and what lies hidden at it (decision 0168; the owner, 27 December 2026: "Maybe some chests and other cool finds too!", and of the drawings of them: "This is fucking amazing and I love it! … Let's proceed with all"): the table, a line a kind.
//
// The shore is told in squares (Game.Gen's Washed), each with one find on its sand or none, and one in its shallows or none: about one small thing every screen or two of beach, never two side by side; a chest is rare, and a boat, an anchor and a cross rarer. The numbers are
// starting numbers, the owner's to judge by feel.

namespace Game.Content;

public static class Finds
{
    /// <summary>How many squares of a hundred that have room for one have a find on their sand, and how many one in their shallows.</summary>
    public const int OnSand = 62, InShallows = 36;

    public static readonly FindKind[] All =
    [
        // On the sand: along the water what it has left lately, farther up what has lain there for longer, or was put there.
        new() { Name = "driftwood", Tile = "driftlog", Wide = 3, Share = 23, From = 2, To = 9, ComesAgain = true, Hoard = "driftwood", Broad = 58, High = 24 },
        new() { Name = "cask", Tile = "sea-cask", Share = 20, From = 1.5, To = 8, ComesAgain = true, Hoard = "cask", Broad = 20, High = 28 },
        new() { Name = "great-shell", Tile = "great-shell", Share = 9, From = 1.5, To = 5, ComesAgain = true, Broad = 24, High = 18 },
        new() { Name = "net", Tile = "net-floats", Wide = 2, Share = 14, From = 1.5, To = 7, ComesAgain = true, Hoard = "net", Broad = 38, High = 26 },
        new() { Name = "letter", Tile = "letter-bottle", Share = 12, From = 1.2, To = 4, ComesAgain = true, Sought = true, Broad = 26, High = 16 },
        new() { Name = "sea-chest", Tile = "sea-chest", Share = 6, From = 3.5, To = 40, Sought = true, Hoard = "sea-chest", Broad = 26, High = 26 },
        new() { Name = "anchor", Tile = "old-anchor", Share = 5, From = 2, To = 14, Hoard = "anchor", Broad = 34, High = 42 },
        new() { Name = "old-boat", Tile = "old-boat", Wide = 4, Share = 5, From = 2.5, To = 14, Hoard = "old-boat", Broad = 64, High = 32 },
        new() { Name = "cross", Tile = "buried-cross", Share = 6, From = 4.5, To = 40, Sought = true, Broad = 28, High = 30 },
        // In the shallows.
        new() { Name = "coral-clam", Tile = "coral-clam", Lies = FindLies.Shallows, Share = 74, From = 2, To = 9, Broad = 28, High = 34 },
        new() { Name = "violet-clam", Tile = "violet-clam", Lies = FindLies.Shallows, Share = 14, From = 4, To = 14, Broad = 28, High = 34 },
        new() { Name = "sunken-chest", Tile = "sunken-chest", Lies = FindLies.Shallows, Share = 12, From = 3, To = 12, Sought = true, Hoard = "sea-chest", Broad = 26, High = 26 },
    ];

    static readonly Dictionary<string, FindKind> byName = All.ToDictionary(k => k.Name), byTile = All.ToDictionary(k => k.Tile);

    public static FindKind? Named(string name) => byName.GetValueOrDefault(name);

    /// <summary>The find a tile is, by its object; nothing for any other object.</summary>
    public static FindKind? Of(ushort tile) => tile is >= Tiles.SeaChest and <= Tiles.LastFind ? byTile.GetValueOrDefault(Tiles.Of(tile).Name) : null;

    // ---- the clams, which open and shut ----

    /// <summary>How long a clam's round is, shut and open, in seconds, at the least and by its place at the most.</summary>
    const double RoundLeast = 11, RoundMore = 6;

    /// <summary>How long one takes to open, stays open, and takes to shut.</summary>
    public const double Opens = 1.1, StaysOpen = 4.6, Shuts = 0.5;

    /// <summary>How far a clam at a tile stands open at a time, from 0 to 1: it is told by the clock and its place alone, so whoever plays and whoever draws it see the same, and nothing of it is kept.</summary>
    public static double Openness(double clock, int x, int y)
    {
        double round = RoundLeast + RoundMore * Engine.Hash.Hash2(x, y, 0xC1A3), at = clock + round * Engine.Hash.Hash2(x, y, 0xC1A4), t = at - Math.Floor(at / round) * round;
        double u = t < Opens ? t / Opens : t < Opens + StaysOpen ? 1 : t < Opens + StaysOpen + Shuts ? 1 - (t - Opens - StaysOpen) / Shuts : 0;
        return u * u * (3 - 2 * u);
    }

    /// <summary>From how far open a clam's pearl can be reached for.</summary>
    public const double OpenEnough = 0.7;
}
