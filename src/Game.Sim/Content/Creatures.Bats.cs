// The small bats (decision 0256; Creatures.cs is the hub; the owner chose how they look, 31 December 2026: "front and back views of bats are VERY good!"): one shape, and a coat and a way of its own for each land. They fly, over water, pits and fences, never straight, and are soon gone at a blow.

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The bats, one number after another: of every cave, of the moss, of the ash, of the slate.</summary>
    public const ushort CaveBat = Slimelet + 1, LeafBat = CaveBat + 1, CinderBat = CaveBat + 2, SlateBat = CaveBat + 3;

    /// <summary>True for a bat of any land.</summary>
    public static bool IsBat(ushort kind) => kind is >= CaveBat and <= SlateBat or >= FrostBat and <= FruitBat;

    static CreatureKind[] Bats() =>
    [
        // It comes in threes, zigzags, darts through whoever it is after, and is off again.
        new() { Id = CaveBat, Name = "bat-cave", Title = "Cave bat", Family = "bat", Call = "bat.flutters", Health = 16, Radius = 0.28, Speed = 62, KeepsOff = 0.1, Notices = 7.5, Flies = true, Flutters = 40, Manner = Manners.CaveBat,
            Blow = "bat-bite", StrikesWithin = 3.6, RestsFrom = 0.9, RestsTo = 2.2, Drops = "bat-wing" },
        // It lies about as a leaf until somebody is beside it.
        new() { Id = LeafBat, Name = "bat-leaf", Title = "Leaf bat", Family = "bat", Call = "bat.flutters", Health = 14, Radius = 0.28, Speed = 60, KeepsOff = 0.1, Notices = 3.2, Flies = true, Flutters = 36, Hides = true, Rises = 0.25, Wakes = "bat.wakes", Manner = Manners.CaveBat,
            Blow = "bat-bite", StrikesWithin = 3.4, RestsFrom = 0.8, RestsTo = 2.0, Drops = "bat-wing" },
        // Its wings smoulder: whoever it touches burns for a while.
        new() { Id = CinderBat, Name = "bat-cinder", Title = "Cinder bat", Family = "bat", Call = "bat.flutters", Health = 24, Radius = 0.28, Speed = 64, KeepsOff = 0.1, Notices = 7.5, Flies = true, Flutters = 40, Manner = Manners.CaveBat,
            Blow = "bat-burn", StrikesWithin = 3.6, RestsFrom = 0.9, RestsTo = 2.0, Drops = "bat-wing", Also = "ember", AlsoOneIn = 2 },
        // It goes up under the roof, and comes down like a stone. Whoever stepped aside has it before them on the floor.
        new() { Id = SlateBat, Name = "bat-slate", Title = "Slate bat", Family = "bat", Call = "bat.flutters", Health = 32, Armour = 2, Radius = 0.3, Speed = 52, KeepsOff = 0.4, Notices = 7, Flies = true, Flutters = 30, Manner = Manners.SlateBat,
            Blow = "bat-drop", StrikesWithin = 3.0, RestsFrom = 1.1, RestsTo = 2.4, Drops = "bat-wing", Also = "aqua-crystal", AlsoOneIn = 4 },
    ];
}
