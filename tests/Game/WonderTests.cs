// The Starwell and the keepers' house (decisions 0125 and 0126): every world has them, what is done there is kept, a save in the middle of anything plays on as if there had been none, and a file changed by hand gives something that
// can go on. Both are played through with keys in StarwellFilmTests and KeepersFilmTests.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class WonderTests
{
    const int TS = World.TS;

    // The middle of a place of a kind, found from the world's plan.
    static (int X, int Y) Middle(Plan plan, string name, char letter)
    {
        Laid laid = plan.Landmarks.Everywhere().First(l => l.Kind == plan.Structures.IndexOf(name));
        string[] rows = [.. laid.Rows];
        int y = Array.FindIndex(rows, r => r.Contains(letter)), x = rows[y].IndexOf(letter);
        return (laid.X + x, laid.Y + y);
    }

    static void StandAt(GameSession session, (int X, int Y) at, double seconds = 1)
    {
        session.Spawning.Quiet = true;
        session.Player.StandAt((at.X + 0.5) * TS, (at.Y + 0.5) * TS);
        for (int i = 0; i < seconds * 60; i++) session.Step();
    }

    [Test]
    public static void EveryWorldHasTwoOfEach()
    {
        for (int seed = 1; seed <= 12; seed++)
        {
            var plan = new Plan(seed);
            IReadOnlyList<Laid> all = plan.Landmarks.Everywhere();
            foreach ((string name, int many) in new[] { ("temple", 3), ("starwell", 2), ("keepers", 2), ("beach", 2), ("forest", 2), ("blushgrove", 1) })
                Check.Equal(many, all.Count(l => l.Kind == plan.Structures.IndexOf(name)), $"World {seed} has {many} of '{name}'.");
        }
    }

    [Test]
    public static void TheHousesThingsAreWhereItsRulesLookForThem()
    {
        GameSession session = NewGame.Start(3);
        (int hx, int hy) = Middle(session.Generation.Plan!, "keepers", '*');
        StandAt(session, (hx, hy + 3));
        ushort At((int X, int Y) p) => session.World.GetTile(TileLayer.Object, hx + p.X, hy + p.Y);
        Check.That(session.Keepers.State is { } st && st.HomeX == hx && st.HomeY == hy, "Somebody in the hall is at the house.");
        Check.Equal(Tiles.SunGlass, At(Keepers.Glass), "The mirror.");
        Check.Equal(Tiles.GrateLid, At(Keepers.Lid), "The lid.");
        Check.Equal(Tiles.SluiceStone, At(Keepers.Sluice), "The stone in the sluice.");
        Check.Equal(Tiles.HouseCoffer, At(Keepers.Coffer), "The chest.");
        Check.Equal(Tiles.CourtWay, session.World.GetTile(TileLayer.Ground, hx + Keepers.Way.X, hy + Keepers.Way.Y), "The way to the island, under the water.");
        foreach ((int X, int Y) bowl in Keepers.Bowls) Check.Equal(Tiles.DeadLamp, At(bowl), "A bowl, cold.");
        foreach ((int x, int y, string flower, _) in KeepersPlan.Grows)
        {
            Check.That(Tiles.Named(flower) != null, $"There is such a flower as '{flower}'.");
            Check.That(session.World.GetTile(TileLayer.Ground, hx + x, hy + y) == Tiles.SkyGrass && At((x, y)) == Tiles.None, $"There is a bed for it at ({x}, {y}), and nothing on it.");
        }
        foreach ((string item, _) in Keepers.Chest) Check.That(Items.Named(item) != null, $"There is such a thing as '{item}'.");
    }

    [Test]
    public static void AHouseLeftHalfWayIsAsItWasLeft()
    {
        GameSession session = NewGame.Start(3);
        (int hx, int hy) = Middle(session.Generation.Plan!, "keepers", '*');
        StandAt(session, (hx, hy + 3));
        Keepers keepers = session.Keepers;
        for (int k = 0; k < 5; k++) Check.That(keepers.Work(hx - 14, hy), "The mirror is turned.");
        Check.That(!keepers.Work(hx - 14, hy), "Once set it is turned no further.");
        session.World.SetTile(TileLayer.Object, hx + 14, hy, Tiles.None);
        StandAt(session, (hx, hy + 3), Keepers.SandFor + 1);
        Check.That(keepers.GardenAwake(keepers.State!) && keepers.SunAwake(keepers.State!) && !keepers.CourtAwake(keepers.State!), "Two rooms are awake.");
        // Far away and back.
        StandAt(session, (hx + 200, hy), 0.2);
        Check.That(keepers.State == null, "Nobody is at it.");
        StandAt(session, (hx, hy + 3), 1);
        Check.That(keepers.GardenAwake(keepers.State!) && keepers.SunAwake(keepers.State!) && !keepers.Given(keepers.State!), "The two are awake still, and the flower is shut.");
        session.World.SetTile(TileLayer.Object, hx, hy - 7, Tiles.None);
        StandAt(session, (hx, hy + 3), Keepers.WaterFor + Keepers.GivesAfter + 0.5);
        Check.That(keepers.Given(keepers.State!), "The third woken, it opens.");
        Check.Equal(1, session.Drops.All.Count(d => d.Item == Items.BloomWand) + session.Player.Bag.CountOf(Items.BloomWand), "And gives one wand, once.");
        StandAt(session, (hx, hy + 3), 10);
        Check.Equal(1, session.Drops.All.Count(d => d.Item == Items.BloomWand) + session.Player.Bag.CountOf(Items.BloomWand), "And no other.");
    }

    [Test]
    public static void SavedInTheMiddleTheyPlayOnAsIfThereHadBeenNoSave()
    {
        foreach (string place in new[] { "keepers", "starwell" })
        {
            using var temp = new TempFolder("wonders");
            var storage = new Storage(temp.Folder);
            ulong at, later;
            using (OpenedWorld first = SavedGame.Begin(storage, 3, "w"))
            {
                GameSession session = first.Session;
                if (place == "keepers")
                {
                    (int hx, int hy) = Middle(session.Generation.Plan!, place, '*');
                    StandAt(session, (hx, hy + 3));
                    session.Keepers.Work(hx - 14, hy);
                    session.World.SetTile(TileLayer.Object, hx + 14, hy, Tiles.None);
                    session.World.SetTile(TileLayer.Object, hx, hy - 7, Tiles.None);
                    StandAt(session, (hx, hy + 3), 2.5);
                    Check.That(session.Keepers.State is { Runs: > 1 and < Keepers.SandFor, Sinks: > 1 and < Keepers.WaterFor }, "The sand runs and the water sinks.");
                }
                else
                {
                    (int hx, int hy) = Middle(session.Generation.Plan!, place, '*');
                    StandAt(session, (hx, hy + 1), 7);
                    Check.That(session.Starwell.State is { Act: WellAct.Follows }, "The whale is there.");
                }
                Check.That(first.Saving.SaveNow().Done, "It is saved.");
                at = session.Hash();
                for (int i = 0; i < 400; i++) session.Step();
                later = session.Hash();
            }
            using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 5);
            Check.Equal(at, again.Session.Hash(), $"Opened again, the world at '{place}' is the one saved.");
            again.Session.Spawning.Quiet = true;
            for (int i = 0; i < 400; i++) again.Session.Step();
            Check.Equal(later, again.Session.Hash(), "And plays on as if there had been no save.");
        }
    }

    [Test]
    public static void NobodyLosesTheGiftByWalkingOff()
    {
        GameSession session = NewGame.Start(3);
        (int hx, int hy) = Middle(session.Generation.Plan!, "starwell", '*');
        StandAt(session, (hx, hy + 1), 7);
        for (int y = hy - 20; y <= hy + 20; y++)
            for (int x = hx - 20; x <= hx + 20; x++)
                if (session.World.GetTile(TileLayer.Ground, x, y) == Tiles.SleepingStar) session.World.SetTile(TileLayer.Ground, x, y, Tiles.WokenStar, session.World.GetState(TileLayer.Ground, x, y));
        StandAt(session, (hx, hy + 1), 4);
        Check.That(session.Starwell.State is { Act: WellAct.Meets }, "With all five awake they meet.");
        StandAt(session, (hx, hy + (int)Starwell.Leaves + 1), 0.2);
        Check.That(session.Starwell.State == null, "Whoever walks off is not there.");
        Check.Equal(Tiles.StarHeartGiven, session.World.GetTile(TileLayer.Ground, hx, hy), "But it was given all the same.");
        Check.Equal(1, session.Drops.All.Count(d => d.Item == Items.BreachWand), "And lies there: the Breach wand.");
        Check.That(!session.Building.CanPlace(Tiles.Of(Tiles.Torch), hx + 3, hy), "Nothing is built on its water.");
    }

    [Test]
    public static void DeepWaterIsDeepWater()
    {
        // Touched in its middle, it is level again in time, holds as much water as before, and its long waves have run ahead of its short ones.
        var sheet = new DeepWater(400, 400, (_, _) => true);
        sheet.Press(200, 200, 1, 5);
        double Sum() => sheet.Heights.Sum(h => (double)h);
        double begun = Sum();
        for (int i = 0; i < 60; i++) sheet.Run();
        int mid = (100 + DeepWater.Round) * sheet.CellsWide + 100 + DeepWater.Round;
        // From the middle out: how long each wave is, by where the height crosses 0.
        var crossings = new List<int>();
        for (int k = 4; k < 90; k++) if (sheet.Heights[mid + k] < 0 != sheet.Heights[mid + k + 1] < 0 && Math.Abs(sheet.Heights[mid + k + 1]) > 1e-4) crossings.Add(k);
        Check.That(crossings.Count >= 6, $"One touch has become a train of waves ({crossings.Count} crossings).");
        int[] wide = [.. crossings.Zip(crossings.Skip(1), (a, b) => b - a)];
        Check.That(wide[^2..].Average() > wide[..2].Average(), $"The ones ahead are longer than those behind ({string.Join(" ", wide)}).");
        Check.That(Math.Abs(Sum() - begun) < 1.5, $"No water has come or gone ({begun:0.00}, then {Sum():0.00}).");
        for (int i = 0; i < 900; i++) sheet.Run();
        Check.That(sheet.Heights.Max(MathF.Abs) < 0.01f, "And it comes to rest.");
    }
}
