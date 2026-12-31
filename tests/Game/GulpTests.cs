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
    internal static (Hands H, GameSession S, int X, int Y) By(int seed, string holds = "stone-sword")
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

    internal static void Strikes(GameSession s, double harm)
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

    // One that has just torn loose, the player some tiles south of it.
    static (Hands H, GameSession S, int X, int Y) Loose(int seed)
    {
        (Hands h, GameSession s, int x, int y) = By(seed);
        s.Player.MaxHealth = s.Player.Health = 4000;
        Strikes(s, Gulps.Holds * 0.5);
        h.Until(() => s.Gulps.State is { Loose: true }, 8);
        Check.That(s.Gulps.State is { Loose: true, Act: GulpAct.Springs }, "with half of it gone it tears loose");
        return (h, s, x, y);
    }

    static int Tiles_(GameSession s, int x, int y) => Enumerable.Range(0, 15).Count(k => s.World.GetTile(TileLayer.Object, x + k % 5 - 2, y + k / 5 - 1) is Tiles.Gulp or Tiles.GulpSide);

    [Test]
    public static void ItTearsLooseAndComesAfterWhoeverDidIt()
    {
        (Hands h, GameSession s, int x, int y) = Loose(1);
        Check.Equal(0, Tiles_(s, x, y), "nothing of it lies where it lay");
        var did = new List<GulpMoment>();
        s.Gulps.Told += (moment, _, _, _) => did.Add(moment);
        h.For(17);
        Check.That(did.Count(m => m == GulpMoment.Leaps) >= 3 && did.Contains(GulpMoment.Roof), $"it leaps, and leaps up under the roof ({string.Join(", ", did.Distinct())})");
        Check.That(did.Contains(GulpMoment.Swallows), "whoever stands still it comes down over");
        Check.That(did.Contains(GulpMoment.LetsOut) && s.Player.SwallowedBy == 0 || s.Gulps.HasSomebody, "and lets them out after a while");
    }

    [Test]
    public static void InsideItOneTakesWhatHangsThereAndTheChestHurtsIt()
    {
        (Hands h, GameSession s, int _, int _) = Loose(1);
        h.Until(() => s.Gulps.HasSomebody, 16);
        Check.That(s.Gulps.HasSomebody, "it has them inside it");
        GulpState st = s.Gulps.State!;
        double had = st.Self.Health;
        int gone = st.Gone;
        for (int k = 0; k < 12 && st.Gone < Gulps.Supper.Length && s.Gulps.HasSomebody; k++) h.For(0.2).Tap(Microsoft.Xna.Framework.Input.Keys.E);
        Check.That(st.Gone > gone || gone == Gulps.Supper.Length, $"with E they take what hangs there ({gone} gone before, {st.Gone} now)");
        // The next time, or still: at the chest.
        h.Until(() => s.Gulps.HasSomebody && s.Gulps.State!.Gone == Gulps.Supper.Length, 14);
        if (s.Gulps.HasSomebody)
        {
            had = s.Gulps.State!.Self.Health;
            h.For(0.4).Tap(Microsoft.Xna.Framework.Input.Keys.E).For(0.1);
            Check.That(s.Gulps.State!.Self.Health < had - Gulps.Holds * Gulps.TugHurts * 0.9, "pulling at the chest hurts it");
        }
        // A blow from in there tells twice.
        h.Until(() => s.Gulps.HasSomebody, 14);
        if (s.Gulps.HasSomebody)
        {
            had = s.Gulps.State!.Self.Health;
            s.Gulps.State.Self.SafeFor = 0;
            s.Fighting.Land(s.Gulps.State.Self, new Hit(10, 0, 0, s.Player));
            h.Frame();
            Check.That(had - s.Gulps.State.Self.Health is > 18 and < 22, $"a blow of ten takes twenty from it ({had - s.Gulps.State.Self.Health:0.0})");
        }
        Check.That(!s.Player.Body.Overlaps(s.World, s.Player.Body.X, s.Player.Body.Y), "they are where one can stand");
    }

    [Test]
    public static void LooseItGoesHomeWhenNobodyIsAbout()
    {
        (Hands h, GameSession s, int x, int y) = Loose(1);
        h.For(4);
        for (int k = 0; k < 400 && (s.Gulps.HasSomebody || s.Player.IsGoing); k++) h.Frame();
        s.Player.StandAt((x + 0.5) * TS, (y + 21.5) * TS);
        h.For(Gulps.NodsAfter + 6);
        Check.That(s.Gulps.State is { Loose: false, Act: GulpAct.Sleeps }, $"with nobody about it lies down again ({s.Gulps.State?.Act}, loose: {s.Gulps.State?.Loose})");
        int lay = Tiles_(s, s.Gulps.State!.X, s.Gulps.State.Y);
        Check.That(lay >= 9, $"and is tiles, all of them ({lay})");
        Check.Equal(Gulps.Holds, s.Gulps.State.Self.Health, "and is whole");
        // And with the player gone for good.
        (h, s, x, y) = Loose(3);
        h.For(2);
        s.Player.StandAt((x + 0.5) * TS, (y + Rings.Leaves + 12) * TS);
        for (int k = 0; k < 30; k++) s.Step();
        Check.That(s.Gulps.State == null, "nobody is near it any more");
        int all = 0;
        for (int j = -12; j <= 12; j++) for (int i = -12; i <= 12; i++) if (s.World.GetTile(TileLayer.Object, x + i, y + j) is Tiles.Gulp or Tiles.GulpSide) all++;
        Check.Equal(lay, all, "and it lies there again, on as many tiles");
    }

    [Test]
    public static void LooseItBurstsWhereItIs()
    {
        (Hands h, GameSession s, int x, int y) = Loose(1);
        h.For(3.4);
        s.Gulps.State!.Self.Health = 1;
        for (int k = 0; k < 600 && s.Gulps.State is { Self.Alive: true }; k++) { Strikes(s, 50); h.Frame(); }
        h.For(Gulps.BurstsFor + 0.4);
        Check.That(s.Gulps.State == null, "it is gone");
        int chests = 0;
        for (int j = -14; j <= 14; j++) for (int i = -14; i <= 14; i++) if (Tiles.IsHomeChest(s.World.GetTile(TileLayer.Object, x + i, y + j))) chests++;
        Check.That(chests >= 2, "and there stands its chest");
        Check.Equal(0, s.Player.SwallowedBy, "nobody is inside it");
        Check.That(!s.Player.Body.Overlaps(s.World, s.Player.Body.X, s.Player.Body.Y), "they are where one can stand");
    }

    [Test]
    public static void LeftAloneItSleepsAgainAndIsWhole()
    {
        (Hands h, GameSession s, int x, int y) = By(1);
        s.Player.MaxHealth = s.Player.Health = 4000;
        Strikes(s, Gulps.Holds * 0.3);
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
        // In the air, and with somebody in it.
        foreach ((string what, Func<GameSession, bool> when) in ((string, Func<GameSession, bool>)[])[("leaping", s => s.Gulps.State is { Act: GulpAct.Leaps, For: > 0.3 }), ("under the roof", s => s.Gulps.State is { Act: GulpAct.Soars, For: > 0.7, InAir.Count: 0 }), ("with somebody in it", s => s.Gulps.HasSomebody && s.Gulps.State!.For > 0.5)])
            SavedOn.Ends($"the slime that ate a chest, {what}", 1, s =>
            {
                Before(s);
                Strikes(s, Gulps.Holds * 0.5);
                for (int k = 0; k < 2400 && !when(s); k++)
                {
                    // (Whoever stands there is kept on their feet: it stops as soon as nobody does.)
                    s.Player.Health = s.Player.MaxHealth;
                    s.Step();
                }
                Check.That(when(s), $"it is {what}");
            }, (s, tick) => s.Input = s.Input with { MoveX = tick > 60 ? 0.6 : 0 }, 420);
        SavedOn.Ends("the slime that ate a chest, about to burst", 1, s =>
        {
            Before(s);
            // (It wakes first, if it slept, and tears loose; whatever one does to it at once.)
            for (int k = 0; k < 900 && s.Gulps.State!.Act != GulpAct.Bursts; k++)
            {
                if (k % 40 == 0 && s.Gulps.State.Act != GulpAct.Wakes) Strikes(s, Gulps.Holds);
                (s.Player.Health, s.Player.SafeFor) = (s.Player.MaxHealth, 9);
                s.Step();
            }
            Check.Equal(GulpAct.Bursts, s.Gulps.State!.Act, "it swells");
            for (int k = 0; k < 12; k++) s.Step();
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
                        if (who.Uses) h.Tap(Microsoft.Xna.Framework.Input.Keys.E); else h.Frame();
                    }
                    lost += (4000 - s.Player.Health) / 10;
                    took += t;
                    if (4000 - s.Player.Health >= 100) fell++;
                }
                Console.WriteLine($"  {sword,-13} {(late < 0.4 ? "careful " : "careless")} {lost / 3:0.0} hearts, {took / 3:0} s{(fell > 0 ? $", falls {fell} of 3 without armour" : "")}");
            }
    }
}
