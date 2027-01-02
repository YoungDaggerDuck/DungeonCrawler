// Something the slime that ate a chest has spat at somebody, in the air (Gulps.cs; decision 0218): what, from where and to where, and for how long yet.

namespace Game.Sim;

public sealed class Spat
{
    /// <summary>Which of what hung in it (Gulps.Supper), or one past those: a gob of itself.</summary>
    public required int What { get; init; }
    public required double FromX { get; init; }
    public required double FromY { get; init; }
    public required double ToX { get; init; }
    public required double ToY { get; init; }

    /// <summary>For how long it has flown, in seconds.</summary>
    public double For { get; set; }

    internal ulong Mixed(ulong h)
    {
        h = Hashing.Mix(h, (ulong)What);
        foreach (double v in (ReadOnlySpan<double>)[FromX, FromY, ToX, ToY, For]) h = Hashing.Mix(h, v);
        return h;
    }
}
