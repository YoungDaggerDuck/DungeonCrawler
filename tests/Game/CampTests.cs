// The camps, as the raven thieves have them (milestone 29, decision 0216; what only goblins do in theirs is in GoblinCampTests.cs; the owner, 29 December 2026: they come back while their camp stands, and settle elsewhere when it is torn down): how they are spread as a world begins, how one grows by the day, comes back and moves; how its people sleep, call and ring; and the cage.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class CampTests
{
    const int TS = World.TS;

    static GameSession Begun(int seed)
    {
        GameSession s = NewGame.Start(seed);
        s.Spawning.Quiet = true;
        s.Step();
        return s;
    }

    // Puts the player before the gate of a camp, where the way in is, or at a place in it, and lets the world round it be made.
    static void Goes(GameSession s, Camp c, double x = -1, double y = -1)
    {
        s.Commands.Run($"/go {c.X + c.Layout.Wide / 2} {c.Y + c.Layout.High / 2}");
        s.Step();
        int row = Array.FindIndex(c.Layout.Rows, r => r.Contains('@'));
        s.Player.StandAt((c.X + (x < 0 ? c.Layout.Rows[row].IndexOf('@') + 0.5 : x)) * TS, (c.Y + (y < 0 ? row + 0.7 : y)) * TS);
        for (int k = 0; k < 4; k++) s.Step();
    }

    static void Away(GameSession s)
    {
        s.Commands.Run("/go start");
        for (int k = 0; k < 4; k++) s.Step();
    }

    static Camp Aged(GameSession s, double days)
    {
        Camp c = s.Camps.All.First(k => k is { Lived: true, Folk: CampFolk.Ravens });
        c.Since = s.Tavern.Hours - 24 * days;
        return c;
    }

    /// <summary>A camp of the thieves that has stood for some days, all of them awake and after the player, who stands at its edge.</summary>
    internal static (GameSession Session, Camp Camp) Roused(int seed)
    {
        GameSession s = Begun(seed);
        Camp c = Aged(s, 8);
        Goes(s, c);
        for (int k = 0; k < 60 * 6 && Of(s, c).Any(m => m.State is MobState.Idle); k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            foreach (Mob mob in Of(s, c))
                if (mob.State == MobState.Idle) s.Fighting.Land(mob, new Hit(1, 0, 0, s.Player));
            s.Step();
        }
        return (s, c);
    }

    static List<Mob> Of(GameSession s, Camp c) => [.. s.Mobs.All.Where(m => m.Camp == c.Number && m.Alive)];

    [Test]
    public static void TheLayoutsAreWhole()
    {
        foreach (CampLayout layout in CampPlan.Layouts)
            foreach (CampFolk folk in Enum.GetValues<CampFolk>())
                if (folk == CampFolk.Goblins || !layout.Ashore) Whole(layout, layout.Of(folk), $"{layout.Name}, {folk}");
    }

    static void Whole(CampLayout layout, CampSetting of, string named)
    {
        Check.That(layout.Rows.All(r => r.Length == layout.Wide), $"{named}: its rows are all as long.");
        var taken = new HashSet<(int, int)>();
        IEnumerable<(string Tile, int X, int Y)> things = of.Things.Select(t => (t.Tile, t.X, t.Y)).Append(("oak-chest", of.Chest.X, of.Chest.Y));
        foreach ((string tile, int x, int y) in things)
        {
            TileKind kind = Tiles.Named(tile) ?? throw new InvalidOperationException($"There is no tile {tile}.");
            for (int n = 0; n < kind.Deep; n++)
                for (int e = 0; e < kind.Wide; e++)
                {
                    Check.That(layout.Rows[y - n][x + e] is 'G' or 'x' or 'y', $"{named}: {tile} at {x}, {y} stands on open ground.");
                    Check.That(taken.Add((x + e, y - n)), $"{named}: nothing else stands where {tile} does, at {x}, {y}.");
                }
        }
        foreach (CampPost post in of.Posts)
        {
            foreach (string who in new[] { post.WhoIn(CampLand.Moss), post.WhoIn(CampLand.Ash) }.Distinct())
            {
                Check.That(Creatures.Named(who) != null, $"{named}: there is a {who}.");
                // (Its whole body, and not only its feet: one that touches something where it stands gets nowhere. Whoever is up in a tower stands on the ground only when that is gone.)
                double half = Creatures.Named(who)!.Radius * TS - 1;
                var places = new List<(double X, double Y)>();
                if (post.Act != CampAct.Perches) places.Add((post.X, post.Y));
                if (post.Else != default) places.Add(post.Else);
                if (post.Hut > 0) places.Add(((of.Homes[post.Hut - 1].X + 1) * TS, (of.Homes[post.Hut - 1].Y + 1) * TS + 15));
                foreach ((double x, double y) in places)
                {
                    foreach ((double cx, double cy) in new[] { (x - half, y - 0.1), (x + half, y - 0.1), (x - half, y - 2 * half), (x + half, y - 2 * half) })
                        Check.That(!taken.Contains(((int)(cx / TS), (int)(cy / TS))) && layout.Rows[(int)(cy / TS)][(int)(cx / TS)] is not ('W' or '?'), $"{named}: the {who} touches nothing where it stands at {x}, {y}.");
                    Check.That(!taken.Contains(((int)(x / TS), (int)(y / TS))) && layout.Rows[(int)(y / TS)][(int)(x / TS)] is 'G' or '@', $"{named}: the {who} stands at {x}, {y} on open ground.");
                }
            }
            Check.That(post.Hut <= of.Homes.Length && (post.Hut == 0 || of.Homes[post.Hut - 1].Stage <= post.Stage), $"{named}: the {post.Who} has a hut to sleep in from its first day on.");
            Check.That(post.Act != CampAct.Perches || of.Tower is { } tower && tower.Stage <= post.Stage, $"{named}: and whoever is up in a tower has one.");
        }
        Check.That(of.Homes.Length == CampPlan.Stages && of.Homes[0].Stage == 1, $"{named}: it begins with one tent or hut, and has three in the end.");
        if (of.Bell is { } bell) Check.Equal("camp-bell", of.Things.First(t => (t.X, t.Y) == bell).Tile, $"{named}: its bell is where it is said to be.");
        if (of.Cage is { } cage)
        {
            Check.Equal("camp-cage", of.Things.First(t => (t.X, t.Y) == cage).Tile, $"{named}: and so is its cage.");
            for (int x = cage.X; x < cage.X + 3; x++) Check.That(layout.Rows[cage.Y + 1][x] == 'G' && !taken.Contains((x, cage.Y + 1)), $"{named}: before its cage is room for whoever comes out.");
        }
        // Its palisade runs from rock to rock, but for the gate one walks through; where the way in is from the side there is none.
        if (!of.Things.Any(t => t.Tile == "camp-gate")) return;
        CampThing gate = of.Things.First(t => t.Tile == "camp-gate");
        for (int x = 0; x < layout.Wide; x++)
        {
            bool stake = taken.Contains((x, gate.Y)) && x != gate.X, way = Math.Abs(x - gate.X) <= 1;
            if (layout.Rows[gate.Y][x] == 'G' && layout.Rows[gate.Y - 1][x] == 'G' && layout.Rows[gate.Y + 1][x] is 'G' or '@') Check.That(stake != way, $"{named}: at {x}, {gate.Y} stands a palisade, or it is the gate.");
        }
    }

    [Test]
    public static void AWorldBeginsWithFourOfEachFolk()
    {
        foreach (int seed in new[] { 1, 2, 3, 42 })
        {
            GameSession s = Begun(seed);
            Check.Equal(2 * CampPlan.Layouts.Count(l => !l.Ashore), s.Camps.All.Count, $"Seed {seed}: there are clearings on home's land, two of each shape.");
            foreach (CampFolk folk in Enum.GetValues<CampFolk>())
            {
                Camp[] lived = [.. s.Camps.All.Where(c => c.Lived && c.Folk == folk)];
                Check.Equal(CampPlan.NearHome, lived.Length, $"Seed {seed}: in four of them live {folk}.");
                double[] days = [.. lived.OrderBy(c => Math.Abs((long)c.X) + Math.Abs((long)c.Y)).Select(c => (s.Tavern.Hours - c.Since!.Value) / 24)];
                Check.That(days.SequenceEqual(days.Order()) && days[0] < CampPlan.Second && days[^1] > CampPlan.Third, $"Seed {seed}: the nearest is the youngest, the farthest the oldest: {string.Join(", ", days.Select(d => d.ToString("0.0")))} days.");
            }
        }
    }

    [Test]
    public static void ItGrowsByTheDay()
    {
        GameSession s = Begun(3);
        Camp c = Aged(s, 0.5);
        (double Days, int Stage, string Who)[] times = [(0.5, 1, "raven-thief"), (3, 2, "raven-bowman raven-thief raven-thief"), (7, 3, "raven-bowman raven-bowman raven-brute raven-captain raven-thief raven-thief")];
        foreach ((double days, int stage, string who) in times)
        {
            c.Since = s.Tavern.Hours - 24 * days;
            Goes(s, c);
            Check.Equal(stage, c.Stage, $"After {days} days it is in stage {stage}.");
            Check.Equal(who, string.Join(' ', Of(s, c).Select(m => m.Kind.Name).Order()), "And these are at home.");
            foreach (CampThing thing in c.Setting.Things)
            {
                ushort there = s.World.GetTile(TileLayer.Object, c.X + thing.X, c.Y + thing.Y);
                bool stands = there == Tiles.Named(thing.Tile)!.Id;
                if (thing.Tile != "camp-fire") Check.Equal(thing.Stage <= stage, stands, $"After {days} days: {thing.Tile} at {thing.X}, {thing.Y} is {(thing.Stage <= stage ? "" : "not ")}there.");
                else Check.That(stands, "Its fire burns.");
            }
            (int cx, int cy) = c.Setting.Chest;
            int seal = Chests.SealAt(s.World, c.X + cx, c.Y + cy);
            Check.Equal(stage == 1 ? -1 : FoundChests.Of(stage == 2 ? "raven" : "strongbox"), seal, $"After {days} days its chest is what it should be.");
            Away(s);
            Check.That(Of(s, c).Count == 0 && !c.Here, "Nobody of it is in the world while the player is far.");
        }
    }

    [Test]
    public static void BeatenTheyComeBackAndTornDownTheySettleElsewhere()
    {
        GameSession s = Begun(3);
        Camp c = Aged(s, 3);
        Goes(s, c);
        foreach (Mob mob in Of(s, c)) mob.Health = 0;
        foreach (Mob mob in s.Mobs.All.Where(m => m.Camp == c.Number).ToList()) mob.Health = 0;
        for (int k = 0; k < 60 * (Camps.FireLasts + 2); k++) s.Step();
        Check.That(c.Beaten != null && c.Alive == 0, "All of them have fallen, and the camp knows it.");
        CampThing fire = c.Setting.Things.First(t => t.Tile == "camp-fire");
        Check.Equal(Tiles.CampFireOut, s.World.GetTile(TileLayer.Object, c.X + fire.X, c.Y + fire.Y), "Their fire has gone out.");
        Away(s);

        void Days(int days) => s.Commands.Run($"/time {days}d");
        Days(1);
        Goes(s, c);
        Check.Equal(0, Of(s, c).Count, "A day later it is still.");
        Away(s);
        Days(1);
        Goes(s, c);
        Check.Equal(1, Of(s, c).Count, "After two days one of them has come back to look.");
        Check.Equal(Tiles.CampFire, s.World.GetTile(TileLayer.Object, c.X + fire.X, c.Y + fire.Y), "And has lit the fire.");
        Away(s);
        Days(1);
        Goes(s, c);
        Check.That(Of(s, c).Count >= 3 && c.Beaten == null, $"After three all of them are there again: {Of(s, c).Count}.");
        (int cx, int cy) = c.Setting.Chest;
        Check.That(Chests.SealAt(s.World, c.X + cx, c.Y + cy) >= 0, "With a chest nobody has opened.");

        // Every tent down.
        int before = s.Camps.All.Count(k => k.Lived);
        for (int y = 0; y < c.Layout.High; y++)
            for (int x = 0; x < c.Layout.Wide; x++)
                if (s.World.GetTile(TileLayer.Object, c.X + x, c.Y + y) == Tiles.RavenTent) s.World.SetTile(TileLayer.Object, c.X + x, c.Y + y, Tiles.None);
        for (int k = 0; k < 70; k++) s.Step();
        Check.That(!c.Lived, "With its last tent the camp is gone.");
        Check.Equal(before - 1, s.Camps.All.Count(k => k.Lived), "There is one fewer.");
        Away(s);
        Days(1);
        s.Commands.Run("/time 23");
        for (int k = 0; k < 130; k++) s.Step();
        Check.Equal(before, s.Camps.All.Count(k => k.Lived), "A day later another has settled.");
        Check.That(!c.Lived, "And not in the same clearing.");
    }

    [Test]
    public static void AtNightTheySleepUntilSomebodyComesTooNear()
    {
        GameSession s = Begun(3);
        s.Commands.Run("/time 1");
        Camp c = Aged(s, 3);
        c.Seen = -100;
        Goes(s, c, 0.5, 0.5);
        List<Mob> people = Of(s, c);
        Check.That(people.Count == 3 && people.All(m => m.Asleep), $"In the middle of the night all of a small camp are asleep: {people.Count(m => m.Asleep)} of {people.Count}.");
        Mob near = people[0];
        // (A place about as far from it, and no nearer to any of the others.)
        double From(double x, double y) => people.Min(m => Math.Sqrt((m.Body.X - x) * (m.Body.X - x) + (m.Body.Y - y) * (m.Body.Y - y)));
        (double X, double Y) off = Enumerable.Range(0, 32).Select(k => (X: near.Body.X + 3.2 * TS * Math.Cos(k * Math.PI / 16), Y: near.Body.Y + 3.2 * TS * Math.Sin(k * Math.PI / 16))).Where(p => Wayfinding.Open(s.World, (int)Math.Floor(p.X / TS), (int)Math.Floor(p.Y / TS))).MaxBy(p => From(p.X, p.Y));
        s.Player.StandAt(off.X, off.Y);
        for (int k = 0; k < 120; k++) s.Step();
        Check.That(near.Asleep, $"Three tiles off nobody wakes ({c.Layout.Name}: {string.Join(", ", people.Select(m => $"{m.Kind.Name} {m.Body.X / TS - c.X:0.0} {m.Body.Y / TS - c.Y:0.0} {m.Asleep}"))}; {s.Player.Body.X / TS - c.X:0.0} {s.Player.Body.Y / TS - c.Y:0.0}).");
        s.Player.StandAt(near.Body.X - 1.2 * TS, near.Body.Y);
        for (int k = 0; k < 40; k++) s.Step();
        Check.That(!near.Asleep && near.State != MobState.Idle, "Beside one, it wakes, and is after them.");
        for (int k = 0; k < 180; k++) s.Step();
        Check.That(people.All(m => !m.Alive || !m.Asleep), "And soon all of them are up.");
    }

    [Test]
    public static void TheBellBringsAllOfThem()
    {
        GameSession s = Begun(3);
        Camp c = Aged(s, 7);
        s.Player.Bag.Put(Bag.FirstGear + Array.IndexOf(Bag.GearWear, Wear.Trinket), new ItemStack(Items.RavenMask, 1)); // (so that nobody minds who stands there)
        Goes(s, c, 0.5, 0.5);
        s.Step();
        List<Mob> people = Of(s, c);
        Check.That(!s.Camps.Minds(people[0]), "With one of their masks on they take the player for one of them.");
        double bx = (c.X + c.Setting.Bell!.Value.X + 0.5) * TS, by = (c.Y + c.Setting.Bell!.Value.Y + 1) * TS;
        double Farthest() => people.Max(m => Math.Sqrt(Math.Pow(m.Body.X - bx, 2) + Math.Pow(m.Body.Y - by, 2))) / TS;
        double before = Farthest();
        s.Player.StandAt(bx, by + 14);
        for (int k = 0; k < 6; k++) s.Step();
        s.Input = new PlayerInput { InteractPressed = true, AimX = bx, AimY = by - 10 };
        s.Step();
        Check.That(c.Lured > 0 && c.Rings > 0, "Whoever is at the bell can ring it.");
        for (int k = 0; k < 60 * 5; k++) s.Step();
        Check.That(Farthest() < 3.6, $"Then all of them stand round it: the farthest {Farthest():0.0} tiles off, from {before:0.0}. {string.Join(", ", people.Select(m => $"{m.Kind.Name} {(m.Body.X / TS - c.X):0.0} {(m.Body.Y / TS - c.Y):0.0} {m.State} {m.Wandering}"))}");
        Check.That(people.All(m => m.State == MobState.Idle), "And do nobody any harm.");
        s.Fighting.Land(people[0], new Hit(5, 0, 0, s.Player));
        for (int k = 0; k < 40; k++) s.Step();
        Check.That(people.Count(m => m.State != MobState.Idle) >= 2, "Struck, they see that it is a mask.");
    }

    [Test]
    public static void OutOfTheCage()
    {
        GameSession s = Begun(3);
        Camp c = Aged(s, 7);
        Goes(s, c);
        Check.Equal(1, c.Captive, "The first cage in a world has the postman in it.");
        Check.That(s.Camps.Holds(Folk.Viggo) && !s.Camps.Holds(Folk.Rune), "So he is not at the tavern.");
        foreach (Mob mob in s.Mobs.All.Where(m => m.Camp == c.Number).ToList()) mob.Health = 0;
        for (int k = 0; k < 60; k++) s.Step();
        double x = (c.X + c.Setting.Cage!.Value.X + 1.5) * TS, y = (c.Y + c.Setting.Cage!.Value.Y + 1) * TS;
        var said = new List<string>();
        s.Camps.Says += said.Add;
        s.Player.StandAt(x, y + 14);
        for (int k = 0; k < 6; k++) s.Step();
        int told = s.Chart.Told.Count;
        s.Input = new PlayerInput { InteractPressed = true, AimX = x, AimY = y - 10 };
        s.Step();
        Check.That(s.Camps.Out != null && c.Captive == 0, "E opens it, and he is out.");
        for (int k = 0; k < 60 * 30 && s.Camps.Out != null; k++) s.Step();
        Check.That(s.Camps.Out == null, "He goes his way.");
        Check.That(said.Count == 3, $"Not without a word: {string.Join(" | ", said)}");
        Check.Equal(told + 1, s.Chart.Told.Count, "And he has marked a place on the map.");
        Check.That(!s.Camps.Holds(Folk.Viggo), "He may be at the tavern again.");

        // The next cage has a beast in it, which does not wait to be thanked.
        Away(s);
        s.Commands.Run("/time 4d");
        Goes(s, c);
        Check.Equal(2, c.Captive, "The next has a beast in it.");
        List<Mob> people = Of(s, c);
        s.Player.StandAt(x, y + 14);
        for (int k = 0; k < 4; k++) s.Step();
        s.Player.Health = s.Player.MaxHealth;
        s.Input = new PlayerInput { InteractPressed = true, AimX = x, AimY = y - 10 };
        s.Step();
        double before = people.Sum(m => m.Health);
        for (int k = 0; k < 60 * 25 && s.Camps.Out != null; k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            s.Step();
        }
        Check.That(s.Camps.Out == null, "It is gone in the end.");
        Check.That(before - people.Sum(m => Math.Max(0, m.Health)) > 60, $"But not before it has run some of them down: {before:0} to {people.Sum(m => Math.Max(0, m.Health)):0}.");
    }

    [Test]
    public static void ItIsSavedAsItStands()
    {
        SavedOn.Ends("A camp in the middle of an alarm", 3, s =>
        {
            s.Step();
            Camp c = Aged(s, 7);
            Goes(s, c);
            for (int k = 0; k < 90; k++) s.Step();
            Check.That(c.Alarm > 0, "They have noticed.");
        }, (s, k) => s.Player.Health = s.Player.MaxHealth, 400);
        SavedOn.Ends("A camp by its fire, and the postman on his way", 3, s =>
        {
            s.Step();
            Camp c = Aged(s, 7);
            Goes(s, c, 0.5, 0.5);
            foreach (Mob mob in s.Mobs.All.Where(m => m.Camp == c.Number && m.Post > 1).ToList()) mob.Health = 0;
            for (int k = 0; k < 20; k++) s.Step();
            double x = (c.X + c.Setting.Cage!.Value.X + 1.5) * TS, y = (c.Y + c.Setting.Cage!.Value.Y + 1) * TS;
            s.Player.StandAt(x, y + 14);
            for (int k = 0; k < 4; k++) s.Step();
            s.Input = new PlayerInput { InteractPressed = true, AimX = x, AimY = y - 10 };
            for (int k = 0; k < 10; k++) s.Step();
            Check.That(s.Camps.Out != null, "He is out.");
        }, (s, k) => s.Player.Health = s.Player.MaxHealth, 600);
    }

    [Test]
    public static void HowHardACampIs()
    {
        // For the owner, and whoever changes a number: SANDBOX_MEASURE=1 tools/check.sh CampTests.
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        Console.WriteLine("  a camp by its stage, against somebody with a sword of a metal and all its armour: seconds, and hearts it costs of ten (a careful one, a careless one)");
        foreach ((double days, int stage) in new[] { (0.5, 1), (3.0, 2), (7.0, 3) })
            foreach (string metal in new[] { "stone", "copper", "bronze", "iron" })
            {
                var told = new List<string>();
                foreach (double notices in new[] { 0.2, 0.75 })
                {
                    var all = Enumerable.Range(1, 5).Select(seed => Fought(seed, days, metal, notices)).ToList();
                    told.Add($"{all.Average(f => f.Seconds),5:0} s {all.Average(f => f.Hearts),5:0.0} hearts{(all.Sum(f => f.Left) > 0 ? $" ({all.Sum(f => f.Left)} left)" : "")}");
                }
                Console.WriteLine($"  stage {stage}, {metal,-7} {string.Join("   ", told)}");
            }
    }

    static (double Seconds, double Hearts, int Left) Fought(int seed, double days, string metal, double notices)
    {
        GameSession s = Begun(seed);
        return Fought(s, Aged(s, days), metal, notices);
    }

    // Somebody goes for all of a camp, by what can be seen. Whoever is up in a tower is left to whoever has a bow.
    internal static (double Seconds, double Hearts, int Left) Fought(GameSession s, Camp c, string metal, double notices)
    {
        foreach (string piece in new[] { "helmet", "breastplate", "leggings" })
            if (Items.Named($"{metal}-{piece}") is { } worn) s.Player.Bag.Put(Bag.FirstGear + Array.IndexOf(Bag.GearWear, worn.Wear), new ItemStack(worn.Id, 1));
        s.Player.Bag.Put(0, new ItemStack(Items.Named($"{metal}-sword")!.Id, 1));
        Goes(s, c);
        s.Input = new PlayerInput { Slot = 0 };
        s.Step();
        var who = new BeastFighter(notices);
        double lost = 0, half = s.Player.Body.HalfH;
        int tick = 0;
        for (; tick < 60 * 120 && Of(s, c).Any(m => !m.Perched); tick++)
        {
            double had = s.Player.Health;
            (double x, double y, double ax, double ay, bool strikes) = who.Tick(s, GameSession.Tick);
            // With nobody after them they go to whoever is nearest; and round whatever stands in the way.
            if ((x == 0 && y == 0 || tick % 240 > 170) && !strikes && !who.StepsAside && Of(s, c).Where(m => !m.Perched && !m.Inside).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y)) is { } next)
            {
                int tx = (int)Math.Floor(s.Player.Body.X / TS), ty = (int)Math.Floor((s.Player.Body.Y + half) / TS);
                if (s.Wayfinding.Next(tx, ty, (int)Math.Floor(next.Body.X / TS), (int)Math.Floor((next.Body.Y + next.Body.HalfH) / TS), out (int X, int Y) to))
                    (x, y) = ((to.X + 0.5) * TS - s.Player.Body.X, (to.Y + 0.5) * TS - s.Player.Body.Y);
                double n = Math.Max(1, Math.Sqrt(x * x + y * y));
                (x, y, ax, ay) = (x / n, y / n, next.Body.X, next.Body.Y);
            }
            s.Input = new PlayerInput { MoveX = x, MoveY = y, AimX = ax, AimY = ay, UseHeld = strikes };
            s.Step();
            lost += Math.Max(0, had - s.Player.Health);
            s.Player.Health = s.Player.MaxHealth;
        }
        return (tick / 60.0, lost / Player.PerHeart, Of(s, c).Count(m => !m.Perched));
    }
}
