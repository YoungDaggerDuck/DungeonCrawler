// The surface of a Starwell's water (StarPool.cs is the hub): a sheet of deep water (Art/DeepWater.cs), what goes into it at a moment to come, and what moves through it.

using Game.Art;

namespace Game.Rendering;

public sealed partial class StarPool
{
    const int Cell = DeepWater.Cell;

    // Something that goes in at a moment to come.
    struct Touch
    {
        public double At;
        public float X, Y, How, Wide;
    }

    readonly Touch[] waits = new Touch[128];
    int nextWait;
    DeepWater? sheet;
    double steppedTo = double.NaN;

    /// <summary>Goes up each time it has moved, and so is to be painted again.</summary>
    public int Moment { get; private set; }

    /// <summary>Pushes the water down at a place in the world's art pixels (up, below 0), softly: how deep, and over how many of them.</summary>
    public void Press(double x, double y, double how, double wide) => sheet?.Press(x - Left, y - Top, how, wide);

    /// <summary>Something goes in at a moment of the game's clock.</summary>
    public void Drop(double at, double x, double y, double how, double wide)
    {
        waits[nextWait] = new Touch { At = at, X = (float)x, Y = (float)y, How = (float)how, Wide = (float)wide };
        nextWait = (nextWait + 1) % waits.Length;
    }

    /// <summary>Something moves through it, from one place to another: water is pushed up before it and falls in behind, which is all a wake is made of. How deep it lies in the water, and how broad it is.</summary>
    public void Plough(double fromX, double fromY, double toX, double toY, double how, double wide)
    {
        double dx = toX - fromX, dy = toY - fromY, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 0.01) return;
        (dx, dy) = (dx / far * wide * 0.8, dy / far * wide * 0.8);
        Press(toX + dx, toY + dy, -how * far, wide);
        Press(toX - dx, toY - dy, how * far, wide);
    }

    /// <summary>Moves it on to a moment of the game's clock. True if it moved, and is to be painted again.</summary>
    public bool Step(double clock)
    {
        if (double.IsNaN(steppedTo) || clock - steppedTo is > 1 or < 0) steppedTo = clock - 1 / DeepWater.Rate;
        bool moved = false;
        while (clock - steppedTo >= 1 / DeepWater.Rate - 1e-6)
        {
            steppedTo += 1 / DeepWater.Rate;
            for (int k = 0; k < waits.Length; k++)
                if (waits[k].How != 0 && waits[k].At <= steppedTo)
                {
                    Press(waits[k].X, waits[k].Y, waits[k].How, waits[k].Wide);
                    waits[k].How = 0;
                }
            sheet?.Run();
            moved = true;
        }
        if (moved) Moment++;
        return moved;
    }
}
