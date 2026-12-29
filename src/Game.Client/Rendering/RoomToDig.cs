// How much room there is for somebody who digs to a side (decision 0201; Scene.Player.Room.cs works it out), which says how their stroke goes (Scene.DigAt).

namespace Game.Rendering;

public enum RoomToDig
{
    /// <summary>No rock near them: a whole swing.</summary>
    Plenty,

    /// <summary>Rock close before them: from behind the head over it, until the tip meets the rock.</summary>
    Close,

    /// <summary>And rock close behind them too, as in a shaft a tile broad: from upright over the head.</summary>
    Tight,
}
