// The spiders (decision 0268), and two of their own kind: the hare with antlers and the small cloud (decision 0269; Creatures.cs is the hub). The owner chose how they look on 31 December 2026 and 1 January 2027, and what each does is what its card said: it stands beside each here.
//
// Spiders run, stop dead, and run (CreatureKind.Scuttles). Each has a place of its own to come from: from under the roof, out of a flower, over the water, out of her own web.

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The plain spider of every cave; the white weaver; the one that runs over water; the one that is a flower, in the four colours of those it sits among; the hare with antlers; the small cloud.</summary>
    public const ushort CaveSpider = Pitcher + 1, WhiteWeaver = CaveSpider + 1, Skater = CaveSpider + 2, PetalSpider = CaveSpider + 3, PetalSpiderGold = CaveSpider + 4, PetalSpiderWhite = CaveSpider + 5, PetalSpiderViolet = CaveSpider + 6, Wolpertinger = CaveSpider + 7, Drizzle = CaveSpider + 8;

    /// <summary>True for a spider of any kind.</summary>
    public static bool IsSpider(ushort kind) => kind is >= CaveSpider and <= PetalSpiderViolet;

    static CreatureKind[] Webs() =>
    [
        // "The plain one. Comes down on a thread in front of your nose." One sees the thread, if one looks. Hurt, it goes up it again, and comes down somewhere else.
        new() { Id = CaveSpider, Name = "cave-spider", Title = "Cave spider", Family = "spider", Call = "spider.clicks", GoesIn = 1.4, Health = 62, Radius = 0.36, Speed = 74, KeepsOff = 0.7, Notices = 2.6, Hunts = 6.5, Hides = true, Hangs = true, Rises = 0.42, Wakes = "spider.drops", Scuttles = 0.52, Climbs = 0.55, BlinksFrom = 7, BlinksTo = 11,
            Manner = Manners.CaveSpider, Blow = "spider-bite", StrikesWithin = 2.3, RestsFrom = 0.6, RestsTo = 1.3, Drops = "silk", DropsUpTo = 2 },
        // "Spins while she fights, and pulls you in on a thread." What she pulls in she bites: be off as you come to your feet.
        new() { Id = WhiteWeaver, Name = "white-weaver", Title = "White weaver", Family = "weaver", Call = "spider.clicks", GoesIn = 1.8, Health = 210, Armour = 2, Radius = 0.42, Speed = 50, KeepsOff = 1.0, Notices = 7.5, Reels = 0.12, Scuttles = 0.62, Manner = Manners.WhiteWeaver,
            Blow = "weaver-bite", StrikesWithin = 2.1, RestsFrom = 0.7, RestsTo = 1.3, Drops = "fine-silk", DropsUpTo = 3,
            Moves =
            [
                new() { Blow = "weaver-bite", Within = 2.1, Often = 1.4 },
                new() { Shoots = "weaver-thread", From = 2.4, Within = 7.0, Often = 1.5, RestsFrom = 0.5, RestsTo = 1.0 },
                new() { Blow = "weaver-spins", Within = 5.0, Often = 0.7, RestsFrom = 0.2, RestsTo = 0.5, Once = true },
            ] },
        // "Runs over water and carries its air on its back."
        new() { Id = Skater, Name = "skater", Title = "Skater", Family = "skater", Call = "skater.taps", GoesIn = 1.4, Health = 44, Radius = 0.36, Speed = 88, KeepsOff = 1.2, Notices = 7.5, Flies = true, Skims = true, Scuttles = 0.5, Manner = Manners.Skater,
            Blow = "skate", StrikesWithin = 5.0, RestsFrom = 0.9, RestsTo = 1.9, Drops = "silk", Also = "air-bubble", AlsoOneIn = 9 },
        // "Sits in a flower and has its colour. You find out when you pick it."
        .. new[] { (PetalSpider, "petal-spider"), (PetalSpiderGold, "petal-spider-gold"), (PetalSpiderWhite, "petal-spider-white"), (PetalSpiderViolet, "petal-spider-violet") }.Select(static p => new CreatureKind
        {
            Id = p.Item1, Name = p.Item2, Title = "Petal spider", Family = "petalspider", GoesIn = 1.2, Health = 46, Radius = 0.30, Speed = 78, KeepsOff = 0.6, Notices = 1.9, Hunts = 3.6, Forgets = 0.9, Hides = true, Rises = 0.28, Wakes = "petal.opens", Scuttles = 0.55, Manner = Manners.PetalSpider,
            Blow = "petal-bite", StrikesWithin = 1.9, RestsFrom = 0.7, RestsTo = 1.5, Drops = "silk", Also = "bloom", AlsoOneIn = 2,
        }),
        // "Zigzags, kicks, and glides off." "Strike as it lands."
        new() { Id = Wolpertinger, Name = "wolpertinger", Title = "Wolpertinger", Family = "hare", Call = "hare.chirrs", GoesIn = 1.8, Health = 96, Radius = 0.32, Speed = 98, KeepsOff = 0.7, Notices = 6.5, Hops = new() { Squats = 0.05, Air = 0.22, Rests = 0.05, Zigs = 0.85, Lands = "hare.lands" }, Glides = 4.2, Manner = Manners.Wolpertinger,
            Blow = "hare-kick", StrikesWithin = 2.2, RestsFrom = 0.9, RestsTo = 1.9, Drops = "antler", Also = "lucky-foot", AlsoOneIn = 6 },
        // "Rains on you, puts out fires, and now and then a bolt." "Move on when it darkens."
        new() { Id = Drizzle, Name = "drizzle", Title = "Drizzle", Family = "cloud", Call = "drizzle.grumbles", GoesIn = 0.9, Health = 125, Reels = 0.14, Radius = 0.42, Speed = 46, KeepsOff = 0.05, Notices = 7.5, Flies = true, Rains = 1.5, Manner = Manners.Drizzle,
            Blow = "cloud-bolt", StrikesWithin = 3.4, RestsFrom = 1.8, RestsTo = 3.2, Drops = "rain-bottle" },
    ];
}
