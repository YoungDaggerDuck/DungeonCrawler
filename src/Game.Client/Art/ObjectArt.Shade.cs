// The shade under a tree (decision 0194; ObjectArt.cs is the hub): one plain round on the ground, in flat steps, and nothing else. It was the tree's own patch of dark leaves, and a flecked shade with holes of sun in it and a checked edge (decisions 0085 and 0103); the owner,
// 29 December 2026: "Some weird shadows with sharp pixels etc. under trees? They should go". The painter lays it into the ground's picture (TerrainPainter.Trees.cs), so that where crowns stand close their shade is one, and no darker where two meet.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>True for a ground of bright sand: whatever stands on it throws a warm shade (ArtLibrary.OnSand).</summary>
    public static bool IsSand(ushort ground) => ground is Tiles.ShoreSand or Tiles.DriftSand or Tiles.SkySilt;

    /// <summary>What a shade is on snow: blue, and light, since the whole sky shines into it.</summary>
    public static readonly Rgba SnowShade = Rgba.Hex("#4a68b4");

    /// <summary>How broad the shade of a tree is under the open sky, from its middle to a side and to its near edge, in art pixels; nothing for what is no tree. (A palm's lies on sand and has the shape of its fronds; the trees of the Blushgrove have the shade that was painted with their place.)</summary>
    public static (int Across, int Down) CrownShade(ushort kind) => kind switch
    {
        Tiles.LeafTree or Tiles.GoldTree or Tiles.SnowyTree or Tiles.MossyTree or Tiles.AppleTree or Tiles.PearTree or Tiles.PlumTree => (26, 12),
        _ when IsPickedTree(kind) => (26, 12),
        Tiles.DeepTree => (30, 14),   // (in a wood they stand so close that its floor is dim, and lighter only where there is room between them)
        Tiles.Birch or Tiles.GoldenBirch => (22, 10),
        Tiles.BlossomTree => (28, 12),
        Tiles.BareTree or Tiles.SnowTree or Tiles.GauntTree => (12, 5),
        Tiles.AmberTree or Tiles.RedTree or Tiles.FlameTree => (26, 12),
        Tiles.SilverTree or Tiles.SilverBirch => (20, 9),
        Tiles.Spruce or Tiles.SnowFir => (17, 8),
        Tiles.YoungSnowFir => (9, 4),
        Tiles.Willow => (20, 9),
        Tiles.Cypress => (9, 4),
        Tiles.Banana => (13, 6),
        Tiles.YoungTree => (16, 7),
        Tiles.YoungSpruce => (10, 5),
        _ => (0, 0),
    };
}
