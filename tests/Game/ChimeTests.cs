// The singing stones of a geode (Game.Sim's Chimes, decision 0224): the great one hums, somebody rings it back, and it opens; a wrong one jars and costs nothing; nothing of it can be broken before; and it is saved whole.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class ChimeTests
{
    const int TS = World.TS;

    // A great crystal with the five round it, and the player some way off.
    static Play Stones()
    {
        var p = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 44), 28)]));
        p.World.SetTile(TileLayer.Object, 20, 12, Tiles.GreatCrystalFirst + 1);
        (int X, int Y)[] at = [(15, 10), (16, 16), (20, 18), (25, 16), (25, 10)];
        for (int k = 0; k < 5; k++) p.World.SetTile(TileLayer.Object, at[k].X, at[k].Y, (ushort)(Tiles.ChimeFirst + k));
        p.Stand(20.5, 15.2);
        return p;
    }

    static (int X, int Y) Of(Play p, int note)
    {
        for (int y = 0; y < 28; y++) for (int x = 0; x < 44; x++) if (p.World.GetTile(TileLayer.Object, x, y) == Tiles.ChimeFirst + note) return (x, y);
        throw new InvalidOperationException("it is not there");
    }

    // Rings one with E, standing beside it.
    static void Rings(Play p, int note)
    {
        (int x, int y) = Of(p, note);
        p.Stand(x + 0.5, y + 1.6).Ticks(2);
        Check.That(p.Session.Wild.Chosen is { Thing: WildThing.Site } use && (int)Math.Floor(use.X / TS) == x && (int)Math.Floor((use.Y - 2) / TS) == y, $"note {note} can be rung");
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
        p.Ticks(3);
    }

    static void Listens(Play p) => Check.That(p.StepUntil(() => p.Session.Chimes.State is { Act: ChimeAct.Listens }, 9), "It has hummed, and waits to hear it.");

    [Test]
    public static void RungBackThreeTimesItOpens()
    {
        Play p = Stones();
        var hummed = new List<int>();
        bool open = false;
        p.Session.Chimes.Told += (m, _, _, n) => { if (m == ChimeMoment.Hums) hummed.Add(n); if (m == ChimeMoment.Opens) open = true; };
        for (int round = 0; round < Chimes.Rounds; round++)
        {
            hummed.Clear();
            Listens(p);
            Check.Equal(Chimes.First + round, hummed.Count, $"The {round + 1}. time it hums that many notes.");
            Check.That(hummed.Zip(hummed.Skip(1)).All(b => b.First != b.Second), "None twice running.");
            Check.That(hummed.SequenceEqual(p.Session.Chimes.State!.Song.Take(hummed.Count)), "They are its song, from the first.");
            foreach (int note in hummed.ToArray()) Rings(p, note);
        }
        Check.Equal(ChimeAct.Opens, p.Session.Chimes.State!.Act, "It has heard all of it.");
        p.Step(Chimes.OpensFor + 0.3);
        Check.That(open && p.World.GetTile(TileLayer.Object, 20, 12) == Tiles.GreatCrystalOpenFirst + 1, "It has sprung open.");
        p.Step(1);
        Check.That(p.Session.Drops.All.Any(d => d.Item == Items.EchoStone) || p.Player.Bag.CountInSlots(Items.EchoStone) > 0, "What was in its heart is out: the first time an echo stone.");
        p.Step(3);
        Check.That(p.Session.Chimes.State == null, "It has no more to ask.");
    }

    [Test]
    public static void AWrongOneJarsAndItHumsAgain()
    {
        Play p = Stones();
        Listens(p);
        ChimeState st = p.Session.Chimes.State!;
        double had = p.Player.Health;
        Rings(p, st.Song[0]);
        Check.Equal(1, st.Got, "The first is right.");
        Rings(p, Enumerable.Range(0, 5).First(n => n != st.Song[1]));
        Check.Equal(ChimeAct.Jars, st.Act, "The second is not: it jars.");
        Check.Equal(had, p.Player.Health, "It hurts nobody.");
        int song = st.Song[0];
        Listens(p);
        Check.That(st.Got == 0 && st.Round == 0 && st.Song[0] == song, "It hums the same song again, from the first note.");
    }

    [Test]
    public static void NothingOfItBreaksBeforeItIsOpen()
    {
        Play p = Stones();
        p.Give(Items.IronPick).Hold(Items.IronPick);
        Listens(p);
        (int x, int y) = Of(p, 2);
        p.Stand(x + 0.5, y + 1.7).PointAt(x, y).Use().Step(3);
        Check.Equal((ushort)(Tiles.ChimeFirst + 2), p.World.GetTile(TileLayer.Object, x, y), "A pick rings it and no more.");
        p.Use(false).Stand(20.5, 13.8).PointAt(20, 12).Use().Step(3);
        Check.Equal((ushort)(Tiles.GreatCrystalFirst + 1), p.World.GetTile(TileLayer.Object, 20, 12), "Nor does the great one break.");
        // Open, all of it can be taken home.
        p.Use(false);
        p.World.SetTile(TileLayer.Object, 20, 12, Tiles.GreatCrystalOpenFirst + 1);
        p.Step(0.2);
        p.Stand(x + 0.5, y + 1.7).PointAt(x, y).Use().Step(3);
        Check.That(p.World.GetTile(TileLayer.Object, x, y) == Tiles.None && p.Player.Bag.CountInSlots(Items.Named("chime-green")!.Id) + p.Session.Drops.All.Count(d => d.Item == Items.Named("chime-green")!.Id) == 1, "With the great one open, it comes up whole.");
    }

    [Test]
    public static void EveryGeodeHasOneAndTheFiveWhereOneCanRingThem()
    {
        var plan = new Plan(1);
        for (int seed = 1; seed <= 12; seed++)
        {
            Laid laid = SiteLookTests.In(new Plan(seed), "geode");
            string all = string.Concat(laid.Rows);
            Check.Equal(1, all.Count(c => c == 'Q'), $"Seed {seed}: one great crystal.");
            foreach (char note in "12345") Check.Equal(1, all.Count(c => c == note), $"Seed {seed}: one that sings note {note}.");
        }
    }

    [Test]
    public static void ItGoesOnAfterASaveAsItWouldHave()
    {
        SavedOn.Ends("a geode that hums", 4, s =>
        {
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "geode");
            (int gx, int gy) = (0, 0);
            for (int j = 0; j < laid.Height; j++) for (int i = 0; i < laid.Width; i++) if (laid.Rows[j][i] == 'Q') (gx, gy) = (laid.X + i, laid.Y + j);
            s.Player.StandAt((gx + 0.5) * TS, (gy + 2.2) * TS);
            for (int k = 0; k < 900 && s.Chimes.State is not { Act: ChimeAct.Hums, Hummed: 2 }; k++) s.Step();
            Check.That(s.Chimes.State is { Act: ChimeAct.Hums, Hummed: 2 }, "it hums");
        }, (_, _) => { }, 400);
    }
}
