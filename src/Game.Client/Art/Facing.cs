// The three ways a figure or a creature is drawn (engine guide §6): towards the camera, sideways and away.
// The sideways one is drawn facing east and mirrored for the west.

namespace Game.Art;

public enum Facing
{
    /// <summary>Towards the camera: walking south.</summary>
    Front,

    /// <summary>Sideways: drawn walking east, mirrored for west.</summary>
    Side,

    /// <summary>Away from the camera: walking north.</summary>
    Back,
}
