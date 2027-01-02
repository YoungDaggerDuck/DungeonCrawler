// The table of shots (engine guide §8.5). An item names the shot it looses by string; a test checks every name.

namespace Game.Content;

public static partial class Shots
{
    public static readonly ShotKind[] All =
    [
        // An arrow as it is of itself: what bow it leaves says how much harder it hits and how much faster it goes (Bowshots.cs, decision 0250). Fifteen tiles a second for 0.8 s: a range of twelve tiles. One in three that end in rock or on the ground can be picked up again.
        new() { Name = "arrow", Sound = "loose.bow", Lands = "shot.lands", Speed = 15, Life = 0.8, Radius = 2.5, Harm = 6, Push = 100, Litters = "arrow", LittersOneIn = 3 },
        // Rune's, truer than the player's; and what comes out of Villads' staff when it is a star, or three small ones (decision 0148).
        new() { Name = "hunter-arrow", Sound = "loose.bow", Lands = "shot.lands", Speed = 18, Life = 0.8, Radius = 3, Harm = 24, Push = 110 },
        new() { Name = "stray-star", Sound = "star.flies", Lands = "shot.lands", Speed = 11, Life = 1.1, Radius = 4, Harm = 23, Push = 170, Bounces = 1 },
        new() { Name = "small-star", Sound = "star.flies", Lands = "shot.lands", Speed = 11, Life = 0.9, Radius = 3.5, Harm = 12, Push = 90 },
        // The bone slime's own skull (decision 0114): eight tiles out at most, and back.
        // The raven bowman's, out of a crossbow (decision 0216).
        new() { Name = "rook-bolt", Leads = 0.5, Sound = "bolt.loosed", Lands = "shot.lands", Speed = 12, Life = 0.85, Radius = 2, Harm = 13, Push = 90 },
        // A captain's, out of his cloak (decision 0264): five at once in a fan, with room between them for one who stands right.
        new() { Name = "rook-feathers", Sound = "feather.flies", Lands = "feather.lands", Speed = 9, Life = 1.0, Radius = 2.5, Harm = 13, Push = 60, Many = 5, Fan = 0.24 },
        // A bone archer's rib, and the light a hexer throws after somebody, which finds its own way, and slowly (decision 0256); and what the player looses of the same.
        new() { Name = "rib", Sound = "loose.bow", Lands = "bone.lands", Leads = 0.85, Speed = 12.5, Life = 0.85, Radius = 2.5, Harm = 9, Push = 80 },
        new() { Name = "hex", Magic = true, Sound = "hex.flies", Lands = "hex.breaks", Speed = 6.2, Life = 2.0, Radius = 4, Harm = 13, Push = 70, Seeks = 2.2 },
        // A goblin's arrow; the witch's green fire, which goes after whoever it is for, but turns so slowly that a step aside at the last moment is enough, though running straight on is not (decision 0259); and a coal out of the tongs of one from the ash, which burns where it comes down (decision 0257).
        new() { Name = "goblin-arrow", Leads = 0.6, Sound = "loose.bow", Lands = "shot.lands", Speed = 12, Life = 0.85, Radius = 2, Harm = 12, Push = 80 },
        new() { Name = "goblin-fire", Magic = true, Sound = "hex.flies", Lands = "hex.breaks", Speed = 5.8, Life = 1.6, Radius = 4, Harm = 15, Push = 60, Seeks = 2.0, Ails = Ailment.Poisoned, AilsFor = 2.5 },
        new() { Name = "hot-coal", Sound = "bomb.thrown", Bursts = "coal.bursts", Speed = 8.5, Leaps = 1, Leap = 7, Aimed = true, High = 20, Radius = 3, Burst = 0.75, Harm = 16, Push = 60, Burns = 0.5, BurnsFor = 2.2, Ails = Ailment.Burns, AilsFor = 1.5 },
        // One of the drowned has a trident, and throws it; and the player's own, which goes in and stays there until it is fetched (decision 0265).
        new() { Name = "trident", Leads = 0.5, Sound = "trident.thrown", Lands = "trident.sticks", Speed = 10.5, Life = 0.85, Radius = 3, Harm = 14, Push = 170 },
        // A cactus's thorns, three in a fan; what a pitcher spits; and both of them in the hands of somebody (decision 0266).
        // A cold flame's: what it throws burns on where it comes down. A sleepwalker's candle; and ice, three at a time (decision 0274).
        new() { Name = "cold-flame", Magic = true, Sound = "coldfire.flies", Readies = "coldfire.gathers", Lands = "coldfire.lands", Speed = 8.6, Life = 1.0, Radius = 3.5, Harm = 20, Push = 90, Leads = 0.5, Ails = Ailment.Slowed, AilsFor = 1.2, Clouds = "cold-fire" },
        new() { Name = "candle-flame", Magic = true, Sound = "coldfire.flies", Readies = "sleeper.starts", Lands = "coldfire.lands", Speed = 8.2, Life = 0.9, Radius = 2.5, Harm = 11, Push = 70, Leads = 0.4, Ails = Ailment.Burns, AilsFor = 1.4 },
        new() { Name = "ice-needles", Sound = "ice.flies", Readies = "wraith.gathers", Lands = "ice.breaks", Speed = 11, Life = 0.74, Radius = 2, Harm = 18, Push = 60, Many = 5, Fan = 0.20, Leads = 0.35, Ails = Ailment.Slowed, AilsFor = 1.4 },
        new() { Name = "cactus-thorns", Sound = "thorns.fly", Readies = "cactus.trembles", Lands = "thorn.sticks", Speed = 8.8, Life = 0.74, Radius = 2, Harm = 9, Push = 60, Many = 3, Fan = 0.26, Leads = 0.35 },
        new() { Name = "needles", Sound = "loose.bow", Lands = "thorn.sticks", Speed = 15, Life = 0.62, Radius = 2, Harm = 1, Push = 50, Many = 3, Fan = 0.17, Litters = "needles", LittersOneIn = 9 },
        new() { Name = "pitcher-orb", Sound = "pitcher.spits", Readies = "pitcher.fills", Bursts = "orb.bursts", Speed = 7.6, Leaps = 1, Leap = 7.2, Aimed = true, High = 30, Radius = 3, Burst = 0.75, Harm = 11, Push = 50, Leads = 0.6, Ails = Ailment.Poisoned, AilsFor = 4, Clouds = "sap" },
        new() { Name = "own-sap", Sound = "bomb.thrown", Bursts = "orb.bursts", Speed = 10, Leaps = 1, Leap = 7, Aimed = true, High = 22, Radius = 3, Burst = 1.1, Harm = 14, Push = 40, Clouds = "own-sap" },
        new() { Name = "own-trident", Sound = "trident.thrown", Lands = "trident.sticks", Speed = 15, Life = 0.62, Radius = 3.5, Harm = 46, Push = 190, Pierces = true, Litters = "trident" },
        // What a goblin chief has in its belt (decision 0263): three jars at once, one at whoever it is for and one to either side.
        new() { Name = "goblin-jar", Sound = "bomb.thrown", Bursts = "jar.shatters", Speed = 9.5, Leaps = 1, Leap = 8.5, Aimed = true, High = 24, Radius = 3, Burst = 0.95, Harm = 17, Push = 90, Burns = 0.9, BurnsFor = 2.6, Ails = Ailment.Burns, AilsFor = 2, Many = 3, Fan = 0.40 },
        new() { Name = "own-hex", Magic = true, Sound = "hex.flies", Lands = "hex.breaks", Speed = 8, Life = 1.5, Radius = 4.5, Harm = 24, Push = 70, Seeks = 4.5 },
        new() { Name = "ice-arrow", Sound = "loose.bow", Lands = "ice.breaks", Speed = 15, Life = 0.8, Radius = 2.5, Harm = 6, Push = 60, Chills = 2.5 },
        new() { Name = "snowball", Sound = "bomb.thrown", Lands = "shot.lands", Speed = 11, Life = 0.7, Radius = 3, Harm = 3, Push = 40, Chills = 1.5 },
        new() { Name = "bone-arrow", Sound = "loose.bow", Lands = "bone.lands", Speed = 15, Life = 0.8, Radius = 2.5, Harm = 7, Push = 80, Pierces = true },
        new() { Name = "skull", Sound = "skull.spat", Lands = "skull.knocks", Speed = 7.5, Life = 2.2, Radius = 4, Harm = 11, Push = 130, Pierces = true, Returns = true },
        // A harpoon on its line (decision 0168): eight tiles out at most, and back to the hand that threw it, with whatever it has hit.
        // A pirate's gun: five small balls in a fan, which do not get far.
        new() { Name = "small-ball", Sound = "gun.fires", Lands = "shot.lands", Speed = 21, Life = 0.33, Radius = 2, Harm = 8, Push = 105, Many = 5, Fan = 0.13 },
        new() { Name = "harpoon", Sound = "harpoon.thrown", Lands = "shot.lands", Speed = 15, Life = 1.1, Radius = 3.5, Harm = 15, Push = 0, Returns = true, Reels = true },
        // What the two wands throw (decision 0124), one thing each. A seed that opens into a flower where it falls, and holds what stands there; and a small whale of stars that goes
        // off in three leaps, and splashes at the end of each.
        new() { Name = "bloom-seed", Magic = true, Sound = "wand.bloom", Bursts = "bloom.opens", Speed = 13, Leaps = 1, Leap = 7, Aimed = true, High = 26, Burst = 1.35, Holds = 1.2, Harm = 9, Push = 0, Radius = 3 },
        // Out of the lands' chests (decision 0236): thrown and lobbed.
        // The weaver's thread; a ball of silk somebody throws; the antler, which hits harder on its way home; and rain, in a bottle (decisions 0268 and 0269).
        new() { Name = "weaver-thread", Sound = "weaver.casts", Readies = "weaver.winds", Speed = 14.5, Life = 0.50, Radius = 3, Harm = 4, Push = 0, Leads = 0.3, Hauls = true },
        new() { Name = "silk-ball", Sound = "bomb.thrown", Lands = "shot.lands", Speed = 12.5, Life = 0.62, Radius = 4, Harm = 3, Push = 0, Binds = 2.6 },
        new() { Name = "antler", Sound = "stick.thrown", Lands = "stick.knocks", Speed = 14.5, Life = 1.10, Radius = 5, Harm = 26, Push = 130, Pierces = true, Returns = true, HomeHarder = 2 },
        new() { Name = "rain-bottle", Sound = "bomb.thrown", Bursts = "bottle.breaks", Speed = 9, Leaps = 1, Leap = 6, Aimed = true, High = 24, Radius = 3, Burst = 0.3, Harm = 1, Push = 0, Clouds = "own-rain" },
        new() { Name = "throwing-stick", Sound = "stick.thrown", Lands = "stick.knocks", Speed = 13, Life = 1.15, Radius = 4.5, Harm = 13, Push = 120, Pierces = true, Returns = true },
        new() { Name = "pebble", Sound = "sling.looses", Lands = "pebble.knocks", Speed = 17, Life = 0.75, Radius = 2.5, Harm = 11, Push = 110, Bounces = 1 },
        new() { Name = "throwing-knife", Sound = "knife.thrown", Lands = "knife.sticks", Speed = 18, Life = 0.5, Radius = 2.5, Harm = 9, Push = 45, Many = 3, Fan = 0.16, Litters = "throwing-knife" },
        new() { Name = "leaf", Magic = true, Sound = "leaf.flies", Lands = "leaf.breaks", Speed = 12.5, Life = 0.66, Radius = 3.5, Harm = 8, Push = 60, Clings = 4, Sheds = 1.7, ShedsHarm = 7 },
        new() { Name = "bomb", Sound = "bomb.thrown", Bursts = "bomb.lands", Speed = 9, Leaps = 1, Leap = 6, Aimed = true, High = 20, Radius = 4, Fuse = 1.3, Blasts = 2.4, Harm = 60, Push = 260 },
        new() { Name = "fire-jar", Sound = "bomb.thrown", Bursts = "jar.shatters", Speed = 10, Leaps = 1, Leap = 7, Aimed = true, High = 22, Radius = 3, Burst = 1.2, Harm = 12, Push = 60, Burns = 1.7, BurnsFor = 6 },
        new() { Name = "glow-berry", Sound = "bomb.thrown", Bursts = "berry.sticks", Speed = 11, Leaps = 1, Leap = 9, Aimed = true, High = 18, Radius = 2, Sets = "glow-berry" },
        // From the swords there is only one of (decision 0238): the Stranger's feathers, a lump of the slime, the light of the warden's lamp, what a geode bursts into, the captain's wave, and a bee.
        new() { Name = "quill", OfABlade = true, Sound = "feather.flies", Lands = "feather.lands", Speed = 11, Life = 1.25, Radius = 3.5, Harm = 13, Push = 60, Seeks = 7.5 },
        new() { Name = "jelly-blob", OfABlade = true, Sound = "jelly.slings", Bursts = "jelly.splats", Speed = 7.2, Leaps = 2, Leap = 1.7, High = 11, Burst = 0.85, Holds = 0.55, Harm = 15, Push = 30, Radius = 4 },
        new() { Name = "lamp-arc", OfABlade = true, Sound = "light.cuts", Lands = "light.breaks", Speed = 14, Life = 0.40, Radius = 9, Harm = 30, Push = 110, Pierces = true },
        new() { Name = "splinter", OfABlade = true, Sound = "splinters.fly", Lands = "splinter.lands", Speed = 13, Life = 0.30, Radius = 2.5, Harm = 20, Push = 70 },
        new() { Name = "tide", OfABlade = true, Sound = "water.flies", Bursts = "water.bursts", Speed = 9, Life = 0.62, Radius = 5, Harm = 30, Push = 210, Burst = 1.05 },
        new() { Name = "blade-bee", OfABlade = true, Sound = "bee.leaves", Speed = 7, Life = 3.2, Radius = 4, Harm = 8, Push = 15, Pierces = true, Seeks = 9, Again = 0.45 },
        // Of the five shooters there is only one of (decision 0247): the captain's bolt; an arrow of light, and the moth it is once the bow is drawn full; the plate off the old shell; an arrow with silk on it, that winds itself round their legs. And a crane of paper, that is no shot (Kit.Cranes.cs) but hits as one.
        new() { Name = "black-bolt", Sound = "crossbow.looses", Lands = "bolt.strikes", Speed = 24, Life = 0.55, Radius = 3, Harm = 60, Push = 60, Nails = 1.8, Carries = 7, Against = 22 },
        new() { Name = "moon-arrow", Sound = "moon.looses", Lands = "moon.fades", Speed = 17, Life = 0.7, Radius = 2.5, Harm = 24, Push = 70 },
        new() { Name = "moon-moth", Sound = "moth.flies", Lands = "moth.breaks", Speed = 21, Life = 0.72, Radius = 8, Harm = 88, Push = 130, Pierces = true },
        new() { Name = "skimmer", Sound = "skimmer.thrown", Lands = "skimmer.knocks", Speed = 15, Life = 0.95, Radius = 5, Harm = 27, Push = 80, Returns = true, Skips = 4, SkipsFar = 5.5 },
        new() { Name = "silk-arrow", Sound = "silk.looses", Lands = "shot.lands", Speed = 17, Life = 0.7, Radius = 2.5, Harm = 38, Push = 60, Binds = 2.4 },
        // Out of the chests of the far lands (decision 0283): a snowball off a sling, a ball as large as a fist, a disc of gold-bronze, and a pair of sticks that go both ways at once.
        new() { Name = "slung-snow", Sound = "sling.looses", Lands = "shot.lands", Speed = 17, Life = 0.66, Radius = 3, Harm = 26, Push = 70, Chills = 1.6 },
        new() { Name = "cannon-shot", Sound = "cannon.fires", Lands = "cannon.lands", Speed = 19, Life = 0.60, Radius = 4.5, Harm = 122, Push = 560 },
        new() { Name = "discus", Sound = "skimmer.thrown", Lands = "skimmer.knocks", Speed = 15.5, Life = 0.95, Radius = 5, Harm = 44, Push = 90, Returns = true, Skips = 3, SkipsFar = 4.5 },
        new() { Name = "twin-stick", Sound = "stick.thrown", Lands = "stick.knocks", Speed = 14, Life = 1.0, Radius = 5, Harm = 36, Push = 120, Pierces = true, Returns = true, Many = 2, BothWays = true },
        new() { Name = "paper-crane", Speed = 20, Harm = 22, Push = 70, Burst = 1.0 },
        new() { Name = "star-calf", Magic = true, Sound = "wand.breach", Bursts = "calf.splashes", Speed = 6.2, Leaps = 3, Leap = 2.6, High = 25, Burst = 1.3, Harm = 11, Push = 170, Radius = 4 },
        // What only one kind of creature leaves (Shots.Rares.cs, decision 0284).
        .. OfTheRares(),
        // Arms for every way of fighting (Shots.Arsenal.cs, decision 0285).
        .. OfTheArsenal(),
    ];

    static readonly Dictionary<string, ShotKind> byName = All.ToDictionary(k => k.Name);

    public static ShotKind? Named(string name) => byName.GetValueOrDefault(name);
}
