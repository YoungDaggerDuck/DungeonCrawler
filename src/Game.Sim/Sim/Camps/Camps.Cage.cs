// The cage in a raven camp (Camps.cs is the hub; decision 0216). Its bolt is on the outside: E opens it, whoever is about. The first time in a world it is the tavern's postman, who has been missed there (Tavern.Days.cs asks): he waits by the cage until it is quiet, says his thanks, marks a place on the player's map that he
// saw as they carried him by, and goes; from then on he is at the Sleepy Mole again. After him it is a beast of the moss: that does not wait. It runs down whichever of them it can reach, and then it is gone.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Camps
{
    /// <summary>Who sits there the first time.</summary>
    public const Folk Captive = Folk.Viggo;

    /// <summary>How fast a freed beast runs, in art pixels a second; what it does to whoever it runs into; how many of them, and for how long.</summary>
    public const double TramplesAt = 178, TramplesHarm = 34, TramplesFor = 7;
    public const int TramplesMost = 5;

    /// <summary>How long after he has been let out he says his thanks, if it is quiet; how long he stays then; and how fast he goes.</summary>
    public const double Breathes = 1.2, Stands = 6.5, Walks = 52;

    // Whoever has just been let out; and how far it has come with the postman: 0 he goes about his round, 1 they have him, 2 he has been let out.
    Freed? freed;
    int seized;

    public Freed? Out => freed;

    /// <summary>Raised as he says something.</summary>
    public event Action<string>? Says;

    void Cage(Camp c, bool open)
    {
        if (c.Setting.Cage is not { } cage) return;
        for (int north = 0; north < 2; north++)
            for (int east = 0; east < 3; east++) s.World.SetTile(TileLayer.Object, c.X + cage.X + east, c.Y + cage.Y - north, Tiles.CampCage, Tiles.PartState(Tiles.CampCage, east, north, open ? 1 : 0));
    }

    /// <summary>The cage, by any of its tiles: opened, if somebody is in it.</summary>
    internal bool OpensCage(int x, int y)
    {
        Camp? c = all.Find(k => k.Here && k.Captive > 0 && k.Setting.Cage is { } g && x >= k.X + g.X && x < k.X + g.X + 3 && y <= k.Y + g.Y && y > k.Y + g.Y - 2);
        if (c?.Setting.Cage is not { } cage || freed != null) return false;
        int what = c.Captive;
        c.Captive = 0;
        c.Angry = true;
        Cage(c, open: true);
        double px = (c.X + cage.X + 1.5) * TS, py = (c.Y + cage.Y + 1) * TS;
        freed = new Freed { Camp = c.Number, What = what };
        freed.Self.Put(px + 6, py + 5, SpotWay.South);
        s.Sounds.At(Cues.CageOpens, px, py - 10);
        Tell(CampMoment.CageOpens, px, py, what);
        if (what == 1)
        {
            seized = 2;
            Says?.Invoke(c.Alive != 0 ? "Behind you!" : "Is it over? It is over.");
        }
        return true;
    }

    void StepFreed(double dt)
    {
        if (freed is not { } f || Of(f.Camp) is not { } c) return;
        f.For += dt;
        if (f.What == 1) Thanks(f, c, dt);
        else Tramples(f, c, dt);
    }

    void Thanks(Freed f, Camp c, double dt)
    {
        Walker w = f.Self;
        (w.PreviousX, w.PreviousY) = (w.X, w.Y);
        if (!f.Leaves)
        {
            // He stays where he is until none of them is left.
            if (c.Alive != 0) f.For = Math.Min(f.For, Breathes);
            else if (f.For >= Breathes && f.Met == 0)
            {
                f.Met = 1;
                w.Turn(s.Player.Body.X - w.X, s.Player.Body.Y - w.Y);
                bool told = Marks(c);
                Says?.Invoke(told ? "The post is late. I know. I saw a place as they carried me past it. There, on your map." : "The post is late. I know. You are the first who came to look.");
                s.Drops.Coins(18, w.X, w.Y - 6);
            }
            else if (f.For >= Breathes + Stands)
            {
                f.Leaves = true;
                Says?.Invoke("At the Sleepy Mole the next one is on me.");
            }
            return;
        }
        // Out by the way they came in, and away.
        (double x, double y) = Door(c);
        bool there = s.Wayfinding.Walk(w, x, y, Walks, dt, out bool lost);
        if (!there && !lost && f.For < 60) return;
        Tell(CampMoment.FreedGoes, w.X, w.Y);
        freed = null;
    }

    (double X, double Y) Door(Camp c)
    {
        for (int y = 0; y < c.Layout.High; y++)
            if (c.Layout.Rows[y].IndexOf('+') is >= 0 and var x) return ((c.X + x + 0.5) * TS, (c.Y + y + 0.6) * TS);
        return ((c.X + c.Layout.Wide / 2.0) * TS, (c.Y + c.Layout.High) * TS);
    }

    // The nearest place to the camp the player knows nothing of, on their map.
    bool Marks(Camp c)
    {
        if (s.Generation.Plan is not { } plan) return false;
        ChartPlace? best = null;
        long least = long.MaxValue;
        foreach (Laid laid in plan.Landmarks.Everywhere())
        {
            string name = plan.Structures.All[laid.Kind].Kind.Name;
            var place = new ChartPlace(name, laid.X, laid.Y, laid.Width, laid.Height);
            if (HermitLines.Of(name) == null || CampPlan.Of(name) >= 0 || s.Chart.Knows(place)) continue;
            long dx = place.Middle.X - c.X, dy = place.Middle.Y - c.Y, far = dx * dx + dy * dy;
            if (far < least) (least, best) = (far, place);
        }
        if (best is not { } found) return false;
        s.Chart.Tell(found);
        return true;
    }

    // A beast that has been in a cage: at one of them after another, and then out.
    void Tramples(Freed f, Camp c, double dt)
    {
        Walker w = f.Self;
        (w.PreviousX, w.PreviousY) = (w.X, w.Y);
        double aimX = 0, aimY = 0, least = 11 * TS * 11 * TS;
        bool any = false;
        if (!f.Leaves)
            foreach (Mob mob in s.Mobs.All)
            {
                if (mob.Camp != c.Number || !mob.Alive) continue;
                double dx = mob.Body.X - w.X, dy = mob.Body.Y - w.Y, d = dx * dx + dy * dy;
                if (d < least && !(d > 1 && mob.SafeFor > 0.2)) (least, aimX, aimY, any) = (d, dx, dy, true);
            }
        if (!any || f.For > TramplesFor || f.Met >= TramplesMost)
        {
            f.Leaves = true;
            (double x, double y) = Door(c);
            if (!s.Wayfinding.Walk(w, x, y, TramplesAt * 0.8, dt, out bool lost) && !lost && f.For < TramplesFor + 12) return;
            Tell(CampMoment.FreedGoes, w.X, w.Y);
            freed = null;
            return;
        }
        // It turns only so fast: it runs past them, and comes round again.
        double far = Math.Max(1e-6, Math.Sqrt(aimX * aimX + aimY * aimY)), turn = Math.Min(1, 7 * dt);
        (f.DX, f.DY) = (f.DX + (aimX / far - f.DX) * turn, f.DY + (aimY / far - f.DY) * turn);
        double n = Math.Max(1e-6, Math.Sqrt(f.DX * f.DX + f.DY * f.DY)), nx = w.X + f.DX / n * TramplesAt * dt, ny = w.Y + f.DY / n * TramplesAt * dt;
        bool Free(double x, double y) => Wayfinding.Open(s.World, Num.FloorToInt(x / TS), Num.FloorToInt(y / TS));
        if (!Free(nx, ny)) (nx, ny) = Free(nx, w.Y) ? (nx, w.Y) : Free(w.X, ny) ? (w.X, ny) : (w.X, w.Y);
        w.Walked += Math.Sqrt((nx - w.X) * (nx - w.X) + (ny - w.Y) * (ny - w.Y));
        w.Turn(nx - w.X, ny - w.Y);
        (w.X, w.Y) = (nx, ny);
        for (int k = s.Mobs.All.Count - 1; k >= 0; k--)
        {
            Mob mob = s.Mobs.All[k];
            if (mob.Camp != c.Number || !mob.Alive || mob.SafeFor > 0) continue;
            double dx = mob.Body.X - w.X, dy = mob.Body.Y - w.Y;
            if (dx * dx + dy * dy > 17 * 17) continue;
            f.Met++;
            s.Fighting.Land(mob, new Hit(TramplesHarm, f.DX / n * 260, f.DY / n * 260, s.Player));
            s.Sounds.At(Cues.CageTramples, mob.Body.X, mob.Body.Y);
            Tell(CampMoment.Tramples, mob.Body.X, mob.Body.Y, mob.Id);
        }
    }
}
