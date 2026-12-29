// What happens in a bed of one's own that is to be seen (Rest.cs; decision 0209): the client shows it (Rendering/Scene.Rest.cs), and nothing in the simulation hears it.

namespace Game.Sim;

public enum RestMoment
{
    LiesDown,

    /// <summary>The night is over, or the day: they are whole again.</summary>
    Morning,
    GetsUp,
}
