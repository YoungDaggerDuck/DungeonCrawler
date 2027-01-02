// The way round things, for whoever walks about out in the world and is no beast (milestone 29, decision 0215): the hermit, thieves about their camp, whoever carries off a torch. It looks from where they want to be until it comes to where they are, over floor that feet stand on,
// and says which tile is next. Nothing is kept of it, so it is asked again at each tile, and what has been dug or built since is known. A shut door is a way: it opens for them (Doors.cs).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Wayfinding(GameSession session)
{
    /// <summary>How far to a side of where they want to be a way is looked for, in tiles.</summary>
    public const int Half = 44;

    const int Wide = 2 * Half + 1;

    readonly byte[] seen = new byte[Wide * Wide];
    readonly int[] queue = new int[Wide * Wide];

    // Straight first, so that nobody walks aslant who need not.
    static readonly (int X, int Y)[] Steps = [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, 1), (1, -1), (-1, -1)];

    /// <summary>True for a tile somebody can walk over.</summary>
    public static bool Open(World world, int x, int y)
    {
        if (world.IsWall(x, y)) return false;
        ushort over = world.GetTile(TileLayer.Floor, x, y), thing = world.GetTile(TileLayer.Object, x, y);
        if (Tiles.NoFooting(world.GetTile(TileLayer.Ground, x, y)) && !Tiles.Bears[over]) return false;
        return thing == Tiles.None || !Tiles.Of(thing).Blocks || Tiles.IsShut[thing];
    }

    /// <summary>
    /// One tick of somebody's walk to a place, at a pace in art pixels a second. It says whether they are there; `lost` is true if there is no way to it. A door before them opens.
    /// </summary>
    public bool Walk(Walker w, double toX, double toY, double pace, double dt, out bool lost)
    {
        const int TS = World.TS;
        lost = false;
        (w.PreviousX, w.PreviousY) = (w.X, w.Y);
        int x = Num.FloorToInt(w.X / TS), y = Num.FloorToInt(w.Y / TS), gx = Num.FloorToInt(toX / TS), gy = Num.FloorToInt(toY / TS);
        double aimX = toX, aimY = toY;
        bool last = x == gx && y == gy;
        if (!last)
        {
            // At the middle of a tile they look which is next; and at once if something stands there now.
            (double nx, double ny) = ((w.NextX + 0.5) * TS, (w.NextY + 0.6) * TS);
            if (!w.Walks || Math.Abs(nx - w.X) + Math.Abs(ny - w.Y) < 1 || !Open(session.World, w.NextX, w.NextY))
            {
                if (!Next(x, y, gx, gy, out (int X, int Y) next))
                {
                    (w.Walks, lost) = (false, true);
                    return false;
                }
                (w.Walks, w.NextX, w.NextY) = (true, next.X, next.Y);
            }
            (aimX, aimY) = (w.NextX == gx && w.NextY == gy) ? (toX, toY) : ((w.NextX + 0.5) * TS, (w.NextY + 0.6) * TS);
            session.Doors.OpensFor(w.NextX, w.NextY);
        }
        double dx = aimX - w.X, dy = aimY - w.Y, far = Math.Sqrt(dx * dx + dy * dy), step = pace * dt;
        if (far > 0.5) w.Turn(dx, dy);
        if (far <= step)
        {
            (w.X, w.Y, w.Walked) = (aimX, aimY, w.Walked + far);
            if (!last) return aimX == toX && aimY == toY && !(w.Walks = false);
            w.Walks = false;
            return true;
        }
        (w.X, w.Y, w.Walked, w.Walks) = (w.X + dx / far * step, w.Y + dy / far * step, w.Walked + step, true);
        return false;
    }

    /// <summary>
    /// Which tile is next on the shortest way from one tile to another; false if there is none, or none that keeps within reach of where it leads. The tile it leads to may be one nobody can stand on (a chest, a torch): then one comes to stand beside it.
    /// </summary>
    public bool Next(int x, int y, int toX, int toY, out (int X, int Y) next)
    {
        next = (x, y);
        if (Math.Abs(x - toX) > Half || Math.Abs(y - toY) > Half) return false;
        if (x == toX && y == toY) return true;
        World world = session.World;
        Array.Clear(seen);
        int from = 0, to = 0, left = toX - Half, top = toY - Half;
        seen[Half * Wide + Half] = 1;
        queue[to++] = Half * Wide + Half;
        while (from < to)
        {
            int at = queue[from++], u = at % Wide, v = at / Wide;
            foreach ((int dx, int dy) in Steps)
            {
                int a = u + dx, b = v + dy;
                if ((uint)a >= Wide || (uint)b >= Wide || seen[b * Wide + a] != 0) continue;
                int tx = left + a, ty = top + b;
                bool here = tx == x && ty == y;
                if (!here && !Open(world, tx, ty)) continue;
                if (dx != 0 && dy != 0 && (!Open(world, left + u + dx, top + v) || !Open(world, left + u, top + v + dy))) continue;
                if (here)
                {
                    next = (left + u, top + v);
                    return true;
                }
                seen[b * Wide + a] = 1;
                queue[to++] = b * Wide + a;
            }
        }
        return false;
    }
}
