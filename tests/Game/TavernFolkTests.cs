// The people of the tavern in the window (decisions 0141 to 0143): pictures of an evening, a morning and an afternoon with them at what they do, build/shots/tavern/folk/. Look at them: that each sits on their seat, that nobody stands in another, that what is said can be read.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TavernFolkTests
{
    const int TS = World.TS;

    /// <summary>The hollow at an hour, everybody where they would be by then, and so many seconds later.</summary>
    static TavernState At(Hands h, double hour, double seconds)
    {
        TavernState st = h.Session.Tavern.State!;
        TavernViewTests.Turn(h.Session, hour);
        st.People.Clear();
        h.For(seconds);
        return st;
    }

    [GpuTest]
    public static void TheyAreSeenAtWhatTheyDo(Renderer2D renderer)
    {
        var art = new ArtLibrary { Letters = Tests.Engine.TextTests.Tiny };
        var h = new Hands(NewGame.Start(1), art);
        TavernState st = TavernViewTests.Come(h);
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "folk"));
        (int hx, int hy) = (AmberhollowPlan.Hall.X0 * TS, AmberhollowPlan.Hall.Y0 * TS);
        foreach ((string name, double hour, int x, int y) in ((string, double, int, int)[])[("evening", 20.2, hx + 170, hy + 128), ("evening-left", 21, hx + 110, hy + 140), ("evening-yard", 20.4, 330, 620), ("morning", 8.6, hx + 170, hy + 128), ("noon-stalls", 13, 530, 590), ("noon-kitchen", 12.5, 250, 200), ("night-rooms", 2.5, 900, 330)])
        {
            h.Player.StandAt(st.X * TS + x, st.Y * TS + y);
            At(h, hour, 25);
            h.Player.StandAt(st.X * TS + x, st.Y * TS + y);
            h.For(2.5);
            shots.Save(name, pointer: false);
        }
    }

    [GpuTest]
    public static void WhoeverTradesLaysOutWhatIsTheirs(Renderer2D renderer)
    {
        var art = new ArtLibrary { Letters = Tests.Engine.TextTests.Tiny };
        var h = new Hands(NewGame.Start(1), art);
        TavernState st = TavernViewTests.Come(h);
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "stalls"));
        ((int ax, int ay), (int bx, _)) = (AmberhollowPlan.Stalls[0], AmberhollowPlan.Stalls[1]);
        foreach ((Folk one, Folk two) in ((Folk, Folk)[])[(Folk.Pernille, Folk.Mikkel), (Folk.Yrsa, Folk.Torben), (Folk.Osvald, Folk.Kaj)])
        {
            TavernViewTests.Turn(h.Session, 10.2);
            // (Whoever comes that day of themselves is there first; of those who trade only these two are to stay.)
            h.For(0.1);
            double hours = h.Session.Tavern.Hours;
            st.Stays.RemoveAll(static stay => Tavern.Sells(stay.Who));
            int[] beds = [.. st.Stays.Select(static stay => stay.Bed)];
            int[] free = [.. Enumerable.Range(0, AmberhollowPlan.Spots.Length).Where(k => AmberhollowPlan.Spots[k].Kind == TavernSpotKind.Bed && !beds.Contains(k))];
            st.Stays.Add(new Stay(one, hours - 20, hours + 14, free[0]));
            st.Stays.Add(new Stay(two, hours - 20, hours + 14, free[1]));
            st.People.Clear();
            h.Player.StandAt((st.X + (ax + bx + 1) / 2.0) * TS, (st.Y + ay + 3) * TS);
            h.For(4);
            Check.That((h.Session.Tavern.Keeps(0), h.Session.Tavern.Keeps(1)) is var keeps && (keeps == (one, two) || keeps == (two, one)), $"Each has a stall ({keeps}).");
            shots.Save($"{one}-{two}".ToLowerInvariant(), pointer: false);
        }

        // Kaj packs up, and while he does, a picture for each third.
        Guest kaj = h.Session.Tavern.Find(Folk.Kaj)!;
        (kaj.For, kaj.Stays) = (0, Tavern.Packs);
        for (int k = 0; k < 6; k++)
        {
            h.For(0.4);
            shots.Save($"packs-{k}", pointer: false);
        }
        Check.That(h.Session.Tavern.Keeps(0) != Folk.Kaj && h.Session.Tavern.Keeps(1) != Folk.Kaj, "What was his is away.");
    }
}
