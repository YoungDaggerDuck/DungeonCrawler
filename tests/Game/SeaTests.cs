// The open sea as it is drawn (decision 0162, Rendering/Sea/OpenSea.cs): that its water is where the tiles say sea, that the same sea is seen through any window, that what stands in it or is laid over it is not painted over (what the waves do round it is WaveTests.cs's),
// that whoever stands in it wades, that it is made before it can be seen, and what a frame of it costs. It is painted on the CPU, so none of this needs a window.

using System.Diagnostics;
using System.Runtime.InteropServices;
using Engine;
using Engine.Audio;
using Engine.Graphics;
using Engine.Testing;
using Game.Art.Terrain;
using Game.Audio;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SeaTests
{
    const int TS = World.TS, Wide = 427, High = 240;

    // A game at the strand of world 3 (in world 1 goblins have come ashore there), a second on, so that its sea is made all round.
    static Hands AtTheStrand(out OpenSea sea)
    {
        var h = new Hands(NewGame.Start(3));
        h.Session.Spawning.Quiet = true;
        h.Say("/go strand").For(2);
        sea = h.Playing.Scene.Sea ?? throw new InvalidOperationException("A world that is played has a sea.");
        return h;
    }

    // The nearest tile to the player that a test asks for, a ring at a time.
    static (int X, int Y) Nearest(Hands h, Func<int, int, bool> wanted, int reach = 40)
    {
        int px = Num.FloorToInt(h.Player.Body.X / TS), py = Num.FloorToInt(h.Player.Body.Y / TS);
        for (int ring = 0; ring <= reach; ring++)
            for (int y = py - ring; y <= py + ring; y++)
                for (int x = px - ring; x <= px + ring; x++)
                    if (Math.Max(Math.Abs(x - px), Math.Abs(y - py)) == ring && wanted(x, y)) return (x, y);
        throw new InvalidOperationException("No such tile is near.");
    }

    [Test]
    public static void ItsWaterIsWhereTheTilesSaySea()
    {
        Hands h = AtTheStrand(out OpenSea sea);
        World world = h.World;
        SeaLook look = TerrainLooks.HomeWater;
        int px = Num.FloorToInt(h.Player.Body.X / TS), py = Num.FloorToInt(h.Player.Body.Y / TS), seas = 0, lands = 0;
        double leastSea = 1, mostLand = 0;
        for (int ty = py - 30; ty <= py + 30; ty++)
            for (int tx = px - 30; tx <= px + 30; tx++)
            {
                bool isSea = look.KindOf(world.GetTile(TileLayer.Ground, tx, ty)) >= 0;
                int wet = 0;
                for (int y = 0; y < TS; y++)
                    for (int x = 0; x < TS; x++)
                        if (sea.Shore(tx * TS + x, ty * TS + y) > 0) wet++;
                double share = wet / (double)(TS * TS);
                if (isSea) (seas, leastSea) = (seas + 1, Math.Min(leastSea, share));
                else (lands, mostLand) = (lands + 1, Math.Max(mostLand, share));
                // A tile well inside the sea or the land is all of it.
                bool same = true;
                for (int oy = -1; oy <= 1; oy++)
                    for (int ox = -1; ox <= 1; ox++)
                        same &= look.KindOf(world.GetTile(TileLayer.Ground, tx + ox, ty + oy)) >= 0 == isSea;
                if (same) Check.That(wet == (isSea ? TS * TS : 0), $"The tile ({tx}, {ty}), which has only {(isSea ? "sea" : "land")} round it, is all {(isSea ? "water" : "dry")} ({wet} pixels of it are water).");
            }
        Console.WriteLine($"    {seas} tiles of sea, the least of them {leastSea:P0} water; {lands} of land, the most of them {mostLand:P0} water");
        Check.That(seas > 400 && lands > 400, "The strand has the sea on one side and the land on the other.");
        Check.That(leastSea >= 0.5, $"A tile of the sea is water over half of it or more, however its shore is rounded ({leastSea:P0}): the game can tell of every tile what it is.");
        Check.That(mostLand <= 0.5, $"A tile of the land is water over half of it at the most ({mostLand:P0}).");
    }

    [Test]
    public static void TheSameSeaIsSeenThroughAnyWindow()
    {
        Hands h = AtTheStrand(out OpenSea sea);
        (int sx, int sy) = Nearest(h, (x, y) => h.World.GetTile(TileLayer.Ground, x, y) == Tiles.SeaShallows);
        double cx = sx * TS, cy = sy * TS, clock = 31.7;
        sea.Paint(clock, cx - 400, cy - 300, cx + 400, cy + 300, default);
        var broad = new PixelCanvas(sea.Wide, sea.High);
        sea.Under.Pixels.CopyTo(broad.Edit());
        (int left, int top) = (sea.Left, sea.Top);
        int compared = 0, wet = 0;
        foreach ((int dx, int dy) in ((int, int)[])[(0, 0), (-170, 40), (150, -120), (33, 171), (-101, -160)])
        {
            sea.Paint(clock, cx + dx - Wide / 2.0, cy + dy - High / 2.0, cx + dx + Wide / 2.0, cy + dy + High / 2.0, default);
            int x0 = Num.FloorToInt(cx + dx - Wide / 2.0), y0 = Num.FloorToInt(cy + dy - High / 2.0);
            ReadOnlySpan<uint> now = sea.Under.Pixels, then = broad.Pixels;
            for (int y = y0; y < y0 + High; y++)
                for (int x = x0; x < x0 + Wide; x++)
                {
                    uint a = now[(y - sea.Top) * sea.Wide + x - sea.Left], b = then[(y - top) * broad.Width + x - left];
                    if (a != b) Check.That(false, $"The pixel ({x}, {y}) of the sea is the same through a window at ({dx}, {dy}) as through a broad one ({a:x8}, {b:x8}).");
                    compared++;
                    if (a >> 24 == 255) wet++;
                }
        }
        Console.WriteLine($"    {compared} pixels compared, {wet} of them water");
        Check.That(wet > compared / 4, "The windows look at the sea.");
    }

    // How much of a tile the sea is painted over, at a moment: its pixels that are wholly water.
    static int Painted(OpenSea sea, int tx, int ty, double clock)
    {
        sea.Paint(clock, tx * TS - Wide / 2.0, ty * TS - High / 2.0, tx * TS + Wide / 2.0, ty * TS + High / 2.0, default);
        if (!sea.Any) return 0;
        ReadOnlySpan<uint> pixels = sea.Under.Pixels;
        int water = 0;
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
                if (pixels[(ty * TS + y - sea.Top) * sea.Wide + tx * TS + x - sea.Left] >> 24 == 255) water++;
        return water;
    }

    [Test]
    public static void WhatStandsInItOrIsLaidOverItIsNotPaintedOver()
    {
        Hands h = AtTheStrand(out OpenSea sea);
        World world = h.World;
        // A tile of the shallows with nothing but shallows for three tiles round it, and nothing standing in them.
        (int tx, int ty) = Nearest(h, (x, y) =>
        {
            for (int oy = -3; oy <= 3; oy++)
                for (int ox = -3; ox <= 3; ox++)
                    if (world.GetTile(TileLayer.Ground, x + ox, y + oy) != Tiles.SeaShallows || world.IsWall(x + ox, y + oy) || world.GetTile(TileLayer.Object, x + ox, y + oy) != Tiles.None) return false;
            return true;
        });
        Check.Equal(TS * TS, Painted(sea, tx, ty, 3), $"The tile ({tx}, {ty}) of the open shallows is all water.");
        world.SetTile(TileLayer.Floor, tx, ty, Tiles.OakFloor);
        Check.Equal(0, Painted(sea, tx, ty, 3), "With boards laid on it, the sea paints none of it.");
        Check.Equal(TS * TS, Painted(sea, tx + 1, ty, 3), "The tile beside the boards is all water still.");
        Check.Equal(TS * TS, Painted(sea, tx, ty + 1, 3), "And the one below them.");
        Check.That(sea.Out((tx + 0.5) * TS, (ty + 0.5) * TS) == 0 && sea.Out((tx + 1.5) * TS, (ty + 0.5) * TS) > 0, "Nobody wades on the boards; beside them they do.");
        world.SetTile(TileLayer.Floor, tx, ty, Tiles.None);
        Check.Equal(TS * TS, Painted(sea, tx, ty, 3), "With the boards taken up it is all water again.");
        // Rock that stands in it has the sea under it still: the rock's own picture is over that, and where its corners are rounded off there is water. So has a rock of the sea's own, which is a thing on a tile and no wall (decision
        // 0163). What the waves do round them is WaveTests'. Taken away, the sea lies as it did before anything stood there.
        uint[] was = Whole();
        world.SetTile(TileLayer.Wall, tx, ty, Tiles.MossrockWall);
        Check.Equal(TS * TS, Painted(sea, tx, ty, 3), "With rock standing on it, the sea goes on under the rock.");
        Check.That(!Whole().AsSpan().SequenceEqual(was), "But is another round it.");
        world.SetTile(TileLayer.Wall, tx, ty, Tiles.None);
        world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaRock);
        Check.Equal(TS * TS, Painted(sea, tx, ty, 3), "With a rock of its own standing in it, the sea goes on under the rock.");
        world.SetTile(TileLayer.Object, tx, ty, Tiles.None);
        Check.That(Whole().AsSpan().SequenceEqual(was), "Taken away, the sea lies as it did.");

        // The window round the tile at one moment, all of it.
        uint[] Whole()
        {
            Painted(sea, tx, ty, 11.4);
            return sea.Under.Pixels.ToArray();
        }
    }

    [Test]
    public static void WhoeverStandsInItWadesAndTheirStepsSplash()
    {
        Hands h = AtTheStrand(out OpenSea _);
        World world = h.World;
        Mover Figure() => h.Playing.Scene.Movers.First(m => m.Order == WorldRenderer.PlayerOrder && m.Id == 0);
        Check.That(Figure().Sunk == 0 && Figure().ShadowWidth > 0, "On the sand the player's figure stands whole, with its shadow.");
        (int x0, int y0) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        bool Open(int x, int y)
        {
            for (int oy = -3; oy <= 3; oy++)
                for (int ox = -3; ox <= 3; ox++)
                    if (world.GetTile(TileLayer.Ground, x + ox, y + oy) != Tiles.SeaShallows) return false;
            return true;
        }
        List<(int X, int Y)>? way = Hands.WayTo(world, (x0, y0), Open, furthest: 80);
        Check.That(way != null, "There is a way on foot from the sand out into the open shallows.");
        h.Sounds.Clear();
        Check.That(h.Follow(way!), "The player wades out.");
        h.For(0.5);
        Mover figure = Figure();
        Check.Equal(Scene.WadesTo, figure.Sunk, "Well out in the shallows they stand in the water to the shins.");
        Check.Equal(0, figure.ShadowWidth, "And have no shadow on the ground.");
        int wade = h.Sounds.Count(s => s == "step.wade");
        Console.WriteLine($"    {wade} wading steps of {h.Sounds.Count(s => s.StartsWith("step.", StringComparison.Ordinal))} steps on the way out");
        Check.That(wade >= 3, $"Their steps in the water splash ({wade}).");
        // Boards laid under them: they stand on those, dry.
        (int tx, int ty) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt((h.Player.Body.Y + h.Player.Body.HalfH - 1) / TS));
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++) world.SetTile(TileLayer.Floor, tx + ox, ty + oy, Tiles.OakFloor);
        h.For(0.2);
        Check.That(Figure().Sunk == 0 && Figure().ShadowWidth > 0, "On boards laid over the shallows they stand whole again, with their shadow.");
    }

    [Test]
    public static void AWaveThatStrikesARockIsSeenAndHeardAtOneMoment()
    {
        // Decision 0167. A rock in the shallows by the player, for the time six waves take; with every strike there is water in the air before it and behind it, drawn by lines of their own, and some of them are heard.
        Hands h = AtTheStrand(out OpenSea sea);
        World world = h.World;
        (int tx, int ty) = Nearest(h, (x, y) =>
        {
            for (int oy = -3; oy <= 3; oy++)
                for (int ox = -3; ox <= 3; ox++)
                    if (world.GetTile(TileLayer.Ground, x + ox, y + oy) != Tiles.SeaShallows || world.IsWall(x + ox, y + oy) || world.GetTile(TileLayer.Object, x + ox, y + oy) != Tiles.None) return false;
            return true;
        });
        h.Say($"/go {tx} {ty + 3}").For(1);
        world.SetTile(TileLayer.Object, tx, ty, Tiles.SeaCragWest);
        world.SetTile(TileLayer.Object, tx + 1, ty, Tiles.SeaCragEast);
        double foot = (ty + 1) * TS;
        int sprayed = 0, before = 0, behind = 0;
        var heard = new List<(double At, int Rocks)>();
        h.AfterFrame = hands =>
        {
            Scene scene = hands.Playing.Scene;
            if (scene.Sprayed.Rocks > 0) sprayed++;
            foreach (Mover m in scene.Movers)
            {
                if (m.Picture.Width != WaterSheet.Wide || m.Picture.Height != WaterSheet.High || Math.Abs(m.X - (tx + 1) * TS) > 12) continue;
                if (m.Depth > foot) before++;
                else behind++;
            }
            foreach (var said in scene.Said)
                if (said.Name == Cues.WaveStrikes) heard.Add((hands.Session.Clock, scene.Sprayed.Rocks));
        };
        h.For(3 * TerrainLooks.HomeWater.Every);
        h.AfterFrame = null;
        Console.WriteLine($"    a crag in the shallows for {3 * TerrainLooks.HomeWater.Every:0.0} s: water in the air for {sprayed} frames, before it in {before} and behind it in {behind}; heard {heard.Count} times");
        Check.That(sea.At(Num.FloorDiv(tx, Chunk.Size), Num.FloorDiv(ty, Chunk.Size)) is { Meets: true }, "The sea there knows of it.");
        Check.That(sprayed > 60 && before > 40 && behind > 10, $"The water that flies up is drawn before the rock and behind it ({before} and {behind} frames of {sprayed}).");
        Check.That(heard.Count >= 3, $"Waves that strike near the player are heard ({heard.Count}).");
        Check.That(heard.Zip(heard.Skip(1)).All(two => two.Second.At - two.First.At > 1.1), "Never so many that they are a noise.");
        // Far from the sea none is.
        h.Say("/go start").For(2);
        int far = 0;
        h.AfterFrame = hands => far += hands.Playing.Scene.Said.Count(said => said.Name == Cues.WaveStrikes) + hands.Playing.Scene.Sprayed.Rocks;
        h.For(8);
        h.AfterFrame = null;
        Check.Equal(0, far, "At home no wave strikes anything.");
    }

    [Test]
    public static void ItIsMadeBeforeItCanBeSeen()
    {
        Hands h = AtTheStrand(out OpenSea sea);
        World world = h.World;
        // Along the shore for a good way, the sea painted for the window every frame as the game paints it: after the first frame nothing of it is made in sight.
        (int x0, int y0) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        List<(int X, int Y)>? way = Hands.WayTo(world, (x0, y0), (x, y) => Math.Max(Math.Abs(x - x0), Math.Abs(y - y0)) >= 44 && world.GetTile(TileLayer.Ground, x, y) is Tiles.ShoreSand or Tiles.SeaShallows, furthest: 90);
        Check.That(way != null, "There is a way of 44 tiles or more along the shore.");
        void Paint(Hands hands) => sea.Paint(hands.Session.Clock, hands.View.Left, hands.View.Top, hands.View.Right, hands.View.Bottom, CollectionsMarshal.AsSpan(hands.Playing.Scene.Movers));
        Paint(h);
        (int inSight, int made, int painted) = (sea.MadeInSight, sea.Made, sea.Painted);
        h.AfterFrame = Paint;
        Check.That(h.Follow(way!), "The player walks it.");
        h.AfterFrame = null;
        Console.WriteLine($"    {sea.Made - made} chunks of the sea made on a walk of {way!.Count} tiles, {sea.MadeInSight - inSight} of them in sight; {sea.Painted - painted} paintings in {h.Frames} frames");
        Check.Equal(inSight, sea.MadeInSight, "No chunk of the sea is made while it is in sight: all of it is there before it can be seen.");
        Check.That(sea.Made > made, "The walk came to sea that was not made before.");
    }

    static readonly Lazy<SoundBank> Library = new(SoundLibrary.Make);

    [Test]
    public static void TheSurfIsHeardAtTheShoreAndNotAtHome()
    {
        int wash = Array.FindIndex(Ambience.All, rule => rule.Sound == "wash.surf"), lap = Array.FindIndex(Ambience.All, rule => rule.Sound == "lap.water");
        (int Started, int Count, int Lapping) Stood(string place)
        {
            GameSession session = NewGame.Start(1);
            session.Spawning.Quiet = true;
            session.Orders.Add(Order.Command($"/go {place}"));
            session.Step();
            var mixer = new Mixer(Library.Value);
            var scape = new Soundscape(Library.Value, mixer, 7);
            scape.Listen(session);
            var block = new float[Mixer.Block * 2];
            long owed = 0;
            for (int f = 0; f < 12 * 60; f++)
            {
                scape.Frame(1 / 60.0);
                for (owed += Tape.Rate / 60; owed >= Mixer.Block; owed -= Mixer.Block) mixer.Render(block);
            }
            Check.Equal(0, mixer.Counters.GaveWay, $"At {place} no voice gave way.");
            return (scape.Ambient(wash).Started, scape.Ambient(wash).Count, scape.Ambient(lap).Count);
        }
        // (Where the sand meets the water: the strand's nearest place to home may be the back of a broad beach.)
        (int started, int count, int lapping) = Stood("shallows");
        Console.WriteLine($"    at the water: the wash of a wave {started} times in 12 s, from {count} tiles of the sea within hearing");
        Check.That(started >= 2 && count >= 40, $"Where the strand ends the sea is heard washing up it ({started} times, {count} tiles).");
        Check.Equal(0, lapping, "The sea does not lap as still water does.");
        (started, count, _) = Stood("start");
        Check.That(started == 0 && count == 0, $"At home it is not heard ({started} times, {count} tiles).");
    }

    [Test]
    public static void AFrameOfItMakesNothingNewAndIsSoonPainted()
    {
        Hands h = AtTheStrand(out OpenSea sea);
        World world = h.World;
        var watch = new Stopwatch();
        foreach ((string name, Func<int, int, bool> at) in ((string, Func<int, int, bool>)[])
        [
            ("the strand", (x, y) => world.GetTile(TileLayer.Ground, x, y) == Tiles.ShoreSand && (world.GetTile(TileLayer.Ground, x, y + 3) == Tiles.SeaShallows || world.GetTile(TileLayer.Ground, x, y - 3) == Tiles.SeaShallows)),
            ("the shelf's edge", (x, y) => world.GetTile(TileLayer.Ground, x, y) == Tiles.SeaShelf),
        ])
        {
            (int tx, int ty) = Nearest(h, at);
            double cx = tx * TS, cy = ty * TS, best = double.MaxValue, worst = double.MaxValue;
            // Once for what is made there, and for its sheets; then a walk of a hundred frames, a pixel and a half each: three times, the quickest of which is told.
            sea.Paint(0, cx - Wide / 2.0, cy - High / 2.0, cx + Wide / 2.0, cy + High / 2.0, default);
            for (int round = 0; round < 3; round++)
            {
                int painted = sea.Painted;
                long before = GC.GetAllocatedBytesForCurrentThread();
                double all = 0, longest = 0;
                for (int k = 1; k <= 100; k++)
                {
                    double x = cx + 1.5 * (k + 100 * (round & 1) - 2 * k * (round & 1)), clock = round * 7 + k / 60.0;
                    watch.Restart();
                    sea.Paint(clock, x - Wide / 2.0, cy - High / 2.0, x + Wide / 2.0, cy + High / 2.0, default);
                    watch.Stop();
                    // (A round's first painting is all in one frame, the clock having leapt.)
                    (all, longest) = (all + watch.Elapsed.TotalMilliseconds, k < 10 ? 0 : Math.Max(longest, watch.Elapsed.TotalMilliseconds));
                }
                long made = GC.GetAllocatedBytesForCurrentThread() - before;
                int paints = sea.Painted - painted;
                (best, worst) = (Math.Min(best, all / Math.Max(1, paints)), Math.Min(worst, longest));
                Check.That(paints is >= 30 and <= 40, $"At {name} a walk of a hundred frames paints the sea some 34 times, {OpenSea.Rate} a second ({paints}).");
                Check.That(made == 0, $"At {name} a hundred frames of the sea make nothing new ({made} bytes).");
            }
            Console.WriteLine($"    at {name}: a painting of a window of {Wide} by {High} takes {best:0.0} ms, {OpenSea.Rate} times a second, {worst:0.0} ms of it in one frame at the most");
        }
    }
}
