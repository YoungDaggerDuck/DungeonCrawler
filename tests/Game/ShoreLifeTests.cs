// What lives at the shore of itself (decision 0168; Game.Client/Life/Gulls.cs, Crabs.cs): there are gulls and crabs about, they are off when somebody walks up, they stay where they belong, they decide nothing, and they cost little.

using Engine;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Life;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class ShoreLifeTests
{
    const int TS = World.TS;

    // How far a window shows of the world from its middle, in art pixels: one of the usual kind.
    static readonly (double X, double Y) Sees = (232, 144);

    [Test]
    public static void GullsAndCrabsLiveOnTheShoreAndAreOffWhenSomebodyComes()
    {
        GameSession s = NewGame.Start(1);
        s.Spawning.Quiet = true;
        s.Step();
        s.Orders.Add(Order.Command("/go -105 1000"));
        for (int k = 0; k < 30; k++) s.Step();
        var art = new ArtLibrary();
        (Gulls gulls, Crabs crabs) = (new Gulls(art, 1), new Crabs(art, 1));
        ulong was = s.Hash();
        double x = s.Player.Body.X, y = s.Player.Body.Y, clock = 0;
        int cries = 0, sat = 0, aloft = 0, walked = 0, most = 0, out_ = 0;
        var seen = new HashSet<int>();
        void Frame()
        {
            clock += 1 / 60.0;
            gulls.Frame(s.World, clock, x, y);
            crabs.Frame(s.World, clock, x, y, Sees.X, Sees.Y);
            cries += gulls.Cries.Count;
            foreach (Gull g in gulls.All)
            {
                if (g.State == GullState.Sits) sat++;
                if (g.State == GullState.Walks) walked++;
                if (g.State is GullState.Soars or GullState.Lands && g.H > 20) aloft++;
                Check.That(g.H is >= 0 and < 140 && double.IsFinite(g.X + g.Y), $"A gull is over the shore, no higher than one is seen ({g.H:0}).");
                if (g.State == GullState.Walks) Check.Equal(Tiles.ShoreSand, s.World.GetTile(TileLayer.Ground, Num.FloorToInt(g.X / TS), Num.FloorToInt(g.Y / TS)), "One that walks keeps to the sand.");
            }
            foreach (Crab c in crabs.All)
            {
                if (clock > 1 && !seen.Contains(c.Id)) Check.That(Math.Abs(c.X - x) > Sees.X || Math.Abs(c.Y - y) > Sees.Y, "A crab comes where nobody sees it come.");
                seen.Add(c.Id);
                most = Math.Max(most, crabs.All.Count);
                if (s.World.GetTile(TileLayer.Ground, Num.FloorToInt(c.X / TS), Num.FloorToInt(c.Y / TS)) != Tiles.ShoreSand) out_++;
            }
        }
        for (int k = 0; k < 60 * 60; k++) Frame();
        Console.WriteLine($"    a minute: {gulls.All.Count} gulls, {crabs.All.Count} crabs; {sat / 3600.0:0.0} sat, {walked / 3600.0:0.0} walked, {aloft / 3600.0:0.0} were in the air on the mean; {cries} cries");
        Check.That(gulls.All.Count is >= 3 and <= Gulls.Most, $"There are gulls about ({gulls.All.Count}).");
        Check.That(crabs.All.Count is >= 1 and <= Crabs.Most && most <= Crabs.Most, $"And crabs ({crabs.All.Count}).");
        Check.That(sat > 3600 && aloft > 1200 && walked > 60, "They sit, walk and hang in the air, all of it now and then.");
        Check.That(cries is > 2 and < 60, $"They cry, not all the time ({cries} times in a minute).");
        Check.Equal(0, out_, "No crab leaves the sand.");
        Check.Equal(was, s.Hash(), "And the world is as it was: they decide nothing.");

        // Walked up to, a gull goes up, and nobody is left sitting right beside whoever came.
        // (One may go up of itself before they are there: then it is another's turn.)
        Gull? one = null;
        for (int round = 0; round < 12 && one == null; round++)
        {
            Check.That(Wait(() => gulls.All.Any(g => g.State == GullState.Sits && g.H < 1 && g.Until - g.For > 4)), "A gull stands on the sand.");
            Gull next = gulls.All.First(g => g.State == GullState.Sits && g.H < 1 && g.Until - g.For > 4);
            int frights = gulls.Frights;
            for (int k = 0; k < 600 && next.State is GullState.Sits or GullState.Walks; k++)
            {
                double dx = next.X - x, dy = next.Y - y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                (x, y) = (x + dx / far * 1.2, y + dy / far * 1.2);
                Frame();
            }
            Check.Equal(GullState.Soars, next.State, "Walked up to, a gull is off.");
            if (gulls.Frights > frights) one = next;
        }
        Check.That(one != null, "It took fright.");
        double from = Math.Sqrt((one!.X - x) * (one.X - x) + (one.Y - y) * (one.Y - y));
        for (int k = 0; k < 90; k++) Frame();
        Check.That(one.H > 25 && Math.Sqrt((one.X - x) * (one.X - x) + (one.Y - y) * (one.Y - y)) > from, "Up and away from them.");
        // And a crab runs, and is seen running: it is never gone while one looks at it (the owner: "crabs shouldn't dig themselves in").
        for (int round = 0; round < 5; round++)
        {
            Check.That(Wait(() => crabs.All.Any(c => c.State == CrabState.Stands)), "A crab stands there.");
            Crab crab = crabs.All.Where(c => c.State == CrabState.Stands).MinBy(c => Math.Abs(c.X - x) + Math.Abs(c.Y - y))!;
            bool fled = false;
            double nearest = double.MaxValue;
            for (int k = 0; k < 900; k++)
            {
                double dx = crab.X - x, dy = crab.Y - y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                nearest = Math.Min(nearest, far);
                fled |= crab.State == CrabState.Flees;
                (x, y) = (x + dx / far * 1.1, y + dy / far * 1.1);
                Frame();
                Check.That(crabs.All.Contains(crab), "Followed, it is there still.");
                if (fled && far > Crabs.Safe * TS) break;
            }
            Check.That(fled, "It runs from whoever comes.");
        }

        bool Wait(Func<bool> until)
        {
            for (int k = 0; k < 60 * 60 && !until(); k++) Frame();
            return until();
        }
    }

    [Test]
    public static void InlandThereAreNoneAndAFrameOfThemMakesNothingNew()
    {
        GameSession s = NewGame.Start(1);
        s.Spawning.Quiet = true;
        for (int k = 0; k < 5; k++) s.Step();
        var art = new ArtLibrary();
        (Gulls gulls, Crabs crabs) = (new Gulls(art, 1), new Crabs(art, 1));
        double clock = 0;
        for (int k = 0; k < 1200; k++) Both();
        Check.Equal(0, gulls.All.Count + crabs.All.Count, "At home there are no gulls and no crabs.");
        s.Orders.Add(Order.Command("/go -105 1000"));
        for (int k = 0; k < 30; k++) s.Step();
        for (int k = 0; k < 60 * 120; k++) Both();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < 600; k++) Both();
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.That(made < 4096, $"Ten seconds of them make next to nothing new ({made} bytes: a gull or a crab that comes).");

        void Both()
        {
            clock += 1 / 60.0;
            gulls.Frame(s.World, clock, s.Player.Body.X, s.Player.Body.Y);
            crabs.Frame(s.World, clock, s.Player.Body.X, s.Player.Body.Y, Sees.X, Sees.Y);
        }
    }
}
