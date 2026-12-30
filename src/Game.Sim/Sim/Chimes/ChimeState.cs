// How it stands with a geode's great crystal, while somebody is near it (Chimes.cs; decision 0224). Whether it is open is its tile; the rest is forgotten when nobody is there any more, and it begins its song again.

namespace Game.Sim;

public sealed class ChimeState
{
    /// <summary>The great crystal's tile.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>Its song: a note a place, each one of the five.</summary>
    public required int[] Song { get; init; }

    public ChimeAct Act { get; set; }

    /// <summary>For how long it has been at that, in seconds.</summary>
    public double For { get; set; }

    /// <summary>How often it has heard as much of its song as it hummed; how many notes of this time have been rung; and how many it has hummed.</summary>
    public int Round { get; set; }
    public int Got { get; set; }
    public int Hummed { get; set; }

    /// <summary>How many notes it hums this time.</summary>
    public int Long => Chimes.First + Round;

    internal void Does(ChimeAct act) => (Act, For) = (act, 0);
}
