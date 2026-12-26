// What the whale of a Starwell is doing (Starwell.cs; decision 0125).

namespace Game.Sim;

public enum WellAct : byte
{
    /// <summary>She sleeps far down, and somebody walks on her water.</summary>
    Sleeps,

    /// <summary>She comes up.</summary>
    Rises,

    /// <summary>She swims, and follows whoever walks.</summary>
    Follows,

    /// <summary>All five are awake: they draw together, her calf is with her, they leap, and a gift falls.</summary>
    Meets,
}
