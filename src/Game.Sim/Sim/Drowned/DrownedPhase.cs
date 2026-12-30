// What the water of a drowned room is at (Drowned.cs; decision 0228).

namespace Game.Sim;

public enum DrownedPhase
{
    /// <summary>Full to its rim; the chain is being pulled; it sinks; it is out, for a while; and it rises again.</summary>
    Full, Pulled, Sinks, Out, Rises,
}
