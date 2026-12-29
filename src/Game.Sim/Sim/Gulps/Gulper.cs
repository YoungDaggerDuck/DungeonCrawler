// The slime that ate a chest, as something that can be struck (Gulps.cs; decision 0218): it stands on tiles that stop feet, and does not give way.

using Game.Content;

namespace Game.Sim;

public sealed class Gulper : Being
{
    public override BodySounds Voice => BodySounds.Of("slime");

    internal void Puts(double x, double y)
    {
        (Body.X, Body.Y, Body.HalfW, Body.HalfH) = (x, y, 30, 14);
        (PreviousX, PreviousY) = (x, y);
    }

    /// <summary>A tick of what follows a hit. It is far too heavy to be pushed.</summary>
    internal void Steps(double x, double y, double dt)
    {
        StepHits(dt);
        (Body.VX, Body.VY) = (0, 0);
        (Body.X, Body.Y) = (x, y);
    }
}
