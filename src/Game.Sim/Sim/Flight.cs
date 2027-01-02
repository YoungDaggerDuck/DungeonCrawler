// Shots in the air (engine guide §8.5). A shot is a thing of its own: it has an owner, flies straight at a
// speed for a time, and what it does on meeting something is in its kind's numbers.
//
// Each tick a shot's circle is swept along its step, never stepped and tested: at fifty tiles a second a
// tick's step is most of a tile, and a shot that only tested where it landed would pass through a small
// creature or the corner of a wall. The first thing met on the way wins: a tile that stops shots, or a hostile
// being's circle that the shot has not hit already. A piercing shot goes on through a creature; one with
// bounces left turns in the surface it met and flies the rest of its step; any other ends.
//
//   Flight.Nails.cs   a bolt that carries whoever it meets to the rock behind, and nails them there (decision 0247)
//   Flight.Skips.cs   what goes on from one to the next, and home

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Shot
{
    public int Id { get; init; }
    public required ShotKind Kind { get; init; }
    public required Being Owner { get; set; }

    /// <summary>Its place on the ground, in art pixels, and where it was a tick ago.</summary>
    public double X, Y, PreviousX, PreviousY;

    /// <summary>The way it flies: a length of 1.</summary>
    public double DirX, DirY;

    /// <summary>Seconds of flight left.</summary>
    public double Life;

    public int BouncesLeft;

    /// <summary>How often it may still come off a wall beside that, and off nothing else (Trick.Bounces).</summary>
    public int OffWalls;

    /// <summary>How many times it has turned.</summary>
    public int Bounced;

    /// <summary>Its pace, as a share of its kind's (ShotKind.Trails), and how fast it turns on its way out, in radians a second, to one side or the other (ShotKind.Bends).</summary>
    public double Pace = 1, Bend;

    // For one that leaps (decision 0124): how many leaps it has made, how long it has been in this one, and how long this one lasts.
    public int Leapt;
    public double LeapFor, LeapLasts;

    /// <summary>How high it is over the ground, in art pixels, so far into its tick: for the picture.</summary>
    public double HighAt(double more)
    {
        double u = LeapLasts <= 0 ? 0 : Math.Clamp((LeapFor + more) / LeapLasts, 0, 1);
        return Kind.High * 4 * u * (1 - u);
    }

    /// <summary>For one on a line (ShotKind.Reels): the creature it has hit and brings back, while it has it. For a bolt that nails (ShotKind.Nails): the one it carries, and how far it has, in art pixels.</summary>
    public Mob? Caught;
    public double Carried;

    /// <summary>For one that goes on from one to the next (ShotKind.Skips): how many times it has; and, for its picture alone, where it last set out from, and how far off what it set out for was, in art pixels.</summary>
    public int Skipped;
    public double LegX, LegY, LegLong;

    /// <summary>Seconds until one that comes round again may hit whom it has hit (ShotKind.Again).</summary>
    public double AgainIn;

    /// <summary>Everything it has hit already: a shot hits a thing once.</summary>
    public List<Being> Struck { get; } = [];
}

/// <summary>A place where something leaping came down: what it was, where and which way, and when. For the client to show; nothing in the simulation reads it back.</summary>
public readonly record struct Splash(ShotKind Kind, double X, double Y, double DirX, double DirY, bool Last);

public sealed partial class Flight(GameSession s)
{
    readonly List<Shot> all = [];

    public IReadOnlyList<Shot> All => all;

    /// <summary>
    /// The number the next shot will have. A save carries it; shots in flight are not saved, since each is
    /// gone within a second (decision 0024).
    /// </summary>
    public int NextId { get; internal set; } = 1;

    /// <summary>Raised as a shot goes back out of a frost mirror (decision 0283), for the client to show.</summary>
    public event Action<Shot>? Mirrored;

    /// <summary>Raised as something that leaps comes down.</summary>
    public event Action<Splash>? CameDown;

