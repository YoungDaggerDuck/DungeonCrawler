// How a draw on the GPU uses the depth buffer (engine guide §5.3). The mode is part of a batch's state, like
// the blend. The CPU canvas has no depth.

namespace Engine.Graphics;

public enum DepthMode
{
    /// <summary>No test and no write: the ground, what lies on it, light, the interface. Drawn in order.</summary>
    Off,

    /// <summary>Tests and writes, and every pixel is opaque or absent: everything that stands.</summary>
    Cut,

    /// <summary>Tests but does not write: what is see-through, and glow. Drawn afterwards.</summary>
    Read,
}
