// Lumps of ore on the floors of caves, the furnace and the anvil (decisions 0187 and 0189; ObjectArt.cs is the hub), as the owner approved them on 28 December 2026. Every picture was carved by the mock-ups and is written out by tools/mockups/export_ores.py, OreDrawings.g.cs and
// SmithyDrawings.g.cs.
//
// A lump has come up through the floor: it stands on it, and round its foot the floor is broken, which lies on whatever floor is there as so much dark and light over it (its Ground). A great one stands over two tiles and is painted in two halves, cut where the tiles meet, each lit from its own side.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How fast the furnace's fire goes, and what glows on the anvil: pictures a second. The furnace's come round in two seconds.</summary>
    public const double SmithyRate = 12;

    static bool OfOres(ushort kind) => Tiles.IsLump(kind) || kind is >= Tiles.Furnace and <= Tiles.GemBench;

    static bool IsGreatLump(ushort kind) => Tiles.IsLump(kind) && Tiles.LumpSize(kind) == 2;

    static Drawing[] LumpDrawings(ushort kind) => (Tiles.LumpRock(kind), Tiles.LumpSize(kind)) switch
    {
        (0, 0) => OreDrawings.StoneSmall, (0, 1) => OreDrawings.StoneMiddling, (0, _) => OreDrawings.StoneGreat,
        (1, 0) => OreDrawings.MossSmall, (1, 1) => OreDrawings.MossMiddling, (1, _) => OreDrawings.MossGreat,
        (2, 0) => OreDrawings.BasaltSmall, (2, 1) => OreDrawings.BasaltMiddling, (2, _) => OreDrawings.BasaltGreat,
        (3, 0) => OreDrawings.RimstoneSmall, (3, 1) => OreDrawings.RimstoneMiddling, (3, _) => OreDrawings.RimstoneGreat,
        (5, 0) => OreDrawings.CoalSmall, (5, 1) => OreDrawings.CoalMiddling, (5, _) => OreDrawings.CoalGreat,
        (6, 0) => OreDrawings.IronSmall, (6, 1) => OreDrawings.IronMiddling, (6, _) => OreDrawings.IronGreat,
        (7, 0) => OreDrawings.LodeSmall, (7, 1) => OreDrawings.LodeMiddling, (7, _) => OreDrawings.LodeGreat,
        (_, 0) => OreDrawings.EarthSmall, (_, 1) => OreDrawings.EarthMiddling, _ => OreDrawings.EarthGreat,
    };

    static Drawing[] LumpFloors(ushort kind) => (Tiles.OreOf(kind), Tiles.LumpSize(kind)) switch
    {
        (OreOf.Tin, 0) => OreDrawings.TinSmallFloor, (OreOf.Tin, 1) => OreDrawings.TinMiddlingFloor, (OreOf.Tin, _) => OreDrawings.TinGreatFloor,
        (OreOf.Coal, 0) => OreDrawings.CoalSmallFloor, (OreOf.Coal, 1) => OreDrawings.CoalMiddlingFloor, (OreOf.Coal, _) => OreDrawings.CoalGreatFloor,
        (OreOf.Iron, 0) => OreDrawings.IronSmallFloor, (OreOf.Iron, 1) => OreDrawings.IronMiddlingFloor, (OreOf.Iron, _) => OreDrawings.IronGreatFloor,
        (OreOf.Lodestone, 0) => OreDrawings.LodeSmallFloor, (OreOf.Lodestone, 1) => OreDrawings.LodeMiddlingFloor, (OreOf.Lodestone, _) => OreDrawings.LodeGreatFloor,
        (_, 0) => OreDrawings.CopperSmallFloor, (_, 1) => OreDrawings.CopperMiddlingFloor, _ => OreDrawings.CopperGreatFloor,
    };

    static (int X, int Y)[][] LumpStars(ushort kind) => (Tiles.LumpRock(kind), Tiles.LumpSize(kind)) switch
    {
        (0, 0) => OreDrawings.StoneSmallStars, (0, 1) => OreDrawings.StoneMiddlingStars, (0, _) => OreDrawings.StoneGreatStars,
        (1, 0) => OreDrawings.MossSmallStars, (1, 1) => OreDrawings.MossMiddlingStars, (1, _) => OreDrawings.MossGreatStars,
        (2, 0) => OreDrawings.BasaltSmallStars, (2, 1) => OreDrawings.BasaltMiddlingStars, (2, _) => OreDrawings.BasaltGreatStars,
        (3, 0) => OreDrawings.RimstoneSmallStars, (3, 1) => OreDrawings.RimstoneMiddlingStars, (3, _) => OreDrawings.RimstoneGreatStars,
        (5, 0) => OreDrawings.CoalSmallStars, (5, 1) => OreDrawings.CoalMiddlingStars, (5, _) => OreDrawings.CoalGreatStars,
        (6, 0) => OreDrawings.IronSmallStars, (6, 1) => OreDrawings.IronMiddlingStars, (6, _) => OreDrawings.IronGreatStars,
        (7, 0) => OreDrawings.LodeSmallStars, (7, 1) => OreDrawings.LodeMiddlingStars, (7, _) => OreDrawings.LodeGreatStars,
        (_, 0) => OreDrawings.EarthSmallStars, (_, 1) => OreDrawings.EarthMiddlingStars, _ => OreDrawings.EarthGreatStars,
    };

    // Counted once: how many designs a lump of each kind has; for a great one its two halves apart.
    static class Lumps
    {
        public static readonly int[] Designs = [.. Enumerable.Range(0, Tiles.Count).Select(k => Tiles.IsLump((ushort)k) ? LumpDrawings((ushort)k).Length * (IsGreatLump((ushort)k) ? 2 : 1) : k is Tiles.Bellows or Tiles.BellowsAtWork or Tiles.FurnaceLit ? 2 : OfOres((ushort)k) ? 1 : 0)];
        public static readonly int Fires = SmithyDrawings.FurnaceLit.Length, Works = SmithyDrawings.AnvilLit.Length, Breaths = SmithyDrawings.BellowsWest.Length;
    }

    static int OreDesigns(ushort kind) => Lumps.Designs[kind];

    static int OreFrames(ushort kind) => kind == Tiles.FurnaceLit ? Lumps.Fires : kind == Tiles.AnvilLit ? Lumps.Works : kind == Tiles.BellowsAtWork ? Lumps.Breaths : 1;

    /// <summary>Whether a station is one whose picture goes by what stands beside it (decision 0203): a bellows turns its spout to its furnace, and a furnace that is blown burns white.</summary>
    static bool BySmithy(ushort kind) => kind is Tiles.Bellows or Tiles.BellowsAtWork or Tiles.FurnaceLit;

    static int SmithyShapeAt(World world, ushort kind, int x, int y)
    {
        ushort At(int dx, int dy) => world.GetTile(TileLayer.Object, x + dx, y + dy);
        if (kind == Tiles.FurnaceLit) return At(-1, 0) == Tiles.BellowsAtWork || At(1, 0) == Tiles.BellowsAtWork || At(0, -1) == Tiles.BellowsAtWork || At(0, 1) == Tiles.BellowsAtWork ? 1 : 0;
        static bool Burns(ushort tile) => tile is Tiles.Furnace or Tiles.FurnaceLit;
        return Burns(At(1, 0)) && !Burns(At(-1, 0)) ? 1 : 0;
    }

    /// <summary>The number of the picture of a great lump at one of its two tiles: its design by the place of its west tile, and which half this is.</summary>
    static int GreatLumpAt(World world, ushort kind, int x, int y)
    {
        int east = Tiles.PartOf(kind, world.GetState(TileLayer.Object, x, y)).East;
        return 2 * Hash.Below(x - east, y, 0xD367, LumpDrawings(kind).Length) + east;
    }

    /// <summary>
    /// Where a star may stand on what a tile shows (WorldRenderer.Ores.cs), from the pixel its foot is on: on the light place of each of a lump's rounds. For a great one all of it, from the west half; the east half has none of its own.
    /// </summary>
    public static ReadOnlySpan<(int X, int Y)> StarsOf(ushort kind, int picture)
    {
        if (!Tiles.IsLump(kind)) return [];
        if (!IsGreatLump(kind)) return LumpStars(kind)[picture];
        return picture % 2 == 0 ? LumpStars(kind)[picture / 2] : [];
    }

    // A shadow in the dark of the floor a lump stands on.
    static Rgba LumpShade(ushort kind) => Tiles.LumpRock(kind) switch { 0 => ShadePlum, 1 => Rgba.Hex("#141a10"), 2 => Rgba.Hex("#15151d"), 3 or 5 => RimShade, 6 or 7 => Rgba.Hex("#131829"), _ => Rgba.Hex("#24121c") };

    static Picture OrePicture(ushort kind, int design, int frame)
    {
        if (!Tiles.IsLump(kind))
        {
            Drawing drawn = kind switch
            {
                Tiles.Furnace => SmithyDrawings.Furnace[0], Tiles.FurnaceLit => (design == 1 ? SmithyDrawings.FurnaceWhite : SmithyDrawings.FurnaceLit)[frame], Tiles.Anvil => SmithyDrawings.Anvil[0], Tiles.AnvilLit => SmithyDrawings.AnvilLit[frame],
                Tiles.GemBench => SmithyDrawings.GemBench[0], _ => (design == 1 ? SmithyDrawings.BellowsEast : SmithyDrawings.BellowsWest)[frame],
            };
            PixelCanvas stands = drawn.Colour();
            return new Picture(stands, drawn.OriginX, drawn.OriginY, drawn.Shining()) { Cast = Cast(stands, 0, ShadePlum) };
        }
        bool great = IsGreatLump(kind);
        Drawing lump = LumpDrawings(kind)[great ? design / 2 : design], floor = LumpFloors(kind)[great ? design / 2 : design];
        // On one sheet, so that what is broken in the floor lies all round its foot.
        int left = Math.Max(lump.OriginX, floor.OriginX), up = Math.Max(lump.OriginY, floor.OriginY), wide = left + Math.Max(lump.Width - lump.OriginX, floor.Width - floor.OriginX), high = up + Math.Max(lump.Height - lump.OriginY, floor.Height - floor.OriginY);
        PixelCanvas colour = Placed(lump.Colour(), wide, high, left - lump.OriginX, up - lump.OriginY), cast = Cast(colour, 0, LumpShade(kind)), ground = new(wide, high), broken = floor.Colour();
        for (int y = 0; y < broken.Height; y++)
            for (int x = 0; x < broken.Width; x++)
                if (Relief(broken.GetPixel(x, y)) is { A: > 0 } tone) ground.SetPixel(left - floor.OriginX + x, up - floor.OriginY + y, tone);
        if (!great) return new Picture(colour, left, up) { Ground = ground, Cast = cast };
        // Its foot is where its two tiles meet, and there it is cut.
        bool west = design % 2 == 0;
        int from = west ? 0 : left, across = west ? left : wide - left;
        return new Picture(Crop(colour, from, across), west ? left - Look.TS / 2 : Look.TS / 2, up) { Ground = Crop(ground, from, across), Cast = Crop(cast, from, west ? across : cast.Width - left) };
    }
}
