// What a figure is seen doing with its hands (FigureArt.Blows.cs), at a moment of it.

namespace Game.Art;

public enum Doing : byte
{
    /// <summary>Nothing: its hands hang empty.</summary>
    Nothing,
    /// <summary>A blow ready: the arm up, the tool behind the head.</summary>
    Raised,
    /// <summary>A blow on its way, the tool in front.</summary>
    Over,
    /// <summary>A blow come down.</summary>
    Down,
    /// <summary>A bow just loosed, held out.</summary>
    Shooting,
    /// <summary>A hand held out: something put down, or taken.</summary>
    Reaching,
}
