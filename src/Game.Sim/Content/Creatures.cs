// The table of creature kinds (engine guide §8.6). A new creature is a line here, its pictures in the client's
// art, and a file for any state that only it has.

namespace Game.Content;

public static partial class Creatures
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
    public const ushort Stoneback = 20;
    public const ushort Plateback = 21;
    public const ushort Hornback = 22;
    public const ushort Slagback = 23;
    public const ushort Emberback = 24;
    public const ushort Scorchback = 25;
    public const ushort LampSnail = 26;

    /// <summary>The gem beetles, one of each colour (Hues.cs), one number after another from this.</summary>
    public const ushort GemBeetleFirst = 27;

    /// <summary>A chest with legs (decision 0212).</summary>
    public const ushort LeggedChest = GemBeetleFirst + 4;

    /// <summary>What lives at the sites (decision 0213): bees out of a hive, all of them together, and a lump of iron that is none.</summary>
    public const ushort Bees = LeggedChest + 1, Oreback = LeggedChest + 2;

    /// <summary>The raven thieves (decision 0216), who live in camps: a thief, one with a bow, a brute, and their captain.</summary>
    public const ushort RavenThief = Oreback + 1, RavenBowman = Oreback + 2, RavenBrute = Oreback + 3, RavenCaptain = Oreback + 4;

    /// <summary>A small slime, off a large one that ate a chest (Game.Sim's Gulps, decision 0218).</summary>
    public const ushort Slimelet = RavenCaptain + 1;

    /// <summary>True for one of the raven thieves.</summary>
    public static bool IsRook(ushort kind) => kind is >= RavenThief and <= RavenCaptain;

    /// <summary>True for a gem beetle, of whatever colour.</summary>
    public static bool IsGemBeetle(ushort kind) => kind >= GemBeetleFirst && kind < GemBeetleFirst + Hues.Count;

    public static readonly CreatureKind[] All =
    [
        new() { Id = None, Name = "none", Title = "Nothing", Health = 0 },
        // The backs (decision 0170, the owner's four of the four drawn): beasts that carry a piece of their land about on them, four in Mossdeep here and their four cousins of the Cinderways further down. The mossback was the first
        // creature there was: it notices, chases, rears up and bites.
        new() { Id = Mossback, Name = "mossback", Title = "Mossback", Health = 55, Radius = 0.5, Speed = 44, KeepsOff = 1.05, Manner = Manners.Mossback, Blow = "bite", StrikesWithin = 3.6, RestsFrom = 0.4, RestsTo = 1.9, Drops = "moss", DropsUpTo = 2 },
        // Its cousin of the Cinderways, tougher and a little slower (decision 0049).
        new() { Id = Cinderback, Name = "cinderback", Title = "Cinderback", Health = 75, Armour = 4, Radius = 0.5, Speed = 38, KeepsOff = 1.05, Manner = Manners.Cinderback, Blow = "bite", StrikesWithin = 3.5, RestsFrom = 0.6, RestsTo = 1.6, Drops = "stone", DropsUpTo = 2 },
        // Critters of natural places (decision 0074): harmless, hostile to none and struck by none, keeping to their
        // grounds. The names are the owner's to change. A moth of the meadows and groves, which flies over water and
        // grass alike but keeps to the ground under the sky; and a small frog of the banks, which hops on silt and grass
        // and calls now and then (the client's soundscape hears it, Soundscape.Calls.cs).
        new() { Id = Motewing, Name = "motewing", Title = "Motewing", Family = "critter", Health = 1, Radius = 0.2, Speed = 40, Notices = 0,
            Critter = true, Flies = true, Keeps = ["sky-grass", "sky-petalfall", "silver-grass", "black-sand"] },
        new() { Id = Mudhop, Name = "mudhop", Title = "Mudhop", Family = "critter", Health = 1, Radius = 0.25, Speed = 30, Notices = 0,
            Critter = true, Keeps = ["silt", "sky-silt", "grass", "sky-grass", "black-sand"], Call = "call.mudhop" },
        // The meadow's animals (decision 0083), after the owner's pictures: critters as the two above are, keeping to
        // the grass under the sky. All but the butterfly are shy: they take flight when the player comes near, faster
        // than a player walks. A fawn stands long and trots off; a fox wanders more and slips off sooner; a rabbit
        // bolts, and some are white; a bluebird hops and pecks, and flies up; a butterfly flits and is never still.
        new() { Id = Fawn, Name = "fawn", Title = "Fawn", Family = "critter", Health = 1, Radius = 0.35, Speed = 40, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 3, FleeFor = 1.4, FleeSpeed = 92, Restless = 0.35 },
        new() { Id = Fox, Name = "fox", Title = "Fox", Plural = "Foxes", Family = "critter", Health = 1, Radius = 0.3, Speed = 48, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth", "silver-grass"], Shy = 4, FleeFor = 1.6, FleeSpeed = 96, Restless = 0.6 },
        new() { Id = Rabbit, Name = "rabbit", Title = "Rabbit", Family = "critter", Health = 1, Radius = 0.25, Speed = 40, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 2.5, FleeFor = 1.0, FleeSpeed = 100, Restless = 0.4 },
        new() { Id = WhiteRabbit, Name = "white-rabbit", Title = "White rabbit", Figure = "rabbit", Family = "critter", Health = 1, Radius = 0.25, Speed = 40, Notices = 0,
            Critter = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth", "silver-grass"], Shy = 2.5, FleeFor = 1.0, FleeSpeed = 100, Restless = 0.4 },
        new() { Id = Bluebird, Name = "bluebird", Title = "Bluebird", Family = "critter", Health = 1, Radius = 0.2, Speed = 30, Notices = 0,
            Critter = true, Flies = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth"], Shy = 2.5, FleeFor = 1.2, FleeSpeed = 120, Restless = 0.3 },
        // (From flower to flower since decision 0270, and one coat of several: Creatures.Small.cs.)
        new() { Id = Butterfly, Name = "butterfly", Title = "Sun butterfly", Plural = "Sun butterflies", Family = "critter", Health = 1, Radius = 0.2, Speed = 78, Notices = 0,
            Critter = true, Flies = true, Keeps = ["sky-grass", "sky-dark-grass", "sky-earth", "sky-petalfall", "grove-grass", "grove-dark-grass"], Fancies = Fancy.Flowers, Golden = "butterfly-gold" },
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
        new() { Id = MossSlime, Name = "moss-slime", Title = "Moss slime", Family = "slime", Health = 42, Radius = 0.42, Speed = 38, Notices = 7,
            Hops = new(), Manner = Manners.MossSlime, Blow = "slam", StrikesWithin = 4.0, RestsFrom = 0.4, RestsTo = 2.0, Drops = "gel", DropsUpTo = 2 },
        // The puddle slime lies about as a puddle. It takes in whoever comes near, and is struck off from within.
        new() { Id = PuddleSlime, Name = "puddle-slime", Title = "Puddle slime", Family = "slime", Health = 50, Radius = 0.42, Speed = 34, Notices = 2.3,
            Hops = new(), Manner = Manners.PuddleSlime, Hides = true, Blow = "swallow", StrikesWithin = 2.3, RestsFrom = 1.6, RestsTo = 2.6, Drops = "gel", DropsUpTo = 2 },
        // The petal slime comes apart into two when it is killed; a blow each is enough for those.
        new() { Id = PetalSlime, Name = "petal-slime", Title = "Petal slime", Family = "slime", Health = 36, Radius = 0.42, Speed = 42, Notices = 7,
            Hops = new(), Manner = Manners.PetalSlime, Blow = "slam", StrikesWithin = 3.6, RestsFrom = 0.5, RestsTo = 1.4, Drops = "gel", Splits = "small-petal-slime" },
        new() { Id = SmallPetalSlime, Name = "small-petal-slime", Title = "Small petal slime", Family = "slime", Health = 8, Radius = 0.32, Speed = 48, Notices = 8,
            Hops = new() { Squats = 0.14, Air = 0.28, Rests = 0.16 }, Manner = Manners.SmallPetalSlime, Blow = "small-slam", StrikesWithin = 3.0, RestsFrom = 0.4, RestsTo = 1.4, Drops = "bloom" },
        // The ember slime leaves fire where it lands. Near the player, it swells and blows itself up.
        new() { Id = EmberSlime, Name = "ember-slime", Title = "Ember slime", Family = "slime", Health = 48, Armour = 2, Radius = 0.42, Speed = 40, Notices = 8,
            Hops = new(), Burns = true, Manner = Manners.EmberSlime, Blow = "blast", StrikesWithin = 1.8, Drops = "ember", DropsUpTo = 2 },
        // The bone slime spits its own skull, and is blind until it comes home.
        new() { Id = BoneSlime, Name = "bone-slime", Title = "Bone slime", Family = "slime", Health = 60, Armour = 2, Radius = 0.42, Speed = 32, Notices = 9,
            Hops = new(), Manner = Manners.BoneSlime, Shoots = "skull", ShootsWithin = 6.2, RestsFrom = 0.5, RestsTo = 1.4, Drops = "gel", DropsUpTo = 3 },
        // The queen of the petal slimes (decision 0158): there is one, in a glade, for whoever is after the petal she wears (Herbal.Beasts.cs). She is far larger, leaps far and lands hard, and sheds two of her small ones with each quarter of her that is struck off.
        new() { Id = PetalQueen, Name = "petal-queen", Boss = true, Title = "Queen of the petal slimes", Plural = "Queens of the petal slimes", Figure = "petal-slime", Family = "slime", Health = 260, Armour = 2, Radius = 0.8, Speed = 58, Notices = 8,
            Hops = new() { Squats = 0.34, Air = 0.52, Rests = 0.40 }, Blow = "queen-slam", StrikesWithin = 4.2, RestsFrom = 0.9, RestsTo = 1.7, Drops = "gel", DropsUpTo = 6, Sheds = "small-petal-slime" },
        // The other backs (decision 0170). The stoneback lies among the rocks and is taken for one, moss, glowcaps and all, until somebody is beside it; then it gets up. It is slow and hard, and nothing stops it once it has begun to bite.
        new() { Id = Stoneback, Name = "stoneback", Title = "Stoneback", Health = 75, Armour = 5, Radius = 0.5, Speed = 32, KeepsOff = 1.1, Manner = Manners.Stoneback, Notices = 2.6, Hides = true, Rises = 0.45, Wakes = "back.wakes", Steady = true,
            Blow = "maul", StrikesWithin = 2.5, RestsFrom = 0.8, RestsTo = 1.8, Drops = "stone", DropsUpTo = 4 },
        // The plateback is small and quick, and never alone (Spawns).
        new() { Id = Plateback, Name = "plateback", Title = "Plateback", Health = 28, Armour = 2, Radius = 0.42, Speed = 54, KeepsOff = 0.95, Notices = 9, Manner = Manners.Plateback, Blow = "nip", StrikesWithin = 3.8, RestsFrom = 0.7, RestsTo = 1.9, Drops = "moss" },
        // The hornback lowers its horn and runs at whoever it sees, straight on, until it meets them, or a wall. Then it has to get its breath back.
        new() { Id = Hornback, Name = "hornback", Title = "Hornback", Health = 115, Armour = 2, Radius = 0.5, Speed = 40, KeepsOff = 2.4, Notices = 9, Steady = true, Manner = Manners.Hornback, Blow = "ram", StrikesWithin = 6.5, RestsFrom = 0.5, RestsTo = 2.3, Drops = "moss", DropsUpTo = 4 },
        // And those three as the Cinderways have them: harder, slower, and full of fire. Where a scorchback has run, the ground burns.
        new() { Id = Slagback, Name = "slagback", Title = "Slagback", Health = 110, Armour = 8, Radius = 0.5, Speed = 28, KeepsOff = 1.1, Manner = Manners.Slagback, Notices = 2.6, Hides = true, Rises = 0.45, Wakes = "back.wakes", Steady = true,
            Blow = "maul", StrikesWithin = 2.5, RestsFrom = 0.8, RestsTo = 1.8, Drops = "stone", DropsUpTo = 5 },
        new() { Id = Emberback, Name = "emberback", Title = "Emberback", Health = 40, Armour = 4, Radius = 0.42, Speed = 51, KeepsOff = 0.95, Notices = 9, Manner = Manners.Emberback, Blow = "ember-nip", StrikesWithin = 3.6, RestsFrom = 0.6, RestsTo = 1.8, Drops = "ember" },
        new() { Id = Scorchback, Name = "scorchback", Title = "Scorchback", Health = 150, Armour = 5, Radius = 0.5, Speed = 38, KeepsOff = 2.4, Notices = 9, Steady = true, Manner = Manners.Scorchback, Blow = "scorch-ram", StrikesWithin = 6.5, RestsFrom = 0.5, RestsTo = 2.3, Drops = "ember", DropsUpTo = 4, Treasure = "last-ember", TreasureOneIn = 12 },
        // What lives in the harder rock (decision 0182): a snail that carries a light through the slate, slow and never in a hurry, and beetles that cut themselves a coat out of the crystals they live among, a kind to each of their colours. Both harm nobody.
        new() { Id = LampSnail, Name = "lamp-snail", Title = "Lamp snail", Family = "critter", Health = 1, Radius = 0.25, Speed = 7, Notices = 0, Critter = true, Keeps = ["slate-ground"], Restless = 0.8 },
        .. Hues.Names.Select((hue, k) => new CreatureKind { Id = (ushort)(GemBeetleFirst + k), Name = "gem-beetle-" + hue, Title = "Gem beetle", Family = "critter", Health = 1, Radius = 0.2, Speed = 22, Notices = 0, Critter = true, Keeps = ["deeprock-ground"], Restless = 0.55 }),
        // It lies about as a chest does, and is none until it is caught (decision 0212): three tiles off it is up and away, faster than anybody walks, and soon out of breath.
        new() { Id = LeggedChest, Name = "legged-chest", Title = "Chest with legs", Plural = "Chests with legs", Family = "chest", Health = 10_000, Radius = 0.42, Speed = 60, FleeSpeed = 106, FleeFor = 1.1, Notices = 4, Hides = true, Rises = 0.4, Wakes = Cues.ChestStirs, Bolts = "restless" },
        // Bees go straight at whoever has robbed them, sting and sting, and are gone after ten seconds or at the edge of water (Sites.Bees.cs). One can beat them off.
        new() { Id = Bees, Name = "bees", Title = "Bees", Plural = "Bees", Family = "bees", Health = 26, Radius = 0.42, Speed = 80, KeepsOff = 0.15, Notices = 16, Flies = true, Blow = "sting", StrikesWithin = 0.75, RestsFrom = 0.25, RestsTo = 0.6 },
        // The stoneback's kin of the slate: it lies among the iron and is taken for it (decision 0213). Heavier, harder, and full of ore.
        new() { Id = Oreback, Name = "oreback", Title = "Oreback", Call = "breath.oreback", Health = 190, Armour = 9, Radius = 0.5, Speed = 34, KeepsOff = 1.1, Manner = Manners.Oreback, Notices = 2.4, Hides = true, Rises = 0.55, Wakes = "back.wakes", Steady = true,
            Blow = "maul", StrikesWithin = 2.5, RestsFrom = 0.7, RestsTo = 1.6, Drops = "iron-ore", DropsUpTo = 14 },

        // The raven thieves (decision 0216; tools/mockups/ravenfolk.py). They come of their camps alone (Game.Sim's Camps), never of themselves.
        new() { Id = RavenThief, Name = "raven-thief", Title = "Raven thief", Plural = "Raven thieves", Family = "rook", Health = 66, Armour = 1, Radius = 0.36, Speed = 60, Notices = 8, KeepsOff = 0.85, Manner = Manners.RavenThief,
            Blow = "rook-stab", StrikesWithin = 2.7, RestsFrom = 0.6, RestsTo = 1.5, Snatches = 5, Drops = "coin", DropsUpTo = 4, Also = "raven-feather", AlsoOneIn = 2 },
        new() { Id = RavenBowman, Name = "raven-bowman", Title = "Raven bowman", Plural = "Raven bowmen", Family = "rook", Health = 50, Radius = 0.36, Speed = 54, Notices = 9, KeepsOff = 2.6, Manner = Manners.RavenBowman,
            Shoots = "rook-bolt", ShootsWithin = 8, RestsFrom = 0.9, RestsTo = 1.7, Drops = "arrow", DropsUpTo = 6, Also = "raven-feather", AlsoOneIn = 2 },
        new() { Id = RavenBrute, Name = "raven-brute", Title = "Raven brute", Family = "rook", Health = 240, Armour = 4, Radius = 0.5, Speed = 38, Notices = 7.5, KeepsOff = 1.2, Manner = Manners.RavenBrute, Steady = true,
            Blow = "rook-club", StrikesWithin = 2.0, RestsFrom = 0.9, RestsTo = 1.7, Drops = "coin", DropsUpTo = 8, Also = "raven-feather" },
        new() { Id = RavenCaptain, Name = "raven-captain", Boss = true, Title = "Raven captain", Family = "rook", Health = 850, Armour = 5, Radius = 0.4, Speed = 60, Notices = 9, KeepsOff = 0.95, Manner = Manners.RavenCaptain,
            Blow = "rook-cut", StrikesWithin = 3.6, RestsFrom = 0.7, RestsTo = 1.4, Steady = true, Reels = 0, LetsOthers = 2, Aside = Manners.RavenCaptainAside, Roars = Cues.RookCaws,
            Moves =
            [
                new() { Blow = "rook-cut", Within = 3.6, Often = 1.2 },
                new() { Blow = "rook-lunge", From = 2.6, Within = 5.6, RestsFrom = 1.1, RestsTo = 1.7 },
                new() { Shoots = "rook-feathers", From = 2.8, Within = 8.5, RestsFrom = 0.9, RestsTo = 1.6 },
                new() { Behind = 1.7, Within = 8, Often = 1.0, Under = 0.75 },
            ],
            Musters = [0.5], MustersMany = [2], Drops = "raven-key", Also = "raven-mask", AlsoOneIn = 5 },
        // Off the slime that ate a chest: as small as the petal slime's, and gone at a blow or two (decision 0218).
        new() { Id = Slimelet, Name = "slimelet", Title = "Slimelet", Family = "slime", Health = 11, Radius = 0.32, Speed = 46, Notices = 9,
            Hops = new() { Squats = 0.14, Air = 0.28, Rests = 0.18 }, Manner = Manners.SmallPetalSlime, Blow = "small-slam", StrikesWithin = 3.0, RestsFrom = 0.5, RestsTo = 1.6, Drops = "gel", DropsUpTo = 1 },
        // What comes of itself in the wide world (decision 0256): small bats, and the restless dead.
        .. Bats(),
        .. Bones(), .. Goblins(),
        // The rest of the dead, the eye, and the living pots (decision 0265).
        .. Graves(), .. Pots(), .. Plants(),
        // The spiders, the hare with antlers and the small cloud (decisions 0268 and 0269).
        .. Webs(),
        // Insects and small animals (decision 0270).
        .. Smalls(), .. FarSmalls(),
        // Wraiths, ghosts and dragons of stone (decision 0274).
        .. Haunts(),
        // Who one knows already, dressed for the far lands.
        .. FarFoes(),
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

    // By creature id: which page of Linnea's book it is on (Netted.cs, decision 0270), or -1.
    static readonly int[] pages = [.. All.Select(static k => Netted.PageOf(k.Name))];

    /// <summary>Which page of Linnea's book a creature is on, or -1: one that is on any can be caught with a net, and struck.</summary>
    public static int PageOf(ushort id) => pages[id];

    public static int Count => All.Length;

    public static CreatureKind Of(ushort id) => All[id];

    public static CreatureKind? Named(string name) => byName.GetValueOrDefault(name);
}
