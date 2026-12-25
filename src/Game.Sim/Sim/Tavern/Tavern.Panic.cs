// The house when the Stranger gets up (Tavern.cs is the hub; Sim/Dare is the fight; decision 0149; the owner: "Barkeeper hides behind bar - panic across the room!"). As his wings open a fright goes through the hall, from him outwards: whoever it reaches drops what they are at and runs to a place to hide (TavernHides), each to
// one of their own. Holger ducks behind his bar. Two finish their game, and one sleeps through all of it. When it is over they come out again, one after the other, and go on with their evening.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>How fast the fright goes through the hall, in pixels a second; and how much faster one runs than one walks.</summary>
    public const double FrightPace = 210, Runs = 2.5;

    /// <summary>True for a place in the hall, given in art pixels of the world, or no more than so far out of it.</summary>
    public bool InHall(double x, double y, double margin) => State is { } st && InHall(st, x - st.X * TS, y - st.Y * TS, margin);

    // How far every tile of the hollow is from a place in it, in tenths of a tile along the way one walks (TavernMap.From).
    internal ushort[] FarFrom(double x, double y) => map.From(Math.Clamp((int)Math.Floor(x / TS), 0, TavernMap.Wide - 1), Math.Clamp((int)Math.Floor(y / TS), 0, TavernMap.High - 1));

    static bool InHall(TavernState st, double x, double y, double margin = 0)
    {
        (int x0, int y0, int x1, int y1) = AmberhollowPlan.Hall;
        return x >= x0 * TS - margin && x < (x1 + 1) * TS + margin && y >= y0 * TS - margin && y < (y1 + 1) * TS + margin;
    }

    /// <summary>True for whoever is not to be moved: the two at their game, and whoever sleeps by the fire.</summary>
    public static bool Unmoved(Guest g) => g.There && g.Spot >= 0 && (g.Who is Folk.Frode or Folk.Agnete && AmberhollowPlan.Spots[g.Spot].Kind is TavernSpotKind.Dice or TavernSpotKind.Board || g.Who == Folk.Jonas && AmberhollowPlan.Spots[g.Spot].Kind == TavernSpotKind.Hearth);

    // His wings have opened: whoever serves lets go of the tray.
    internal void Scare(TavernState st)
    {
        (st.Plays, st.PlaysFor) = (false, 0);
        foreach (Guest g in st.People) (g.Carries, g.Serves, g.ForYou) = (0, Folk.None, false);
        s.Sounds.At(Cues.TavernScream, (st.X + 31) * TS, (st.Y + 13) * TS);
    }

    // Whether somebody's evening is not their own just now: they stand and stare, run, or hide. Then this is all of their tick.
    bool Frightened(TavernState st, Guest g, double dt)
    {
        if (g.Hide >= 0)
        {
            g.For += dt;
            if (g.Step != GuestStep.There) Walk(st, g, dt);
            else if (!s.Dare.Scares && g.For >= g.Stays) Next(st, g);
            return true;
        }
        if (!s.Dare.Scares || g.Who == Folk.Stranger || !InHall(st, g.X, g.Y) || Unmoved(g)) return false;
        DareState fight = s.Dare.State!;
        double dx = g.X - (fight.Him.Body.X - st.X * TS), dy = g.Y - (fight.Him.Body.Y - st.Y * TS);
        // It takes a moment to reach them, and they stand rooted until then.
        if (fight.Since < Math.Sqrt(dx * dx + dy * dy) / FrightPace + 0.05 * ((int)g.Who % 6))
        {
            g.For += dt;
            return true;
        }
        int hide = Refuge(st, g);
        if (hide < 0) return true;
        TavernHide to = TavernHides.All[hide];
        GoTo(g, to.FromX, to.FromY, to.X, to.Y, to.Way, 9999);
        g.Hide = hide;
        return true;
    }

    // The place nearest to them that nobody has. Holger has his bar, and nobody sends him anywhere else.
    static int Refuge(TavernState st, Guest g)
    {
        int nearest = -1;
        double least = double.MaxValue;
        for (int k = 0; k < TavernHides.All.Count; k++)
        {
            TavernHide hide = TavernHides.All[k];
            bool taken = false;
            foreach (Guest other in st.People) taken |= other != g && other.Hide == k;
            if (taken) continue;
            double dx = hide.X - g.X, dy = (hide.Y - g.Y) * 1.2, far = Math.Sqrt(dx * dx + dy * dy);
            // Behind the bar is for the house first: whoever has no business there thinks of it last.
            if (hide.Kind == TavernHideKind.Behind) far += g.Who == Folk.Holger ? -400 : g.Who == Folk.Liv ? 0 : 60;
            if (far < least) (least, nearest) = (far, k);
        }
        return nearest;
    }

    // It is over: they look out, one after the other.
    void ComeOut(TavernState st)
    {
        foreach (Guest g in st.People)
            if (g.Hide >= 0) (g.For, g.Stays) = (0, st.Chance.Between(1.6, 6.5));
    }

    /// <summary>Where somebody is who hides behind the bar and could throw a mug, in art pixels of the world: Holger, or whoever else is there; nothing if nobody is.</summary>
    internal (double X, double Y)? BehindTheBar(TavernState st)
    {
        Guest? who = null;
        foreach (Guest g in st.People)
            if (g.Hide >= 0 && g.There && TavernHides.All[g.Hide].Kind == TavernHideKind.Behind && (who == null || g.Who == Folk.Holger)) who = g;
        return who == null ? null : (st.X * TS + who.X, st.Y * TS + who.Y);
    }
}
