// The sites (milestone 29, decision 0213; Content's Structures.Sites.cs, Game.Sim's Sites): each is whole whatever it is grown from, stands near home in every world, and answers whoever comes: a bath gives hearts back, a great glowcap light, a poppy fire, a hive honey, and bees.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SiteTests
{
    const int TS = World.TS;

    static readonly string[] open = [.. Enumerable.Repeat(new string('.', 40), 24)];

    static Play Field() => new(new TextMap(open));

    static void E(Play p, double then = 0.1)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
        p.Step(then);
    }

    [Test]
    public static void EachIsWholeWhateverItIsGrownFrom()
    {
        // What every one of a kind has, however it is grown: the letters of the thing one comes for, and how many tiles of it at the least.
        (string Name, string Letters, int Least)[] has =
        [
            ("geode", "AB", 10), ("geode", "E", 1), ("hot-spring", "w", 30), ("hot-spring", "Y", 1), ("poppy-field", "12", 2), ("poppy-field", "p", 18), ("bees", "H", 3), ("bees", "Q", 1), ("bees", "vxpUJV", 12),
            ("chest-isle", "12", 2), ("chest-isle", "w", 50), ("chest-isle-ash", "12", 2), ("chest-isle-ash", "w", 50), ("mother-lode", "M", 1), ("mother-lode", "iI56", 10), ("blind-lake", "w", 55), ("blind-lake", "D", 1), ("blind-lake", "q", 12),
        ];
        var plan = new Plan(1);
        foreach (string name in has.Select(h => h.Name).Distinct())
        {
            StructureRule rule = plan.Structures.All[plan.Structures.IndexOf(name)];
            var lacks = new Dictionary<string, int>();
            const int lays = 300;
            (int wide, int high) = (0, 0);
            for (int k = 1; k <= lays; k++)
            {
                string[] rows = Laid.LettersOf(rule, new Mulberry32(k * 7919));
                (wide, high) = (Math.Max(wide, rows[0].Length), Math.Max(high, rows.Length));
                foreach ((_, string letters, int least) in has.Where(h => h.Name == name))
                    if (rows.Sum(r => r.Count(letters.Contains)) < least) lacks[letters] = lacks.GetValueOrDefault(letters) + 1;
            }
            Console.WriteLine($"  {name}: {wide} by {high} tiles at the most{string.Concat(lacks.Select(l => $", {l.Value} of {lays} without enough of '{l.Key}'"))}");
            Check.That(lacks.Count == 0, $"Every {name} has all that makes it one ({string.Join(", ", lacks.Select(l => $"'{l.Key}' {l.Value} times too few"))}).");
        }
    }

    // A thing over several tiles laid by one of them alone is seen cut off at that tile's edge: the owner saw it at the hot spring, 30 December 2026.
    [Test]
    public static void WhatIsBroadIsNeverLaidInHalves()
    {
        var plan = new Plan(1);
        int broad = 0;
        foreach (StructureRule rule in plan.Structures.All)
        {
            var parts = rule.Kind.Legend.Where(l => l.Object.Length > 0 && Tiles.Named(l.Object) is { } t && Tiles.IsBroad[t.Id]).ToDictionary(l => l.Letter, l => (Tile: Tiles.Named(l.Object)!, Part: Tiles.PartOf(Tiles.Named(l.Object)!.Id, l.State)));
            if (parts.Count == 0) continue;
            for (int k = 1; k <= 60; k++)
            {
                string[] rows = Laid.LettersOf(rule, new Mulberry32(k * 7919));
                for (int y = 0; y < rows.Length; y++)
                    for (int x = 0; x < rows[y].Length; x++)
                    {
                        if (!parts.TryGetValue(rows[y][x], out var part)) continue;
                        broad++;
                        // Where its first tile lies, and from there every other of it.
                        (int east, int north) = part.Part;
                        for (int n = 0; n < part.Tile.Deep; n++)
                            for (int e = 0; e < part.Tile.Wide; e++)
                            {
                                int tx = x - east + e, ty = y + north - n;
                                bool there = ty >= 0 && ty < rows.Length && tx >= 0 && tx < rows[ty].Length && parts.TryGetValue(rows[ty][tx], out var other) && other.Tile == part.Tile && other.Part == (e, n);
                                Check.That(there, $"A {rule.Kind.Name} lays its {part.Tile.Name} whole ('{rows[y][x]}' at {x}, {y}, lay {k}).");
                            }
                    }
            }
        }
        Check.That(broad > 500, $"and there were some to look at ({broad})");
    }

    [Test]
    public static void OneOfEachStandsNearHomeInEveryWorld()
    {
        double least = double.MaxValue, spent = 0;
        int worlds = 40;
        for (int seed = 1; seed <= worlds; seed++)
        {
            var plan = new Plan(seed);
            long before = System.Diagnostics.Stopwatch.GetTimestamp();
            _ = plan.Landmarks.Everywhere();
            spent += System.Diagnostics.Stopwatch.GetElapsedTime(before).TotalMilliseconds;
            foreach (string name in SiteLookTests.All)
            {
                int kind = plan.Structures.IndexOf(name);
                Check.That(plan.Structures.All[kind].InMass >= 0 || plan.Landmarks.Everywhere().Any(l => l.Kind == kind), $"Seed {seed}: there is a {name} near home.");
                Laid laid = SiteLookTests.In(plan, name);
                double far = Math.Sqrt((double)laid.Middle.X * laid.Middle.X + (double)laid.Middle.Y * laid.Middle.Y);
                least = Math.Min(least, far);
                Check.That(far < 640, $"Seed {seed}: a {name} is {far:0} tiles from home.");
            }
        }
        Console.WriteLine($"  the sites of {worlds} worlds: one of each near home, the nearest of all {least:0} tiles off; choosing what a world has a set number of takes {spent / worlds:0} ms");
    }

    // The owner, 30 December 2026: "you just walk in and it heals".
    [Test]
    public static void WhoeverWalksIntoAHotSpringIsHealed()
    {
        Play p = Field();
        for (int y = 8; y <= 12; y++)
            for (int x = 14; x <= 20; x++) p.World.SetTile(TileLayer.Ground, x, y, Tiles.HotSpring);
        p.Stand(12.5, 10.5);
        p.Player.Health -= 60;
        p.Player.Glow = 5;
        double hurt = p.Player.Health;
        p.Step(2);
        Check.That(Math.Abs(p.Player.Health - hurt) < 1e-9 && p.Session.Wild.Chosen.Thing == WildThing.None, "Beside it nothing happens, and there is nothing to be done with it.");
        p.Walk(1, 0).Step(1.2).Walk(0, 0);
        Check.Equal(Tiles.HotSpring, p.World.GetTile(TileLayer.Ground, (int)(p.Player.Body.X / TS), (int)(p.Player.Body.Y / TS)), "One walks into it.");
        Check.That(p.Session.Sites.InSpring, "And is in it.");
        p.Step(Sites.HeartEvery * 3);
        Check.That(p.Player.Health >= hurt + 3 * Player.PerHeart - 1e-9 && p.Player.Glow > 20, $"Hearts come back one after another, and Glow ({hurt:0} to {p.Player.Health:0}).");
        p.Step(Sites.HeartEvery / 2);
        SavedWorld saved = WorldJson.Read(WorldJson.Write(p.Session, 1, Plan.GenVersion, "a test"));
        Check.Equal(p.Session.Sites.Keep().WadesFor, saved.Sites.WadesFor, "How long it is until the next is saved.");
        p.Walk(-1, 0).Step(1.6).Walk(0, 0).Step(0.1);
        double whole = p.Player.Health;
        p.Step(1.5);
        Check.That(Math.Abs(p.Player.Health - whole) < 1e-9 && p.Session.Sites.Keep().IsNone, "Out of it again nothing more comes back.");
    }

    // From where one bridge that rolls out reaches the island of a pond: the tile one stands on, the way, and over how many tiles of water; the nearest of all. Nothing if there is none.
    internal static (int X, int Y, int WayX, int WayY, int Over)? Over(World world, Laid pond)
    {
        // The island: where the chest stands, and what one can walk to from there.
        (int X, int Y) chest = (from y in Enumerable.Range(pond.Y, pond.Height) from x in Enumerable.Range(pond.X, pond.Width) where Tiles.IsHomeChest(world.GetTile(TileLayer.Object, x, y)) select (x, y)).First();
        var isle = new HashSet<(int, int)>();
        var next = new Queue<(int X, int Y)>();
        foreach ((int dx, int dy) in ((int, int)[])[(0, 1), (1, 1), (-1, 0), (2, 0), (0, -1), (1, -1)])
            if (Wayfinding.Open(world, chest.X + dx, chest.Y + dy) && isle.Add((chest.X + dx, chest.Y + dy))) next.Enqueue((chest.X + dx, chest.Y + dy));
        while (next.TryDequeue(out (int X, int Y) t))
            foreach ((int dx, int dy) in ((int, int)[])[(1, 0), (-1, 0), (0, 1), (0, -1)])
                if (Wayfinding.Open(world, t.X + dx, t.Y + dy) && isle.Add((t.X + dx, t.Y + dy))) next.Enqueue((t.X + dx, t.Y + dy));
        Check.That(isle.Count < 40, $"The chest stands on an island ({isle.Count} tiles one can walk to from it).");
        (int, int, int, int, int)? best = null;
        int least = Kit.BridgeLong + 1;
        foreach ((int x, int y) in isle)
            foreach ((int wx, int wy) in ((int, int)[])[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                int over = 0;
                while (over < least && !isle.Contains((x - (over + 1) * wx, y - (over + 1) * wy)) && Tiles.NoFooting(world.GetTile(TileLayer.Ground, x - (over + 1) * wx, y - (over + 1) * wy)) && world.GetTile(TileLayer.Object, x - (over + 1) * wx, y - (over + 1) * wy) == Tiles.None && !world.IsWall(x - (over + 1) * wx, y - (over + 1) * wy)) over++;
                (int bx, int by) = (x - (over + 1) * wx, y - (over + 1) * wy);
                if (over < 1 || over >= least || isle.Contains((bx, by)) || !Wayfinding.Open(world, bx, by)) continue;
                (least, best) = (over, (bx, by, wx, wy, over));
            }
        return best;
    }

    // The owner, 30 December 2026: no caps that throw one, no stones that sink; a bridge that rolls out, which a workbench makes, is enough by itself.
    [Test]
    public static void OneBridgeReachesTheIslandAndItsChest()
    {
        var all = new List<int>();
        foreach (int seed in (int[])[1, 2, 3, 5, 8, 13])
            foreach (string name in (string[])["chest-isle", "chest-isle-ash"])
            {
                GameSession s = NewGame.Start(seed);
                s.Spawning.Quiet = true;
                Laid pond = SiteLookTests.In(s.Generation.Plan!, name);
                s.Generation.EnsureAround((pond.Middle.X + 0.5) * TS, (pond.Middle.Y + 0.5) * TS);
                (int X, int Y, int WayX, int WayY, int Over)? found = Over(s.World, pond);
                Check.That(found != null, $"Seed {seed}: one bridge reaches from the shore to the island of a {name}.");
                (int bx, int by, int wx, int wy, int over) = found!.Value;
                Check.That(over >= 2, $"Seed {seed}: there are two tiles of water or more before it ({over}).");
                all.Add(over);
                s.Player.StandAt((bx + 0.5) * TS, (by + 0.5) * TS);
                s.Player.Bag.Put(0, new ItemStack(Items.RollBridge, 1));
                s.Input = new PlayerInput { Slot = 0, AimX = (bx + 0.5 + 3 * wx) * TS, AimY = (by + 0.5 + 3 * wy) * TS };
                s.Step();
                s.Input = s.Input with { UsePressed = true, UseHeld = true };
                s.Step();
                s.Input = s.Input with { UsePressed = false, UseHeld = false };
                for (int k = 0; k < 90; k++) s.Step();
                Check.Equal(over, Enumerable.Range(1, over).Count(k => s.World.GetTile(TileLayer.Floor, bx + k * wx, by + k * wy) == Tiles.RollBridge), $"Seed {seed}: it lies over all of the water.");
            }
        Console.WriteLine($"  from the shore to an island: {string.Join(", ", all)} tiles of water");
    }

    // On the bottom of the blind lake lies a chest, and a line brings it up (decision 0221): wherever the lake is and whatever it is grown from, an old rod reaches it from somewhere on the shore.
    [Test]
    public static void AChestIsPulledUpOutOfTheBlindLake()
    {
        foreach (int seed in (int[])[1, 3, 5, 8])
        {
            GameSession s = NewGame.Start(seed);
            s.Spawning.Quiet = true;
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "blind-lake");
            s.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            for (int k = 0; k < 60; k++) s.Step();
            (int X, int Y) lay = (0, 0);
            int many = 0;
            for (int y = 0; y < laid.Rows.Count; y++)
                for (int x = 0; x < laid.Rows[y].Length; x++)
                    if (s.World.GetTile(TileLayer.Object, laid.X + x, laid.Y + y) == Tiles.SunkenChest) (lay, many) = ((laid.X + x, laid.Y + y), many + 1);
            Check.Equal(1, many, $"Seed {seed}: one chest lies in the lake ({laid.Rows.Sum(r => r.Count(c => c == 'D'))} in its letters).");
            // From the shore, wherever feet stand and an old rod reaches it.
            double toX = (lay.X + 1) * TS, toY = (lay.Y + 0.5) * TS;
            s.Player.Bag.Put(0, new ItemStack(Items.OldRod, 1));
            s.Input = new PlayerInput { Slot = 0 };
            (double X, double Y)? bank = null;
            for (int y = lay.Y - 6; y <= lay.Y + 6 && bank == null; y++)
                for (int x = lay.X - 6; x <= lay.X + 6 && bank == null; x++)
                    if (Wayfinding.Open(s.World, x, y) && Math.Sqrt(((x + 0.5) * TS - toX) * ((x + 0.5) * TS - toX) + ((y + 0.5) * TS - toY) * ((y + 0.5) * TS - toY)) < 5 * TS) bank = ((x + 0.5) * TS, (y + 0.4) * TS);
            Check.That(bank != null, $"Seed {seed}: an old rod reaches it from the shore.");
            s.Player.StandAt(bank!.Value.X, bank.Value.Y);
            s.Step();
            s.Input = new PlayerInput { Slot = 0, AimX = toX, AimY = toY, UsePressed = true, UseHeld = true };
            s.Step();
            for (int k = 0; k < 60 * 30 && s.Angling.State != null; k++)
            {
                s.Input = new PlayerInput { Slot = 0, AimX = toX, AimY = toY, UseHeld = s.Angling.State.Act == AngleAct.Fights };
                s.Step();
            }
            int chests = 0;
            for (int y = lay.Y - 14; y <= lay.Y + 14; y++)
                for (int x = lay.X - 14; x <= lay.X + 14; x++)
                {
                    Check.That(s.World.GetTile(TileLayer.Object, x, y) != Tiles.SunkenChest, $"Seed {seed}: it lies there no more.");
                    if (Tiles.IsHomeChest(s.World.GetTile(TileLayer.Object, x, y)) && Tiles.SealOf(s.World.GetState(TileLayer.Object, x, y)) == FoundChests.Of("lake")) chests++;
                }
            Check.Equal(1, chests, $"Seed {seed}: it stands on the shore, and nobody has opened it.");
            Check.That(!s.World.IsWall((int)(s.Player.Body.X / TS), (int)(s.Player.Body.Y / TS)), "Whoever pulled it in stands where they stood.");
        }
    }

    [Test]
    public static void PoppiesSpitBehindWhoeverRunsAndSetEachOtherOff()
    {
        Play p = Field();
        for (int x = 14; x <= 24; x += 1) p.World.SetTile(TileLayer.Object, x, 10, Tiles.FirePoppy);
        p.Stand(11.5, 10.6);
        double whole = p.Player.Health;
        p.Walk(1, 0).Step(3.6);
        p.Walk(0, 0).Step(1.2);
        int shut = Enumerable.Range(14, 11).Count(x => p.World.GetTile(TileLayer.Object, x, 10) == Tiles.FirePoppyShut);
        Check.That(shut == 11, $"One brushed sets off the next, and so on ({shut} of 11).");
        Check.That(p.Sounds.Contains(Cues.PoppySwells) && p.Sounds.Contains(Cues.PoppySpits), "They swell, and spit.");

        // One alone, and somebody runs past it with a beast behind.
        p = Field();
        p.World.SetTile(TileLayer.Object, 16, 10, Tiles.FirePoppy);
        p.Stand(13.5, 10.6);
        Mob beast = p.Spawn(Creatures.Mossback, 10.5, 10.6);
        beast.Health = 999;
        p.Walk(1, 0).Step(2.2);
        Check.That(p.Player.Health > whole - 12, $"Whoever keeps running is past before it spits ({whole - p.Player.Health:0} lost).");
        p.Walk(0, 0);
        p.Step(60);
        Check.Equal(Tiles.FirePoppy, p.World.GetTile(TileLayer.Object, 16, 10), "And after a while it is ripe again.");

        p = Field();
        p.World.SetTile(TileLayer.Object, 16, 10, Tiles.FirePoppy);
        p.Stand(30, 20);
        Mob near = p.Spawn(Creatures.Mossback, 17.2, 10.6);
        double had = near.Health;
        Mob goes = p.Spawn(Creatures.Mossback, 15.2, 10.6);
        p.Stand(19.5, 10.6);
        Check.That(p.StepUntil(() => p.World.GetTile(TileLayer.Object, 16, 10) == Tiles.FirePoppyShut, 6) && (near.Health < had || goes.Health < had), "Beasts set them off too, and are burnt.");
    }

    [Test]
    public static void HoneyIsTakenAndBeesComeOfTakingMore()
    {
        Play p = Field();
        p.World.SetTile(TileLayer.Object, 15, 10, Tiles.Hive);
        p.World.SetTile(TileLayer.Object, 19, 10, Tiles.Hive);
        p.Stand(15.5, 11.6).Step(0.1);
        E(p, 1);
        Check.That(p.World.GetTile(TileLayer.Object, 15, 10) == Tiles.HiveEmpty && p.Player.Bag.CountInSlots(Items.Honey) + p.Session.Drops.All.Where(d => d.Item == Items.Honey).Sum(d => d.Count) >= 2, "The honey of one is theirs.");
        Check.That(p.Session.Mobs.All.Count == 0 && p.Session.Sites.Stirred, "The bees let it pass, and remember.");
        p.Stand(19.5, 11.6).Step(0.1);
        E(p, 0.2);
        Mob bees = p.Session.Mobs.All.Single(m => m.Kind.Id == Creatures.Bees);
        double whole = p.Player.Health;
        p.Step(3);
        Check.That(p.Player.Health < whole, "Take from another, and they come and sting.");
        Check.That(p.StepUntil(() => !p.Session.Mobs.All.Contains(bees), 12), "After a while they have had enough.");

        // One that is struck to pieces gives its honey too, and its bees at once.
        p = Field();
        p.World.SetTile(TileLayer.Object, 15, 10, Tiles.Hive);
        p.Give(Items.StonePick).Hold(Items.StonePick).Stand(15.5, 11.6).PointAt(15, 10).Use().Step(1.2).Use(false).Step(0.1);
        Check.That(p.World.GetTile(TileLayer.Object, 15, 10) == Tiles.None && p.Session.Mobs.All.Any(m => m.Kind.Id == Creatures.Bees), "A hive broken lets its bees out.");

        // Water saves whoever gets to it.
        p = Field();
        p.World.SetTile(TileLayer.Object, 15, 10, Tiles.Hive);
        p.World.SetTile(TileLayer.Object, 17, 10, Tiles.Hive);
        for (int x = 20; x < 30; x++)
            for (int y = 6; y < 16; y++) p.World.SetTile(TileLayer.Ground, x, y, Tiles.SeaShallows);
        p.Stand(15.5, 11.6).Step(0.1);
        E(p);
        p.Stand(17.5, 11.6).Step(0.1);
        E(p);
        p.Walk(1, 0).Step(2.2);
        Check.That(p.Session.Mobs.All.All(m => m.Kind.Id != Creatures.Bees), "They lose whoever is in the water.");
    }

    [Test]
    public static void CrystalRingsWhenItIsStruck()
    {
        Play p = Field();
        p.World.SetTile(TileLayer.Object, 15, 10, Tiles.CrystalFirst);
        p.World.SetTile(TileLayer.Object, 17, 10, Tiles.CrystalSeedFirst);
        int told = 0;
        p.Session.Sites.Told += (moment, _, _, _) => told += moment == SiteMoment.Rings ? 1 : 0;
        p.Give(Items.StonePick).Hold(Items.StonePick).Stand(15.5, 11.6).PointAt(15, 10).Use().Step(0.4);
        p.Use(false).Stand(17.5, 11.6).PointAt(17, 10).Use().Step(0.4);
        Check.That(told >= 2 && p.Sounds.Contains(Cues.CrystalLow) && p.Sounds.Contains(Cues.CrystalHigh), "A large one low, a young one high.");
    }
}
