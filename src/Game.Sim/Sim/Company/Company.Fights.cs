// How whoever walks with the player fights (Company.cs is the hub; decision 0148), each by what their line says (Content/Friends.cs): Signe and Dagny go up to what comes and strike it, Ulf brings both fists down on the ground before him, Rune shoots from as far off as he can, Freja strikes nothing and heals the player, and
// Villads raises his staff, and one of five things happens.
//
// They go for what is awake and after somebody, near the player, and never far from them. And the creatures go for them: for whichever of the two is nearer, as they take it (FriendKind.Draws), so that Ulf stands in front of everybody.

using Game.Content;

namespace Game.Sim;

public sealed partial class Company
{
    /// <summary>How far from them, and from the player, a creature may be that they go for, and one that is only near, not awake yet, in tiles.</summary>
    public const double GoesFor = 8, FromYou = 8.5, Notices = 3.6;

    /// <summary>Whom a creature is after: whoever it sees of the two, and of both the nearer; the player if it sees neither.</summary>
    public Being QuarryOf(Mob mob, out bool sees)
    {
        // (A straw man before anybody: decision 0236.)
        if (s.Kit.DrawnTo(mob) is { } straw)
        {
            sees = true;
            return straw;
        }
        Player player = s.Player;
        bool you = Seen(mob, player), them = Fights && Seen(mob, With!);
        sees = you || them;
        if (!them) return player;
        if (!you) return With!;
        return Far2(mob, With!) < Far2(mob, player) * With!.Kind.Draws * With.Kind.Draws ? With : player;
    }

    /// <summary>Whom something at a place, that sees both of them, is after: the player, or whoever walks with them if they are nearer or draw it (decision 0149).</summary>
    public Being Drawn(double x, double y)
    {
        Player player = s.Player;
        if (!Fights) return player;
        Friend f = With!;
        double them = (f.Body.X - x) * (f.Body.X - x) + (f.Body.Y - y) * (f.Body.Y - y), you = (player.Body.X - x) * (player.Body.X - x) + (player.Body.Y - y) * (player.Body.Y - y);
        return !player.Alive || them < you * f.Kind.Draws * f.Kind.Draws ? f : player;
    }

    bool Seen(Mob mob, Being being)
    {
        // (Whoever stands still under a cap of leaves is leaves, to all but those right beside them: decision 0266.)
        // (And one that has been lying in wait sees farther once it is up: decision 0268.)
        // (So does a ghost, which would else be lost in the rock: decision 0274.)
        double notices = (mob.Kind.Hides || mob.Kind.Haunts) && mob.State != MobState.Idle ? Math.Max(mob.Kind.Notices, mob.Kind.Hunts) : mob.Kind.Notices;
        // (And the dead do not see whoever wears one of their masks for who it is: decision 0284.)
        if (being is Player && s.Trinkets.TakenFor(mob)) return false;
        double far = (being is Player you ? Math.Min(you.SeenFrom, notices) : notices) * TS;
        return being.Alive && Far2(mob, being) <= far * far && (mob.Kind.Haunts || Collision.Clear(s.World, mob.Body.X, mob.Body.Y, being.Body.X, being.Body.Y));
    }

    static double Far2(Being a, Being b) => (a.Body.X - b.Body.X) * (a.Body.X - b.Body.X) + (a.Body.Y - b.Body.Y) * (a.Body.Y - b.Body.Y);

    // Something awake and hostile within so many tiles of them: the nearest; nothing if there is none.
    Mob? Threat(Friend f, double tiles)
    {
        Mob? best = null;
        double least = tiles * TS * tiles * TS;
        foreach (Mob mob in s.Mobs.All)
            if (mob.Alive && mob.Side == Side.Wild && mob.State != MobState.Idle && Far2(mob, f) < least) (best, least) = (mob, Far2(mob, f));
        return best;
    }

    // What they go for now: whatever they are after already, as long as it will do; else the nearest.
    Mob? Choose(Friend f)
    {
        Mob? best = null;
        double least = double.MaxValue;
        foreach (Mob mob in s.Mobs.All)
        {
            if (!mob.Alive || mob.Side != Side.Wild || mob.State == MobState.Dying) continue;
            double from = Far2(mob, f), you = Far2(mob, s.Player);
            if (from > GoesFor * TS * GoesFor * TS || you > FromYou * TS * FromYou * TS) continue;
            // One that lies in wait is not seen by them either; one that has seen nobody is let be, unless it is right there.
            if (mob.State == MobState.Idle && (mob.Kind.Hides || Math.Min(from, you) > Notices * TS * Notices * TS)) continue;
            if (!Collision.Clear(s.World, f.Body.X, f.Body.Y, mob.Body.X, mob.Body.Y)) continue;
            double much = from * (mob.Id == f.After ? 0.5 : 1) * (mob.State == MobState.Hold ? 0.3 : 1);
            if (much < least) (best, least) = (mob, much);
        }
        return best;
    }

