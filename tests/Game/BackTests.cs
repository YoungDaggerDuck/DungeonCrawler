// What the backs do (decision 0170): one of stone lies there until somebody is beside it and gets up before it does anything; one that is too heavy goes on with its bite though it is struck; one with a horn runs straight at whoever it sees, is missed by whoever steps aside, hits once and stops, crashes into a wall,
// and has to get its breath back; where a scorchback has run it burns; and a run saved in the middle goes on as it would have. And their pictures: every one of them, in all it does, from four sides.

using Engine;
using Engine.Graphics;
using Engine.Platform;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BackTests
{
    const int TS = World.TS;

    static readonly TextMap Room = new(
        "########################",
        "#......................#",
        "#......................#",
        "#......................#",
        "#......................#",
        "#@.....................#",
        "#......................#",
        "#......................#",
        "#......................#",
        "#......................#",
        "########################");

    internal static Play InRoom() => new Play(Room).Give(Items.StoneSword);

    static readonly ushort[] Kinds = [.. Creatures.All.Where(c => BackArt.Draws(c.Id)).Select(c => c.Id)];

    [Test]
    public static void OneOfStoneLiesThereUntilSomebodyIsBesideIt()
    {
        foreach (ushort kind in new[] { Creatures.Stoneback, Creatures.Slagback })
        {
            Play play = InRoom().Stand(2.5, 5.5);
            Mob mob = play.Spawn(kind, 9.5, 5.5);
            string it = $"The {mob.Kind.Name}";
            play.Ticks(180);
            Check.That(mob.State == MobState.Idle && mob.Body.X == 9.5 * TS && mob.Body.Y == 5.5 * TS, $"{it} lies where it is while somebody is seven tiles off, though it could see them.");
            Check.That(!play.Sounds.Contains(mob.Kind.Wakes), $"{it} makes no sound.");
            play.Stand(7.4, 5.5).Ticks(1);
            Check.Equal(MobState.Chase, mob.State, $"{it} wakes with somebody two tiles off.");
            Check.That(play.Sounds.Contains(mob.Kind.Wakes), $"{it} is heard getting up.");
            Check.That(mob.Held > 0 && mob.Heading == Heading.West, $"{it} is held while it gets up, and looks at them.");
            int up = 0;
            double x = mob.Body.X;
            while (mob.Held > 0 && up++ < 200) { play.Ticks(1); if (mob.Held > 0) Check.Equal(x, mob.Body.X, $"{it} goes nowhere until it stands."); }
            Check.That(Math.Abs(up * GameSession.Tick - mob.Kind.Rises) < 0.05, $"{it} is up after {mob.Kind.Rises} s ({up} ticks).");
            Check.That(play.StepUntil(() => mob.State == MobState.Attack, 3), $"{it} comes, and rears up to bite.");
            // Left alone it lies down where it is. (In the open it would have come after them for a while: behind rock nobody sees them.)
            play.Stand(21.5, 1.5);
            for (int y = 1; y <= 3; y++) play.World.SetTile(TileLayer.Wall, 19, y, Tiles.StoneWall);
            for (int across = 19; across <= 22; across++) play.World.SetTile(TileLayer.Wall, across, 3, Tiles.StoneWall);
            Check.That(play.StepUntil(() => mob.State == MobState.Idle, 14), $"{it} gives up on somebody who has gone, and is a stone again.");
        }
    }

    [Test]
    public static void AHeavyOneGoesOnWithItsBiteWhateverStrikesIt()
    {
        foreach ((ushort kind, bool steady) in new[] { (Creatures.Mossback, false), (Creatures.Stoneback, true), (Creatures.Hornback, true) })
        {
            Play play = InRoom().Stand(5.5, 5.5);
            Mob mob = play.Spawn(kind, 6.7, 5.5);
            Check.That(play.StepUntil(() => mob.WindingUp, 4), $"The {mob.Kind.Name} winds up.");
            double had = play.Player.Health;
            // With something that puts others off (decision 0171).
            Check.That(play.Session.Fighting.Land(mob, new Hit(8, 0, 0, play.Player, Breaks: true)), "It is struck.");
            Check.Equal(steady ? MobState.Attack : MobState.Stagger, mob.State, $"The {mob.Kind.Name} {(steady ? "goes on" : "is put off its bite")}.");
            Check.That(mob.Health < mob.MaxHealth, "And hurt it is.");
            BlowKind blow = mob.Blow!;
            Check.Equal(steady, play.StepUntil(() => play.Player.Health < had, blow.Windup + 0.15 + blow.Runs), $"So its blow {(steady ? "lands" : "does not land")}.");
            // Not in the middle of a blow, any of them is.
            Play other = InRoom().Stand(2.5, 5.5);
            Mob far = other.Spawn(kind, 9.4, 5.5);
            other.Ticks(2);
            other.Session.Fighting.Land(far, new Hit(8, 0, 0, other.Player));
            Check.Equal(MobState.Stagger, far.State, $"The {far.Kind.Name} staggers when it is struck and not at its blow.");
        }
    }

    // One with a horn four tiles off, about to run; and how far it had come when it did.
    static (Play Play, Mob Mob) Running(ushort kind, double x = 7.5, double y = 5.5)
    {
        Play play = InRoom().Stand(3.5, 5.5);
        Mob mob = play.Spawn(kind, x, y);
        Check.That(play.StepUntil(() => mob.WindingUp, 4), $"The {mob.Kind.Name} lowers its horn.");
        return (play, mob);
    }

    [Test]
    public static void ARunIsMissedByWhoeverStepsAside()
    {
        foreach (ushort kind in new[] { Creatures.Hornback, Creatures.Scorchback })
        {
            (Play play, Mob mob) = Running(kind);
            BlowKind blow = mob.Blow!;
            string it = $"The {mob.Kind.Name}";
            play.Ticks(1);
            Check.That(play.Sounds.Contains(blow.Warns), $"{it} snorts.");
            (double fx, double fy) = (mob.Body.X, mob.Body.Y);
            // It turns after them until just before it goes.
            play.Stand(4.5, 8.5).Ticks(20);
            double tx = 4.5 * TS - mob.Body.X, ty = 8.5 * TS - mob.Body.Y, tf = Math.Sqrt(tx * tx + ty * ty);
            Check.That((mob.Strikes.X * tx + mob.Strikes.Y * ty) / tf > 0.99, $"{it} aims at where they have gone.");
            Check.That(play.StepUntil(() => Charge.Running(mob), 1), $"{it} runs.");
            Check.That(play.Sounds.Contains(blow.Sound), $"{it} is heard running.");
            (double ux, double uy) = mob.Strikes;
            play.Stand(9.5, 5.5);
            double had = play.Player.Health, fastest = 0;
            int ran = 0;
            while (Charge.Running(mob) && ran++ < 100)
            {
                play.Ticks(1);
                fastest = Math.Max(fastest, Math.Sqrt(mob.Body.VX * mob.Body.VX + mob.Body.VY * mob.Body.VY));
                double off = Math.Abs((mob.Body.X - fx) * uy - (mob.Body.Y - fy) * ux);
                Check.That(off < 2 || mob.Body.Y > 9 * TS, $"{it} runs straight ({off:0.0} pixels off its way).");
            }
            Check.That(fastest > 2 * Player.Speed, $"{it} runs more than twice as fast as anybody walks ({fastest:0}).");
            Check.Equal(had, play.Player.Health, $"{it} has missed whoever is not where they were.");
            Check.That(mob.State == MobState.Attack, $"{it} stands and gets its breath back.");
            int winded = 0;
            (double sx, double sy) = (mob.Body.X, mob.Body.Y);
            while (mob.State == MobState.Attack && winded++ < 200) play.Ticks(1);
            // (One that has missed and means to wheel round and run again, had it somebody near enough, does not wait for all of it.)
            Check.That(Math.Abs(winded * GameSession.Tick - blow.Lasts) < 0.05 || Math.Abs(winded * GameSession.Tick - 0.4 * blow.Lasts) < 0.05, $"{it} takes {blow.Lasts} s for that ({winded} ticks).");
            Check.That(Math.Abs(mob.Body.X - sx) + Math.Abs(mob.Body.Y - sy) < 6, $"{it} does not move while it does.");
            Check.That(mob.Rest >= mob.Kind.RestsFrom, $"{it} rests before the next.");
        }
    }

    [Test]
    public static void ARunHitsOnceAndStops()
    {
        (Play play, Mob mob) = Running(Creatures.Hornback);
        BlowKind blow = mob.Blow!;
        double had = play.Player.Health, from = mob.Body.X;
        Check.That(play.StepUntil(() => play.Player.Health < had, 2), "Whoever stands where it runs is hit.");
        double harm = had - play.Player.Health;
        Check.That(harm > blow.Harm * 0.6 && harm < blow.Harm * 1.2, $"By as much as its line says ({harm:0.0}).");
        Check.That(!Charge.Running(mob), "And there it stops.");
        Check.That(from - mob.Body.X > TS, $"It has come from where it was ({(from - mob.Body.X) / TS:0.0} tiles).");
        had = play.Player.Health;
        play.Ticks((int)(blow.Lasts / GameSession.Tick) - 4);
        Check.That(play.Player.Health >= had && mob.State == MobState.Attack, "It does not hit them again while it gets its breath back.");
        Check.That(!play.Sounds.Contains(blow.Lands), "And there was no wall.");
    }

    [Test]
    public static void AWallEndsARun()
    {
        // The player in the corner by the west wall steps aside, and it runs on into the rock.
        Play play = InRoom().Stand(1.6, 5.5);
        Mob mob = play.Spawn(Creatures.Hornback, 5.5, 5.5);
        Check.That(play.StepUntil(() => Charge.Running(mob), 5), "It runs.");
        play.Stand(5.5, 8.5);
        double began = mob.StateTime;
        int ran = 0;
        while (Charge.Running(mob) && ran++ < 100) play.Ticks(1);
        BlowKind blow = mob.Blow!;
        Check.That(ran * GameSession.Tick < blow.Runs - 0.1, $"The wall ends it before its breath does ({ran} ticks).");
        Check.That(play.Sounds.Contains(blow.Lands), "And it is heard.");
        Check.That(mob.Body.X < 2.2 * TS && Charge.Crashes(mob, play.World), $"It has its head against the rock ({mob.Body.X / TS:0.0}).");
    }

    [Test]
    public static void WhereAScorchbackHasRunItBurns()
    {
        (Play cold, Mob horn) = Running(Creatures.Hornback);
        (Play play, Mob mob) = Running(Creatures.Scorchback);
        cold.Stand(12.5, 8.5);
        Check.That(play.StepUntil(() => Charge.Running(mob), 2) && cold.StepUntil(() => Charge.Running(horn), 2), "Both run.");
        double y = mob.Body.Y + mob.Body.HalfH, x = mob.Body.X, y0 = mob.Body.Y;
        (double wx, double wy) = mob.Strikes;
        play.Stand(9.5, 2.5);
        Check.That(play.StepUntil(() => !Charge.Running(mob), 2), "And stop.");
        cold.StepUntil(() => !Charge.Running(horn), 2);
        int far = (int)(Math.Sqrt((x - mob.Body.X) * (x - mob.Body.X) + (y0 - mob.Body.Y) * (y0 - mob.Body.Y)) / TS);
        Check.That(far >= 3 && play.Session.Fires.All.Count >= far - 1, $"A fire to a tile of its way of {far} ({play.Session.Fires.All.Count}).");
        foreach (Fire fire in play.Session.Fires.All) Check.That(Math.Abs((fire.X - x) * wy - (fire.Y - y) * wx) < 1.2 * TS && (fire.X - x) * wx + (fire.Y - y) * wy is > -TS and < 9 * TS, $"Each lies on its way ({fire.X / TS:0.0}, {fire.Y / TS:0.0}).");
        Check.Equal(0, cold.Session.Fires.All.Count, "A hornback leaves none.");
        play.Session.Mobs.LetGo(mob);
        play.Ticks(240);
        Check.Equal(0, play.Session.Fires.All.Count, "They are out again after some seconds.");
    }

    [Test]
    public static void ARunAndAWakingAreSaved()
    {
        using var temp = new TempFolder("backs");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        s.Spawning.Quiet = true;
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        for (int x = -7; x <= 5; x++)
            for (int y = -1; y <= 1; y++)
            {
                s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.EarthGround);
                s.World.SetTile(TileLayer.Object, px + x, py + y, Tiles.None);
                s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.None);
            }
        Mob runs = s.Mobs.Spawn(Creatures.Hornback, s.Player.Body.X - 62, s.Player.Body.Y);
        int ticks = 0;
        while (!Charge.Running(runs) && ticks++ < 400) s.Step();
        Mob wakes = s.Mobs.Spawn(Creatures.Stoneback, s.Player.Body.X + 36, s.Player.Body.Y);
        s.Step();
        s.Step();
        Check.That(Charge.Running(runs) && wakes.Held > 0, "One is running, and one getting up.");
        ulong now = s.Hash();
        Check.That(first.Saving.SaveNow().Done, "The world is saved.");
        for (int i = 0; i < 600; i++) s.Step();
        ulong end = s.Hash();
        first.Dispose();

        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.That(again.Notices.Count == 0, $"It opens with nothing to tell: {string.Join(" ", again.Notices)}");
        Check.Equal(now, again.Session.Hash(), "Opened again it is as it was.");
        again.Session.Spawning.Quiet = true;
        Check.That(again.Session.Mobs.All.Any(Charge.Running), "It is running still.");
        for (int i = 0; i < 600; i++) again.Session.Step();
        Check.Equal(end, again.Session.Hash(), "And played on, it goes as it would have.");
    }

    [Test]
    public static void EveryOneOfThemIsThereFromFourSidesInAllItDoes()
    {
        Check.Equal(9, Kinds.Length, "Four beasts, the same four of the Cinderways, and the one that sleeps in the mother lode (decision 0213).");
        var art = new ArtLibrary();
        foreach (ushort kind in Kinds)
        {
            BackPictures pictures = art.Back(kind);
            foreach (Heading way in Enum.GetValues<Heading>())
            {
                foreach (BackPose pose in Enum.GetValues<BackPose>())
                {
                    Picture picture = pictures.Of(way, pose);
                    string which = $"The {Creatures.Of(kind).Name} ({way}, {pose})";
                    Check.That(picture.Width is > 12 and < 44 && picture.Height is > 9 and < 40, $"{which} is of a size ({picture.Width} by {picture.Height}).");
                    Check.That(picture.OriginX >= 5 && picture.OriginX <= picture.Width - 5, $"{which} stands about its middle.");
                    int dark = 0, edge = 0;
                    for (int y = 0; y < picture.Height; y++)
                        for (int x = 0; x < picture.Width; x++)
                        {
                            Rgba c = picture.Colour.GetPixel(x, y);
                            if (c.A == 0) continue;
                            Check.Equal((byte)255, c.A, $"{which} has hard edges.");
                            if (picture.Colour.GetPixel(x - 1, y).A > 0 && picture.Colour.GetPixel(x + 1, y).A > 0 && picture.Colour.GetPixel(x, y - 1).A > 0 && picture.Colour.GetPixel(x, y + 1).A > 0) continue;
                            edge++;
                            if (0.299 * c.R + 0.587 * c.G + 0.114 * c.B < 38) dark++;
                        }
                    Check.That(dark <= 0.12 * edge, $"{which} has no outline ({dark} of {edge} of its edge near black).");
                }
                // No two sides of one are the same picture turned about: the light on it is always from the same side.
                Check.That(pictures.Of(Heading.East, BackPose.Stand) != pictures.Of(Heading.West, BackPose.Stand), "Its two sides are two pictures.");
            }
            foreach (Heading way in Enum.GetValues<Heading>())
                Check.Equal(BackPictures.Steps, Enumerable.Range(0, BackPictures.Steps).Select(k => pictures.Of(way, BackPose.Walk + k)).Distinct().Count(), $"The {Creatures.Of(kind).Name} walks in six steps ({way}).");
        }
    }

    [Test]
    public static void EachComesWhereItBelongs()
    {
        var lines = Spawns.All.Where(l => Creatures.Named(l.Creature) is { } kind && BackArt.Draws(kind.Id)).ToList();
        foreach (ushort kind in Kinds.Where(k => k != Creatures.Oreback)) // (that one is laid, and comes nowhere of itself)
        {
            // (The mossback comes in the hollows of the first area too.)
            // (And some live in the far lands too, decision 0271: those of fire on the isle of fire.)
            SpawnRule line = lines.Single(l => l.Creature == Creatures.Of(kind).Name && l.Biome is ("mossdeep" or "cinderways"));
            Check.Equal(BackArt.Of(kind) == BackStuff.Fire ? "cinderways" : "mossdeep", line.Biome, $"The {line.Creature} comes in its own land.");
        }
        foreach (string rare in new[] { "hornback", "scorchback" }) Check.That(lines.Where(l => l.Creature == rare).All(static l => l.Cap == 1), $"There is one {rare} about at a time.");
        foreach (string small in new[] { "plateback", "emberback" }) Check.That(lines.Where(l => l.Creature == small).All(static l => l.GroupLeast >= 2), $"A {small} is never alone.");
    }
}
