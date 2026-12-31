// The goblins (decision 0257; Creatures.cs is the hub; the owner chose how they look, 31 December 2026: "Much better! ... rest is amazing", and wanted them everywhere, dressed for where they are: "I think it adds coherence and consistency to have some reappear across biomes! Maybe this is the goblins for us!"): one small folk with
// six trades, and three who live where it is hot, deep, or wet. They come of themselves in small bands, and live in camps of their own.

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The goblins, one number after another: with a blade, with a bow, the brute, the witch, the runt with its horn, the chief; and of the ash, of the harder rock, of the shore.</summary>
    public const ushort Goblin = Hexbones + 1, GoblinArcher = Goblin + 1, GoblinBrute = Goblin + 2, GoblinWitch = Goblin + 3, GoblinRunt = Goblin + 4, GoblinChief = Goblin + 5, SootGoblin = Goblin + 6, MineGoblin = Goblin + 7, ShoreGoblin = Goblin + 8;

    /// <summary>True for a goblin of any trade and land: they hear each other's horn, and mend their own.</summary>
    public static bool IsGoblin(ushort kind) => kind is >= Goblin and <= ShoreGoblin;

    static CreatureKind[] Goblins() =>
    [
        // The plain one. It runs in, hits, runs back out, and laughs.
        new() { Id = Goblin, Name = "goblin", Title = "Goblin", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 44, Radius = 0.34, Speed = 60, KeepsOff = 0.8, Notices = 7.5, Manner = Manners.Goblin,
            Blow = "goblin-hack", StrikesWithin = 2.7, RestsFrom = 0.8, RestsTo = 1.8, Drops = "coin", DropsUpTo = 5, Also = "rag", AlsoOneIn = 2 },
        // It keeps away, and has others in front of it.
        new() { Id = GoblinArcher, Name = "goblin-archer", Title = "Goblin archer", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 32, Radius = 0.34, Speed = 54, KeepsOff = 2.6, Notices = 9, Manner = Manners.GoblinArcher,
            Shoots = "goblin-arrow", ShootsWithin = 8, RestsFrom = 1.0, RestsTo = 2.1, Drops = "arrow", DropsUpTo = 5, Also = "rag", AlsoOneIn = 2 },
        // Slow, and takes a lot. When it lifts its maul with both hands, one moves.
        new() { Id = GoblinBrute, Name = "goblin-brute", Title = "Goblin brute", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 135, Armour = 2, Radius = 0.5, Speed = 35, KeepsOff = 1.15, Notices = 7, Manner = Manners.GoblinBrute, Steady = true,
            Blow = "goblin-maul", StrikesWithin = 2.0, RestsFrom = 1.1, RestsTo = 2.1, Drops = "old-iron", DropsUpTo = 3, Also = "rag" },
        // It never comes near. It mends the others and makes one of them furious: the one to get first. Come too near and it is somewhere else; and its fire finds its own way (the owner, 31 December 2026).
        new() { Id = GoblinWitch, Name = "goblin-witch", Title = "Goblin witch", Plural = "Goblin witches", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 48, Radius = 0.34, Speed = 46, KeepsOff = 3.2, Notices = 9, Manner = Manners.GoblinWitch, Mends = true, Blinks = 2.6,
            Shoots = "goblin-fire", ShootsWithin = 7, RestsFrom = 2.3, RestsTo = 3.6, Drops = "mushroom", DropsUpTo = 2, Also = "glow-berry", AlsoOneIn = 2 },
        // It has no weapon, only a horn, and its pockets full of what is not its own. Once it has blown, everybody knows.
        new() { Id = GoblinRunt, Name = "goblin-runt", Title = "Goblin runt", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 18, Radius = 0.3, Speed = 64, KeepsOff = 5.0, Notices = 10, Manner = Manners.GoblinRunt, Horn = true,
            Drops = "coin", DropsUpTo = 12, Also = "rag", AlsoOneIn = 2 },
        // One to a camp. It hits like a brute and is as fast as any of them.
        new() { Id = GoblinChief, Name = "goblin-chief", Boss = true, Title = "Goblin chief", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 210, Armour = 3, Radius = 0.4, Speed = 58, KeepsOff = 0.95, Notices = 9, Manner = Manners.GoblinChief,
            Blow = "goblin-cleave", StrikesWithin = 3.2, RestsFrom = 0.8, RestsTo = 1.7, Drops = "goblin-key", Also = "old-iron" },

        // Of the ash: black with soot, with glasses against the sparks. It throws what it carries.
        new() { Id = SootGoblin, Name = "soot-goblin", Title = "Soot goblin", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 42, Radius = 0.34, Speed = 54, KeepsOff = 2.4, Notices = 8.5, Manner = Manners.GoblinArcher, Burns = true,
            Shoots = "hot-coal", ShootsWithin = 6.5, RestsFrom = 1.2, RestsTo = 2.3, Drops = "coal", DropsUpTo = 2, Also = "ember", AlsoOneIn = 3 },
        // Of the harder rock: an iron hat with a candle on it, and a pick it did not pay for.
        new() { Id = MineGoblin, Name = "mine-goblin", Title = "Mine goblin", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 52, Armour = 2, Radius = 0.34, Speed = 54, KeepsOff = 0.9, Notices = 7.5, Manner = Manners.Goblin,
            Blow = "goblin-pick", StrikesWithin = 1.9, RestsFrom = 0.9, RestsTo = 1.9, Drops = "copper-ore", DropsUpTo = 3, Also = "iron-ore", AlsoOneIn = 3 },
        // Of the shore: a cloth about its head, and a crab's claw on a stick, that does not let go at once.
        new() { Id = ShoreGoblin, Name = "shore-goblin", Title = "Shore goblin", Family = "goblin", GoesIn = 0.62, Call = "goblin.mutters", Health = 44, Radius = 0.34, Speed = 60, KeepsOff = 0.8, Notices = 7.5, Manner = Manners.Goblin,
            Blow = "goblin-pinch", StrikesWithin = 2.6, RestsFrom = 0.8, RestsTo = 1.8, Drops = "coin", DropsUpTo = 5, Also = "driftwood", AlsoOneIn = 2 },
    ];
}
