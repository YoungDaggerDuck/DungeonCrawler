// One of the ravens the Stranger comes apart into (decision 0149): a being that any blow sends flying to feathers, and that is all there is to it, but for the one that has his eyes, which is him. Dare.Ravens.cs moves them. Its place is where it can be struck, at the height of a
// raised sword, and not the floor under it. Saved (Saves/DareJson.cs) and hashed (Dare.Mixed): a new field goes into both.

using Game.Content;

namespace Game.Sim;

public sealed class Raven : Being
{
    /// <summary>Its place among them, counted from 0; and whether it is the one with his eyes.</summary>
    public required int Number { get; init; }
    public bool Eyes { get; init; }

    public RavenAct Act { get; set; }
    public double For { get; set; }

    /// <summary>The way it dives, and whether it has met anybody on it.</summary>
    public double WayX { get; set; }
    public double WayY { get; set; }
    public bool Landed { get; set; }

    public override BodySounds Voice => BodySounds.Of("raven");

    internal void BeginTick(double dt)
    {
        (PreviousX, PreviousY) = (Body.X, Body.Y);
        StepHits(dt);
    }

    /// <summary>It is somewhere at once.</summary>
    internal void StandAt(double x, double y)
    {
        (Body.X, Body.Y) = (x, y);
        (PreviousX, PreviousY) = (x, y);
    }
}
