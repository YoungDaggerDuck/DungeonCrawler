// How a sword's blade goes through a stroke (decision 0246; the owner, 30 December 2026: "update to that middle way so things are hit as they are actually strikes somewhat"): when it sets off, for how long it is on its way, and
// where it is at any moment. What is seen of a stroke (Rendering/Scene.Swings.Kinds.cs) and whom it hits and when (Sim/Fighting.Blades.cs) both ask here, so that the one is never ahead of the other. Blows.Swords.cs has the numbers.

namespace Game.Content;

/// <param name="SetsOff">In which tick of the stroke it sets off: until then it is drawn back.</param>
/// <param name="Flies">For how many ticks it is on its way.</param>
/// <param name="From">Where it sets off. For one that goes round: in degrees from where one aims, the way the stroke goes round; for one that goes straight out: 0, at the hand.</param>
/// <param name="To">And where it gets to: as many degrees, or 1, as far as it reaches.</param>
/// <param name="Even">How much of its way it goes at one pace. Over the rest it is quick at first, and slows.</param>
public sealed record BladeWay(double SetsOff, double Flies, double From, double To, double Even)
{
    /// <summary>The tick of the stroke in which it is there.</summary>
    public double Ends => SetsOff + Flies - 1;

    /// <summary>How much of its time on its way is over in a tick of the stroke, from 0, before it sets off, to 1.</summary>
    public double Share(double tick) => Math.Clamp((tick - SetsOff + 1) / Flies, 0, 1);

    /// <summary>Where it is when so much of its time is over.</summary>
    public double At(double share) => From + (To - From) * (Even * share + (1 - Even) * (1 - (1 - share) * (1 - share)));
}
