// The two wands (decision 0124): what a use takes, how what they throw goes through the air, whom it finds where it comes down, and that a creature held is held, is let go, and is kept so by a save.

using Engine.Platform;
using Engine.Testing;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class WandTests
{
    const int TS = World.TS;

    static Play Room() => new Play(new TextMap(
    [
        "################################",
        "#,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,#",
        "#,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,#",
        "#,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,#",
        "#,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,#",
        "#,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,#",
        "################################",
    ])).Stand(4.5, 3.5);

    [Test]
    public static void AUseTakesItsGlowAndWithTooLittleNothingIsThrown()
    {
        foreach (ushort wand in new[] { Items.BloomWand, Items.BreachWand })
        {
            Play play = Room().Give(wand).Hold(wand).AimAt(12.5, 3.5);
            ItemKind kind = Items.Of(wand);
            play.Use().Step(GameSession.Tick);
            Check.Near(GlowStore.Most - kind.Glow, play.Player.Glow, 1e-9, $"One use of the {kind.Title} takes {kind.Glow} of Glow.");
            Check.Equal(1, play.Session.Flight.All.Count, "And throws one thing.");
            play.Use(false).Step(3);
            play.Player.Glow = kind.Glow - 0.5;
            play.Sounds.Clear();
            play.Use().Step(GameSession.Tick * 3);
            Check.Equal(0, play.Session.Flight.All.Count, "With too little Glow it throws nothing.");
            Check.Equal(1, play.Sounds.Count(s => s == Cues.WandDry), "And ticks once for the press, not again while it is held.");
        }
    }

    [Test]
    public static void ASeedFallsWhereItIsAimedAndHoldsWhatStandsThere()
    {
        Play play = Room().Give(Items.BloomWand).Hold(Items.BloomWand).AimAt(9.5, 3.5);
        Mob near = play.Spawn(Creatures.MossSlime, 9.9, 3.5), over = play.Spawn(Creatures.Mossback, 7.2, 3.5), far = play.Spawn(Creatures.Mossback, 13.5, 3.5);
        Splash? fell = null;
        play.Session.Flight.CameDown += splash => fell = splash;
        play.Use().Step(GameSession.Tick).Use(false);
        Check.That(play.StepUntil(() => fell != null, 2), "The seed comes down.");
        Check.That(Math.Abs(fell!.Value.X / TS - 9.5) < 0.25 && Math.Abs(fell.Value.Y / TS - 3.5) < 0.1, $"Where it was aimed ({fell.Value.X / TS:0.00}, {fell.Value.Y / TS:0.00}).");
        Check.That(near.Health < near.MaxHealth && near.Held > 0, "What stood there is hurt and held.");
        Check.That(over.Health == over.MaxHealth && far.Health == far.MaxHealth, "What it flew over is not, nor what stands further off.");
        (double x, double y) = (near.Body.X, near.Body.Y);
        play.Step(1.0);
        Check.That(near.Alive && Math.Abs(near.Body.X - x) < 0.5 && Math.Abs(near.Body.Y - y) < 0.5, "It goes nowhere while it is held.");
        Check.That(play.StepUntil(() => near.Held == 0, 1), "It is let go.");
        Check.That(play.StepUntil(() => Math.Abs(near.Body.X - x) > 4, 6), "And comes on again.");

        // Aimed further off than it can go it falls as far as it goes.
        fell = null;
        play.AimAt(28.5, 3.5).Use().Step(GameSession.Tick).Use(false);
        double from = play.Player.Body.X;
        Check.That(play.StepUntil(() => fell != null, 3), "It comes down.");
        Check.Near(Shots.Named("bloom-seed")!.Leap, (fell!.Value.X - from) / TS, 0.3, "Seven tiles off, and no further.");
    }

    [Test]
    public static void TheSmallWhaleLeapsThreeTimesAndEachSplashFindsItsOwn()
    {
        Play play = Room().Give(Items.BreachWand).Hold(Items.BreachWand).AimAt(20.5, 3.5);
        ShotKind kind = Shots.Named("star-calf")!;
        Mob[] stands = [.. Enumerable.Range(1, 3).Select(k => play.Spawn(Creatures.Mossback, 4.5 + kind.Leap * k + 0.4, 3.5))];
        double[] at = [.. stands.Select(m => m.Body.X)];
        var falls = new List<Splash>();
        play.Session.Flight.CameDown += falls.Add;
        play.Use().Step(GameSession.Tick).Use(false);
        Check.That(play.StepUntil(() => falls.Count == 3, 4), "It comes down three times.");
        for (int k = 0; k < 3; k++) Check.Near(4.5 + kind.Leap * (k + 1), falls[k].X / TS, 0.3, $"Leap {k + 1} ends where a leap ends.");
        Check.That(falls[2].Last && !falls[1].Last && play.Session.Flight.All.Count == 0, "The third is its last.");
        for (int k = 0; k < 3; k++) Check.That(stands[k].Health < stands[k].MaxHealth, $"What stood at the end of leap {k + 1} is hurt.");
        play.Step(0.3);
        Check.That(stands[2].Body.X > at[2] + 4, "And thrown away from the splash.");
    }

    [Test]
    public static void AWallBringsItDownBeforeItAndWaterDoesNot()
    {
        Play play = Room().Give(Items.BreachWand).Hold(Items.BreachWand).AimAt(20.5, 3.5);
        for (int y = 1; y <= 5; y++)
        {
            play.World.SetTile(TileLayer.Ground, 6, y, Tiles.StillWater);
            play.World.SetTile(TileLayer.Wall, 9, y, Tiles.StoneWall);
        }
        var falls = new List<Splash>();
        play.Session.Flight.CameDown += falls.Add;
        play.Use().Step(GameSession.Tick).Use(false).Step(3);
        Check.Equal(2, falls.Count, "It crosses the water in its first leap, and its second is its last.");
        Check.That(falls[1].Last && falls[1].X < 9 * TS && falls[1].X > 8.2 * TS, $"It is down just before the wall ({falls[1].X / TS:0.00}).");
    }

    [Test]
    public static void ACreatureHeldIsHeldYetInAWorldOpenedAgain()
    {
        using var temp = new TempFolder("wands");
        var storage = new Storage(temp.Folder);
        ulong hash;
        double held;
        using (OpenedWorld first = SavedGame.Begin(storage, 1, "w"))
        {
            GameSession session = first.Session;
            Mob mob = session.Mobs.Spawn(Creatures.Mossback, session.Player.Body.X + 40, session.Player.Body.Y);
            session.Step();
            session.Flight.Loose(Shots.Named("bloom-seed")!, session.Player, session.Player.Body.X, session.Player.Body.Y, 40, 0);
            for (int i = 0; i < 90 && mob.Held == 0; i++) session.Step();
            held = mob.Held;
            Check.That(held > 0.5, "It is held.");
            for (int i = 0; i < 6; i++) session.Step();
            held = mob.Held;
            Check.That(first.Saving.SaveNow().Done, "The world is saved.");
            hash = session.Hash();
        }
        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.Equal(hash, again.Session.Hash(), "The world opened is the one saved.");
        Check.Near(held, again.Session.Mobs.All.Max(m => m.Held), 1e-9, "With the creature held as long as it was.");
    }

    [Test]
    public static void TheirPicturesSavedAndNoneHasABlackEdge()
    {
        string folder = Repo.PathOf("build", "shots", "wands");
        var rows = new List<PixelCanvas[]>
        {
            new[] { Items.BloomWand, Items.BreachWand }.Select(id => ToolArt.Paint(id)!).ToArray(),
            Enumerable.Range(0, WandArt.Opening + WandArt.Closing).Select(WandArt.Flower).ToArray(),
            Enumerable.Range(0, WandArt.Rings).Select(WandArt.Ring).ToArray(),
        };
        for (int way = 0; way < WandArt.Ways; way++) rows.Add([.. Enumerable.Range(0, WandArt.Moments).Select(m => WandArt.Calf(way, m))]);
        var sheet = new PixelCanvas(rows.Max(r => r.Sum(p => p.Width + 2)), rows.Sum(r => r.Max(p => p.Height) + 2));
        int top = 0;
        foreach (PixelCanvas[] row in rows)
        {
            int left = 0;
            foreach (PixelCanvas picture in row)
            {
                int shown = 0;
                for (int y = 0; y < picture.Height; y++)
                    for (int x = 0; x < picture.Width; x++)
                    {
                        Rgba c = picture.GetPixel(x, y);
                        if (c.A == 0) continue;
                        shown++;
                        Check.That((c.A == 255 || row.Length == WandArt.Rings) && Math.Max(c.R, Math.Max(c.G, c.B)) > 25, "Every pixel is wholly there but in a puddle, which lies on the ground, and none is near black.");
                        sheet.SetPixel(left + x, top + y, c);
                    }
                Check.That(shown > 4, "There is something in each picture.");
                left += picture.Width + 2;
            }
            top += row.Max(p => p.Height) + 2;
        }
        Directory.CreateDirectory(folder);
        Png.Write(Path.Combine(folder, "sheet.png"), sheet);
    }
}
