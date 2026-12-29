// How it stands with the hermit (Hermit.cs; decision 0215): where he is and what he is about, what is in his kettle, and what he has told the player. There is one of it to a world, from when somebody first comes near his hollow; it is saved and hashed.

using Game.Content;

namespace Game.Sim;

public sealed class HermitState
{
    /// <summary>The corner of his hollow, in tiles.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    public Walker Self { get; init; } = new();

    /// <summary>The place he is at or on his way to (HermitPlan.Spots), whether he is there, and for how many seconds more.</summary>
    public int Spot { get; set; }
    public bool There { get; set; }
    public double Stays { get; set; }

    /// <summary>For how many seconds more he looks at the player, because he is talking to them.</summary>
    public double Tells { get; set; }

    /// <summary>The tick he was last seen to by the world, so that one who has been away long finds him somewhere else.</summary>
    public long Seen { get; set; }

    /// <summary>What is in the kettle; how long it boils yet; and whether it is done.</summary>
    public List<MealKind> In { get; init; } = [];
    public double Boils { get; set; }

    public bool Done => In.Count == Brews.Holds && Boils <= 0;

    /// <summary>Whether he has met the player, on which day he told his last secret, and how many things he has said besides.</summary>
    public bool Met { get; set; }
    public int ToldOn { get; set; }
    public int Said { get; set; }

    /// <summary>What he does now, for whoever draws him; nothing while he walks.</summary>
    public HermitAct? Act => There ? HermitPlan.Spots[Spot].Act : null;
}
