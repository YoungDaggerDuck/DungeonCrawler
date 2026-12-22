// Light moving on clear water (decision 0108, the owner's A3 in tools/mockups/look_water_alive.py): ripples, short lit
// strokes over a pixel of shade that drift with the breeze and wink in and out, and glints, a pixel of white for a moment,
// now and then a small cross. All by the clock and each tile's place alone, looping every Period seconds; never within
// TerrainPainter.ShoreKeep pixels of the shore, so the rim stays still (the owner: "remove the animation around the very
// edges"). The baker lists a chunk's tiles of clear water (BakedChunk.ClearWater); WorldRenderer draws these on the ground,
// before the light, and a still can paint them over an overview (PaintOver). It makes nothing as it draws.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

/// <summary>A pixel of a tile of water, counted in the tile, and its colour.</summary>
public readonly record struct WaterPixel(int X, int Y, Rgba Colour);

public static class Ripples
{
    const int TS = World.TS;

    /// <summary>How long the water's movement takes to come round again, in seconds.</summary>
    public const double Period = 5.28;

    /// <summary>The most pixels one tile's ripples and glint paint at once.</summary>
    public const int Most = 32;

    /// <summary>
    /// The pixels of the tile (tx, ty) of clear water that its ripples and glint light at `clock` seconds, written into
    /// `into` (at least Most long); how many. `edges` are the tiles round it that are not water (TerrainPainter.Edges).
    /// </summary>
    public static int At(ClearLook clear, int tx, int ty, int edges, double clock, Span<WaterPixel> into)
    {
        double t = clock / Period;
        t -= Math.Floor(t);
        double turn = 2 * Math.PI * t;
        int n = 0;
        // Ripples: two rows of a tile, eight pixels apart, each with a stroke more often than not.
        for (int row = 0; row < 2; row++)
        {
            int salt = 0x41B0 + row * 8;
            if (Hash.Below(tx, ty, salt, 100) >= 55) continue;
            double phase = Hash.Below(tx, ty, salt + 1, 1000) / 1000.0;
            if (Math.Sin(turn * 2 + phase * 12) <= -0.1) continue;
            int y = 2 + row * 8 + Hash.Below(tx, ty, salt + 2, 3);
            int x0 = (Hash.Below(tx, ty, salt + 3, TS) + (int)(TS * t)) % TS;
            int length = 3 + Hash.Below(tx, ty, salt + 4, 3);
            Rgba under = edges == 0 ? clear.Ramp[0] : clear.Ramp[2];
            for (int j = 0; j < length; j++)
            {
                int x = x0 + j;
                if (!TerrainPainter.Keeps(edges, x, y, x, y + 1)) continue;
                bool middle = j > 0 && j < length - 1;
                into[n++] = new WaterPixel(x, y, middle ? clear.Ripple : clear.RippleEnd);
                if (middle) into[n++] = new WaterPixel(x, y + 1, under);
            }
        }
        // A glint: one tile in six has a place for one, lit for a moment three times a turn.
        if (Hash.Below(tx, ty, 0x41C0, 6) == 0)
        {
            int gx = 1 + Hash.Below(tx, ty, 0x41C1, TS - 2), gy = 1 + Hash.Below(tx, ty, 0x41C2, TS - 2);
            double p = t * 3 + Hash.Below(tx, ty, 0x41C3, 1000) / 1000.0;
            p -= Math.Floor(p);
            if (p < 0.06 && TerrainPainter.Keeps(edges, gx - 1, gy - 1, gx + 1, gy + 1))
            {
                into[n++] = new WaterPixel(gx, gy, clear.Glint);
                if (p < 0.03 && Hash.Below(tx, ty, 0x41C4, 3) == 0)
                {
                    into[n++] = new WaterPixel(gx - 1, gy, clear.GlintArm);
                    into[n++] = new WaterPixel(gx + 1, gy, clear.GlintArm);
                    into[n++] = new WaterPixel(gx, gy - 1, clear.GlintArm);
                    into[n++] = new WaterPixel(gx, gy + 1, clear.GlintArm);
                }
            }
        }
        return n;
    }

    /// <summary>The clear look of the ground of (tx, ty), if it is clear water with no wall on it.</summary>
    public static ClearLook? ClearAt(World world, int tx, int ty)
    {
        if (world.GetTile(TileLayer.Wall, tx, ty) != Tiles.None) return null;
        ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
        return ground == Tiles.None ? null : TerrainLooks.Ground(ground).Water?.Clear;
    }

    /// <summary>
    /// Paints the water's movement at `clock` over an overview's picture of the tiles from (tx, ty), `wide` by `high`,
    /// whose first TopRise rows are above them (Overview.Paint): a still of the water as the game shows it then.
    /// </summary>
    public static void PaintOver(World world, PixelCanvas picture, int tx, int ty, int wide, int high, double clock)
    {
        Span<WaterPixel> lit = stackalloc WaterPixel[Most];
        for (int y = ty; y < ty + high; y++)
            for (int x = tx; x < tx + wide; x++)
            {
                if (ClearAt(world, x, y) is not { } clear) continue;
                int n = At(clear, x, y, TerrainPainter.Edges(world, x, y), clock, lit);
                for (int k = 0; k < n; k++)
                    picture.SetPixel((x - tx) * TS + lit[k].X, (y - ty) * TS + lit[k].Y + Look.TopRise, lit[k].Colour);
            }
    }
}
