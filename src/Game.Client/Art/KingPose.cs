// How the Stranger can be seen in his second form (decision 0152): the order is that of POSES in tools/mockups/export_king.py, which draws them from four sides.

namespace Game.Art;

public enum KingPose
{
    /// <summary>In the air, four wings going.</summary>
    Hover0, Hover1, Hover2, Hover3,

    /// <summary>His wings about him; and all four of them out as he goes round. These two are seen from eight sides: the first of each from the south, the east, the north and the west, the second from half way between, the south first (Scene.Whirled).</summary>
    Wind0, Wind1, Whirl0, Whirl1,

    /// <summary>He does not know which way is up.</summary>
    Reel0, Reel1,

    /// <summary>The tip of one wing on the floor before him, as he flies.</summary>
    Write0, Write1,

    /// <summary>All of them up.</summary>
    Burst,

    /// <summary>As in his first form: drawn back, thrown forward, spent; feathers drawn and let go; on the floor.</summary>
    Sweep0, Sweep1, Sweep2, Throw0, Throw1, Dazed0, Dazed1,
}
