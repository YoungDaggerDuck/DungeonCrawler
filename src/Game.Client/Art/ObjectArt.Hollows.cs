// What stands, grows and lies in the hollows of the harder rock (decision 0182; ObjectArt.cs is the hub), as the owner approved it on 28 December 2026. Every picture was sculpted by the mock-ups and is written out by tools/mockups/export_hollows.py: RimDrawings.g.cs,
// SlateDrawings.g.cs and GemDrawings.g.cs. Content's Tiles.Hollows.cs says what each thing is.
//
// What lies in the stone of a floor (a shell, a print) is no picture that stands: it is drawn with the ground, its own pixels and round them what the stone's edge does to the light, and what of it shines lies under whoever walks over it. A shell in the front of a
// wall is painted with the wall (TerrainPainter.Walls.cs asks InWall). Crystals that grow out of a wall stand before it (OnWall).

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>The shade things throw in each layer: a dark of its own rock.</summary>
    public static readonly Rgba RimShade = Rgba.Hex("#0e1c24"), SlateShade = Rgba.Hex("#121828"), WineShade = Rgba.Hex("#140a18");

    static bool OfHollows(ushort kind) => kind is >= Tiles.Dripstone and < Tiles.StoneFlowerFirst + Hues.Count && kind is not (Tiles.ShellWall or Tiles.OpalShellWall or Tiles.StonewoodFloor or Tiles.StonewoodWall);

    /// <summary>True for a wall that something stands out of, before its front: crystals.</summary>
    public static bool OnWall(ushort wall) => Tiles.OfHues(wall, Tiles.CrystalWallFirst) || Tiles.OfHues(wall, Tiles.GeodeWallFirst);

    // The pictures of a kind; those of one of four colours by its colour. (Read when first asked for: tables kept in files of their own are made in no set order.)
    static Drawing[] HollowDrawings(ushort kind) => kind switch
    {
        Tiles.Dripstone => RimDrawings.Drips, Tiles.CavePearls => RimDrawings.Nests, Tiles.PearlNest => RimDrawings.Empty,
        Tiles.Dewleaf => RimDrawings.Dewleaf, Tiles.CutDewleaf => RimDrawings.DewStub, Tiles.Cupleaf => RimDrawings.Cupleaf, Tiles.CoralCup => RimDrawings.Coral, Tiles.CutCupleaf or Tiles.CutCoralCup => RimDrawings.CupStub, Tiles.FloatingDewleaf => RimDrawings.Floating,
        Tiles.StoneShell => SlateDrawings.Shells, Tiles.OpalShell => SlateDrawings.Opals, Tiles.StonePrint => SlateDrawings.Prints, Tiles.GreatFossil => SlateDrawings.Great,
        Tiles.SlateLeaf => SlateDrawings.Slabs, Tiles.Curlfern => SlateDrawings.Curlfern, Tiles.CutCurlfern => SlateDrawings.CurlStub,
        Tiles.OpalTree => SlateDrawings.Trees, Tiles.StoneTrunk => SlateDrawings.Trunks, Tiles.StoneLength => SlateDrawings.Lengths, Tiles.StoneStump => SlateDrawings.Stumps,
        Tiles.RoundStone => GemDrawings.Shut,
        _ when Tiles.OfHues(kind, Tiles.CrystalFirst) => Hued(kind - Tiles.CrystalFirst, GemDrawings.LargeRose, GemDrawings.LargeViolet, GemDrawings.LargeAqua, GemDrawings.LargeGold),
        _ when Tiles.OfHues(kind, Tiles.SmallCrystalFirst) => Hued(kind - Tiles.SmallCrystalFirst, GemDrawings.SmallRose, GemDrawings.SmallViolet, GemDrawings.SmallAqua, GemDrawings.SmallGold),
        _ when Tiles.OfHues(kind, Tiles.CrystalSeedFirst) => Hued(kind - Tiles.CrystalSeedFirst, GemDrawings.SeedRose, GemDrawings.SeedViolet, GemDrawings.SeedAqua, GemDrawings.SeedGold),
        _ when Tiles.OfHues(kind, Tiles.CrystalWallFirst) => Hued(kind - Tiles.CrystalWallFirst, GemDrawings.OnWallRose, GemDrawings.OnWallViolet, GemDrawings.OnWallAqua, GemDrawings.OnWallGold),
        _ when Tiles.OfHues(kind, Tiles.GeodeFirst) => Hued(kind - Tiles.GeodeFirst, GemDrawings.GeodeRose, GemDrawings.GeodeViolet, GemDrawings.GeodeAqua, GemDrawings.GeodeGold),
        _ => Hued(kind - Tiles.StoneFlowerFirst, GemDrawings.FlowerRose, GemDrawings.FlowerViolet, GemDrawings.FlowerAqua, GemDrawings.FlowerGold),
    };

    static Drawing[] Hued(int hue, Drawing[] rose, Drawing[] violet, Drawing[] aqua, Drawing[] gold) => hue switch { 0 => rose, 1 => violet, 2 => aqua, _ => gold };

    // How many pictures each kind has. (A great fossil has one more, an empty one: it is seen from the first of its four tiles. What is strewn loosely has every design in every of its places.)
    static int HollowDesigns(ushort kind) => Strewn.Designs[kind];

    // A class of its own, so that it is made when it is first asked, and not before the tables of drawings are.
    static class Strewn
    {
        // How far off the middle of its tile a thing that lies loosely may be, and how far up from its foot, in pixels.
        public static readonly int[] OffMiddle = [0, -2, 3, -4, 2], OffFoot = [0, 2, 5];

        public static readonly int[] Designs = [.. Enumerable.Range(0, Tiles.Count).Select(k => OfHollows((ushort)k) ? Count((ushort)k) : 0)];

        static int Count(ushort kind) => kind == Tiles.GreatFossil ? HollowDrawings(kind).Length + 1 : HollowDrawings(kind).Length * (Loosely(kind) ? OffMiddle.Length * OffFoot.Length : 1);

        // The shells in the front of a wall, ready to be laid over it: of stone, and of opal.
        public static readonly PixelCanvas[] Shells = [.. SlateDrawings.InWall.Select((d, i) => Front(d, SlateDrawings.InWallIn[i]))], Opals = [.. SlateDrawings.OpalWall.Select((d, i) => Front(d, SlateDrawings.OpalWallIn[i]))];

        static PixelCanvas Front(Drawing own, Drawing edge)
        {
            PixelCanvas picture = Pressed(own, edge, out int ox, out int oy), front = new(Look.TS, Look.TS);
            front.DrawImage(picture, Look.TS / 2 - ox, Look.TS - oy);
            return front;
        }
    }

    // Small things that lie and grow close together do not stand in rows, each on the middle of its tile: they are some pixels off it, to a side and up, as their place has it.
    static bool Loosely(ushort kind) => kind is Tiles.CavePearls or Tiles.PearlNest or Tiles.Dewleaf or Tiles.Cupleaf or Tiles.CoralCup or Tiles.CutDewleaf or Tiles.CutCupleaf or Tiles.CutCoralCup or Tiles.StoneShell or Tiles.OpalShell or Tiles.StonePrint or Tiles.Curlfern or Tiles.CutCurlfern
        || kind is >= Tiles.SmallCrystalFirst and < Tiles.CrystalWallFirst || kind is >= Tiles.StoneFlowerFirst and < Tiles.StoneFlowerFirst + Hues.Count;

    /// <summary>
    /// The number of the picture of such a thing at a tile: its design, no two side by side alike, and how far off the middle it is; never over a wall at its side, and as far up as may be where one stands before it, whose top would hide its foot.
    /// </summary>
    static int LooselyAt(World world, ushort kind, int x, int y)
    {
        int many = HollowDrawings(kind).Length, half = (x + y) & 1, choices = (many + 1 - half) / 2, design = choices <= 1 ? half % many : Hash.Below(x, y, 0xD351, choices) * 2 + half;
        int aside = Hash.Below(x, y, 0xD365, Strewn.OffMiddle.Length), up = Hash.Below(x, y, 0xD366, Strewn.OffFoot.Length);
        Drawing drawn = HollowDrawings(kind)[design];
        int left = Look.TS / 2 + Strewn.OffMiddle[aside] - drawn.OriginX, right = left + drawn.Width;
        if (left < 0 && world.IsWall(x - 1, y) || right > Look.TS && world.IsWall(x + 1, y)) aside = 0;
        if (world.IsWall(x, y + 1)) up = Strewn.OffFoot.Length - 1;
        return (up * Strewn.OffMiddle.Length + aside) * many + design;
    }

    /// <summary>True for what lies in the stone of a floor and does not stand on it: its picture is all ground (Picture.Ground).</summary>
    public static bool InStone(ushort kind) => kind is Tiles.StoneShell or Tiles.OpalShell or Tiles.StonePrint or Tiles.GreatFossil;

    static Picture HollowPicture(ushort kind, int number)
    {
        Drawing[] drawings = HollowDrawings(kind);
        if (kind == Tiles.GreatFossil && number >= drawings.Length) return new Picture(new PixelCanvas(1, 1), 0, 1);
        if (Loosely(kind))
        {
            Picture placed = HollowPictureOf(kind, number % drawings.Length);
            int off = number / drawings.Length;
            return placed with { OriginX = placed.OriginX - Strewn.OffMiddle[off % Strewn.OffMiddle.Length], OriginY = placed.OriginY + Strewn.OffFoot[off / Strewn.OffMiddle.Length] };
        }
        return HollowPictureOf(kind, number);
    }

    static Picture HollowPictureOf(ushort kind, int number)
    {
        Drawing drawn = HollowDrawings(kind)[number];
        if (InStone(kind)) return Lying(kind, drawn, number);
        PixelCanvas colour = drawn.Colour();
        PixelCanvas? glow = drawn.Shining();
        Rgba shade = kind < Tiles.ShellWall ? RimShade : kind < Tiles.RoundStone ? SlateShade : WineShade;
        switch (kind)
        {
            case Tiles.FloatingDewleaf: return new Picture(colour, drawn.OriginX, drawn.OriginY, glow);
            case Tiles.OpalTree:
            {
                // On one large sheet, so that what has fallen from it lies all round its foot.
                Drawing fell = SlateDrawings.Fallen[number % SlateDrawings.Fallen.Length];
                int left = Math.Max(drawn.OriginX, fell.OriginX), up = Math.Max(drawn.OriginY, fell.OriginY), wide = left + Math.Max(drawn.Width - drawn.OriginX, fell.Width - fell.OriginX), high = up + Math.Max(drawn.Height - drawn.OriginY, fell.Height - fell.OriginY);
                PixelCanvas tree = Placed(colour, wide, high, left - drawn.OriginX, up - drawn.OriginY);
                return new Picture(tree, left, up, glow == null ? null : Placed(glow, wide, high, left - drawn.OriginX, up - drawn.OriginY)) { Ground = Placed(fell.Colour(), wide, high, left - fell.OriginX, up - fell.OriginY), Cast = Cast(tree, 0, shade) };
            }
            case >= Tiles.CrystalWallFirst and < Tiles.CrystalWallFirst + Hues.Count:
                // Out of the front of a wall, a little over its foot; seen as that is, by the light on the floor before it.
                return new Picture(colour, drawn.OriginX, drawn.OriginY + 3, glow) { Back = -1, LitAt = 1.4 };
            default:
                return new Picture(colour, drawn.OriginX, drawn.OriginY, glow) { Cast = Cast(colour, 0, shade) };
        }
    }

    // A thing in the stone of a floor: nothing of it stands. All of it is on the ground, and what shines of it is behind whatever stands on its tile.
    static Picture Lying(ushort kind, Drawing drawn, int number)
    {
        if (kind == Tiles.StonePrint)
        {
            // (A print has no pixels of its own: it is the stone, raised and pressed in.)
            PixelCanvas print = Pressed(null, drawn, out int px, out int py);
            return new Picture(new PixelCanvas(print.Width, print.Height), px, py) { Ground = print };
        }
        Drawing edge = (kind == Tiles.StoneShell ? SlateDrawings.ShellsIn : kind == Tiles.OpalShell ? SlateDrawings.OpalsIn : SlateDrawings.GreatIn)[number];
        PixelCanvas shell = Pressed(drawn, edge, out int ox, out int oy);
        PixelCanvas? glow = drawn.Shining();
        if (glow != null) glow = Placed(glow, shell.Width, shell.Height, ox - drawn.OriginX, oy - drawn.OriginY);
        // The great one lies over two tiles by two, and is drawn from the west one of the two in front: its middle is that tile's north-east corner.
        if (kind == Tiles.GreatFossil) (ox, oy) = (ox - Look.TS / 2, oy + 9 - 2);
        return new Picture(new PixelCanvas(shell.Width, shell.Height), ox, oy, glow) { Ground = shell, Back = kind == Tiles.GreatFossil ? 2 * Look.TS - 1 : Look.TS - 1 };
    }

    // A thing and the stone's edge round it as one picture to be laid over the ground: dark where the edge shades, light where it is lit, by the letters' own numbers.
    static PixelCanvas Pressed(Drawing? own, Drawing edge, out int originX, out int originY)
    {
        int left = Math.Max(edge.OriginX, own?.OriginX ?? 0), up = Math.Max(edge.OriginY, own?.OriginY ?? 0);
        int wide = left + Math.Max(edge.Width - edge.OriginX, own == null ? 0 : own.Width - own.OriginX), high = up + Math.Max(edge.Height - edge.OriginY, own == null ? 0 : own.Height - own.OriginY);
        var picture = new PixelCanvas(wide, high);
        PixelCanvas raw = edge.Colour();
        for (int y = 0; y < raw.Height; y++)
            for (int x = 0; x < raw.Width; x++)
                if (Relief(raw.GetPixel(x, y)) is { A: > 0 } tone) picture.SetPixel(left - edge.OriginX + x, up - edge.OriginY + y, tone);
        if (own != null) picture.DrawImage(own.Colour(), left - own.OriginX, up - own.OriginY);
        (originX, originY) = (left, up);
        return picture;
    }

    // What the script wrote of the stone's edge: so many twentieths darker, or lighter; and of a print the raised line itself, which hides most of the stone under it.
    static Rgba Relief(Rgba written) => written switch
    {
        { A: 0 } => Rgba.Clear,
        { R: 0, G: 0 } => new Rgba(0, 0, 0, (byte)(255 * written.B / 20)),
        { R: 255, G: 255 } => new Rgba(255, 255, 255, (byte)(255 * written.B * 2 / 5 / 20)),
        _ => new Rgba(written.R, written.G, written.B, 172),
    };

    /// <summary>The shell in the front of a wall at a tile, and what the stone's edge does round it, to be laid over that front; its design is the tile's (TerrainPainter.Walls.cs).</summary>
    public static PixelCanvas? InWall(ushort wall, int x, int y)
    {
        PixelCanvas[]? shells = wall == Tiles.ShellWall ? Strewn.Shells : wall == Tiles.OpalShellWall ? Strewn.Opals : null;
        return shells?[Hash.Below(x, y, 0xD363, shells.Length)];
    }

    /// <summary>The number of the picture of a great fossil at one of its four tiles: its design by the place of the first of them, and nothing from the others.</summary>
    static int GreatFossilAt(World world, int x, int y)
    {
        (int east, int north) = Tiles.PartOf(Tiles.GreatFossil, world.GetState(TileLayer.Object, x, y));
        int many = HollowDesigns(Tiles.GreatFossil) - 1;
        return east == 0 && north == 0 ? Hash.Below(x, y, 0xD364, many) : many;
    }

    // The glow in the air round what shines there: small, and of its own colour.
    static (int Radius, Rgba Colour) HollowHalo(ushort kind) => kind switch
    {
        Tiles.CavePearls => (9, new Rgba(34, 48, 46)),
        Tiles.CoralCup => (7, new Rgba(44, 26, 22)),
        Tiles.OpalShell => (9, new Rgba(16, 26, 40)),
        Tiles.GreatFossil => (18, new Rgba(16, 24, 40)),
        Tiles.OpalTree => (26, new Rgba(14, 32, 38)),
        _ when Tiles.OfHues(kind, Tiles.CrystalFirst) => (13, Hues.Dimmed(kind - Tiles.CrystalFirst, 4)),
        _ when Tiles.OfHues(kind, Tiles.CrystalWallFirst) => (12, Hues.Dimmed(kind - Tiles.CrystalWallFirst, 4)),
        _ when Tiles.OfHues(kind, Tiles.SmallCrystalFirst) => (10, Hues.Dimmed(kind - Tiles.SmallCrystalFirst, 3)),
        _ when Tiles.OfHues(kind, Tiles.CrystalSeedFirst) => (5, Hues.Dimmed(kind - Tiles.CrystalSeedFirst, 2)),
        _ when Tiles.OfHues(kind, Tiles.GeodeFirst) => (9, Hues.Dimmed(kind - Tiles.GeodeFirst, 3)),
        _ => (7, Hues.Dimmed(kind - Tiles.StoneFlowerFirst, 2)),
    };
}
