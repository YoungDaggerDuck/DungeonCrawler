// The fight with the waking stone as it stands (Waking.cs; decision 0122): everything of it that decides what happens next, and so what a save holds and a hash mixes. While the stone sleeps there is none:
// it is tiles like any other. What the fight does to the world (slabs broken, moss grown, blocks up, torches spent) is in the tiles.

namespace Game.Sim;

public sealed class WakingState
{
    /// <summary>The tile it sleeps on, in the middle of the lock.</summary>
    public int HomeX, HomeY;

    /// <summary>How many times it has been freed before: it is a little quicker each time.</summary>
    public int Times;

    public StoneAct Act;

    /// <summary>Seconds in this act.</summary>
    public double For;

    /// <summary>Its foot, in art pixels, and how high over the floor it is.</summary>
    public double X, Y, Lift;

    /// <summary>Of a hop, or the last of a slide: where from, and where to.</summary>
    public double FromX, FromY, ToX, ToY;

    /// <summary>What it does when it has hopped to where it was going.</summary>
    public StoneAct After;

    /// <summary>What is left of its mask, of Waking.Pieces times Waking.PieceHolds.</summary>
    public double Mask = Waking.Pieces * Waking.PieceHolds;

    /// <summary>How many of the lock's signs are lit, as it stirs.</summary>
    public double Lit;

    /// <summary>How much of all light it has drunk, from 0 to 1.</summary>
    public double Dark;

    /// <summary>How many times it has struck since it last bowed, or how many waves it has sent.</summary>
    public int Turn;

    /// <summary>Which hand struck last.</summary>
    public int Hand;

    /// <summary>Seconds until it does the next thing.</summary>
    public double Rest;

    public StoneHand[] Hands = [new(), new()];

    public List<Swell> Swells = [];
    public List<Wave> Waves = [];

    /// <summary>Its foot a tick ago, for the client to draw it between ticks.</summary>
    public double PreviousX, PreviousY, PreviousLift;

    /// <summary>How many pieces of its mask have broken: 0 at first, 3 once it is free.</summary>
    public int Broken => Waking.Pieces - (int)Math.Ceiling(Mask / Waking.PieceHolds - 1e-9);
}
