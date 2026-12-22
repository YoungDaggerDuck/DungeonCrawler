// The meadow's birds (decision 0101, Game.Client/Life/Flock.cs): in a meadow they sit on the tops of its trees' crowns, no
// more than two to a tree, and go about their day; walked up to, some take fright and fly off; they stop while the game is
// paused; and the flock is the same for the same world played the same way. Then a film of a meadow from the game's own
// window for the owner, with all that is new in it: the birds, the turkey, the grass, the rocks, the pond's lip, the lotus.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Client;
using Game.Content;
using Game.Life;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BirdTests
{
    const int TS = World.TS;

    // The first seed whose nearest meadow, gone to, has trees enough for birds: its hands there, a few seconds on.
    static Hands InAMeadow(out int seed, int wide = Hands.Width, int high = Hands.Height)
    {
        for (seed = 1; seed <= 40; seed++)
        {
            var h = new Hands(NewGame.Start(seed), wide: wide, high: high);
            h.Say("/go meadow");
            h.For(2);
            if (h.Playing.Birds.Trees.Count >= 4 && h.Playing.Birds.Birds.Count >= 2) return h;
        }
        throw new InvalidOperationException("No seed from 1 to 40 has a meadow with birds.");
    }

    [Test]
    public static void BirdsSitOnTheMeadowsCrownsAndTakeFrightWhenWalkedUpTo()
    {
        Hands h = InAMeadow(out int seed);
        Flock flock = h.Playing.Birds;
        Console.WriteLine($"    seed {seed}: {flock.Trees.Count} trees near, {flock.Birds.Count} birds");
        Check.That(flock.Birds.Count <= Flock.Most, $"No more than {Flock.Most} birds are about ({flock.Birds.Count}).");
        foreach (Roost tree in flock.Trees)
        {
            int sitting = tree.Taken.Count(b => b != null);
            Check.That(sitting <= 2, $"No more than two birds to a tree ({sitting} at ({tree.TileX}, {tree.TileY})).");
            foreach ((double x, double y) in tree.Perches)
                Check.That(y < tree.Foot - TS && Math.Abs(x - tree.MiddleX) < 48, $"A perch is on the top of a crown, well over its foot ({x:F0}, {y:F0} over {tree.Foot}).");
        }
        foreach (Bird b in flock.Birds.Where(b => b.State == BirdState.Perched))
            Check.That(b.Tree != null && b.H > TS && b.Tree.Taken[b.Perch] == b, $"A perched {b.Kind.Name} sits on a perch of its own, high in its tree ({b.H:F0} up).");

        // Twenty seconds of the day: they choose, move, come and go.
        int flew = 0;
        h.AfterFrame = x => flew += x.Playing.Birds.Birds.Count(b => b.State == BirdState.Flying);
        h.For(20);
        h.AfterFrame = null;
        Check.That(flew > 0, "In twenty seconds some birds flew.");

        // Walked up to: some take fright.
        int frights = flock.Frights;
        foreach (Bird target in flock.Birds.Where(b => b.State == BirdState.Perched).OrderBy(b => b.Id).Take(3).ToList())
        {
            if (target.Tree is not { } tree) continue;
            List<(int X, int Y)>? way = Hands.WayTo(h.World, (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS)),
                (x, y) => Math.Abs(x - tree.TileX) <= 1 && y == tree.TileY + 1);
            bool went = way != null && h.Follow(way);
            Check.That(went, $"The player walked to the tree at ({tree.TileX}, {tree.TileY}).");
            h.For(1);
        }
        Console.WriteLine($"    walked up to three birds' trees: {flock.Frights - frights} took fright; {flock.Came} came in all");
        Check.That(flock.Frights > frights, "Walked up to, some birds took fright.");
        Check.That(h.Playing.Leaves.Shaken > 0, $"Birds taking fright shook leaves from their trees ({h.Playing.Leaves.Shaken}).");
    }

    // The leaves (decision 0102): very few fall of themselves, each from a crown, swinging down slowly to lie near its tree's
    // foot a few seconds; birds leaving a perch shake more loose.
    [Test]
    public static void AFewLeavesFallFromTheCrownsAndLieAWhile()
    {
        Hands h = InAMeadow(out int seed);
        Leaves leaves = h.Playing.Leaves;
        int trees = h.Playing.Birds.Trees.Count, fell = leaves.Fell, shaken = leaves.Shaken;
        int most = 0, falling = 0;
        double highest = 0;
        h.AfterFrame = x =>
        {
            most = Math.Max(most, x.Playing.Leaves.All.Count);
            foreach (Leaf l in x.Playing.Leaves.All)
                if (!l.Down) { falling++; highest = Math.Max(highest, l.H); }
        };
        h.For(60);
        h.AfterFrame = null;
        int ofThemselves = leaves.Fell - fell - (leaves.Shaken - shaken);
        double expected = 60.0 * trees / Leaves.OneEvery;
        Console.WriteLine($"    seed {seed}: in a minute among {trees} trees {ofThemselves} leaves fell of themselves (about {expected:F0} on the mean), {leaves.Shaken - shaken} shaken by birds; {most} about at once at most, falling from {highest:F0} up");
        Check.That(ofThemselves > 0 && ofThemselves <= Math.Max(4, 2 * expected), $"A few leaves fell of themselves in a minute, never a shower ({ofThemselves}).");
        Check.That(most <= Leaves.Most, $"No more than {Leaves.Most} leaves are about at once ({most}).");
        Check.That(highest > TS && falling > 0, $"A leaf falls from high in a crown ({highest:F0} up).");
        foreach (Roost tree in h.Playing.Birds.Trees)
            foreach (var (_, height, tone) in tree.Leaves)
                Check.That(tone.G > tone.R && height > 0, "A leaf falls from a green pixel of a crown.");
    }

    [Test]
    public static void TheFlockIsTheSameForTheSameWorldPlayedTheSameWay()
    {
        string Played()
        {
            Hands h = InAMeadow(out _);
            h.For(6);
            return string.Join(";", h.Playing.Birds.Birds.Select(b => $"{b.Id}{b.Kind.Name}{b.State}{b.X:F2},{b.Y:F2},{b.H:F2}"));
        }
        Check.Equal(Played(), Played(), "The same world played the same way has the same birds in the same places.");
    }

    [Test]
    public static void BirdsStopWhileTheGameIsPaused()
    {
        Hands h = InAMeadow(out _);
        h.Tap(Microsoft.Xna.Framework.Input.Keys.Escape);
        h.For(0.2);
        string Where() => string.Join(";", h.Playing.Birds.Birds.Select(b => $"{b.X:F3},{b.Y:F3},{b.H:F3}"));
        string before = Where();
        h.For(3);
        Check.Equal(before, Where(), "While the game is paused, no bird moves.");
    }

    [GpuTest]
    public static void AFilmOfAMeadowForTheOwner(Renderer2D renderer)
    {
        // Twenty-four seconds in a meadow, a frame of the window every other frame (thirty a second), to
        // build/shots/film/meadow/: standing, a turkey or two brought near (/spawn), walking up to the birds' trees, standing
        // still a while, and on past the pond. tools/film.sh makes the frames a film.
        Hands h = InAMeadow(out int seed, wide: 960, high: 540);
        string folder = Repo.PathOf("build", "shots", "film", "meadow");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        Directory.CreateDirectory(folder);
        (int X, int Y) Tile() => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        // Before the film: into the meadow, to the ground nearest the middle of its trees, a turkey or two brought near, and
        // long enough for the chat's lines to fade and the birds to settle.
        double mx = h.Playing.Birds.Trees.Average(t => t.TileX), my = h.Playing.Birds.Trees.Average(t => t.TileY);
        if (Hands.WayTo(h.World, Tile(), (x, y) => Math.Abs(x - mx) + Math.Abs(y - my) <= 3 && Tiles.IsSky[h.World.GetTile(TileLayer.Ground, x, y)]) is { } toMiddle)
            h.Follow(toMiddle);
        h.PointAt(h.Player.Body.X / TS + 3, h.Player.Body.Y / TS + 1);
        h.Say("/spawn turkey 2");
        h.RestPointer();
        h.For(12);
        var art = new ArtLibrary();
        using var shots = new WindowShots(renderer, art, h, folder);
        int frame = 0, saved = 0;
        var lines = new List<string>();
        h.AfterFrame = x =>
        {
            if (frame++ % 2 != 0) return;
            Png.Write(Path.Combine(folder, $"{saved++:D4}.png"), shots.Draw(pointer: false));
            lines.Add($"{saved - 1} " + string.Join(" ", x.Playing.Leaves.All.Where(l => !l.Down).Select(l => $"{l.X - x.Player.Body.X:F0},{l.Y - l.H - x.Player.Body.Y:F0}")));
        };
        h.For(4);
        // Up to the birds' trees, one after another.
        foreach (Roost tree in h.Playing.Birds.Trees.OrderBy(t => Math.Abs(t.TileX - Tile().X) + Math.Abs(t.TileY - Tile().Y)).Take(2).ToList())
        {
            List<(int X, int Y)>? way = Hands.WayTo(h.World, Tile(), (x, y) => Math.Abs(x - tree.TileX) <= 1 && y == tree.TileY + 1);
            if (way != null) h.Follow(way);
            h.For(1.5);
        }
        // Still a while: a bold bird may come down near.
        h.For(7);
        // On to the pond, if there is one near.
        (int X, int Y)? pond = null;
        for (int r = 1; r < 24 && pond == null; r++)
            for (int dy = -r; dy <= r && pond == null; dy++)
                for (int dx = -r; dx <= r; dx++)
                    if (h.World.GetTile(TileLayer.Ground, Tile().X + dx, Tile().Y + dy) == Tiles.PoolWater) { pond = (Tile().X + dx, Tile().Y + dy); break; }
        if (pond is { } p && Hands.WayTo(h.World, Tile(), (x, y) => Math.Abs(x - p.X) + Math.Abs(y - p.Y) <= 3) is { } toPond)
            h.Follow(toPond);
        h.For(3);
        h.AfterFrame = null;
        File.WriteAllLines(Path.Combine(folder, "leaves.txt"), lines);
        Console.WriteLine($"    seed {seed}: {saved} frames of the meadow to {folder}; {h.Playing.Birds.Came} birds came, {h.Playing.Birds.Frights} took fright, {h.Playing.Leaves.Fell} leaves fell");
        Check.That(saved > 300, $"The film has its frames ({saved}).");
    }
}
