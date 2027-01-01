// What each slime does (decision 0114): they go by hops at the speed their line says; the moss slime leaps to where the player
// was, and one who steps aside is not hit; the petal slime comes apart; the puddle slime lies still, takes in whoever comes near,
// and is struck off from within; the ember slime leaves fire and goes off; the bone slime's skull goes out and comes home, and it
// is blind meanwhile. And all of it is saved.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SlimeTests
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

    static Play InRoom() => new Play(Room).Give(Items.StoneSword).Give(Items.WoodSword);

    static double Tiles_(Being a, Being b) => Math.Sqrt(Math.Pow(a.Body.X - b.Body.X, 2) + Math.Pow(a.Body.Y - b.Body.Y, 2)) / TS;

    [Test]
    public static void EveryNameASlimeNamesIsAnswered()
    {
        foreach (CreatureKind kind in Creatures.All)
        {
            if (kind.Shoots.Length > 0) Check.That(Shots.Named(kind.Shoots) != null, $"The {kind.Name} looses '{kind.Shoots}', which is a shot.");
            // (A pile of pots comes apart into pots, and a pot into who lives in it: that is the longest there is.)
            CreatureKind? part = kind;
            for (int times = 0; part is { Splits.Length: > 0 }; times++)
            {
                Check.That(times < 2 && Creatures.Named(part.Splits) != null, $"The {kind.Name} comes apart into '{part.Splits}', which is a creature, and no more than twice.");
                part = Creatures.Named(part.Splits);
            }
        }
        Check.Equal(8, Creatures.All.Count(k => k.Family == "slime"), "There are five slimes, a petal slime's half, their queen, and the small ones of the slime that ate a chest.");
    }

    [Test]
    public static void ASlimeGoesByHopsAtTheSpeedItsLineSays()
    {
        Play play = InRoom().Stand(1.5, 5.5);
        Mob slime = play.Spawn(Creatures.MossSlime, 8.3, 5.5);
        Check.That(play.StepUntil(() => slime.State == MobState.Chase && slime.HopFor == 0 || slime.HopFor > 0, 3), "It sees the player and begins a hop.");
        double from = slime.Body.X, began = play.Session.Clock, onTheGround = 0, inTheAir = 0;
        HopKind hops = slime.Kind.Hops!;
        for (int tick = 0; tick < 2 * hops.Whole / GameSession.Tick; tick++)
        {
            bool up = slime.HopFor >= hops.Squats && slime.HopFor < hops.Squats + hops.Air;
            double x = slime.Body.X;
            play.Session.Step();
            if (up) inTheAir += x - slime.Body.X;
            else onTheGround += Math.Abs(x - slime.Body.X);
        }
        double speed = (from - slime.Body.X) / (play.Session.Clock - began);
        Check.That(Math.Abs(speed / slime.Kind.Speed - 1) < 0.12, $"Over two hops it makes the speed its line says ({speed:0.0} of {slime.Kind.Speed}).");
        Check.That(onTheGround < inTheAir * 0.1, $"It gets there through the air, not along the ground ({onTheGround:0.0} pixels of {inTheAir:0.0}).");
        Check.That(play.Sounds.Contains("slime.plops"), "It is heard to come down.");
    }

    [Test]
    public static void TheMossSlimeLeapsToWhereThePlayerWas()
    {
        Play still = InRoom().Stand(8.5, 5.5);
        Mob slime = still.Spawn(Creatures.MossSlime, 10.8, 5.5);
        double before = still.Player.Health;
        Check.That(still.StepUntil(() => slime.State == MobState.Attack, 3), "Within its reach it begins to strike.");
        Check.That(slime.WindingUp, "It squats first: the warning.");
        still.StepUntil(() => slime.State != MobState.Attack, 3);
        Check.That(still.Player.Health < before, "One who stands still is landed on.");
        Check.That(still.Sounds.Contains("slime.leaps") && still.Sounds.Contains("slime.slams"), "It is heard to leap and to land.");

        Play aside = InRoom().Stand(8.5, 5.5);
        Mob other = aside.Spawn(Creatures.MossSlime, 10.8, 5.5);
        Check.That(aside.StepUntil(() => other.State == MobState.Attack && !other.WindingUp, 3), "It leaps.");
        aside.Walk(0, -1);
        aside.StepUntil(() => other.State != MobState.Attack, 3);
        Check.Equal(before, aside.Player.Health, "One who steps aside as it leaves the ground is not.");
        Check.That(Math.Abs(other.Body.X / TS - 8.5) < 0.6 && Math.Abs(other.Body.Y / TS - 5.5) < 0.6, "It comes down where they were.");
    }

    [Test]
    public static void ThePetalSlimeComesApartIntoTwo()
    {
        Play play = InRoom().Stand(5.5, 5.5);
        Mob slime = play.Spawn(Creatures.PetalSlime, 6.6, 5.5);
        play.Session.Step();
        play.Session.Fighting.Land(slime, new Hit(1000, 0, 0, play.Player));
        play.Step(0.1);
        List<Mob> parts = [.. play.Session.Mobs.All.Where(m => m.Kind.Id == Creatures.SmallPetalSlime)];
        Check.Equal(2, parts.Count, "Killed, it is two.");
        Check.That(parts.All(p => p.Alive && p.State == MobState.Chase), "Both come for the player.");
        play.Step(0.1);
        Check.That(parts[0].Body.Y < slime.Body.Y - 4 && parts[1].Body.Y > slime.Body.Y + 4 || parts[1].Body.Y < slime.Body.Y - 4 && parts[0].Body.Y > slime.Body.Y + 4, "They are thrown to either side of the blow.");
        Check.That(Blows.Named("sword")!.Harm >= parts[0].Kind.Health, "A wooden sword's one blow is enough for each.");
        play.Step(0.3);
        foreach (Mob part in parts) play.Session.Fighting.Land(part, new Hit(1000, 0, 0, play.Player));
        play.Step(1);
        Check.Equal(0, play.Session.Mobs.All.Count, "And they come apart no further.");
        Check.That(play.Session.Drops.All.Any(d => d.Item == Items.Bloom) || play.Player.Bag.SlotOf(Items.Bloom) >= 0, "Each leaves its bloom.");
    }

    [Test]
    public static void ThePuddleSlimeLiesStillAndTakesInWhoeverComesNear()
    {
        Play play = InRoom().Stand(1.5, 5.5);
        Mob slime = play.Spawn(Creatures.PuddleSlime, 8.5, 5.5);
        play.Step(5);
        Check.Equal((8.5 * TS, 5.5 * TS), (slime.Body.X, slime.Body.Y), "With no one near it never stirs.");
        Check.Equal(MobState.Idle, slime.State, "It lies there.");

        double before = play.Player.Health;
        play.Walk(1, 0);
        Check.That(play.StepUntil(() => play.Player.SwallowedBy == slime.Id, 6), "Whoever walks up to it is taken in.");
        (double x, double y) = (play.Player.Body.X, play.Player.Body.Y);
        play.Walk(1, 0.3).Step(1);
        Check.That(Math.Abs(play.Player.Body.X - x) < 1 && Math.Abs(play.Player.Body.Y - y) < 1, "Inside it they go nowhere, however they walk.");
        Check.That(play.Player.Health < before, "And it squeezes.");

        // Struck from inside, whichever way they aim, three blows open it.
        play.Walk(0, 0).Hold(Items.WoodSword).AimAt(0, 5.5).Use();
        double health = slime.Health;
        Check.That(play.StepUntil(() => play.Player.SwallowedBy == 0, 4), "Struck from inside, it lets go.");
        Check.That(slime.Alive && slime.Health < health - 20, $"It took blows to do it ({health - slime.Health}).");
        play.Use(false).Step(0.3);
        Check.That(Tiles_(play.Player, slime) > 0.8, $"The two are thrown apart ({Tiles_(play.Player, slime):0.0} tiles).");
    }

    [Test]
    public static void ThePuddleSlimeTiresAndDiesAndLetsGo()
    {
        foreach (bool killed in new[] { false, true })
        {
            Play play = InRoom().Stand(7, 5.5);
            Mob slime = play.Spawn(Creatures.PuddleSlime, 8.5, 5.5);
            Check.That(play.StepUntil(() => play.Player.SwallowedBy == slime.Id, 4), "It takes the player in.");
            double before = play.Player.Health;
            if (killed) play.Session.Fighting.Land(slime, new Hit(1000, 0, 0, play.Player));
            Check.That(play.StepUntil(() => play.Player.SwallowedBy == 0, killed ? 0.1 : Hold.Lasts + 0.2), killed ? "Dead, it lets go at once." : "It holds no one for longer than it can.");
            Check.That(play.Player.Alive && before - play.Player.Health < 45, $"Being held to the end does not kill one who was well ({before - play.Player.Health} harm).");
            double x = play.Player.Body.X;
            play.Walk(-1, 0).Step(0.5);
            Check.That(play.Player.Body.X < x - 8, "And they walk again.");
        }
    }

    [Test]
    public static void TheEmberSlimeLeavesFireAndGoesOff()
    {
        Play play = InRoom().Stand(8.5, 5.5);
        Mob slime = play.Spawn(Creatures.EmberSlime, 15.5, 5.5);
        Check.That(play.StepUntil(() => play.Session.Fires.All.Count > 1, 5), "Where it lands the ground burns.");
        Check.That(play.StepUntil(() => slime.WindingUp, 8), "Near the player it swells.");
        play.Walk(1, -1);
        double at = play.Session.Clock, health = play.Player.Health;
        play.Walk(0, 0);
        Check.That(play.StepUntil(() => slime.State == MobState.Dying, 3), "And then it goes off.");
        Check.That(play.Session.Clock - at > 1, "There is a second and more to get away in.");
        Check.That(play.Player.Health <= health - 20, $"One who stays is badly hurt ({health - play.Player.Health}).");
        play.Step(1);
        Check.That(play.Session.Drops.All.Count == 0, "It leaves nothing but fire.");
        Check.That(play.Session.Fires.All.Count >= 5, "The ground burns round where it was.");
        play.Step(Fires.Lasts);
        Check.Equal(0, play.Session.Fires.All.Count, "Every fire burns out.");

        Play killed = InRoom().Stand(1.5, 5.5);
        Mob other = killed.Spawn(Creatures.EmberSlime, 8.5, 5.5);
        killed.Session.Step();
        killed.Session.Fighting.Land(other, new Hit(1000, 0, 0, killed.Player));
        killed.Step(0.5);
        Check.That(killed.Session.Drops.All.Any(d => d.Item == Items.Ember), "Killed before it goes off, it leaves its ember.");
    }

    [Test]
    public static void FireBurnsWhoStandsInItAndNotOnWaterOrInWalls()
    {
        Play play = InRoom().Stand(5.5, 5.5);
        play.Session.Fires.Light(5.5 * TS, 5.5 * TS + 4);
        play.Session.Fires.Light(0.5 * TS, 5.5 * TS);
        Check.Equal(1, play.Session.Fires.All.Count, "A wall does not burn.");
        play.World.SetTile(TileLayer.Ground, 9, 5, Tiles.PoolWater);
        play.Session.Fires.Light(9.5 * TS, 5.5 * TS);
        Check.Equal(1, play.Session.Fires.All.Count, "Nor does water.");
        double before = play.Player.Health;
        play.Step(1);
        Check.That(play.Player.Health < before && play.Player.Health > before - 20, $"Whoever stands in it is burnt a little ({before - play.Player.Health}).");
        play.Stand(12.5, 5.5);
        double off = play.Player.Health;
        play.Step(1);
        Check.That(play.Player.Health >= off, "And out of it is not.");
    }

    [Test]
    public static void TheBoneSlimesSkullGoesOutAndComesHomeAndItIsBlindMeanwhile()
    {
        Play play = InRoom().Stand(3.5, 5.5);
        Mob slime = play.Spawn(Creatures.BoneSlime, 8.5, 5.5);
        Check.That(play.StepUntil(() => play.Session.Flight.All.Count > 0, 4), "It spits its skull.");
        play.Session.Step();
        Check.That(slime.Blind, "It is blind while its skull is out.");
        double health = slime.Health, armour = slime.Kind.Armour;
        play.Session.Fighting.Land(slime, new Hit(10, 0, 0, null));
        Check.That(health - slime.Health > 10 - armour + 4, $"Struck then, it is hurt twice as much ({health - slime.Health}).");
        double before = play.Player.Health, farthest = 0;
        int shot = play.Session.Flight.All[0].Id;
        Check.That(play.StepUntil(() =>
        {
            if (play.Session.Flight.All.Count > 0) farthest = Math.Max(farthest, slime.Body.X - play.Session.Flight.All[0].X);
            return play.Session.Flight.All.All(f => f.Id != shot);
        }, 5), "The skull comes home.");
        Check.That(play.Player.Health < before, "It hits who stands in its way.");
        Check.That(farthest > 5 * TS, $"And goes on past them before it turns ({farthest / TS:0.0} tiles).");
        play.Session.Step();
        Check.That(!slime.Blind || play.Session.Flight.All.Count > 0, "It sees again.");

        // With a wall in the way it turns there.
        Play walled = InRoom().Stand(3.5, 5.5);
        Mob other = walled.Spawn(Creatures.BoneSlime, 6.5, 5.5);
        Shot skull = walled.Session.Flight.Loose(Shots.Named("skull")!, other, 6.5 * TS, 3.5 * TS, 1, 0);
        for (int x = 9; x < 11; x++) walled.World.SetTile(TileLayer.Wall, x, 3, Tiles.StoneWall);
        double most = 0;
        walled.StepUntil(() => { most = Math.Max(most, skull.X); return !walled.Session.Flight.All.Contains(skull); }, 5);
        Check.That(most is > 8 * TS and < 9 * TS && !walled.Session.Flight.All.Contains(skull), $"A wall turns it for home ({most / TS:0.0}).");
        Check.That(walled.Sounds.Contains("skull.knocks"), "It is heard to knock.");
    }

    [Test]
    public static void ASlimesHopAndHoldAreSaved()
    {
        using var temp = new TempFolder("slimes");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        s.Spawning.Quiet = true;
        // Room to hop in, west of where they stand.
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        for (int x = -7; x <= 3; x++)
            for (int y = -1; y <= 1; y++)
            {
                s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.EarthGround);
                s.World.SetTile(TileLayer.Object, px + x, py + y, Tiles.None);
                s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.None);
            }
        Mob slime = s.Mobs.Spawn(Creatures.PuddleSlime, s.Player.Body.X + 20, s.Player.Body.Y);
        Mob hopper = s.Mobs.Spawn(Creatures.PetalSlime, s.Player.Body.X - 90, s.Player.Body.Y);
        int ticks = 0;
        while (s.Player.SwallowedBy == 0 && ticks++ < 400) s.Step();
        Check.Equal(slime.Id, s.Player.SwallowedBy, "The player is held.");
        while (hopper.HopFor < 0.25 && ticks++ < 800) s.Step();
        Check.That(hopper.HopFor >= 0.25 && s.Player.SwallowedBy != 0, "And another is in the middle of a hop.");
        s.Spawning.Quiet = false;
        ulong now = s.Hash();
        Check.That(first.Saving.SaveNow().Done, "The world is saved.");
        for (int i = 0; i < 600; i++) s.Step();
        ulong end = s.Hash();
        first.Dispose();

        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.That(again.Notices.Count == 0, $"It opens with nothing to tell: {string.Join(" ", again.Notices)}");
        Check.Equal(now, again.Session.Hash(), "Opened again it is as it was.");
        Check.Equal(slime.Id, again.Session.Player.SwallowedBy, "The player is held still.");
        for (int i = 0; i < 600; i++) again.Session.Step();
        Check.Equal(end, again.Session.Hash(), "And played on, it goes as it would have.");
    }
}
