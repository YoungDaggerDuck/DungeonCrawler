// The table of creature kinds (engine guide §8.6). A new creature is a line here, its pictures in the client's
// art, and a file for any state that only it has.

namespace Game.Content;

public static class Creatures
{
    public const ushort None = 0;
    public const ushort Mossback = 1;
    public const ushort Cinderback = 2;
    public const ushort Motewing = 3;
    public const ushort Mudhop = 4;

    public static readonly CreatureKind[] All =
    [
        new() { Id = None, Name = "none", Title = "Nothing", Health = 0 },
        // The first creature: a beetle of the cave with moss on its shell. It notices, chases, rears up and bites.
        new() { Id = Mossback, Name = "mossback", Title = "Mossback", Health = 40, Speed = 44, Blow = "bite", Drops = "moss", DropsUpTo = 2 },
        // Cinderways' beetle: a mossback's shape with a shell of cinders, tougher and a little slower (decision 0049).
        new() { Id = Cinderback, Name = "cinderback", Title = "Cinderback", Figure = "mossback", Health = 60, Armour = 4, Speed = 38, Blow = "bite", Drops = "stone", DropsUpTo = 2 },
        // Critters of natural places (decision 0074): harmless, hostile to none and struck by none, keeping to their
        // grounds. The names are the owner's to change. A moth of the meadows and groves, which flies over water and
        // grass alike but keeps to the ground under the sky; and a small frog of the banks, which hops on silt and grass
        // and calls now and then (the client's soundscape hears it, Soundscape.Calls.cs).
        new() { Id = Motewing, Name = "motewing", Title = "Motewing", Family = "critter", Health = 1, Radius = 0.2, Speed = 40, Notices = 0,
            Critter = true, Flies = true, Keeps = ["sky-grass", "sky-petalfall"] },
        new() { Id = Mudhop, Name = "mudhop", Title = "Mudhop", Family = "critter", Health = 1, Radius = 0.25, Speed = 30, Notices = 0,
            Critter = true, Keeps = ["silt", "sky-silt", "grass", "sky-grass"], Call = "call.mudhop" },
    ];

    static readonly Dictionary<string, CreatureKind> byName = All.ToDictionary(k => k.Name);

    // By creature id, by tile id: whether it keeps to that ground; null for a creature that keeps to none (content naming
    // content, resolved once).
    static readonly bool[]?[] keeps = [.. All.Select(Resolve)];

    static bool[]? Resolve(CreatureKind kind)
    {
        if (kind.Keeps.Length == 0) return null;
        var on = new bool[Tiles.Count];
        foreach (string name in kind.Keeps)
        {
            if (Tiles.Named(name) is not { Layer: TileLayer.Ground } ground)
                throw new InvalidOperationException($"The creature '{kind.Name}' keeps to '{name}', which is no ground.");
            on[ground.Id] = true;
        }
        return on;
    }

    /// <summary>By tile id, the grounds a creature keeps to; null if it keeps to none (it goes anywhere).</summary>
    public static bool[]? KeepsTo(ushort id) => keeps[id];

    public static int Count => All.Length;

    public static CreatureKind Of(ushort id) => All[id];

    public static CreatureKind? Named(string name) => byName.GetValueOrDefault(name);
}
