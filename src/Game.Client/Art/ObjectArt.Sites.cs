// What stands at the sites (decision 0213; ObjectArt.cs is the hub; the drawings are SiteDrawings.g.cs, written by tools/mockups/export_sites.py from sites.py). What moves there is in Rendering/Scene.Sites*.cs.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    static bool OfSites(ushort kind) => kind is >= Tiles.GreatGlowcap and <= Tiles.LastSite && kind is not (Tiles.HotSpring or Tiles.BlindWater or Tiles.HotSand);

    // The shell of a geode is the rock of the deep with crystals in it, to look at.
    static ushort AsCrystalWall(ushort kind) => (ushort)(kind - Tiles.GeodeWallFirst + Tiles.CrystalWallFirst);

    static Drawing[] SiteDrawingsOf(ushort kind) => kind switch
    {
        Tiles.GreatGlowcap => PropDrawings.GreatGlowcaps, Tiles.GreatGlowcapDark => PropDrawings.GreatGlowcapsDark, Tiles.FirePoppy => SiteDrawings.FirePoppies, Tiles.FirePoppyShut => SiteDrawings.FirePoppiesShut,
        Tiles.Hive => SiteDrawings.Hives, _ => SiteDrawings.HivesEmpty,
    };

    // Counted once: the drawings are made anew each time they are asked for.
    static class SiteCounts
    {
        public static readonly int[] Of = [.. Enumerable.Range(0, Tiles.Count).Select(k => !OfSites((ushort)k) ? 0 : Tiles.OfHues((ushort)k, Tiles.GeodeWallFirst) ? HollowDesigns(AsCrystalWall((ushort)k)) : SiteDrawingsOf((ushort)k).Length * (OffItsMiddle((ushort)k) ? Strayed.Length : 1))];
    }

    // Fire poppies stand anywhere in their tile, and never in rows: how far from its middle, across and up, in pixels.
    static bool OffItsMiddle(ushort kind) => kind is Tiles.FirePoppy or Tiles.FirePoppyShut;
    static readonly (int X, int Y)[] Strayed = [(0, 0), (-3, 1), (3, 0), (-2, 5), (3, 4), (0, 3), (-4, 3), (4, 6)];

    static int SiteDesigns(ushort kind) => SiteCounts.Of[kind];

    static Picture SitePicture(ushort kind, int design, int frame)
    {
        if (Tiles.OfHues(kind, Tiles.GeodeWallFirst)) return HollowPicture(AsCrystalWall(kind), design);
        Drawing[] all = SiteDrawingsOf(kind);
        Drawing drawn = all[design % all.Length];
        (int aside, int up) = OffItsMiddle(kind) ? Strayed[design / all.Length] : (0, 0);
        PixelCanvas colour = drawn.Colour();
        return new Picture(colour, drawn.OriginX - aside, drawn.OriginY + up, drawn.Shining()) { Cast = Cast(colour, kind is Tiles.GreatGlowcap or Tiles.GreatGlowcapDark ? 9 : 0, ShadePlum) };
    }

    // The glow in the air round what shines there.
    static (int Radius, Rgba Colour) SiteHalo(ushort kind) => kind switch
    {
        Tiles.GreatGlowcap => (64, new Rgba(22, 74, 72)),
        Tiles.FirePoppy => (10, new Rgba(120, 62, 20)),
        _ when Tiles.OfHues(kind, Tiles.GeodeWallFirst) => HollowHalo(AsCrystalWall(kind)),
        _ => (8, new Rgba(20, 20, 20)),
    };
}
