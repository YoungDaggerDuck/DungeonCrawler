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
    public const ushort MossSlime = 13;
    public const ushort PuddleSlime = 14;
    public const ushort PetalSlime = 15;
    public const ushort SmallPetalSlime = 16;
    public const ushort EmberSlime = 17;
    public const ushort BoneSlime = 18;
    public const ushort PetalQueen = 19;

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
        // The slimes (decision 0114), the owner's five of the eight drawn. They go by hops, and each has a trick of its own. The
        // moss slime squats and leaps on the player.
        new() { Id = MossSlime, Name = "moss-slime", Title = "Moss slime", Family = "slime", Health = 28, Radius = 0.42, Speed = 38, Notices = 7,
            Hops = new(), Blow = "slam", StrikesWithin = 3, RestsFrom = 0.9, RestsTo = 2.2, Drops = "gel", DropsUpTo = 2 },
        // The puddle slime lies about as a puddle. It takes in whoever comes near, and is struck off from within.
        new() { Id = PuddleSlime, Name = "puddle-slime", Title = "Puddle slime", Family = "slime", Health = 50, Radius = 0.42, Speed = 34, Notices = 2.3,
            Hops = new(), Hides = true, Blow = "swallow", StrikesWithin = 2.3, RestsFrom = 1.6, RestsTo = 2.6, Drops = "gel", DropsUpTo = 2 },
        // The petal slime comes apart into two when it is killed; a blow each is enough for those.
        new() { Id = PetalSlime, Name = "petal-slime", Title = "Petal slime", Family = "slime", Health = 26, Radius = 0.42, Speed = 42, Notices = 6,
            Hops = new(), Blow = "slam", StrikesWithin = 2.6, RestsFrom = 1.2, RestsTo = 2.6, Drops = "gel", Splits = "small-petal-slime" },
        new() { Id = SmallPetalSlime, Name = "small-petal-slime", Title = "Small petal slime", Family = "slime", Health = 8, Radius = 0.32, Speed = 48, Notices = 8,
            Hops = new() { Squats = 0.14, Air = 0.28, Rests = 0.16 }, Blow = "small-slam", StrikesWithin = 1.9, RestsFrom = 0.8, RestsTo = 1.8, Drops = "bloom" },
        // The ember slime leaves fire where it lands. Near the player, it swells and blows itself up.
        new() { Id = EmberSlime, Name = "ember-slime", Title = "Ember slime", Family = "slime", Health = 40, Armour = 2, Radius = 0.42, Speed = 40, Notices = 8,
            Hops = new(), Burns = true, Blow = "blast", StrikesWithin = 1.4, Drops = "ember", DropsUpTo = 2 },
        // The bone slime spits its own skull, and is blind until it comes home.
        new() { Id = BoneSlime, Name = "bone-slime", Title = "Bone slime", Family = "slime", Health = 46, Armour = 2, Radius = 0.42, Speed = 32, Notices = 9,
            Hops = new(), Shoots = "skull", ShootsWithin = 6, RestsFrom = 1.2, RestsTo = 2.2, Drops = "gel", DropsUpTo = 3 },
        // The queen of the petal slimes (decision 0158): there is one, in a glade, for whoever is after the petal she wears (Herbal.Beasts.cs). She is far larger, leaps far and lands hard, and sheds two of her small ones with each quarter of her that is struck off.
        new() { Id = PetalQueen, Name = "petal-queen", Title = "Queen of the petal slimes", Plural = "Queens of the petal slimes", Figure = "petal-slime", Family = "slime", Health = 260, Armour = 2, Radius = 0.8, Speed = 58, Notices = 8,
            Hops = new() { Squats = 0.34, Air = 0.52, Rests = 0.40 }, Blow = "queen-slam", StrikesWithin = 4.2, RestsFrom = 0.9, RestsTo = 1.7, Drops = "gel", DropsUpTo = 6, Sheds = "small-petal-slime" },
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
