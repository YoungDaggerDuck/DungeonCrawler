// How a blow is struck (decision 0196): the way what is in the hand goes, which is also how it is seen. A line of Blows.cs names one; Game.Sim's Fighting asks only how far it reaches.

namespace Game.Content;

public enum BlowStroke
{
    /// <summary>Round before whoever strikes, from one side to the other: a sword's.</summary>
    Sweep,

    /// <summary>Down on what is before them, struck as it begins and lifted again while it goes on: a pick's, an axe's.</summary>
    Chop,

    /// <summary>Lifted over the head first, for as long as it takes to land, and then down with all its weight: a hammer's.</summary>
    Slam,

    /// <summary>Straight out to where they aim and back, close by: a dagger's.</summary>
    Stab,

    /// <summary>The same, as far as a shaft is long: a spear's.</summary>
    Thrust,

    /// <summary>Flung out as long as it is, and back: a lash's (decision 0283).</summary>
    Lash,

    /// <summary>A sword's, whichever way they aim (decision 0244): round before them from their right, from their left, straight out with a step in, down over the head with both hands, and all the way round, turning on the spot.</summary>
    Cut, Back, Lunge, Smash, Round,
}
