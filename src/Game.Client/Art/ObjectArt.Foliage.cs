// The meadow's smaller things as the owner chose them on 19 December 2026 (decision 0091; ObjectArt.cs is the hub): its
// boulders and pebbles, its flowers of each colour and its blue spikes, the stumps of its trees and its fallen logs. They are
// the mock-ups of tools/mockups/look_foliage.py, and more made from moved seeds, written into ObjectArt.Foliage.g.cs by
// tools/mockups/export_foliage.py: each a palette, the rows of what stands and the rows of the ground under it (a clod of
// earth where it broke the turf, a pebble or a chip), over one box with its tile's foot in it.
//
// Each stands, set into the turf: blades of the meadow's grass over its foot are part of its picture, the earth round it is
// its Ground, drawn with the ground, and its shadow is cast by the light from its own pixels (ObjectArt.Cast.cs), never drawn
// into it (but for the owner's rocks, stumps and logs, decision 0097, which cast none: their foot is a skirt of grass in its
// own shade). A rock's design is chosen by a slow field over the world as a tree's colouring is (grey, warm or mossy stones
// lie in stretches), its shape by the tile; anything else by the tile. A short log is painted whole and cut at the line
// between its two tiles, as decision 0084 cuts every log.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>A design of a small thing: its colours by letter, its picture's rows and its ground's rows over one box ('.' for
    /// nothing), the middle of its tile's south edge in that box, the group its design falls in, and how many pixels up from
    /// its foot cast a shadow (0 for all; tall grass is seen through, and only its foot casts; -1 for none: the owner's rocks,
    /// stumps and logs, decision 0097, whose foot is a skirt of grass in its own shade).</summary>
    sealed record Foliage((char Letter, string Hex)[] Colours, string[] Picture, string[] Ground, int OriginX, int OriginY, int Group, int Reach = 0);

    /// <summary>How many designs each of the small things has.</summary>
    public static int BoulderDesigns => BoulderTable.Length;
    public static int PebblesDesigns => PebblesTable.Length;
    public static int BlueSpikesDesigns => BlueSpikesTable.Length;
    public static int TreeStumpDesigns => TreeStumpTable.Length;
    public static int ShortLogDesigns => ShortLogTable.Length;

    /// <summary>How many designs a clump of flowers of a kind (a colour) has.</summary>
    public static int FlowerDesignsOf(ushort kind) => FlowerTable(kind).Length;

    static Foliage[] FlowerTable(ushort kind) => kind switch
    {
        Tiles.Flowers => FlowersTable,
        Tiles.WhiteFlowers => WhiteFlowersTable,
        Tiles.PinkFlowers => PinkFlowersTable,
        Tiles.VioletFlowers => VioletFlowersTable,
        Tiles.MagentaFlowers => MagentaFlowersTable,
        Tiles.PeachFlowers => PeachFlowersTable,
        _ => throw new ArgumentException($"'{Tiles.Of(kind).Name}' is no kind of flowers."),
    };

    /// <summary>A boulder (decisions 0078 and 0091), one of BoulderDesigns. It stops feet and lets a shot over.</summary>
    public static Picture Boulder(int design) => Standing(BoulderTable[design % BoulderDesigns]);

    /// <summary>Pebbles (decision 0091), one of PebblesDesigns: a few small stones in the turf. Nothing stops at them.</summary>
    public static Picture Pebbles(int design) => Standing(PebblesTable[design % PebblesDesigns]);

    /// <summary>A flower of a kind (decisions 0087 and 0091): one of the owner's single blooms, a species to a kind.</summary>
    public static Picture Flowers(ushort kind, int design) => Standing(FlowerTable(kind)[design % FlowerDesignsOf(kind)]);

    /// <summary>The aurora lotus, drawn for the kind once called blue spikes (decision 0091). A figure walks through it.</summary>
    public static Picture BlueSpikes(int design) => Standing(BlueSpikesTable[design % BlueSpikesDesigns]);

    /// <summary>
    /// The lanternflower (decision 0091), one of LanternflowerDesigns: an amber lantern hung from an arching stem, one of
    /// the owner's eight blooms, kept for a place of its own; no kind grows it yet, and the art lab shows it.
    /// </summary>
    public static Picture Lanternflower(int design) => Standing(LanternflowerTable[design % LanternflowerDesigns]);
    public static int LanternflowerDesigns => LanternflowerTable.Length;

    /// <summary>
    /// The meadow's tall grasses (decision 0093), each one of its designs: a tuft grown out of the meadow's own green, its
    /// blades clean lines, its foot alone casting a shadow. Tall grass is the short dense tuft; seed grass carries heads of
    /// grain, pampas cream plumes, foxtails fuzzy gold tails, and sedge, at the water, teal blades and rusty spikes.
    /// </summary>
    public static Picture TallGrass(int design) => Standing(TallGrassTable[design % TallGrassTable.Length]);
    public static Picture SeedGrass(int design) => Standing(SeedGrassTable[design % SeedGrassTable.Length]);
    public static Picture Pampas(int design) => Standing(PampasTable[design % PampasTable.Length]);
    public static Picture Foxtails(int design) => Standing(FoxtailsTable[design % FoxtailsTable.Length]);
    public static Picture Sedge(int design) => Standing(SedgeTable[design % SedgeTable.Length]);

    /// <summary>How many designs each tall grass has.</summary>
    public static int GrassDesigns(ushort kind) => kind switch
    {
        Tiles.TallGrass => TallGrassTable.Length,
        Tiles.SeedGrass => SeedGrassTable.Length,
        Tiles.Pampas => PampasTable.Length,
        Tiles.Foxtails => FoxtailsTable.Length,
        _ => SedgeTable.Length,
    };

    /// <summary>What is left of a tree felled (decisions 0086 and 0091), one of TreeStumpDesigns. It stops feet and lets a shot over.</summary>
    public static Picture TreeStump(int design) => Standing(TreeStumpTable[design % TreeStumpDesigns]);

    /// <summary>
    /// The groups of a boulder's designs and the share of the slow field each takes, in 256ths, as a tree's colourings are
    /// (ObjectArt.Trees.Licensed.cs): stones near each other are mostly of one kind of rock. The owner's rocks (decision
    /// 0097) are of one colouring, so one group takes it all; a second colouring is a group and a share here.
    /// </summary>
    static readonly int[] BoulderUpto = [256];

    /// <summary>The design of a boulder at a tile: its group by a field that turns over some eight tiles, its shape by the tile.</summary>
    public static int BoulderDesignAt(int x, int y)
    {
        int field = (Noise.Lattice(x, y, 3, 0x7EE7) * 2 + Noise.Lattice(x, y, 2, 0x7EE8)) / 3, group = 0;
        while (group < BoulderUpto.Length - 1 && field >= BoulderUpto[group]) group++;
        int count = 0;
        foreach (Foliage f in BoulderTable) if (f.Group == group) count++;
        int pick = Hash.Below(x, y, 0xD351, count);
        for (int i = 0; i < BoulderTable.Length; i++)
            if (BoulderTable[i].Group == group && pick-- == 0) return i;
        return 0;
    }

    // A design made a picture: its picture and its ground painted from their rows, and the shadow the light casts from it.
    static Picture Standing(Foliage f)
    {
        (PixelCanvas colour, PixelCanvas ground) = Painted(f);
        return new Picture(colour, f.OriginX, f.OriginY) { Ground = ground, Cast = f.Reach < 0 ? null : Cast(colour, f.Reach) };
    }

    static (PixelCanvas Colour, PixelCanvas Ground) Painted(Foliage f)
    {
        var colours = new Dictionary<char, Rgba>();
        foreach ((char letter, string hex) in f.Colours) colours[letter] = Rgba.Hex(hex);
        int width = f.Picture[0].Length, height = f.Picture.Length;
        var colour = new PixelCanvas(width, height);
        var ground = new PixelCanvas(width, height);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (f.Picture[y][x] != '.') colour.SetPixel(x, y, colours[f.Picture[y][x]]);
                if (f.Ground[y][x] != '.') ground.SetPixel(x, y, colours[f.Ground[y][x]]);
            }
        return (colour, ground);
    }

    /// <summary>A short fallen log whole, as it lies over its two tiles (the art lab shows it so), and where its east tile's middle is.</summary>
    public static (PixelCanvas Colour, int OriginX, int OriginY) WholeShortLog(int design)
    {
        Foliage f = ShortLogTable[design % ShortLogDesigns];
        return (Painted(f).Colour, f.OriginX, f.OriginY);
    }

    /// <summary>
    /// A piece of a short fallen log (decisions 0084 and 0091): the part of the whole log over its own tile, with what
    /// reaches past it, its ground and its shadow cut at the same line, so that the two pieces meet exactly.
    /// </summary>
    static Picture ShortLogPiece(ushort kind, int design)
    {
        Foliage f = ShortLogTable[design % ShortLogDesigns];
        (PixelCanvas colour, PixelCanvas ground) = Painted(f);
        PixelCanvas? cast = f.Reach < 0 ? null : Cast(colour);
        // The east tile's west edge in the box: its middle less half a tile.
        int cut = f.OriginX - Look.TS / 2;
        bool west = kind == Tiles.LogShortWest;
        int from = west ? 0 : cut, wide = west ? cut : colour.Width - cut;
        return new Picture(Crop(colour, from, wide), west ? f.OriginX - Look.TS : Look.TS / 2, f.OriginY)
        {
            Ground = Crop(ground, from, wide),
            Cast = cast == null ? null : Crop(cast, from, west ? cut : cast.Width - cut),
        };
    }

    static PixelCanvas Crop(PixelCanvas of, int from, int wide)
    {
        var into = new PixelCanvas(wide, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < wide; x++) into.SetPixel(x, y, of.GetPixel(from + x, y));
        return into;
    }
}
