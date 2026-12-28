// The silver meadow (milestone 24, decision 0175; Tiles.cs is the hub): what grew where ash fell on moss long ago, at the border of Mossdeep and the Cinderways (Structures.Silver.cs). The owner, 27 December 2026, of the mock-up (tools/mockups/borderland2.py): "Like where we
// landed for silver and lagoon".
//
// Its grass is the meadows' own, with ash on every blade: a step knocks it off, and for a while it is green there (the client's). Its state says how green it is by itself, nearer the moss. In the middle stands one old tree that kept its fire; under it grow flowers that have shut an
// ember in, and farther off the same flower with a cold light in it, as of the moon. Both are picked by hand, and grow back; set down, they shine wherever that is.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort SilverGrass = 317, EmberTree = 318, EmberTreeSide = 319, Emberheart = 320, Moonheart = 321, CutEmberheart = 322, CutMoonheart = 323, SilverTree = 324, SilverBirch = 325, SilverFern = 326, CutSilverFern = 327, SilverBush = 328, CutSilverBush = 329;

    /// <summary>How many steps of green a ground has that says how green it is (TileKind.Greens): 0 is silver, this is green.</summary>
    public const int MostGreens = 6;

    static TileKind[] SilverKinds() =>
    [
        // Open to a sky of its own, dim and blue (the client's Daylight.OnSilver).
        new() { Id = SilverGrass, Name = "silver-grass", Title = "Silver grass", Layer = TileLayer.Ground, Family = "grass", Rank = 8, Sky = true, Greens = true },
        // The tree stands on three tiles, and is seen from the middle one. No pick brings it down.
        new() { Id = EmberTree, Name = "ember-tree", Title = "Ember tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Light = new LightKind(9.5, new Rgba(255, 138, 66), Flicker: 0.03) },
        new() { Id = EmberTreeSide, Name = "ember-tree-side", Title = "Ember tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Unseen = true },
        new() { Id = Emberheart, Name = "emberheart", Title = "Emberheart", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "emberheart", Leaves = "cut-emberheart", Light = new LightKind(2.6, new Rgba(128, 79, 41)) },
        new() { Id = Moonheart, Name = "moonheart", Title = "Moonheart", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "moonheart", Leaves = "cut-moonheart", Light = new LightKind(3.0, new Rgba(72, 93, 129)) },
        new() { Id = CutEmberheart, Name = "cut-emberheart", Title = "Emberheart leaves", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = CutMoonheart, Name = "cut-moonheart", Title = "Moonheart leaves", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        // The meadows' trees, ferns and bushes with ash on their leaves: each is felled, or cut, as its green one is.
        new() { Id = SilverTree, Name = "silver-tree", Title = "Silver tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 4, DropsUpTo = 6, Leaves = "tree-stump" },
        new() { Id = SilverBirch, Name = "silver-birch", Title = "Silver birch", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 3, DropsUpTo = 5, Leaves = "tree-stump" },
        new() { Id = SilverFern, Name = "silver-fern", Title = "Silver fern", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-silver-fern" },
        new() { Id = CutSilverFern, Name = "cut-silver-fern", Title = "Cut fern", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = SilverBush, Name = "silver-bush", Title = "Silver bush", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 100, Threshold = TreeThreshold, Drops = "wood", Leaves = "cut-silver-bush" },
        new() { Id = CutSilverBush, Name = "cut-silver-bush", Title = "Cut bush", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 60, Threshold = TreeThreshold },
    ];
}
