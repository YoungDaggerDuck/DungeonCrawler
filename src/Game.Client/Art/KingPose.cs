// How the Stranger can be seen in his second form (decision 0152): the order is that of POSES in tools/mockups/export_king.py, which draws them from four sides.

namespace Game.Art;

public enum KingPose
{
    /// <summary>In the air, four wings going, the quill at his side.</summary>
    Hover0, Hover1, Hover2, Hover3,

    /// <summary>The quill over his shoulder; before him; out to his right hand's other side; and out to his right hand's.</summary>
    Reap0, Reap1, Reap2, Reap3,

    /// <summary>Its nib to the floor, as he flies.</summary>
    Write0, Write1,

    /// <summary>His wings about him; and all of them up, and the quill.</summary>
    Fold, Burst,

    /// <summary>As in his first form: drawn back, thrown forward, spent; feathers drawn and let go; on the floor.</summary>
    Sweep0, Sweep1, Sweep2, Throw0, Throw1, Dazed0, Dazed1,
}
