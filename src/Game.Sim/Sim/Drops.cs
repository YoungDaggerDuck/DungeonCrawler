// Drops: items lying on the ground (Drop.cs is one). One is thrown out a little way when something is dug, or
// thrown ahead by the player out of their bag, comes to rest, and after a moment is drawn to the player when
// they are near, and taken up if they have room for it. What is taken up, and a drop that finds no room, are
// told as notes (Note.cs), which the interface shows.
//
// Only drops near the player are stepped (Keeping.IsActive). Those in a chunk put away go with it (TakeIn),
// and come back into the list when it is brought back or loaded (Resume).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Drops(GameSession s)
{
    /// <summary>A drop cannot be taken up until it is this old, in seconds, so that it is seen to fall first.</summary>
    public const double TakenAfter = 0.45;

    /// <summary>One thrown out of the bag waits longer, so that it is not taken straight back.</summary>
    public const double ThrownTakenAfter = 2;

    /// <summary>How far a throw sends a drop, in art pixels, a little less if it lands against something.</summary>
    public const double ThrowReach = 1.5 * World.TS;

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

    /// <summary>Throws up so much money, in coppers, in as few coins as make it, each kind a way of its own (Money.cs).</summary>
    public void Coins(int coppers, double x, double y)
    {
        foreach ((ushort item, int count) in Money.Coined(coppers)) Burst(item, count, x, y);
    }

    /// <summary>
    /// Throws a stack out of the bag a tile and a half ahead of the player, towards where they aim, with a hop.
    /// It cannot be taken up again for a while. Nothing is left to chance: a throw goes where it is aimed.
    /// </summary>
    public Drop? Throw(ItemStack stack)
    {
        if (stack.IsEmpty) return null;
        Player player = s.Player;
        double dx = s.Input.AimX - player.Body.X, dy = s.Input.AimY - player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        (dx, dy) = far < 1e-9 ? HeadingWay(player.Heading) : (dx / far, dy / far);
        // A body glides its speed over the drag before it stops: this speed carries it the reach.
        double speed = ThrowReach * Body.Drag;
        Drop drop = Spawn(stack.Item, stack.Count, player.Body.X, player.Body.Y, dx * speed, dy * speed);
        drop.TakenAfter = ThrownTakenAfter;
        drop.VH = 70;
        return drop;
    }

    // The way a heading faces, as a length of 1.
    static (double X, double Y) HeadingWay(Heading heading) => heading switch
    {
        Heading.North => (0, -1),
        Heading.East => (1, 0),
        Heading.West => (-1, 0),
        _ => (0, 1),
    };

    /// <summary>One tick: drops come to rest, and those near the player are drawn in and taken up.</summary>
    public void Step(double dt)
    {
        Player player = s.Player;
        double drawn = Math.Max(DrawnWithin, player.Bag.Gives.Draws * World.TS); // a pearl brings them from further off (decision 0138)
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Drop drop = all[i];
            if (!s.Keeping.IsActive(drop.Body.X, drop.Body.Y)) continue;
            (drop.PreviousX, drop.PreviousY) = (drop.Body.X, drop.Body.Y);
            drop.Age += dt;

            double pushX = 0, pushY = 0;
            if (drop.Age >= drop.TakenAfter && player.Alive)
            {
                double dx = player.Body.X - drop.Body.X, dy = player.Body.Y - drop.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
                if (far > TakenWithin) drop.ToldNoRoom = false;
                if (!player.Bag.Fits(drop.Item))
                {
                    if (far <= TakenWithin && !drop.ToldNoRoom)
                    {
                        s.Note(new Note(NoteKind.NoRoom, Item: drop.Item, Count: drop.Count));
                        drop.ToldNoRoom = true;
                    }
                }
                else if (far <= TakenWithin)
                {
                    int had = drop.Count;
                    drop.Count = player.Bag.Add(drop.Item, drop.Count);
                    s.Sounds.At(Cues.Pickup, drop.Body.X, drop.Body.Y);
                    s.Note(new Note(NoteKind.Took, Item: drop.Item, Count: had - drop.Count));
                    if (drop.Count <= 0)
                    {
                        all.RemoveAt(i);
                        continue;
                    }
                }
                else if (far <= drawn) (pushX, pushY) = (dx / far * Pull, dy / far * Pull);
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
}
