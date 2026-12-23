// The surface of a Starwell's water (StarPool.cs is the hub): Water/WaterSurface.cs, which it hands on what touches it.

namespace Game.Rendering;

public sealed partial class StarPool
{
    WaterSurface? surface;

    /// <summary>Goes up each time it has moved, and so is to be painted again.</summary>
    public int Moment => surface?.Moment ?? 0;

    /// <summary>Pushes the water down at a place in the world's art pixels (up, below 0), softly: how deep, and over how many of them.</summary>
    public void Press(double x, double y, double how, double wide) => surface?.Press(x, y, how, wide);

    /// <summary>Something goes in at a moment of the game's clock.</summary>
    public void Drop(double at, double x, double y, double how, double wide) => surface?.Drop(at, x, y, how, wide);

    /// <summary>Something moves through it, from one place to another (WaterSurface.Plough).</summary>
    public void Plough(double fromX, double fromY, double toX, double toY, double how, double wide) => surface?.Plough(fromX, fromY, toX, toY, how, wide);

    /// <summary>Moves it on to a moment of the game's clock. True if it moved, and is to be painted again.</summary>
    public bool Step(double clock) => surface?.Step(clock) ?? false;
}
