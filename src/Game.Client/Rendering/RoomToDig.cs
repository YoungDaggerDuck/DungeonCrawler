// How much room there is for somebody who digs (decisions 0201 and 0248; Scene.Player.Room.cs works it out), which says how their stroke goes (Scene.StrokeAt).

namespace Game.Rendering;

public enum RoomToDig
{
    /// <summary>No rock near them: a whole swing.</summary>
    Plenty,

    /// <summary>Rock before them at the end of an arm: from behind the head over it, until the tip meets the rock.</summary>
    Close,

    /// <summary>And rock close behind them too: from upright over the head.</summary>
    Tight,

    /// <summary>Rock right before them, nearer than an arm is long: down close before the chest. Up and down the screen, rock right beside the hand that digs, which is held nearer to the middle.</summary>
    Against,

    /// <summary>And rock close behind them too, as in a shaft a tile broad: from upright over the head.</summary>
    Wedged,
}
