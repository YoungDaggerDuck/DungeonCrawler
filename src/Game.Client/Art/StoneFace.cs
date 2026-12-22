// The waking stone's faces (StoneArt.cs): its mask whole, cracked or half gone, and then its own face; and how it looks out of them.

namespace Game.Art;

public enum StoneFace
{
    /// <summary>Asleep: the mask whole, its eyes dark.</summary>
    Asleep,

    /// <summary>The mask whole: its eyes a quiet blue-green, shut for a blink, or angry.</summary>
    Calm,
    Shut,
    Cross,

    /// <summary>The mask cracked across: angry, or shut for a blink.</summary>
    CrackedCross,
    CrackedShut,

    /// <summary>Half the mask gone.</summary>
    HalfCross,
    HalfShut,

    /// <summary>Free: its own face, glad, or asleep.</summary>
    Free,
    FreeShut,
}
