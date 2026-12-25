// How the Stranger can be seen in the fight (decision 0149): the order is that of POSES in tools/mockups/export_stranger.py, which draws them from four sides.

namespace Game.Art;

public enum StrangerPose
{
    /// <summary>Up from his table, his hood falling back, and his sleeves are wings.</summary>
    Rise0, Rise1, Rise2, Rise3,

    /// <summary>Off the floor, his wings going.</summary>
    Hover0, Hover1, Hover2, Hover3,

    /// <summary>His wings drawn back and up; thrown forward; and nothing left in them.</summary>
    Sweep0, Sweep1, Sweep2,

    /// <summary>He draws feathers; and has let them go.</summary>
    Throw0, Throw1,

    /// <summary>His wings about him.</summary>
    Fold,

    /// <summary>On the floor, his head going round.</summary>
    Dazed0, Dazed1,
}
