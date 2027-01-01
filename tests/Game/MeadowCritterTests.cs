// The meadow's animals in the simulation (decision 0083; milestone 17, step 14): critters as the motewing and the mudhop
// are, harmless and struck by nothing, keeping to the grass under the sky; and shy, all but the butterfly: they take
// flight from the player, faster than a player walks, along the meadow's edge and never over it. A flight is held in
// the wander, so it is saved and hashed as every wander is.

using Engine;
using Engine.Testing;
using Game.Content;
using Engine.Platform;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class MeadowCritterTests
{
    const int TS = World.TS;

    static readonly ushort[] Animals = [Creatures.Fawn, Creatures.Fox, Creatures.Rabbit, Creatures.WhiteRabbit, Creatures.Bluebird, Creatures.Butterfly, Creatures.LeafCreature];

    // A meadow 40 tiles by 24 of sky grass in earth, three tiles of earth round it; the player at '@' in its west.
    static Play Meadow()
    {
        var rows = new string[30];
        for (int y = 0; y < rows.Length; y++)
            rows[y] = y < 3 || y >= 27 ? new string('.', 46) : "..." + new string('^', 40) + "...";
        rows[15] = rows[15][..4] + "@" + rows[15][5..];
        var play = new Play(new TextMap(rows));
        play.Session.Spawning.Quiet = true;
        return play;
    }

    static bool OnSkyGrass(Play play, Mob mob) =>
        play.World.GetTile(TileLayer.Ground, Num.FloorToInt(mob.Body.X / TS), Num.FloorToInt(mob.Body.Y / TS)) == Tiles.SkyGrass;

    static double Apart(Play play, Mob mob) => Math.Sqrt(Math.Pow(mob.Body.X - play.Player.Body.X, 2) + Math.Pow(mob.Body.Y - play.Player.Body.Y, 2)) / TS;

    [Test]
    public static void TheMeadowsAnimalsAreCrittersAndWhatThereWasIsAsItWas()
    {
        // (The butterfly is an insect, and has habits and tests of its own: decision 0270.)
        ushort[] animals = [.. Animals.Where(id => id != Creatures.Butterfly)];
        foreach (ushort id in animals)
        {
            CreatureKind kind = Creatures.Of(id);
            Check.That(kind.Critter && kind.Family == "critter" && kind.Keeps.Take(3).SequenceEqual(["sky-grass", "sky-dark-grass", "sky-earth"]) && kind.Keeps.Skip(3).All(g => g == "silver-grass"), $"A {kind.Name} is a critter that keeps to the meadow's ground under the sky: its grass, darker grass and bare earth (decision 0095).");
            if (kind.Shy > 0) Check.That(kind.FleeSpeed > 72 && kind.FleeSpeed > kind.Speed, $"A {kind.Name} flees faster than a player of no skill walks ({kind.FleeSpeed}).");
        }
        Check.Equal(0.0, Creatures.Of(Creatures.Butterfly).Shy, "A butterfly is not shy.");
        Check.Equal("rabbit", Creatures.Of(Creatures.WhiteRabbit).Figure, "A white rabbit wears the rabbit's figure.");
        // Every creature there was stands half the time and flees nothing: its draws are what they were.
        foreach (ushort id in new[] { Creatures.Mossback, Creatures.Cinderback, Creatures.Motewing, Creatures.Mudhop })
            Check.That(Creatures.Of(id).Restless == 0.5 && Creatures.Of(id).Shy == 0, $"A {Creatures.Of(id).Name} wanders and stands as it did.");

        // A sword swung through each lands nothing.
        foreach (ushort id in animals)
        {
            Play play = Meadow().Give(Items.StoneSword);
            play.Stand(10.5, 15.5);
            Mob mob = play.Spawn(id, 11.3, 15.5);
            int landed = 0;
            play.Session.Fighting.Landed += _ => landed++;
            play.Hold(Items.StoneSword);
            for (int i = 0; i < 6; i++) play.AimAt(mob.Body.X / TS, mob.Body.Y / TS).Use().Step(0.25).Use(false).Step(0.1);
            Check.That(landed == 0 && mob.Alive && mob.Health == mob.MaxHealth && mob.State == MobState.Idle, $"No blow lands on a {Creatures.Of(id).Name}, and it is never anything but idle.");
        }
    }

    [Test]
    public static void AFlightIsHeldInTheWanderAndPlaysTheSameTwice()
    {
        // A fawn with the player beside it takes flight: its wander is longer than 1, away from them. With the player
        // gone far off at once, it is in flight still on the ticks after, for its kind's time, since the flight is the
        // wander and nothing else; and two plays of it hash alike.
        ulong Played(out double fled, out bool longer)
        {
            Play play = Meadow();
            play.Stand(20.5, 15.5);
            Mob fawn = play.Spawn(Creatures.Fawn, 22.0, 15.5);
            play.Step(GameSession.Tick);
            longer = fawn.Fleeing && fawn.Wandering.X > 1;
            double from = fawn.Body.X;
            play.Stand(6.5, 5.5);
            play.Step(1.0);
            fled = (fawn.Body.X - from) / TS;
            return play.Session.Hash();
        }
        ulong first = Played(out double fled, out bool longer), second = Played(out _, out _);
        Check.That(longer, "A fawn with the player beside it has a wander longer than 1, away from them: a flight.");
        Check.That(fled > 3, $"With the player gone, it flees on for its time: the flight is in the wander ({fled:F1} tiles in a second).");
        Check.Equal(first, second, "Two plays of a flight hash alike.");
    }

    [Test]
    public static void AFawnWalkedTowardsKeepsItsDistanceAndTheGrass()
    {
        // The player walks straight at a fawn for a minute, at a walk of no skill. It is never within a tile and a half
        // of them, and never off the sky grass.
        Play play = Meadow();
        play.Stand(8.5, 15.5);
        Mob fawn = play.Spawn(Creatures.Fawn, 14.5, 15.5);
        double nearest = double.MaxValue;
        for (int t = 0; t < 60 * 60; t++)
        {
            double dx = fawn.Body.X - play.Player.Body.X, dy = fawn.Body.Y - play.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            play.Walk(dx / far, dy / far).Step(GameSession.Tick);
            nearest = Math.Min(nearest, Apart(play, fawn));
            if (!OnSkyGrass(play, fawn)) Check.That(false, $"A fawn fleeing never leaves the sky grass (at {t / 60.0:F1} s).");
        }
        Console.WriteLine($"    a fawn walked towards for a minute was never nearer than {nearest:F2} tiles");
        Check.That(nearest >= 1.5, $"A fawn walked towards is never within a tile and a half ({nearest:F2}).");
    }

    [Test]
    public static void ABluebirdFliesUpAndARabbitTurnsAlongTheEdge()
    {
        // A bluebird approached is four tiles off and more a second and a half later; one left alone has hardly moved.
        Play play = Meadow();
        play.Stand(20.5, 15.5);
        Mob near = play.Spawn(Creatures.Bluebird, 22.5, 15.5), alone = play.Spawn(Creatures.Bluebird, 38.5, 6.5);
        (double nx, double ny, double ax, double ay) = (near.Body.X, near.Body.Y, alone.Body.X, alone.Body.Y);
        play.Step(1.5);
        double flew = Math.Sqrt(Math.Pow(near.Body.X - nx, 2) + Math.Pow(near.Body.Y - ny, 2)) / TS, stayed = Math.Sqrt(Math.Pow(alone.Body.X - ax, 2) + Math.Pow(alone.Body.Y - ay, 2)) / TS;
        Console.WriteLine($"    a bluebird approached flew {flew:F1} tiles in a second and a half; one left alone moved {stayed:F1}");
        Check.That(flew >= 4 && stayed < 2, $"A bluebird approached flies off, and one left alone does not ({flew:F1} and {stayed:F1}).");

        // A rabbit against the meadow's east edge, the player walking at it from the west: it goes along the edge, never
        // over it, and does not stand shaking: its heading changes fewer than six times in three seconds.
        Play edge = Meadow();
        edge.Stand(39.5, 15.5);
        Mob rabbit = edge.Spawn(Creatures.Rabbit, 42.4, 15.5);
        int turns = 0;
        (double X, double Y) heading = (0, 0);
        for (int t = 0; t < 3 * 60; t++)
        {
            edge.Walk(1, 0).Step(GameSession.Tick);
            if (!OnSkyGrass(edge, rabbit)) Check.That(false, $"A rabbit driven to the edge never leaves the sky grass (at {t / 60.0:F1} s).");
            (double X, double Y) now = (Math.Sign(Math.Round(rabbit.Wandering.X, 3)), Math.Sign(Math.Round(rabbit.Wandering.Y, 3)));
            if (now != heading) turns++;
            heading = now;
        }
        Console.WriteLine($"    a rabbit driven to the edge changed heading {turns} times in three seconds and ended {Apart(edge, rabbit):F1} tiles off");
        Check.That(turns < 6, $"A rabbit at the edge does not stand shaking ({turns} changes of heading in three seconds).");
        Check.That(Math.Abs(rabbit.Body.Y / TS - 15.5) > 1, "It went along the edge.");
    }

    [Test]
    public static void AButterflyIsSeldomLongInOnePlaceAndAFawnStandsLong()
    {
        // Ten minutes each, far from the player: the share of ticks it is walking.
        double Moving(ushort id)
        {
            Play play = Meadow();
            play.Stand(4.5, 4.5);
            Mob mob = play.Spawn(id, 30.5, 15.5);
            int moving = 0;
            const int ticks = 10 * 60 * 60;
            for (int t = 0; t < ticks; t++)
            {
                play.Session.Step();
                if (mob.Wandering != (0, 0)) moving++;
                if (t % 600 == 0 && !mob.Kind.Flies && !OnSkyGrass(play, mob)) Check.That(false, $"A {Creatures.Of(id).Name} keeps to the sky grass.");
            }
            return moving / (double)ticks;
        }
        double butterfly = Moving(Creatures.Butterfly), fawn = Moving(Creatures.Fawn), leafy = Moving(Creatures.LeafCreature);
        Console.WriteLine($"    walking: a butterfly {100 * butterfly:F0} % of the time, a fawn {100 * fawn:F0} %, the leaf creature {100 * leafy:F0} %");
        Check.That(butterfly is > 0.15 and < 0.7, $"A butterfly flies, and sits, and flies on ({butterfly:F2} of the time on the wing with no flower about).");
        Check.That(fawn < 0.45 && leafy < 0.45, $"A fawn and the leaf creature under 45 in a hundred ({fawn:F2}, {leafy:F2}).");
    }

    [Test]
    public static void AFlightDrawsNoChanceAndIsStillAFlightWhenTheWorldIsOpenedAgain()
    {
        // The tick a flight begins, with no wander due, draws nothing (review 4, N1).
        Play play = Meadow();
        play.Stand(20.5, 15.5);
        Mob fawn = play.Spawn(Creatures.Fawn, 30.5, 15.5);
        play.Step(GameSession.Tick);
        Check.That(!fawn.Fleeing, "A fawn ten tiles from the player is not in flight.");
        int drew = 0;
        for (int t = 0; t < 40 && drew == 0; t++)
        {
            // Stand the player beside it on a tick its wander has time left: then only the flight can begin.
            if (fawn.WanderLeft < 0.2) { play.Step(GameSession.Tick); continue; }
            play.Stand(fawn.Body.X / TS - 1.5, fawn.Body.Y / TS);
            uint chance = play.Session.Random.State;
            play.Step(GameSession.Tick);
            Check.That(fawn.Fleeing, "With the player beside it, it takes flight that tick.");
            Check.Equal(chance, play.Session.Random.State, "And the flight drew no chance.");
            drew = 1;
        }
        Check.Equal(1, drew, "The flight was begun on a tick with no wander due.");

        // Saved a tick into a flight and opened again, the fawn is in flight still, on the same way (review 4, S4).
        using var temp = new TempFolder("flight");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        s.Spawning.Quiet = true;
        Mob shy = s.Mobs.Spawn(Creatures.Fawn, s.Player.Body.X + 1.5 * TS, s.Player.Body.Y);
        s.Step();
        Check.That(shy.Fleeing, "In a saved world a fawn beside the player takes flight.");
        (double X, double Y) way = shy.Wandering;
        Check.That(first.Saving.SaveNow().Done, "The world is saved a tick into the flight.");
        first.Dispose();
        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        Mob again = opened.Session.Mobs.All.Single(m => m.Kind.Id == Creatures.Fawn);
        Check.That(again.Fleeing && again.Wandering == way, $"Opened again, it is in flight still, the way it was going ({again.Wandering} against {way}).");
    }
}
