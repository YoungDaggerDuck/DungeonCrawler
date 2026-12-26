// Birger's line from its first errand to its last (decision 0159), as it is talked over at the tavern: each of the twenty is asked for, told, said yes to, done, handed over to whoever takes it, and pays what it says; and the last of them is out at the dark pond, at night. ErrandTests.cs has what holds for every line.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class BirgerTests
{
    const int TS = World.TS;

    // What an errand asks for is done: as it would be out in the world, but at once.
    static void Do(Hands h, ErrandState line, Errand now)
    {
        GameSession s = h.Session;
        switch (now.Kind)
        {
            case ErrandKind.Bring:
                h.Player.Bag.Add(Items.Named(now.What)!.Id, now.Count - h.Player.Bag.CountInSlots(Items.Named(now.What)!.Id));
                break;
            case ErrandKind.Visit:
                Check.That(line.Places[0].At.Wide > 0, $"{now.Name} leads somewhere.");
                s.Errands.Resume(line.Line.Name, line.Step, true, 1, line.Places, true);
                break;
            case ErrandKind.Deed when now.What == Errands.Kinds:
                foreach (FishKind fish in Fishes.All)
                    if (s.Angling.Kinds < now.Count) s.Angling.Resume(fish, Math.Max(1, s.Angling.Caught(fish).Count), 20);
                break;
            case ErrandKind.Deed when now.What == Errands.Longest:
                s.Errands.Caught(Fishes.Named("dusk-eel")!, 31);
                Check.That(!s.Errands.Ready(line) && s.Errands.Has(line) == 31, "Thirty-one centimetres are not enough.");
                s.Errands.Caught(Fishes.Named("mudwink")!, 12);
                Check.Equal(31, s.Errands.Has(line), "It is the longest that counts.");
                s.Errands.Caught(Fishes.Named("dusk-eel")!, 58);
                break;
            case ErrandKind.Deed when now.What == Errands.AtNight:
                TavernViewTests.Turn(s, 21);
                h.For(0.5);
                for (int k = 0; k < 6; k++) s.Errands.Caught(Fishes.Named("gloomgill")!, 20);
                Check.Equal(6, s.Errands.Has(line), "Six in one night.");
                TavernViewTests.Turn(s, 8);
                h.For(0.5);
                Check.Equal(0, s.Errands.Has(line), "With the sun one begins again.");
                TavernViewTests.Turn(s, 21);
                h.For(0.5);
                for (int k = 0; k < now.Count; k++) s.Errands.Caught(Fishes.Named("gloomgill")!, 20);
                break;
            case ErrandKind.Deed when now.What.StartsWith("fish:", StringComparison.Ordinal):
                s.Errands.Caught(Fishes.Named("mudwink")!, 12);
                Check.That(!s.Errands.Ready(line), "Another fish is not the one.");
                s.Errands.Caught(Fishes.Named(now.What[5..])!, 50);
                break;
            default:
                s.Errands.Did(now.What, now.Count);
                break;
        }
    }

    [Test]
    public static void AllTwentyOneAfterAnother()
    {
        var play = new LinePlay("birger");
        Check.Equal(20, play.Line.Line.Errands.Length, "There are twenty.");
        while (play.Line.Now is { } now && now.Name != Errands.GotAway)
        {
            play.Asked();
            Do(play.Hands, play.Line, now);
            play.Told();
        }
        Check.Equal(19, play.Line.Step, "Nineteen are done.");
        Check.That(play.Given.Count >= 16, $"And what there is for them is hardly ever the same: {play.Given.Count} things.");
        Check.That(Enum.GetValues<Tackle>().All(t => t == Tackle.None || play.Hands.Session.Angling.Has(t)), "All that can be tied to a line is on it.");
    }

    /// <summary>His last errand is under way, and the player stands at the dark pond of an evening, where he sits.</summary>
    public static ErrandState AtThePond(Hands h, double hour = 22)
    {
        GameSession s = h.Session;
        // (The hour is the tavern's to turn.)
        TavernViewTests.Come(h);
        ErrandState line = s.Errands["birger"];
        line.Step = line.Line.Errands.Length - 1;
        s.Angling.Gain(Tackle.WhiskerLine | Tackle.SharpHook | Tackle.LandingNet | Tackle.LeadSinker);
        h.Say("/go pond").For(1);
        Check.That(s.Errands.Take(line), "He asks for it, and is told yes.");
        (int X, int Y, int Wide, int High) at = line.Places[0].At;
        Check.That(at.Wide > 0, "It leads to a pond.");
        h.Player.StandAt((at.X + at.Wide / 2.0) * TS, (at.Y + at.High / 2.0) * TS);
        TavernViewTests.Turn(s, hour);
        h.For(1);
        return line;
    }

    /// <summary>On which side of him, along the bank, there is room to stand: 1 or -1.</summary>
    public static int Free(Hands h, double x, double y, int wx, int wy)
    {
        (int tx, int ty) = ((int)Math.Floor(x / TS) + Math.Abs(wy), (int)Math.Floor(y / TS) + Math.Abs(wx));
        return !Body.Blocked(h.World, tx, ty) && h.World.GetTile(TileLayer.Object, tx, ty) == Tiles.None ? 1 : -1;
    }

    [Test]
    public static void SheComesToTheBankOnceMore()
    {
        var h = new Hands(NewGame.Start(1));
        ErrandState line = AtThePond(h, 14);
        GameSession s = h.Session;
        Check.That(s.Errands.Waiting == null && !s.Errands.IsOut(Folk.Birger), "By day he is not there.");
        TavernViewTests.Turn(s, 22);
        Check.That(h.Until(() => s.Errands.Waiting != null, 3) && s.Errands.IsOut(Folk.Birger), "Of an evening he sits at the water.");
        (Folk who, double x, double y, SpotWay way) = s.Errands.Waiting!.Value;
        Check.Equal(Folk.Birger, who, "It is Birger.");
        var said = new List<string>();
        s.Errands.Says += (_, words) => said.Add(words);

        // Beside him, and a word with him.
        (int dx, int dy) = way is SpotWay.North or SpotWay.South ? (1, 0) : (0, 1);
        h.Player.StandAt(x + 20 * dx, y - 4 + 20 * dy);
        h.For(0.2);
        Check.Equal(WildThing.Folk, s.Wild.Chosen.Thing, "One can speak with him.");
        h.Tap(Keys.E).For(0.2);
        Check.That(said.Count == 1 && line.Now!.Waited.Contains(said[0]), "He says something.");

        // A line thrown out there has her on it, and no other.
        (double wx, double wy) = AnglingFilmTests.AtTheBank(h, FishWater.Still, way switch { SpotWay.East => 1, SpotWay.West => -1, _ => 0 }, way switch { SpotWay.North => -1, SpotWay.South => 1, _ => 0 }, 12);
        h.Player.Bag.Add(Items.GoodRod, 1);
        h.Hold(Items.GoodRod).For(0.1);
        bool hers = false;
        AnglingFilmTests.Fish(h, (wx, wy), notices: 0.2, leans: true, each: q => hers |= q.Session.Angling.State is { Fish.Name: "black-moon" });
        for (int k = 0; k < 6 && !line.Over; k++) AnglingFilmTests.Fish(h, (wx, wy), notices: 0.2, leans: true);
        Check.That(hers, "It is she.");
        Check.That(line.Over, "She was at the bank, and is let go.");
        Check.That(said.Exists(static w => w.StartsWith("…Hello", StringComparison.Ordinal)), "He greeted her.");
        Check.Equal(0, h.Player.Bag.CountInSlots(Items.Named("black-moon")!.Id), "Nobody has her in a bag.");
        Check.That(h.Until(() => h.Player.Bag.CountInSlots(Items.BirgersRod) == 1, 12), "His own rod is the player's.");
        h.For(1);
        Check.That(s.Errands.Waiting is { Who: Folk.Birger } && s.Errands.IsOut(Folk.Birger), "He sits on for a while.");
        TavernViewTests.Turn(s, 9);
        h.For(1);
        Check.That(s.Errands.Waiting == null && !s.Errands.IsOut(Folk.Birger), "In the morning he is gone.");
        TavernViewTests.Turn(s, 22);
        h.For(1);
        Check.That(s.Errands.Waiting == null, "And the next evening he is where he always is.");
    }

    [GpuTest]
    public static void HeSitsAtThePondAndSheIsAtTheBank(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        AtThePond(h);
        GameSession s = h.Session;
        Check.That(h.Until(() => s.Errands.Waiting != null, 3), "He sits there.");
        (_, double x, double y, SpotWay way) = s.Errands.Waiting!.Value;
        (int wx, int wy) = way switch { SpotWay.East => (1, 0), SpotWay.West => (-1, 0), SpotWay.North => (0, -1), _ => (0, 1) };
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "errands", "pond"));
        int side = Free(h, x, y, wx, wy);
        h.Player.StandAt(x + 26 * side * Math.Abs(wy), y - 4 + 26 * side * Math.Abs(wx));
        h.Player.Bag.Add(Items.GoodRod, 1);
        h.Hold(Items.GoodRod).PointAtScreen(1180, 90).For(9);
        window.Save("01-he-sits-there");
        h.Tap(Keys.E).For(1.1);
        window.Save("02-a-word");
        // She is on the line, and at the bank.
        s.Angling.Resume(new AnglingState { Act = AngleAct.Lands, ToX = h.Player.Body.X + 60 * wx, ToY = h.Player.Body.Y + 60 * wy, BankX = h.Player.Body.X + 14 * wx, BankY = h.Player.Body.Y + 14 * wy, X = h.Player.Body.X + 20 * wx, Y = h.Player.Body.Y + 20 * wy, Water = FishWater.Still, Rod = Items.GoodRod, Fish = Fishes.Named("black-moon"), Long = 90 });
        foreach ((double at, string shot) in ((double, string)[])[(0.9, "03-she-comes"), (2.4, "04-hello"), (3.2, "05-beautiful"), (2.6, "06-put-her-back"), (0.9, "07-and-she-is-gone")])
        {
            h.For(at);
            window.Save(shot);
        }
        h.For(3);
        window.Save("08-his-rod");
    }
}
