// What lies in a Starwell's water and under it in one frame, and what light falls on it (StarPool.Paint.cs draws it; Scene.Starwell.cs fills it). It is kept and filled again each frame.

using Engine.Graphics;
using Game.Art;

namespace Game.Rendering;

public sealed class PoolView
{
    /// <summary>One of the two whales, painted: how much of her has come (0 to 1). What of her picture is over the water is not drawn here, but throws its shade.</summary>
    public readonly record struct Whale(StarWhale Picture, float Come);

    /// <summary>One of the five: asleep on the bottom (with how near somebody is, from 0 to 1), or up, so high over the water and so bright.</summary>
    public readonly record struct Sleeper(int Which, double X, double Y, bool Up, double H, double Bright);

    /// <summary>White water where something large fell in: when it did, its middle and how far it reaches.</summary>
    public readonly record struct Foam(double Since, double X, double Y, double Reach);

    public List<Whale> Whales { get; } = [];
    public List<Sleeper> Sleepers { get; } = [];
    public List<Foam> Foams { get; } = [];

    /// <summary>The figure that stands on the water and lies in it upside down: its picture, the row its feet end at, and where they stand.</summary>
    public PixelCanvas? Figure { get; set; }
    public int FeetX { get; set; }
    public int FeetY { get; set; }
    public double FigureX { get; set; }
    public double FigureY { get; set; }

    /// <summary>The light that is carried there, and the light of her: where each is, and how strong.</summary>
    public double WarmX { get; set; }
    public double WarmY { get; set; }
    public double Warm { get; set; }
    public double BlueX { get; set; }
    public double BlueY { get; set; }
    public double Blue { get; set; }

    public void Clear()
    {
        Whales.Clear();
        Sleepers.Clear();
        Foams.Clear();
        (Figure, Warm, Blue) = (null, 0, 0);
    }
}
