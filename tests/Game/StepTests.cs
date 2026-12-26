// Footsteps are tied to how fast the player moves (the owner, 11 December 2026: "footsteps should be tied to
// move speed - ensure that!"). A step falls at each stride walked (Player.Stride: a tile), at the figure's
// footfall, so a faster walk steps faster, a slower one slower, and standing still, or walking into a wall,
// makes none. The figure's walk follows the same stride, so a foot comes down as the step is heard.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class StepTests
{
    const int TS = World.TS;

    // A long hall of earth floor.
    static readonly TextMap Hall = new(
        "##########################################################################################",
        "#,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,#",
        "#.@......................................................................................#",
        "#........................................................................................#",
        "##########################################################################################");

    // Walks east at a tilt of the stick, at a level of walking, for some seconds: the steps heard, the tiles
    // gone, the seconds, and the player's stride at each step as it was heard.
    static (int Steps, double Tiles, List<double> Strides) Walk(double tilt, int level, double seconds)
    {
        var play = new Play(Hall);
        play.Player.Train(Skill.Walking, Skills.ExperienceFor(level));
        play.Stand(2.5, 2.5).Step(0.1);
        double from = play.Player.Body.X;
        int before = play.Sounds.Count(s => s.StartsWith("step.", StringComparison.Ordinal));
        var strides = new List<double>();
        play.Session.Sounds.Heard += e => { if (e.Name.StartsWith("step.", StringComparison.Ordinal)) strides.Add(play.Player.Stride); };
        play.Walk(tilt, 0).Step(seconds);
        int steps = play.Sounds.Count(s => s.StartsWith("step.", StringComparison.Ordinal)) - before;
        return (steps, (play.Player.Body.X - from) / TS, strides);
    }

    [Test]
    public static void AStepFallsAtEachStrideSoAFasterWalkStepsFaster()
    {
        var rates = new List<(string What, double Speed, double PerSecond)>();
        foreach ((double tilt, int level, string what) in new[] { (0.4, 1, "a slow walk"), (1.0, 1, "a walk"), (1.0, 10, "a walk at level 10"), (1.0, Skills.MostLevel, "a walk at the most level") })
        {
            (int steps, double tiles, List<double> strides) = Walk(tilt, level, 4);
            Check.That(Math.Abs(steps - tiles) <= 1, $"In {what} a step is heard for every stride, a tile: {steps} steps over {tiles:F2} tiles.");
            double tick = Player.Speed * Skills.Times(Skill.Walking, level) * tilt * GameSession.Tick / TS;
            Check.That(strides.All(s => s < tick + 1e-9), $"In {what} each step is heard as a stride begins, at the footfall (strides then: {string.Join(", ", strides.Select(s => s.ToString("F3")))}).");
            rates.Add((what, tiles / 4, steps / 4.0));
        }
        for (int i = 1; i < rates.Count; i++)
            Check.That(rates[i].PerSecond > rates[i - 1].PerSecond, $"{rates[i].What} steps faster ({rates[i].PerSecond:F2} a second) than {rates[i - 1].What} ({rates[i - 1].PerSecond:F2}).");
        double ratio = rates[^1].PerSecond / rates[1].PerSecond, speeds = rates[^1].Speed / rates[1].Speed;
        Check.That(Math.Abs(ratio - speeds) < 0.1, $"Steps keep pace with speed: the walking skill's bonus makes {ratio:F2} times the steps for {speeds:F2} times the speed.");
    }

    [Test]
    public static void StandingStillOrWalkingIntoAWallMakesNoStep()
    {
        (int still, _, _) = Walk(0, 1, 3);
        Check.Equal(0, still, "Standing still, no step is heard.");

        var play = new Play(Hall);
        play.Stand(1.5, 2.5).Walk(-1, 0).Step(0.5);
        int before = play.Sounds.Count(s => s.StartsWith("step.", StringComparison.Ordinal));
        play.Step(3);
        Check.Equal(before, play.Sounds.Count(s => s.StartsWith("step.", StringComparison.Ordinal)), "Walking into a wall, going nowhere, no step is heard.");
        Check.That(play.Player.Walking, "Though the player is trying to walk.");

        // And the figure stands on the ground, from wherever the walk began (a stride may end in either half).
        foreach (double x in new[] { 3.0, 3.3, 3.6, 3.9 })
        {
            var into = new Play(Hall);
            var h = new Hands(into.Session);
            into.Stand(x, 2.5);
            h.Down(Keys.A).For(2);
            Check.That(into.Player.Walking && !into.Player.Striding, $"Pressed into the wall from {x}, the player walks and does not stride.");
            Check.Equal(0, (int)h.Playing.Scene.Movers[0].H, $"Pressed into the wall from {x} (a stride {into.Player.Stride:F2} through), the figure stands on the ground.");
        }
    }

    [Test]
    public static void TheFigureComesDownAsItsStepIsHeard()
    {
        // Played through the window's code: a foot comes down (the walk goes over to its first picture, or to the one half way
        // round) on each frame a step is heard, and on no other frame.
        var play = new Play(Hall);
        var art = new ArtLibrary();
        var h = new Hands(play.Session, art);
        PixelCanvas[] steps8 = [.. Enumerable.Range(0, FigureArt.Steps).Select(k => art.Figure(FigureLook.Player, Heading.East, FigurePose.Walk + k).Colour)];
        int StepSeen() => Array.IndexOf(steps8, h.Playing.Scene.Movers[0].Picture);
        play.Stand(2.5, 2.5);
        h.For(0.2).Down(Keys.D);
        int heardWhenDown = 0, downs = 0, stepsBefore = Count(h);
        int last = StepSeen();
        for (int frame = 0; frame < 240; frame++)
        {
            int steps = Count(h);
            h.Frame();
            bool stepped = Count(h) > steps;
            int seen = StepSeen();
            Check.That(seen >= 0, $"On frame {frame} they are seen walking.");
            bool cameDown = seen != last && last is 3 or 7 && seen is 0 or 4;
            if (cameDown) downs++;
            if (stepped && cameDown) heardWhenDown++;
            Check.That(stepped == cameDown, $"On frame {frame} a foot {(cameDown ? "came down" : "did not come down")} and a step {(stepped ? "was" : "was not")} heard: the two go together.");
            last = seen;
        }
        Check.That(downs >= 10 && heardWhenDown == downs && Count(h) - stepsBefore == downs, $"Over four seconds of walking a foot came down {downs} times, each with its step.");
    }

    static int Count(Hands h) => h.Sounds.Count(s => s.StartsWith("step.", StringComparison.Ordinal));
}
