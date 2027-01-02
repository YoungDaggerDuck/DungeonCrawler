// Where a thing is worn (ItemKind.Wear): the gear slots above the inventory (Game.Sim's Bag) take only what is
// worn there. Artifacts have slots of their own, empty until there are any (decision 0250).

namespace Game.Content;

public enum Wear
{
    /// <summary>Not worn: carried only.</summary>
    None,
    Head,
    Body,
    Legs,

    /// <summary>A small thing worn for what it gives: a charm. Four may be worn (decision 0211).</summary>
    Trinket,

    /// <summary>An artifact: something rare with one great power of its own. None exist yet. (Until 31 December 2026 these two slots were for enchantments; the owner that day: "I want enchantments to be on items themselves! So maybe those are artifacts - let's call it that!")</summary>
    Artifact,

    /// <summary>A ring (decision 0205). Two may be worn.</summary>
    Ring,
}
