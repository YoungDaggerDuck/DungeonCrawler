// The growth table (decision 0065): what changes with time, a line each (GrowthRule.cs). Its lines come with the tiles
// they time: what a place gives back (decision 0066) and the plant (decision 0067). The numbers are starting numbers,
// the owner's to judge by feel.

namespace Game.Content;

public static class Growths
{
    public static readonly GrowthRule[] All =
    [
        // What a place gives back (decision 0066): roots cut grow back from their stump, and stones are found again
        // where stones were taken.
        new() { Tile = "root-stump", Becomes = "roots", After = 6 * 60, Within = 12 * 60 },
        new() { Tile = "stone-chips", Becomes = "loose-stones", After = 4 * 60, Within = 8 * 60 },
    ];
}
