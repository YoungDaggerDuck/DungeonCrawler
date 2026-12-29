// A place for one of the thieves in their camp (CampPlan.cs; decision 0216): who it is for, from which stage of the camp, where they are and what they are about there, which way they look, and whether they stay awake at night. `Else` is a second place they go to now and then, in art pixels from the corner; none if it is zero.

namespace Game.Content;

public readonly record struct CampPost(string Who, int Stage, double X, double Y, SpotWay Way, CampAct Act, bool Awake = false)
{
    public (double X, double Y) Else { get; init; }
}
