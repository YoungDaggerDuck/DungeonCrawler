// What grows and gives way to the wind and to whoever walks through it (decision 0192; ObjectArt.cs is the hub), a line for each sort. What is of stone, or belongs to a picture over several tiles, stands still.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    // How far its top goes in a fresh wind, how much it gives, how much of it is still from the foot, and from where on it goes as one.
    static (float Wind, float Give, float Rooted, float Whole)? PlySort(ushort kind) => kind switch
    {
        // Grasses, tall and thin: all of them bends.
        Tiles.TallGrass or Tiles.SeedGrass or Tiles.Pampas or Tiles.Foxtails or Tiles.Sedge or Tiles.Reeds or Tiles.DryGrass => (2.4f, 1.00f, 0.08f, 1.0f),
        // Ferns, broad and springy.
        Tiles.Fern or Tiles.GoldFern or Tiles.SilverFern or Tiles.Fanleaf or Tiles.LongLeaf or Tiles.Curlfern => (1.8f, 0.95f, 0.10f, 1.0f),
        // Flowers: the head goes as one, and the stalk bends.
        _ when Array.IndexOf(Tiles.FlowerKinds, kind) >= 0 => (2.0f, 0.95f, 0.05f, 0.62f),
        Tiles.PaleLily or Tiles.Emberheart or Tiles.Moonheart => (1.8f, 0.80f, 0.10f, 0.7f),
        // Fire poppies: their heads turn after whoever comes near (WorldRenderer.Bending.cs, decision 0233).
        Tiles.FirePoppy => (0, 0.90f, 0.06f, 0.55f),
        // Bushes, which stop feet: they shiver when somebody brushes past.
        Tiles.Bush or Tiles.SilverBush or Tiles.GroveBush or Tiles.TavernBush => (1.3f, 0.70f, 0.22f, 1.0f),
        // What is low, or thick: little.
        Tiles.Mushrooms or Tiles.AmberCaps or Tiles.Glowcap or Tiles.MossClump or Tiles.LeafClump => (0, 0.55f, 0.15f, 1.0f),
        Tiles.Dewleaf or Tiles.Cupleaf or Tiles.CoralCup => (0, 0.50f, 0.10f, 1.0f),
        Tiles.Agave or Tiles.DwarfPalm => (1.0f, 0.55f, 0.15f, 1.0f),
        // Trees: the trunk stands, the crown leans; a pick shakes it.
        Tiles.Greatfern => (2.3f, 0.55f, 0.18f, 1.0f),
        Tiles.LeafTree or Tiles.Birch or Tiles.GoldenBirch or Tiles.BlossomTree or Tiles.DeepTree or Tiles.GoldTree or Tiles.AmberTree or Tiles.SilverTree or Tiles.SilverBirch or Tiles.MossyTree or Tiles.AppleTree or Tiles.PearTree or Tiles.PlumTree => (2.0f, 0.60f, 0.30f, 1.0f),
        _ when IsPickedTree(kind) => (2.0f, 0.60f, 0.30f, 1.0f),
        // (What is left of something gives as it did, where it still stands: a bush without berries, a banana plant.)
        _ when Tiles.IsHarvested(kind) => Tiles.Of(kind).Flat ? null : PlySort(PlantOf(kind)),
        // (In Whitefell it blows: the owner, 1 January 2027, of trees that hardly stirred: "a bit like walking on a picture".)
        Tiles.SnowFir or Tiles.YoungSnowFir => (2.3f, 0.50f, 0.20f, 1.0f),
        Tiles.SnowyTree => (2.1f, 0.45f, 0.25f, 1.0f),
        Tiles.RimeGrass => (2.4f, 0.90f, 0.08f, 1.0f),
        Tiles.Crocus or Tiles.BlueCrocus => (2.0f, 0.90f, 0.06f, 0.6f),
        Tiles.Frostberry => (0.8f, 0.60f, 0.15f, 1.0f),
        // (In the Underglow no wind blows; they sway slowly, as if in deep water: Breeze.Deep. A cap goes as one, on a stalk that bends.)
        >= Tiles.GreatCap and < Tiles.MiddlingCap => (1.9f, 0.45f, 0.10f, 0.55f),
        >= Tiles.MiddlingCap and < Tiles.SmallCaps => (1.7f, 0.60f, 0.08f, 0.55f),
        >= Tiles.SmallCaps and < Tiles.Puffball => (1.2f, 0.65f, 0.10f, 0.6f),
        Tiles.Puffball => (0.6f, 0.60f, 0.15f, 1.0f),
        Tiles.LanternStalk or Tiles.LanternStalkViolet => (2.3f, 0.95f, 0.06f, 1.0f),
        Tiles.PaleFern => (1.9f, 0.95f, 0.10f, 1.0f),
        Tiles.Willow => (2.6f, 0.70f, 0.20f, 1.0f),
        Tiles.Banana => (2.4f, 0.60f, 0.25f, 1.0f),
        Tiles.ShieldLeaf or Tiles.Hibiscus or Tiles.GoldHibiscus => (1.2f, 0.80f, 0.12f, 1.0f),
        Tiles.Pineapple => (0.5f, 0.50f, 0.20f, 1.0f),
        Tiles.Cypress => (1.9f, 0.45f, 0.15f, 1.0f),
        Tiles.DrownedTree => (0.7f, 0.35f, 0.35f, 1.0f),
        Tiles.Heather => (1.2f, 0.80f, 0.12f, 1.0f),
        Tiles.GreatFeather => (2.0f, 0.60f, 0.20f, 1.0f),
        >= Tiles.WildPoppies and <= Tiles.MeadowPinks => (2.2f, 0.95f, 0.06f, 1.0f),
        // (On the reef it sways as if the sea were over it still: Breeze.Deep.)
        Tiles.KelpTree => (3.2f, 0.70f, 0.10f, 1.0f),
        Tiles.KelpTuft => (2.6f, 1.00f, 0.08f, 1.0f),
        Tiles.Maize => (2.2f, 0.85f, 0.10f, 1.0f),
        Tiles.Wheat => (2.6f, 1.00f, 0.08f, 1.0f),
        Tiles.TurnipTops => (0.8f, 0.60f, 0.30f, 1.0f),
        Tiles.RedTree or Tiles.FlameTree => (1.8f, 0.45f, 0.25f, 1.0f),
        Tiles.GauntTree => (0.7f, 0.35f, 0.35f, 1.0f),
        Tiles.Cattails or Tiles.MarshTuft => (2.2f, 1.00f, 0.08f, 1.0f),
        Tiles.Loosestrife or Tiles.BlueFlag or Tiles.CottonGrass => (2.2f, 0.95f, 0.06f, 1.0f),
        Tiles.MarshMarigold or Tiles.MarshDock => (0.6f, 0.60f, 0.15f, 1.0f),
        Tiles.SnowTree => (1.9f, 0.45f, 0.25f, 1.0f),
        Tiles.BareTree or Tiles.Spruce or Tiles.YoungTree or Tiles.YoungSpruce => (1.7f, 0.55f, 0.25f, 1.0f),
        _ when IsFoliage(kind) && Tiles.Of(kind).Family == "leaf" => (0, 0.40f, 0.10f, 1.0f),
        _ => null,
    };

    static Picture Bending(ushort kind, Picture picture) =>
        PlySort(kind) is not { } sort ? picture : picture with { Ply = Pliant.Of(picture.Colour, picture.OriginY, sort.Wind, sort.Give, sort.Rooted, sort.Whole) };

    /// <summary>Whether a kind gives way at all: what whoever walks through it is asked first (Life/Rustling.cs).</summary>
    public static bool GivesWay(ushort kind) => PlySort(kind) != null;
}
