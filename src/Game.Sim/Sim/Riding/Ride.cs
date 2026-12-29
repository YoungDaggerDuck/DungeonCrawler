// A cart that is moving (decision 0214; Riding.cs moves it): the tile it is on, by which side it came in and by which it goes out, how far it has come through it, and how fast it goes. There is one at the most.

namespace Game.Sim;

public sealed record Ride
{
    /// <summary>Its tile.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>The way it goes as it comes onto that tile, and as it leaves it (Rails.Ways); the same where the rail is straight. Where the rail ends, it leaves as it came.</summary>
    public required int In { get; init; }
    public required int Out { get; init; }

    /// <summary>How far it has come over its tile, and how fast it goes, in art pixels and art pixels a second; never less than nothing.</summary>
    public double Along { get; init; } = World16 / 2;
    public double Speed { get; init; }

    /// <summary>True while the player is in it; true once it has run into the end of its rails, until whoever is in it pushes off; and for how long it has been going, in seconds.</summary>
    public bool Ridden { get; init; }
    public bool Stands { get; init; }
    public double For { get; init; }

    const double World16 = Worlds.World.TS;

    /// <summary>How long its way over the tile is: straight across, or a quarter round a corner.</summary>
    public double Long => In == Out ? World16 : Math.PI / 4 * World16;

    /// <summary>Where its middle is, in the world's art pixels, and which way it faces there.</summary>
    public (double X, double Y, double DX, double DY) Place
    {
        get
        {
            (int ix, int iy) = Rails.Ways[In];
            (int ox, int oy) = Rails.Ways[Out];
            double half = World16 / 2, mx = X * World16 + half, my = Y * World16 + half;
            if (In == Out) return (mx + ix * (Along - half), my + iy * (Along - half), ix, iy);
            // Round the corner between the side it came in by and the one it leaves by: from that corner's middle, a quarter of a turn.
            double cx = mx - ix * half + ox * half, cy = my - iy * half + oy * half, a = Along / half;
            double fx = -ox * Math.Cos(a) + ix * Math.Sin(a), fy = -oy * Math.Cos(a) + iy * Math.Sin(a);
            return (cx + fx * half, cy + fy * half, ox * Math.Sin(a) + ix * Math.Cos(a), oy * Math.Sin(a) + iy * Math.Cos(a));
        }
    }
}
