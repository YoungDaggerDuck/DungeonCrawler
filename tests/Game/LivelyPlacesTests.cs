// The livelier places (decisions 0127 to 0131): that what is water, sand and path to the eye is so to the game, tile by tile; that the landing, the stepping stones and the whale can be walked; that the camp's chest gives what it holds; and what
// a frame of the moving water costs. WaterFilmTests plays them in the window.

using Engine;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class LivelyPlacesTests
{
    const int TS = World.TS;

    static readonly ArtLibrary Art = new();

    // One of the great places, by itself, and where its first tile is.
    static (GameSession Session, Laid Laid) At(string name)
    {
        GameSession s = NewGame.Start(1);
        s.Orders.Add(Order.Command($"/go {name}"));
        for (int k = 0; k < 60 || s.Generation.Waiting > 0; k++) s.Step();
        Plan plan = s.Generation.Plan!;
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        Laid laid = plan.Landmarks.Everywhere().Where(l => l.Kind == plan.Structures.IndexOf(name)).MinBy(l => Math.Abs(l.X - px) + Math.Abs(l.Y - py))!;
        s.Generation.EnsureAround(laid.X + laid.Width / 2, laid.Y + laid.Height / 2);
        return (s, laid);
    }

    static OpenWater Whole(World world, int tx, int ty)
    {
        OpenWater water = OpenWater.Of(world, Art, tx, ty, out _)!;
        Check.That(water != null, "A water whose chunks are all in the world is found from any tile of it.");
        for (int k = 0; k < 400 && !water!.Ready; k++) water.Make();
        Check.That(water!.Ready, "And is whole in a few hundred steps at the most.");
        return water;
    }

    [Test]
    public static void WhatIsWaterToTheEyeIsWaterToTheGame()
    {
        // (The owner, 23 December: "I think it needs to follow tiles a little closer, so e.g., the game always can track and tell... WATER TILE, SAND TILE".)
        foreach ((string name, ushort kind, double inside) in new[] { ("beach", Tiles.SeaWater, 0.93), ("forest", Tiles.BrookWater, 0.55) })
        {
            (GameSession s, Laid laid) = At(name);
            List<(int X, int Y)> tiles = [.. from y in Enumerable.Range(laid.Y, laid.Height) from x in Enumerable.Range(laid.X, laid.Width) where s.World.GetTile(TileLayer.Ground, x, y) == kind && !s.World.IsWall(x, y) select (x, y)];
            OpenWater water = Whole(s.World, tiles[tiles.Count / 2].X, tiles[tiles.Count / 2].Y);
            int wet = 0, astray = 0, land = 0;
            foreach ((int x, int y) in tiles)
                for (int k = 0; k < TS * TS; k++) if (water.Wet(x * TS + k % TS + 0.5, y * TS + k / TS + 0.5)) wet++;
            for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                for (int x = laid.X; x < laid.X + laid.Width; x++)
                {
                    if (s.World.IsWall(x, y) || s.World.GetTile(TileLayer.Ground, x, y) == kind) continue;
                    land++;
                    if (water.Wet((x + 0.5) * TS, (y + 0.5) * TS)) astray++;
                }
            Check.That(wet >= inside * tiles.Count * TS * TS, $"The {name}'s water fills its tiles: {wet / (double)(tiles.Count * TS * TS):0.00} of them.");
            Check.Equal(0, astray, $"The middle of no other tile of the {name} is under its water ({land} asked).");
        }
    }

    [Test]
    public static void TheWhaleTheBrookAndTheLandingAreWalked()
    {
        (GameSession s, Laid beach) = At("beach");
        List<(int X, int Y)> ribs = [.. from y in Enumerable.Range(beach.Y, beach.Height) from x in Enumerable.Range(beach.X, beach.Width) where s.World.GetTile(TileLayer.Object, x, y) == Tiles.WhaleRib select (x, y)];
        Check.Equal(ObjectArt.Designs(Tiles.WhaleRib), ribs.Select(r => s.World.GetState(TileLayer.Object, r.X, r.Y)).Distinct().Count(), "Every rib of the whale stands, each once.");
        (int X, int Y) heart = ((ribs.Min(r => r.X) + ribs.Max(r => r.X)) / 2, (ribs.Min(r => r.Y) + ribs.Max(r => r.Y)) / 2);
        Check.That(Hands.WayTo(s.World, beach.Go, (x, y) => (x, y) == heart || (Math.Abs(x - heart.X) <= 1 && y == heart.Y)) != null, "One walks in between its ribs, to where its heart was.");

        (GameSession f, Laid forest) = At("forest");
        Door[] doors = [.. forest.Doors];
        Check.Equal(2, doors.Length, "The path goes in at one side and out at the other.");
        List<(int X, int Y)>? way = Hands.WayTo(f.World, (doors[0].X, doors[0].Y), (x, y) => x == doors[1].X && y == doors[1].Y);
        Check.That(way != null && way.Any(p => f.World.GetTile(TileLayer.Ground, p.X, p.Y) == Tiles.SteppingStone), "And over the brook on its stepping stones.");
    }

    [Test]
    public static void TheCampsChestGivesWhatItHolds()
    {
        var play = new Play(new TextMap("..........", "..........", ".........."));
        play.World.SetTile(TileLayer.Object, 6, 1, Tiles.CampChest);
        play.Stand(4.9, 1.5).PointAt(6, 1).Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Object, 6, 1) == Tiles.CampChestOpen, 3), "A blow opens the chest.");
        play.Use(false);
        play.StepUntil(() => false, 2);
        foreach ((string item, int count) in Tiles.Of(Tiles.CampChest).Holds)
        {
            ushort id = Items.Named(item)!.Id;
            Check.Equal(count, play.Player.Bag.CountOf(id) + play.Session.Drops.All.Where(d => d.Item == id).Sum(d => d.Count), $"It gives {count} of {item}, once.");
        }
    }

    [Test]
    public static void AFrameOfTheSeaIsCheapAndMakesNothing()
    {
        (GameSession s, Laid beach) = At("beach");
        (int X, int Y) wet = (from y in Enumerable.Range(beach.Y, beach.Height) from x in Enumerable.Range(beach.X, beach.Width) where s.World.GetTile(TileLayer.Ground, x, y) == Tiles.SeaWater select (x, y)).First();
        OpenWater sea = Whole(s.World, wet.X, wet.Y);
        double left = (beach.X + 8) * TS, top = (beach.Y + 8) * TS;
        void Frame(double t)
        {
            sea.Look();
            sea.Surface!.Step(t);
            sea.Paint(t, left, top, left + 480, top + 270, []);
        }
        for (int k = 0; k < 60; k++) Frame(10 + k / 30.0);
        long before = GC.GetAllocatedBytesForCurrentThread();
        var times = new List<double>();
        for (int k = 60; k < 180; k++)
        {
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            Frame(10 + k / 30.0);
            times.Add(System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        }
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        times.Sort();
        Console.WriteLine($"    a frame of the sea, moved on and painted: {times[60]:0.0} ms in the middle, thirty a second (not held)");
        Check.That(made < 60_000, $"A hundred and twenty frames of the sea make nothing but the list of their times ({made} bytes).");
    }
}