    /// <summary>Looses a shot from a place towards a direction, whose length is how far off what is aimed at is. It takes its owner's side and never hits its owner.</summary>
    public Shot Loose(ShotKind kind, Being owner, double x, double y, double dirX, double dirY, bool heard = true)
    {
        double length = Math.Sqrt(dirX * dirX + dirY * dirY), far = length;
        if (length < 1e-9) (dirX, dirY, length) = (0, 1, 1);
        var shot = new Shot
        {
            Id = NextId++, Kind = kind, Owner = owner, X = x, Y = y, PreviousX = x, PreviousY = y,
            DirX = dirX / length, DirY = dirY / length, Life = kind.Life, BouncesLeft = kind.Bounces, LegX = x, LegY = y, LegLong = far,
            // Off a wall, once, for whoever wears a slime's button (decision 0211): what flies straight and does not come back.
            OffWalls = owner is Player { Bag: var worn } && kind.Leaps == 0 && !kind.Returns && !kind.Magic && worn.Has(Trick.Bounces) ? 1 : 0,
        };
        if (kind.Leaps > 0) shot.LeapLasts = Math.Max(0.12, (kind.Aimed ? Math.Min(far, kind.Leap * World.TS) : kind.Leap * World.TS) / (kind.Speed * World.TS));
        all.Add(shot);
        if (heard) s.Sounds.At(kind.Sound, x, y);
        return shot;
    }

    /// <summary>True while a shot that comes back to the one who loosed it is out.</summary>
    public bool IsOut(Being owner)
    {
        foreach (Shot shot in all)
            if (shot.Owner == owner && shot.Kind.Returns) return true;
        return false;
    }

    /// <summary>
    /// A great wind from a place (decision 0149): what the player's side has in the air within so far of it is turned about and blown away from it, and does not get far.
    /// </summary>
    public void BlowBack(double x, double y, double within)
    {
        foreach (Shot shot in all)
        {
            double dx = shot.X - x, dy = shot.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
            if (shot.Owner.Side != Side.Player || far > within) continue;
            if (far > 0.5) (shot.DirX, shot.DirY) = (dx / far, dy / far);
            shot.Life = Math.Min(shot.Life, 0.25);
        }
    }

    // It turns for home: what it hit going out it may hit again, and it has a whole life to get back in.
    static void TurnBack(Shot shot)
    {
        shot.Bounced = 1;
        shot.Life = shot.Kind.Life;
        shot.Struck.Clear();
    }

