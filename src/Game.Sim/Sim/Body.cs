// A body: a box on the ground, in art pixels, with a speed (engine guide §8.4). The box is the feet, smaller
// than the picture. (X, Y) is its middle.
//
// One line moves everything. With top = push / drag, each tick
//     v = top + (v − top) · exp(−drag · dt)
// and then the body moves by v · dt, one axis at a time. On meeting something that blocks, it is put against
// that tile's edge and stopped on that axis. Walking is a push towards where the walker wants to go; a
// knock-back is added to the speed once and dies away with the drag.
//
// A move longer than half a tile is split, so nothing passes through a wall however fast it goes.

using Engine;
using Game.Worlds;

namespace Game.Sim;

public struct Body
{
    /// <summary>The drag most things have, a second: a knock-back has died away in about a third of a second.</summary>
    public const double Drag = 10;

    /// <summary>The middle of the box, on the ground, in art pixels.</summary>
    public double X, Y;

    /// <summary>Its speed, in art pixels a second.</summary>
    public double VX, VY;

    /// <summary>Half the box's width and half its depth.</summary>
    public double HalfW, HalfH;

    /// <summary>
    /// The layers of what stops feet that do not stop this body: none for most. (A thing that flies would
    /// cross edges.) Kept this way round so that a body made with nothing said is stopped by everything.
    /// </summary>
    public Layers Crosses;

    /// <summary>The layers that stop it: walls, low things and edges, less what it crosses.</summary>
    public readonly Layers Stops => Layers.Feet & ~Crosses;

    const double Skin = 0.001; // how far from an edge a stopped body is put, so that it is clearly on its own side

    /// <summary>True where feet cannot be: a wall, an object that blocks, a pit, or outside the world.</summary>
    public static bool Blocked(World world, int tx, int ty) => (Collision.At(world, tx, ty) & Layers.Feet) != 0;

    /// <summary>True if the box, with its middle at (x, y), lies over any tile that blocks.</summary>
    public readonly bool Overlaps(World world, double x, double y)
    {
        int tx0 = Num.FloorToInt((x - HalfW) / World.TS), tx1 = Num.FloorToInt((x + HalfW - Skin) / World.TS);
        int ty0 = Num.FloorToInt((y - HalfH) / World.TS), ty1 = Num.FloorToInt((y + HalfH - Skin) / World.TS);
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
                if ((Collision.At(world, tx, ty) & Stops) != 0) return true;
        return false;
    }

    /// <summary>True if the box lies over any part of a tile.</summary>
    public readonly bool Covers(int tx, int ty) =>
        X + HalfW > tx * World.TS && X - HalfW < (tx + 1) * World.TS && Y + HalfH > ty * World.TS && Y - HalfH < (ty + 1) * World.TS;

    /// <summary>One tick: the speed eases towards push / drag, then the body moves, stopping against whatever blocks.</summary>
    public void Step(World world, double pushX, double pushY, double drag, double dt)
    {
        double keep = StableMath.Exp(-drag * dt), topX = pushX / drag, topY = pushY / drag;
        VX = topX + (VX - topX) * keep;
        VY = topY + (VY - topY) * keep;
        Move(world, VX * dt, VY * dt);
    }

    /// <summary>Moves by (dx, dy), one axis at a time, in pieces of half a tile at most.</summary>
    public void Move(World world, double dx, double dy)
    {
        const double piece = World.TS / 2.0;
        int pieces = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(dx), Math.Abs(dy)) / piece));
        for (int i = 0; i < pieces; i++)
        {
            MoveAcross(world, dx / pieces);
            MoveDown(world, dy / pieces);
        }
    }

    void MoveAcross(World world, double dx)
    {
        if (dx == 0) return;
        double to = X + dx;
        if (!Overlaps(world, to, Y))
        {
            X = to;
            return;
        }
        // Put against the edge of the tile that the leading side would have entered.
        if (dx > 0) X = Num.FloorToInt((to + HalfW) / World.TS) * World.TS - HalfW - Skin;
        else X = (Num.FloorToInt((to - HalfW) / World.TS) + 1) * World.TS + HalfW + Skin;
        VX = 0;
    }

    void MoveDown(World world, double dy)
    {
        if (dy == 0) return;
        double to = Y + dy;
        if (!Overlaps(world, X, to))
        {
            Y = to;
            return;
        }
        if (dy > 0) Y = Num.FloorToInt((to + HalfH) / World.TS) * World.TS - HalfH - Skin;
        else Y = (Num.FloorToInt((to - HalfH) / World.TS) + 1) * World.TS + HalfH + Skin;
        VY = 0;
    }
}
