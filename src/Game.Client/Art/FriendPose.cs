// What somebody who walks with the player is seen doing in a fight (decision 0148; FriendPictures.cs has each from four sides, drawn by tools/mockups/export_friends.py). All else they do is among the people's pictures (FolkAct.cs).

namespace Game.Art;

public enum FriendPose
{
    /// <summary>A blow, a shot or a cast: drawn back, on its way, landing, and spent.</summary>
    Blow0, Blow1, Blow2, Blow3,

    /// <summary>What they fight with in their hands, between two of them.</summary>
    Ready,

    /// <summary>Beaten, on the ground: their head down, and up again.</summary>
    Down, Down1,
}
