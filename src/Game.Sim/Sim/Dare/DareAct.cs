// What the Stranger is doing once somebody has sat down across from him (Dare.cs; decision 0149). Each has its seconds counted in DareState.For, and the client draws him by them. Saved by its name.

namespace Game.Sim;

public enum DareAct : byte
{
    /// <summary>He has looked up, and the candles turn blue, one after the other, from his table outwards. Whoever gets up again before he has made up his mind has only been looked at.</summary>
    Stares,

    /// <summary>He gets up, and goes on getting up, opens his wings and throws whoever sat there off their chair.</summary>
    Rises,

    /// <summary>In the air a little way from whoever he is after, between two tricks.</summary>
    Hovers,

    /// <summary>His wings drawn back, turned to them; then through where they stood; and then there is nothing left in his wings for a moment.</summary>
    Draws, Sweeps, Spent,

    /// <summary>He glides back and draws feathers; lets them go; and hangs there until they have come home to him.</summary>
    Aims, Looses, Waits,

    /// <summary>His wings go up; and down, and everything near him is blown away.</summary>
    Gathers, Beats,

    /// <summary>His wings close about him, and he is ravens. One of them has his eyes.</summary>
    Folds, Flocks,

    /// <summary>That one was struck: they all tumble together to where it was, and he sits on the floor and does not know which way is up.</summary>
    Falls, Dazed,

    /// <summary>Nobody has found him out: they come together again, and he is as he was.</summary>
    Mends,

    /// <summary>He has had enough, and sits down where he is.</summary>
    Yields,

    /// <summary>He goes back to his chair, as ravens: beaten, or because there is nobody left to go for.</summary>
    Leaves,
}
