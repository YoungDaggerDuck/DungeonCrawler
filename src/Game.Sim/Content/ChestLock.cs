// What keeps a chest shut that nobody has opened (FoundChests.cs; decision 0212; the owner, 29 December 2026: "some can require keys, some open at night etc. But dont feel like every chest should be a puzzle! Most are just fine, and some rarer ones can be!").

namespace Game.Content;

public enum ChestLock
{
    /// <summary>Nothing: it opens.</summary>
    None,

    /// <summary>A lock: whoever leads those it belongs to has the key (Items.RavenKey), which stays in it.</summary>
    Key,

    /// <summary>It opens by night. Its moon is lit then.</summary>
    Night,

    /// <summary>A slow lock, turned a bit at a time while something comes up from behind (the watchers', Game.Sim's Watchers.cs).</summary>
    Turns,
}
