// What an old shell is at (OldShells.cs; decision 0241).

namespace Game.Sim;

public enum ShellAct
{
    /// <summary>It sleeps, and is a hill; it has been knocked on, and puts out its head; it gets up; it stands; it walks; and it lies down.</summary>
    Sleeps, Stirs, Rises, Stands, Walks, Lies,
}
