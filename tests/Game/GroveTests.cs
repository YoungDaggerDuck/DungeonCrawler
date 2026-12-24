// The Blushgrove (decision 0137): that every world has one, laid whole over the two plots it lies in, that nothing in it that one can use is out of reach, and pictures of all of it (build/shots/grove/).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GroveTests
{
    /// <summary>The grove laid alone in a world of mossrock, its first tile at (0, 0).</summary>
    public static (World World, Laid Laid) Alone()
    {
        var plan = new Plan(1);
        int biome = plan.Rules.IndexOf("mossdeep");
        StructureRule rule = plan.Structures.All[plan.Structures.IndexOf("blushgrove")];
        var laid = new Laid(rule, rule.Kind.Rows, 0, 0, biome, plan.Rules.Biomes[biome]);
        const int past = 16;
        string[] rock = [.. Enumerable.Repeat(new string('k', laid.Width + 2 * past), laid.Height + 2 * past)];
        World world = new TextMap(rock).ToWorld(-past, -past);
        for (int y = 0; y < laid.Height; y++)
            for (int x = 0; x < laid.Width; x++)
            {
                if (laid.At(x, y) is not { } tile) continue;
                (ushort over, byte groundState, byte objState, byte overState) = laid.DetailAt(x, y);
                world.SetTile(TileLayer.Ground, x, y, tile.Ground, groundState);
                world.SetTile(TileLayer.Wall, x, y, tile.Wall);
                world.SetTile(TileLayer.Object, x, y, tile.Object, objState);
                world.SetTile(TileLayer.Floor, x, y, over, overState);
            }
        return (world, laid);
    }

    [Test]
    public static void EveryWorldHasOneAndItLiesWhole()
    {
        int none = 0;
        var far = new List<double>();
        for (int seed = 1; seed <= 60; seed++)
        {
            var plan = new Plan(seed);
            int kind = plan.Structures.IndexOf("blushgrove");
            List<Laid> laid = [.. plan.Landmarks.Everywhere().Where(l => l.Kind == kind)];
            if (laid.Count != 1)
            {
                Console.WriteLine($"  world {seed} has {laid.Count}");
                none++;
                continue;
            }
            far.Add(Math.Sqrt(Math.Pow(laid[0].Go.X, 2) + Math.Pow(laid[0].Go.Y, 2)));
        }
        Console.WriteLine($"  the grove's way in lies {far.Min():0} to {far.Max():0} tiles from the start, {far.Average():0} on the mean; {none} worlds of 60 have none");
        Check.Equal(0, none, "Every world has one Blushgrove.");
    }

    [Test]
    public static void ThePlaceIsPaintedWhole()
    {
        (World world, Laid laid) = Alone();
        PixelCanvas picture = Overview.Paint(world, new ArtLibrary(), 0, 0, laid.Width, laid.Height);
        Repo.SaveShot("grove/plain.png", picture);
        Repo.SaveShot("grove/lit.png", ArtLab.Subjects.Lit(world, picture, 0, 0, laid.Width, laid.Height));
        Check.That(laid.Find(Tiles.OldCherry) != null, "The old cherry stands in it.");
    }

    // The owner, 24 December 2026: "Dirt looks like it is behind tea plants - not under?"
    [Test]
    public static void TheTeaStandsInItsEarth()
    {
        const int TS = World.TS;
        (World world, Laid laid) = Alone();
        PixelCanvas picture = Overview.Paint(world, new ArtLibrary(), 0, 0, laid.Width, laid.Height);
        // Brown, in the sun or in the bushes' shade: as much red as green. Grass and leaves have far more green.
        static bool Earth(Rgba c) => c.R > 0.92 * c.G;
        int rows = 0, before = 0, looked = 0, behind = 0, over = 0;
        for (int y = 0; y < laid.Height; y++)
            for (int x = 0; x < laid.Width; x++)
            {
                if (world.GetTile(TileLayer.Object, x, y) != Tiles.GroveTea) continue;
                rows++;
                // The picture begins as far up as the top of a wall is drawn above its tile.
                int foot = (y + 1) * TS - ObjectArt.GroveTeaFoot + Look.TopRise;
                for (int px = x * TS; px < (x + 1) * TS; px++)
                {
                    looked++;
                    if (Earth(picture.GetPixel(px, foot + 2))) before++;
                    // Over the topmost leaves of the northmost rows, where no other row's earth lies.
                    if (world.GetTile(TileLayer.Object, x, y - 2) == Tiles.GroveTea) continue;
                    over++;
                    if (Earth(picture.GetPixel(px, foot - 27))) behind++;
                }
            }
        Console.WriteLine($"    {rows} tiles of tea: earth before the feet of {100.0 * before / looked:0} % of them, behind the leaves of {100.0 * behind / over:0} %");
        Check.That(rows > 30 && before > 0.9 * looked, $"The tea stands in its earth, which is seen before its feet ({before} of {looked}).");
        Check.That(over > 100 && behind < 0.05 * over, $"None of it is seen behind the leaves, where it would stand up like a board ({behind} of {over}).");
    }

    // The owner, the same day, of a piece of a paper window drawn among the tea: "What is that small rectangle?"
    [Test]
    public static void TheLightOfTheWindowsIsInTheWallsOfTheHouse()
    {
        const int TS = World.TS;
        var h = new Hands(NewGame.Start(1));
        h.Say("/go blushgrove").For(1);
        h.Session.Spawning.Quiet = true;
        h.Player.StandAt(h.Player.Body.X, h.Player.Body.Y - 2 * TS);
        Check.That(h.Until(() => h.Session.Blushgrove.State != null, 3), "They are in the grove.");
        GroveState st = h.Session.Blushgrove.State!;
        // In the yard, from where all of the house is near enough to be drawn.
        h.Player.StandAt(st.X * TS + 224, st.Y * TS + 430);
        foreach (bool evening in new[] { false, true })
        {
            if (evening) (st.Evening, st.Dusk, st.DayFor) = (true, 1, 0);
            h.For(0.5);
            int windows = 0;
            foreach (Mover m in h.Playing.Scene.Movers)
            {
                // Light alone, on nothing of its own, by the panes of a paper window: wide and six pixels high.
                if (m.Glow is not { Height: 6 } glow || m.Picture.Width > 1) continue;
                windows++;
                int foot = Num.FloorToInt(m.Depth), wy = Num.FloorToInt((m.Depth - 1) / TS), top = (int)m.Y - m.OriginY;
                Check.That(top >= foot - TS && top + glow.Height <= foot, $"A window is lit at its own height in the wall (drawn from {top}, the wall's foot at {foot}).");
                for (int px = 0; px < glow.Width; px++)
                    if (glow.GetPixel(px, 0).A > 0)
                        Check.Equal(Tiles.GroveWall, h.Session.World.GetTile(TileLayer.Wall, Num.FloorToInt((m.X - m.OriginX + px) / TS), wy), "What is lit of a window is in a wall of the house.");
            }
            Check.Equal(evening ? 3 : 2, windows, evening ? "Of an evening three walls have their windows lit." : "By day the sun is in the windows of two walls, within.");
        }
    }
}
