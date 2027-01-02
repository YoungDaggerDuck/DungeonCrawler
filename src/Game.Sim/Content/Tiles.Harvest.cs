// What is left in the far lands of what was picked there (decision 0282; Tiles.cs is the hub, Harvests.cs their lines): a stubble one walks over, cleared for good by another stroke; a bush without its berries; a tree without its fruit, which stands on and can be felled.

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>The first of these, in the order of their lines.</summary>
    public const ushort FirstHarvest = StarStone + 1;

    /// <summary>True for what is left of something that was picked in a far land.</summary>
    public static bool IsHarvested(ushort kind) => kind >= FirstHarvest && kind < FirstHarvest + Harvests.All.Length;

    static TileKind[] HarvestKinds() => [.. Harvests.All.ToArray().Select(static (h, k) =>
    {
        bool tree = h.Plant.EndsWith("-tree", StringComparison.Ordinal);
        return new TileKind
        {
            Id = (ushort)(FirstHarvest + k), Name = h.Tile, Title = h.Title, Layer = TileLayer.Object, Family = tree ? "bough" : "leaf", Flat = !h.Bare, Blocks = h.Stands,
            Health = !h.Stands ? 1 : tree ? TreeHealth : TreeHealth / 2, Threshold = h.Stands ? TreeThreshold : 0, Drops = tree ? "wood" : "", DropCount = tree ? 5 : 1, DropsUpTo = tree ? 7 : 0,
        };
    })];
}
