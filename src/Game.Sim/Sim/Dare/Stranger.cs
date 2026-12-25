// The Stranger once he has got up (decision 0149): a being that anything of the player's, and whoever walks with them, can strike like any other. Dare.cs says what he does. What is left of him never falls past the end of the part of the fight it is in (Line), so that no blow, however hard, leaves one out.

using Game.Content;

namespace Game.Sim;

public sealed class Stranger : Being
{
    /// <summary>What is left of him at the end of this part of the fight.</summary>
    public double Line { get; set; }

    /// <summary>True while he sits on the floor, or there is nothing left in his wings.</summary>
    public bool Down { get; set; }
    public bool Open { get; set; }

    /// <summary>True in his second form: there are twice as many feathers for a shot to go into.</summary>
    public bool Crowned { get; set; }

    /// <summary>What comes from far off goes into feathers while his wings are about him, and does half of what it would; on the floor he suffers more from anything.</summary>
    public override double Suffers(in Hit hit)
    {
        if (Down) return Dare.OpenSuffers;
        if (Open || hit.By is not { } by) return 1;
        double dx = by.Body.X - Body.X, dy = by.Body.Y - Body.Y;
        return dx * dx + dy * dy > Dare.FarOff * Dare.FarOff ? Crowned ? Dare.FarCrowned : Dare.FarSuffers : 1;
    }

    public override BodySounds Voice => BodySounds.Of("stranger");

    public override void WasHit(in Hit hit)
    {
        // What is under the line is kept for the next part; at the last he is beaten, and that is for Dare.cs to see.
        Health = Math.Max(Health, Math.Max(1, Line));
        Body.VX *= 0.25;
        Body.VY *= 0.25;
    }

    internal void LookTo(double dx, double dy)
    {
        if (dx == 0 && dy == 0) return;
        // He looks to a side only where it is clearly more to the side than up or down, so that one mostly sees his face.
        Heading = Math.Abs(dx) > 1.25 * Math.Abs(dy) ? dx > 0 ? Heading.East : Heading.West : dy > -6 ? Heading.South : Heading.North;
    }

    internal void Face(Heading heading) => Heading = heading;

    internal void BeginTick(double dt)
    {
        (PreviousX, PreviousY) = (Body.X, Body.Y);
        StepHits(dt);
    }

    /// <summary>He is somewhere at once.</summary>
    public void StandAt(double x, double y)
    {
        (Body.X, Body.Y, Body.VX, Body.VY) = (x, y, 0, 0);
        (PreviousX, PreviousY) = (x, y);
    }
}
