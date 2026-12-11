// What became of asking for a chunk put away to be brought back (Keeping.BringBack, IChunkKeeper).

namespace Game.Sim;

public enum Brought
{
    /// <summary>It was kept, and is in the world again as it was left.</summary>
    Back,

    /// <summary>None is kept for that place: it was never made, or what was kept could not be read. It may be made.</summary>
    Never,

    /// <summary>One is kept there but cannot be read just now (its file is held by something else): it must not be made; ask again later.</summary>
    Later,
}
