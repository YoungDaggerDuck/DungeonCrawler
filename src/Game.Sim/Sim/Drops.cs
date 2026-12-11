// Drops: items lying on the ground. One is thrown out a little way when something is dug, comes to rest, and
// after a moment is drawn to the player when they are near, and taken up if they have room for it.
//
// Only drops near the player are stepped (Keeping.IsActive). Those in a chunk put away go with it (TakeIn),
// and come back into the list when it is brought back or loaded (Resume).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Drop
{
    /// <summary>Its own number, so that the client can tell one from another from frame to frame.</summary>
    public int Id { get; init; }

    public ushort Item { get; init; }
    public int Count { get; set; }

    /// <summary>A small body, so that a drop does not come to rest inside a wall.</summary>
    public Body Body;

    /// <summary>Where it was a tick ago, for the client to draw it between ticks.</summary>
    public double PreviousX, PreviousY;

    /// <summary>Its height above the ground, in art pixels, and its speed upwards: it hops once as it is thrown out.</summary>
    public double H, VH;

    /// <summary>Seconds since it was dropped.</summary>
    public double Age;
}

public sealed class Drops(GameSession s)
{
    /// <summary>A drop cannot be taken up until it is this old, in seconds, so that it is seen to fall first.</summary>
    public const double TakenAfter = 0.45;

    /// <summary>Within this distance of the player, in art pixels, a drop is drawn to them; within the second it is taken up.</summary>
    public const double DrawnWithin = 26, TakenWithin = 7;

    const double Pull = 900, Gravity = 420;

    readonly List<Drop> all = [];

    public IReadOnlyList<Drop> All => all;

    /// <summary>The number the next drop will have. A save carries it.</summary>
    public int NextId { get; internal set; } = 1;

    /// <summary>Puts a drop on the ground, with a speed.</summary>
    public Drop Spawn(ushort item, int count, double x, double y, double vx = 0, double vy = 0)
    {
        Drop drop = Make(NextId++, item, count, x, y, vx, vy);
        all.Add(drop);
        return drop;
    }

    /// <summary>A drop lying at a place with a speed, not yet in the world.</summary>
    internal static Drop Make(int id, ushort item, int count, double x, double y, double vx, double vy) => new()
    {
        Id = id, Item = item, Count = count,
        Body = new Body { X = x, Y = y, VX = vx, VY = vy, HalfW = 2, HalfH = 2 },
        PreviousX = x, PreviousY = y,
    };

    /// <summary>Puts a drop that was kept back into the world, last in the order they are stepped in.</summary>
    internal void Resume(Drop drop) => all.Add(drop);

    /// <summary>Takes out every drop lying in a chunk, in the order they are stepped in, and gives them back.</summary>
    internal List<Drop> TakeIn(int cx, int cy)
    {
        var taken = new List<Drop>();
        all.RemoveAll(drop =>
        {
            if (Keeping.ChunkOf(drop.Body.X, drop.Body.Y) != (cx, cy)) return false;
            taken.Add(drop);
            return true;
        });
        return taken;
    }

    /// <summary>Throws a drop out from a place a little way, in a direction the session's random numbers choose, with a hop.</summary>
    public Drop Burst(ushort item, int count, double x, double y)
    {
        double turn = s.Random.Next() * Math.PI * 2, speed = s.Random.Between(30.0, 60.0);
        Drop drop = Spawn(item, count, x, y, StableMath.Cos(turn) * speed, StableMath.Sin(turn) * speed);
        drop.VH = 70;
        return drop;
    }

    /// <summary>One tick: drops come to rest, and those near the player are drawn in and taken up.</summary>
    public void Step(double dt)
    {
        Player player = s.Player;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Drop drop = all[i];
            if (!s.Keeping.IsActive(drop.Body.X, drop.Body.Y)) continue;
            (drop.PreviousX, drop.PreviousY) = (drop.Body.X, drop.Body.Y);
            drop.Age += dt;

            double pushX = 0, pushY = 0;
            if (drop.Age >= TakenAfter && Fits(drop))
            {
                double dx = player.Body.X - drop.Body.X, dy = player.Body.Y - drop.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
                if (far <= TakenWithin)
                {
                    drop.Count = player.Hotbar.Add(drop.Item, drop.Count);
                    s.Sound("take", drop.Body.X, drop.Body.Y);
                    if (drop.Count <= 0)
                    {
                        all.RemoveAt(i);
                        continue;
                    }
                }
                else if (far <= DrawnWithin) (pushX, pushY) = (dx / far * Pull, dy / far * Pull);
            }
            drop.Body.Step(s.World, pushX, pushY, Body.Drag, dt);

            if (drop.H > 0 || drop.VH > 0)
            {
                drop.VH -= Gravity * dt;
                drop.H = Math.Max(0, drop.H + drop.VH * dt);
                if (drop.H == 0) drop.VH = 0;
            }
        }
    }

    // True if the player could take at least one of a drop.
    bool Fits(Drop drop)
    {
        Hotbar hotbar = s.Player.Hotbar;
        int most = Items.Of(drop.Item).Stack;
        for (int i = 0; i < Hotbar.Slots; i++)
            if (hotbar[i].IsEmpty || (hotbar[i].Item == drop.Item && hotbar[i].Count < most)) return true;
        return false;
    }
}
