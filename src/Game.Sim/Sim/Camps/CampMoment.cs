// What there is to be seen and heard in a camp (Camps.cs; decisions 0216 and 0258).

namespace Game.Sim;

public enum CampMoment
{
    /// <summary>One of them has noticed the player: the number is the creature's.</summary>
    Notices,

    /// <summary>One of them wakes, and gets up: likewise.</summary>
    Wakes,

    /// <summary>The bell is rung.</summary>
    Rings,

    /// <summary>One of them has taken coins from the player: how many.</summary>
    Snatches,

    /// <summary>The last of them has fallen; and, a little later, their fire goes out.</summary>
    Beaten, FireDies,

    /// <summary>The last tent or hut is down: the camp is no more. The number is whose it was (CampFolk).</summary>
    TornDown,

    /// <summary>The cage is opened: 1 for somebody who has something to say, 2 for something that has not. And whoever was in it has gone.</summary>
    CageOpens, FreedGoes,

    /// <summary>What was in the cage runs into one of them.</summary>
    Tramples,

    /// <summary>One comes out of its hut because it is loud; the chief does, and lets everybody know; and one comes down from the tower (decision 0258). The number is the creature's.</summary>
    ComesOut, Roars, Tumbles,
}
