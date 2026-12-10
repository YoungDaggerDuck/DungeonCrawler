// Bodies (engine guide §8.4): a box on the ground with a speed, moved one axis at a time, stopped against
// whatever blocks, and driven by push and drag.

using Engine.Testing;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BodyTests
{
    const int TS = World.TS;

    static readonly TextMap Yard = new(
        "##########",
        "#........#",
        "#........#",
        "#...f....#",
        "#....  ..#",
        "#........#",
        "##########");

    static Body Feet(double tileX, double tileY) => new() { X = tileX * TS, Y = tileY * TS, HalfW = 4, HalfH = 3 };

    [Test]
    public static void AWalkerComesUpToSpeedAndStopsAgainstAWall()
    {
        World world = Yard.ToWorld();
        Body body = Feet(2.5, 1.5);
        const double speed = 72;
        for (int i = 0; i < 30; i++) body.Step(world, speed * Body.Drag, 0, Body.Drag, GameSession.Tick);
        Check.Near(speed, body.VX, 0.6, "After half a second of pushing, a body walks at push / drag.");

        for (int i = 0; i < 240; i++) body.Step(world, speed * Body.Drag, 0, Body.Drag, GameSession.Tick);
        Check.Near(9 * TS - 4, body.X, 0.01, "It stops with its east side against the wall's west edge.");
        Check.Equal(0.0, body.VX, "And its speed that way is gone.");
        Check.Near(1.5 * TS, body.Y, 1e-9, "It has not moved the other way.");
    }

    [Test]
    public static void ABodyCannotEnterAPitOrPassAFence()
    {
        World world = Yard.ToWorld();
        Body south = Feet(5.5, 2.5);
        for (int i = 0; i < 120; i++) south.Step(world, 0, 72 * Body.Drag, Body.Drag, GameSession.Tick);
        Check.Near(4 * TS - 3, south.Y, 0.01, "Walking south onto a pit, a body stops at its lip.");

        Body east = Feet(2.5, 3.5);
        for (int i = 0; i < 120; i++) east.Step(world, 72 * Body.Drag, 0, Body.Drag, GameSession.Tick);
        Check.Near(4 * TS - 4, east.X, 0.01, "Walking east into a fence, a body stops against it.");
        Check.That(Body.Blocked(world, 4, 3), "A fence blocks.");
        Check.That(Body.Blocked(world, 5, 4), "A pit blocks.");
        Check.That(Body.Blocked(world, 0, 0), "A wall blocks.");
        Check.That(Body.Blocked(world, 40, 40), "So does what is outside the world.");
        Check.That(!Body.Blocked(world, 2, 2), "Open ground does not.");
    }

    [Test]
    public static void ABodySlidesAlongWhatStopsIt()
    {
        World world = Yard.ToWorld();
        Body body = Feet(2.5, 1.5);
        // North-east into the north wall: it cannot go north, and goes on east.
        for (int i = 0; i < 60; i++) body.Step(world, 72 * Body.Drag, -72 * Body.Drag, Body.Drag, GameSession.Tick);
        Check.Near(TS + 3, body.Y, 0.01, "It is held against the north wall.");
        Check.That(body.X > 4 * TS, $"And has slid east along it (to {body.X:0.0}).");
    }

    [Test]
    public static void NothingPassesThroughAWallHoweverFastItGoes()
    {
        World world = Yard.ToWorld();
        foreach (double far in new[] { 20.0, 100, 500, 5000 })
        {
            Body body = Feet(2.5, 1.5);
            body.Move(world, far, 0);
            Check.That(body.X <= 9 * TS - 4, $"Moved {far} pixels east at once, a body is still inside the east wall (at {body.X:0.0}).");
            Body back = Feet(7.5, 5.5);
            back.Move(world, -far, -far);
            Check.That(back.X >= TS + 4 && back.Y >= TS + 3, $"Moved {far} pixels north-west at once, a body is still inside the walls.");
        }
    }

    [Test]
    public static void AKnockBackDiesAwayInAboutAThirdOfASecond()
    {
        World world = new TextMap(Enumerable.Repeat(new string('.', 16), 16).ToArray()).ToWorld();
        Body body = Feet(8.5, 8.5);
        body.VX = 90;
        for (int i = 0; i < 20; i++) body.Step(world, 0, 0, Body.Drag, GameSession.Tick);
        Check.That(body.VX < 90 * 0.05, $"A third of a second on, less than a twentieth of a knock-back is left ({body.VX:0.00} of 90).");
        Check.That(body.X - 8.5 * TS is > 6 and < 9.5, $"It carried the body 90 / drag = 9 pixels, less what is left ({body.X - 8.5 * TS:0.00}).");
    }

    [Test]
    public static void ABodyKnowsWhichTilesItStandsOn()
    {
        Body body = Feet(2.5, 1.5); // middle of the tile (2, 1): from 36 to 44 across and 21 to 27 down
        Check.That(body.Covers(2, 1), "A body covers the tile it stands in.");
        Check.That(!body.Covers(3, 1) && !body.Covers(2, 2), "And not the ones beside it.");
        body.X = 3 * TS - 1;
        Check.That(body.Covers(2, 1) && body.Covers(3, 1), "On a border it covers both.");
    }
}
