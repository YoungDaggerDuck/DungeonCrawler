// What the string of a bow in use is doing (ToolArt.Bows.cs draws each; Scene.Player.Strokes.cs says when).

namespace Game.Art;

public enum BowString
{
    /// <summary>At rest, straight from tip to tip.</summary>
    Rests,

    /// <summary>An arrow laid on it.</summary>
    Nocked,

    /// <summary>Drawn back with the arrow on it, as far as it goes.</summary>
    Drawn,

    /// <summary>Just let go: a pixel past its rest.</summary>
    Loosed,
}
