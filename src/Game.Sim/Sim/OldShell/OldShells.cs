// The old shell (decision 0229; the owner's choice of picture 124: "Feed the mossy hill glowcaps, and it stands up. It walks off through the rock and leaves a tunnel behind it. Follow it: it knows a place"). A tortoise as large as a house, asleep for so long that it is a hill.
//
//   OldShells.cs         where they are, what they are at, and what one does with them: E gives it a mushroom, three and it is awake; E takes one up on to its back, and down again
//   OldShells.Walks.cs   how it goes, and what it does to the rock before it
//   OldShells.Way.cs     where it goes, and how it finds the way
//
// It goes to the nearest place its player has not found yet, straight through the rock, and the tunnel stays. It breaks what a stone pick breaks and nothing harder, goes round water, round every place but the one it is going to, and round whatever anybody has built. It waits for whoever falls behind. There it lies down and is a hill again; in two days it is hungry, and knows another place.
//
// It is saved and hashed. Nothing here draws a chance but the ore that comes out of the rock.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class OldShells(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How many mushrooms wake it; how long it eats at one; how long it looks whether there is another; how long it takes to get up, and to lie down, and stands before it goes, in seconds.</summary>
    public const int Wants = 3;
    public const double EatsFor = 1.5, LooksFor = 24, RisesFor = 2.0, StandsFor = 2.6;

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
            if (!s.Player.Alive || input.InteractPressed && o.RiddenFor > 0.4) Down(o);
        }
        switch (o.Act)
        {
            case ShellAct.Sleeps: break;
            case ShellAct.Eats:
                if (o.Since < EatsFor) break;
                if (o.Fed < Wants) Turns(o, ShellAct.Looks);
                else
                {
                    Blocks(o, false);
                    Turns(o, ShellAct.Rises);
                    s.Sounds.At(Cues.ShellRises, o.AtX, o.AtY);
                    Tell(ShellMoment.Rises, o.AtX, o.AtY, 0);
                }
                break;
            case ShellAct.Looks:
                // Nobody gives it anything more: it is asleep again, and has forgotten it.
                if (o.Since < LooksFor && far < 14) break;
                o.Fed = 0;
                Turns(o, ShellAct.Sleeps);
                break;
            case ShellAct.Rises:
                Shoves(o);
                if (o.Since >= RisesFor) Turns(o, ShellAct.Stands);
                break;
            case ShellAct.Stands: Waits(o, far); break;
            case ShellAct.Walks: Walks(o, far, dt); break;
            case ShellAct.Lies:
                if (o.Since < RisesFor) break;
                Blocks(o, true);
                (o.Fed, o.Full) = (0, FullFor);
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

    internal void Offers(ref Wild.Search look)
    {
        for (int k = 0; k < all.Count; k++)
        {
            OldShell o = all[k];
            if (!o.Here || o.Ridden || o.Act is ShellAct.Eats or ShellAct.Rises or ShellAct.Lies || o.Act == ShellAct.Sleeps && o.Full > 0) continue;
            look.Offer(WildThing.OldShell, k, o.AtX, o.AtY + HalfDeep - 2, 2 * HalfWide + 6, 46, 46);
        }
    }

    internal bool Uses(int which)
    {
        if (which < 0 || which >= all.Count) return false;
        OldShell o = all[which];
        return o.Act is ShellAct.Stands or ShellAct.Walks ? Up(o) : Feeds(o);
    }

    // A mushroom, of any kind the player has: what one eats, moss that would have been one, or a bounce cap.
    static readonly ushort[] likes = [Items.Mushroom, Items.Named("moss")!.Id, Items.Named("bounce-cap")!.Id];

    bool Feeds(OldShell o)
    {
        ushort has = Array.Find(likes, k => s.Player.Bag.CountInSlots(k) > 0);
        if (has == 0)
        {
            s.Sounds.At(Cues.ShellSnores, o.AtX, o.AtY);
            s.Note(new Note(NoteKind.Told, "It snores. It smells of moss. There are mushrooms all round it"));
            return true;
        }
        s.Player.Bag.TakeOut(has, 1, s.Player.Slot);
        o.Fed++;
        Turns(o, ShellAct.Eats);
        s.Sounds.At(Cues.ShellEats, o.AtX, o.AtY + 20);
        Tell(ShellMoment.Eats, o.AtX, o.AtY + 20, o.Fed);
        return true;
    }

    bool Up(OldShell o)
    {
        if (s.Player.IsGoing || s.Riding.Holds) return false;
        (o.Ridden, o.RiddenFor) = (true, 0);
        if (o.Act == ShellAct.Stands) o.Since = Math.Max(o.Since, StandsFor - 0.8);
        s.Sounds.At(Cues.ClimbsUp, o.AtX, o.AtY);
        Tell(ShellMoment.Up, o.AtX, o.AtY, 0);
        return true;
    }

    // Down to a side of it, wherever there is room.
    void Down(OldShell o)
    {
        o.Ridden = false;
        s.Player.CarriedUp(false);
        double half = s.Player.Body.HalfH;
        for (int k = 0; k < 12; k++)
        {
            (double wx, double wy) = Sides[k];
            double x = o.AtX + wx * (HalfWide + 9), y = o.AtY + wy * (HalfDeep + 10) - half;
            if (s.Player.Body.Overlaps(s.World, x, y)) continue;
            s.Player.StandAt(x, y);
            s.Player.LookTo(wx, wy);
            break;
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
            hash = Hashing.Mix(Hashing.Mix(hash, (ulong)(uint)o.X << 32 | (uint)o.Y), (ulong)(uint)((int)o.Act | (int)o.Way << 4 | o.Fed << 8 | o.Trips << 12 | (o.Ridden ? 1 << 28 : 0)) | (ulong)(uint)o.Along << 32);
            foreach (double v in (ReadOnlySpan<double>)[o.AtX, o.AtY, o.Since, o.Full, o.Walked, o.RiddenFor]) hash = Hashing.Mix(hash, v);
            if (o.Goal is { } goal) hash = Hashing.Mix(hash, (ulong)(uint)goal.X << 32 | (uint)goal.Y);
            foreach ((int x, int y) in o.Route) hash = Hashing.Mix(hash, (ulong)(uint)x << 32 | (uint)y);
        }
        return hash;
    }
}
