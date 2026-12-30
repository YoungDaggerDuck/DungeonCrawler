// The stones that sink (Game.Sim's Sites.Steps.cs, Gen/Forms/Crossing.cs, decision 0230): in black water a way of basalt leads to the island, and each stone of it bears somebody for a moment and no longer.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class StepStoneTests
{
    const int TS = World.TS;

    // An island in the ash near the home of a world, with somebody on the shore where the stones begin, and the stones in their order to the island.
    static (GameSession S, List<(int X, int Y)> Way, (int X, int Y) Shore) AtTheWater(int seed)
    {
        GameSession s = NewGame.Start(seed);
        Laid p = SiteLookTests.In(s.Generation.Plan!, "chest-isle-ash");
        s.Generation.EnsureAround(p.Middle.X * TS, p.Middle.Y * TS);
        s.Spawning.Quiet = true;
        s.Player.MaxHealth = s.Player.Health = 4000;
        (GameSession, List<(int X, int Y)> Way, (int X, int Y) Shore) found = WayOver(s);
        s.Player.StandAt((found.Shore.X + 0.5) * TS, (found.Shore.Y + 0.5) * TS);
        for (int k = 0; k < 6; k++) s.Step();
        return found;
    }

    internal static (GameSession S, List<(int X, int Y)> Way, (int X, int Y) Shore) WayOver(GameSession s)
    {
        Laid p = SiteLookTests.In(s.Generation.Plan!, "chest-isle-ash");
        bool Stone(int x, int y) => s.World.GetTile(TileLayer.Ground, x, y) == Tiles.BasaltStep;
        // All one walks to from the door without a stone is the shore; from it over the stones to what is not.
        HashSet<(int X, int Y)> shore = BounceTests.Shore(s.World, p);
        var from = new Dictionary<(int X, int Y), (int X, int Y)>();
        var queue = new Queue<(int X, int Y)>();
        foreach ((int X, int Y) t in shore.Order()) if (!Stone(t.X, t.Y)) queue.Enqueue(t);
        (int X, int Y)? isle = null;
        while (queue.TryDequeue(out (int X, int Y) t) && isle == null)
            foreach ((int dx, int dy) in ((int, int)[])[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                (int X, int Y) n = (t.X + dx, t.Y + dy);
                if (shore.Contains(n) || !p.Near(n.X, n.Y, 2) || !Wayfinding.Open(s.World, n.X, n.Y) || !from.TryAdd(n, t)) continue;
                queue.Enqueue(n);
                if (Stone(t.X, t.Y) && !Stone(n.X, n.Y)) isle = n;
            }
        Check.That(isle != null, $"a way leads over the water to the island, at {p.X}, {p.Y}:\n" + string.Join("\n", p.Rows));
        var way = new List<(int X, int Y)> { isle!.Value };
        for ((int X, int Y) t = from[isle.Value]; Stone(t.X, t.Y); t = from[t]) way.Add(t);
        way.Reverse();
        return (s, way, from[way[0]]);
    }

    [Test]
    public static void InEveryWorldAWayWindsToTheIsland()
    {
        int least = 99, most = 0;
        for (int seed = 1; seed <= 14; seed++)
        {
            (_, List<(int X, int Y)> way, _) = AtTheWater(seed);
            (least, most) = (Math.Min(least, way.Count - 1), Math.Max(most, way.Count - 1));
        }
        Console.WriteLine($"  of {least} to {most} stones");
        Check.That(least >= 2 && most <= 12, $"it is of {least} to {most} stones");
    }

    [Test]
    public static void WhoeverDoesNotStopIsOver()
    {
        (GameSession s, List<(int X, int Y)> way, _) = AtTheWater(2);
        double was = s.Player.Health;
        foreach ((int x, int y) in way)
            for (int tick = 0; tick < 60 && Math.Abs(s.Player.Body.X - (x + 0.5) * TS) + Math.Abs(s.Player.Body.Y - (y + 0.5) * TS) > 3; tick++)
            {
                double dx = (x + 0.5) * TS - s.Player.Body.X, dy = (y + 0.5) * TS - s.Player.Body.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                s.Input = s.Input with { MoveX = dx / far, MoveY = dy / far };
                s.Step();
            }
        s.Input = s.Input with { MoveX = 0, MoveY = 0 };
        Check.Equal(was, s.Player.Health, "whoever goes on dry foot");
        (int px, int py) = ((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor(s.Player.Body.Y / TS));
        Check.That((px, py) == way[^1], $"they are on the island: at {px}, {py}, not {way[^1]}");
        Check.That(s.Sites.Stepped.Count == way.Count - 1, "and each stone behind them has been stepped on");
        for (int tick = 0; tick < 60 * (Sites.BearsFor + Sites.UpAfter + 0.2); tick++) s.Step();
        Check.Equal(0, s.Sites.Stepped.Count, "after a while they are all up again");
        foreach ((int x, int y) in way) Check.Equal(Tiles.None, s.World.GetTile(TileLayer.Object, x, y), "and nothing lies on them");
    }

    [Test]
    public static void WhoeverStopsIsInTheWater()
    {
        (GameSession s, List<(int X, int Y)> way, _) = AtTheWater(2);
        (int x, int y) = way[1];
        s.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
        double was = s.Player.Health;
        for (int tick = 0; tick < 60 * (Sites.BearsFor + 0.1); tick++) s.Step();
        Check.Equal(Tiles.BasaltStepDown, s.World.GetTile(TileLayer.Object, x, y), "the stone has gone down");
        for (int tick = 0; tick < 70; tick++) s.Step();
        Check.That(s.Player.Health < was && s.Player.Health > was - 2 * Sites.SinksCosts, "it costs a little, once");
        (int px, int py) = ((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor(s.Player.Body.Y / TS));
        Check.That(Wayfinding.Open(s.World, px, py) && s.World.GetTile(TileLayer.Ground, px, py) != Tiles.BasaltStep, "and they are ashore");
    }

    [Test]
    public static void StonesUnderWayAreKept() => SavedOn.Ends("stones that have been stepped on", 2, s =>
    {
        Laid p = SiteLookTests.In(s.Generation.Plan!, "chest-isle-ash");
        s.Generation.EnsureAround(p.Middle.X * TS, p.Middle.Y * TS);
        s.Spawning.Quiet = true;
        for (int y = p.Y; y < p.Y + p.Height; y++)
            for (int x = p.X; x < p.X + p.Width; x++)
                if (s.World.GetTile(TileLayer.Ground, x, y) == Tiles.BasaltStep)
                {
                    s.Player.StandAt((x + 0.5) * TS, (y + 0.5) * TS);
                    for (int k = 0; k < 20; k++) s.Step();
                }
        Check.That(s.Sites.Stepped.Count > 0, "some are under way");
    }, (s, _) => s.Spawning.Quiet = true, 500);
}
