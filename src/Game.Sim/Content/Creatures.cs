// The table of creature kinds (engine guide §8.6). A new creature is a line here, its pictures in the client's
// art, and a file for any state that only it has.

namespace Game.Content;

public static class Creatures
{
    public const ushort None = 0;
    public const ushort Mossback = 1;

    public static readonly CreatureKind[] All =
    [
        new() { Id = None, Name = "none", Title = "Nothing", Health = 0 },
        // The first creature: a beetle of the cave with moss on its shell. It notices, chases, rears up and bites.
        new() { Id = Mossback, Name = "mossback", Title = "Mossback", Health = 40, Speed = 44, Blow = "bite", Drops = "moss", DropsUpTo = 2 },
    ];

    static readonly Dictionary<string, CreatureKind> byName = All.ToDictionary(k => k.Name);

    public static int Count => All.Length;

    public static CreatureKind Of(ushort id) => All[id];

    public static CreatureKind? Named(string name) => byName.GetValueOrDefault(name);
}
