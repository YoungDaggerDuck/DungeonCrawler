// Insects and small animals (decision 0270; Creatures.cs is the hub): to let be, to catch with a net, or to strike. The owner chose them on 31 December 2026, and what each does is what its card said: it stands beside each here. Netted.cs says what each is once it is in a net.
//
// They are critters, which fight with nobody, with one habit each: small wings that go to something (Fancies, States/Flit.cs), a leap or a run when somebody comes near (Shy, and Pauses between two), a ball (Curls), a dart (Darts), a row behind a mother (Files).

namespace Game.Content;

public static partial class Creatures
{
    /// <summary>The first of them, and so many as there are beside the butterfly, which was there before them.</summary>
    public const ushort FirstSmall = Drizzle + 1, SmallCount = 33;

    public const ushort ButterflyBlue = FirstSmall, ButterflyRose = FirstSmall + 1, ButterflyMoon = FirstSmall + 2, ButterflyAsh = FirstSmall + 3, ButterflyGold = FirstSmall + 4, Ladybird = FirstSmall + 5, LadybirdGold = FirstSmall + 6, Grasshopper = FirstSmall + 7, GrasshopperGold = FirstSmall + 8,
        Dragonfly = FirstSmall + 9, DragonflyBlue = FirstSmall + 10, DragonflyRed = FirstSmall + 11, DragonflyGold = FirstSmall + 12, Hedgehog = FirstSmall + 13, Duck = FirstSmall + 14, Drake = FirstSmall + 15, Duckling = FirstSmall + 16, PondSkater = FirstSmall + 17, Newt = FirstSmall + 18,
        LampMoth = FirstSmall + 19, SkullMoth = FirstSmall + 20, Roller = FirstSmall + 21, CaveCricket = FirstSmall + 22, Glowworm = FirstSmall + 23, Mouse = FirstSmall + 24, MouseGold = FirstSmall + 25, Firefly = FirstSmall + 26, Emberfly = FirstSmall + 27, Scorpling = FirstSmall + 28,
        HermitCrab = FirstSmall + 29, HermitCrabCup = FirstSmall + 30, HermitCrabSkull = FirstSmall + 31, HermitCrabHelmet = FirstSmall + 32;

    /// <summary>True for one of them, the butterfly too: its pictures are FoeDrawings', and Scene.Small.cs shows it.</summary>
    public static bool IsSmall(ushort kind) => kind is >= FirstSmall and < FirstFarSmall + FarSmallCount or Butterfly;

    /// <summary>True for a butterfly of any coat; for a hermit crab in any house; for one that hangs over water.</summary>
    public static bool IsButterfly(ushort kind) => kind is >= ButterflyBlue and <= ButterflyGold or Butterfly;
    public static bool IsHermitCrab(ushort kind) => kind is >= HermitCrab and <= HermitCrabHelmet;
    public static bool IsDragonfly(ushort kind) => kind is >= Dragonfly and <= DragonflyGold;

    // (Made when they are asked for: a table kept in another file of this class would not be there yet.)
    static string[] OnGrass => ["sky-grass", "sky-dark-grass", "sky-earth", "sky-petalfall", "grove-grass", "grove-dark-grass"];
    static string[] OnPonds => ["pool-water", "still-water", "brook-water", "grove-water", "spring-water"];
    static string[] UnderARoof => ["earth-ground", "stone-ground", "loam", "ash", "silt", "grass", "slate-ground", "deeprock-ground", "column-ground", "blown-sand", "sandstone-ground"];

