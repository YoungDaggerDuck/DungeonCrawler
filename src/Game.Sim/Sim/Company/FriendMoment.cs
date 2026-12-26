// What is to be seen for a moment of whoever walks with the player (Company.Told): the client shows each in its own way. Nothing of it is kept.

namespace Game.Sim;

public enum FriendMoment
{
    /// <summary>They have caught up, out of nowhere; they set out home.</summary>
    Appears, Goes,

    /// <summary>They have healed the player; or themselves got up again.</summary>
    Heals,

    /// <summary>Fists came down on the ground; a spell went off, and was flowers.</summary>
    Slams, Flowers,
}
