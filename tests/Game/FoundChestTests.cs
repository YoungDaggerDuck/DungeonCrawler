// The chests one finds out in the lands (decision 0212; Content's FoundChests.cs, ChestLies.cs and Hoards.cs, Game.Gen's Caches.cs, the simulation's Chests.Found.cs and Bolt.cs): each opens and holds what its line says, once; the strongbox wants its key, the moon's the night; the one with legs runs, and is
// caught; and they lie where one has to look for them, and can be walked up to.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class FoundChestTests
{
    const int First = Bag.FirstChest;

    static Play Beside(int line, int seed = 1)
    {
        var play = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 40), 8), new string('.', 12) + "@" + new string('.', 27), .. Enumerable.Repeat(new string('.', 40), 11)]), seed);
        Chests.Lay(play.World, 12, 7, line);
        play.Step(0.05);
        return play;
    }

    static void E(Play p, double then = 0.4)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
        p.Step(then);
    }

    static void ToHour(Play p, int hour) => p.Command($"/time {hour}");

    [Test]
    public static void EachOpensOnceAndHoldsWhatItsLineSays()
    {
        for (int k = 0; k < FoundChests.All.Length; k++)
        {
            FoundChest line = FoundChests.All[k];
            Hoard hoard = Hoards.Named(line.Hoard)!;
            Play p = Beside(k);
            ushort key = Items.Named(line.Key)!.Id;
            if (line.Lock == ChestLock.Key) p.Give(key);
            Check.That(Chests.SealAt(p.World, 12, 7) == k && Chests.IsUnopened(p.World, 12, 7) && p.Session.Chests.Holds(12, 7), $"{line.Name}: nobody has opened it, and it is not to be taken away yet.");
            if (line.Chest == "moon") ToHour(p, 22);
            p.Step(0.6);
            E(p, 1.2);
            Check.That(p.Session.Chests.Open is { X: 12, Y: 7 } && !Chests.IsUnopened(p.World, 12, 7) && p.Session.Chests.WasOpened(12, 7), $"{line.Name}: E opens it, and it has been opened from then on.");
            Bag bag = p.Player.Bag;
            var held = Enumerable.Range(First, Tiles.Of(p.World.GetTile(TileLayer.Object, 12, 7)).Room).Select(i => bag[i]).Where(i => !i.IsEmpty).ToList();
            foreach (HoardLine sure in hoard.Sure) Check.That(held.Any(h => h.Item == Items.Named(sure.Item)!.Id || sure.Item == "coin" && Money.Is(h.Item)), $"{line.Name}: there is always {sure.Item} in it.");
            Check.That(held.Count >= hoard.Sure.Length + hoard.Some.Length, $"{line.Name}: and something of each of its lots ({held.Count} things).");
            Check.That(line.Lock != ChestLock.Key || bag.SlotOf(key) < 0, "A key stays in its lock.");
            Array.Clear(p.Session.Chests.In(12, 7)!.Slots);
            E(p);
            E(p);
            Check.That(Enumerable.Range(First, 30).All(i => bag[i].IsEmpty), $"{line.Name}: opened again there is nothing new in it.");
            E(p);
            p.Give(Items.WoodPick).Hold(Items.WoodPick).Stand(12.5, 8.4).PointAt(12, 7).Use();
            Check.That(p.StepUntil(() => p.World.GetTile(TileLayer.Object, 12, 7) == Tiles.None, 4), $"{line.Name}: empty, it is dug up,");
            p.Use(false);
            Check.That(p.StepUntil(() => bag.SlotOf(Items.Named(line.Chest + "-chest")!.Id) >= 0, 4), $"{line.Name}: and taken home.");
        }
    }

    [Test]
    public static void AStrongboxWantsItsKeyAndTheMoonsChestTheNight()
    {
        Play p = Beside(FoundChests.Of("strongbox"));
        E(p);
        Check.That(p.Session.Chests.Open == null && Chests.IsUnopened(p.World, 12, 7) && p.Sounds.Contains(Cues.LockHolds) && p.Notes.Any(n => n.Text.Contains("key")), "With no key it holds, and says what is missing.");
        p.Give(Items.RavenKey);
        E(p);
        Check.That(p.Session.Chests.Open != null && p.Sounds.Contains(Cues.LockOpens), "With it, it opens.");

        p = Beside(FoundChests.MoonByDay);
        ToHour(p, 12);
        p.Step(0.6);
        E(p);
        Check.That(p.Session.Chests.Open == null && Chests.SealAt(p.World, 12, 7) == FoundChests.MoonByDay && p.Notes.Any(n => n.Text.Contains("moon")), "By day the moon's does not open.");
        ToHour(p, 21);
        p.Step(0.6);
        Check.Equal(FoundChests.MoonByNight, Chests.SealAt(p.World, 12, 7), "As it is night its moon is lit");
        Check.That(p.Sounds.Contains(Cues.MoonLights), "and is heard.");
        ToHour(p, 7);
        p.Step(0.6);
        Check.Equal(FoundChests.MoonByDay, Chests.SealAt(p.World, 12, 7), "In the morning it is dark again.");
        ToHour(p, 23);
        p.Step(0.6);
        E(p);
        Check.That(p.Session.Chests.Open != null, "And by night it opens.");
        ToHour(p, 12);
        p.Step(0.6);
        Check.Equal(-1, Chests.SealAt(p.World, 12, 7), "One that has been opened stays open to whoever comes, by day too.");
    }

    [Test]
    public static void OneWithLegsRunsAndIsCaught()
    {
        Play Hall(int seed = 1)
        {
            var p = new Play(new TextMap(["##############################", .. Enumerable.Repeat("#............................#", 18), "##############################"]), seed);
            p.World.SetTile(TileLayer.Object, 1, 1, Tiles.None);
            return p;
        }
        Play p = Hall();
        p.Stand(6.5, 12.5);
        Mob mob = p.Spawn(Creatures.LeggedChest, 15, 9.5);
        p.Step(2);
        Check.That(mob.State == MobState.Idle && mob.Body.X == 15 * World.TS, "Left alone it stands there as a chest stands.");
        p.Stand(12.6, 9.6).Step(1.4);
        Check.That(mob.State == MobState.Bolt && p.Sounds.Contains(Cues.ChestStirs) && p.Sounds.Contains(Cues.ChestRuns), "Somebody comes near, and it is up and off.");
        double fastest = 0, most = 0;
        for (int i = 0; i < 240; i++)
        {
            double x = mob.Body.X, y = mob.Body.Y;
            p.Ticks(1);
            fastest = Math.Max(fastest, Math.Sqrt((mob.Body.X - x) * (mob.Body.X - x) + (mob.Body.Y - y) * (mob.Body.Y - y)) * 60);
            most = Math.Max(most, Math.Abs(mob.Body.X - p.Player.Body.X) + Math.Abs(mob.Body.Y - p.Player.Body.Y));
        }
        Check.That(fastest > Player.Speed * 1.15 && fastest < Player.Speed * 1.8, $"It is faster than anybody walks ({fastest:0} pixels a second).");
        Check.That(p.Player.Health == p.Player.MaxHealth, "It harms nobody.");

        // Whoever runs after it has it before long: it has to get its breath back.
        int caught = 0;
        double longest = 0, all = 0;
        for (int seed = 1; seed <= 12; seed++)
        {
            Play q = Hall(seed);
            q.Stand(6.5, 9.5);
            Mob it = q.Spawn(Creatures.LeggedChest, 14, 9.5);
            double took = 0;
            while (took < 40 && q.Session.Mobs.All.Contains(it))
            {
                double dx = it.Body.X - q.Player.Body.X, dy = it.Body.Y - q.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
                q.Walk(dx / far, dy / far);
                q.Session.Input = q.Session.Input with { InteractPressed = q.Session.Wild.Chosen.Thing == WildThing.Legs };
                q.Ticks(1);
                took += GameSession.Tick;
            }
            if (q.Session.Mobs.All.Contains(it)) continue;
            caught++;
            longest = Math.Max(longest, took);
            all += took;
            int sits = 0;
            for (int y = 1; y < 19; y++)
                for (int x = 1; x < 29; x++) sits += Chests.SealAt(q.World, x, y) == FoundChests.Of("restless") ? 1 : 0;
            Check.Equal(1, sits, "It sits down, one chest that nobody has opened.");
            Check.That(q.Sounds.Contains(Cues.ChestSits), "And is heard to.");
        }
        Console.WriteLine($"  chests with legs: {caught} of 12 caught by somebody who runs straight after them, {all / Math.Max(1, caught):0.0} s on the whole, {longest:0.0} s at the longest");
        Check.That(caught == 12 && longest is > 3 and < 30, "Whoever keeps after it catches it, and it is no matter of a moment.");

        // Hit three times it gives up as well, and leaves coins as it is hit.
        Play h = Hall(3);
        h.Stand(8.5, 9.5).Give(Items.WoodSword).Hold(Items.WoodSword);
        Mob hit = h.Spawn(Creatures.LeggedChest, 10, 9.6);
        h.Step(0.3);
        for (int k = 0; k < 3; k++)
        {
            Check.That(h.Session.Mobs.All.Contains(hit), "It takes three.");
            hit.Health -= 10;
            h.Step(0.5);
        }
        Check.That(!h.Session.Mobs.All.Contains(hit), "The third makes it give up.");
        Check.That(h.Session.Drops.All.Any(d => d.Item == Items.Coin), "Each shakes coins out of it.");
    }

    // What generation lays on a tile, and what the tile east of it says.
    static (ushort, byte) Laid(Plan plan, int x, int y)
    {
        Chunk west = ChunkGen.Make(plan, Num.FloorDiv(x, Chunk.Size), Num.FloorDiv(y, Chunk.Size)), east = ChunkGen.Make(plan, Num.FloorDiv(x + 1, Chunk.Size), Num.FloorDiv(y, Chunk.Size));
        return (west.Tiles(TileLayer.Object)[Chunk.Index(x - west.TileX, y - west.TileY)], east.States(TileLayer.Object)[Chunk.Index(x + 1 - east.TileX, y - east.TileY)]);
    }

    [Test]
    public static void TheyLieWhereOneHasToLook()
    {
        int worlds = 4, squares = 0, some = 0;
        var kinds = new SortedDictionary<string, int>();
        double hidden = 0;
        for (int seed = 1; seed <= worlds; seed++)
        {
            var plan = new Plan(seed);
            var home = new List<(int X, int Y)>();
            int round = 360 / Caches.Across;
            for (int sy = -round; sy <= round; sy++)
                for (int sx = -round; sx <= round; sx++)
                {
                    squares++;
                    if (plan.Caches!.In(sx, sy) is not { } cache) continue;
                    some++;
                    string name = FoundChests.All[cache.Kind].Name;
                    kinds[name] = kinds.GetValueOrDefault(name) + 1;
                    home.Add((cache.X, cache.Y));
                    // It is there, its back to the rock, and there is a floor before it.
                    (ushort west, byte seal) = Laid(plan, cache.X, cache.Y);
                    if (!cache.Runs) Check.That(west == plan.Caches.TileOf(cache.Kind) && Tiles.SealOf(seal) == cache.Kind, $"Seed {seed}: the {name} at {cache.X}, {cache.Y} is laid, and says what it is.");
                    else Check.That(west == Tiles.None && Life.In(plan, ChunkGen.Make(plan, Num.FloorDiv(cache.X, Chunk.Size), Num.FloorDiv(cache.Y, Chunk.Size))).Count(l => l.Creature == Creatures.LeggedChest) == 1, "One with legs stands there itself.");
                    for (int i = 0; i < 2; i++)
                    {
                        Check.That(ChunkGen.Tile(plan, cache.X + i, cache.Y - 1).Wall != Tiles.None, $"Seed {seed}: its back is to the rock at {cache.X}, {cache.Y}.");
                        var before = ChunkGen.Tile(plan, cache.X + i, cache.Y + 1);
                        Check.That(before.Wall == Tiles.None && !Tiles.NoFooting(before.Ground) && !Tiles.Of(before.Object).Blocks, "And one can stand before it.");
                    }
                    int rock = 0;
                    for (int j = -3; j <= 3; j++)
                        for (int i = -3; i <= 4; i++) rock += ChunkGen.Tile(plan, cache.X + i, cache.Y + j).Wall != Tiles.None ? 1 : 0;
                    hidden += rock / 56.0;
                }
            (int X, int Y) near = home.OrderBy(c => c.X * c.X + c.Y * c.Y).First();
            Console.WriteLine($"  seed {seed}: {home.Count} chests in the caves within 360 tiles, the nearest {Math.Sqrt(near.X * near.X + near.Y * near.Y):0} tiles from home");
        }
        Console.WriteLine($"  one square in {(double)squares / some:0.0} has one; {string.Join(", ", kinds.Select(k => $"{k.Key} {100.0 * k.Value / some:0}%"))}; {100 * hidden / some:0}% of what is about one is rock");
        Check.That(some > 40 * worlds && kinds.ContainsKey("cave") && kinds.ContainsKey("mossy") && kinds.ContainsKey("ember") && kinds.ContainsKey("moon-day") && kinds.ContainsKey("restless"), "Every kind there is lies in the first lands.");
    }

    [Test]
    public static void WhatHasBeenOpenedAndWhatTheTrinketsHaveUnderWayAreSaved()
    {
        Play p = Beside(FoundChests.Of("cave"));
        E(p);
        SavedWorld saved = WorldJson.Read(WorldJson.Write(p.Session, 1, Plan.GenVersion, "a test"));
        Check.That(saved.Chests.Opened.SequenceEqual([(12, 7)]) && saved.Chests.Opened.SequenceEqual(p.Session.Chests.Keep().Opened), "Which have been opened is saved.");
        Check.That(saved.Trinkets == TrinketsKept.None, "Nothing is under way.");
    }
}
