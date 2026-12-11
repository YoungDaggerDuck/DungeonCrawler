// A door of a laid structure (Laid.cs, decision 0052): a '+' on the edge of its rectangle, in the world's tiles, and
// the way out of it, a step across or down. A passage joins it from a few steps outside (Plan's joining, a plot's).

namespace Game.Gen;

public readonly record struct Door(int X, int Y, int Dx, int Dy)
{
    /// <summary>The tile so many steps out of the door.</summary>
    public (int X, int Y) Out(int steps) => (X + Dx * steps, Y + Dy * steps);
}
