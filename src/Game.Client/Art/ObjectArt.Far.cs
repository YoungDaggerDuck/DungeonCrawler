// What grows and stands in the far lands (milestone 30; ObjectArt.cs is the hub): the drawings are FarDrawings.g.cs, written by tools/mockups/export_far.py. What lies over two tiles is painted whole and cut where they meet, so that each half is lit from its own tile.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfFar(ushort kind) => kind is >= Tiles.FirstFarThing and <= Tiles.LastFarThing or Tiles.CityArch;

    static Drawing[] FarDrawingsOf(ushort kind) => kind switch
    {
        Tiles.SnowFir => FarDrawings.SnowFirs, Tiles.YoungSnowFir => FarDrawings.YoungSnowFirs, Tiles.SnowBoulder => FarDrawings.SnowBoulders, Tiles.IceSpikes => FarDrawings.IceSpikes, Tiles.SnowLog => FarDrawings.SnowLogs, Tiles.SnowStump => FarDrawings.SnowStumps,
        Tiles.RimeGrass => FarDrawings.RimeGrass, Tiles.Crocus => FarDrawings.Crocuses[..4], Tiles.BlueCrocus => FarDrawings.Crocuses[4..], Tiles.Frostberry => FarDrawings.Frostberries, Tiles.IceHole => FarDrawings.IceHoles, Tiles.Igloo => FarDrawings.Igloos, Tiles.LoadedSled => FarDrawings.Sleds, Tiles.Snowman => FarDrawings.Snowmen,
        Tiles.Willow => FarDrawings.Willows, Tiles.DrownedTree => FarDrawings.Drowned, Tiles.MarshLog => FarDrawings.MarshLogs, Tiles.MarshStump => FarDrawings.MarshStumps, Tiles.Cattails => FarDrawings.Cattails, Tiles.MarshTuft => FarDrawings.MarshTufts, Tiles.MarshDock => FarDrawings.Docks,
        Tiles.Loosestrife => FarDrawings.Loosestrife, Tiles.BlueFlag => FarDrawings.Flags, Tiles.MarshMarigold => FarDrawings.Marigolds, Tiles.CottonGrass => FarDrawings.CottonGrass, Tiles.Duckweed => FarDrawings.Duckweed, Tiles.MereLily => FarDrawings.MereLilies, Tiles.Punt => FarDrawings.Punts,
        >= Tiles.GreatCap and < Tiles.MiddlingCap => FarDrawings.GreatCaps[((kind - Tiles.GreatCap) * 3)..((kind - Tiles.GreatCap) * 3 + 3)], < Tiles.SmallCaps and >= Tiles.MiddlingCap => FarDrawings.MiddlingCaps[((kind - Tiles.MiddlingCap) * 3)..((kind - Tiles.MiddlingCap) * 3 + 3)],
        < Tiles.Puffball and >= Tiles.SmallCaps => FarDrawings.SmallCaps[((kind - Tiles.SmallCaps) * 3)..((kind - Tiles.SmallCaps) * 3 + 3)], Tiles.Puffball => FarDrawings.Puffballs, Tiles.LanternStalk => FarDrawings.LanternStalks[..2], Tiles.LanternStalkViolet => FarDrawings.LanternStalks[2..], Tiles.PaleFern => FarDrawings.PaleFerns,
        Tiles.BurntTree => FarDrawings.BurntTrees, Tiles.GlassSpikes => FarDrawings.GlassSpikes, Tiles.Vent => FarDrawings.Vents, Tiles.HornedSkull => FarDrawings.HornedSkulls, Tiles.GreatSword => FarDrawings.GreatSwords,
        Tiles.Column => FarDrawings.Columns[..1], Tiles.BrokenColumn => FarDrawings.Columns[1..], Tiles.FallenColumn => FarDrawings.FallenColumns, Tiles.CityGate or Tiles.CityArch => FarDrawings.Arches, Tiles.StoneFace => FarDrawings.StoneFaces, Tiles.CityBasin => FarDrawings.Basins, Tiles.Cypress => FarDrawings.Cypresses,
        Tiles.Banana => FarDrawings.Bananas, Tiles.ShieldLeaf => FarDrawings.ShieldLeaves, Tiles.Pineapple => FarDrawings.Pineapples, Tiles.Banyan => FarDrawings.Banyans, Tiles.RedCoral => FarDrawings.Corals[..1], Tiles.BrainCoral => FarDrawings.Corals[1..2], Tiles.TubeCoral => FarDrawings.Corals[2..],
        Tiles.Hammock => FarDrawings.Hammocks, Tiles.Hibiscus => FarDrawings.Hibiscus[..3], Tiles.GoldHibiscus => FarDrawings.Hibiscus[3..], Tiles.Lighthouse => FarDrawings.Lighthouses, Tiles.SeaBench => FarDrawings.Benches,
        _ => throw new ArgumentException($"Nothing of the far lands is a {Tiles.Of(kind).Name}."),
    };

    // Counted once: the drawings are made anew each time they are asked for.
    static class FarCounts
    {
        public static readonly int[] Of = [.. Enumerable.Range(0, Tiles.Count).Select(k => k == Tiles.SnowTree ? TreeDesigns : OfFar((ushort)k) ? FarDrawingsOf((ushort)k).Length * Tiles.Of((ushort)k).Wide : 0)];
    }

    // The glow in the air round what gives light there: little, or its own colours wash out to white; none round what is large and shines all over.
    static (int Radius, Rgba Colour) FarHalo(ushort kind) => kind switch
    {
        Tiles.Igloo => (9, new Rgba(120, 66, 26)),
        Tiles.Punt => (13, new Rgba(190, 120, 46)),
        Tiles.LanternStalk => (13, new Rgba(34, 120, 96)),
        Tiles.LanternStalkViolet => (13, new Rgba(84, 52, 132)),
        >= Tiles.SmallCaps and < Tiles.Puffball => (9, new[] { new Rgba(16, 48, 72), new Rgba(42, 26, 74), new Rgba(14, 62, 50), new Rgba(74, 30, 54) }[kind - Tiles.SmallCaps]),
        Tiles.Vent => (11, new Rgba(170, 70, 24)),
        _ => (0, Rgba.Black),
    };

    // Which picture a tile of a broad thing shows, by its state: first which it is, then which piece.
    static int FarShape(ushort kind, byte state) => Math.Min(Tiles.OwnOf(state), FarDrawingsOf(kind).Length - 1) * Tiles.Of(kind).Wide + Tiles.PartOf(kind, state).East;

    // How far over its tile's near edge a thing's foot is drawn: a tree stands in the middle of its tile, what is low near the edge.
    static int FarFoot(ushort kind) => kind is Tiles.SnowFir or Tiles.YoungSnowFir or Tiles.Willow or Tiles.DrownedTree or Tiles.BurntTree or Tiles.Cypress or Tiles.Column or Tiles.Banana or (>= Tiles.GreatCap and < Tiles.MiddlingCap) ? 4 : kind == Tiles.GreatSword ? 8 : kind == Tiles.StoneFace ? 16 : kind == Tiles.CityBasin ? 14 : kind is Tiles.Banyan or Tiles.Lighthouse ? 13 : kind == Tiles.Igloo ? 16 : 3;

    static readonly Rgba[] snowTones = [Rgba.Hex("#b9cbe8"), Rgba.Hex("#e2eaf7"), Rgba.Hex("#fbfdff")];

    // The cherry's bark as it is in winter: grey and cold, each tone by how light it was.
    static PixelCanvas Wintry(PixelCanvas of)
    {
        PixelCanvas into = of.Clone();
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y) is { A: > 0 } c && (c.R * 30 + c.G * 59 + c.B * 11) / 100 is var light) into.SetPixel(x, y, light < 52 ? Rgba.Hex("#33303f") : light < 74 ? Rgba.Hex("#4b4454") : light < 100 ? Rgba.Hex("#66596a") : Rgba.Hex("#8a7a88"));
        return into;
    }

    /// <summary>A thing with snow on it: along whatever of it looks up, a line of white on the edge itself and now and then one over it, bluer where it ends toward the right. Any picture will do.</summary>
    static PixelCanvas Snowed(PixelCanvas of, int own)
    {
        PixelCanvas into = of.Clone();
        bool On(int x, int y) => x >= 0 && y >= 0 && x < of.Width && y < of.Height && of.GetPixel(x, y).A > 0;
        for (int y = 1; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
            {
                if (!On(x, y) || On(x, y - 1) || Hash.Hash2(x >> 1, y, 0xA1F0 + own) < 0.12) continue;
                bool ends = !On(x + 1, y) && !On(x + 1, y - 1) && !On(x + 1, y + 1);
                into.SetPixel(x, y, snowTones[ends ? 1 : 2]);
                // (Where there is something under it for it to lie on, it is two thick.)
                if (On(x, y + 1) && On(x - 1, y) | On(x + 1, y)) { into.SetPixel(x, y - 1, snowTones[2]); into.SetPixel(x, y, snowTones[1]); if (!On(x - 1, y + 1) || !On(x + 1, y + 1)) into.SetPixel(x, y, snowTones[0]); }
            }
        return into;
    }

    static Picture FarPicture(ushort kind, int design)
    {
        const int TS = Look.TS;
        if (kind == Tiles.SnowTree) return BareTree(design) is var bare ? bare with { Colour = Snowed(Wintry(bare.Colour), design), Ground = null } : bare;
        if (kind == Tiles.Duckweed) return Flat(FarDrawings.Duckweed[design % FarDrawings.Duckweed.Length].Colour());
        if (kind == Tiles.MereLily) return Flat(FarDrawings.MereLilies[design % FarDrawings.MereLilies.Length].Colour());
        if (kind == Tiles.IceHole) return Flat(FarDrawings.IceHoles[design % FarDrawings.IceHoles.Length].Colour());
        int broad = Tiles.Of(kind).Wide;
        Drawing[] all = FarDrawingsOf(kind);
        Drawing drawn = all[design / broad % all.Length];
        // (What grows on the bottom of the shallows is its tile's ground, seen through the water as a clam is.)
        if (Tiles.Of(kind).Sunk) return new Picture(new PixelCanvas(drawn.Colour().Width + 2, drawn.Colour().Height), drawn.OriginX + 1, drawn.OriginY + 3) { Ground = Drowned(drawn.Colour(), 0) };
        PixelCanvas colour = drawn.Colour(), cast = Cast(colour, 0, kind is >= Tiles.Willow and < Tiles.GreatCap ? ArtLibrary.ShadeGreen : ShadePlum);
        // (A house of snow is round and broad: what it throws is worked out from its shape, as a hut's is, by space.py.)
        if (kind == Tiles.Igloo && FarDrawings.IglooShades[0] is var shade) cast = Placed(shade.Colour(), Math.Max(colour.Width, drawn.OriginX - shade.OriginX + shade.Width), Math.Max(colour.Height, drawn.OriginY - shade.OriginY + shade.Height), drawn.OriginX - shade.OriginX, drawn.OriginY - shade.OriginY);
        PixelCanvas? shines = drawn.Shining();
        int down = drawn.OriginY + FarFoot(kind);
        // (A tree's shade is one round on the ground: CrownShade.)
        if (broad == 1) return new Picture(colour, drawn.OriginX, down, shines) { Cast = CrownShade(kind).Across > 0 ? null : cast };
        int part = design % broad, west = drawn.OriginX - broad * TS / 2 + part * TS, left = part == 0 ? 0 : Math.Clamp(west, 0, colour.Width), right = part == broad - 1 ? colour.Width : Math.Clamp(west + TS, 0, colour.Width);
        // (A thing that is narrower than its foot has nothing to show over one of its tiles.)
        if (right <= left) return new Picture(new PixelCanvas(1, 1), 0, 1);
        return new Picture(Crop(colour, left, right - left), west + TS / 2 - left, down, shines == null ? null : Crop(shines, left, right - left)) { Cast = kind == Tiles.GreatSword ? null : Crop(cast, left, (part == broad - 1 ? cast.Width : right) - left) };
    }
}
