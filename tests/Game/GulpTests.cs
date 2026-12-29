// The slime that ate a chest (Game.Sim's Gulps, decision 0218): what wakes it, what it spits and where that lies then, when it comes down on somebody, what comes off it, how it bursts, and what is kept of it.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class GulpTests
{
    const int TS = World.TS;

    // The player set down somewhere, in tiles.
    static Hands StandAt(this Hands h, double x, double y)
    {
        h.Session.Player.StandAt(x * TS, y * TS);
        return h.LeftStick(0, 0);
    }

    // Before one, in the world of a seed, with something in hand.
    static (Hands H, GameSession S, int X, int Y) By(int seed, string holds = "stone-sword")
    {
        var h = new Hands(NewGame.Start(seed));
        GameSession s = h.Session;
        s.Spawning.Quiet = true;
        Laid laid = SiteLookTests.In(s.Generation.Plan!, "gulp");
        h.Say($"/go {laid.Go.X} {laid.Go.Y}").For(1.0);
        (int x, int y) = Tile(s, laid);
        ushort item = Items.Named(holds)!.Id;
        s.Player.Bag.Add(item, 1);
        h.Hold(item);
        h.StandAt(x + 0.5, y + 4.6).For(0.5);
        return (h, s, x, y);
    }

    static (int X, int Y) Tile(GameSession s, Laid laid)
    {
        for (int y = laid.Y; y < laid.Y + laid.Height; y++)
            for (int x = laid.X; x < laid.X + laid.Width; x++)
                if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.Gulp) return (x, y);
        throw new InvalidOperationException("There is no slime in its hollow.");
    }

    static void Strikes(GameSession s, double harm)
    {
        s.Gulps.State!.Self.SafeFor = 0;
        s.Fighting.Land(s.Gulps.State.Self, new Hit(harm, 0, 0, s.Player));
    }

    [Test]
    public static void ItSleepsUntilItIsStruck()
    {
        (Hands h, GameSession s, int x, int y) = By(1);
        double had = s.Player.Health;
        h.StandAt(x + 0.5, y + 2.6).For(6);
        Check.Equal(GulpAct.Sleeps, s.Gulps.State!.Act, "nobody wakes it by standing beside it");
        Check.Equal(had, s.Player.Health, "and it does nobody any harm asleep");
        h.PointAtTile(x, y).For(0.1);
        h.Button().Until(() => s.Gulps.State!.Act != GulpAct.Sleeps, 4);
        h.Button(false);
        Check.That(s.Gulps.State!.Act == GulpAct.Wakes, "a sword wakes it");
        Check.That(s.Gulps.State.Self.Health < Gulps.Holds, "and is felt");
    }

    [Test]
    public static void ItSpitsItsSupperAPieceAtATimeAndItLiesThere()
    {
        (Hands h, GameSession s, int x, int y) = By(1);
        s.Player.MaxHealth = s.Player.Health = 4000;
        h.StandAt(x + 0.5, y + 4.6).For(0.2);
        Strikes(s, 1);
        var came = new List<int>();
        var lay = new List<string>();
        s.Gulps.Told += (moment, _, _, n) => { if (moment == GulpMoment.Spits) came.Add(n); if (moment == GulpMoment.Splats) lay.Add(string.Join(",", s.Drops.All.Select(d => Items.Of(d.Item).Name).Distinct().Order())); };
        h.For(24);
        Check.That(came.Count >= 7, $"it goes on spitting ({came.Count} in 24 s)");
        Check.That(came.Take(5).SequenceEqual([0, 1, 2, 3, 4]), $"first all it had for supper, a piece at a time ({string.Join(" ", came)})");
        Check.That(came.Skip(5).All(n => n == 5), "and then itself");
        foreach (string item in (string[])["coin", "old-boot", "bronze-sword"])
            Check.That(s.Player.Bag.CountInSlots(Items.Named(item)!.Id) + s.Drops.All.Count(d => d.Item == Items.Named(item)!.Id) > 0, $"the {item} lies there for whoever wants it");
        Check.Equal((byte)5, (byte)s.World.GetState(TileLayer.Object, x, y), "and its tile says how much of it is out");
        Check.That(s.Player.Health < 4000, "standing still one is hit");
    }

    [Test]
    public static void WhoeverStepsAsideIsNotHit()
    {
        (Hands h, GameSession s, int x, int y) = By(1);
        s.Player.MaxHealth = s.Player.Health = 4000;
        Strikes(s, 1);
        double side = 1;
        for (double t = 0; t < 16; t += 1 / 60.0)
        {
            Spat? comes = s.Gulps.State!.InAir.FirstOrDefault();
            // To the side with more room, chosen once for each.
            if (comes == null) side = s.Player.Body.X > (x + 0.5) * TS ? -1 : 1;
            h.LeftStick(comes is { For: > 0.25 } ? side : 0, 0);
            h.Frame();
        }
        Check.Equal(4000.0, s.Player.Health, "there is time to step aside once one has seen where it comes down");
    }

    [Test]
    public static void WhoeverStaysRightByItIsLandedOn()
    {
        (Hands h, GameSession s, int x, int y) = By(1);
        s.Player.MaxHealth = s.Player.Health = 4000;
        int slams = 0;
        double last = 0;
        s.Gulps.Told += (moment, _, _, _) => { if (moment == GulpMoment.Slams) (slams, last) = (slams + 1, s.Player.Body.Y); };
        h.StandAt(x + 0.5, y + 2.6).For(0.1);
        Strikes(s, 1);
        h.Until(() => slams > 0, 12);
        h.For(0.6);
        Check.That(slams > 0, "it comes down on whoever stays there");
        Check.That(s.Player.Body.Y > last + 12, $"and throws them back ({s.Player.Body.Y - last:0} px)");
        Check.That(s.Player.Health <= 4000 - Gulps.SlamHarm * 0.5, "and hurts them");
        // Off, as it draws itself up.
        h.StandAt(x + 0.5, y + 2.6);
        h.Until(() => s.Gulps.State!.Act == GulpAct.Rears, 12);
        double had = s.Player.Health;
        h.LeftStick(0, 1).For(Gulps.RearsFor + 0.2);
        h.LeftStick(0, 0);
        Check.Equal(had, s.Player.Health, "there is time to walk away from it");
    }

    [Test]
    public static void SmallOnesComeOffItAndInTheEndItBursts()
    {
        foreach (int seed in (int[])[1, 3])
        {
            (Hands h, GameSession s, int x, int y) = By(seed);
            s.Player.MaxHealth = s.Player.Health = 4000;
            int buds = 0;
            bool burst = false;
            s.Gulps.Told += (moment, _, _, _) => { if (moment == GulpMoment.Buds) buds++; if (moment == GulpMoment.Bursts) burst = true; };
            Strikes(s, 1);
            h.For(1.5);
            for (int k = 1; k <= 4; k++)
            {
                Strikes(s, Gulps.Holds * 0.21);
                h.For(0.2);
            }
            Check.Equal(4, buds, "small ones come off it as it grows less");
            Strikes(s, Gulps.Holds);
            h.For(0.4);
            Check.That(!burst, "it swells before it bursts");
            Check.Equal(GulpAct.Bursts, s.Gulps.State!.Act, "for that is what it is about to do");
            h.For(Gulps.BurstsFor);
            Check.That(burst, "and it bursts");
            Check.Equal(4 + Gulps.Litter, buds, "into a great many small ones");
            Check.That(s.Mobs.All.Count(m => m.Kind.Id == Creatures.Slimelet) >= 6, "that are really there");
            Check.That(s.Gulps.State == null, "there is no large one any more");
            string what = Tiles.Of(s.World.GetTile(TileLayer.Object, x, y)).Name;
            Check.That(what.EndsWith("-chest"), $"and there stands the chest ({what})");
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -2; dx <= 2; dx++)
                    Check.That(s.World.GetTile(TileLayer.Object, x + dx, y + dy) is not (Tiles.Gulp or Tiles.GulpSide), "nothing of it is left on the floor");
            Check.That(s.Player.Bag.CountInSlots(Items.Named("old-boot")!.Id) + s.Drops.All.Count(d => d.Item == Items.Named("old-boot")!.Id) > 0, "what it had not spat yet lies about");
            h.For(3);
            Check.That(s.Gulps.State == null, "and it stays gone");
        }
    }

    [Test]
    public static void LeftAloneItSleepsAgainAndIsWhole()
    {
        (Hands h, GameSession s, int x, int y) = By(1);
        s.Player.MaxHealth = s.Player.Health = 4000;
        Strikes(s, Gulps.Holds * 0.5);
        h.For(7);
        h.StandAt(x + 0.5, y + 7.5).For(0.2);
        h.WalkTo(x + 0.5, y + 9.5);
        s.Player.Body.Y += 7 * TS;
        h.For(1.5);
        int spent = s.World.GetState(TileLayer.Object, x, y);
        Check.That(spent > 0, "it has spat something");
        h.For(Gulps.NodsAfter + 3);
        Check.That(s.Gulps.State is { Act: GulpAct.Sleeps }, $"left alone it nods off again ({s.Gulps.State?.Act})");
        Check.Equal(Gulps.Holds, s.Gulps.State!.Self.Health, "and is whole");
        Check.Equal(spent, (int)s.World.GetState(TileLayer.Object, x, y), "what it has spat stays out of it");
    }

    [Test]
    public static void ItGoesOnAfterASaveAsItWouldHave()
    {
        // Saved with something of its supper in the air, and as it swells for the last time.
        SavedOn.Ends("a fight with the slime that ate a chest", 1, s =>
        {
            Before(s);
            Strikes(s, Gulps.Holds * 0.3);
            for (int k = 0; k < 600 && s.Gulps.State!.InAir.Count == 0; k++) s.Step();
            for (int k = 0; k < 20; k++) s.Step();
            Check.That(s.Gulps.State!.InAir.Count > 0, "something is in the air");
        }, (_, _) => { }, 420);
        SavedOn.Ends("the slime that ate a chest, about to burst", 1, s =>
        {
            Before(s);
            Strikes(s, Gulps.Holds);
            for (int k = 0; k < 30; k++) s.Step();
            Check.Equal(GulpAct.Bursts, s.Gulps.State!.Act, "it swells");
        }, (_, _) => { }, 300);

        static void Before(GameSession s)
        {
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "gulp");
            s.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            for (int k = 0; k < 40; k++) s.Step();
            (int x, int y) = Tile(s, laid);
            s.Player.StandAt((x + 0.5) * TS, (y + 4) * TS);
            for (int k = 0; k < 30; k++) s.Step();
        }
    }

    /// <summary>How many hearts it takes from somebody, careful and careless: SANDBOX_MEASURE=1.</summary>
    [Test]
    public static void HowHardItIs()
    {
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        foreach (string sword in (string[])["stone-sword", "copper-sword", "bronze-sword", "iron-sword"])
            foreach (double late in (double[])[0.22, 0.6])
            {
                double lost = 0, took = 0;
                int fell = 0;
                foreach (int seed in (int[])[1, 3, 4])
                {
                    (Hands h, GameSession s, int x, int y) = By(seed, sword);
                    s.Player.MaxHealth = s.Player.Health = 4000;
                    var who = new GulpFighter(late);
                    double t = 0;
                    for (; t < 150 && (s.Gulps.State != null || s.Mobs.All.Any(m => m.Alive && m.Kind.Id == Creatures.Slimelet)); t += 1 / 60.0)
                    {
                        (double mx, double my, double ax, double ay, bool strikes) = who.Tick(s, 1 / 60.0);
                        h.LeftStick(mx, my);
                        h.PointAt(ax / TS, ay / TS);
                        h.Button(strikes);
                        h.Frame();
                    }
                    lost += (4000 - s.Player.Health) / 10;
                    took += t;
                    if (4000 - s.Player.Health >= 100) fell++;
                }
                Console.WriteLine($"  {sword,-13} {(late < 0.4 ? "careful " : "careless")} {lost / 3:0.0} hearts, {took / 3:0} s{(fell > 0 ? $", falls {fell} of 3 without armour" : "")}");
            }
    }
}
