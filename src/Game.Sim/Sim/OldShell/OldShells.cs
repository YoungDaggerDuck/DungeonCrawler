// The old shell (decision 0241; the owner's choice of picture 124: "it stands up. It walks off through the rock and leaves a tunnel behind it. Follow it: it knows a place"; and on 30 December 2026: "No e on turtle. Wakes area hitting with pickaxe"). A tortoise as large as a house, that has slept in the moss for so long
// that it is a hill with glowcaps on it. A few strokes of a pick on its shell and it is awake, and gets up. In files by subject:
//
//   OldShells.cs         where they are, what they are at, and what one does with them: three knocks and it is awake; whoever walks up against it is up on its back, and whoever walks off it is down again
//   OldShells.Walks.cs   how it goes, and what it does to the rock before it
//   OldShells.Way.cs     where it goes, and how it finds the way
//
// It goes to the nearest place its player has not found yet, straight through the rock, and the tunnel stays. It breaks what a stone pick breaks and nothing harder, goes round water, round every place but the one it is going to, and round all that is built. It waits for whoever falls behind. Where it has come to it lies down and
// sleeps, and nothing wakes it for a good while. It is saved and hashed. Nothing here draws a chance but the ore that comes out of the rock.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class OldShells(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How many strokes of a pick wake it; for how long it stirs after one that does not, before it is fast asleep again; how long it takes to get up, and to lie down, and stands before it goes, in seconds.</summary>
    public const int Knocks = 3;
    public const double StirsFor = 5, RisesFor = 2.0, StandsFor = 3.4;

    /// <summary>For how long somebody has to walk against it to be up on it, and away from it, up there, to be down again, in seconds.</summary>
    public const double ClimbsFor = 0.18, LeavesFor = 0.22;

    /// <summary>How long it sleeps once it has been somewhere.</summary>
    public const double FullFor = 2400;

    /// <summary>How high its back is while it is up, in art pixels: where whoever rides it sits.</summary>
    public const double BackHigh = 27;

    /// <summary>Half as broad and half as deep as it is on the ground, in art pixels.</summary>
    public const double HalfWide = 27, HalfDeep = 16;

    readonly GameSession s = session;
    readonly List<OldShell> all = [];
    (int Cx, int Cy)? looked;

    public IReadOnlyList<OldShell> All => all;

    /// <summary>The one the player is up on, if they are.</summary>
    public OldShell? Under => all.Find(static o => o.Ridden);
    public bool Holds => Under != null;

    public event Action<ShellMoment, double, double, int>? Told;

    /// <summary>One tick, after the player has moved.</summary>
    public void Step(in PlayerInput input, double dt)
    {
        if (s.Generation.Plan is not { } plan) return;
        (int, int) chunk = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (looked != chunk)
        {
            looked = chunk;
            int x = Num.FloorToInt(s.Player.Body.X / TS), y = Num.FloorToInt(s.Player.Body.Y / TS);
            foreach (Laid laid in plan.PlacedIn(x - Rings.Ready, y - Rings.Ready, x + Rings.Ready, y + Rings.Ready))
                if (plan.Structures.All[laid.Kind].Kind.Name == "old-shell" && !all.Exists(o => o.X == laid.X && o.Y == laid.Y))
                {
                    double ax = (laid.X + OldShellPlan.MiddleX) * TS, ay = (laid.Y + OldShellPlan.MiddleY) * TS;
                    all.Add(new OldShell { X = laid.X, Y = laid.Y, AtX = ax, AtY = ay, PreviousX = ax, PreviousY = ay });
                }
        }
        for (int k = 0; k < all.Count; k++) StepOne(all[k], input, dt);
    }

    void StepOne(OldShell o, in PlayerInput input, double dt)
    {
        (o.PreviousX, o.PreviousY) = (o.AtX, o.AtY);
        double dx = s.Player.Body.X - o.AtX, dy = s.Player.Body.Y - o.AtY, far = Math.Sqrt(dx * dx + dy * dy) / TS;
        o.Here = far < (o.Here ? Rings.Leaves : Rings.Ready);
        o.Full = Math.Max(0, o.Full - dt);
        o.Since += dt;
        if (o.Ridden)
        {
            o.RiddenFor += dt;
            // The keys that brought them up there are let go of first; after that whoever walks is on their way down.
            double pushes = Math.Sqrt(input.MoveX * input.MoveX + input.MoveY * input.MoveY);
            if (pushes < 0.2) (o.Settled, o.Leant) = (true, 0);
            else if (o.Settled) o.Leant += dt;
            if (!s.Player.Alive || o.Leant >= LeavesFor) Down(o, input.MoveX, input.MoveY);
        }
        switch (o.Act)
        {
            case ShellAct.Sleeps: break;
            case ShellAct.Stirs:
                // Nobody knocks any more: it is asleep again, and has forgotten it.
                if (o.Since < StirsFor) break;
                o.Knocked = 0;
                Turns(o, ShellAct.Sleeps);
                break;
            case ShellAct.Rises:
                Shoves(o);
                if (o.Since >= RisesFor) Turns(o, ShellAct.Stands);
                break;
            case ShellAct.Stands:
                Climbs(o, input, dt);
                Waits(o, far);
                break;
            case ShellAct.Walks:
                Climbs(o, input, dt);
                Walks(o, far, dt);
                break;
            case ShellAct.Lies:
                if (o.Since < RisesFor) break;
                Blocks(o, true);
                (o.Knocked, o.Full) = (0, FullFor);
                Turns(o, ShellAct.Sleeps);
                break;
        }
        if (!o.Ridden) return;
        s.Player.Rides(o.AtX, o.AtY - 5, Ways[(int)o.Way].X, Ways[(int)o.Way].Y);
        s.Player.CarriedUp(true);
    }

    static readonly (int X, int Y)[] Ways = WaysOf();
    static (int X, int Y)[] WaysOf()
    {
        var ways = new (int X, int Y)[4];
        ways[(int)Heading.South] = (0, 1);
        ways[(int)Heading.North] = (0, -1);
        ways[(int)Heading.East] = (1, 0);
        ways[(int)Heading.West] = (-1, 0);
        return ways;
    }

    static void Turns(OldShell o, ShellAct to) => (o.Act, o.Since) = (to, 0);

    // ---- what one does with it ----

    /// <summary>A stroke of a pick that has met nobody, from where and how far towards what is aimed at, in art pixels: if that is a hill, no farther than a rock may be that is dug, it is knocked on. It says whether it was.</summary>
    internal bool Knock(double fromX, double fromY, double wayX, double wayY)
    {
        double long_ = Math.Sqrt(wayX * wayX + wayY * wayY), far = Math.Min(Player.Reach, Math.Max(16, long_ + 4));
        if (long_ < 1e-6) return false;
        for (int k = 0; k < all.Count; k++)
        {
            OldShell o = all[k];
            if (!o.Here || o.Act is not (ShellAct.Sleeps or ShellAct.Stirs)) continue;
            // (The first of the way that is in it, or the pointer on it as it is seen, which is higher than where it stands.)
            double x = 0, y = 0;
            bool met = false;
            for (double t = 2; t <= far && !met; t += 2)
            {
                (x, y) = (fromX + wayX / long_ * t, fromY + wayY / long_ * t);
                double u = (x - o.AtX) / (HalfWide + 2), v = (y - o.AtY) / (HalfDeep + 6);
                met = u * u + v * v <= 1;
            }
            if (!met && Math.Abs(fromX + wayX - o.AtX) < HalfWide && fromY + wayY - o.AtY is > -44 and < HalfDeep)
            {
                double ex = o.AtX - fromX, ey = o.AtY - fromY, off = Math.Sqrt(ex * ex + ey * ey), share = Math.Max(0, 1 - 1 / Math.Max(1e-6, Math.Sqrt(ex * ex / (HalfWide * HalfWide) + ey * ey / (HalfDeep * HalfDeep))));
                met = off * share < Player.Reach;
                (x, y) = (fromX + ex * share, fromY + ey * share);
            }
            if (!met) continue;
            s.Sounds.At(Cues.ShellKnocks, x, y);
            if (o.Full > 0)
            {
                // It has been somewhere, and will not be got up again so soon.
                Tell(ShellMoment.Knocks, x, y, 0);
                s.Note(new Note(NoteKind.Told, "It has walked enough. It sleeps on"));
                return true;
            }
            o.Knocked++;
            Tell(ShellMoment.Knocks, x, y, o.Knocked);
            if (o.Knocked < Knocks)
            {
                Turns(o, ShellAct.Stirs);
                return true;
            }
            Blocks(o, false);
            Turns(o, ShellAct.Rises);
            s.Sounds.At(Cues.ShellRises, o.AtX, o.AtY);
            Tell(ShellMoment.Rises, o.AtX, o.AtY, 0);
            s.Note(new Note(NoteKind.Told, "The hill gets up. Walk up on to its back"));
            s.Player.Enough();
            return true;
        }
        return false;
    }

    // Whoever walks against it for a moment is up on it.
    void Climbs(OldShell o, in PlayerInput input, double dt)
    {
        if (o.Ridden) return;
        double mx = input.MoveX, my = input.MoveY, m = Math.Sqrt(mx * mx + my * my), dx = o.AtX - s.Player.Body.X, dy = o.AtY - s.Player.Body.Y - s.Player.Body.HalfH, u = dx / (HalfWide + 5), v = dy / (HalfDeep + 5), far = Math.Sqrt(dx * dx + dy * dy);
        bool against = s.Player.Alive && m > 0.5 && u * u + v * v < 1.16 * 1.16 && far > 0.5 && (mx * dx + my * dy) / (m * far) > 0.55;
        o.Leant = against ? o.Leant + dt : 0;
        if (o.Leant >= ClimbsFor) Up(o);
    }

    bool Up(OldShell o)
    {
        if (s.Player.IsGoing || s.Riding.Holds) return false;
        (o.Ridden, o.RiddenFor, o.Settled, o.Leant) = (true, 0, false, 0);
        if (o.Act == ShellAct.Stands) o.Since = Math.Max(o.Since, StandsFor - 0.8);
        s.Sounds.At(Cues.ClimbsUp, o.AtX, o.AtY);
        Tell(ShellMoment.Up, o.AtX, o.AtY, 0);
        return true;
    }

    // Down to the side of it they walk to, or to the nearest to that where there is room.
    void Down(OldShell o, double wayX = 0, double wayY = 0)
    {
        (o.Ridden, o.Leant, o.Settled) = (false, 0, false);
        s.Player.CarriedUp(false);
        double half = s.Player.Body.HalfH, m = Math.Sqrt(wayX * wayX + wayY * wayY);
        int best = -1;
        double most = double.MinValue;
        for (int k = 0; k < Sides.Length; k++)
        {
            (double wx, double wy) = Sides[k];
            double x = o.AtX + wx * (HalfWide + 9), y = o.AtY + wy * (HalfDeep + 10) - half, fits = m < 0.2 ? -k : (wx * wayX + wy * wayY) / (m * Math.Sqrt(wx * wx + wy * wy));
            if (fits <= most || s.Player.Body.Overlaps(s.World, x, y)) continue;
            (best, most) = (k, fits);
        }
        if (best >= 0)
        {
            (double wx, double wy) = Sides[best];
            s.Player.StandAt(o.AtX + wx * (HalfWide + 9), o.AtY + wy * (HalfDeep + 10) - half);
            s.Player.LookTo(wx, wy);
        }
        s.Sounds.At(Cues.ClimbsUp, o.AtX, o.AtY);
        Tell(ShellMoment.Down, s.Player.Body.X, s.Player.Body.Y, 0);
    }

    static readonly (double X, double Y)[] Sides = [(0, 1), (0.7, 0.7), (-0.7, 0.7), (1, 0), (-1, 0), (0.7, -0.7), (-0.7, -0.7), (0, -1), (0.4, 1), (-0.4, 1), (1, 0.4), (-1, 0.4)];

    // As it lies, nobody walks through it: the tiles under it are taken.
    void Blocks(OldShell o, bool lies)
    {
        (int cx, int cy) = o.Corner;
        for (int y = cy - 1; y <= cy; y++)
            for (int x = cx - 2; x <= cx + 1; x++)
            {
                ushort there = s.World.GetTile(TileLayer.Object, x, y);
                if (lies ? there == Tiles.None : there == Tiles.OldShellSide) s.World.SetTile(TileLayer.Object, x, y, lies ? Tiles.OldShellSide : Tiles.None);
            }
        if (lies) Shoves(o);
    }

    // Whoever stands where it is, or is about to be, is moved aside: the player, and any creature.
    void Shoves(OldShell o)
    {
        if (!o.Ridden) Aside(o, ref s.Player.Body);
        for (int k = 0; k < s.Mobs.All.Count; k++) Aside(o, ref s.Mobs.All[k].Body);
    }

    void Aside(OldShell o, ref Body body)
    {
        double dx = body.X - o.AtX, dy = body.Y + body.HalfH - o.AtY, u = dx / (HalfWide + 5), v = dy / (HalfDeep + 5), far = Math.Sqrt(u * u + v * v);
        if (far >= 1) return;
        if (far < 0.05) (u, v, far) = (0, 1, 1);
        double x = body.X + u / far * 2.2, y = body.Y + v / far * 2.2;
        if (!body.Overlaps(s.World, x, y)) (body.X, body.Y) = (x, y);
        else if (!body.Overlaps(s.World, x, body.Y)) body.X = x;
        else if (!body.Overlaps(s.World, body.X, y)) body.Y = y;
    }

    void Tell(ShellMoment moment, double x, double y, int number) => Told?.Invoke(moment, x, y, number);

    internal void Resume(IEnumerable<OldShell> kept)
    {
        all.Clear();
        all.AddRange(kept);
        if (Holds) s.Player.CarriedUp(true);
    }

    internal ulong Mixed(ulong hash)
    {
        foreach (OldShell o in all)
        {
            if (!o.Told) continue;
            hash = Hashing.Mix(Hashing.Mix(hash, (ulong)(uint)o.X << 32 | (uint)o.Y), (ulong)(uint)((int)o.Act | (int)o.Way << 4 | o.Knocked << 8 | o.Trips << 12 | (o.Ridden ? 1 << 28 : 0) | (o.Settled ? 1 << 29 : 0)) | (ulong)(uint)o.Along << 32);
            foreach (double v in (ReadOnlySpan<double>)[o.AtX, o.AtY, o.Since, o.Full, o.Walked, o.RiddenFor, o.Leant]) hash = Hashing.Mix(hash, v);
            if (o.Goal is { } goal) hash = Hashing.Mix(hash, (ulong)(uint)goal.X << 32 | (uint)goal.Y);
            foreach ((int x, int y) in o.Route) hash = Hashing.Mix(hash, (ulong)(uint)x << 32 | (uint)y);
        }
        return hash;
    }
}
