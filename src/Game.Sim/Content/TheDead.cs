// Who is dead (decision 0284): the bones, those in linen, the drowned, an old miner, the keeper of a lantern, and the ghosts. They take whoever wears a burial mask for one of theirs, and no poison does anything to them.

namespace Game.Content;

public static class TheDead
{
    static readonly string[] names =
        ["rattler", "candlebones", "old-guard", "bone-archer", "hexbones", "shroud", "drowned", "dead-miner", "lantern-keeper", "ghost", "little-ghost", "sleepwalker", "grey-lady", "gravedigger"];

    static readonly bool[] dead = [.. Creatures.All.Select(static c => names.Contains(c.Name))];

    public static bool Has(ushort creature) => dead[creature];

    /// <summary>Their names, for whoever checks that there are such creatures.</summary>
    public static ReadOnlySpan<string> Names => names;
}
