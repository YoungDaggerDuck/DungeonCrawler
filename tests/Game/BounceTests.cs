// Bounce caps (decision 0222; Game.Sim's Sites.Bounce.cs, Player.Toss.cs): whoever steps on one is thrown the way they go, onto the next if there is one that way, over water as far as the other side, or on top of a great glowcap; whoever stands on one goes up and down; nothing is under their feet that they could not stand on when they are down again; and it is saved whole.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BounceTests
{
    const int TS = World.TS;

    static Play Field(params string[] rows) => new(new TextMap(rows.Length > 0 ? rows : [.. Enumerable.Repeat(new string('.', 44), 24)]));

    static void Cap(Play p, int x, int y) => p.World.SetTile(TileLayer.Object, x, y, Tiles.BounceCap);

    // Walks one way until they are in the air, and then stands still or goes on until they are down.
    static double Runs(Play p, double wayX, double wayY, bool on = false)
    {
        GameSession s = p.Session;
        p.Walk(wayX, wayY);
        Check.That(p.StepUntil(() => s.Player.IsGoing, 3), "Walking onto it they are thrown.");
        double high = 0;
        if (!on) p.Walk(0, 0);
        Check.That(p.StepUntil(() => { high = Math.Max(high, s.Player.High); return !s.Player.IsGoing; }, 2), "They come down again.");
        return high;
    }

    [Test]
    public static void ACapThrowsWhoeverWalksOntoItTheWayTheyWent()
    {
        Play p = Field();
        Cap(p, 15, 10);
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        double high = Runs(p, 1, 0), far = p.Player.Body.X / TS - 15;
        Check.That(high is > 25 and < 40, $"They go up in the air ({high:0} pixels).");
        Check.That(far is > 3 and < 4.5 && Math.Abs(p.Player.Body.Y / TS - 10.5) < 0.3, $"They land some three tiles further that way ({far:0.0}, {p.Player.Body.Y / TS:0.0}).");
        Check.That(!p.Player.Airborne && p.Player.High == 0, "Down again they are on their feet.");
    }

    [Test]
    public static void WhoeverStandsOnOneGoesUpAndDown()
    {
        Play p = Field();
        Cap(p, 15, 10);
        p.Player.StandAt(15.5 * TS, 10.5 * TS);
        int hops = 0;
        p.Session.Sites.Told += (m, _, _, _) => hops += m == SiteMoment.Bounces ? 1 : 0;
        p.Step(3);
        Check.That(hops is >= 5 and <= 8, $"In three seconds it throws them {hops} times.");
        Check.That(Math.Abs(p.Player.Body.X / TS - 15.5) < 0.1 && Math.Abs(p.Player.Body.Y / TS - 10.5) < 0.1, "They come down where they went up.");
    }

    [Test]
    public static void OneThrowsOneOntoTheNextAndEachIsANoteHigher()
    {
        Play p = Field();
        // A row that bends a little: five of them, some four tiles apart.
        (int X, int Y)[] caps = [(10, 10), (14, 11), (18, 10), (22, 9), (26, 10)];
        foreach ((int x, int y) in caps) Cap(p, x, y);
        p.Player.StandAt(7.5 * TS, 10.5 * TS);
        var notes = new List<double>();
        p.Session.Sites.Told += (m, _, _, n) => { if (m == SiteMoment.Bounces) notes.Add(n); };
        p.Walk(1, 0);
        p.StepUntil(() => p.Player.Body.X > 28.5 * TS && !p.Player.IsGoing, 7);
        Check.That(notes.SequenceEqual([0.0, 1, 2, 3, 4]), $"All five throw them, one after another, each a note higher ({string.Join(", ", notes)}).");
        p.Walk(0, 0).Step(1);
        Check.Equal(0, p.Session.Sites.Bounces, "A moment on the ground, and it begins again at the first.");
    }

    [Test]
    public static void ACapCarriesOneOverWater()
    {
        Play p = Field([.. Enumerable.Range(0, 20).Select(_ => "...............~~~~~~~..............")]);
        Cap(p, 14, 10);
        p.Player.StandAt(11.5 * TS, 10.5 * TS);
        p.Walk(1, 0).Step(3);
        double x = p.Player.Body.X / TS;
        Check.That(x is > 14 and < 15, $"Seven tiles of water are too many: it throws them up and down where they are ({x:0.0}).");
        p = Field([.. Enumerable.Range(0, 20).Select(_ => "...............~~~~~................")]);
        Cap(p, 14, 10);
        p.Player.StandAt(11.5 * TS, 10.5 * TS);
        Runs(p, 1, 0);
        x = p.Player.Body.X / TS;
        Check.That(x is > 20 and < 22, $"Five tiles of water they are thrown over ({x:0.0}).");
        Check.That(!p.Player.Body.Overlaps(p.World, p.Player.Body.X, p.Player.Body.Y), "They stand on the other side.");
    }

    [Test]
    public static void NoWallIsFlownThrough()
    {
        Play p = Field([.. Enumerable.Range(0, 20).Select(_ => "................#.....................")]);
        Cap(p, 14, 10);
        p.Player.StandAt(11.5 * TS, 10.5 * TS);
        p.Walk(1, 0);
        Check.That(p.StepUntil(() => p.Player.IsGoing, 3), "It throws them all the same.");
        p.StepUntil(() => !p.Player.IsGoing, 2);
        Check.That(p.Player.Body.X < 16 * TS && !p.Player.Body.Overlaps(p.World, p.Player.Body.X, p.Player.Body.Y), $"They are on this side of the wall ({p.Player.Body.X / TS:0.0}).");
    }

    [Test]
    public static void OnTopOfAGreatGlowcapLiesANestAndAllItsDust()
    {
        Play p = Field();
        p.World.SetTile(TileLayer.Object, 20, 10, Tiles.GreatGlowcap);
        Cap(p, 16, 10);
        p.Player.StandAt(13.5 * TS, 10.5 * TS);
        p.Player.Glow = 40;
        p.Walk(1, 0);
        Check.That(p.StepUntil(() => p.Player.IsGoing, 3), "It throws them.");
        p.Walk(1, 0);
        Check.That(p.StepUntil(() => p.Player.Going.Kind == GoingKind.Perched, 2), "They come down on top of it.");
        Check.That(p.Player.High > 60, "They stand up there.");
        Check.Equal(Tiles.GreatGlowcapDark, p.World.GetTile(TileLayer.Object, 20, 10), "All its dust has come down.");
        Check.That(p.Player.Glow > GlowStore.Most - 1 && p.Player.Ate(MealKind.Sight), "It is theirs.");
        Check.That(p.World.GetState(TileLayer.Object, 20, 10) == 1 && p.Session.Drops.All.Any(d => d.Item == Items.SpeckledEgg), "So is what lay in the nest: the first time a speckled egg.");
        p.Walk(0, 0).Step(1);
        Check.That(p.Player.Going.Kind == GoingKind.Perched, "Standing still they stay up there.");
        double hurt = p.Player.Health;
        p.Walk(1, 0.2);
        p.StepUntil(() => !p.Player.IsGoing, 3);
        double x = p.Player.Body.X / TS - 20.5, y = p.Player.Body.Y / TS - 10.5;
        Check.That(!p.Player.IsGoing && x * x + y * y is > 1 and < 9 && x > 0 && p.Player.High == 0, $"Walking off they are down on the ground beside it ({x:0.0}, {y:0.0}).");
        Check.Equal(hurt, p.Player.Health, "It does not hurt.");
        // A day later it has dust again, and something lies in the nest.
        Check.That(p.StepUntil(() => p.World.GetTile(TileLayer.Object, 20, 10) == Tiles.GreatGlowcap, 1500) && p.World.GetState(TileLayer.Object, 20, 10) == 0, "With new dust there is something in the nest again.");
    }

    [Test]
    public static void TheSixthNoteWakesTheGreatOne()
    {
        Play p = Field();
        p.World.SetTile(TileLayer.Object, 18, 4, Tiles.GreatGlowcap);
        Cap(p, 15, 12);
        p.Player.StandAt(15.5 * TS, 12.5 * TS);
        bool woke = p.StepUntil(() => p.World.GetTile(TileLayer.Object, 18, 4) == Tiles.GreatGlowcapDark, 6);
        Check.That(woke && p.Session.Sites.Bounces >= Sites.BounceNotes, "Six notes without a foot on the ground, and the great one near lets go of its dust.");
    }

    [Test]
    public static void InTheAirItIsSavedAndEndsTheSame()
    {
        Tests.Support.SavedOn.Ends("Thrown by a cap", 5, s =>
        {
            for (int x = -6; x <= 12; x++) for (int y = -4; y <= 4; y++) { s.World.SetTile(TileLayer.Wall, x, y, 0); s.World.SetTile(TileLayer.Object, x, y, 0); s.World.SetTile(TileLayer.Ground, x, y, Tiles.StoneGround); }
            s.World.SetTile(TileLayer.Object, 0, 0, Tiles.BounceCap);
            s.World.SetTile(TileLayer.Object, 4, 0, Tiles.GreatGlowcap);
            s.Player.StandAt(-1.5 * TS, 0.5 * TS);
            for (int k = 0; k < 120 && !(s.Player.IsGoing && s.Player.Going.Since > 0.2); k++) { s.Input = s.Input with { MoveX = 1 }; s.Step(); }
            Check.That(s.Player.Going.Kind == GoingKind.TossedUp, "They are on their way up onto it.");
        }, (s, tick) => s.Input = new PlayerInput { MoveX = tick > 120 ? 1 : 0 }, 260);
    }
}
