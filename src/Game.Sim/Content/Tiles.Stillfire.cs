// Basalt that cooled slowly, in six-sided columns (milestone 24, decision 0172; Tiles.cs is the hub): what the border of Mossdeep and the Cinderways has of its own (Borders.cs), where the fire once ran up under the moss
// and stood still. The owner, 27 December 2026, of the mock-up (tools/mockups/basalt.py, borderland.py): "that is 100% a go!"
//
// It is one thing in four forms: the rock there, four columns to a tile; the ground, the same columns broken off level; and what stands about, a stub on one tile, a stand on two, and one great stand on eight. All of them lie on one
// lattice, so that rock, once it is dug out, leaves the floor it stood on.
//
// How green its heads are, how much ash lies on them and how much still glows between them is a tile's state (Basalt): nearer the moss it is green, nearer the ash dusted and hot. What a player sets down is bare and cold.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort ColumnWall = 300, ColumnGround = 301, ColumnStub = 302, EmberStub = 303, ColumnStand = 304, EmberStand = 305, GreatColumns = 306, GreatEmbers = 307;

    /// <summary>Ferns that have turned: gold, and the brown of rust.</summary>
    public const ushort GoldFern = 308, CutGoldFern = 309;

    /// <summary>True for a thing of basalt columns that stands about: a stub, a stand, a great one, cold or hot. Its state says how green it is (OwnOf: 0 bare, 1 in part, more all over).</summary>
    public static bool OfColumns(ushort obj) => obj is >= ColumnStub and <= GreatEmbers;

    static TileKind[] StillfireKinds() =>
    [
        // As hard as the seams of stone are.
        new() { Id = ColumnWall, Name = "column-wall", Title = "Basalt columns", Layer = TileLayer.Wall, Family = "stone", Under = "column-ground", Blocks = true, Health = 445, Threshold = 81, Drops = "basalt-column" },
        new() { Id = ColumnGround, Name = "column-ground", Title = "Basalt", Layer = TileLayer.Ground, Family = "stone", Rank = 4 },
        // A few broken off low: a shot flies over them.
        new() { Id = ColumnStub, Name = "column-stub", Title = "Basalt stubs", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 300, Threshold = 60, Drops = "basalt-column" },
        new() { Id = EmberStub, Name = "ember-stub", Title = "Basalt stubs", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 300, Threshold = 60, Drops = "basalt-column", Light = Between },
        // A stand of them, over two tiles; and a great one, over four by two.
        new() { Id = ColumnStand, Name = "column-stand", Title = "Basalt stand", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 2, Health = 600, Threshold = 60, Drops = "basalt-column", DropCount = 2, DropsUpTo = 4 },
        new() { Id = EmberStand, Name = "ember-stand", Title = "Basalt stand", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 2, Health = 600, Threshold = 60, Drops = "basalt-column", DropCount = 2, DropsUpTo = 4, Light = Between },
        new() { Id = GreatColumns, Name = "great-columns", Title = "Great basalt stand", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 4, Deep = 2, Health = 1800, Threshold = 60, Drops = "basalt-column", DropCount = 10, DropsUpTo = 14 },
        new() { Id = GreatEmbers, Name = "great-embers", Title = "Great basalt stand", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 4, Deep = 2, Health = 1800, Threshold = 60, Drops = "basalt-column", DropCount = 10, DropsUpTo = 14, Light = Between },
        new() { Id = GoldFern, Name = "gold-fern", Title = "Gold fern", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-gold-fern" },
        new() { Id = CutGoldFern, Name = "cut-gold-fern", Title = "Cut fern", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
    ];

    // What glows low down between columns, a tile of them: an ember's red, and not far.
    static LightKind Between => new(3.4, new Rgba(166, 74, 28), Flicker: 0.05);
}
