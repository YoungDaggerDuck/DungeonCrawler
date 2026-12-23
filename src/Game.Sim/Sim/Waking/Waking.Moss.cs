// The waking stone in the moss (Waking.cs is the hub; decision 0122). It goes down where it stands, moss spreads from there over the floor, and it slides after the player wherever moss grows deep: a hump
// in it, and then up it bursts under them. It never leaves the moss. Moss draws back from fire (Overgrowth), and is dug away by hand: when none is left over it, or what is left is an island too small
// to go anywhere in, it is stranded. It comes up where it is, and bows; and if nobody frees it then, it stamps, throws down every torch near it, and dives again.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Waking
{
    /// <summary>How fast it slides, in art pixels a second: a little slower than anybody walks, and the second time hardly slower.</summary>
    public const double Slides = 63, SlidesHarder = 70;

    /// <summary>How near the player it must be to come up under them, and how near they must be to be struck, in art pixels.</summary>
    public const double Finds = 20, BurstReach = 19;

    /// <summary>What it does to whoever it comes up under.</summary>
    public const double BurstHarm = 25, BurstPush = 250;

    /// <summary>The fewest tiles of moss it can go about in: in less it is stranded.</summary>
    public const int Island = 7;

    /// <summary>How far from the stone a stamp throws torches down, in tiles.</summary>
    public const double StampReach = 5;

    /// <summary>True while the stone makes moss grow anywhere.</summary>
    public bool Swells => State is { Swells.Count: > 0 };

    /// <summary>How deep the stone makes moss grow at a tile: 0 where it does not.</summary>
    public int SwellAt(int x, int y)
    {
        int deepest = 0;
        foreach (Swell swell in State!.Swells)
        {
            double dx = x + 0.5 - swell.X, dy = y + 0.5 - swell.Y, far = Math.Sqrt(dx * dx + dy * dy);
            // Thinner at its rim.
            int level = far <= swell.Radius - 1 ? swell.Level : far <= swell.Radius ? Math.Max(1, swell.Level - 2) : 0;
            deepest = Math.Max(deepest, level);
        }
        return deepest;
    }

    // Moss spreads as far as it will.
    static void Grow(WakingState st, double dt)
    {
        for (int i = 0; i < st.Swells.Count; i++)
        {
            Swell swell = st.Swells[i];
            if (swell.Radius < swell.Most) st.Swells[i] = swell with { Radius = Math.Min(swell.Most, swell.Radius + swell.Grows * dt) };
        }
    }

    void Dive(WakingState st)
    {
        if (st.For <= GameSession.Tick * 1.5)
        {
            Tell(StoneMoment.Dives, st.X, st.Y);
            st.Swells.RemoveAll(w => w.Most > 5);
            st.Swells.Add(new Swell(st.X / World.TS, st.Y / World.TS - 0.5, 1.5, 11, 4.6, Moss.Most));
        }
        if (st.For >= 1.5) Do(st, StoneAct.Slides, 0.4);
    }

    // The tile it is under: that of the middle of its foot.
    static (int X, int Y) Under(WakingState st) => (Num.FloorToInt(st.X / World.TS), Num.FloorToInt((st.Y - 6) / World.TS));

    bool InMoss(int x, int y) => s.World.GetTile(TileLayer.Floor, x, y) == Tiles.MossCarpet && Moss.Now(s.World.GetState(TileLayer.Floor, x, y)) >= Moss.Deep && !Body.Blocked(s.World, x, y);

    readonly Dictionary<(int X, int Y), (int X, int Y)> came = [];
    readonly Queue<(int X, int Y)> next = new();

    // The tile of its moss nearest to the player, and the first step of the way there; nothing if its moss is an island.
    ((int X, int Y) Goal, (int X, int Y) Step)? Way(WakingState st)
    {
        (int X, int Y) from = Under(st), goal = from;
        came.Clear();
        next.Clear();
        came[from] = from;
        next.Enqueue(from);
        double nearest = double.MaxValue;
        while (next.Count > 0)
        {
            (int x, int y) = next.Dequeue();
            double far = Distance((x + 0.5) * World.TS, (y + 0.5) * World.TS, s.Player.Body.X, s.Player.Body.Y);
            if (far < nearest) (nearest, goal) = (far, (x, y));
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(0, -1), (1, 0), (0, 1), (-1, 0)])
            {
                (int X, int Y) to = (x + dx, y + dy);
                if (came.ContainsKey(to) || !InMoss(to.X, to.Y) || Math.Abs(to.X - st.HomeX) > 16 || Math.Abs(to.Y - st.HomeY) > 16) continue;
                came[to] = (x, y);
                next.Enqueue(to);
            }
        }
        if (came.Count < Island) return null;
        (int X, int Y) step = goal;
        while (step != from && came[step] != from) step = came[step];
        return (goal, step);
    }

    void Slide(WakingState st, double dt)
    {
        (int ux, int uy) = Under(st);
        if (!InMoss(ux, uy) || Way(st) is not { } way)
        {
            Strand(st);
            return;
        }
        // It keeps to the middles of tiles, so it never cuts a corner over bare stone.
        bool there = way.Goal == (ux, uy);
        (double X, double Y) to = ((way.Step.X + 0.5) * World.TS, (way.Step.Y + 0.5) * World.TS + 6);
        double dx = to.X - st.X, dy = to.Y - st.Y, far = Math.Sqrt(dx * dx + dy * dy), most = (Harder(st) ? SlidesHarder : Slides) * Pace(st) * dt;
        if (far > 0.01) (st.X, st.Y) = far <= most ? to : (st.X + dx / far * most, st.Y + dy / far * most);
        double near = Distance(st.X, st.Y - 6, s.Player.Body.X, s.Player.Body.Y);
        if (st.Rest > 0 || near > (there ? Finds + 6 : Finds)) return;
        // Under them, or as near as moss goes: it heaves there.
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / World.TS), Num.FloorToInt(s.Player.Body.Y / World.TS));
        (st.FromX, st.FromY) = (st.X, st.Y);
        (st.ToX, st.ToY) = InMoss(px, py) ? (s.Player.Body.X, s.Player.Body.Y + 6) : (st.X, st.Y);
        Do(st, StoneAct.Heaves);
    }

    void Heave(WakingState st)
    {
        const double lasts = 0.45;
        double u = Math.Min(1, st.For / lasts), e = Eased(u);
        (st.X, st.Y) = (st.FromX + (st.ToX - st.FromX) * e, st.FromY + (st.ToY - st.FromY) * e);
        (int ux, int uy) = Under(st);
        if (!InMoss(ux, uy))
        {
            Strand(st);
            return;
        }
        if (u < 1) return;
        Tell(StoneMoment.Bursts, st.X, st.Y);
        Do(st, StoneAct.Bursts);
        Crush(st.X, st.Y - 6, BurstReach, BurstHarm, BurstPush);
    }

    void Strand(WakingState st)
    {
        Tell(StoneMoment.Grinds, st.X, st.Y);
        Do(st, StoneAct.Strands);
    }

    // It stamps, and what burns near it is thrown down; the torches lie there to be taken up again.
    void Stamp(WakingState st)
    {
        if (st.For < 0.45) return;
        Tell(StoneMoment.Lands, st.X, st.Y);
        int cx = Num.FloorToInt(st.X / World.TS), cy = Num.FloorToInt((st.Y - 6) / World.TS), r = (int)StampReach;
        for (int y = cy - r; y <= cy + r; y++)
            for (int x = cx - r; x <= cx + r; x++)
            {
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) > StampReach * StampReach || s.World.GetTile(TileLayer.Object, x, y) != Tiles.Torch) continue;
                s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
                s.Drops.Burst(Items.Torch, 1, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
            }
        Do(st, StoneAct.Dives);
    }
}
