// The ground: what a tile of each kind of ground looks like, and what its neighbours do to it (engine guide §6,
// "Blocks"). Each kind has 16 designs, and a tile takes one by a hash of its place, so the ground never repeats.
//
//   Paint(kind, design)    one tile, 16 x 16, on its own
//   PaintEdges(...)        onto a tile already painted in a chunk's picture: the shadow a wall casts on the
//                          ground beside it, the lip of a pit, and a higher-ranking ground reaching in
//
// The light comes from the upper left, so a wall shades the ground south and east of it.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class GroundArt
{
    const int TS = Look.TS;

    /// <summary>How many designs each kind of ground has.</summary>
    public const int Designs = 16;

    /// <summary>The design a tile takes, from its place.</summary>
    public static int DesignAt(int x, int y) => Hash.Below(x, y, 0x6A0D, Designs);

    /// <summary>One tile of a kind of ground in one of its designs.</summary>
    public static PixelCanvas Paint(ushort kind, int design)
    {
        var tile = new PixelCanvas(TS, TS);
        var random = new Mulberry32(Hash.Mix(kind * 7919 + 17, design));
        switch (kind)
        {
            case Tiles.EarthGround:
                Earth(tile, random, design);
                break;
            case Tiles.StoneGround:
                Stone(tile, random, design);
                break;
            default:
                throw new ArgumentException($"There is no picture for the ground '{Tiles.Of(kind).Name}'.");
        }
        return tile;
    }

    static void Earth(PixelCanvas tile, Mulberry32 random, int design)
    {
        Rgba[] e = Palette.Earth;
        Rgba ground = Palette.Between(e[1], e[2], 0.72), dark = Palette.Between(e[1], e[2], 0.30), light = Palette.Between(e[2], e[3], 0.35);
        tile.Fill(ground);
        for (int i = 0; i < 3; i++) Patch(tile, random, dark, 4 + random.Below(6));
        for (int i = 0; i < 2; i++) Patch(tile, random, light, 2 + random.Below(3));
        tile.SetPixel(1 + random.Below(14), 1 + random.Below(14), e[1]);

        Rgba[] s = Palette.Stone;
        var pebble = new Pal { { 'l', s[3] }, { 'm', s[2] }, { 'd', Palette.Between(e[0], e[1], 0.6) } };
        // Most tiles are plain earth. A few of the sixteen carry a stone or a crack, so that they are finds.
        switch (design)
        {
            case 3:
                Sprites.Stamp(tile, ["lm", "md", ".d"], pebble, 3 + random.Below(9), 3 + random.Below(9));
                break;
            case 9:
                Sprites.Stamp(tile, [".lm", "lmm", ".dd"], pebble, 2 + random.Below(9), 2 + random.Below(9));
                break;
            case 5 or 12:
                Crack(tile, random, e[1]);
                break;
            case 14:
                Sprites.Stamp(tile, ["l", "d"], pebble, 2 + random.Below(12), 2 + random.Below(12));
                break;
        }
    }

    static void Stone(PixelCanvas tile, Mulberry32 random, int design)
    {
        Rgba[] s = Palette.Stone;
        Rgba ground = Palette.Between(s[1], s[2], 0.55), dark = Palette.Between(s[0], s[1], 0.85), light = Palette.Between(s[2], s[3], 0.25);
        tile.Fill(ground);
        for (int i = 0; i < 3; i++) Patch(tile, random, dark, 5 + random.Below(6));
        for (int i = 0; i < 3; i++) Patch(tile, random, light, 3 + random.Below(4));
        tile.SetPixel(1 + random.Below(14), 1 + random.Below(14), s[3]);
        if (design % 4 == 1) Crack(tile, random, s[0]);
        if (design % 8 == 6) Crack(tile, random, s[0]);
    }

    // A small soft-edged blot: a walk of a few steps from somewhere in the tile.
    static void Patch(PixelCanvas tile, Mulberry32 random, Rgba colour, int steps)
    {
        int x = 2 + random.Below(12), y = 2 + random.Below(12);
        for (int i = 0; i < steps; i++)
        {
            tile.SetPixel(x, y, colour);
            if (random.Chance(0.5)) x = Math.Clamp(x + (random.Chance(0.5) ? 1 : -1), 1, 14);
            else y = Math.Clamp(y + (random.Chance(0.5) ? 1 : -1), 1, 14);
        }
    }

    // A short crooked line.
    static void Crack(PixelCanvas tile, Mulberry32 random, Rgba colour)
    {
        int x = 3 + random.Below(8), y = 3 + random.Below(6);
        int lean = random.Chance(0.5) ? 1 : -1;
        for (int i = 0, n = 4 + random.Below(4); i < n; i++)
        {
            tile.SetPixel(x, y, colour);
            y = Math.Min(14, y + 1);
            if (random.Chance(0.6)) x = Math.Clamp(x + lean, 1, 14);
        }
    }

    /// <summary>What lies round a tile of ground, as far as its picture cares.</summary>
    public struct Around
    {
        /// <summary>Walls to the north, to the west, and to the north-west.</summary>
        public bool WallNorth, WallWest, WallNorthWest;

        /// <summary>No ground at all (a pit) to the north, east, south and west.</summary>
        public bool PitNorth, PitEast, PitSouth, PitWest;

        /// <summary>A ground that ranks higher than this one to the north, east, south and west; otherwise none.</summary>
        public ushort HigherNorth, HigherEast, HigherSouth, HigherWest;
    }

    /// <summary>
    /// Paints what a tile's neighbours do to it, onto a tile already painted at (px, py) of a larger picture.
    /// (tx, ty) is the tile's place in the world: it seeds the ragged edges, so they are the same every time.
    /// `tileOf` gives the picture of a kind of ground at a place, for the ground that reaches in.
    /// </summary>
    public static void PaintEdges(PixelCanvas into, int px, int py, int tx, int ty, in Around around, Func<ushort, int, int, PixelCanvas> tileOf)
    {
        // A higher-ranking ground reaches a ragged pixel or three into this one, carrying its own texture.
        Reach(into, px, py, tx, ty, around.HigherNorth, 0, tileOf);
        Reach(into, px, py, tx, ty, around.HigherEast, 1, tileOf);
        Reach(into, px, py, tx, ty, around.HigherSouth, 2, tileOf);
        Reach(into, px, py, tx, ty, around.HigherWest, 3, tileOf);

        // The lip of a pit: the ground's rim darkens where it drops away.
        for (int i = 0; i < TS; i++)
        {
            if (around.PitNorth) Shade(into, px + i, py, 150);
            if (around.PitSouth)
            {
                Shade(into, px + i, py + TS - 1, 110);
                Shade(into, px + i, py + TS - 2, 190);
            }
            if (around.PitWest) Shade(into, px, py + i, 150);
            if (around.PitEast)
            {
                Shade(into, px + TS - 1, py + i, 120);
                Shade(into, px + TS - 2, py + i, 200);
            }
        }

        // The shadow of a wall on the ground south and east of it, fading over a few pixels.
        for (int j = 0; j < TS; j++)
        {
            for (int i = 0; i < TS; i++)
            {
                int strength = 256;
                if (around.WallNorth) strength = Math.Min(strength, FromEdge(j, tx * TS + i, ty * TS + j));
                if (around.WallWest) strength = Math.Min(strength, FromEdge(i, tx * TS + i, ty * TS + j));
                if (around.WallNorthWest && !around.WallNorth && !around.WallWest && i + j < 3) strength = Math.Min(strength, i + j < 2 ? 185 : 222);
                if (strength < 256) Shade(into, px + i, py + j, strength);
            }
        }

        // How dark the shadow is `distance` pixels from the wall: three solid steps, then a broken fourth.
        static int FromEdge(int distance, int worldX, int worldY) => distance switch
        {
            0 => 150,
            1 => 176,
            2 => 204,
            3 => Hash.Below(worldX, worldY, 0x5AD0, 2) == 0 ? 228 : 256,
            _ => 256,
        };
    }

    static void Reach(PixelCanvas into, int px, int py, int tx, int ty, ushort kind, int side, Func<ushort, int, int, PixelCanvas> tileOf)
    {
        if (kind == Tiles.None) return;
        // The neighbour's own tile, so that what reaches in carries on its texture.
        int nx = tx + (side == 1 ? 1 : side == 3 ? -1 : 0), ny = ty + (side == 0 ? -1 : side == 2 ? 1 : 0);
        PixelCanvas neighbour = tileOf(kind, nx, ny);
        for (int along = 0; along < TS; along++)
        {
            // The depth changes every two pixels along the edge, which keeps the rim chunky and not noisy.
            int depth = 1 + Hash.Below(tx * 4 + side, ty * 8 + along / 2, 0x4EAC, 3);
            for (int d = 0; d < depth; d++)
            {
                (int x, int y) = side switch
                {
                    0 => (along, d),
                    1 => (TS - 1 - d, along),
                    2 => (along, TS - 1 - d),
                    _ => (d, along),
                };
                into.SetPixel(px + x, py + y, neighbour.GetPixel(x, y));
            }
        }
    }

    // Darkens one pixel: 256 leaves it, less is darker. The shade leans to indigo, as every dark here does.
    static void Shade(PixelCanvas into, int x, int y, int strength)
    {
        if (into.GetPacked(x, y) == 0) return;
        int warm = strength, cold = Math.Min(256, strength + (256 - strength) / 5);
        into.SetPixel(x, y, into.GetPixel(x, y).Scaled(warm, warm - (256 - strength) / 12, cold));
    }
}
