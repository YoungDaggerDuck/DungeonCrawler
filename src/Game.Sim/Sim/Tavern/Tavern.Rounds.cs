// What somebody at the tavern does next (Tavern.cs is the hub). When what they were at has lasted, they look at every place there is: what draws one there at this hour (Pastimes), how much they like it, whom they would sit with, how far it is, and what they did just
// before; and chance has a say. So nobody runs by a list, two who are fond of each other end up at one table, a game that lacks somebody draws them, and when Ebbe plays the floor fills.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    // How far from their bed what is in a room is theirs to use, in pixels.
    const double OwnRoom = 130;

    /// <summary>Who has a place, or is on their way to it; nobody if it is free.</summary>
    public Guest? At(int spot)
    {
        if (State is { } st)
            foreach (Guest g in st.People)
                if (g.Spot == spot) return g;
        return null;
    }

    void Next(TavernState st, Guest g)
    {
        (g.Before2, g.Last, g.ForYou) = (g.Last, g.Spot < 0 ? g.Last : AmberhollowPlan.Spots[g.Spot].Kind, false);
        // Whoever sits there with the player goes when the player does.
        if (Walks(g.Who))
        {
            (g.For, g.Stays) = (0, UntilYouGo);
            return;
        }
        if (!s.Dare.On && PacksUp(st, g)) return;
        if (g.Going)
        {
            GoTo(g, road, 0);
            return;
        }
        if (g.Who == Folk.Stranger)
        {
            GoTo(g, HisSeat, 3600);
            return;
        }
        // While there is a fight in the hall nobody begins anything: whoever is elsewhere stays there.
        if (s.Dare.On && g.Spot >= 0)
        {
            (g.For, g.Stays) = (0, 3);
            return;
        }
        double hours = Hours;
        int bed = Sleeps(st, g.Who);
        if (bed >= 0 && Asleep(st, g.Who, hours))
        {
            GoTo(g, bed, 20);
            return;
        }
        if (Works(st, g)) return;

        double hour = hours - Math.Floor(hours / 24) * 24, sum = 0;
        FolkKind kind = Folks.Of(g.Who);
        int chosen = -1;
        TavernSpot[] spots = AmberhollowPlan.Spots;
        for (int k = 0; k < spots.Length; k++)
        {
            double much = Draws(st, g, kind, k, hour, bed);
            if (much <= 0) continue;
            sum += much;
            if (st.Chance.Next() * sum < much) chosen = k;
        }
        if (chosen < 0)
        {
            // Nothing for them just now: they stand where they are for a little, and look again.
            (g.For, g.Stays) = (0, 6);
            if (g.Spot < 0) GoTo(g, road, 1);
            return;
        }
        TavernPastime what = Pastimes.Of(spots[chosen].Kind);
        GoTo(g, chosen, st.Chance.Between(what.Least, what.Most));
    }

    // How much a place draws somebody just now; 0 for not at all.
    double Draws(TavernState st, Guest g, FolkKind kind, int k, double hour, int bed)
    {
        TavernSpot spot = AmberhollowPlan.Spots[k];
        TavernPastime what = Pastimes.Of(spot.Kind);
        if (what.Most <= 0 || k == g.Spot || spot.Kind == TavernSpotKind.Browse && st.Stalls[StallOf(k)] == Folk.None) return 0;
        double much = what.At(hour) * kind.Liking(spot.Kind);
        // Of an evening most are in the hall, whatever the yard has.
        if (hour >= 17 && spot.X >= AmberhollowPlan.Hall.X0 * TS && spot.X < (AmberhollowPlan.Hall.X1 + 1) * TS && spot.Y < (AmberhollowPlan.Hall.Y1 + 1) * TS) much *= 3.2;
        if (much <= 0 || Pastimes.ForMusic(spot.Kind) && !st.Plays || Taken(st, k)) return 0;
        if (spot.Kind is TavernSpotKind.Rest or TavernSpotKind.Write or TavernSpotKind.Wash && (bed < 0 || Math.Abs(AmberhollowPlan.Spots[bed].X - spot.X) + Math.Abs(AmberhollowPlan.Spots[bed].Y - spot.Y) > OwnRoom)) return 0;
        if (spot.Kind == g.Last) much *= Pastimes.ForMusic(spot.Kind) ? 0.7 : 0.22;
        else if (spot.Kind == g.Before2) much *= 0.6;
        if (spot.Group.Length > 0)
        {
            int others = 0, fond = 0;
            foreach (Guest other in st.People)
                if (other != g && other.Spot >= 0 && !other.Going && AmberhollowPlan.Spots[other.Spot].Group == spot.Group)
                {
                    others++;
                    if (Array.IndexOf(kind.Fond, other.Who) >= 0) fond++;
                }
            // The player's company counts as anybody's.
            if (st.You.Seat >= 0 && AmberhollowPlan.Spots[st.You.Seat].Group == spot.Group) others++;
            if (Pastimes.ForTwo(spot.Kind)) much *= others % 2 == 1 ? 3.5 : 0.45;
            much *= 1 + 0.4 * Math.Min(others, 3) + 1.6 * fond;
        }
        double dx = spot.X - g.X, dy = spot.Y - g.Y;
        return much / (1 + Math.Sqrt(dx * dx + dy * dy) / 420);
    }

    // They set out for a place, and will stay for so long.
    void GoTo(Guest g, int spot, double stays)
    {
        TavernSpot to = AmberhollowPlan.Spots[spot];
        GoTo(g, to.FromX, to.FromY, to.X, to.Y, to.Way, stays);
        g.Spot = spot;
    }

    // They set out for a tile, and from it to a very place, to stand there and look some way.
    static void GoTo(Guest g, int tileX, int tileY, double x, double y, SpotWay way, double stays)
    {
        if (g.Before != TavernServed.None) (g.Before, g.Lasts) = (TavernServed.None, 0);
        (g.GoalX, g.GoalY, g.ToX, g.ToY, g.ToWay, g.Spot, g.Hide) = (tileX, tileY, x, y, way, -1, -1);
        (g.Step, g.For, g.Stays, g.Waits, g.Nearest) = (GuestStep.Rises, 0, stays, 0, TavernMap.Never);
    }
}
