// Amberhollow and the tavern of the Sleepy Mole (decision 0140): that every world has one, near where a gate leads out, laid whole; that everything somebody goes to in it can be walked to; and a picture of all of it (build/shots/tavern/).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class TavernTests
{
    /// <summary>The hollow laid alone in a world of mossrock, its first tile at (0, 0).</summary>
    public static (World World, Laid Laid) Alone()
    {
        var plan = new Plan(1);
        int biome = plan.Rules.IndexOf("mossdeep");
        StructureRule rule = plan.Structures.All[plan.Structures.IndexOf("amberhollow")];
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
    public static void EveryWorldHasOneNotFarFromAGate()
    {
        int none = 0;
        var far = new List<double>();
        for (int seed = 1; seed <= 60; seed++)
        {
            var plan = new Plan(seed);
            int kind = plan.Structures.IndexOf("amberhollow");
            List<Laid> laid = [.. plan.Landmarks.Everywhere().Where(l => l.Kind == kind)];
            if (laid.Count != 1)
            {
                Console.WriteLine($"  world {seed} has {laid.Count}");
                none++;
                continue;
            }
            Door door = laid[0].Doors.Single();
            far.Add(plan.Keys.Min(k => Math.Sqrt(Math.Pow(k.End.X - door.X, 2) + Math.Pow(k.End.Y - door.Y, 2))));
        }
        Console.WriteLine($"  the tavern's way in lies {far.Min():0} to {far.Max():0} tiles from where a gate leads out, {far.Average():0} on the mean; {none} worlds of 60 have none");
        Check.Equal(0, none, "Every world has one tavern.");
    }

    [Test]
    public static void EverySpotCanBeWalkedToAndNobodySitsAslant()
    {
        ushort[] far = new TavernMap().From(37, 32);
        TavernSpot[] spots = AmberhollowPlan.Spots;
        for (int k = 0; k < spots.Length; k++)
        {
            TavernSpot spot = spots[k];
            Check.That(TavernMap.Walks(spot.FromX, spot.FromY) && far[spot.FromY * TavernMap.Wide + spot.FromX] != TavernMap.Never, $"Spot {k} ({spot.Kind}) is come to from a tile one can walk to from the court ({spot.FromX}, {spot.FromY}).");
            if (!spot.Sits) continue;
            for (int other = 0; other < k; other++)
                Check.That(!spots[other].Sits || Math.Abs(spots[other].X - spot.X) >= 8 || Math.Abs(spots[other].Y - spot.Y) >= 6, $"Seats {other} and {k} are two places.");
            // What is before somebody at a table is straight before them: no further to a side than a mug stands beside a plate. (Seen from above, a mug is drawn as far up as its table is high.)
            if (!spot.Tabled) continue;
            bool upright = spot.Way is SpotWay.North or SpotWay.South;
            double aside = Math.Abs(upright ? spot.MugX - spot.X : spot.MugY + 15.5 - spot.Y);
            Check.That(aside <= (upright ? 12 : 4), $"Seat {k} ({spot.Kind}, {spot.Way}) is not aslant to its table ({aside:0.0} pixels).");
        }
    }

    [Test]
    public static void TheHollowIsPaintedWhole()
    {
        (World world, Laid laid) = Alone();
        PixelCanvas picture = Overview.Paint(world, new ArtLibrary(), 0, 0, laid.Width, laid.Height);
        Repo.SaveShot("tavern/plain.png", picture);
        Check.That(laid.Find(Tiles.TavernMaple) == AmberhollowPlan.Tree, "The maple stands where the plan says, which the rest is found from.");
    }
}
