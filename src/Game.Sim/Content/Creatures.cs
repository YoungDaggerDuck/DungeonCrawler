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
    public const ushort Fawn = 5;
    public const ushort Fox = 6;
    public const ushort Rabbit = 7;
    public const ushort WhiteRabbit = 8;
    public const ushort Bluebird = 9;
    public const ushort Butterfly = 10;
    public const ushort LeafCreature = 11;
    public const ushort Turkey = 12;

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
        // The meadow's animals (decision 0083), after the owner's pictures: critters as the two above are, keeping to
        // the grass under the sky. All but the butterfly are shy: they take flight when the player comes near, faster
        // than a player walks. A fawn stands long and trots off; a fox wanders more and slips off sooner; a rabbit
        // bolts, and some are white; a bluebird hops and pecks, and flies up; a butterfly flits and is never still.
        new() { Id = Fawn, Name = "fawn", Title = "Fawn", Family = "critter", Health = 1, Radius = 0.35, Speed = 40, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 3, FleeFor = 1.4, FleeSpeed = 92, Restless = 0.35 },
        new() { Id = Fox, Name = "fox", Title = "Fox", Plural = "Foxes", Family = "critter", Health = 1, Radius = 0.3, Speed = 48, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 4, FleeFor = 1.6, FleeSpeed = 96, Restless = 0.6 },
        new() { Id = Rabbit, Name = "rabbit", Title = "Rabbit", Family = "critter", Health = 1, Radius = 0.25, Speed = 40, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 2.5, FleeFor = 1.0, FleeSpeed = 100, Restless = 0.4 },
        new() { Id = WhiteRabbit, Name = "white-rabbit", Title = "White rabbit", Figure = "rabbit", Family = "critter", Health = 1, Radius = 0.25, Speed = 40, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 2.5, FleeFor = 1.0, FleeSpeed = 100, Restless = 0.4 },
        new() { Id = Bluebird, Name = "bluebird", Title = "Bluebird", Family = "critter", Health = 1, Radius = 0.2, Speed = 30, Notices = 0,
            Critter = true, Flies = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 2.5, FleeFor = 1.2, FleeSpeed = 120, Restless = 0.3 },
        new() { Id = Butterfly, Name = "butterfly", Title = "Butterfly", Plural = "Butterflies", Family = "critter", Health = 1, Radius = 0.2, Speed = 44, Notices = 0,
            Critter = true, Flies = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Restless = 0.85 },
        // The little creature of leaves the owner drew (18 December): a shy thing of the meadow that wanders slowly and
        // stops often. Its name is a placeholder: the owner's to give.
        new() { Id = LeafCreature, Name = "leaf-creature", Title = "Leafling", Family = "critter", Health = 1, Radius = 0.3, Speed = 28, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 2.5, FleeFor = 1.2, FleeSpeed = 88, Restless = 0.3 },
        // The owner's licensed turkey (decision 0099, docs/art/licensed/03-turkey.png): it struts about the meadow slowly,
        // stops to fan its tail and gobble, and hurries off when the player comes close, not far.
        new() { Id = Turkey, Name = "turkey", Title = "Turkey", Family = "critter", Health = 1, Radius = 0.35, Speed = 24, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 2.2, FleeFor = 1.0, FleeSpeed = 70, Restless = 0.45 },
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
