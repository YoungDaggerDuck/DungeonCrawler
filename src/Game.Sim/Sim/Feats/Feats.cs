// What the swords do that there is only one of, beside their stroke (decision 0238; Content's Feat.cs says what each does, FeatKinds.cs how much of it). A stroke that lands counts, and at every second, third or fifth what it does comes: teeth of rock, a wave of fire, falling stars, a cart, a whale. What flies is a shot like any other
// (Flight.cs), of the blade and not of a bow; what goes over the ground by itself is a FeatAt, here.
//
// How far one has come with the sword in hand is saved and hashed; what is under way is hashed and, as shots are, not saved. It decides nothing by chance that is not the session's own.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Feats
{
    const int TS = World.TS;

    /// <summary>How long a star is on its way down; how far one tooth of rock is from the next, in tiles, and how far out the first is.</summary>
    public const double StarFalls = 0.46, FangsApart = 0.78, FangsFrom = 1.5;

    /// <summary>For how long petals hang where somebody went through, until they cut; and for how long each thing is yet to be seen when it is over.</summary>
    public const double PetalsHang = 0.40, Lingers = 0.7;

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

    /// <summary>Which sword was struck with last, and how far one has come with it: strokes since the whole of it came, or coals alight, or stings.</summary>
    public ushort With { get; private set; }
    public int Count { get; private set; }

    /// <summary>What happens there, for whoever shows it: the moment, where, which way, and which of so many.</summary>
    public event Action<FeatMoment, double, double, double, double, int>? Told;

    // ---- a stroke ----

    /// <summary>A stroke of such a sword has landed, towards what is aimed at, and hit so many.</summary>
    internal void Stroke(Player p, ItemKind item, double wayX, double wayY, int hits)
    {
        met = false;
        if (FeatKinds.Of(item.Feat) is not { } of) return;
        if (With != item.Id) (With, Count) = (item.Id, 0);
        double far = Math.Sqrt(wayX * wayX + wayY * wayY), x = p.Body.X, y = p.Body.Y;
        if (far < 1e-6) (wayX, wayY, far) = (0, 1, 1);
        double dx = wayX / far, dy = wayY / far;
        switch (of.Feat)
        {
            case Feat.Fangs: if (Whole(of)) Begins(p, of, x, y, dx, dy, of.Far * TS); break;
            case Feat.Feathers or Feat.Jelly: Fan(p, of, dx, dy, 1, 0); break;
            case Feat.Light: if (Whole(of)) Fan(p, of, dx, dy, 1, 0, from: 1.5 * TS); break;
            case Feat.Tide: if (Whole(of)) Fan(p, of, dx, dy, 1, 0, from: TS); break;
            case Feat.Fire:
                if (Count >= of.Every)
                {
                    Count = 0;
                    Begins(p, of, x + dx * TS * 0.6, y + dy * TS * 0.6, dx, dy, of.Far * TS);
                    s.Sounds.At(Cues.FireWave, x, y);
                    Tell(FeatMoment.Burns, x, y, dx, dy, 0);
                }
                else if (hits > 0)
                {
                    Count++;
                    s.Sounds.At(Count < of.Every ? Cues.CoalLights : Cues.CoalsAlight, x, y);
                    Tell(Count < of.Every ? FeatMoment.Coal : FeatMoment.Alight, x, y, dx, dy, Count);
                }
                break;
            case Feat.Stars:
                if (!Whole(of)) break;
                double at = Math.Min(far, of.Far * TS);
                Begins(p, of, x + dx * at, y + dy * at, dx, dy, 0);
                s.Sounds.At(Cues.StarsCome, x + dx * at, y + dy * at);
                break;
            case Feat.Petals:
                if (!Whole(of)) break;
                Begins(p, of, x, y, dx, dy, of.Far * TS);
                s.Sounds.At(Cues.PetalStep, x, y);
                Tell(FeatMoment.Steps, x, y, dx, dy, 0);
                break;
            case Feat.Cart:
                if (!Whole(of)) break;
                Begins(p, of, x + dx * TS * 0.7, y + dy * TS * 0.7, dx, dy, of.Far * TS);
                s.Sounds.At(Cues.GhostCart, x, y);
                Tell(FeatMoment.CartGoes, x, y, dx, dy, 0);
                break;
            case Feat.Whale:
                if (!Whole(of)) break;
                Begins(p, of, x + dx * TS * 0.9, y + dy * TS * 0.9, dx, dy, Math.Clamp(far - TS * 0.9, 2 * TS, of.Far * TS));
                break;
        }
    }

    // Whether this stroke is the one at which the whole of it comes.
    bool Whole(FeatKind of)
    {
        if (++Count < of.Every) return false;
        Count = 0;
        return true;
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

    static (double X, double Y) Turned(double x, double y, double by)
    {
        (double sin, double cos) = Math.SinCos(by);
        return (x * cos - y * sin, x * sin + y * cos);
    }

    // ---- whom it has hit ----

    /// <summary>How much harder it hits somebody just there: the watchers' light in the dark, the captain's with the sea about one's feet.</summary>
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
        if (of.Feat == Feat.Sting && target is Mob mob)
        {
            (mob.StungFor, mob.Stings) = (FeatKinds.StungFor, Math.Min(FeatKinds.StungMost, mob.Stings + 1));
            Tell(FeatMoment.Stung, mob.Body.X, mob.Body.Y, dx, dy, mob.Id);
            if (With != p.Held.Item) (With, Count) = (p.Held.Item, 0);
            if (Whole(of) && Shots.Named(of.Shot) is { } bee) s.Flight.Loose(bee, p, p.Body.X, p.Body.Y, dx - dy * 0.8, dy + dx * 0.8);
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
        s.Drops.Burst(Items.Coin, 1, x, y);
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
                case Feat.Fangs: Fangs(f); break;
                case Feat.Fire: Runs(f, dt); break;
                case Feat.Cart: Runs(f, dt); break;
                case Feat.Stars: Falls(f); break;
                case Feat.Petals: Petals(f, dt); break;
                case Feat.Whale: Leaps(f); break;
            }
            if (f.Over && (f.Far -= dt) <= 0) all.RemoveAt(k);
        }
    }

    // It is over: from now on Far is how long it is yet to be seen.
    static void Ends(FeatAt f) => (f.Over, f.Far) = (true, Lingers);

    // One tooth after another, each as it breaks out, until there is a wall or no ground.
    void Fangs(FeatAt f)
    {
        while (!f.Over && f.Since >= f.Steps * FangsApart / f.Of.Fast)
        {
            double far = (FangsFrom + f.Steps * FangsApart) * TS;
            (double x, double y) = f.At(far);
            int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
            if (far > f.Far + TS || s.World.IsWall(tx, ty) || Tiles.NoFooting(s.World.GetTile(TileLayer.Ground, tx, ty))) { Ends(f); return; }
            f.Steps++;
            Bites(f, x, y, f.Of.Broad * TS, 1);
            s.Sounds.At(Cues.FangBreaks, x, y, f.Steps == 1 ? 1 : 0.7);
            Tell(FeatMoment.Fang, x, y, f.DirX, f.DirY, f.Steps);
        }
    }

    // A wave of fire or a cart goes on over the ground, through everybody, each hit once; a wall ends it.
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
        if (f.Of.Feat == Feat.Cart)
        {
            f.Struck.Clear();
            Bites(f, x0, y0, 1.5 * TS, 0.6);
            s.Sounds.At(Cues.CartCrashes, x0, y0);
            Tell(FeatMoment.CartCrashes, x0, y0, f.DirX, f.DirY, stopped ? 1 : 0);
        }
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

    // It comes up, goes over everybody, and comes down with all it weighs.
    void Leaps(FeatAt f)
    {
        if (f.Over) return;
        if (f.Steps == 0)
        {
            f.Steps = 1;
            Bites(f, f.X, f.Y, TS, 0.4);
            f.Struck.Clear();
            s.Sounds.At(Cues.WhaleLeaps, f.X, f.Y);
            Tell(FeatMoment.WhaleRises, f.X, f.Y, f.DirX, f.DirY, 0);
        }
        if (f.Since < f.Of.Fast) return;
        (double x, double y) = f.At(f.Far);
        Bites(f, x, y, f.Of.Broad * TS, 1);
        s.Sounds.At(Cues.WhaleFalls, x, y);
        Tell(FeatMoment.WhaleLands, x, y, f.DirX, f.DirY, 0);
        Ends(f);
    }

    // All that is hostile about a place is hit by it, once, and thrown away from there and on along its way.
    void Bites(FeatAt f, double x, double y, double reach, double much)
    {
        foreach (Being target in s.Fighting.Near(x - reach, y - reach, x + reach, y + reach).ToArray())
        {
            if (!Sides.Hostile(Side.Player, target.Side) || f.Struck.Contains(target)) continue;
            double dx = target.Body.X - x, dy = target.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > reach + target.HurtRadius) continue;
            (double px, double py) = far > 1e-6 ? (dx / far * 0.5 + f.DirX * 0.7, dy / far * 0.5 + f.DirY * 0.7) : (f.DirX, f.DirY);
            if (s.Fighting.Land(target, new Hit(f.Harm * much, px * f.Of.Push, py * f.Of.Push, s.Player, Breaks: true, Slight: true))) f.Struck.Add(target);
        }
    }

    // Whoever is stung is hurt twice a second, by as many stings as are in them.
    void Stings(double dt)
    {
        const double Every = 0.5;
        for (int k = 0; k < s.Mobs.All.Count; k++)
        {
            Mob mob = s.Mobs.All[k];
            if (mob.StungFor <= 0) continue;
            double left = Math.Max(0, mob.StungFor - dt);
            bool now = Math.Floor(left / Every) != Math.Floor(mob.StungFor / Every);
            mob.StungFor = left;
            if (now && mob.Alive) s.Fighting.Land(mob, new Hit(FeatKinds.StungHarm * mob.Stings * Every, 0, 0, s.Player, Slight: true));
            if (left <= 0) mob.Stings = 0;
        }
    }

    void Tell(FeatMoment moment, double x, double y, double dx, double dy, int number) => Told?.Invoke(moment, x, y, dx, dy, number);

    internal void Resume(ushort with, int count) => (With, Count) = (with, count);

    internal ulong Mixed(ulong hash)
    {
        if (With != Items.None) hash = Hashing.Mix(hash, (ulong)With << 16 | (uint)Count);
        foreach (FeatAt f in all)
        {
            hash = Hashing.Mix(Hashing.Mix(hash, (ulong)(uint)f.Id << 32 | (uint)((int)f.Of.Feat | f.Steps << 8 | (f.Over ? 1 << 30 : 0))), f.Since);
            foreach (double v in (ReadOnlySpan<double>)[f.X, f.Y, f.DirX, f.DirY, f.Far, f.Harm]) hash = Hashing.Mix(hash, v);
        }
        return hash;
    }
}
