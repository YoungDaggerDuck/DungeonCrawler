// Glow (GlowStore): the player's second store, shown under the hearts as droplets (decision 0033). It fills back by itself;
// the wands spend it (decision 0124). Its numbers are here, and so is its name, said once: the
// owner may rename it, and the console's command and every word shown follow from this file.

namespace Game.Content;

public static class GlowStore
{
    /// <summary>What the player is shown, and (in lower case) the console's command for it.</summary>
    public const string Name = "Glow";

    /// <summary>A full store, and how much comes back a second: from empty, full again in 32 s, so that a wand is there to be used and not saved up for. By feel.</summary>
    public const double Most = 40, RefillPerSecond = 1.25;

    /// <summary>How much one droplet shows.</summary>
    public const double PerDroplet = 4;
}
