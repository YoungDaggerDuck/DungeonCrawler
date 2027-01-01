// The living plants (decision 0266; Creatures.cs is the hub; the owner, 31 December 2026: "some different "living" plants - think cactus from terraria", and of what was drawn: "I love cactus, snapper, stooling, rootling, stumper, pitcher!"). What each does he said the same day, one by one; it stands beside each of them here.
//
// They stand as what grows there until somebody is near, or stand where they grow for good. The same plant in another land wears another coat.

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The cactus in its three shapes; the snapper; the stoolies, old, small, and the one that glows; the rootling as a turnip, a carrot and a beet; the stumper of oak, of birch, and burnt; the pitcher.</summary>
    public const ushort Cactus = LidPotling + 1, CactusBarrel = Cactus + 1, CactusPads = Cactus + 2, Snapper = Cactus + 3, Stoolie = Cactus + 4, StoolieSmall = Cactus + 5, StoolieGlow = Cactus + 6,
        Rootling = Cactus + 7, RootlingCarrot = Cactus + 8, RootlingBeet = Cactus + 9, Stumper = Cactus + 10, StumperBirch = Cactus + 11, StumperBurnt = Cactus + 12, Pitcher = Cactus + 13;

    /// <summary>True for any of them.</summary>
    public static bool IsPlant(ushort kind) => kind is >= Cactus and <= Pitcher;

    static CreatureKind[] Plants() =>
    [
        // "Cactus stand still - shoots thorns!"
        .. new[] { (Cactus, "cactus"), (CactusBarrel, "cactus-barrel"), (CactusPads, "cactus-pads") }.Select(static c => new CreatureKind
        {
            Id = c.Item1, Name = c.Item2, Title = "Cactus", Plural = "Cacti", Family = "cactus", GoesIn = 2.0, Health = 78, Radius = 0.42, Speed = 1, Notices = 5.6, Hides = true, Rises = 0.5, Wakes = "cactus.wakes", Rooted = true, Manner = Manners.None,
            Shoots = "cactus-thorns", ShootsWithin = 6.4, RestsFrom = 0.55, RestsTo = 1.0, Drops = "needles", DropsUpTo = 6, Also = "cactus-flower", AlsoOneIn = 22,
        }),
        // "Snapper has a "long" vine and can reach up to 2-3 tiles (root stays) head tries to reach and attack."
        new() { Id = Snapper, Name = "snapper", Title = "Snapper", Family = "snapper", GoesIn = 2.0, Health = 84, Radius = 0.44, Speed = 92, Notices = 3.9, Flies = true, Tether = 2.9, Manner = Manners.None,
            Blow = "snap", StrikesWithin = 3.3, RestsFrom = 0.45, RestsTo = 0.95, Drops = "moss", DropsUpTo = 3, Also = "snap-trap", AlsoOneIn = 4 },
        // "Stoolies are fine as they walk in that line! Getting too close and they release shroom spores slowing you and damaging you!"
        new() { Id = Stoolie, Name = "stoolie", Title = "Stoolie", Family = "stoolie", Call = "stoolie.hums", GoesIn = 1.8, Health = 46, Radius = 0.40, Speed = 44, Notices = 3.0, Restless = 0.86, Files = true, Manner = Manners.None,
            Blow = "puff", StrikesWithin = 1.9, RestsFrom = 2.4, RestsTo = 3.4, Drops = "mushroom", DropsUpTo = 3 },
        new() { Id = StoolieSmall, Name = "stoolie-small", Title = "Small stoolie", Family = "stoolie", GoesIn = 1.8, Health = 28, Radius = 0.32, Speed = 44, Notices = 3.0, Restless = 0.86, Files = true, Manner = Manners.None,
            Blow = "puff", StrikesWithin = 1.9, RestsFrom = 2.4, RestsTo = 3.4, Drops = "mushroom", DropsUpTo = 2 },
        new() { Id = StoolieGlow, Name = "stoolie-glow", Title = "Glowing stoolie", Family = "stoolie", GoesIn = 1.8, Health = 28, Radius = 0.30, Speed = 44, Notices = 3.0, Restless = 0.86, Files = true, Manner = Manners.None,
            Blow = "puff", StrikesWithin = 1.9, RestsFrom = 2.4, RestsTo = 3.4, Drops = "moss", DropsUpTo = 3, Also = "mushroom", AlsoOneIn = 1 },
        // "Rootling fine - panick and flee if you get close! Drop some nice rare rootling item." It bawls first.
        .. new[] { (Rootling, "rootling"), (RootlingCarrot, "rootling-carrot"), (RootlingBeet, "rootling-beet") }.Select(static r => new CreatureKind
        {
            Id = r.Item1, Name = r.Item2, Title = "Rootling", Family = "rootling", GoesIn = 1.8, Health = 20, Radius = 0.28, Speed = 60, Notices = 2.3, Hides = true, Rises = 0.62, Wakes = "rootling.bawls", Flees = true, FleeFor = 0.9, FleeSpeed = 78, Runs = "rootling.runs", Manner = Manners.None,
            Drops = "rootling", Also = "leaf-cap", AlsoOneIn = 14,
        }),
        // "Stumper turns alive when getting close! Attacks you with root attack."
        .. new[] { (Stumper, "stumper", "wood"), (StumperBirch, "stumper-birch", "wood"), (StumperBurnt, "stumper-burnt", "coal") }.Select(static t => new CreatureKind
        {
            Id = t.Item1, Name = t.Item2, Title = "Stumper", Family = "stumper", Call = "stumper.creaks", GoesIn = 2.4, Health = 165, Armour = 2, Radius = 0.48, Speed = 26, KeepsOff = 1.2, Notices = 3.6, Reels = 0.06, Hides = true, Rises = 0.7, Wakes = "stumper.wakes", Manner = Manners.Stumper,
            Blow = "stump-slam", StrikesWithin = 4.0, RestsFrom = 1.1, RestsTo = 1.7, Drops = t.Item3, DropsUpTo = 5, Also = "stumpers-branch", AlsoOneIn = 12,
        }),
        // "Pitcher stands still shooting poison orbs at you! Applying poison!"
        new() { Id = Pitcher, Name = "pitcher", Title = "Pitcher", Family = "pitcher", Call = "pitcher.gurgles", GoesIn = 2.0, Health = 66, Radius = 0.42, Speed = 1, Notices = 7.0, Rooted = true, AimsFor = 1.0, Manner = Manners.None,
            Shoots = "pitcher-orb", ShootsWithin = 6.6, RestsFrom = 0.9, RestsTo = 1.6, Drops = "sour-sap", DropsUpTo = 2, Also = "coin", AlsoOneIn = 2 },
    ];
}
