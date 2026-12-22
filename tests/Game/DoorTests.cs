// Doors (decision 0117): one opens for the player as they walk up to it and shuts behind them; shut, it stops feet, creatures,
// shots, sight and light; one who walks along the wall opens nothing; two side by side are one; a door is put down and taken up
// as anything built is; and open doors are found again in a world opened again.

using Engine;
using Engine.Graphics;
using Engine.Platform;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class DoorTests
{
    const int TS = World.TS;

    static readonly ushort[] Shut = [Tiles.OakDoor, Tiles.PalmDoor, Tiles.CherryDoor, Tiles.PineDoor, Tiles.CastleDoor];

    // Two rooms, a wall between them with a gap at (5, 4), and one down the screen with a gap at (10, 6).
    static readonly TextMap Rooms = new(
        "################",
        "#.........#....#",
        "#.........#....#",
        "#.........#....#",
        "#####.#####....#",
        "#.........#....#",
        "#..............#",
        "#.........#....#",
        "#@........#....#",
        "################");

    static Play With(ushort door)
    {
        var play = new Play(Rooms);
        play.World.SetTile(TileLayer.Object, 5, 4, door);
        play.World.SetTile(TileLayer.Object, 10, 6, door);
        return play;
    }

    static ushort At(Play play, int x, int y) => play.World.GetTile(TileLayer.Object, x, y);

    [Test]
    public static void ADoorOpensForWhoWalksUpToItAndShutsBehindThem()
    {
        foreach (ushort door in Shut)
        {
            ushort open = Tiles.OpenOf[door];
            Check.That(open != Tiles.None && Tiles.ShutOf[open] == door && Tiles.IsDoor(door) && Tiles.IsDoor(open), $"The {Tiles.Of(door).Name} has an open form, and that one it.");
            foreach ((double x, double y, double dx, double dy, int tx, int ty) in new[] { (5.5, 7.5, 0.0, -1.0, 5, 4), (5.5, 1.5, 0.0, 1.0, 5, 4), (7.5, 6.5, 1.0, 0.0, 10, 6), (13.5, 6.5, -1.0, 0.0, 10, 6) })
            {
                Play play = With(door).Stand(x, y);
                double begun = play.Session.Clock, before = dx != 0 ? play.Player.Body.X : play.Player.Body.Y;
                play.Step(0.2);
                Check.Equal(door, At(play, tx, ty), "It is shut while no one comes.");
                play.Walk(dx, dy);
                Check.That(play.StepUntil(() => At(play, tx, ty) == open, 2), $"The {Tiles.Of(door).Name} opens for one who walks up to it.");
                Check.That(!play.Player.Body.Covers(tx, ty), "Before they are in it.");
                play.Step(1.2);
                double went = Math.Abs((dx != 0 ? play.Player.Body.X : play.Player.Body.Y) - before), free = Player.Speed * (play.Session.Clock - begun - 0.2);
                Check.That(went > Math.Min(free * 0.93, 4.2 * TS), $"They walk through and are not held up ({went:0} pixels of {free:0}).");
                Check.Equal(door, At(play, tx, ty), "And it is shut behind them.");
                Check.Equal(1, play.Sounds.Count(n => n == Cues.DoorOpens), "It is heard to open once.");
                Check.Equal(1, play.Sounds.Count(n => n == Cues.DoorShuts), "And to shut once.");
            }
        }
    }

    [Test]
    public static void OneWhoWalksAtADoorwayALittleToOneSideIsEasedThroughIt()
    {
        for (double off = -9; off <= 9; off += 1.5)
        {
            Play play = With(Tiles.OakDoor).Stand(5.5 + off / TS, 6.5).Walk(0, -1);
            play.Step(1.1);
            Check.That(play.Player.Body.Y < 4 * TS, $"{off} pixels to one side, they come through ({play.Player.Body.Y / TS:0.0}).");
            Check.Equal(Heading.North, play.Player.Heading, "They face the way they walk.");
            play = With(Tiles.OakDoor).Stand(8.5, 6.5 + off / TS).Walk(1, 0);
            play.Step(1.1);
            Check.That(play.Player.Body.X > 11 * TS, $"And through one in a wall down the screen, {off} pixels to one side ({play.Player.Body.X / TS:0.0}).");
        }
        Play far = With(Tiles.OakDoor).Stand(3.5, 6.5).Walk(0, -1);
        far.Step(1);
        Check.Equal(3.5 * TS, far.Player.Body.X, "One who walks at the wall is not drawn to a door in it.");
    }

    [Test]
    public static void OneWhoWalksAlongTheWallOrStandsByItOpensNothing()
    {
        Play play = With(Tiles.OakDoor).Stand(1.5, 5.4).Walk(1, 0);
        for (int i = 0; i < 100; i++)
        {
            play.Session.Step();
            Check.Equal(Tiles.OakDoor, At(play, 5, 4), "Walking by a door does not open it.");
        }
        play = With(Tiles.OakDoor).Stand(5.5, 5.4);
        play.Step(1);
        Check.Equal(Tiles.OakDoor, At(play, 5, 4), "Nor does standing at it.");
        play.Walk(0, -1).Step(0.15);
        play.Walk(0, 0).Step(5);
        Check.Equal(Tiles.OakDoorOpen, At(play, 5, 4), "One who stops at an open door keeps it open.");
        play.Walk(0, 1).Step(0.8);
        Check.Equal(Tiles.OakDoor, At(play, 5, 4), "It shuts when they go away again.");
    }

    [Test]
    public static void AShutDoorStopsCreaturesShotsAndSight()
    {
        Play play = With(Tiles.CastleDoor).Stand(5.5, 6.5);
        Mob beast = play.Spawn(Creatures.Mossback, 5.5, 2.5), slime = play.Spawn(Creatures.MossSlime, 4.5, 2.5);
        double health = play.Player.Health;
        play.Step(8);
        Check.That(!Mobs.Sees(beast, play.Session) && beast.State == MobState.Idle && slime.State == MobState.Idle, "Behind a shut door nothing sees the player.");
        Check.That(beast.Body.Y < 4 * TS && slime.Body.Y < 4 * TS && play.Player.Health == health, "And nothing comes through it.");
        play.Session.Flight.Loose(Shots.Named("arrow")!, play.Player, 5.5 * TS, 6 * TS, 0, -1);
        play.Step(1);
        Check.That(play.Session.Flight.All.Count == 0 && play.Session.Mobs.All.All(m => m.Health == m.Kind.Health), "An arrow stops at it.");

        // Open, it lets all of them by, and does not shut on who stands in it.
        play.Walk(0, -1);
        play.StepUntil(() => At(play, 5, 4) == Tiles.CastleDoorOpen, 2);
        play.Walk(0, 0);
        Check.That(play.StepUntil(() => Mobs.Sees(beast, play.Session), 4), "Through an open one they see.");
        Check.That(play.StepUntil(() => beast.Body.Covers(5, 4) || slime.Body.Covers(5, 4), 6), "And come.");
        Mob inIt = beast.Body.Covers(5, 4) ? beast : slime;
        play.Stand(1.5, 8.5);
        play.Session.Step();
        Check.That(!inIt.Body.Covers(5, 4) || At(play, 5, 4) == Tiles.CastleDoorOpen, "A door never shuts on one who stands in it.");
    }

    [Test]
    public static void TwoDoorsSideBySideAreOne()
    {
        var play = new Play(new TextMap("########", "#......#", "#......#", "###..###", "#......#", "#..@...#", "########"));
        play.World.SetTile(TileLayer.Object, 3, 3, Tiles.PalmDoor);
        play.World.SetTile(TileLayer.Object, 4, 3, Tiles.PalmDoor);
        Check.Equal(1, DoorShape.At(play.World, 3, 3).Half, "The west one is the left half.");
        Check.Equal(2, DoorShape.At(play.World, 4, 3).Half, "The east one is the right.");
        play.Stand(3.5, 5.5).Walk(0, -1);
        play.StepUntil(() => At(play, 3, 3) == Tiles.PalmDoorOpen, 2);
        Check.Equal(Tiles.PalmDoorOpen, At(play, 4, 3), "Both open at once.");
        Check.Equal(1, DoorShape.At(play.World, 3, 3).Half, "Open, they are still two halves.");
        for (int i = 0; i < 40; i++)
        {
            play.Walk(0, i < 20 ? -1 : 0);
            play.Session.Step();
            Check.That(At(play, 3, 3) == Tiles.PalmDoorOpen && At(play, 4, 3) == Tiles.PalmDoorOpen || !play.Player.Body.Covers(3, 3), "And stay open while they are walked through.");
        }
        Check.Equal(1, play.Sounds.Count(n => n == Cues.DoorOpens), "They are heard as one door.");
    }

    [Test]
    public static void ADoorIsPutDownAndTakenUpAndHasFloorUnderIt()
    {
        Play play = new Play(Rooms).Stand(5.5, 6).Give(Items.CherryDoor, 2).Give(Items.OakFloor, 3).Give(Items.StonePick);
        play.Hold(Items.CherryDoor).PointAt(5, 4).Use().Step(0.1);
        play.Use(false).Step(0.3);
        Check.Equal(Tiles.CherryDoor, At(play, 5, 4), "A door is put in a doorway.");
        Check.Equal(1, play.Player.Bag.CountOf(Items.CherryDoor), "It costs one.");
        play.Hold(Items.OakFloor).PointAt(5, 4).Use().Step(0.1);
        play.Use(false).Step(0.3);
        Check.Equal(Tiles.OakFloor, play.World.GetTile(TileLayer.Floor, 5, 4), "A floor is laid under it.");
        // Taken up open, as it is while the player stands at it, it is the same door.
        play.Walk(0, -1).Step(0.2);
        play.Walk(0, 0).Step(0.1);
        Check.Equal(Tiles.CherryDoorOpen, At(play, 5, 4), "It is open.");
        play.Hold(Items.StonePick).PointAt(5, 4).Use().Step(1.2);
        play.Use(false).Step(1);
        Check.Equal(Tiles.None, At(play, 5, 4), "A pick takes it.");
        Check.Equal(2, play.Player.Bag.CountOf(Items.CherryDoor), "It comes away whole.");
    }

    [Test]
    public static void NoLightPassesAShutDoor()
    {
        double Behind(ushort door)
        {
            Play play = new Play(Rooms);
            if (door != Tiles.None) play.World.SetTile(TileLayer.Object, 5, 4, door);
            play.World.SetTile(TileLayer.Object, 5, 6, Tiles.Torch);
            var stamp = new LightStamp();
            stamp.Make(play.World, 5.5, 6.5, 7);
            var field = new LightField();
            field.Begin(play.World, -4, -4, 26, 20);
            field.Add(stamp, Rgba.White, 1);
            field.Finish();
            (float r, _, _) = field.FloorOf(5, 3);
            if (door != Tiles.None) Check.That(field.FloorOf(5, 4).R > 0.3, "A door takes the light that falls on it.");
            return r;
        }
        Check.That(Behind(Tiles.None) > 0.2, "Through an empty doorway a torch lights the room beyond.");
        Check.That(Behind(Tiles.PineDoorOpen) > 0.2, "Through an open door too.");
        Check.Equal(0.0, Behind(Tiles.PineDoor), "Through a shut one not at all.");
    }

    [Test]
    public static void ADoorTakesItsShapeFromTheWallsItHangsIn()
    {
        Play play = With(Tiles.OakDoor);
        Check.Equal(new DoorShape(), DoorShape.At(play.World, 5, 4), "In a wall across the screen it is seen from the front.");
        Check.That(DoorShape.At(play.World, 10, 6) is { EndOn: true, West: false }, "In one down the screen, end on.");
        play.World.SetTile(TileLayer.Object, 11, 6, Tiles.Workbench);
        Check.That(DoorShape.At(play.World, 10, 6) is { EndOn: true, West: true }, "It swings away from what stands in its way.");
        Check.Equal(new DoorShape(), DoorShape.At(play.World, 7, 7), "Alone in the open it is seen from the front.");
        for (int number = 0; number < DoorShape.Count - 1; number++) Check.Equal(number, DoorShape.Of(number).Number, "A shape is its number and back.");
        foreach (ushort door in Shut)
            foreach (ushort kind in new[] { door, Tiles.OpenOf[door] })
                for (int number = 0; number < DoorShape.Count - 1; number++)
                {
                    Picture picture = ObjectArt.Paint(kind, number);
                    for (int y = 0; y < picture.Height; y++)
                        for (int x = 0; x < picture.Width; x++)
                            if (picture.Colour.GetPixel(x, y).A is not (0 or 255)) Check.That(false, $"The {Tiles.Of(kind).Name} has hard edges.");
                }
    }

    [Test]
    public static void ADoorLeftOpenIsShutWhenTheWorldIsOpenedAgain()
    {
        using var temp = new TempFolder("doors");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        s.Spawning.Quiet = true;
        (int x, int y) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        s.World.SetTile(TileLayer.Object, x + 1, y, Tiles.OakDoorOpen);
        s.Step();
        Check.Equal(1, s.Doors.Open.Count, "A door by the player stays open.");
        ulong now = s.Hash();
        Check.That(first.Saving.SaveNow().Done, "The world is saved.");
        first.Dispose();
        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.Equal(now, again.Session.Hash(), "It opens as it was.");
        Check.Equal((x + 1, y), again.Session.Doors.Open.Single(), "The open door is known.");
        again.Session.Player.StandAt((x - 2.5) * TS, (y + 0.5) * TS);
        again.Session.Step();
        Check.Equal(Tiles.OakDoor, again.Session.World.GetTile(TileLayer.Object, x + 1, y), "And shuts once they are away from it.");
    }
}
