// One of the waking stone's two hands, as it stands (Waking.Hands.cs; decision 0122): saved and hashed with the rest of the fight.

namespace Game.Sim;

public sealed class StoneHand
{
    public HandAct Act;

    /// <summary>Seconds in this act.</summary>
    public double For;

    /// <summary>Its place on the floor, or the place it is over, in art pixels: the middle of its foot. And how high over that it is.</summary>
    public double X, Y, Up;

    /// <summary>Where it set out from.</summary>
    public double FromX, FromY, FromUp;

    /// <summary>The tile it is after, once it has chosen (Aims and after).</summary>
    public int TileX, TileY;

    /// <summary>What is left of the stone cuff on it; 0 once it is broken off.</summary>
    public double Cuff = Waking.CuffHolds;

    /// <summary>How many times it still falls in this turn: a hand whose fellow is free falls twice.</summary>
    public int Again;

    /// <summary>A tick ago, for the client to draw it between ticks.</summary>
    public double PreviousX, PreviousY, PreviousUp;
}
