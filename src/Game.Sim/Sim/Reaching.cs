// What a tool gets at from where one stands (decision 0248): what one points at, if any of it can be seen from the middle of the feet, a block by one of the sides it turns to them, a thing on the floor by itself; and if none of it can, the first block on the way to it.
// The owner, 31 December 2026: "Can mine block behind other blocks? Dont!"

using Engine;
using Game.Worlds;

namespace Game.Sim;

public static class Reaching
{
    // Where along a side it is looked for: its middle, and near either end; and how far off the side, in art pixels.
    static readonly double[] Along = [0.5, 0.12, 0.88];
    const double Off = 0.5;

    /// <summary>The tile that is struck by whoever stands at a place and aims at a point of a tile: that tile, or, if none of it can be seen, the first block in the way of it.</summary>
    public static (int X, int Y) First(World world, double x, double y, int tx, int ty, double aimX, double aimY)
    {
        if (Seen(world, x, y, tx, ty)) return (tx, ty);
        // Along the line to where they point, or to the tile's middle if that is not on it.
        const int ts = World.TS;
        bool on = Num.FloorToInt(aimX / ts) == tx && Num.FloorToInt(aimY / ts) == ty;
        double dx = (on ? aimX : (tx + 0.5) * ts) - x, dy = (on ? aimY : (ty + 0.5) * ts) - y;
        int atX = Num.FloorToInt(x / ts), atY = Num.FloorToInt(y / ts), stepX = dx > 0 ? 1 : -1, stepY = dy > 0 ? 1 : -1;
        double eachX = dx == 0 ? double.PositiveInfinity : Math.Abs(ts / dx), eachY = dy == 0 ? double.PositiveInfinity : Math.Abs(ts / dy);
        double nextX = dx == 0 ? double.PositiveInfinity : (dx > 0 ? (atX + 1) * ts - x : x - atX * ts) / Math.Abs(dx);
        double nextY = dy == 0 ? double.PositiveInfinity : (dy > 0 ? (atY + 1) * ts - y : y - atY * ts) / Math.Abs(dy);
        while ((atX, atY) != (tx, ty) && Math.Min(nextX, nextY) <= 1)
        {
            if (nextX < nextY) (atX, nextX) = (atX + stepX, nextX + eachX);
            else (atY, nextY) = (atY + stepY, nextY + eachY);
            if ((Collision.At(world, atX, atY) & Layers.Terrain) != 0) return (atX, atY);
        }
        return (tx, ty);
    }

    /// <summary>True if any of a tile can be seen from a place, over all that is low.</summary>
    public static bool Seen(World world, double x, double y, int tx, int ty)
    {
        const int ts = World.TS;
        double left = tx * ts, top = ty * ts;
        if (Num.FloorToInt(x / ts) == tx && Num.FloorToInt(y / ts) == ty) return true;
        if ((Collision.At(world, tx, ty) & Layers.Terrain) == 0)
        {
            foreach (double u in Along)
                foreach (double v in Along)
                    if (Collision.Clear(world, x, y, left + u * ts, top + v * ts)) return true;
            return false;
        }
        foreach (double u in Along)
        {
            if (x < left && Collision.Clear(world, x, y, left - Off, top + u * ts)) return true;
            if (x > left + ts && Collision.Clear(world, x, y, left + ts + Off, top + u * ts)) return true;
            if (y < top && Collision.Clear(world, x, y, left + u * ts, top - Off)) return true;
            if (y > top + ts && Collision.Clear(world, x, y, left + u * ts, top + ts + Off)) return true;
        }
        return false;
    }
}
