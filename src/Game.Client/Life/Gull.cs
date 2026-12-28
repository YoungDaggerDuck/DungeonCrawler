// A gull of the shore, as it is just now (decision 0168; Gulls.cs has what it does).

namespace Game.Life;

public enum GullState
{
    /// <summary>On its feet: on top of a rock, or on the sand; walking on the sand; on the wing with nowhere to be; on its way down to a place; gone.</summary>
    Sits,
    Walks,
    Soars,
    Lands,
    Gone,
}

public sealed class Gull
{
    public required int Id { get; init; }

    /// <summary>The place on the ground it is over, in art pixels, and how high over it.</summary>
    public required double X { get; set; }
    public required double Y { get; set; }
    public double H { get; set; }

    public GullState State { get; set; }

    /// <summary>How long it has done that, and how long it means to, in seconds.</summary>
    public double For { get; set; }
    public double Until { get; set; }

    /// <summary>On its feet: which way it faces, what it is seen doing (GullArt), and for how much longer; and what it sits on, by its tile, or nothing while it stands on the sand.</summary>
    public bool West { get; set; }
    public int Look { get; set; }
    public double LookLeft { get; set; }
    public (int X, int Y)? Rock { get; set; }

    /// <summary>On the wing: the way it goes, as an angle, how fast, in pixels a second, how high it means to be, how far its wings are through a beat, and for how much longer it beats them.</summary>
    public double Turn { get; set; }
    public double Fast { get; set; }
    public double Aloft { get; set; }
    public double Beat { get; set; }
    public double Beats { get; set; }

    /// <summary>What it soars about, and which way round; and where it means to come down, how high that is over the ground, and on which rock.</summary>
    public double AboutX { get; set; }
    public double AboutY { get; set; }
    public double Broad { get; set; }
    public int Round { get; set; } = 1;
    public double ToX { get; set; }
    public double ToY { get; set; }
    public double ToH { get; set; }
    public (int X, int Y)? ToRock { get; set; }

    /// <summary>How near it lets somebody come, in tiles: its own.</summary>
    public double Bold { get; set; }
}
