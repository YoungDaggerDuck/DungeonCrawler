// What somebody who walks with the player is doing (Friend.cs; decision 0148).

namespace Game.Sim;

public enum FriendAct
{
    /// <summary>They walk where the player walks, and go for whatever comes for them.</summary>
    Follows,

    /// <summary>They strike, shoot or heal: Friend.For says how far it has come.</summary>
    Strikes,

    /// <summary>They have been beaten and sit on the ground, and nothing touches them; then they are on their feet again.</summary>
    Down, Rises,

    /// <summary>They stay where they are until they are fetched.</summary>
    Waits,

    /// <summary>Their time is up: they wave, and go back the way they came.</summary>
    Leaves,

    /// <summary>They sit with the player at the tavern, a guest as any other there until the player gets up (Tavern.Along.cs).</summary>
    Sits,
}
