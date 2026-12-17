// The names a region file was written with (RegionFile.cs), and what each stands for today (engine guide
// §8.3: write a table of names into each save, so that ids can change between versions and names never do).
// A record's tile ids and layers are the writer's; these turn them into today's. A name that is not known
// any more becomes nothing, and is noted once.

using Game.Content;

namespace Game.Saves;

public sealed class RegionNames
{
    // Today's names, worked out once. They come before Today, which is made from them.
    static readonly string[] todayLayers = Enum.GetNames<TileLayer>().Select(n => n.ToLowerInvariant()).ToArray();
    static readonly string[] todayTiles = Tiles.All.Select(t => t.Name).ToArray();

    /// <summary>The layers' names, in the order a record holds them.</summary>
    public IReadOnlyList<string> LayerNames { get; }

    /// <summary>The tiles' names, by the id a record uses for each.</summary>
    public IReadOnlyList<string> TileNames { get; }

    /// <summary>For each layer of a record, the layer it is today, or −1 if there is no such layer any more.</summary>
    public int[] LayerOf { get; }

    /// <summary>For each tile id of a record, the id it is today: Tiles.None if there is no such tile any more.</summary>
    public ushort[] TileOf { get; }

    /// <summary>The names that are not known today, as sentences.</summary>
    public IReadOnlyList<string> Unknown { get; }

    /// <summary>True if the file was written with today's names in today's order: its records need no change.</summary>
    public bool AsToday { get; }

    // The other way: for each of today's tiles, its id in the file (ushort.MaxValue if the file has no name for it),
    // and for each of today's layers its place in the file (−1 if none). Only writing under these names reads them.
    readonly ushort[] idOf;
    readonly int[] fileLayerOf;

    public RegionNames(IReadOnlyList<string> layers, IReadOnlyList<string> tiles)
    {
        (LayerNames, TileNames) = (layers, tiles);
        var unknown = new List<string>();
        LayerOf = new int[layers.Count];
        for (int i = 0; i < layers.Count; i++)
        {
            LayerOf[i] = Array.IndexOf(todayLayers, layers[i]);
            if (LayerOf[i] < 0) unknown.Add($"the layer '{layers[i]}' is not known any more, and what was in it was left out");
        }
        TileOf = new ushort[tiles.Count];
        for (int i = 0; i < tiles.Count; i++)
        {
            if (Tiles.Named(tiles[i]) is { } kind) TileOf[i] = kind.Id;
            else
            {
                TileOf[i] = Tiles.None;
                unknown.Add($"the tile '{tiles[i]}' is not known any more, and became nothing");
            }
        }
        Unknown = unknown;
        AsToday = todayLayers.SequenceEqual(layers) && todayTiles.SequenceEqual(tiles);

        idOf = new ushort[todayTiles.Length];
        Array.Fill(idOf, ushort.MaxValue);
        for (int i = tiles.Count - 1; i >= 0; i--)
            if (Tiles.Named(tiles[i]) is { } kind) idOf[kind.Id] = (ushort)i;
        fileLayerOf = new int[todayLayers.Length];
        Array.Fill(fileLayerOf, -1);
        for (int i = layers.Count - 1; i >= 0; i--)
            if (LayerOf[i] >= 0) fileLayerOf[LayerOf[i]] = i;
    }

    /// <summary>A tile of today's by the id these names give it, for writing under them; it throws if they have no name for it.</summary>
    public ushort IdOf(ushort today) =>
        today < idOf.Length && idOf[today] != ushort.MaxValue ? idOf[today]
            : throw new ArgumentException($"The tile '{Tiles.Of(today).Name}' has no name in this table, and cannot be written under it.");

    /// <summary>One of today's layers by its place among these names, for writing under them; it throws if they have no name for it.</summary>
    public int FileLayerOf(int todayLayer) =>
        todayLayer >= 0 && todayLayer < fileLayerOf.Length && fileLayerOf[todayLayer] >= 0 ? fileLayerOf[todayLayer]
            : throw new ArgumentException($"The layer {todayLayer} has no name in this table, and cannot be written under it.");

    /// <summary>The names as they are today: every layer, and every kind of tile by its id.</summary>
    public static RegionNames Today { get; } = new(todayLayers, todayTiles);
}
