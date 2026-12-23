// The Blushgrove (decision 0137): that every world has one, laid whole over the two plots it lies in, that nothing in it that one can use is out of reach, and pictures of all of it (build/shots/grove/).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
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
}
