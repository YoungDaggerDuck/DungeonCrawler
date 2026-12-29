// Rock that grass grows on (decision 0202): round every green place under the sky, and along every green valley, stands its own sort of it, with the roof open over it, so that the day reaches right up to its front; round a pond in the dark it stands
// in the dark. The owner, 28 and 29 December 2026: "FUCKING LOVE all 3", "there were also these grass covered walls that looked amazing of different sorts! We have to remember those as well".

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TurfTests
{
    // Which rock is whose, and whether the roof is open over it.
    static readonly (string Place, ushort Rock, bool Sky)[] Whose =
        [("glade", Tiles.TurfEarthWall, true), ("meadow", Tiles.TurfEarthWall, true), ("forest", Tiles.TurfEarthWall, true), ("grove", Tiles.TurfCobbleWall, true), ("pond", Tiles.TurfCobbleWall, false)];

    [Test]
    public static void EveryGreenPlaceHasItsOwnRockRoundIt()
    {
        var places = new Dictionary<string, (int Places, int Walls)>();
        for (int seed = 1; seed <= 12; seed++)
        {
            var plan = new Plan(seed);
            foreach (Laid laid in plan.PlacedIn(-260, -260, 259, 259))
            {
                StructureRule rule = plan.Structures.All[laid.Kind];
                if (Array.FindIndex(Whose, w => w.Place == rule.Kind.Name) is not (>= 0 and var k)) continue;
                int walls = 0;
                for (int y = laid.Y - 2; y < laid.Y + laid.Height + 2; y++)
                    for (int x = laid.X - 2; x < laid.X + laid.Width + 2; x++)
                    {
                        // (Within its least of the place: a harder rock was there first, and a valley, another place or the start room may be.)
                        if (Girdles.At(plan, x, y) is not var (girdle, far) || girdle != rule.Girdle || far > girdle.Kind.Least) continue;
                        Cell cell = ChunkGen.Cell(plan, x, y);
                        if (cell.Laid || cell.Vale || plan.Masses?.At(x, y) != null || cell.Biome.Coast != 0 || plan.Rules.Biomes[cell.Biome.Biome].Open == null) continue;
                        if (cell.Wall != Tiles.None)
                        {
                            Check.That(cell.Wall == Whose[k].Rock && Tiles.IsSky[cell.Ground] == Whose[k].Sky, $"Seed {seed}: the rock at ({x}, {y}), beside a {rule.Kind.Name}, is its own, {(Whose[k].Sky ? "with the roof open over it" : "in the dark")} ({Tiles.Of(cell.Wall).Name} on {Tiles.Of(cell.Ground).Name}).");
                            walls++;
                        }
                        else if (Whose[k].Sky && cell.Ground != Tiles.None && !Tiles.NoFooting(cell.Ground)) Check.Equal("grass", Tiles.Of(cell.Ground).Family, $"Seed {seed}: what is open at ({x}, {y}), beside a {rule.Kind.Name}, is grass.");
                    }
                (int n, int all) = places.GetValueOrDefault(rule.Kind.Name);
                places[rule.Kind.Name] = (n + 1, all + walls);
            }
        }
        foreach ((string place, _, _) in Whose)
        {
            (int n, int walls) = places.GetValueOrDefault(place);
            Console.WriteLine($"    {place}: {n} looked at, {(n == 0 ? 0 : walls / n)} blocks of its rock round each");
            Check.That(n > 0 && walls / n >= 6, $"There is some of its rock round a {place} ({walls} blocks round {n}).");
        }
    }

    [Test]
    public static void AGreenValleyRunsBetweenBlocksUnderGrass()
    {
        int blocks = 0, others = 0;
        for (int seed = 1; seed <= 6; seed++)
        {
            var plan = new Plan(seed);
            for (int y = -300; y < 300; y += 3)
                for (int x = -300; x < 300; x += 3)
                {
                    if (Girdles.At(plan, x, y) is not var (girdle, far) || girdle.Wall != Tiles.TurfBlockWall) continue;
                    Cell cell = ChunkGen.Cell(plan, x, y);
                    if (cell.Laid || cell.Vale || plan.Masses?.At(x, y) != null || cell.Biome.Coast != 0 || cell.Wall == Tiles.None) continue;
                    if (cell.Wall == Tiles.TurfBlockWall && cell.Ground == Tiles.SkyEarth) blocks++;
                    else others++;
                }
        }
        Console.WriteLine($"    {blocks} blocks along green valleys in a ninth of six worlds' middles");
        Check.Equal(0, others, "The rock along a green valley is blocks under grass, with the roof open over it.");
        Check.That(blocks > 100, $"And there is some of it ({blocks}).");
    }

    // A meadow in small: sky grass, and rock north of it four tiles deep.
    static World Meadow(ushort rock, ushort under)
    {
        World world = new TextMap([.. Enumerable.Repeat(new string(',', 30), 26)]).ToWorld();
        for (int y = 0; y < 26; y++)
            for (int x = 0; x < 30; x++)
            {
                bool place = x is >= 6 and < 24 && y is >= 10 and < 22;
                world.SetTile(TileLayer.Ground, x, y, place ? Tiles.SkyGrass : y >= 7 ? under : Tiles.Loam);
                world.SetTile(TileLayer.Wall, x, y, place ? Tiles.None : y >= 7 ? rock : Tiles.MossrockWall);
            }
        return world;
    }

    [Test]
    public static void TheDayReachesRightUpToIt()
    {
        static (double Foot, int Rays, int OnRock) Of(World world)
        {
            var light = new LightField();
            light.Begin(world, 0, 0, 30, 26);
            light.AddDaylight(0);
            light.Finish();
            double sum = 0;
            for (int x = 8; x < 22; x++)
            {
                (float r, float g, float b) = light.FloorOf(x, 10);
                sum += (r + g + b) / 3;
            }
            int rays = 0, onRock = 0;
            for (int cy = 0; cy < 2; cy++)
                for (int cx = 0; cx < 2; cx++)
                {
                    var baked = new BakedChunk(cx, cy);
                    ChunkBaker.List(world, baked);
                    foreach ((int x, int y) in baked.Rays)
                    {
                        rays++;
                        if (world.IsWall(x, y)) onRock++;
                    }
                }
            return (sum / 14, rays, onRock);
        }
        (double foot, int rays, int onRock) = Of(Meadow(Tiles.TurfEarthWall, Tiles.SkyEarth));
        (double before, _, _) = Of(Meadow(Tiles.MossrockWall, Tiles.Loam));
        Console.WriteLine($"    the floor at the foot of rock under grass has {foot:0.00} of the day, at the foot of the land's {before:0.00}; {rays} rays fall at its foot");
        Check.That(foot > 0.6 && foot > 1.6 * before, $"The day reaches right up to rock that grass grows on ({foot:0.00} at its foot, {before:0.00} at that of a rock under the roof).");
        Check.That(rays > 3 && onRock == 0, $"And its rays fall on the grass before it, none on the rock ({rays}, {onRock} on rock).");
    }

    [Test]
    public static void WhereItIsDugAwayThePlaceGrows()
    {
        var play = new Play(Meadow(Tiles.TurfEarthWall, Tiles.SkyEarth), (12, 14));
        World world = play.Session.World;
        world.SetTile(TileLayer.Wall, 12, 9, Tiles.None);
        Check.Equal(Tiles.SkyEarth, world.GetTile(TileLayer.Ground, 12, 9), "Bare earth lies where a block of it stood.");
        Check.That(play.Session.Census.Lit(12, 9), "And the day falls on it.");
        foreach (ushort wall in new[] { Tiles.TurfEarthWall, Tiles.TurfCobbleWall, Tiles.TurfBlockWall })
            Check.That(Tiles.IsTurfed(wall) && Items.Named(Tiles.Of(wall).Drops) != null, $"A {Tiles.Of(wall).Name} gives what it is of.");
        Check.That(!Tiles.IsTurfed(Tiles.MossrockWall) && !Tiles.IsTurfed(Tiles.None), "Moss is no grass.");
    }
}
