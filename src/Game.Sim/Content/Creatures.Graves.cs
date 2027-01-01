// The rest of the restless dead, and the eye that flies (decision 0265; Creatures.cs is the hub; the owner picked them on 31 December 2026: "Love dead miner! Very rare enemy though. / Like lantern keeper. ... Like dea of peeper", and of how they look: "58-62 good!"). Each is fought in a way of its own, and each says it with what it
// does, never with a word: one looks for what the lantern lights, listens for a pick in the rock, turns to where an eye will come out of.

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>A mummy; a sailor who came back up; an old miner who digs; the keeper of the lantern; and the eye, in its coat for the caves, for the moss and for the ash.</summary>
    public const ushort Shroud = ShoreGoblin + 1, Drowned = Shroud + 1, DeadMiner = Shroud + 2, LanternKeeper = Shroud + 3, Peeper = Shroud + 4, MossPeeper = Peeper + 1, CinderPeeper = Peeper + 2;

    /// <summary>True for an eye in any coat; and for any of these.</summary>
    public static bool IsPeeper(ushort kind) => kind is >= Peeper and <= CinderPeeper;
    public static bool IsOfTheGraves(ushort kind) => kind is >= Shroud and <= CinderPeeper;

    static CreatureKind[] Graves() =>
    [
        // Slow, its arms before it. Near enough it throws itself at one with both fists, from farther off than one thinks.
        new() { Id = Shroud, Name = "shroud", Title = "Shroud", Family = "shroud", Call = "shroud.moans", GoesIn = 1.5, Health = 130, Radius = 0.38, Speed = 33, KeepsOff = 0.9, Notices = 7.5, Reels = 0.14, Manner = Manners.Shroud,
            Blow = "shroud-fists", StrikesWithin = 2.7, RestsFrom = 1.1, RestsTo = 2.0, Drops = "linen", DropsUpTo = 3, Also = "silver-coin", AlsoOneIn = 2, Treasure = "gold-coin", TreasureOneIn = 9 },
        // It lies in the shallows with only its weed showing. From afar it throws its trident and feels about for another; close by it stabs.
        new() { Id = Drowned, Name = "drowned", Title = "Drowned", Plural = "Drowned", Family = "drowned", Call = "drowned.gurgles", GoesIn = 0.55, Health = 96, Radius = 0.38, Speed = 42, KeepsOff = 1.1, Notices = 5.5, Reels = 0.2, Hides = true, Rises = 0.5, Wakes = "drowned.rises", Manner = Manners.Drowned,
            Blow = "trident-stab", StrikesWithin = 2.1, RestsFrom = 0.8, RestsTo = 1.5, Drops = "coin", DropsUpTo = 5, Also = "pearl", AlsoOneIn = 4, Treasure = "trident", TreasureOneIn = 9,
            Moves = [new() { Blow = "trident-stab", Within = 2.1, Often = 1.3 }, new() { Shoots = "trident", From = 2.6, Within = 7.5, RestsFrom = 1.5, RestsTo = 2.3 }] },
        // Very rare. He hears one through the rock, and comes: straight on, through earth and stone, a stroke at a time. One hears him long before one sees him.
        new() { Id = DeadMiner, Name = "dead-miner", Title = "Dead miner", Family = "miner", Call = "miner.mutters", GoesIn = 0.9, Health = 200, Armour = 3, Radius = 0.4, Speed = 40, KeepsOff = 1.0, Notices = 8, Reels = 0.1, Tunnels = 13, Manner = Manners.DeadMiner,
            Blow = "dead-pick", StrikesWithin = 2.1, RestsFrom = 0.9, RestsTo = 1.7, Drops = "iron-ore", DropsUpTo = 4, Also = "coal", Treasure = "torn-map", TreasureOneIn = 2 },
        // Never in a hurry. The fallen get up again where its light falls; struck, its lantern goes out, and they lie down.
        new() { Id = LanternKeeper, Name = "lantern-keeper", Title = "Lantern-keeper", Family = "keeper", Call = "keeper.hums", GoesIn = 0.6, Health = 170, Armour = 2, Radius = 0.38, Speed = 24, KeepsOff = 1.9, Notices = 9, Reels = 0, Rouses = 5, Manner = Manners.LanternKeeper,
            Blow = "keeper-swing", StrikesWithin = 2.5, RestsFrom = 1.1, RestsTo = 2.0, Drops = "bone", DropsUpTo = 3, Also = "silver-coin", Treasure = "keepers-lantern", TreasureOneIn = 4 },
        // It goes round one in wide loops, shuts its eye for a moment, and comes straight through. It is slow to turn, and knocks itself silly on rock.
        .. new[] { (Peeper, "peeper"), (MossPeeper, "peeper-moss"), (CinderPeeper, "peeper-cinder") }.Select(static p => new CreatureKind
        {
            Id = p.Item1, Name = p.Item2, Title = "Peeper", Family = "peeper", Call = "peeper.hums", Health = 42, Radius = 0.34, Speed = 66, KeepsOff = 0.2, Notices = 8.5, Flies = true, Flutters = 9, TurnsEvery = 0.3, Manner = Manners.Peeper,
            Blow = "peeper-swoop", StrikesWithin = 6.2, RestsFrom = 1.1, RestsTo = 2.3, Drops = "gel", Also = "lens", AlsoOneIn = 3,
        }),
    ];
}
