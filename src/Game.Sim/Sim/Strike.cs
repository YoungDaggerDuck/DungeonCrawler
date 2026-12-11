// What a strike on a tile did (Digging.Strike): nothing there, too weak, hurt it, or broke it.

namespace Game.Sim;

public enum Strike
{
    /// <summary>There was nothing there to strike.</summary>
    Nothing,

    /// <summary>The tool is too weak for it: nothing was taken.</summary>
    TooWeak,

    /// <summary>It was hurt and still stands.</summary>
    Hurt,

    /// <summary>It broke, and left what it leaves.</summary>
    Broke,
}
