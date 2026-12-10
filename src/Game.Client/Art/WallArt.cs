// Walls (engine guide §5.5, §6). A wall is one picture, a tile wide and a tile and WallH tall: its top face
// over its front face. It is painted like any block: 16 designs to a kind, chosen by a hash of its place, and
// in the way its neighbours call for. Where a side is open the top has a rim (lit to the north and west, where
// the light comes from, and dark to the east), and its outer corners are rounded off. The front face is there
// only when the tile to the south is open.
//
// Everything that stands has hard edges: each pixel of a wall is wholly there or wholly not.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class WallArt
{
    const int TS = Look.TS;

    public const int Designs = 16;

    /// <summary>Which neighbours are open (not walls), as bits. A corner counts only when both sides next to it are walls.</summary>
    [Flags]
    public enum Open
    {
        None = 0,
        North = 1,
        East = 2,
        South = 4,
        West = 8,
        NorthEast = 16,
        SouthEast = 32,
        SouthWest = 64,
        NorthWest = 128,
    }

    public static int DesignAt(int x, int y) => Hash.Below(x, y, 0x3A11, Designs);

    /// <summary>The same facts with the corners that cannot show dropped, so that equal pictures share a key.</summary>
    public static Open Normalise(Open open)
    {
        if ((open & (Open.North | Open.East)) != 0) open &= ~Open.NorthEast;
        if ((open & (Open.South | Open.East)) != 0) open &= ~Open.SouthEast;
        if ((open & (Open.South | Open.West)) != 0) open &= ~Open.SouthWest;
        if ((open & (Open.North | Open.West)) != 0) open &= ~Open.NorthWest;
        return open;
    }

    /// <summary>One wall: its top in the first 16 rows and, if the south is open, its front face in the WallH rows below.</summary>
    public static PixelCanvas Paint(ushort kind, int design, Open open)
    {
        Rgba[] ramp = kind switch
        {
            Tiles.EarthWall => Palette.Earth,
            Tiles.StoneWall => Palette.Stone,
            _ => throw new ArgumentException($"There is no picture for the wall '{Tiles.Of(kind).Name}'."),
        };
        bool earth = kind == Tiles.EarthWall;
        var random = new Mulberry32(Hash.Mix(kind * 104729 + 5, design));
        var wall = new PixelCanvas(TS, TS + Look.WallH);

        // The top.
        Rgba top = earth ? Palette.Between(ramp[3], ramp[4], 0.10) : Palette.Between(ramp[2], ramp[3], 0.70);
        Rgba topDark = earth ? Palette.Between(ramp[2], ramp[3], 0.60) : Palette.Between(ramp[2], ramp[3], 0.25);
        Rgba topLight = earth ? Palette.Between(ramp[3], ramp[4], 0.55) : Palette.Between(ramp[3], ramp[4], 0.35);
        Rgba rimLit = earth ? Palette.Between(ramp[4], ramp[5], 0.20) : Palette.Between(ramp[3], ramp[4], 0.85);
        Rgba rimDark = earth ? Palette.Between(ramp[1], ramp[2], 0.70) : ramp[1];
        wall.FillRect(0, 0, TS, TS, top);
        for (int i = 0; i < 4; i++) Blot(wall, random, topDark, earth ? 4 + random.Below(5) : 4 + random.Below(5));
        for (int i = 0; i < 2; i++) Blot(wall, random, topLight, 2 + random.Below(4));
        if (!earth && design % 5 == 0) Nick(wall, random, Palette.Between(ramp[1], ramp[2], 0.5));
        if (earth && design % 6 == 2)
        {
            Rgba[] s = Palette.Stone;
            Sprites.Stamp(wall, ["lm", "md"], new Pal { { 'l', s[3] }, { 'm', s[2] }, { 'd', ramp[2] } }, 4 + random.Below(8), 4 + random.Below(8));
        }

        bool n = open.HasFlag(Open.North), e = open.HasFlag(Open.East), s2 = open.HasFlag(Open.South), w = open.HasFlag(Open.West);
        for (int i = 0; i < TS; i++)
        {
            if (e) wall.SetPixel(TS - 1, i, rimDark);
            if (n) wall.SetPixel(i, 0, rimLit);
            if (w) wall.SetPixel(0, i, rimLit);
            if (s2) wall.SetPixel(i, TS - 1, topLight); // the lip, where the top turns over into the face
        }
        // Inner corners: the neighbour across the corner is open while both sides are walls.
        if (open.HasFlag(Open.NorthWest)) wall.SetPixel(0, 0, rimLit);
        if (open.HasFlag(Open.NorthEast)) wall.SetPixel(TS - 1, 0, rimDark);
        if (open.HasFlag(Open.SouthEast)) wall.SetPixel(TS - 1, TS - 1, rimDark);
        if (open.HasFlag(Open.SouthWest)) wall.SetPixel(0, TS - 1, topLight);

        // The front face.
        if (s2)
        {
            Rgba face = earth ? Palette.Between(ramp[1], ramp[2], 0.80) : Palette.Between(ramp[1], ramp[2], 0.45);
            Rgba faceDark = earth ? Palette.Between(ramp[0], ramp[1], 0.90) : Palette.Between(ramp[0], ramp[1], 0.75);
            Rgba faceLight = earth ? Palette.Between(ramp[2], ramp[3], 0.30) : Palette.Between(ramp[2], ramp[3], 0.10);
            wall.FillRect(0, TS, TS, Look.WallH, face);
            if (!earth)
            {
                // Stone lies in courses: a broken line across, at a height of its own.
                int course = TS + 3 + random.Below(Look.WallH - 6);
                for (int x = 0; x < TS; x++)
                    if (!random.Chance(0.22)) wall.SetPixel(x, course, faceDark);
            }
            for (int x = 0; x < TS; x++)
            {
                // A few streaks running down, a few pixels long, that begin at different heights.
                if (random.Chance(earth ? 0.30 : 0.16))
                {
                    int from = 1 + random.Below(Look.WallH - 3), length = 2 + random.Below(earth ? 4 : 3);
                    for (int y = from; y < Math.Min(Look.WallH - 1, from + length); y++) wall.SetPixel(x, TS + y, faceDark);
                }
                else if (random.Chance(0.12))
                {
                    wall.SetPixel(x, TS + 1 + random.Below(Look.WallH - 4), faceLight);
                }
                wall.SetPixel(x, TS + Look.WallH - 1, faceDark); // the foot, in its own shadow
            }
            if (w)
                for (int y = 0; y < Look.WallH; y++) wall.SetPixel(0, TS + y, faceLight);
            if (e)
                for (int y = 0; y < Look.WallH; y++) wall.SetPixel(TS - 1, TS + y, faceDark);
        }

        // Outer corners are rounded off: a pixel cut away shows the ground behind.
        if (n && w) Cut(wall, 0, 0, rimLit);
        if (n && e) Cut(wall, TS - 1, 0, rimDark, -1);
        if (s2 && w) wall.ClearRect(0, TS + Look.WallH - 1, 1, 1);
        if (s2 && e) wall.ClearRect(TS - 1, TS + Look.WallH - 1, 1, 1);
        return wall;
    }

    // Cuts the corner pixel away and carries the rim round the two pixels beside it.
    static void Cut(PixelCanvas wall, int x, int y, Rgba rim, int inward = 1)
    {
        wall.ClearRect(x, y, 1, 1);
        wall.SetPixel(x + inward, y + 1, rim);
    }

    static void Blot(PixelCanvas wall, Mulberry32 random, Rgba colour, int steps)
    {
        int x = 2 + random.Below(12), y = 2 + random.Below(12);
        for (int i = 0; i < steps; i++)
        {
            wall.SetPixel(x, y, colour);
            if (random.Chance(0.5)) x = Math.Clamp(x + (random.Chance(0.5) ? 1 : -1), 2, 13);
            else y = Math.Clamp(y + (random.Chance(0.5) ? 1 : -1), 2, 13);
        }
    }

    // A short crooked crack in a stone top.
    static void Nick(PixelCanvas wall, Mulberry32 random, Rgba dark)
    {
        int x = 3 + random.Below(8), y = 3 + random.Below(8);
        for (int i = 0, n = 3 + random.Below(3); i < n; i++)
        {
            wall.SetPixel(x, y, dark);
            if (random.Chance(0.5)) x = Math.Min(13, x + 1);
            else y = Math.Min(13, y + 1);
        }
    }
}
