// The old shell (Game.Sim's OldShells, decision 0229): three mushrooms, and a hill gets up, goes to a place nobody has found, straight through the rock, and lies down there; and the way it came by stays.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class OldShellTests
{
    const int TS = World.TS;

    static (GameSession S, Laid Place, OldShell Hill) Beside(int seed)
    {
        GameSession s = NewGame.Start(seed);
        Laid p = SiteLookTests.In(s.Generation.Plan!, "old-shell");
        s.Player.StandAt((p.X + 9.5) * TS, (p.Y + 8.4) * TS);
        s.Generation.EnsureAround(s.Player.Body.X, s.Player.Body.Y);
        s.Spawning.Quiet = true;
        s.Player.MaxHealth = s.Player.Health = 4000;
        For(s, 0.2);
        return (s, p, s.OldShells.All.Single(o => o.X == p.X && o.Y == p.Y));
    }

    static void For(GameSession s, double seconds)
    {
        for (int tick = 0; tick < seconds * 60; tick++) s.Step();
    }

    static void Presses(GameSession s)
    {
        s.Input = s.Input with { InteractPressed = true };
        s.Step();
        s.Input = s.Input with { InteractPressed = false };
    }

    static void Feeds(GameSession s, OldShell hill)
    {
        s.Player.Bag.Add(Items.Mushroom, 4);
        for (int k = 1; k <= OldShells.Wants; k++)
        {
            Presses(s);
            Check.Equal(k, hill.Fed, "it takes a mushroom");
            For(s, OldShells.EatsFor + 0.1);
        }
        Check.Equal(1, s.Player.Bag.CountInSlots(Items.Mushroom), "one each time");
        For(s, OldShells.RisesFor + 0.1);
        Check.Equal(ShellAct.Stands, hill.Act, "and it is up");
    }

    [Test]
    public static void ItSleepsUntilItIsFed()
    {
        (GameSession s, Laid p, OldShell hill) = Beside(1);
        Check.That(hill.Act == ShellAct.Sleeps && s.World.GetTile(TileLayer.Object, p.X + OldShellPlan.MiddleX, p.Y + OldShellPlan.MiddleY) == Tiles.OldShellSide, "a hill lies there");
        Presses(s);
        Check.Equal(ShellAct.Sleeps, hill.Act, "with nothing to give it sleeps on");
        s.Player.Bag.Add(Items.Mushroom, 1);
        Presses(s);
        For(s, OldShells.EatsFor + 0.2);
        Check.Equal(ShellAct.Looks, hill.Act, "after one it looks whether there is another");
        For(s, OldShells.LooksFor + 0.2);
        Check.That(hill.Act == ShellAct.Sleeps && hill.Fed == 0, "and with none it is asleep again");
    }

    // In world after world: up, and wherever it goes; every step of it is where it may be, and what it leaves can be walked.
    [Test]
    public static void ItGoesToAPlaceNobodyHasFoundAndTheWayStays()
    {
        double sum = 0;
        int came = 0, seeds = 6;
        for (int seed = 1; seed <= seeds; seed++)
        {
            (GameSession s, Laid p, OldShell hill) = Beside(seed);
            (int X, int Y) behind = hill.Corner;
            double at = 0;
            // Whatever is laid down near its way stays as it was, but the hollow it leaves.
            var broken = new List<(int X, int Y, ushort Was)>();
            s.World.TileChanging += c => { if (c.Layer == TileLayer.Wall && c.After == Tiles.None) broken.Add((c.X, c.Y, c.Before)); };
            Feeds(s, hill);
            Presses(s);
            Check.That(hill.Ridden && s.OldShells.Holds, "one climbs on to it");
            int ticks = 0;
            for (; ticks < 60 * 150 && hill.Act is ShellAct.Stands or ShellAct.Walks; ticks++)
            {
                s.Step();
                // On foot, by the way it makes: from each stretch of it back to the one before.
                if (hill.Walked - at > 14 * TS)
                {
                    Check.That(CanWalk(s.World, hill.Corner, behind), $"seed {seed}: one can walk behind it, from {hill.Corner} back to {behind}");
                    (behind, at) = (hill.Corner, hill.Walked);
                }
                if (hill.Goal is { } g && broken.Count > 0 && ticks % 30 == 0)
                    foreach (Laid laid in s.Generation.Plan!.PlacedIn(broken[^1].X - 1, broken[^1].Y - 1, broken[^1].X + 1, broken[^1].Y + 1))
                        Check.That(!laid.Covers(broken[^1].X, broken[^1].Y) || laid.X == p.X && laid.Y == p.Y, $"seed {seed}: it broke a wall of {s.Generation.Plan.Structures.All[laid.Kind].Kind.Name}");
            }
            Check.Equal(ShellAct.Lies, hill.Act, $"seed {seed}: it lies down after {ticks / 60.0:0} s, at {hill.AtX / TS - p.X:0}, {hill.AtY / TS - p.Y:0} from where it lay; it went {hill.Walked / TS:0} tiles, and its goal was {hill.Goal}");
            Check.That(!hill.Ridden, "and whoever was on it stands beside it");
            foreach ((int x, int y, ushort was) in broken) Check.That(!Tiles.Of(was).Built && Tiles.Of(was).Threshold < Items.Of(Items.StonePick).Harm, $"seed {seed}: it broke {Tiles.Of(was).Name}, which a stone pick does not");
            if (hill.Trips == 0) { Console.WriteLine($"  seed {seed}: it came nowhere: {hill.Walked / TS:0} tiles"); continue; }
            came++;
            For(s, 0.5);
            (int cx, int cy) = hill.Corner;
            Laid there = s.Generation.Plan!.Landmarks.Everywhere().MinBy(l => Math.Max(0, Math.Max(l.X - cx, cx - l.X - l.Width)) + Math.Max(0, Math.Max(l.Y - cy, cy - l.Y - l.Height)))!;
            double off = Math.Max(0, Math.Max(there.X - cx, cx - there.X - there.Width)) + Math.Max(0, Math.Max(there.Y - cy, cy - there.Y - there.Height));
            sum += hill.Walked / TS;
            Console.WriteLine($"  seed {seed}: {hill.Walked / TS:0} tiles in {ticks / 60.0:0} s to {s.Generation.Plan.Structures.All[there.Kind].Kind.Name}, {broken.Count} tiles of rock, {off:0} tiles from it");
            Check.That(off <= 9, $"seed {seed}: it lies beside the place, {off:0} tiles from it");
            Check.That(hill.Full > OldShells.FullFor - 10 || hill.Act == ShellAct.Lies, "it is full, and sleeps");
        }
        Check.That(came >= seeds - 1, $"it comes somewhere nearly always: {came} of {seeds}, {sum / Math.Max(1, came):0} tiles on the way");
    }

    static bool CanWalk(World world, (int X, int Y) from, (int X, int Y) to)
    {
        var seen = new HashSet<(int, int)> { from };
        var queue = new Queue<(int X, int Y)>([from]);
        while (queue.TryDequeue(out (int X, int Y) t) && seen.Count < 6000)
        {
            if (Math.Abs(t.X - to.X) <= 1 && Math.Abs(t.Y - to.Y) <= 1) return true;
            foreach ((int dx, int dy) in ((int, int)[])[(1, 0), (-1, 0), (0, 1), (0, -1)])
                if (Wayfinding.Open(world, t.X + dx, t.Y + dy) && seen.Add((t.X + dx, t.Y + dy))) queue.Enqueue((t.X + dx, t.Y + dy));
        }
        return false;
    }

    [Test]
    public static void ItIsKeptAsItIs()
    {
        foreach (double after in new[] { 2.0, 14.0 })
            SavedOn.Ends($"an old shell {after:0} s after it was up", 1, s =>
            {
                Laid p = SiteLookTests.In(s.Generation.Plan!, "old-shell");
                s.Player.StandAt((p.X + 9.5) * TS, (p.Y + 8.4) * TS);
                s.Generation.EnsureAround(s.Player.Body.X, s.Player.Body.Y);
                s.Spawning.Quiet = true;
                For(s, 0.3);
                Feeds(s, s.OldShells.All.Single(o => o.X == p.X && o.Y == p.Y));
                Presses(s);
                For(s, after);
            }, (s, _) => s.Spawning.Quiet = true, 400);
    }
}