    /// <summary>One tick: every shot flies its step.</summary>
    public void Step(double dt)
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Shot shot = all[i];
            (shot.PreviousX, shot.PreviousY) = (shot.X, shot.Y);
            if (shot.Kind.Leaps > 0)
            {
                if (Leap(shot, dt)) all.RemoveAt(i);
                continue;
            }
            if (shot.Kind.Nails > 0 && shot.Caught != null)
            {
                if (Carry(shot, dt)) all.RemoveAt(i);
                continue;
            }
            if (shot.Kind.Returns)
            {
                // Half its life out it turns; and once turned it makes for its owner, wherever they are, and is home when it is there.
                if (shot.Bounced == 0 && shot.Life <= shot.Kind.Life / 2)
                {
                    TurnBack(shot);
                    Leg(shot, shot.Owner.Body.X, shot.Owner.Body.Y);
                }
                if (shot.Bounced > 0)
                {
                    double hx = shot.Owner.Body.X - shot.X, hy = shot.Owner.Body.Y - shot.Y, far = Math.Sqrt(hx * hx + hy * hy);
                    if (!shot.Owner.Alive || far <= shot.Kind.Speed * World.TS * dt + 2)
                    {
                        if (shot.Kind.Reels) s.Sounds.At(Cues.HarpoonHome, shot.X, shot.Y, 0.6);
                        if (shot.Kind.Skips > 0) s.Sounds.At(Cues.SkimmerHome, shot.X, shot.Y, 0.7);
                        Home?.Invoke(shot);
                        all.RemoveAt(i);
                        continue;
                    }
                    (shot.DirX, shot.DirY) = (hx / far, hy / far);
                    if (shot.Kind.Reels) Reel(shot, far, dt);
                }
            }
            if (shot.Bend != 0 && shot.Bounced == 0)
            {
                (double sin, double cos) = Math.SinCos(shot.Bend * dt);
                (shot.DirX, shot.DirY) = (shot.DirX * cos - shot.DirY * sin, shot.DirX * sin + shot.DirY * cos);
            }
            if (shot.Kind.Gathers && shot.Bounced > 0) Gather(shot);
            if (shot.Kind.Seeks > 0) Seek(shot, dt);
            if (shot.AgainIn > 0 && (shot.AgainIn -= dt) <= 0) shot.Struck.Clear();
            bool ended = Fly(shot, shot.Kind.Speed * shot.Pace * World.TS * dt);
            shot.Life -= dt;
            if (!ended && shot.Life > 0) continue;
            all.RemoveAt(i);
            if (!ended && shot.Kind.Clings > 0) s.Kit.Tell(KitMoment.LeafFalls, shot.X, shot.Y);
            if (shot.Kind.OfABlade) s.Feats.Flew(shot, hit: false);
            // (One that bursts wets, or burns, whoever stands by; whom it hit has had theirs.)
            if (shot.Kind.Burst > 0) ComeDown(shot, last: true, Beside);
            // What can be picked up and thrown again lies where it ended, a little back from what stopped it (decision 0236).
            if (Items.Named(shot.Kind.Litters) is { } litter && (shot.Kind.LittersOneIn <= 1 || shot.Owner is Player && shot.Struck.Count == 0 && Luck.One(s.Random, shot.Kind.LittersOneIn))) s.Drops.Burst(litter.Id, 1, shot.X - shot.DirX * 3, shot.Y - shot.DirY * 3);
        }
    }

    /// <summary>How far one that seeks sees whom it is for, in tiles.</summary>
    const double SeesFar = 7;

    // It turns to the nearest there is for it, whom it has not just hit: at once to one before it, slower to one behind.
    void Seek(Shot shot, double dt)
    {
        Being? nearest = null;
        double least = SeesFar * World.TS;
        foreach (Being being in s.Fighting.Near(shot.X - least, shot.Y - least, shot.X + least, shot.Y + least))
        {
            if (being == shot.Owner || !being.Alive || !Sides.Hostile(shot.Owner.Side, being.Side) || being.Airborne || shot.Struck.Contains(being) || being is Mob { Asleep: true }) continue;
            double dx = being.Body.X - shot.X, dy = being.Body.Y - shot.Y, far = Math.Sqrt(dx * dx + dy * dy);
            // (Whoever is behind it counts as farther off than they are.)
            if (far > 1e-6 && (dx * shot.DirX + dy * shot.DirY) / far < -0.2) far *= 1.6;
            if (far < least) (least, nearest) = (far, being);
        }
        if (nearest == null) return;
        double tx = nearest.Body.X - shot.X, ty = nearest.Body.Y - shot.Y, off = Math.Atan2(shot.DirX * ty - shot.DirY * tx, shot.DirX * tx + shot.DirY * ty), turn = Math.Clamp(off, -shot.Kind.Seeks * dt, shot.Kind.Seeks * dt);
        (double sin, double cos) = Math.SinCos(turn);
        (shot.DirX, shot.DirY) = (shot.DirX * cos - shot.DirY * sin, shot.DirX * sin + shot.DirY * cos);
    }

    /// <summary>How near the one who threw it a creature on the line is let go, how far behind it one may be before it slips off, and how near a thing that lies about must be to come along, in tiles; and for how long whoever was brought in stands there, in seconds.</summary>
    const double LetsGo = 1.5, SlipsOff = 1.4, Gathers = 0.85, Dazed = 0.45;

    // On its way home it brings what it hit along, over the ground as that would go itself: a wall holds it, and it slips off. And whatever lies near its way comes too.
    void Reel(Shot shot, double far, double dt)
    {
        if (shot.Caught is { } mob)
        {
            double dx = shot.X - mob.Body.X, dy = shot.Y - mob.Body.Y, off = Math.Sqrt(dx * dx + dy * dy);
            if (!mob.Alive || off > SlipsOff * World.TS || far < LetsGo * World.TS)
            {
                if (mob.Alive) mob.Held = Math.Max(mob.Held, Dazed);
                shot.Caught = null;
            }
            else
            {
                double step = Math.Min(off, shot.Kind.Speed * World.TS * dt * 1.2);
                if (off > 0.01) mob.Body.Move(s.World, dx / off * step, dy / off * step);
                (mob.Body.VX, mob.Body.VY) = (0, 0);
                mob.Held = Math.Max(mob.Held, 0.1);
            }
        }
        Gather(shot);
    }

    // Whatever lies near its way comes along with it.
    void Gather(Shot shot)
    {
        for (int k = 0; k < s.Drops.All.Count; k++)
        {
            Drop drop = s.Drops.All[k];
            double dx = drop.Body.X - shot.X, dy = drop.Body.Y - shot.Y;
            if (dx * dx + dy * dy <= Gathers * Gathers * World.TS * World.TS) (drop.Body.VX, drop.Body.VY) = (shot.DirX * shot.Kind.Speed * World.TS, shot.DirY * shot.Kind.Speed * World.TS);
        }
    }

    // One that leaps (decision 0124) goes on its way through the air, over whatever is low, over pits and water and over creatures; a wall in its way brings it down before it. Where each leap
    // ends it comes down. It gives back whether that was the last of it.
    bool Leap(Shot shot, double dt)
    {
        double step = shot.Kind.Speed * World.TS * dt, x1 = shot.X + shot.DirX * step, y1 = shot.Y + shot.DirY * step;
        bool stopped = false;
        if (!shot.Kind.Over && Collision.FirstTile(s.World, shot.X, shot.Y, x1, y1, Layers.Terrain) is { } wall)
        {
            double back = Math.Max(0, wall.T - 0.02);
            (x1, y1, stopped) = (shot.X + shot.DirX * step * back, shot.Y + shot.DirY * step * back, true);
        }
        (shot.X, shot.Y) = (x1, y1);
        shot.LeapFor += dt;
        if (!stopped && shot.LeapFor < shot.LeapLasts - dt / 2) return false;
        shot.Leapt++;
        bool last = stopped || shot.Leapt >= shot.Kind.Leaps;
        ComeDown(shot, last);
        shot.LeapFor = 0;
        shot.Struck.Clear();
        return last;
    }

    // How much more a player's shot harms: by their skill, and by the rings they wear, of which one is for what is shot and another for what a wand does (decision 0205).
    internal static double Times(Player? player, ShotKind kind) => player == null ? 1 : kind.OfABlade ? player.Strikes : player.Times(Skill.Ranged)
        * (1 + player.Bag.FromRings(kind.Magic ? RingGift.Magic : RingGift.Ranged) + (kind.Magic ? player.Bag.Of(static k => k.Magic) : player.Bag.Of(static k => k.Ranged)) + player.Sunned);

    /// <summary>How much of its harm whoever stands by one that bursts has of it.</summary>
    const double Beside = 0.6;

    // Everything hostile round the place it comes down is hit once: pushed away from it, and held if it holds.
    void ComeDown(Shot shot, bool last, double much = 1)
    {
        ShotKind kind = shot.Kind;
        double reach = kind.Burst * World.TS;
        var player = shot.Owner as Player;
        double harm = kind.Harm * Times(player, kind) * much;
        foreach (Being target in s.Fighting.Near(shot.X - reach, shot.Y - reach, shot.X + reach, shot.Y + reach).ToArray())
        {
            if (target == shot.Owner || !Sides.Hostile(shot.Owner.Side, target.Side) || shot.Struck.Contains(target)) continue;
            double dx = target.Body.X - shot.X, dy = target.Body.Y - shot.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > reach + target.HurtRadius) continue;
            (double px, double py) = far > 1e-6 ? (dx / far, dy / far) : (shot.DirX, shot.DirY);
            if (!s.Fighting.Land(target, new Hit(harm, px * kind.Push, py * kind.Push, shot.Owner, Ails: kind.Ails, AilsFor: kind.AilsFor, Flies: true))) continue;
            player?.Train(shot.Kind.OfABlade ? Skill.Melee : Skill.Ranged, shot.Kind.OfABlade ? Skills.MeleeExperience : Skills.RangedExperience);
            if (kind.Holds > 0 && target is Mob mob) mob.Held = Math.Max(mob.Held, kind.Holds);
            if (kind.Chills > 0 && target is Mob { Alive: true, Kind.OfTheCold: false } cold) cold.ChilledFor = Math.Max(cold.ChilledFor, kind.Chills);
        }
        s.Sounds.At(kind.Bursts, shot.X, shot.Y, 0.9);
        if (last) s.Kit.ComesDown(kind, shot.X, shot.Y, wild: shot.Owner is Mob);
        if (last && CloudKinds.Named(kind.Clouds) is { } cloud) s.Clouds.Begins(cloud, shot.X, shot.Y, shot.Owner);
        if (last && kind is { OfABlade: true, Leaps: > 0 }) s.Feats.Splats(shot.X, shot.Y);
        CameDown?.Invoke(new Splash(kind, shot.X, shot.Y, shot.DirX, shot.DirY, last));
    }

    // Flies a shot a distance, meeting what is on the way. It gives back whether the shot ended.
    bool Fly(Shot shot, double distance)
    {
        // What goes home from one to the next goes over everything.
        if (shot.Kind.Skips > 0 && shot.Bounced > 0)
        {
            (shot.X, shot.Y) = (shot.X + shot.DirX * distance, shot.Y + shot.DirY * distance);
            return false;
        }
        // A shot turns a few times at most in one step, however it is hemmed in.
        for (int turn = 0; turn < 8 && distance > 1e-9; turn++)
        {
            double x1 = shot.X + shot.DirX * distance, y1 = shot.Y + shot.DirY * distance;

            // The first tile that stops shots: walls, and not low things or edges.
            double first = double.PositiveInfinity;
            (double nx, double ny) = (0.0, 0.0);
            if (Collision.FirstTile(s.World, shot.X, shot.Y, x1, y1, Layers.Terrain) is { } wall)
                (first, nx, ny) = (wall.T, wall.NormalX, wall.NormalY);

            // The first hostile circle not yet struck. Equal ones go by number: Near gives them in that order.
            Being? met = null;
            foreach (Being being in s.Fighting.Near(shot.X, shot.Y, x1, y1))
            {
                if (shot.Kind.Reels && shot.Bounced > 0) break; // its line is short, and its head points away
                if (being == shot.Owner || !Sides.Hostile(shot.Owner.Side, being.Side) || being.Airborne || shot.Struck.Contains(being)) continue;
                if (Meets(shot.X, shot.Y, x1, y1, being.Body.X, being.Body.Y, being.HurtRadius + shot.Kind.Radius) is not { } t || t >= first) continue;
                (first, met) = (t, being);
            }

            if (double.IsPositiveInfinity(first))
            {
                (shot.X, shot.Y) = (x1, y1);
                return false;
            }

            // Up to what it met.
            (shot.X, shot.Y) = (shot.X + shot.DirX * distance * first, shot.Y + shot.DirY * distance * first);
            distance *= 1 - first;

            // (Out of its way with a hop, and it flies on: decision 0284.)
            if (met is Player hops && s.Trinkets.Dodges(hops, shot))
            {
                shot.Struck.Add(hops);
                continue;
            }
            if (met is Player wearer && s.Trinkets.Mirrors(wearer, shot))
            {
                // Out of the mirror, the way it came, and it is the player's from now on.
                (shot.Owner, shot.DirX, shot.DirY, shot.Life, shot.Bounced) = (wearer, -shot.DirX, -shot.DirY, Math.Max(shot.Life, shot.Kind.Life * 0.8), 0);
                shot.Struck.Clear();
                shot.Struck.Add(wearer);
                s.Sounds.At(Cues.Mirrored, shot.X, shot.Y);
                Mirrored?.Invoke(shot);
                return false;
            }
            if (met != null)
            {
                shot.Struck.Add(met);
                // The player's shots harm more as their ranged skill goes up, and teach it when they land (decision 0035).
                Player? player = shot.Owner as Player;
                double harm = shot.Kind.Harm * (shot.Kind.Returns && shot.Bounced > 0 ? shot.Kind.HomeHarder : 1) * Times(player, shot.Kind) * (shot.Kind.OfABlade && player != null ? s.Feats.Harder(player, met) : 1);
                if (shot.Kind.Clings > 0 && met is Mob struck) Cling(shot, struck, player);
                double push = shot.Kind.PushHome > 0 && shot.Bounced > 0 ? shot.Kind.PushHome : shot.Kind.Push;
                bool landed = s.Fighting.Land(met, new Hit(harm, shot.DirX * push, shot.DirY * push, shot.Owner, Slight: shot.Kind.Many > 1 || shot.Kind.Nails > 0, Ails: shot.Kind.Ails, AilsFor: shot.Kind.AilsFor, Flies: true));
                if (landed)
                    player?.Train(shot.Kind.OfABlade ? Skill.Melee : Skill.Ranged, shot.Kind.OfABlade ? Skills.MeleeExperience : Skills.RangedExperience);
                if (shot.Kind.Reels)
                {
                    // It has it, and comes home with it.
                    TurnBack(shot);
                    shot.Caught = met is Mob { Kind: { Rooted: false, Tether: <= 0 } } ? met as Mob : null;
                    return false;
                }
                Met?.Invoke(shot, met);
                if (landed && met is Mob hurt) s.Fighting.Lays(hurt, shot.Kind.Venom, shot.Kind.Floors);
                if (shot.Kind.Splinters.Length > 0) Splinter(shot, met);
                if (landed && shot.Kind.Arcs > 0) Arcs(shot, met, harm * shot.Kind.ArcsHarm);
                if (shot.Kind.Binds > 0 && met is Mob { Alive: true, Kind.Flies: false } bound)
                {
                    bound.BoundFor = Math.Max(bound.BoundFor, shot.Kind.Binds);
                    s.Sounds.At(Cues.SilkBinds, bound.Body.X, bound.Body.Y);
                }
                if (shot.Kind.Chills > 0 && met is Mob { Alive: true, Kind.OfTheCold: false } cold) cold.ChilledFor = Math.Max(cold.ChilledFor, shot.Kind.Chills);
                // (A thread that has met the player draws them in to whoever cast it: she means to bite them as they get there.)
                if (shot.Kind.Hauls && met is Player caught && shot.Owner is Mob { Alive: true } weaver && caught.DrawnTo(weaver)) Ploys.Fetches(weaver, s);
                // (Through whoever falls of it a bolt goes on.)
                if (shot.Kind.Nails > 0 && !met.Alive) continue;
                if (shot.Kind.Nails > 0 && TakesAlong(shot, met)) return false;
                if (shot.Kind.Skips > 0)
                {
                    GoesOn(shot, offRock: false);
                    return false;
                }
                if (shot.Kind.Again > 0) shot.AgainIn = shot.Kind.Again;
                if (shot.Kind.OfABlade) s.Feats.Flew(shot, hit: true);
                if (shot.Kind.Most > 0 && shot.Struck.Count >= shot.Kind.Most) return true;
                if (shot.Kind.Pierces) continue;
                // (Whom it has hit it leaves, and goes home: an eel spear, decision 0284.)
                if (shot.Kind.Returns)
                {
                    if (shot.Bounced == 0) TurnBack(shot);
                    shot.Struck.Add(met);
                    return false;
                }
                if (shot.BouncesLeft <= 0) return true;
                // Off the round edge of its circle.
                double rx = shot.X - met.Body.X, ry = shot.Y - met.Body.Y, r = Math.Sqrt(rx * rx + ry * ry);
                (nx, ny) = r < 1e-9 ? (-shot.DirX, -shot.DirY) : (rx / r, ry / r);
            }
            else
            {
                s.Sounds.At(shot.Kind.Lands, shot.X, shot.Y, 0.7);
                if (shot.Kind.Clings > 0) s.Kit.Tell(KitMoment.LeafBreaks, shot.X, shot.Y);
                Met?.Invoke(shot, null);
                if (shot.Kind.Skips > 0)
                {
                    double into = shot.DirX * nx + shot.DirY * ny;
                    (shot.DirX, shot.DirY, shot.X, shot.Y) = (shot.DirX - 2 * into * nx, shot.DirY - 2 * into * ny, shot.X + nx * 0.01, shot.Y + ny * 0.01);
                    GoesOn(shot, offRock: true);
                    return false;
                }
                if (shot.Kind.Returns && shot.Bounced == 0)
                {
                    (shot.X, shot.Y) = (shot.X + nx * 0.01, shot.Y + ny * 0.01);
                    TurnBack(shot);
                    return false;
                }
                if (shot.BouncesLeft <= 0 && shot.OffWalls <= 0) return true;
                // (It has flown for some of its life: come off the wall it has at least half of it again.)
                if (shot.BouncesLeft <= 0) (shot.OffWalls, shot.BouncesLeft, shot.Life) = (shot.OffWalls - 1, 1, Math.Max(shot.Life, shot.Kind.Life / 2));
            }

            // A bounce mirrors the direction in the surface met, and the shot flies the rest of its step.
            double along = shot.DirX * nx + shot.DirY * ny;
            (shot.DirX, shot.DirY) = (shot.DirX - 2 * along * nx, shot.DirY - 2 * along * ny);
            shot.BouncesLeft--;
            shot.Bounced++;
            // A hair off the surface, so that the rest of the step does not meet the same thing at once.
            (shot.X, shot.Y) = (shot.X + nx * 0.01, shot.Y + ny * 0.01);
        }
        return false;
    }

    // Where it has hit somebody it is in pieces, and they go on beyond them.
    void Splinter(Shot shot, Being met)
    {
        if (Shots.Named(shot.Kind.Splinters) is not { } piece) return;
        for (int k = 0; k < piece.Many; k++)
        {
            double aside = (k - (piece.Many - 1) / 2.0) * piece.Fan;
            Loose(piece, shot.Owner, shot.X, shot.Y, shot.DirX - shot.DirY * aside, shot.DirY + shot.DirX * aside, heard: false).Struck.Add(met);
        }
    }

    // Leaves cling to whom one hits, for a while. The next that hits them sets all of them flying, and everything hostile about them is hurt as well (ShotKind.Clings, decision 0237).
    void Cling(Shot shot, Mob mob, Player? player)
    {
        ShotKind kind = shot.Kind;
        if (mob.Leafy <= 0)
        {
            (mob.Leafy, mob.Iced) = (kind.Clings, kind.Chills > 0);
            s.Kit.Tell(mob.Iced ? KitMoment.HatchetSticks : KitMoment.LeavesCling, shot.X, shot.Y, mob.Id);
            return;
        }
        bool iced = mob.Iced;
        (mob.Leafy, mob.Iced) = (0, false);
        double reach = kind.Sheds * World.TS, x = mob.Body.X, y = mob.Body.Y, harm = kind.ShedsHarm * Times(player, kind);
        s.Kit.Tell(iced ? KitMoment.HatchetBursts : KitMoment.LeavesFly, x, y, mob.Id);
        foreach (Being target in s.Fighting.Near(x - reach, y - reach, x + reach, y + reach).ToArray())
        {
            if (target == shot.Owner || !Sides.Hostile(shot.Owner.Side, target.Side)) continue;
            double dx = target.Body.X - x, dy = target.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > reach + target.HurtRadius) continue;
            (double px, double py) = far > 1e-6 ? (dx / far, dy / far) : (shot.DirX, shot.DirY);
            s.Fighting.Land(target, new Hit(harm, px * kind.Push * 2, py * kind.Push * 2, shot.Owner, Slight: true, Flies: true));
            if (iced && target is Mob { Alive: true, Kind.OfTheCold: false } cold) cold.ChilledFor = Math.Max(cold.ChilledFor, kind.Chills);
        }
    }

    /// <summary>Raised as lightning leaps from one to another (decision 0284): from where to where, in art pixels.</summary>
    public event Action<double, double, double, double>? Arced;

    // From whom it has hit lightning leaps to the nearest besides, and on from that one, so many times; not through rock.
    void Arcs(Shot shot, Being from, double harm)
    {
        double far = shot.Kind.ArcsFar * World.TS;
        Being last = from;
        for (int k = 0; k < shot.Kind.Arcs; k++)
        {
            Being? next = null;
            double least = far;
            foreach (Being being in s.Fighting.Near(last.Body.X - far, last.Body.Y - far, last.Body.X + far, last.Body.Y + far))
            {
                if (being == shot.Owner || !being.Alive || !Sides.Hostile(shot.Owner.Side, being.Side) || shot.Struck.Contains(being)) continue;
                double dx = being.Body.X - last.Body.X, dy = being.Body.Y - last.Body.Y, off = Math.Sqrt(dx * dx + dy * dy);
                if (off < least && Collision.FirstTile(s.World, last.Body.X, last.Body.Y, being.Body.X, being.Body.Y, Layers.Terrain) == null) (least, next) = (off, being);
            }
            if (next == null) return;
            shot.Struck.Add(next);
            Arced?.Invoke(last.Body.X, last.Body.Y, next.Body.X, next.Body.Y);
            if (k == 0) s.Sounds.At(Cues.LightningLeaps, next.Body.X, next.Body.Y, 0.5);
            s.Fighting.Land(next, new Hit(harm, 0, 0, shot.Owner, Slight: true, Flies: true));
            last = next;
        }
    }

    // Where along the line from (x0, y0) to (x1, y1) a point first comes within `radius` of (cx, cy): from 0 to
    // 1, or nothing. A line that starts inside meets it at 0.
    static double? Meets(double x0, double y0, double x1, double y1, double cx, double cy, double radius)
    {
        double dx = x1 - x0, dy = y1 - y0, fx = x0 - cx, fy = y0 - cy;
        double c = fx * fx + fy * fy - radius * radius;
        if (c <= 0) return 0;
        double a = dx * dx + dy * dy, b = 2 * (fx * dx + fy * dy);
        if (a < 1e-12 || b >= 0) return null; // not moving, or moving away
        double under = b * b - 4 * a * c;
        if (under < 0) return null;
        double t = (-b - Math.Sqrt(under)) / (2 * a);
        return t is >= 0 and <= 1 ? t : null;
    }
}
