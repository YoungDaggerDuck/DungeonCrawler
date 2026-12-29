// Where a thing is worn (ItemKind.Wear): the gear slots above the inventory (Game.Sim's Bag) take only what is
// worn there. Enchantments have slots of their own, empty until there are enchantments to put in them.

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

    /// <summary>An enchantment laid on what is worn. None exist yet.</summary>
    Enchantment,

    /// <summary>A ring (decision 0205). Two may be worn.</summary>
    Ring,
}
