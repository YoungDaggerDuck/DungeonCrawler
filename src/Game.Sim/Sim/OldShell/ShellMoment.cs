// What there is to be seen and heard of an old shell (OldShells.Told; decision 0229).

namespace Game.Sim;

public enum ShellMoment
{
    /// <summary>It takes a mushroom; it gets up; it sets its feet down; rock breaks before it (the number is the tile); it has come where it was going; and it lies down.</summary>
    Eats, Rises, Steps, Breaks, Comes, Lies,

    /// <summary>Somebody is up on it, or down again.</summary>
    Up, Down,
}
