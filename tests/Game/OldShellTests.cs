// The old shell (Game.Sim's OldShells, decision 0241): three strokes of a pick, and a hill gets up, goes to a place nobody has found, straight through the rock, and lies down there; the way it came by stays; whoever walks up against it rides it, sitting still on its back, and whoever walks off it is down again.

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

    // So many strokes of a pick at it, from where they stand.
    static void Knocks(GameSession s, OldShell hill, int many)
    {
        if (s.Player.Bag.SlotOf(Items.StonePick) < 0) s.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        int slot = s.Player.Bag.SlotOf(Items.StonePick), had = hill.Knocked;
        // (As far off as one stands from a rock.)
        s.Player.StandAt(hill.AtX, hill.AtY + OldShells.HalfDeep + 24);
        for (int tick = 0; tick < 60 * 6 && hill.Knocked < had + many && hill.Act is ShellAct.Sleeps or ShellAct.Stirs; tick++)
        {
            s.Input = new PlayerInput { AimX = hill.AtX, AimY = hill.AtY, UseHeld = true, UsePressed = tick == 0, Slot = slot };
            s.Step();
        }
        s.Input = new PlayerInput { AimX = hill.AtX, AimY = hill.AtY };
    }

    static void Wakes(GameSession s, OldShell hill)
    {
        Knocks(s, hill, OldShells.Knocks);
        Check.Equal(ShellAct.Rises, hill.Act, "the third stroke has it up");
        For(s, OldShells.RisesFor + 0.1);
        Check.Equal(ShellAct.Stands, hill.Act, "and there it stands");
    }

    static void Climbs(GameSession s, OldShell hill)
    {
        for (int tick = 0; tick < 120 && !hill.Ridden; tick++)
        {
            double dx = hill.AtX - s.Player.Body.X, dy = hill.AtY - s.Player.Body.Y - s.Player.Body.HalfH, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
            s.Input = new PlayerInput { MoveX = dx / far, MoveY = dy / far, AimX = hill.AtX, AimY = hill.AtY };
            s.Step();
        }
        Check.That(hill.Ridden && s.OldShells.Holds, "whoever walks up against it is up on its back");
        s.Input = default;
    }

    [Test]
    public static void ItSleepsUntilItIsKnockedOnThreeTimes()
    {
        (GameSession s, Laid p, OldShell hill) = Beside(1);
        Check.That(hill.Act == ShellAct.Sleeps && s.World.GetTile(TileLayer.Object, p.X + OldShellPlan.MiddleX, p.Y + OldShellPlan.MiddleY) == Tiles.OldShellSide, "a hill lies there");
        s.Input = s.Input with { InteractPressed = true };
        s.Step();
        s.Input = default;
        For(s, 1);
        Check.Equal(ShellAct.Sleeps, hill.Act, "E does nothing to it");
        Knocks(s, hill, 1);
        Check.That(hill.Act == ShellAct.Stirs && hill.Knocked == 1, "a stroke of a pick, and it puts out its head");
        For(s, OldShells.StirsFor + 0.2);
        Check.That(hill.Act == ShellAct.Sleeps && hill.Knocked == 0, "left alone it is asleep again, and has forgotten it");
        Wakes(s, hill);
    }

    [Test]
    public static void OneWalksUpOnToItAndOffAgain()
    {
        (GameSession s, _, OldShell hill) = Beside(1);
        Wakes(s, hill);
        Climbs(s, hill);
        // Still going the way that brought them up: they stay.
        for (int k = 0; k < 30; k++) { s.Input = new PlayerInput { MoveY = -1 }; s.Step(); }
        Check.That(hill.Ridden, "the keys that brought them up do not carry them off it");
        s.Input = default;
        For(s, 0.2);
        for (int k = 0; k < 60 && hill.Ridden; k++) { s.Input = new PlayerInput { MoveX = -1 }; s.Step(); }
        Check.That(!hill.Ridden && s.Player.Body.X < hill.AtX - OldShells.HalfWide, $"let go of and pressed again, they are down, on the side they walked to ({s.Player.Body.X - hill.AtX:0})");
        s.Input = default;
        For(s, 0.5);
        Check.That(!hill.Ridden, "and stay down");
    }

    // They sit where its back is, in every step of its walk, from every side.
    [Test]
    public static void WhoeverRidesItGoesWhereItsBackGoes()
    {
        var shell = new global::Game.Art.OldShellPictures();
        foreach (Heading way in Enum.GetValues<Heading>())
        {
            var stands = Top(shell.Of(way, global::Game.Art.OldShellPictures.Pose.Stand));
            for (int k = 0; k < global::Game.Art.OldShellPictures.Steps; k++)
            {
                (double X, double Y) top = Top(shell.Of(way, global::Game.Art.OldShellPictures.Pose.Walk + k));
                (int X, int Y) seat = shell.Seat(way, k);
                Check.That(Math.Abs(top.X - stands.X - seat.X) <= 1.5, $"{way}, step {k}: its back is {top.X - stands.X:0.0} to the side, whoever sits there {seat.X}");
            }
        }

        // The middle of what is highest of it: its back, about a line a little under its top.
        static (double X, double Y) Top(global::Game.Art.Picture of)
        {
            int first = 0;
            while (!Enumerable.Range(0, of.Width).Any(x => of.Colour.GetPixel(x, first).A > 0)) first++;
            double sum = 0, n = 0;
            for (int y = of.OriginY - 22; y < of.OriginY - 12; y++)
            {
                int west = 0, east = of.Width - 1;
                while (west < east && of.Colour.GetPixel(west, y).A == 0) west++;
                while (east > west && of.Colour.GetPixel(east, y).A == 0) east--;
                sum += (west + east) / 2.0 - of.OriginX;
                n++;
            }
            return (sum / n, first - of.OriginY);
        }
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
            Wakes(s, hill);
            Climbs(s, hill);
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
                OldShell hill = s.OldShells.All.Single(o => o.X == p.X && o.Y == p.Y);
                Wakes(s, hill);
                Climbs(s, hill);
                For(s, after);
            }, (s, _) => s.Spawning.Quiet = true, 400);
    }
}
