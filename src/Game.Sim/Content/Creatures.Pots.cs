// The living pots (decision 0265; Creatures.cs is the hub; the owner, 31 December 2026: "love the "living pots"", and which of them: "For pots I like, 1, 2, 6, 7, 10, 11"). One small shy creature, the same in every land, moves into whatever pot there is, and a crab has learnt it from it. They stand there as pots do until somebody is near.
//
// A pot is fired clay: what cuts slides off it, and one good stroke of a pick cracks it (Brittle). What was in it is out then, and runs.

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The crock; the good vase; the flowerpot; three of them on one pair of feet; a crab in a jar; and who lives in them.</summary>
    public const ushort Crockling = CinderPeeper + 1, Vase = Crockling + 1, Flowerpot = Crockling + 2, PotPile = Crockling + 3, CrabJar = Crockling + 4, Potling = Crockling + 5;

    /// <summary>True for any of them, whoever lives in them too.</summary>
    public static bool IsPot(ushort kind) => kind is >= Crockling and <= Potling;

    static CreatureKind[] Pots() =>
    [
        // A pot among pots, until it lifts its lid. It runs at one and butts.
        new() { Id = Crockling, Name = "crockling", Title = "Crockling", Family = "pot", Call = "pot.clatters", GoesIn = 2.2, Health = 44, Radius = 0.34, Speed = 62, KeepsOff = 0.8, Notices = 2.6, Hides = true, Rises = 0.45, Wakes = "pot.opens", Brittle = true, Manner = Manners.Crockling,
            Blow = "pot-butt", StrikesWithin = 2.3, RestsFrom = 0.5, RestsTo = 1.2, Splits = "potling", SplitsInto = 1, Drops = "coin", DropsUpTo = 7, Also = "bandage", AlsoOneIn = 6 },
        // The good one. It knows what it is worth, and runs. Caught, it is full of silver.
        new() { Id = Vase, Name = "vase", Title = "Good vase", Family = "pot", Call = "pot.clatters", GoesIn = 2.2, Health = 26, Radius = 0.3, Speed = 60, Notices = 4.2, Hides = true, Rises = 0.3, Wakes = "pot.opens", Brittle = true, Flees = true, FleeFor = 1.15, FleeSpeed = 104, Manner = Manners.None,
            Splits = "potling", SplitsInto = 1, Drops = "silver-coin", DropsUpTo = 6, Also = "gold-coin", AlsoOneIn = 2 },
        // It wears the plant for a hat, and hits with it, all round.
        new() { Id = Flowerpot, Name = "flowerpot", Title = "Flowerpot", Family = "pot", Call = "pot.clatters", GoesIn = 2.2, Health = 56, Radius = 0.34, Speed = 54, KeepsOff = 0.9, Notices = 2.8, Hides = true, Rises = 0.45, Wakes = "pot.opens", Brittle = true, Manner = Manners.Crockling,
            Blow = "pot-swipe", StrikesWithin = 1.9, RestsFrom = 0.6, RestsTo = 1.3, Splits = "potling", SplitsInto = 1, Drops = "bloom", DropsUpTo = 2, Also = "coin", AlsoOneIn = 2 },
        // Three of them, and one pair of feet. Break it, and all three are there.
        new() { Id = PotPile, Name = "pile", Title = "Pile of pots", Plural = "Piles of pots", Family = "pot", Call = "pot.clatters", GoesIn = 0.05, Health = 52, Radius = 0.36, Speed = 46, KeepsOff = 0.9, Notices = 3.0, Hides = true, Rises = 0.55, Wakes = "pot.opens", Brittle = true, Manner = Manners.Crockling,
            Blow = "pot-topple", StrikesWithin = 2.0, RestsFrom = 0.9, RestsTo = 1.7, Splits = "crockling", SplitsInto = 3 },
        // On the beach: a crab that found something better than a shell.
        new() { Id = CrabJar, Name = "crab-jar", Title = "Crab in a jar", Plural = "Crabs in jars", Family = "crab", Call = "crab.clicks", GoesIn = 2.2, Health = 84, Armour = 3, Radius = 0.38, Speed = 50, KeepsOff = 0.9, Notices = 2.6, Hides = true, Rises = 0.5, Wakes = "pot.opens", Brittle = true, Manner = Manners.CrabJar,
            Blow = "crab-pinch", StrikesWithin = 2.2, RestsFrom = 0.6, RestsTo = 1.4, Drops = "coin", DropsUpTo = 6, Also = "pearl", AlsoOneIn = 3 },
        // Who lives in them. Without a pot it is small and dark and afraid, and carries off what it can.
        new() { Id = Potling, Name = "potling", Title = "Potling", Family = "potling", GoesIn = 0.12, Health = 9, Radius = 0.26, Speed = 60, Notices = 9, Flees = true, FleesFor = 9, FleeFor = 0.8, FleeSpeed = 92, Manner = Manners.None, Drops = "coin", DropsUpTo = 3 },
    ];
}
