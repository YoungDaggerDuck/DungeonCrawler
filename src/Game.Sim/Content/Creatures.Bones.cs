// The restless dead (decision 0256; Creatures.cs is the hub; the owner chose how they look, 31 December 2026: "Really good!"): five skeletons, each with a way of its own to be fought. Struck down, they fall apart in a heap of their own bones (Game.Sim's Heap).

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The five: the plain one, the one with a candle, the one with a shield, the one with a bow, and the one that calls them up again.</summary>
    public const ushort Rattler = SlateBat + 1, Candlebones = Rattler + 1, OldGuard = Rattler + 2, BoneArcher = Rattler + 3, Hexbones = Rattler + 4;

    /// <summary>True for any of them.</summary>
    public static bool IsBones(ushort kind) => kind is >= Rattler and <= Hexbones;

    static CreatureKind[] Bones() =>
    [
        // It walks up, lifts its sword, and cuts.
        new() { Id = Rattler, Name = "rattler", Title = "Rattler", Family = "bones", Call = "bones.rattle", Health = 56, Radius = 0.36, Speed = 44, KeepsOff = 0.9, Notices = 7.5, Heaps = true, Manner = Manners.Rattler,
            Blow = "bone-cut", StrikesWithin = 1.7, RestsFrom = 0.6, RestsTo = 1.6, Drops = "bone", DropsUpTo = 2 },
        // It gets up again and again, until its candle is struck out.
        new() { Id = Candlebones, Name = "candlebones", Title = "Candlebones", Plural = "Candlebones", Family = "bones", Call = "bones.rattle", Health = 50, Radius = 0.36, Speed = 40, KeepsOff = 0.95, Notices = 7.5, Heaps = true, GetsUpAfter = 3.4, Manner = Manners.Rattler,
            Blow = "bone-pick", StrikesWithin = 1.8, RestsFrom = 0.7, RestsTo = 1.7, Drops = "bone", DropsUpTo = 2, Also = "coal", AlsoOneIn = 2 },
        // Shield up: what comes from the front rings off it. One goes round it, or strikes while its axe is up.
        new() { Id = OldGuard, Name = "old-guard", Title = "Old guard", Family = "bones", Call = "bones.rattle", Health = 88, Armour = 3, Radius = 0.38, Speed = 34, KeepsOff = 0.95, Notices = 7, Heaps = true, Shielded = true, TurnsEvery = 0.75, Manner = Manners.OldGuard,
            Blow = "bone-axe", StrikesWithin = 1.8, RestsFrom = 1.0, RestsTo = 2.0, Drops = "old-iron", DropsUpTo = 2, Treasure = "round-shield", TreasureOneIn = 18 },
        // It keeps away and shoots what it can spare: ribs.
        new() { Id = BoneArcher, Name = "bone-archer", Title = "Bone archer", Family = "bones", Call = "bones.rattle", Health = 36, Radius = 0.36, Speed = 44, KeepsOff = 2.6, Notices = 9, Heaps = true, Manner = Manners.BoneArcher,
            Shoots = "rib", ShootsWithin = 8, RestsFrom = 1.1, RestsTo = 2.2, Drops = "bone-arrow", DropsUpTo = 5 },
        // It calls the fallen up again, so it is the one to get first; and as it falls, so do they.
        new() { Id = Hexbones, Name = "hexbones", Title = "Hexbones", Plural = "Hexbones", Family = "bones", Call = "bones.rattle", Health = 60, Radius = 0.36, Speed = 38, KeepsOff = 3.0, Notices = 9, Heaps = true, CallsUp = true, Manner = Manners.Hexbones,
            Shoots = "hex", ShootsWithin = 7, RestsFrom = 1.6, RestsTo = 2.8, Drops = "bone", DropsUpTo = 3, Treasure = "hexers-staff", TreasureOneIn = 6 },
    ];
}
