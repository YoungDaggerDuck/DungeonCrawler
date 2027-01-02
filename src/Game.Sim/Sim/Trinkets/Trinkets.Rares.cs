// What comes of the rare things creatures leave (decision 0284; Trinkets.cs is the hub, Items.Rares.cs has their lines): a vase that takes a blow, a scarf that hops, cold that goes out, embers that go round, a sack with a coin in it, a mask the dead believe, a jar to sit in, and the
// powder in a pick. What the others do is asked where it matters: who is stone and who is not seen (Player.Rares.cs), what comes from behind (Player.Suffers), what mends more (Player.Use), what is dug (Digging), what is dreamt (Rest).
using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Trinkets
{
    /// <summary>How long a vase takes to mend; how often the scarf hops, and the cold goes out; for how long the dead know whoever has struck one of them; and after how long a walk there is a coin in the sack; all in seconds.</summary>
    public const double VaseMends = 60, HopsEvery = 6, RimesEvery = 3, KnownFor = 20, SackEvery = 42;

    /// <summary>How far the cold goes, in tiles, for how long they are slow, and how much it hurts.</summary>
    public const double RimesFar = 2.8, RimesFor = 2.6, RimesHarm = 14;

    /// <summary>How many embers go round, how far out, and how near to one somebody is burnt, in tiles; how much it hurts, how many ticks lie between two looks; and how fast they go round, as a turn in so many seconds.</summary>
    public const int Embers = 3, EmbersEvery = 12;
    public const double EmbersOut = 1.35, EmbersNear = 0.42, EmbersHarm = 15, EmbersTurn = 2.5;

    TrinketWaits waits;

    public bool InJar => waits.InJar;

    /// <summary>For how long the vase has still to mend, in seconds; 0 while it is whole.</summary>
    public double VaseIn => waits.Vase;

    /// <summary>Where one of the embers is, so many seconds on from the last tick, in art pixels: round its wearer, seen from high up.</summary>
    public (double X, double Y) EmberAt(int k, double more)
    {
        double turn = 2 * Math.PI * ((s.Clock + more) / EmbersTurn + (double)k / Embers);
        return (s.Player.Body.X + StableMath.Cos(turn) * EmbersOut * TS, s.Player.Body.Y + StableMath.Sin(turn) * EmbersOut * TS * 0.8);
    }

    /// <summary>True for one of the dead, who takes them for one of his own.</summary>
    internal bool TakenFor(Mob mob) => waits.Known <= 0 && TheDead.Has(mob.Kind.Id) && s.Player.Bag.Has(Trick.Buried);

    void StepRares(double dt)
    {
        Player p = s.Player;
        bool mends = waits.Vase > 0;
        waits = waits with { Vase = Math.Max(0, waits.Vase - dt), Hop = Math.Max(0, waits.Hop - dt), Rime = Math.Max(0, waits.Rime - dt), Known = Math.Max(0, waits.Known - dt) };
        if (mends && waits.Vase <= 0 && p.Bag.Has(Trick.Vase)) Tell(TrinketMoment.VaseWhole, p.Body.X, p.Body.Y);
        if (waits.InJar && (!p.Alive || p.IsGoing || p.SwallowedBy != 0 || p.Held.IsEmpty || Items.Of(p.Held.Item).Trick != Trick.Jar)) LeavesJar();
        if (!p.Alive) return;
        if (p.Striding && p.Bag.Has(Trick.Sack))
        {
            waits = waits with { Sack = waits.Sack + dt };
            if (waits.Sack >= SackEvery)
            {
                waits = waits with { Sack = 0 };
                s.Drops.Coins(s.Random.Below(10) == 0 ? Money.Silver : s.Random.Between(2, 8), p.Body.X, p.Body.Y);
                Tell(TrinketMoment.SackHolds, p.Body.X, p.Body.Y);
            }
        }
        if (s.TickNo % EmbersEvery == 0 && p.Bag.Has(Trick.Embers)) Burns(p);
    }

    void Burns(Player p)
    {
        for (int k = 0; k < Embers; k++)
        {
            (double x, double y) = EmberAt(k, 0);
            double near = EmbersNear * TS;
            foreach (Being being in s.Fighting.Near(x - near, y - near, x + near, y + near).ToArray())
            {
                double dx = being.Body.X - x, dy = being.Body.Y - y, reach = near + being.HurtRadius;
                if (!Sides.Hostile(Side.Player, being.Side) || dx * dx + dy * dy > reach * reach) continue;
                (double ax, double ay) = Away(p, being);
                if (s.Fighting.Land(being, new Hit(EmbersHarm, ax * 90, ay * 90, p, Slight: true))) Tell(TrinketMoment.EmberBurns, x, y);
            }
        }
    }

    static (double X, double Y) Away(Being from, Being to)
    {
        double dx = to.Body.X - from.Body.X, dy = to.Body.Y - from.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        return far > 1e-6 ? (dx / far, dy / far) : (0, 1);
    }

    /// <summary>Something has come to them: true if what they wear keeps it off altogether. (Stone feels nothing; a vase takes one blow, and no mere smart.)</summary>
    internal bool Keeps(Player p, in Hit hit)
    {
        if (p.IsStatue)
        {
            if (!hit.Slight) p.SafeFor = Math.Max(p.SafeFor, 0.25);
            if (!hit.Slight) Tell(TrinketMoment.StatueRings, p.Body.X, p.Body.Y);
            return true;
        }
        if (!hit.Slight && Stops(p)) return true;
        if (hit.Slight || waits.Vase > 0 || !p.Bag.Has(Trick.Vase)) return false;
        waits = waits with { Vase = VaseMends };
        p.SafeFor = Math.Max(p.SafeFor, Fighting.PlayerSafeFor);
        Tell(TrinketMoment.VaseBreaks, p.Body.X, p.Body.Y);
        return true;
    }

    // Something has hurt them: whoever is in a jar is out of it, and cold goes out from whoever wears the shroud.
    void StruckRares(Player p)
    {
        if (waits.InJar) LeavesJar();
        if (waits.Rime > 0 || !p.Bag.Has(Trick.Rimes)) return;
        waits = waits with { Rime = RimesEvery };
        double far = RimesFar * TS;
        foreach (Being being in s.Fighting.Near(p.Body.X - far, p.Body.Y - far, p.Body.X + far, p.Body.Y + far).ToArray())
        {
            double dx = being.Body.X - p.Body.X, dy = being.Body.Y - p.Body.Y, reach = far + being.HurtRadius;
            if (!Sides.Hostile(Side.Player, being.Side) || dx * dx + dy * dy > reach * reach) continue;
            (double ax, double ay) = Away(p, being);
            if (s.Fighting.Land(being, new Hit(RimesHarm, ax * 130, ay * 130, p, Slight: true)) && being is Mob { Alive: true, Kind.OfTheCold: false } cold) cold.ChilledFor = Math.Max(cold.ChilledFor, RimesFor);
        }
        Tell(TrinketMoment.Rimes, p.Body.X, p.Body.Y);
    }

    /// <summary>They have struck one of the dead, and are known for a while.</summary>
    internal void IsKnown() => waits = waits with { Known = KnownFor };

    /// <summary>A shot has come to them: true if they are out of its way, a hop to the side it passes farther from.</summary>
    internal bool Dodges(Player p, Shot shot)
    {
        if (waits.Hop > 0 || shot.Owner.Side == Side.Player || shot.Kind.Hauls || !p.Bag.Has(Trick.Hops)) return false;
        double side = (p.Body.X - shot.X) * -shot.DirY + (p.Body.Y - shot.Y) * shot.DirX >= 0 ? 1 : -1;
        if (!p.HopsAside(-shot.DirY * side, shot.DirX * side) && !p.HopsAside(shot.DirY * side, -shot.DirX * side)) return false;
        waits = waits with { Hop = HopsEvery };
        Tell(TrinketMoment.HopsAside, p.Body.X, p.Body.Y);
        return true;
    }

    /// <summary>One more stroke of a pick with powder in it has met rock: true for the one with which it goes off.</summary>
    internal bool GoesOff(int every)
    {
        waits = waits with { Strokes = waits.Strokes + 1 };
        if (waits.Strokes < every) return false;
        waits = waits with { Strokes = 0 };
        return true;
    }

    // Into the jar, or out of it.
    bool UsesJar()
    {
        if (waits.InJar)
        {
            LeavesJar();
            return true;
        }
        if (s.Player.IsGoing || s.Player.SwallowedBy != 0) return false;
        waits = waits with { InJar = true };
        Tell(TrinketMoment.JarShuts, s.Player.Body.X, s.Player.Body.Y);
        return true;
    }

    void LeavesJar()
    {
        waits = waits with { InJar = false };
        Tell(TrinketMoment.JarOpens, s.Player.Body.X, s.Player.Body.Y);
    }

    ulong MixedRares(ulong h)
    {
        if (waits == default) return h;
        foreach (double v in (ReadOnlySpan<double>)[waits.Vase, waits.Hop, waits.Rime, waits.Known, waits.Sack]) h = Hashing.Mix(h, v);
        return Hashing.Mix(h, (ulong)(uint)waits.Strokes | (waits.InJar ? 1UL << 40 : 0) | 3UL << 50);
    }
}
