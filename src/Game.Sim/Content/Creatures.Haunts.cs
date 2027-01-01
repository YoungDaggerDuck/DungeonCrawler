// Wraiths, ghosts and the two dragons of stone (decision 0274; Creatures.cs is the hub; the owner picked them on 1 January 2027: "Gargoyle 1 and 3 ... Ghosts all ... Wraith 1, 4, 7, 9, 10!"). Each does one thing nobody else does, and it is the thing one would say of it: a wraith is a cloak with nobody in it, so it falls to the floor, goes
// along it under one, and is filled again behind one; a ghost goes through rock; and what sits at a gate is a statue until one is near, and is stone again whenever it likes.

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The five wraiths: the hollow cloak, the cold flame, the moth, the one out of the snow, and the gleaner; the five ghosts: the sheet, the sleepwalker, the grey lady, the gravedigger and the little one; and the dragon at the gate, and the one on the roof.</summary>
    public const ushort Wraith = FirstFarSmall + FarSmallCount, FlameWraith = Wraith + 1, MothWraith = Wraith + 2, SnowWraith = Wraith + 3, Gleaner = Wraith + 4, Ghost = Wraith + 5, Sleepwalker = Wraith + 6, GreyLady = Wraith + 7, Gravedigger = Wraith + 8, LittleGhost = Wraith + 9, Gargoyle = Wraith + 10, RoofGargoyle = Wraith + 11;

    public static bool IsWraith(ushort kind) => kind is >= Wraith and <= Gleaner;
    public static bool IsGhost(ushort kind) => kind is >= Ghost and <= LittleGhost;
    public static bool IsGargoyle(ushort kind) => kind is Gargoyle or RoofGargoyle;
    public static bool IsHaunt(ushort kind) => kind is >= Wraith and <= RoofGargoyle;

    // How far behind somebody a cloak fills again, in tiles, and how often it does that beside what else it can do.
    static MoveKind Under(double often) => new() { Behind = 1.3, From = 1.6, Within = 8, Often = often, Once = true };

    static CreatureKind[] Haunts() =>
    [
        // It hangs there and goes round one. Near, two sleeves come up that were not there, and down. Then it is a cloak on the floor: turn round.
        new() { Id = Wraith, Name = "wraith", Title = "Hollow cloak", Family = "wraith", Call = "wraith.breathes", GoesIn = 1.0, Health = 360, Radius = 0.38, Speed = 54, KeepsOff = 1.1, Notices = 8.5, Reels = 0.14, Flies = true, Sinks = true, Rises = 0.42, Manner = Manners.Wraith,
            RestsFrom = 0.35, RestsTo = 0.8, Drops = "linen", DropsUpTo = 2, Also = "silver-coin", AlsoOneIn = 2, Treasure = "gold-coin", TreasureOneIn = 7,
            Moves = [new() { Blow = "wraith-rises", Within = 2.1, Often = 0, Dazes = 0.6 }, new() { Blow = "wraith-sweep", Within = 2.1, Often = 1.3 }, new() { Blow = "wraith-rushes", From = 1.7, Within = 5.2, Often = 1.5 }, Under(1.1)] },
        // A fire that found a cloak. It throws of itself what it has most of, and where that comes down it burns on, cold.
        new() { Id = FlameWraith, Name = "wraith-flame", Title = "Cold flame", Family = "wraith", Call = "coldfire.burns", GoesIn = 1.0, Health = 320, Radius = 0.38, Speed = 52, KeepsOff = 1.4, Notices = 9, Reels = 0.14, Flies = true, Sinks = true, Trails = "cold-trail", Rises = 0.42, Manner = Manners.FlameWraith,
            RestsFrom = 0.35, RestsTo = 0.8, Drops = "coal", DropsUpTo = 2, Also = "silver-coin", AlsoOneIn = 2, Treasure = "gold-coin", TreasureOneIn = 7,
            Moves = [new() { Blow = "flame-rises", Within = 2.0, Often = 0, Dazes = 0.6 }, new() { Shoots = "cold-flame", From = 1.8, Within = 8, Often = 1.2, RestsFrom = 0.25, RestsTo = 0.5 }, new() { Shoots = "cold-flames", From = 1.8, Within = 7, Often = 1.1 }, new() { Blow = "flame-flares", Within = 1.9, Often = 1.4 }, Under(0.9)] },
        // His cloak is two wings. He opens them, and what comes off them makes one slow; and he comes apart into as many moths as he is made of.
        new() { Id = MothWraith, Name = "wraith-moth", Title = "Moth cloak", Family = "mothwraith", Call = "moth.whirrs", GoesIn = 1.0, Health = 390, Radius = 0.38, Speed = 60, KeepsOff = 1.0, Notices = 9, Reels = 0.16, Flies = true, Sinks = true, Stings = 16, Rises = 0.42, Manner = Manners.MothWraith,
            RestsFrom = 0.25, RestsTo = 0.55, Drops = "silk", DropsUpTo = 3, Also = "silver-coin", AlsoOneIn = 3, Treasure = "gold-coin", TreasureOneIn = 7,
            Moves = [new() { Blow = "moth-strikes", Within = 2.0, Often = 0, Dazes = 0.45 }, new() { Blow = "moth-opens", Within = 2.3, Often = 1.3, Once = true }, new() { Blow = "moth-rushes", From = 1.2, Within = 5.2, Often = 1.7 }, Under(1.0)] },
        // Ice where others have rags. It breathes it at one, three at a time.
        new() { Id = SnowWraith, Name = "wraith-snow", Title = "White cloak", Family = "wraith", Call = "wraith.breathes", GoesIn = 1.0, Health = 370, Armour = 2, Radius = 0.38, Speed = 50, KeepsOff = 1.2, Notices = 9, Reels = 0.12, Flies = true, Sinks = true, Rises = 0.42, Manner = Manners.SnowWraith,
            RestsFrom = 0.35, RestsTo = 0.8, Drops = "linen", DropsUpTo = 2, Also = "silver-coin", AlsoOneIn = 2, Treasure = "gold-coin", TreasureOneIn = 7,
            Moves = [new() { Blow = "frost-bursts", Within = 2.1, Often = 0, Dazes = 0.6 }, new() { Shoots = "ice-needles", From = 1.6, Within = 7, Often = 1.5 }, new() { Blow = "wraith-sweep", Within = 2.1, Often = 1.3 }, Under(1.1)] },
        // What others leave standing he comes for. He takes his time over a stroke, and it goes wide.
        new() { Id = Gleaner, Name = "gleaner", Title = "Gleaner", Family = "wraith", Call = "gleaner.hums", GoesIn = 1.0, Health = 430, Armour = 3, Radius = 0.4, Speed = 50, KeepsOff = 1.5, Notices = 9, Reels = 0.08, Flies = true, Sinks = true, Rises = 0.46, Manner = Manners.Gleaner,
            RestsFrom = 0.35, RestsTo = 0.8, Drops = "bone", DropsUpTo = 3, Also = "silver-coin", Treasure = "gold-coin", TreasureOneIn = 4,
            Moves = [new() { Blow = "scythe-rises", Within = 2.5, Often = 0, Dazes = 0.6 }, new() { Blow = "scythe", Within = 2.6, Often = 1.6 }, new() { Blow = "reaps", From = 1.6, Within = 4.2, Often = 1.3, Once = true }, Under(1.1)] },

        // It comes out of the wall, right through one, and into the other. Cold goes with it.
        new() { Id = Ghost, Name = "ghost", Title = "Ghost", Family = "ghost", Call = "ghost.sighs", GoesIn = 0.9, Health = 92, Radius = 0.36, Speed = 40, KeepsOff = 0.6, Notices = 7.5, Reels = 0.2, Flies = true, Haunts = true, Hunts = 13, Manner = Manners.Ghost,
            Blow = "ghost-rush", StrikesWithin = 3.6, RestsFrom = 1.2, RestsTo = 2.2, Drops = "linen", Also = "silver-coin", AlsoOneIn = 3, Treasure = "gold-coin", TreasureOneIn = 9 },
        // He is asleep, and after nobody. Whoever wakes him has to live with that.
        new() { Id = Sleepwalker, Name = "sleepwalker", Title = "Sleepwalker", Family = "ghost", Call = "sleeper.snores", GoesIn = 0.9, Health = 140, Radius = 0.36, Speed = 44, KeepsOff = 0.9, Notices = 8, Reels = 0.2, Flies = true, Haunts = true, Hunts = 13, LetsBe = true, Manner = Manners.Sleepwalker,
            RestsFrom = 0.9, RestsTo = 1.6, Drops = "coin", DropsUpTo = 4, Also = "silver-coin", AlsoOneIn = 2, Treasure = "gold-coin", TreasureOneIn = 6,
            Moves = [new() { Blow = "candle", Within = 1.9 }, new() { Shoots = "candle-flame", From = 2.2, Within = 7, Often = 1.2 }] },
        // She would rather be alone with it. Near her one hears her draw breath, and that is when to go.
        new() { Id = GreyLady, Name = "grey-lady", Title = "Grey lady", Plural = "Grey ladies", Family = "lady", Call = "lady.sobs", GoesIn = 0.9, Health = 150, Radius = 0.36, Speed = 36, KeepsOff = 2.2, Notices = 7.5, Reels = 0.16, Flies = true, Haunts = true, Hunts = 13, Manner = Manners.GreyLady,
            Blow = "wail", StrikesWithin = 3.0, RestsFrom = 1.5, RestsTo = 2.6, Drops = "silver-coin", DropsUpTo = 2, Treasure = "gold-coin", TreasureOneIn = 6 },
        // Nobody was left to dig for him, so he goes on. What he puts his spade into puts up its hands.
        new() { Id = Gravedigger, Name = "gravedigger", Title = "Gravedigger", Family = "digger", Call = "digger.hums", GoesIn = 0.9, Health = 190, Armour = 2, Radius = 0.38, Speed = 34, KeepsOff = 1.1, Notices = 8, Reels = 0.12, Flies = true, Haunts = true, Hunts = 13, Manner = Manners.Gravedigger,
            RestsFrom = 1.1, RestsTo = 1.9, Drops = "bone", DropsUpTo = 4, Also = "silver-coin", AlsoOneIn = 2, Treasure = "gold-coin", TreasureOneIn = 5,
            Moves = [new() { Blow = "spade", Within = 2.1, Often = 1.2 }, new() { Blow = "spade-digs", From = 1.3, Within = 5.5, Often = 1.3 }] },
        // It wants to play. One is it.
        new() { Id = LittleGhost, Name = "little-ghost", Title = "Little ghost", Family = "little", Call = "little.hums", GoesIn = 0.7, Health = 30, Radius = 0.30, Speed = 56, KeepsOff = 0.4, Notices = 7, Reels = 0.24, Flies = true, Haunts = true, Hunts = 13, Manner = Manners.LittleGhost, Laughs = Cues.LittleLaughs,
            Blow = "tag", StrikesWithin = 2.2, RestsFrom = 1.6, RestsTo = 3.0, Drops = "coin", DropsUpTo = 3, Also = "silver-coin", AlsoOneIn = 4 },

        // A statue, until one is near. It leaps; the floor says where to. Struck enough it folds its wings about it and is stone again: then only a pick gets anywhere.
        new() { Id = Gargoyle, Name = "gargoyle", Title = "Gargoyle", Family = "gargoyle", Call = "gargoyle.growls", GoesIn = 2.6, Health = 170, Armour = 4, Radius = 0.46, Speed = 50, KeepsOff = 1.4, Notices = 3.4, Hunts = 8.5, Reels = 0, Steady = true, OfStone = true, Hides = true, Rises = 0.85, Wakes = "gargoyle.wakes", Manner = Manners.Gargoyle,
            Hops = new() { Squats = 0.20, Air = 0.50, Rests = 0.28, Lands = "gargoyle.lands" }, Blow = "gargoyle-leaps", StrikesWithin = 4.6, RestsFrom = 1.0, RestsTo = 1.9, Drops = "stone", DropsUpTo = 5, Also = "silver-coin", AlsoOneIn = 2, Treasure = "gold-coin", TreasureOneIn = 5 },
        // And one that goes up, and is over one: one sees its shade before one sees it.
        new() { Id = RoofGargoyle, Name = "gargoyle-roof", Title = "Roof gargoyle", Family = "gargoyle", Call = "gargoyle.growls", GoesIn = 2.6, Health = 150, Armour = 4, Radius = 0.46, Speed = 50, KeepsOff = 1.6, Notices = 3.4, Hunts = 9, Reels = 0, Steady = true, OfStone = true, Hides = true, Rises = 0.85, Wakes = "gargoyle.wakes", Manner = Manners.RoofGargoyle,
            Hops = new() { Squats = 0.20, Air = 0.50, Rests = 0.28, Lands = "gargoyle.lands" }, RestsFrom = 1.1, RestsTo = 2.0, Drops = "stone", DropsUpTo = 5, Also = "silver-coin", AlsoOneIn = 2, Treasure = "gold-coin", TreasureOneIn = 5,
            Moves = [new() { Blow = "gargoyle-drops", Within = 7, Often = 1.5 }, new() { Blow = "gargoyle-leaps", Within = 4.2, Often = 1 }] },
    ];
}
