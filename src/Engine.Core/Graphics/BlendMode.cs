// How what is drawn (s) joins what is there (d). Everything is premultiplied. The table of blend factors
// is in the engine guide §5.3; PixelCanvas works the same sums out on the CPU, and Renderer2D sets them as
// the GPU's blend state.

namespace Engine.Graphics;

public enum BlendMode
{
    /// <summary>s + d(1 − sa): the usual way.</summary>
    SourceOver,

    /// <summary>s + d: light adding to light.</summary>
    Lighter,

    /// <summary>s(1 − da) + d: draws behind what is there.</summary>
    DestinationOver,

    /// <summary>s·da + d(1 − sa): draws only on what is there.</summary>
    SourceAtop,

    /// <summary>s·da: keeps what is drawn only where something was.</summary>
    SourceIn,

    /// <summary>s: replaces.</summary>
    Copy,

    /// <summary>d(1 − sa): cuts what is drawn out of what is there.</summary>
    DestinationOut,

    /// <summary>s·d, keeping d's alpha: light falling on what is there.</summary>
    Multiply,

    /// <summary>2s·d, keeping d's alpha: light that can be more than what is there was painted for, twice as much at the most.</summary>
    Overlight,
}
