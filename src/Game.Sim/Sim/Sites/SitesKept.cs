// What the sites have under way, for a save (Sites.cs; decision 0213): fire poppies that have been brushed and are about to spit, each with the tick it does; how stirred up the bees are, in seconds until they forget; and for how long the player has been in a warm spring since it last gave them a heart.

namespace Game.Sim;

public sealed record SitesKept(IReadOnlyList<(int X, int Y, long At)> Fuses, double Stirred, double WadesFor)
{
    public static readonly SitesKept None = new([], 0, 0);

    public bool IsNone => Fuses.Count == 0 && Stirred <= 0 && WadesFor <= 0;
}
