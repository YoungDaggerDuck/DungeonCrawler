// What the great crystal of a geode is doing (Chimes.cs; decision 0224).

namespace Game.Sim;

public enum ChimeAct
{
    /// <summary>Nobody has come near it yet; it hums its song, a note at a time; it waits to hear it; it has heard a wrong one; it has heard it all; and it springs open.</summary>
    Quiet, Hums, Listens, Jars, Answers, Opens,
}