    // One tick of a fight, if there is one. It says whether there was anything to do in it.
    bool Fight(Friend f, double dt)
    {
        FriendKind kind = f.Kind;
        if (kind.Heals > 0) return Heal(f, dt);
        Mob? mob = Choose(f);
        Being? foe = mob ?? s.Dare.Foe(f.Body.X, f.Body.Y);
        if (foe == null)
        {
            f.After = 0;
            return false;
        }
        if (f.After == 0 && f.Calm > 3) Calls(f, kind.Comes);
        if (s.Player.Alive && s.Player.Health < 30) Calls(f, kind.Hurt);
        f.After = foe.Id;
        double dx = foe.Body.X - f.Body.X, dy = foe.Body.Y - f.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), touch = far - foe.HurtRadius;
        f.LookTo(dx, dy);
        // What is about to burst is left to do it by itself.
        if (mob is { State: MobState.Attack } && mob.Blow is { Ends: true } && far < 3.2 * TS)
        {
            Back(f, dx, dy, far, dt);
            return true;
        }
        bool near = kind.Shoots.Length > 0 ? far <= kind.Reach * TS : touch <= kind.Reach * TS - 4;
        if (near && f.Rest <= 0)
        {
            (f.Act, f.For, f.Landed, f.WayX, f.WayY) = (FriendAct.Strikes, 0, false, dx / Math.Max(1e-6, far), dy / Math.Max(1e-6, far));
            if (kind.Stray) f.Spell = f.Chance.Below(5);
            Halt(f, dt);
            return true;
        }
        if (kind.Shoots.Length > 0)
        {
            // One who shoots keeps out of reach, and else stands.
            if (far < kind.KeepsOff * TS) Back(f, dx, dy, far, dt);
            else if (!near) Walk(f, foe.Body.X, foe.Body.Y, Pace, dt);
            else Halt(f, dt);
            f.LookTo(dx, dy);
            return true;
        }
        if (touch > kind.Reach * TS - 6 && Clear(f.Body, foe.Body.X, foe.Body.Y)) Walk(f, foe.Body.X, foe.Body.Y, Pace * 1.1, dt);
        else if (near) Halt(f, dt);
        else return false;
        return true;
    }

    // Away from something, as far as there is room; and else along the wall behind them.
    void Back(Friend f, double dx, double dy, double far, double dt)
    {
        far = Math.Max(1e-6, far);
        double x = f.Body.X, y = f.Body.Y, bx = -dx / far, by = -dy / far;
        if (f.Body.Overlaps(s.World, x + bx * 6, y + by * 6)) (bx, by) = (-by, bx);
        f.Body.Step(s.World, bx * Pace * Body.Drag, by * Pace * Body.Drag, Body.Drag, dt);
        f.Walked += Math.Sqrt((f.Body.X - x) * (f.Body.X - x) + (f.Body.Y - y) * (f.Body.Y - y));
    }

    // Freja: a heart back to whoever needs it, the player first, and out of the way of whatever there is.
    bool Heal(Friend f, double dt)
    {
        Player player = s.Player;
        Being? threat = (Being?)Threat(f, 6) ?? s.Dare.Foe(f.Body.X, f.Body.Y);
        f.After = threat?.Id ?? 0;
        if (threat != null && f.Calm > 3) Calls(f, f.Kind.Comes);
        double far = Far2(f, player);
        bool hurt = player.Alive && player.Health <= player.MaxHealth - f.Kind.Heals * 0.6;
        if (hurt && f.Rest <= 0 && far <= f.Kind.Reach * TS * f.Kind.Reach * TS)
        {
            if (player.Health < 40) Calls(f, f.Kind.Hurt);
            (f.Act, f.For, f.Landed, f.WayX, f.WayY) = (FriendAct.Strikes, 0, false, player.Body.X - f.Body.X, player.Body.Y - f.Body.Y);
            f.LookTo(f.WayX, f.WayY);
            Halt(f, dt);
            return true;
        }
        if (threat == null || f.Act == FriendAct.Waits) return false;
        double dx = threat.Body.X - f.Body.X, dy = threat.Body.Y - f.Body.Y, off = Math.Sqrt(dx * dx + dy * dy);
        if (off > f.Kind.KeepsOff * TS || far > 5 * TS * 5 * TS) return false;
        Back(f, dx, dy, off, dt);
        f.LookTo(dx, dy);
        return true;
    }

    // A blow, a shot, a spell, a hand held out: it lands when it lands, and then they rest.
    void Strike(Friend f)
    {
        FriendKind kind = f.Kind;
        if (!f.Landed && f.For >= kind.Lands)
        {
            f.Landed = true;
            if (kind.Heals > 0) Heals(f);
            else if (kind.Stray) Casts(f);
            else if (Shots.Named(kind.Shoots) is { } shot)
            {
                (double wx, double wy) = Leads(f, shot);
                s.Flight.Loose(shot, f, f.Body.X + wx * 6, f.Body.Y + wy * 4, wx * 100, wy * 100);
            }
            else if (Blows.Named(kind.Blow) is { } blow)
            {
                s.Sounds.At(blow.Sound, f.Body.X, f.Body.Y);
                int hits = s.Fighting.Blow(f, blow, f.WayX, f.WayY);
                if (blow.Lands.Length > 0) s.Sounds.At(blow.Lands, f.Body.X, f.Body.Y);
                if (kind.Who == Folk.Ulf) Tell(FriendMoment.Slams, f.Body.X + f.WayX * 11, f.Body.Y + f.WayY * 11 + 3);
                if (hits > 0 && s.Mobs.All.Any(m => m.Id == f.After && !m.Alive)) Calls(f, kind.Falls);
            }
        }
        if (f.For < kind.Lasts) return;
        (f.Act, f.For, f.Rest) = (FriendAct.Follows, 0, f.Chance.Between(kind.RestsFrom, kind.RestsTo));
    }

    // Which way to shoot so that it meets whatever they are after: beasts go round one now (decision 0171), and a hunter aims at where one will be.
    (double X, double Y) Leads(Friend f, ShotKind shot)
    {
        Being? at = s.Dare.Foe(f.Body.X, f.Body.Y);
        foreach (Mob m in s.Mobs.All)
            if (m.Id == f.After && m.Alive) at = m;
        if (at == null) return (f.WayX, f.WayY);
        double dx = at.Body.X - f.Body.X, dy = at.Body.Y - f.Body.Y, takes = Math.Min(0.7, Math.Sqrt(dx * dx + dy * dy) / (shot.Speed * TS));
        (dx, dy) = (dx + at.Body.VX * takes, dy + at.Body.VY * takes);
        double far = Math.Sqrt(dx * dx + dy * dy);
        return far < 1e-6 ? (f.WayX, f.WayY) : (dx / far, dy / far);
    }

    void Heals(Friend f)
    {
        Player player = s.Player;
        if (!player.Alive) return;
        player.Health = Math.Min(player.MaxHealth, player.Health + f.Kind.Heals);
        s.Sounds.At(Cues.FriendHeals, player.Body.X, player.Body.Y);
        Tell(FriendMoment.Heals, player.Body.X, player.Body.Y);
    }

    // One of the five that sleep in Villads' staff: a star; three small ones; the flower that holds whatever stands in it; a whale; and flowers.
    void Casts(Friend f)
    {
        Being? mob = s.Dare.Foe(f.Body.X, f.Body.Y);
        foreach (Mob m in s.Mobs.All)
            if (m.Id == f.After && m.Alive) mob = m;
        (double x, double y) = (f.Body.X + f.WayX * 8, f.Body.Y + f.WayY * 6 - 4);
        (double dx, double dy) = mob == null ? (f.WayX * 100, f.WayY * 100) : (mob.Body.X - x, mob.Body.Y - y);
        switch (f.Spell)
        {
            case 0:
                (double sx, double sy) = Leads(f, Shots.Named("stray-star")!);
                s.Flight.Loose(Shots.Named("stray-star")!, f, x, y, sx * 100, sy * 100);
                break;
            case 1:
                for (int k = -1; k <= 1; k++) s.Flight.Loose(Shots.Named("small-star")!, f, x, y, dx - dy * 0.26 * k, dy + dx * 0.26 * k);
                break;
            case 2: s.Flight.Loose(Shots.Named("bloom-seed")!, f, x, y, dx, dy); break;
            case 3:
                s.Flight.Loose(Shots.Named("star-calf")!, f, x, y, dx, dy);
                Says("Did you see that? So did I!", true);
                break;
            default:
                s.Sounds.At(Cues.FlowersPop, x, y);
                Tell(FriendMoment.Flowers, x + f.WayX * 10, y + f.WayY * 8);
                Says(One(f, Friends.Salutes), true);
                break;
        }
    }

    // Something called out in a fight, not oftener than one can listen to.
    void Calls(Friend f, string[] words)
    {
        if (s.Clock < f.NextCall) return;
        f.NextCall = s.Clock + 5.5;
        Says(One(f, words), false);
    }
}
