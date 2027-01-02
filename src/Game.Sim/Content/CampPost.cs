// A place for one of them in their camp (CampPlan.cs; decisions 0216 and 0258): who it is for, from which stage of the camp, where they are and what they are about there, which way they look, and whether they stay awake at night. `Else` is a second place they go to now and then, in art pixels from the corner; none if it is zero.

namespace Game.Content;

public readonly record struct CampPost(string Who, int Stage, double X, double Y, SpotWay Way, CampAct Act, bool Awake = false)
{
    public (double X, double Y) Else { get; init; }

    /// <summary>Which of their homes they sleep in (CampSetting.Homes), from 1: nobody sees them there, and nobody can touch them; 0 for one who sleeps where they are.</summary>
    public int Hut { get; init; }

    /// <summary>How long after everybody else they come out of it, in seconds.</summary>
    public double Late { get; init; }

    /// <summary>For one in a hut that lets the others go first (decision 0263): it comes out only once no more than so many of them are left on the ground. Nothing for one that comes with them all.</summary>
    public int? Last { get; init; }

    /// <summary>Who it is for in the ash, if that is somebody else; "" if not.</summary>
    public string Ash { get; init; } = "";

    /// <summary>The same with nothing said (a struct's own first values say nothing of a string).</summary>
    public string WhoIn(CampLand land) => land == CampLand.Ash && Ash is { Length: > 0 } other ? other : Who;
}
