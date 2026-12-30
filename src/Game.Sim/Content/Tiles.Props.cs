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

    // ---- The glowcap hollow (decision 0222) ----

    /// <summary>A glowcap that is mostly stalk; and a low broad one that throws whoever steps on it (Game.Sim's Sites.Bounce.cs).</summary>
    public const ushort TallGlowcap = LastMine + 27, BounceCap = LastMine + 28;

    // ---- The singing stones of a geode (decision 0224) ----

    /// <summary>The great crystal, shut and sprung open, in the four colours of crystal (Hues.cs); and the five that sing, from the lowest: red, amber, green, blue, pale (Game.Sim's Chimes.cs).</summary>
    public const ushort GreatCrystalFirst = LastMine + 29, GreatCrystalOpenFirst = LastMine + 33, ChimeFirst = LastMine + 37;

    /// <summary>What the five are called after their colours, and the light of each.</summary>
    public static string[] ChimeNames => ["red", "amber", "green", "blue", "pale"];
    public static Rgba[] ChimeLights => [new(255, 116, 96), new(255, 190, 84), new(112, 226, 120), new(104, 176, 255), new(222, 232, 250)];

    // ---- The place of five fires (decision 0226) ----

    /// <summary>A bowl of coals, burning, and burnt out; the chest in the middle, whose state is how many of its seals are alight, and what stands on either side of its tile; and the ground with the rings in it, whose state is which part of them (VigilPlan.cs, Game.Sim's Vigils.cs).</summary>
    public const ushort Brazier = LastMine + 42, BrazierLit = LastMine + 43, BrazierSpent = LastMine + 44, VigilChest = LastMine + 45, VigilChestSide = LastMine + 46, VigilRing = LastMine + 47;

    // ---- The house of yesterday (decision 0227) ----

    /// <summary>A tile taken up by something that stands in the hall, which the client draws; the lantern's stone; rubble in the room beside the hall; and the chest that is there in the lantern's light alone, whose state is 1 once it is open (YesterdayPlan.cs, Game.Sim's Yesterdays.cs).</summary>
    public const ushort YesterThing = LastMine + 48, YesterPlinth = LastMine + 49, YesterRubble = LastMine + 50, YesterChest = LastMine + 51;

    // ---- The drowned room (decision 0228) ----

    /// <summary>The post the chain hangs on, whose state is how far it is pulled (0 to 3); the chest under the water, whose state is how far its lid has given (3 is open), and what its picture reaches over; and the floor of the basin, dry, and under water. The state of either is which tile of its picture it is (DrownedPlan.cs, Game.Sim's Drowned.cs).</summary>
    public const ushort DrownedPost = LastMine + 52, DrownedChest = LastMine + 53, DrownedChestSide = LastMine + 54, DrownedFloor = LastMine + 55, DrownedWater = LastMine + 56;

    /// <summary>A tile taken up by an old shell while it sleeps, which the client draws (decision 0229, OldShellPlan.cs, Game.Sim's OldShells.cs).</summary>
    public const ushort OldShellSide = LastMine + 57;

    /// <summary>A stone in scalding water that bears somebody for a moment: a ground, and what is on it while it is down, which nobody sees (decision 0230, Game.Sim's Sites.Steps.cs).</summary>
    public const ushort BasaltStep = LastMine + 58, BasaltStepDown = LastMine + 59;

    /// <summary>A mine's gallery boarded up (decision 0232): the middle of it, over the rails, whose picture is all three tiles broad (its state 1 once it has cracked); either side of that, which nobody sees; and what is left at a side once somebody has gone through it (its state 0 to the west, 1 to the east).</summary>
    public const ushort MineBoards = LastMine + 60, MineBoardsSide = LastMine + 61, MineBoardsLeft = LastMine + 62;

    /// <summary>The great bell, over the middle of three tiles, and what is on either side of that (decision 0234): nobody sees the tiles, for it swings (Rendering/Scene.Bell.cs).</summary>
    public const ushort GreatBell = LastMine + 63, GreatBellSide = LastMine + 64;

    /// <summary>A berry that glows where it was thrown; and one tile of a bridge that was rolled out: a floor that bears somebody over water, or over nothing (decision 0236, Game.Sim's Sim/Kit). The bridge's state is which way it runs, and which of its ends it is (BridgeDown, BridgeNear, BridgeFar).</summary>
    public const ushort GlowBerry = LastMine + 65, RollBridge = LastMine + 66;

    /// <summary>What the state of a tile of a rolled-out bridge says: that it runs down the screen and not across it; that it is its west end (its north one, if it runs down); that it is its east end (its south one).</summary>
    public const byte BridgeDown = 1, BridgeNear = 2, BridgeFar = 4;

    /// <summary>What the small halls are paved with (decision 0219 and those after it): slabs as the old paving is, but nobody takes a hall for the temple by them (Biomes.cs, what a place is felt from).</summary>
    public const ushort HallPaving = LastMine + 67, HallPavingBroken = LastMine + 68;

    /// <summary>The water of the island in the ash (decision 0230): a hot spring's to look at, and nobody's bath.</summary>
    public const ushort ScaldWater = LastMine + 69;

    /// <summary>The last of these tiles.</summary>
    public const ushort LastProp = ScaldWater;

    /// <summary>True for what belongs to the raven thieves.</summary>
    public static bool IsOfACamp(ushort tile) => tile is >= RavenTent and <= CampGateOut;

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
        new() { Id = TallGlowcap, Name = "tall-glowcap", Title = "Tall glowcap", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "moss", DropCount = 3, DropsUpTo = 6, Light = new LightKind(6.5, new Rgba(120, 226, 206)) },
        new() { Id = BounceCap, Name = "bounce-cap", Title = "Bounce cap", Layer = TileLayer.Object, Family = "wood", Health = 12, Drops = "bounce-cap", Light = new LightKind(2.4, new Rgba(255, 158, 132)) },
        .. Hues.Names.Select(static (hue, k) => new TileKind { Id = (ushort)(GreatCrystalFirst + k), Name = "great-crystal-" + hue, Title = "Singing stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = DeeprockHealth, Threshold = DeeprockThreshold, Handy = 34, Light = new LightKind(5.2, Hues.Lights[k]) }),
        .. Hues.Names.Select(static (hue, k) => new TileKind { Id = (ushort)(GreatCrystalOpenFirst + k), Name = "great-crystal-open-" + hue, Title = "Singing stone, open", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = DeeprockHealth, Threshold = DeeprockThreshold, Drops = hue + "-crystal", DropCount = 6, DropsUpTo = 9, Light = new LightKind(4.4, Hues.Lights[k]) }),
        .. ChimeNames.Select(static (name, k) => new TileKind { Id = (ushort)(ChimeFirst + k), Name = "chime-" + name, Title = "Singing crystal", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = StoneHealth, Threshold = StoneThreshold, Drops = "chime-" + name, Handy = 26, Light = new LightKind(2.5, ChimeLights[k]) }),
        new() { Id = Brazier, Name = "brazier", Title = "Bowl of coals", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Handy = 30, Light = new LightKind(2.6, new Rgba(232, 96, 48)) },
        new() { Id = BrazierLit, Name = "brazier-lit", Title = "Burning bowl", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Light = new LightKind(7.5, new Rgba(255, 168, 86)) { Flicker = 0.07 }, Fire = true },
        new() { Id = BrazierSpent, Name = "brazier-spent", Title = "Burnt-out bowl", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = VigilChest, Name = "vigil-chest", Title = "Chest of five seals", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Handy = 36, Light = new LightKind(2.8, new Rgba(214, 200, 160)) },
        new() { Id = VigilChestSide, Name = "vigil-chest-side", Title = "Chest of five seals", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Unseen = true },
        new() { Id = VigilRing, Name = "vigil-ring", Title = "Old paving", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = YesterThing, Name = "yester-thing", Title = "Something of the house", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Unseen = true },
        new() { Id = YesterPlinth, Name = "yester-plinth", Title = "Stone with a lantern", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Handy = 30 },
        new() { Id = YesterRubble, Name = "yester-rubble", Title = "Rubble", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = YesterChest, Name = "yester-chest", Title = "Chest of yesterday", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Handy = 32, Light = new LightKind(2.6, new Rgba(255, 214, 140)) },
        new() { Id = DrownedPost, Name = "drowned-post", Title = "Chain", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Handy = 32 },
        new() { Id = DrownedChest, Name = "drowned-chest", Title = "Sunken chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Handy = 34, Light = new LightKind(2.2, new Rgba(120, 214, 190)) },
        new() { Id = DrownedChestSide, Name = "drowned-chest-side", Title = "Sunken chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Unseen = true },
        new() { Id = DrownedFloor, Name = "drowned-floor", Title = "Mosaic", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = DrownedWater, Name = "drowned-water", Title = "Deep water", Layer = TileLayer.Ground, Family = "water", Edge = true, Rank = 5 },
        new() { Id = OldShellSide, Name = "old-shell-side", Title = "Mossy hill", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        new() { Id = BasaltStep, Name = "basalt-step", Title = "Stone in the water", Layer = TileLayer.Ground, Family = "stone", Rank = 3 },
        new() { Id = BasaltStepDown, Name = "basalt-step-down", Title = "Scalding water", Layer = TileLayer.Object, Family = "water", Blocks = true, Low = true, Unseen = true },
        new() { Id = MineBoards, Name = "mine-boards", Title = "Boarded up", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 140, Threshold = 10, Drops = "wood", DropCount = 4, DropsUpTo = 7, Leaves = "" },
        new() { Id = MineBoardsSide, Name = "mine-boards-side", Title = "Boarded up", Layer = TileLayer.Object, Family = "wood", Blocks = true, Unseen = true },
        new() { Id = MineBoardsLeft, Name = "mine-boards-left", Title = "Broken boards", Layer = TileLayer.Object, Family = "wood", Health = 30, Threshold = 10, Drops = "wood", DropCount = 1, DropsUpTo = 2 },
        new() { Id = GreatBell, Name = "great-bell", Title = "Great bell", Layer = TileLayer.Object, Family = "metal", Blocks = true, Unseen = true, Handy = 34 },
        new() { Id = GreatBellSide, Name = "great-bell-side", Title = "Great bell", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        new() { Id = GlowBerry, Name = "glow-berry", Title = "Glow berry", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "glow-berry", Light = new LightKind(4.2, new Rgba(118, 232, 214)) },
        new() { Id = RollBridge, Name = "roll-bridge", Title = "Rolled-out bridge", Layer = TileLayer.Floor, Family = "wood", Health = 30, Threshold = 10, Drops = "wood", Bears = true },
        new() { Id = HallPaving, Name = "hall-paving", Title = "Old paving", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = HallPavingBroken, Name = "hall-paving-broken", Title = "Broken paving", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = ScaldWater, Name = "scald-water", Title = "Scalding water", Layer = TileLayer.Ground, Family = "water", Edge = true },
    ];
}
