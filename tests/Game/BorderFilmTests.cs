// A walk over the border of two lands, played in the window (milestone 24, decisions 0172 to 0178): out of the moss into moss and ash strewn in each other, round the warm lagoon with its falls and those who bathe in it, on through basalt to the silver meadow and round its ember tree, and out of it again with ash on a hat; a spring is dug out
// and set into a wall at home. build/shots/borders/film/<scene>/; SANDBOX_FILM=1 and tools/film.sh for one to send.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BorderFilmTests
{
    const int TS = World.TS;

    // The pointer in a corner of the window, where it aims at nothing.
    static void Idle(Hands h) => h.PointAtScreen(Hands.Width - 8, 10);

    static (int X, int Y) TileOf(Hands h) => ((int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS));

    // By way of some places, tile by tile, at their own pace.
    static void Go(Hands h, params (int X, int Y)[] by)
    {
        foreach ((int x, int y) in by)
        {
            // Where one can stand nearest to it.
            (int X, int Y) to = Enumerable.Range(0, 81).Select(k => (X: x + k % 9 - 4, Y: y + k / 9 - 4)).Where(t => !Body.Blocked(h.World, t.X, t.Y)).MinBy(t => (t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y));
            List<(int X, int Y)>? way = Hands.WayTo(h.World, TileOf(h), (wx, wy) => (wx, wy) == to);
            if (way == null) continue; // (rock may stand between: the film goes on to the next)
            h.Follow(Straightened(h.World, TileOf(h), way), secondsATile: 5);
        }
    }

    // A way without its stairs: from each of its tiles straight to the farthest that can be walked to in a line with room to either side.
    static List<(int X, int Y)> Straightened(World world, (int X, int Y) from, List<(int X, int Y)> way)
    {
        var straight = new List<(int X, int Y)>();
        (int X, int Y) at = from;
        for (int k = 0; k < way.Count;)
        {
            int far = k;
            for (int n = Math.Min(way.Count - 1, k + 9); n > k && far == k; n--)
                if (Clear(world, at, way[n])) far = n;
            // In steps no longer than a walk of a second and a half.
            straight.Add(at = way[far]);
            k = far + 1;
        }
        return straight;
    }

    static bool Clear(World world, (int X, int Y) a, (int X, int Y) b)
    {
        int steps = 4 * Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
        for (int k = 0; k <= steps; k++)
            for (int side = 0; side < 4; side++)
            {
                double x = a.X + 0.5 + (b.X - a.X) * (double)k / steps + ((side & 1) == 0 ? -0.42 : 0.42), y = a.Y + 0.5 + (b.Y - a.Y) * (double)k / steps + ((side & 2) == 0 ? -0.42 : 0.42);
                if (Body.Blocked(world, (int)Math.Floor(x), (int)Math.Floor(y))) return false;
            }
        return true;
    }

    [GpuTest]
    public static void OverTheBorder(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(2), pointer: false, ["borders", "film"]) { Step = Film.Watched ? 2 : 60 };
        Hands h = film.Hands;
        World w = h.World;
        Plan plan = h.Session.Generation.Plan!;
        film.Cut();
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        Idle(h);
        h.Session.Spawning.Quiet = true;

        // Where the two lands meet: moss and ash in each other, basalt that is hot still, and what grows of either.
        h.Say("/go stillfire").For(12);
        (int bx, int by) = TileOf(h);
        film.Scene("01-where-the-lands-meet");
        h.For(0.6);
        Go(h, (bx - 8, by), (bx - 13, by + 4), (bx - 18, by), (bx - 21, by + 8), (bx - 29, by + 11));
        h.For(0.4);

        // Into the silver meadow, and round the ember tree.
        film.Cut();
        h.Say("/go silverlea").For(1);
        Laid Nearest(string place) => plan.PlacedIn(-420, -420, 420, 420).Where(l => l.Kind == plan.Structures.IndexOf(place)).MinBy(l => l.Go.X * l.Go.X + l.Go.Y * l.Go.Y)!;
        Laid silver = Nearest("silverlea");
        (int X, int Y) tree = silver.Find(Tiles.EmberTree)!.Value;
        foreach ((int dx, int dy) in new[] { (5, 8), (-4, 9), (7, 3) }) h.Say($"/spawn white-rabbit {tree.X + dx} {tree.Y + dy}");
        h.Say($"/go {silver.X + silver.Width / 2} {silver.Y + silver.Height + 1}").For(12);
        film.Scene("02-the-silver-meadow");
        h.For(0.4);
        Go(h, (tree.X + 3, tree.Y + 8), (tree.X + 5, tree.Y + 1), (tree.X + 2, tree.Y - 3), (tree.X - 3, tree.Y - 2), (tree.X - 4, tree.Y + 3), (tree.X - 1, tree.Y + 6));
        h.For(1.4);
        Check.That(h.Playing.Scene.Settlings.On(global::Game.Life.Settlings.You).Level > 10, "Ash lies on them.");

        // And out again, in a captain's hat: the ash goes with their steps.
        film.Cut();
        h.Player.Bag.Put(Bag.FirstGear, new ItemStack(Items.CaptainsHat, 1));
        Go(h, (tree.X + 4, tree.Y + 7), (tree.X - 3, tree.Y + 4), (tree.X, tree.Y + 9));
        film.Scene("03-and-out-again");
        h.For(0.8);
        (int ox, int oy) = (silver.X + silver.Width, silver.Y + silver.Height / 2);
        Go(h, (ox, oy), (ox + 5, oy - 2), (ox + 12, oy + 1), (ox + 18, oy - 5));
        h.For(1.2);

        Laid lagoon = Nearest("warmwater");

        // Round the lagoon, and a look at the falls.
        film.Cut();
        h.Player.Bag.Put(Bag.FirstGear, ItemStack.Empty);
        h.Say($"/go {lagoon.X + lagoon.Width - 3} {lagoon.Y + 9}").For(12);
        film.Scene("04-the-warm-lagoon");
        (int X, int Y) spring = Springs(w, lagoon).First();
        (int X, int Y) isle = lagoon.Find(Tiles.IsleStone)!.Value;
        Go(h, (isle.X + 7, isle.Y + 1), (isle.X + 4, isle.Y + 7), (isle.X - 2, isle.Y + 7));
        h.For(2.4);
        Check.That(h.Playing.Scene.Bathing > 0, "Somebody bathes in it.");
        Check.That(h.Playing.Scene.Falls.Count > 0, "Water falls into it.");

        // One of its springs is dug out, and the fall is so much narrower.
        film.Cut();
        (int X, int Y) last = Springs(w, lagoon).Last();
        h.Say($"/go {last.X + 2} {last.Y + 1}").For(1);
        h.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        h.For(11).Hold(Items.StonePick);
        film.Scene("05-a-spring-dug-out");
        h.For(1.2).PointAtTile(last.X, last.Y).For(0.3).Button();
        Check.That(h.Until(() => w.GetTile(TileLayer.Wall, last.X, last.Y) == Tiles.None, 8), "The spring is dug out.");
        h.Button(false).For(0.3);
        // (It lies where the spring was, a stone's breadth out of reach: brought over.)
        foreach (Drop drop in h.Session.Drops.All) (drop.Body.X, drop.Body.Y) = (h.Player.Body.X - 14, h.Player.Body.Y);
        Check.That(h.Until(() => h.Player.Bag.CountOf(Items.SpringStone) > 0, 3), "It comes along in the bag.");
        Idle(h);
        h.For(1.8);

        // At home: a small room of stone and boards with two springs in its wall already. A third is set beside them, and the fall is so much broader; and a flower of the silver meadow is set down by it, which shines there as it did where it grew.
        film.Cut();
        h.Say("/go start").For(1);
        (int sx, int sy) = TileOf(h);
        for (int y = sy - 5; y <= sy + 3; y++)
            for (int x = sx - 6; x <= sx + 6; x++)
            {
                bool wall = y <= sy - 2 && y > sy - 5 || Math.Abs(x - sx) == 5 && y < sy + 3;
                w.SetTile(TileLayer.Object, x, y, Tiles.None);
                w.SetTile(TileLayer.Wall, x, y, wall && Math.Abs(x - sx) <= 5 ? Tiles.CastleWall : Tiles.None);
                if (y >= sy - 1 && Math.Abs(x - sx) < 5) w.SetTile(TileLayer.Floor, x, y, Tiles.OakFloor);
            }
        foreach (int x in new[] { sx - 1, sx }) w.SetTile(TileLayer.Wall, x, sy - 2, Tiles.SpringWall);
        w.SetTile(TileLayer.Wall, sx + 1, sy - 2, Tiles.None);
        foreach (int x in new[] { sx - 4, sx + 4 }) w.SetTile(TileLayer.Object, x, sy - 1, Tiles.Torch);
        w.SetTile(TileLayer.Object, sx - 3, sy - 1, Tiles.Emberheart);
        w.SetTile(TileLayer.Object, sx + 3, sy + 2, Tiles.Fern);
        w.SetTile(TileLayer.Object, sx - 4, sy + 2, Tiles.Fern);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.Player.Bag.Put(0, new ItemStack(Items.SpringStone, 1));
        h.Player.Bag.Put(1, new ItemStack(Items.Moonheart, 1));
        h.Say($"/go {sx + 1} {sy}").For(11).Hold(Items.SpringStone);
        film.Scene("06-at-home");
        h.For(1.0).PointAtTile(sx + 1, sy - 2).For(0.4).Click();
        Idle(h);
        Check.That(h.Until(() => w.GetTile(TileLayer.Wall, sx + 1, sy - 2) == Tiles.SpringWall, 2), "The spring is set into the wall.");
        h.For(1.6).Hold(Items.Moonheart).PointAtTile(sx + 3, sy - 1).For(0.4).Click();
        Idle(h);
        Check.That(h.Until(() => w.GetTile(TileLayer.Object, sx + 3, sy - 1) == Tiles.Moonheart, 2), "And the flower set down.");
        h.For(3.4);
        Check.That(h.Playing.Scene.Falls.Count == 1, "And water runs out of it, in one fall with the others.");
    }

    // The springs of a lagoon, west to east.
    static List<(int X, int Y)> Springs(World w, Laid of)
    {
        var all = new List<(int X, int Y)>();
        for (int x = of.X; x < of.X + of.Width; x++)
            for (int y = of.Y; y < of.Y + of.Height; y++)
                if (w.GetTile(TileLayer.Wall, x, y) == Tiles.SpringWall) all.Add((x, y));
        return all;
    }
}
