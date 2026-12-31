// The cranes of lantern paper (Kit.cs is the hub; decision 0247; the item is Items.Shooters.cs, what one does as it strikes the line "paper-crane" of Shots.cs). Thrown up, three of them go round whoever threw them, a third of the ring apart; and while somebody hostile is near and in
// sight they dive, one after another, each at the nearest whom no other is diving at yet, and unfold in light where they strike: whom they dive at is hit, and whoever stands by has half of it. Whoever throws again fills up the three. They stay a while, if nobody comes.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Kit
{
    public const int MostCranes = 3;

    /// <summary>For how long they stay; how far from whoever threw them somebody may be that they dive at, in tiles; for how long they are on their way up; how long a dive takes; and how long after one the next begins, in seconds.</summary>
    public const double CranesStay = 14, CranesSee = 6.5, CranesRise = 0.5, DiveLasts = 0.26, DivesApart = 0.4;

    /// <summary>How wide and how deep the ring they go round is, and how high over the ground, in art pixels; how fast they go round, in radians a second; and how quickly they come into it.</summary>
    public const double RingWide = 31, RingDeep = 17, RingHigh = 20, RoundIn = 3.7, IntoRing = 13;

    /// <summary>How much of its harm whoever stands by has of one.</summary>
    const double ByTheCrane = 0.5;

    readonly List<PaperCrane> cranes = [];

    // How long it is until the next may dive, in seconds.
    double cranesRest;

    static readonly ShotKind craneKind = Shots.Named("paper-crane")!;

    /// <summary>Those in the air.</summary>
    public IReadOnlyList<PaperCrane> Cranes => cranes;

    bool ThrowsUp()
    {
        if (cranes.Count >= MostCranes) return false;
        Player p = s.Player;
        for (int place = 0; place < MostCranes; place++)
        {
            if (cranes.Exists(c => c.Place == place)) continue;
            double x = p.Body.X + (p.Heading == Heading.West ? -6 : 6), y = p.Body.Y + 1;
            cranes.Add(new PaperCrane { Place = place, X = x, Y = y, H = 9, PreviousX = x, PreviousY = y, PreviousH = 9, Dives = -1 });
        }
        cranes.Sort(static (a, b) => a.Place.CompareTo(b.Place));
        Tell(KitMoment.CranesUp, p.Body.X, p.Body.Y - 12);
        return true;
    }

    void StepCranes(double dt)
    {
        if (cranes.Count == 0)
        {
            cranesRest = 0;
            return;
        }
        Player p = s.Player;
        cranesRest = cranesRest - dt < dt / 2 ? 0 : cranesRest - dt;
        double into = 1 - StableMath.Exp(-IntoRing * dt);
        for (int k = cranes.Count - 1; k >= 0; k--)
        {
            PaperCrane c = cranes[k];
            c = c with { PreviousX = c.X, PreviousY = c.Y, PreviousH = c.H, Since = c.Since + dt };
            if (c.Dives >= 0)
            {
                c = Dive(c, dt);
                if (c.Dives < DiveLasts - dt / 2) cranes[k] = c;
                else
                {
                    cranes.RemoveAt(k);
                    Unfolds(c);
                }
                continue;
            }
            double dx = p.Body.X - c.X, dy = p.Body.Y - c.Y;
            if (!p.Alive || c.Since >= CranesStay || dx * dx + dy * dy > 26.0 * TS * 26 * TS)
            {
                cranes.RemoveAt(k);
                Tell(KitMoment.CraneFolds, c.X, c.Y - c.H, c.Place);
                continue;
            }
            double turn = Math.Tau * c.Place / MostCranes + RoundIn * s.Clock, ringX = p.Body.X + RingWide * StableMath.Cos(turn), ringY = p.Body.Y + 2 + RingDeep * StableMath.Sin(turn);
            cranes[k] = c with { X = c.X + (ringX - c.X) * into, Y = c.Y + (ringY - c.Y) * into, H = c.H + (RingHigh - c.H) * into };
        }
        if (cranesRest > 0) return;
        // The one that is nearest to whom it is for dives first: the least way to go is the straightest.
        if (Prey() is not { } prey) return;
        int best = -1;
        double least = double.MaxValue;
        for (int k = 0; k < cranes.Count; k++)
        {
            double dx = prey.Body.X - cranes[k].X, dy = prey.Body.Y - cranes[k].Y, far = dx * dx + dy * dy;
            if (cranes[k].Dives < 0 && cranes[k].Since >= CranesRise && far < least) (best, least) = (k, far);
        }
        if (best < 0) return;
        PaperCrane goes = cranes[best];
        cranes[best] = goes with { Dives = 0, After = prey.Id, FromX = goes.X, FromY = goes.Y, FromH = goes.H, ToX = prey.Body.X, ToY = prey.Body.Y };
        cranesRest = DivesApart;
        Tell(KitMoment.CraneDives, goes.X, goes.Y - goes.H, goes.Place);
    }

    // Down it comes in a bow: up a little first, and faster and faster.
    PaperCrane Dive(in PaperCrane c, double dt)
    {
        double dives = c.Dives + dt, v = Math.Min(1, dives / DiveLasts), e = v * v * (1.6 - 0.6 * v);
        (double toX, double toY) = Still(c.After, c.ToX, c.ToY) is { } prey ? (prey.Body.X, prey.Body.Y) : (c.ToX, c.ToY);
        return c with { Dives = dives, ToX = toX, ToY = toY, X = c.FromX + (toX - c.FromX) * e, Y = c.FromY + (toY - c.FromY) * e, H = c.FromH + (7 - c.FromH) * e + 13 * StableMath.Sin(Math.PI * e) * (1 - 0.4 * e) };
    }

    // Whoever it dives at, if they are still about: near where they were a tick ago.
    Being? Still(int id, double x, double y)
    {
        foreach (Being being in s.Fighting.Near(x - 2 * TS, y - 2 * TS, x + 2 * TS, y + 2 * TS))
            if (being.Id == id && being.Alive) return being;
        return null;
    }

    void Unfolds(in PaperCrane c)
    {
        Player p = s.Player;
        double harm = craneKind.Harm * Flight.Times(p, craneKind), reach = craneKind.Burst * TS, wayX = c.ToX - c.FromX, wayY = c.ToY - c.FromY, way = Math.Sqrt(wayX * wayX + wayY * wayY);
        if (way > 1e-6) (wayX, wayY) = (wayX / way, wayY / way);
        foreach (Being being in s.Fighting.Near(c.X - reach, c.Y - reach, c.X + reach, c.Y + reach).ToArray())
        {
            double dx = being.Body.X - c.X, dy = being.Body.Y - c.Y, off = Math.Sqrt(dx * dx + dy * dy);
            bool meant = being.Id == c.After;
            if (!meant && off > reach + being.HurtRadius * 0.5 || !Sides.Hostile(p.Side, being.Side) || !meant && Flight.LiesLow(being)) continue;
            (double px, double py) = meant || off < 1e-6 ? (wayX, wayY) : (dx / off, dy / off);
            if (s.Fighting.Land(being, new Hit(harm * (meant ? 1 : ByTheCrane), px * craneKind.Push, py * craneKind.Push, p, Slight: true)) && meant) p.Train(Skill.Ranged, Skills.RangedExperience);
        }
        Tell(KitMoment.CraneUnfolds, c.X, c.Y, c.Place);
    }

    // Whom the next is for: the nearest to whoever threw them, in sight; one no other is diving at, if there is one.
    Being? Prey()
    {
        Player p = s.Player;
        Being? best = null;
        double least = double.MaxValue, reach = CranesSee * TS;
        foreach (Being being in s.Fighting.Near(p.Body.X - reach, p.Body.Y - reach, p.Body.X + reach, p.Body.Y + reach))
        {
            if (!being.Alive || being.Airborne || !Sides.Hostile(p.Side, being.Side) || Flight.LiesLow(being)) continue;
            double dx = being.Body.X - p.Body.X, dy = being.Body.Y - p.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > reach || !Collision.Clear(s.World, p.Body.X, p.Body.Y, being.Body.X, being.Body.Y)) continue;
            if (cranes.Exists(c => c.Dives >= 0 && c.After == being.Id)) far += reach;
            if (far < least) (least, best) = (far, being);
        }
        return best;
    }
}