    static CreatureKind[] Smalls()
    {
        CreatureKind Each(ushort id, string name, string title, double radius = 0.2) => new() { Id = id, Name = name, Title = title, Family = "critter", Health = 1, Radius = radius, Speed = 40, Notices = 0, Critter = true, Small = true };
        CreatureKind Coat(ushort id, string name, string title) => Each(id, name, title) with { Plural = title.Replace("fly", "flies"), Flies = true, Speed = 78, Fancies = Fancy.Flowers, Keeps = OnGrass, Golden = "butterfly-gold" };
        CreatureKind Hangs(ushort id, string name, string title) => Each(id, name, title) with { Plural = title.Replace("fly", "flies"), Flies = true, Speed = 330, Darts = 0.42, Restless = 0.6, Keeps = OnPonds, Golden = "dragonfly-gold" };
        CreatureKind Crab(ushort id, string name, string title) => Each(id, name, title, 0.24) with { Plural = title.Replace("Crab", "Crabs").Replace("crab", "crabs"), Speed = 24, Restless = 0.75, Curls = 1.5, Keeps = ["shore-sand", "beach-sand"] };
        return
        [
            // "One butterfly, a coat for every land. From flower to flower." (The one of the sun is Creatures.cs's.)
            Coat(ButterflyBlue, "butterfly-blue", "Blue butterfly"), Coat(ButterflyRose, "butterfly-rose", "Rose butterfly"),
            Coat(ButterflyMoon, "butterfly-moon", "Moon butterfly") with { Keeps = ["silver-grass"] }, Coat(ButterflyAsh, "butterfly-ash", "Ash butterfly") with { Keeps = ["ash", "column-ground"] },
            Coat(ButterflyGold, "butterfly-gold", "Golden butterfly") with { Keeps = [], Golden = "" },
            // "On flowers. A little luck for as long as you carry one." It sits for long, and does not fly far.
            Each(Ladybird, "ladybird", "Ladybird", 0.16) with { Flies = true, Speed = 62, Fancies = Fancy.Flowers, SitsFrom = 6, SitsTo = 14, Keeps = OnGrass, Golden = "ladybird-gold" },
            Each(LadybirdGold, "ladybird-gold", "Golden ladybird", 0.16) with { Flies = true, Speed = 62, Fancies = Fancy.Flowers, SitsFrom = 6, SitsTo = 14 },
            // "Sits in the grass until you are near, then leaps three tiles."
            Each(Grasshopper, "grasshopper", "Grasshopper") with { Flies = true, Speed = 16, Restless = 0.12, Shy = 2.2, FleeFor = 0.46, FleeSpeed = 104, Pauses = 0.75, Keeps = OnGrass, Call = "grasshopper.rubs", Hushes = 2.8, Golden = "grasshopper-gold" },
            Each(GrasshopperGold, "grasshopper-gold", "Golden grasshopper") with { Flies = true, Speed = 16, Restless = 0.12, Shy = 2.4, FleeFor = 0.46, FleeSpeed = 112, Pauses = 0.6, Keeps = OnGrass },
            // "Hangs still over the water, then is elsewhere. Swing while it hangs." Over ponds, over a brook, over the spring of an oasis.
            Hangs(Dragonfly, "dragonfly", "Dragonfly"), Hangs(DragonflyBlue, "dragonfly-blue", "Blue dragonfly"), Hangs(DragonflyRed, "dragonfly-red", "Red dragonfly"), Hangs(DragonflyGold, "dragonfly-gold", "Golden dragonfly") with { Golden = "" },
            // "Out and about on its own business. Come near and it is a ball."
            Each(Hedgehog, "hedgehog", "Hedgehog", 0.28) with { Speed = 22, Restless = 0.8, Curls = 1.8, Keeps = OnGrass, Call = "hedgehog.snuffles" },
            // "A mother and her row. They swim after her, and after whoever has bread. The drake has the green head."
            Each(Duck, "duck", "Duck", 0.3) with { Flies = true, Files = true, Family = "duck", Speed = 30, Restless = 0.7, Keeps = OnPonds, Begs = 7, Call = "duck.quacks" }, Each(Drake, "drake", "Drake", 0.3) with { Flies = true, Files = true, Family = "duck", Speed = 32, Restless = 0.7, Keeps = OnPonds, Begs = 7 },
            Each(Duckling, "duckling", "Duckling", 0.18) with { Flies = true, Files = true, Family = "duck", Speed = 36, Restless = 0.7, Keeps = OnPonds, Begs = 7, Call = "duckling.peeps" },
            // "One runs on the water, one wriggles through the mud beside it."
            Each(PondSkater, "pond-skater", "Pond skater") with { Flies = true, Speed = 190, Darts = 0.20, Restless = 0.7, Keeps = OnPonds }, Each(Newt, "newt", "Newt", 0.22) with { Speed = 34, Restless = 0.5, Shy = 1.6, FleeFor = 0.7, FleeSpeed = 82, Pauses = 0.6, Keeps = ["silt", "sky-silt", "stepping-stone"] },
            // "Comes to any light. Set down a torch and wait: that is how you catch it." And the one of the graves.
            Each(LampMoth, "lamp-moth", "Lamp moth") with { Flies = true, Speed = 86, Fancies = Fancy.Lights, SitsFrom = 3, SitsTo = 8 }, Each(SkullMoth, "skull-moth", "Skull moth") with { Flies = true, Speed = 62, Fancies = Fancy.Home, SitsFrom = 1, SitsTo = 4 },
            // "Touch it and it is a ball, and rolls away."
            Each(Roller, "roller", "Roller", 0.22) with { Speed = 22, Restless = 0.7, Shy = 1.3, FleeFor = 1.5, FleeSpeed = 78, Pauses = 1.2, Keeps = UnderARoof },
            // "You hear it before you see it. It stops when you come near."
            Each(CaveCricket, "cave-cricket", "Cave cricket") with { Flies = true, Speed = 18, Restless = 0.08, Shy = 1.4, FleeFor = 0.40, FleeSpeed = 96, Pauses = 1.1, Keeps = UnderARoof, Call = "cricket.sings", Hushes = 3.4 },
            // "Sits on roots and walls and gives a little light."
            Each(Glowworm, "glowworm", "Glowworm", 0.18) with { Speed = 7, Restless = 0.5, Keeps = UnderARoof },
            // "Lives where sacks and chests stand. See one, and something is near."
            Each(Mouse, "mouse", "Mouse") with { Plural = "Mice", Speed = 56, Restless = 0.45, Shy = 3.2, FleeFor = 0.9, FleeSpeed = 100, Pauses = 0.5, Call = "mouse.squeaks", Golden = "mouse-gold" }, Each(MouseGold, "mouse-gold", "Golden mouse") with { Plural = "Golden mice", Speed = 56, Restless = 0.45, Shy = 3.4, FleeFor = 0.9, FleeSpeed = 106, Pauses = 0.4 },
            // "By the dozen in dark green places. They blink in waves." And "the same with a coal for a tail. Struck, it sets fire to what is beside it."
            Each(Firefly, "firefly", "Firefly", 0.18) with { Plural = "Fireflies", Flies = true, Speed = 34, Fancies = Fancy.Home, SitsFrom = 0.2, SitsTo = 1.6 }, Each(Emberfly, "emberfly", "Emberfly", 0.18) with { Plural = "Emberflies", Flies = true, Speed = 42, Fancies = Fancy.Home, SitsFrom = 0.2, SitsTo = 1.2 },
            // "Under stones in the desert. Lifts its sting when you are near."
            Each(Scorpling, "scorpling", "Scorpling", 0.24) with { Speed = 26, Restless = 0.6, Curls = 2.0, Keeps = ["sky-silt", "blown-sand", "sandstone-ground", "sky-sandstone"] },
            // "Lives in what it finds: a shell, a mug, a skull, somebody's helmet."
            Crab(HermitCrab, "hermit-crab", "Hermit crab"), Crab(HermitCrabCup, "hermit-crab-cup", "Crab in a mug"), Crab(HermitCrabSkull, "hermit-crab-skull", "Crab in a skull"), Crab(HermitCrabHelmet, "hermit-crab-helmet", "Crab in a helmet"),
        ];
    }
}
