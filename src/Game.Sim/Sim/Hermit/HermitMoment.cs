// What there is to be seen and heard at the hermit's (Hermit.cs; decision 0215).

namespace Game.Sim;

public enum HermitMoment
{
    /// <summary>Something falls into the kettle: the number is what it looks like now (Brews).</summary>
    Plops,

    /// <summary>All three are in, and it boils; and it is done, the number what it looks like.</summary>
    Boils, Done,

    /// <summary>It has been drunk: the number what it looked like.</summary>
    Drunk,

    /// <summary>He has set a mark on the player's map.</summary>
    Marks,
}
