// What the swords do that there is only one of, beside their strokes (decisions 0238 and 0244; Content's Feat.cs says what each does, FeatKinds.cs how much of it). It comes with the last stroke of a row, of two or of three, so one always knows when: stones that dig themselves up out of the ground, fire that bursts along it, a star that comes down where one points, one long step and the petals after it, a cart down a line there is not, a call that drives them all away. What flies is a shot
// (Flight.cs), of the blade and not of a bow; what goes over the ground by itself is a FeatAt, here.
//
// What is under way is hashed and, as shots are, not saved. It decides nothing by chance that is not the session's own.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Feats
{
    const int TS = World.TS;

    /// <summary>How long a star is on its way down; and how far out a call is as it begins, in art pixels.</summary>
    public const double StarFalls = 0.46, CallFrom = 12;

    // How far out what goes on from a stroke sets out: from where the blade has just been, a little within its edge.
    const double AtTheEdge = 2.4 * TS, FromTheHand = 1.55 * TS;

    /// <summary>For how long petals hang where somebody went through, until they cut.</summary>
    public const double PetalsHang = 0.40;

    /// <summary>How many shots there may be in the air for one more splinter to fly, and one in how many lumps of jelly has a coin in it.</summary>
    const int MostSplinters = 70, CoinIn = 9;

    readonly GameSession s;
    readonly List<FeatAt> all = [];
    int nextId = 1;

    // Whether this stroke has met somebody: that is shown once a stroke, however many it goes through.
    bool met;

    public Feats(GameSession session)
    {
        s = session;
        s.Fighting.Landed += Fell;
    }

    public IReadOnlyList<FeatAt> All => all;

    /// <summary>What happens there, for whoever shows it: the moment, where, which way, and which of so many.</summary>
    public event Action<FeatMoment, double, double, double, double, int>? Told;

    // ---- a stroke ----

    /// <summary>A stroke of whatever is in the hand begins: it has met nobody yet.</summary>
    internal void Begins() => met = false;

    /// <summary>A stroke of such a sword lands, or is over, or both, towards what is aimed at, and has hit so many: with the last of a row comes what it does (decision 0244).</summary>
    internal void Stroke(Player p, ItemKind item, BlowKind blow, double wayX, double wayY, int hits, bool over, bool lands)
    {
        if (blow.Then.Length > 0 || FeatKinds.Of(item.Feat) is not { } of) return;
        // (What comes only if the blade has met somebody waits until that has gone all its way, and so does the call, or it would drive them off before the blade is there.)
        if (of.Feat is Feat.Sting or Feat.Call ? !over : !lands) return;
        double far = Math.Sqrt(wayX * wayX + wayY * wayY), x = p.Body.X, y = p.Body.Y;
        if (far < 1e-6) (wayX, wayY, far) = (0, 1, 1);
        double dx = wayX / far, dy = wayY / far;
        switch (of.Feat)
        {
            case Feat.Stones: Begins(p, of, x, y, dx, dy, 0); break;
            case Feat.Feathers: Fan(p, of, dx, dy, of.Many, 0.70); break;
            case Feat.Jelly: Fan(p, of, dx, dy, of.Many, 0.42, from: 2 * TS); break;
            case Feat.Light: Fan(p, of, dx, dy, 1, 0, from: AtTheEdge); break;
            case Feat.Tide: Fan(p, of, dx, dy, 1, 0, from: FromTheHand); break;
            case Feat.Sting: if (hits > 0) Fan(p, of, dx, dy, 1, 0); break;
            case Feat.Fire or Feat.Roots: Begins(p, of, x, y, dx, dy, 0); break;
            case Feat.Stars:
                double at = Math.Min(far, of.Far * TS);
                Begins(p, of, x + dx * at, y + dy * at, dx, dy, 0);
                s.Sounds.At(Cues.StarsCome, x + dx * at, y + dy * at);
                break;
            case Feat.Petals:
                Begins(p, of, x, y, dx, dy, of.Far * TS);
                s.Sounds.At(Cues.PetalStep, x, y);
                Tell(FeatMoment.Steps, x, y, dx, dy, 0);
                break;
            case Feat.Lunge:
                Begins(p, of, x, y, dx, dy, of.Far * TS);
                s.Sounds.At(Cues.PetalStep, x, y, 0.8);
                break;
            case Feat.Cart:
                Begins(p, of, x + dx * AtTheEdge, y + dy * AtTheEdge, dx, dy, of.Far * TS);
                s.Sounds.At(Cues.GhostCart, x, y);
                Tell(FeatMoment.CartGoes, x, y, dx, dy, 0);
                break;
            case Feat.Call:
                Begins(p, of, x, y, dx, dy, 0);
                s.Sounds.At(Cues.WhaleCalls, x, y);
                Tell(FeatMoment.Calls, x, y, dx, dy, 0);
                break;
        }
    }

    // So many shots of it, side by side.
    void Fan(Player p, FeatKind of, double dx, double dy, int many, double apart, double from = 10)
    {
        if (Shots.Named(of.Shot) is not { } shot) return;
        // (Out along the blade; but never from the far side of a wall.)
        if (Collision.FirstTile(s.World, p.Body.X, p.Body.Y, p.Body.X + dx * from, p.Body.Y + dy * from, Layers.Terrain) != null) from = 4;
        for (int k = 0; k < many; k++)
        {
            (double ax, double ay) = Turned(dx, dy, (k - (many - 1) / 2.0) * apart);
            s.Flight.Loose(shot, p, p.Body.X + dx * from, p.Body.Y + dy * from, ax, ay, heard: k == 0);
        }
    }

    void Begins(Player p, FeatKind of, double x, double y, double dx, double dy, double far, double since = 0) =>
        all.Add(new FeatAt { Id = nextId++, Of = of, X = x, Y = y, DirX = dx, DirY = dy, Far = far, Since = since, Harm = of.Harm * p.Strikes });

    /// <summary>A creature does what a sword does (BlowKind.Drives; decision 0266).</summary>
    internal void Drives(Mob by, Feat what, double dx, double dy)
    {
        if (FeatKinds.Of(what) is { } of) all.Add(new FeatAt { Id = nextId++, Of = of, By = by, X = by.Body.X, Y = by.Body.Y, DirX = dx, DirY = dy, Harm = of.Harm });
    }

    static (double X, double Y) Turned(double x, double y, double by)
    {
        (double sin, double cos) = Math.SinCos(by);
        return (x * cos - y * sin, x * sin + y * cos);
    }

    // ---- whom it has hit ----

    /// <summary>How much harder it hits somebody just there: the warden's light in the dark, the captain's with the sea about one's feet.</summary>
    internal double Harder(Player p, Being target) => p.Held.IsEmpty ? 1 : Items.Of(p.Held.Item).Feat switch
    {
        Feat.Light => s.Census.Lit(Num.FloorToInt(target.Body.X / TS), Num.FloorToInt(target.Body.Y / TS)) ? 1 : FeatKinds.InTheDark,
        Feat.Tide => Tiles.IsWade[s.World.GetTile(TileLayer.Ground, Num.FloorToInt(p.Body.X / TS), Num.FloorToInt((p.Body.Y + p.Body.HalfH) / TS))] ? FeatKinds.InTheSea : 1,
        _ => 1,
    };

    /// <summary>The blade itself has hit somebody.</summary>
    internal void Met(Player p, Being target, double dx, double dy)
    {
        if (p.Held.IsEmpty || FeatKinds.Of(Items.Of(p.Held.Item).Feat) is not { } of) return;
        if (!met) Tell(FeatMoment.Met, target.Body.X, target.Body.Y, dx, dy, (int)of.Feat);
        met = true;
        // What flies off a club of old bones comes down where he stands, a moment later (decision 0284).
        if (of.Feat == Feat.Rattle) Begins(p, of, target.Body.X, target.Body.Y, dx, dy, 0);
        if (of.Feat == Feat.Sting && target is Mob mob)
        {
            (mob.StungFor, mob.Stings) = (FeatKinds.StungFor, Math.Min(FeatKinds.StungMost, mob.Stings + 1));
            Tell(FeatMoment.Stung, mob.Body.X, mob.Body.Y, dx, dy, mob.Id);
        }
    }

    // Somebody has fallen: by the geode's they burst, whoever or whatever of it it was.
    void Fell(HitLanded hit)
    {
        if (!hit.Killed || hit.By is not Player p || p.Held.IsEmpty || hit.Target is not Mob || FeatKinds.Of(Items.Of(p.Held.Item).Feat) is not { Feat: Feat.Splinters } of || Shots.Named(of.Shot) is not { } splinter) return;
        double x = hit.Target.Body.X, y = hit.Target.Body.Y;
        const int Many = 6;
        for (int k = 0; k < Many && s.Flight.All.Count < MostSplinters; k++)
        {
            (double sin, double cos) = Math.SinCos(2 * Math.PI * (k + 0.5) / Many);
            s.Flight.Loose(splinter, p, x, y, cos, sin, heard: false).Struck.Add(hit.Target);
        }
        s.Sounds.At(Cues.GeodeBursts, x, y);
        Tell(FeatMoment.Bursts, x, y, 0, 0, 0);
    }

    /// <summary>What flew from such a sword has hit somebody, or is at its end.</summary>
    internal void Flew(Shot shot, bool hit) => Tell(hit ? FeatMoment.ShotHits : FeatMoment.ShotEnds, shot.X, shot.Y, shot.DirX, shot.DirY, Array.IndexOf(Shots.All, shot.Kind));

    /// <summary>A lump of jelly has come down and is at its end: now and then there was a coin in it.</summary>
    internal void Splats(double x, double y)
    {
        if (!s.Random.Chance(1.0 / CoinIn)) return;
        s.Drops.Coins(1, x, y);
        Tell(FeatMoment.Coin, x, y, 0, 0, 0);
    }

    // ---- what goes on by itself ----

    /// <summary>One tick: all that is under way goes on, and whoever is stung is hurt.</summary>
    public void Step(double dt)
    {
        Stings(dt);
        for (int k = all.Count - 1; k >= 0; k--)
        {
            FeatAt f = all[k];
            f.Since += dt;
            if (f.Since < 0) continue;
            switch (f.Of.Feat)
            {
                case Feat.Stones or Feat.Fire or Feat.Roots or Feat.StumpRoots or Feat.BoneHands: Comes(f); break;
                case Feat.Cart: Runs(f, dt); break;
                case Feat.Stars: Falls(f); break;
                case Feat.Petals: Petals(f, dt); break;
                case Feat.Lunge: Lunges(f, dt); break;
                case Feat.Rattle: Rattles(f); break;
                case Feat.Call: Calls(f); break;
            }
            if (f.Over && (f.Far -= dt) <= 0) all.RemoveAt(k);
        }
    }

    // It is over: from now on Far is how long it is yet to be seen.
    static void Ends(FeatAt f) => (f.Over, f.Far) = (true, f.Of.Stays);

    // One after another comes up, out along its way, until there is rock or no ground there; and each strikes a moment after its ground has moved, all that are about it, each of them once.
    void Comes(FeatAt f)
    {
        if (f.Over) return;
        FeatKind of = f.Of;
        while (f.Steps < of.Row.Length && !f.Stopped && f.Since >= f.Steps * of.Each)
        {
            (double x, double y) = f.At(of.Row[f.Steps] * TS);
            if (Collision.FirstTile(s.World, f.X, f.Y, x, y, Layers.Terrain) != null || Tiles.NoFooting(s.World.GetTile(TileLayer.Ground, Num.FloorToInt(x / TS), Num.FloorToInt(y / TS)))) { f.Stopped = true; break; }
            (string sound, double loud, FeatMoment moment) = of.Feat switch
            {
                Feat.Stones => (Cues.StoneComes, 0.75 + 0.08 * f.Steps, FeatMoment.StoneComes),
                Feat.Fire => (Cues.FireBursts, 1 - 0.18 * f.Steps, FeatMoment.FireBursts),
                Feat.BoneHands => (Cues.HandComes, 0.8, FeatMoment.HandComes),
                _ => (Cues.RootComes, 0.8, FeatMoment.RootComes),
            };
            s.Sounds.At(sound, x, y, loud);
            Tell(moment, x, y, f.DirX, f.DirY, f.Steps++);
        }
        while (f.Landed < f.Steps && f.Since >= f.Landed * of.Each + of.Strikes)
        {
            (double x, double y) = f.At(of.Row[f.Landed] * TS);
            Bites(f, x, y, (of.Broad + of.Wider * f.Landed++) * TS, 1);
        }
        if (f.Landed == f.Steps && (f.Stopped || f.Steps == of.Row.Length)) Ends(f);
    }

    /// <summary>How far out a call has run so long after it began, in art pixels: fast as it leaves, and slower.</summary>
    public static double CallAt(FeatKind of, double since) => CallFrom + (of.Far * TS - CallFrom) * Math.Pow(Math.Clamp(since / of.Fast, 0, 1), 0.7);

    // A ring runs out from whoever called, and goes where they go; whoever it comes to is driven straight away from them; not through rock.
    void Calls(FeatAt f)
    {
        if (f.Over) return;
        (f.X, f.Y) = (s.Player.Body.X, s.Player.Body.Y);
        double reach = CallAt(f.Of, f.Since);
        foreach (Being target in s.Fighting.Near(f.X - reach, f.Y - reach, f.X + reach, f.Y + reach).ToArray())
        {
            if (!Sides.Hostile(Side.Player, target.Side) || f.Struck.Contains(target)) continue;
            double dx = target.Body.X - f.X, dy = target.Body.Y - f.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > reach + target.HurtRadius || Collision.FirstTile(s.World, f.X, f.Y, target.Body.X, target.Body.Y, Layers.Terrain) != null) continue;
            (double px, double py) = far > 1e-6 ? (dx / far, dy / far) : (f.DirX, f.DirY);
            if (s.Fighting.Land(target, new Hit(f.Harm, px * f.Of.Push, py * f.Of.Push, s.Player, Breaks: true, Slight: true))) f.Struck.Add(target);
        }
        if (f.Since >= f.Of.Fast) Ends(f);
    }

    // A cart goes on over the ground, through everybody, each hit once; a wall ends it.
    void Runs(FeatAt f, double dt)
    {
        if (f.Over) return;
        double was = Math.Max(0, f.Since - dt) * f.Of.Fast * TS, now = Math.Min(f.Far, f.Since * f.Of.Fast * TS);
        (double x0, double y0) = f.At(was);
        (double x1, double y1) = f.At(now);
        bool stopped = Collision.FirstTile(s.World, x0, y0, x1, y1, Layers.Terrain) != null;
        if (!stopped) Bites(f, x1, y1, f.Of.Broad * TS, 1);
        if (!stopped && now < f.Far) return;
        // (Where it stopped, before the wall: for whoever shows it.)
        f.Far = was;
        f.Struck.Clear();
        Bites(f, x0, y0, 1.5 * TS, 0.6);
        s.Sounds.At(Cues.CartCrashes, x0, y0);
        Tell(FeatMoment.CartCrashes, x0, y0, f.DirX, f.DirY, stopped ? 1 : 0);
        Ends(f);
    }

    void Falls(FeatAt f)
    {
        if (f.Over || f.Since < StarFalls) return;
        Bites(f, f.X, f.Y, f.Of.Broad * TS, 1);
        s.Sounds.At(Cues.StarLands, f.X, f.Y);
        Tell(FeatMoment.StarLands, f.X, f.Y, f.DirX, f.DirY, 0);
        Ends(f);
    }

    // One long step, through whoever is there; and then what is left hanging there cuts.
    void Petals(FeatAt f, double dt)
    {
        if (f.Over) return;
        double takes = f.Far / (f.Of.Fast * TS);
        Player p = s.Player;
        if (f.Steps == 0)
        {
            double part = Math.Min(dt, takes - (f.Since - dt));
            if (part > 0 && p.Alive && !p.IsGoing && p.SwallowedBy == 0 && !s.OldShells.Holds)
            {
                (double x, double y) = (p.Body.X, p.Body.Y);
                p.Body.Move(s.World, f.DirX * f.Of.Fast * TS * part, f.DirY * f.Of.Fast * TS * part);
                p.SafeFor = Math.Max(p.SafeFor, 0.18);
                if (Math.Abs(p.Body.X - x) + Math.Abs(p.Body.Y - y) < 0.2) takes = 0;
            }
            if (f.Since >= takes) (f.Steps, f.Far) = (1, Math.Max(0, (p.Body.X - f.X) * f.DirX + (p.Body.Y - f.Y) * f.DirY));
        }
        if (f.Since < PetalsHang) return;
        // (All along the way they went, and a little on.)
        double long_ = f.Far + TS;
        for (double at = 0; at <= long_; at += TS * 0.6)
        {
            (double x, double y) = f.At(at);
            Bites(f, x, y, f.Of.Broad * TS, 1);
        }
        s.Sounds.At(Cues.PetalsCut, f.X + f.DirX * long_ / 2, f.Y + f.DirY * long_ / 2);
        Tell(FeatMoment.PetalsCut, f.X, f.Y, f.DirX * long_, f.DirY * long_, 0);
        Ends(f);
    }

    // One lunge (decision 0284): through whoever is there, each hit as they are passed, until it is as long as it gets or there is rock. Whoever does it cannot be hit meanwhile.
    void Lunges(FeatAt f, double dt)
    {
        if (f.Over) return;
        double takes = f.Far / (f.Of.Fast * TS), part = Math.Min(dt, takes - (f.Since - dt));
        Player p = s.Player;
        bool stopped = part <= 0 || !p.Alive || p.IsGoing || p.SwallowedBy != 0 || s.OldShells.Holds;
        if (!stopped)
        {
            (double x, double y) = (p.Body.X, p.Body.Y);
            p.Body.Move(s.World, f.DirX * f.Of.Fast * TS * part, f.DirY * f.Of.Fast * TS * part);
            p.SafeFor = Math.Max(p.SafeFor, 0.14);
            Bites(f, p.Body.X, p.Body.Y, f.Of.Broad * TS, 1);
            stopped = Math.Abs(p.Body.X - x) + Math.Abs(p.Body.Y - y) < 0.2;
        }
        if (!stopped && f.Since < takes) return;
        Tell(FeatMoment.Lunges, f.X, f.Y, p.Body.X - f.X, p.Body.Y - f.Y, 0);
        Ends(f);
    }

    void Rattles(FeatAt f)
    {
        if (f.Over || f.Since < f.Of.Strikes) return;
        Bites(f, f.X, f.Y, f.Of.Broad * TS, 1);
        s.Sounds.At(Cues.BonesFall, f.X, f.Y, 0.7);
        Tell(FeatMoment.Rattles, f.X, f.Y, f.DirX, f.DirY, 0);
        Ends(f);
    }

    // All that is hostile about a place is hit by it, once, and thrown away from there and on along its way.
    void Bites(FeatAt f, double x, double y, double reach, double much)
    {
        Being by = (Being?)f.By ?? s.Player;
        foreach (Being target in s.Fighting.Near(x - reach, y - reach, x + reach, y + reach).ToArray())
        {
            if (!Sides.Hostile(by.Side, target.Side) || f.Struck.Contains(target)) continue;
            double dx = target.Body.X - x, dy = target.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > reach + target.HurtRadius) continue;
            (double px, double py) = far > 1e-6 ? (dx / far * 0.5 + f.DirX * 0.7, dy / far * 0.5 + f.DirY * 0.7) : (f.DirX, f.DirY);
            if (s.Fighting.Land(target, new Hit(f.Harm * much, px * f.Of.Push, py * f.Of.Push, by, Breaks: f.By == null, Slight: f.By == null))) f.Struck.Add(target);
        }
    }

    // Whoever is stung is hurt twice a second, by as many stings as are in them.
    void Stings(double dt)
    {
        const double Every = 0.5;
        for (int k = 0; k < s.Mobs.All.Count; k++)
        {
            Mob mob = s.Mobs.All[k];
            if (mob.VenomedFor > 0)
            {
                double still = Math.Max(0, mob.VenomedFor - dt);
                bool smarts = Math.Floor(still / Every) != Math.Floor(mob.VenomedFor / Every);
                if (smarts && mob.Alive) s.Fighting.Land(mob, new Hit(FeatKinds.VenomHarm * Every, 0, 0, s.Player, Slight: true, Within: true));
                mob.VenomedFor = mob.Alive ? still : 0;
            }
            if (mob.StungFor <= 0) continue;
            double left = Math.Max(0, mob.StungFor - dt);
            bool now = Math.Floor(left / Every) != Math.Floor(mob.StungFor / Every);
            mob.StungFor = left;
            if (now && mob.Alive) s.Fighting.Land(mob, new Hit(FeatKinds.StungHarm * mob.Stings * Every, 0, 0, s.Player, Slight: true));
            if (left <= 0) mob.Stings = 0;
        }
    }

    void Tell(FeatMoment moment, double x, double y, double dx, double dy, int number) => Told?.Invoke(moment, x, y, dx, dy, number);

    internal ulong Mixed(ulong hash)
    {
        foreach (FeatAt f in all)
        {
            // (Its number is for its picture alone, and is counted from the opening of the world: it is not in it.)
            hash = Hashing.Mix(Hashing.Mix(hash, (uint)((int)f.Of.Feat | f.Steps << 8 | f.Landed << 16 | (f.Stopped ? 1 << 29 : 0) | (f.Over ? 1 << 30 : 0))), f.Since);
            if (f.By != null) hash = Hashing.Mix(hash, 0xB7UL + (ulong)(uint)f.By.Id);
            foreach (double v in (ReadOnlySpan<double>)[f.X, f.Y, f.DirX, f.DirY, f.Far, f.Harm]) hash = Hashing.Mix(hash, v);
        }
        return hash;
    }
}
