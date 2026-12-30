// A straw man (Kit.Straw.cs, decision 0236): somebody of the player's side who does nothing but stand there, and whom whoever is after the player goes for instead. He is a being, so whatever hits people hits him.

using Game.Content;

namespace Game.Sim;

public sealed class StrawMan : Being
{
    /// <summary>What he can take, and for how many seconds he stands at the most.</summary>
    public const double Straw = 90, StandsFor = 30;

    readonly Kit kit;

    public StrawMan(Kit kit, int id, double x, double y)
    {
        this.kit = kit;
        (Id, Side, HurtRadius) = (id, Side.Player, 6);
        Body = new Body { X = x, Y = y, HalfW = 4, HalfH = 3 };
        (PreviousX, PreviousY) = (x, y);
        (Health, MaxHealth, Left) = (Straw, Straw, StandsFor);
    }

    /// <summary>For how many seconds he stands yet; and how long ago he was last struck, and from which side (−1 from the west), for his picture.</summary>
    public double Left { get; internal set; }
    public double Since { get; internal set; } = 9;
    public int From { get; internal set; } = 1;

    public override BodySounds Voice => BodySounds.Of("straw");

    public override void WasHit(in Hit hit)
    {
        (Since, From) = (0, hit.PushX < 0 ? 1 : -1);
        // He is tied to a stake: nothing pushes him anywhere.
        (Body.VX, Body.VY) = (0, 0);
        kit.Tell(KitMoment.StrawStruck, Body.X, Body.Y - 8, From);
    }

    internal void Step(double dt)
    {
        StepHits(dt);
        Left -= dt;
        Since = Math.Min(9, Since + dt);
        (Body.VX, Body.VY) = (0, 0);
    }
}
