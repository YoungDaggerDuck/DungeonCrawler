// What the places of people and of old things are furnished with (milestone 29, decision 0215; Structures.Sites.Folk.cs lays them; Tiles.cs is the hub): the hermit's stove, books and kettle, and so on, a section to a place. What lies over several tiles is one
// thing (TileKind.Wide, Deep), whose state says which part of it a tile is. Nothing of it is taken away unless its line says so: it belongs to whoever lives there. ObjectArt.Props.cs has their pictures.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    // ---- The hermit's ----

    /// <summary>An iron stove, his books, his desk, candles, a sack, and his bed.</summary>
    public const ushort HermitStove = LastMine + 1, HermitBooks = LastMine + 2, HermitDesk = LastMine + 3, HermitCandles = LastMine + 4, HermitSack = LastMine + 5, HermitBed = LastMine + 6;

    /// <summary>A rug, three tiles by two, which lies on the floor: its state says which of the six a tile is.</summary>
    public const ushort HermitRug = LastMine + 7;

    /// <summary>The kettle one puts three things in: its state says what it looks like (Brews).</summary>
    public const ushort Kettle = LastMine + 8;

    // ---- A raven camp's (CampPlan.cs, decision 0216) ----

    /// <summary>A thieves' tent, two tiles by two: its state says which of all tents it is (Tents.cs). With all of them gone, so is the camp.</summary>
    public const ushort RavenTent = LastMine + 9;

    /// <summary>Their fire in its ring of stones, two tiles broad: burning, and gone out.</summary>
    public const ushort CampFire = LastMine + 10, CampFireOut = LastMine + 11;

    /// <summary>A log to sit on, somebody's good chair, a sack, and their cloth on a pole.</summary>
    public const ushort CampBench = LastMine + 12, CampChair = LastMine + 13, CampSack = LastMine + 14, RavenBanner = LastMine + 16;

    /// <summary>A palisade: logs with their points up, that joins its neighbours and the rock as every fence does (TileKind.Joins), and that no shot flies over. It can be taken home.</summary>
    public const ushort Palisade = LastMine + 15;

    /// <summary>The bell that wakes all of them.</summary>
    public const ushort CampBell = LastMine + 17;

    /// <summary>What they have carried together, and a crate with a game on it: both are struck open.</summary>
    public const ushort CampLoot = LastMine + 18, CampDice = LastMine + 19;

    /// <summary>A cage, three tiles by two: shut (0) or open (1), and who is in it is the camp's to say (Game.Sim's Camps).</summary>
    public const ushort CampCage = LastMine + 20;

    /// <summary>The gate in their palisade: over three tiles, drawn from the middle one, and one walks through under it. Its lamps burn while they are about, and are out when the camp is beaten.</summary>
    public const ushort CampGate = LastMine + 21, CampGateOut = LastMine + 22;

    // ---- The slime that ate a chest (Game.Sim's Gulps, decision 0218) ----

    /// <summary>The middle of it, whose state says how much of its supper it has spat out; and the rest of the floor it lies on. Neither is drawn: the client draws the slime.</summary>
    public const ushort Gulp = LastMine + 23, GulpSide = LastMine + 24;

    // ---- The blind lake (decision 0221) ----

    /// <summary>Weed that is dim until somebody goes by, along its shores; and a chest on its bottom, which nobody sees but by the light over it, and nobody gets at but with a line (Game.Sim's Angling).</summary>
    public const ushort LightWeed = LastMine + 25, SunkenChest = LastMine + 26;

    // ---- The drowned room (decision 0228) ----

    /// <summary>The post the chain hangs on, whose state is how far it is pulled (0 to 3); the chest under the water, whose state is how far its lid has given (3 is open), and what its picture reaches over; and the floor of the basin, dry, and under water. The state of either is which tile of its picture it is (DrownedPlan.cs, Game.Sim's Drowned.cs).</summary>
    public const ushort DrownedPost = LastMine + 27, DrownedChest = LastMine + 28, DrownedChestSide = LastMine + 29, DrownedFloor = LastMine + 30, DrownedWater = LastMine + 31;

    /// <summary>A tile taken up by an old shell while it sleeps, which the client draws (decision 0229, OldShellPlan.cs, Game.Sim's OldShells.cs).</summary>
    public const ushort OldShellSide = LastMine + 32;

    /// <summary>A mine's gallery boarded up (decision 0232): the middle of it, over the rails, whose picture is all three tiles broad (its state 1 once it has cracked); either side of that, which nobody sees; and what is left at a side once somebody has gone through it (its state 0 to the west, 1 to the east).</summary>
    public const ushort MineBoards = LastMine + 33, MineBoardsSide = LastMine + 34, MineBoardsLeft = LastMine + 35;

    /// <summary>A berry that glows where it was thrown; and one tile of a bridge that was rolled out: a floor that bears somebody over water, or over nothing (decision 0236, Game.Sim's Sim/Kit). The bridge's state is which way it runs, and which of its ends it is (BridgeDown, BridgeNear, BridgeFar).</summary>
    public const ushort GlowBerry = LastMine + 36, RollBridge = LastMine + 37;

    /// <summary>What the state of a tile of a rolled-out bridge says: that it runs down the screen and not across it; that it is its west end (its north one, if it runs down); that it is its east end (its south one).</summary>
    public const byte BridgeDown = 1, BridgeNear = 2, BridgeFar = 4;

    /// <summary>What the small halls are paved with (decision 0219 and those after it): slabs as the old paving is, but nobody takes a hall for the temple by them (Biomes.cs, what a place is felt from).</summary>
    public const ushort HallPaving = LastMine + 38, HallPavingBroken = LastMine + 39;

    /// <summary>The water round the island in the ash (decision 0230): a hot spring's to look at, and too deep and too hot for anybody.</summary>
    public const ushort ScaldWater = LastMine + 40;

    /// <summary>A sword in the sand of the hidden beach, and one in a hive (decision 0238; Game.Sim's Sites.Swords.cs).</summary>
    public const ushort SandSword = LastMine + 41, HiveSword = LastMine + 42;

    // ---- A goblin camp's (CampPlan.Goblins.cs, decision 0258) ----

    /// <summary>A goblins' hut, two tiles by two: its state says of what it is (HutOf), and whether there is a fire in it. With all of them gone, so is the camp.</summary>
    public const ushort GoblinHut = LastMine + 43;

    /// <summary>Their tower, two tiles by two, in which one of them is up (CampAct.Perches): shots go between its posts. It comes down, and so does whoever is up there.</summary>
    public const ushort GoblinTower = LastMine + 44;

    /// <summary>Fish on a rack; what they have taken, on a heap; and a skull on a stake.</summary>
    public const ushort GoblinRack = LastMine + 45, GoblinLoot = LastMine + 46, GoblinStake = LastMine + 47;

    /// <summary>The witch's fire in an iron basket: it burns green, and can be taken home.</summary>
    public const ushort WitchFire = LastMine + 48;

    /// <summary>The lantern of a lantern-keeper on its crook, set down (decision 0265).</summary>
    public const ushort KeepersLantern = LastMine + 49;

    /// <summary>A snapper's jaws, laid out: open, and shut on something, from which they open again by themselves (decision 0266; Traps.cs).</summary>
    public const ushort SnapTrap = LastMine + 50, SnapTrapShut = LastMine + 51;

    /// <summary>A torch that rain has put out (decision 0269): it burns again once it is dry.</summary>
    public const ushort WetTorch = LastMine + 52;

    /// <summary>How many huts there are of each land's sort, in the order of their pictures: of hides over poles, of basalt, half a boat; and what a hut's state says more of one in which no fire burns.</summary>
    public const int HutsOfHides = 2, HutsOfBasalt = 2, HutsOfBoats = 3, HutsInAll = HutsOfHides + HutsOfBasalt + HutsOfBoats, HutCold = 8;

    /// <summary>What a hut's state says over its part: which picture, for the so-manieth hut of a camp in a land.</summary>
    public static int HutOf(CampLand land, int number) => land switch { CampLand.Ash => HutsOfHides + number % HutsOfBasalt, CampLand.Shore => HutsOfHides + HutsOfBasalt + number % HutsOfBoats, _ => number % HutsOfHides };

    /// <summary>A dome of glass for an insect or a small animal, whose state is who is in it, one more than its page (Netted.cs), or 0 with nobody (decision 0270): the second for one that shines; and a lamp of three fireflies.</summary>
    public const ushort GlassDome = WetTorch + 1, GlassDomeLit = WetTorch + 2, FireflyLamp = WetTorch + 3;

    /// <summary>The last of these tiles.</summary>
    public const ushort LastProp = FireflyLamp;

    /// <summary>True for what belongs to those who live in a camp.</summary>
    public static bool IsOfACamp(ushort tile) => tile is >= RavenTent and <= CampGateOut or >= GoblinHut and <= WitchFire;

    static TileKind[] PropKinds() =>
    [
        new() { Id = HermitStove, Name = "hermit-stove", Title = "Stove", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Light = new LightKind(4.4, new Rgba(255, 168, 92), Flicker: 0.08), Fire = true },
        new() { Id = HermitBooks, Name = "hermit-books", Title = "Books", Layer = TileLayer.Object, Family = "wood", Blocks = true, Wide = 2 },
        new() { Id = HermitDesk, Name = "hermit-desk", Title = "Desk", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Light = new LightKind(3.8, new Rgba(255, 206, 132), Flicker: 0.05) },
        new() { Id = HermitCandles, Name = "hermit-candles", Title = "Candles", Layer = TileLayer.Object, Family = "metal", Blocks = true, Light = new LightKind(6.4, new Rgba(255, 206, 132), Flicker: 0.05) },
        new() { Id = HermitSack, Name = "hermit-sack", Title = "Sack", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true },
        new() { Id = HermitBed, Name = "hermit-bed", Title = "His bed", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Deep = 2 },
        new() { Id = HermitRug, Name = "hermit-rug", Title = "Rug", Layer = TileLayer.Object, Family = "leaf", Flat = true },
        new() { Id = Kettle, Name = "kettle", Title = "Kettle", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Light = new LightKind(4.6, new Rgba(255, 150, 78), Flicker: 0.1), Fire = true, Handy = 30 },

        new() { Id = RavenTent, Name = "raven-tent", Title = "Thieves' tent", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Wide = 2, Deep = 2, Health = 70, Drops = "raven-feather", DropsUpTo = 3 },
        new() { Id = CampFire, Name = "camp-fire", Title = "Thieves' fire", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Wide = 2, Health = 80, Threshold = 10, Drops = "stone", DropCount = 3, DropsUpTo = 5, Light = new LightKind(10, new Rgba(255, 158, 76), Flicker: 0.08), Fire = true },
        new() { Id = CampFireOut, Name = "camp-fire-out", Title = "Cold fireplace", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Wide = 2, Health = 80, Threshold = 10, Drops = "stone", DropCount = 3, DropsUpTo = 5 },
        new() { Id = CampBench, Name = "camp-bench", Title = "Log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 40, Drops = "wood", DropCount = 2, DropsUpTo = 3 },
        new() { Id = CampChair, Name = "camp-chair", Title = "Somebody's chair", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 30, Drops = "wood" },
        new() { Id = CampSack, Name = "camp-sack", Title = "Sack", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 20, Hoard = "camp-sack" },
        new() { Id = Palisade, Name = "palisade", Title = "Palisade", Layer = TileLayer.Object, Family = "wood", Blocks = true, Joins = true, Health = 60, Drops = "palisade" },
        new() { Id = RavenBanner, Name = "raven-banner", Title = "Thieves' banner", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 30, Drops = "raven-feather" },
        new() { Id = CampBell, Name = "camp-bell", Title = "Alarm bell", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Health = 60, Drops = "wood", Handy = 28 },
        new() { Id = CampLoot, Name = "camp-loot", Title = "Loot", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Wide = 2, Health = 24, Hoard = "camp-loot" },
        new() { Id = CampDice, Name = "camp-dice", Title = "Crate with dice on it", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 24, Hoard = "camp-dice" },
        new() { Id = CampCage, Name = "camp-cage", Title = "Cage", Layer = TileLayer.Object, Family = "metal", Blocks = true, Wide = 3, Deep = 2, Handy = 34 },
        new() { Id = CampGate, Name = "camp-gate", Title = "Thieves' gate", Layer = TileLayer.Object, Family = "wood", Health = 60, Drops = "wood", DropCount = 4, DropsUpTo = 6, Light = new LightKind(6.5, new Rgba(255, 176, 92), Flicker: 0.06) },
        new() { Id = CampGateOut, Name = "camp-gate-out", Title = "Thieves' gate", Layer = TileLayer.Object, Family = "wood", Health = 60, Drops = "wood", DropCount = 4, DropsUpTo = 6 },


        new() { Id = Gulp, Name = "gulp", Title = "Something large, asleep", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Unseen = true },
        new() { Id = GulpSide, Name = "gulp-side", Title = "Something large, asleep", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Unseen = true },
        new() { Id = LightWeed, Name = "light-weed", Title = "Light weed", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "light-weed" },
        new() { Id = SunkenChest, Name = "sunken-chest", Title = "Something on the bottom", Layer = TileLayer.Object, Family = "wood", Unseen = true },
        new() { Id = DrownedPost, Name = "drowned-post", Title = "Chain", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Handy = 32 },
        new() { Id = DrownedChest, Name = "drowned-chest", Title = "Sunken chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Handy = 34, Light = new LightKind(2.2, new Rgba(120, 214, 190)) },
        new() { Id = DrownedChestSide, Name = "drowned-chest-side", Title = "Sunken chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Unseen = true },
        new() { Id = DrownedFloor, Name = "drowned-floor", Title = "Mosaic", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = DrownedWater, Name = "drowned-water", Title = "Deep water", Layer = TileLayer.Ground, Family = "water", Edge = true, Rank = 5 },
        new() { Id = OldShellSide, Name = "old-shell-side", Title = "Mossy hill", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        new() { Id = MineBoards, Name = "mine-boards", Title = "Boarded up", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 140, Threshold = 10, Drops = "wood", DropCount = 4, DropsUpTo = 7, Leaves = "" },
        new() { Id = MineBoardsSide, Name = "mine-boards-side", Title = "Boarded up", Layer = TileLayer.Object, Family = "wood", Blocks = true, Unseen = true },
        new() { Id = MineBoardsLeft, Name = "mine-boards-left", Title = "Broken boards", Layer = TileLayer.Object, Family = "wood", Health = 30, Threshold = 10, Drops = "wood", DropCount = 1, DropsUpTo = 2 },
        new() { Id = GlowBerry, Name = "glow-berry", Title = "Glow berry", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "glow-berry", Light = new LightKind(4.2, new Rgba(118, 232, 214)) },
        new() { Id = RollBridge, Name = "roll-bridge", Title = "Rolled-out bridge", Layer = TileLayer.Floor, Family = "wood", Health = 30, Threshold = 10, Drops = "wood", Bears = true },
        new() { Id = HallPaving, Name = "hall-paving", Title = "Old paving", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = HallPavingBroken, Name = "hall-paving-broken", Title = "Broken paving", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = ScaldWater, Name = "scald-water", Title = "Scalding water", Layer = TileLayer.Ground, Family = "water", Edge = true },
        new() { Id = SandSword, Name = "sand-sword", Title = "A hilt in the sand", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Handy = 30, Light = new LightKind(2.4, new Rgba(118, 186, 255)) },
        new() { Id = HiveSword, Name = "hive-sword", Title = "A hive with a sword in it", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Handy = 30 },
        new() { Id = GoblinHut, Name = "goblin-hut", Title = "Goblin hut", Layer = TileLayer.Object, Family = "wood", Blocks = true, Wide = 2, Deep = 2, Health = 90, Drops = "rag", DropsUpTo = 3 },
        new() { Id = GoblinTower, Name = "goblin-tower", Title = "Lookout tower", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Deep = 2, Health = 130, Threshold = 10, Drops = "wood", DropCount = 4, DropsUpTo = 7, Light = new LightKind(2.6, new Rgba(92, 218, 132), Flicker: 0.05) },
        new() { Id = GoblinRack, Name = "goblin-rack", Title = "Fish on a rack", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 30, Hoard = "goblin-rack", Light = new LightKind(2.4, new Rgba(255, 140, 70), Flicker: 0.05) },
        new() { Id = GoblinLoot, Name = "goblin-loot", Title = "What they took", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Wide = 2, Health = 24, Hoard = "goblin-loot" },
        new() { Id = GoblinStake, Name = "goblin-stake", Title = "Skull on a stake", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 30, Drops = "bone", DropsUpTo = 2 },
        new() { Id = WitchFire, Name = "witch-fire", Title = "Witch's fire", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Health = 20, Drops = "witch-fire", Light = new LightKind(8, new Rgba(92, 226, 140), Flicker: 0.08), Fire = true },
        new() { Id = KeepersLantern, Name = "keepers-lantern", Title = "Keeper's lantern", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Health = 20, Drops = "keepers-lantern", Light = new LightKind(8.5, new Rgba(255, 190, 104), Flicker: 0.03) },
        new() { Id = SnapTrap, Name = "snap-trap", Title = "Snapper's jaws", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "snap-trap" },
        new() { Id = SnapTrapShut, Name = "snap-trap-shut", Title = "Snapper's jaws", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "snap-trap" },
        new() { Id = WetTorch, Name = "wet-torch", Title = "Wet torch", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "torch" },
        new() { Id = GlassDome, Name = "glass-dome", Title = "Glass dome", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 1, Drops = "glass-dome" },
        new() { Id = GlassDomeLit, Name = "glass-dome-lit", Title = "Glass dome", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 1, Drops = "glass-dome", Light = new LightKind(3.4, new Rgba(206, 246, 150), Flicker: 0.05) },
        new() { Id = FireflyLamp, Name = "firefly-lamp", Title = "Firefly lamp", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 1, Drops = "firefly-lamp", Light = new LightKind(5.4, new Rgba(214, 250, 140), Flicker: 0.05) },
    ];
}
