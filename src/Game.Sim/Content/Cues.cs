// The sounds of what happens to the player that belong to no thing's table (engine guide §10): taking something
// up, making something, waking after dying, and a level gained; of a door, whatever it is made of; and of the temple: its moss, its lamps, and the stone that
// wakes in it; the Starwell, the keepers' house and the Blushgrove. Names are the client's sound library's.

namespace Game.Content;

public static class Cues
{
    public const string Pickup = "pickup";
    public const string Craft = "craft";
    /// <summary>Something melted in a furnace, and something beaten on an anvil (decision 0189).</summary>
    public const string Melts = "metal.melts", Beaten = "anvil.beaten";

    /// <summary>The same with a bellows at it; something made at the jeweller's bench; and a needle that is told where home is (decisions 0203 and 0205).</summary>
    public const string Blown = "bellows.blown", Jewelled = "stone.set", CompassSet = "compass.set";

    public const string Wake = "wake";
    public const string LevelUp = "level.up";

    /// <summary>A wand with too little Glow for it (decision 0124).</summary>
    public const string WandDry = "wand.dry";

    public const string DoorOpens = "door.opens";
    public const string DoorShuts = "door.shuts";

    // Moss, and a failing lamp (decision 0121).
    public const string MossBack = "moss.back";
    public const string MossIn = "moss.in";
    public const string LampFlares = "lamp.flares";
    public const string LampDies = "lamp.dies";

    // The waking stone (decision 0122).
    public const string SignLights = "sign.lights";
    public const string StoneWakes = "stone.wakes";
    public const string StoneGrinds = "stone.grinds";
    public const string StoneFalls = "stone.falls";
    public const string StoneChips = "stone.chips";
    public const string StoneBreaks = "stone.breaks";
    public const string StoneDives = "stone.dives";
    public const string StoneBursts = "stone.bursts";
    public const string StoneDrinks = "stone.drinks";
    public const string BlockRises = "block.rises";
    public const string BlockSinks = "block.sinks";
    public const string StoneFree = "stone.free";
    public const string CofferOpens = "coffer.opens";

    // The Starwell (decision 0125).
    public const string WhaleSings = "whale.sings";
    public const string WhaleLeaps = "whale.leaps";
    public const string WhaleFalls = "whale.falls";
    public const string StarWakes = "star.wakes";
    public const string StarsGather = "stars.gather";
    public const string StarsKnit = "stars.knit";
    public const string GiftComes = "gift.comes";
    public const string GiftLands = "gift.lands";

    // The keepers' house (decision 0126).
    public const string GlassTurns = "glass.turns";
    public const string RoomWakes = "room.wakes";
    public const string SandRuns = "sand.runs";
    public const string WaterSinks = "water.sinks";
    public const string FlowerOpens = "flower.opens";

    // The Blushgrove (decision 0137), and what is given to the player (decision 0138).
    public const string GroveThinks = "grove.thinks";
    public const string LeavesRustle = "leaves.rustle";
    public const string TeaPours = "tea.pours";
    public const string CupSet = "cup.set";
    public const string Drinks = "drinks";
    public const string CrumbsFall = "crumbs.fall";
    public const string KoiLeaps = "koi.leaps";
    public const string LightsSet = "lights.set";
    public const string StepsInWater = "steps.in.water";
    public const string HeartFills = "heart.fills";
    public const string ChestComes = "chest.comes";
    public const string FlameTaken = "flame.taken";
    public const string FlameOut = "flame.out";
    public const string CordLights = "cord.lights";
    public const string AltarLights = "altar.lights";
    public const string FoxComes = "fox.comes";
    public const string OldCherryWakes = "old.cherry.wakes";
    public const string Cushion = "cushion";
    public const string BambooKnocks = "bamboo.knocks";
    public const string FallRushes = "fall.rushes";
    public const string FireCrackles = "fire.crackles";
    public const string CricketsSing = "crickets.sing";
    public const string GiftGiven = "gift.given";
    public const string PutOn = "put.on";
    public const string HeartGiven = "heart.given";
    public const string SetWhole = "set.whole";

    /// <summary>The five bellflowers, by their place in the ring, rung, and moved by the wind; and the chimes the lanterns light with, one after the other going up and down a scale.</summary>
    public static readonly string[] BellFlowers = ["bell.flower.0", "bell.flower.1", "bell.flower.2", "bell.flower.3", "bell.flower.4"];
    public static readonly string[] WindBells = ["wind.bell.0", "wind.bell.1", "wind.bell.2", "wind.bell.3", "wind.bell.4"];
    public const string TuneBreaks = "tune.breaks";

    /// <summary>The people of the tavern, as the client has them heard (decision 0143): a syllable, a laugh, a room full of them.</summary>
    public const string TavernVoice = "tavern.voice";
    public const string TavernLaugh = "tavern.laugh";
    public const string TavernMurmur = "tavern.murmur";

    /// <summary>The player at the tavern (decision 0145): they sit down, get up, eat, pay; and the mole hums.</summary>
    public const string SitsDown = "sits.down";
    public const string GetsUp = "gets.up";
    public const string Eats = "eats";
    public const string CoinsPaid = "coins.paid";

    /// <summary>A note taken from the tavern's board, or put back on it (decision 0147).</summary>
    public const string NoteTaken = "note.taken";

    /// <summary>Whoever walks with the player gives them a heart back; and a spell that was only flowers (decision 0148).</summary>
    public const string FriendHeals = "friend.heals", FlowersPop = "flowers.pop";
    public const string MoleHums = "mole.hums";

    /// <summary>The Stranger's evening (decision 0149): the candles turn blue, and back; a chair scrapes; his wings open, go through the room, beat, and are shaken out; his feathers fly, stand in the floor and are called home; he is ravens, one caws, one is struck to feathers, the one that is him is found; he falls to the floor,
    /// has had enough, sits again; a mug comes flying; glass breaks; somebody cries out.</summary>
    public const string CandlesTurn = "candles.turn", CandlesTurnBack = "candles.turn.back", ChairScrapes = "chair.scrapes", WingsOpen = "wings.open", WingsSweep = "wings.sweep", WingsBeat = "wings.beat", WingsShake = "wings.shake", FeathersFly = "feathers.fly", FeatherStands = "feather.stands", FeathersCalled = "feathers.called",
        RavensBurst = "ravens.burst", RavenCaws = "raven.caws", RavenScatters = "raven.scatters", RavenFound = "raven.found", StrangerDrops = "stranger.drops", StrangerYields = "stranger.yields", StrangerSits = "stranger.sits", MugThrown = "mug.thrown", GlassBreaks = "glass.breaks", TavernScream = "tavern.scream";

    /// <summary>And his second form (decision 0152): he goes down; the candles go out; his four wings open; the quill goes up, and across; ink is written, and takes fire; he goes into the floor, it boils, he bursts out of it; his ravens gather abreast, and come; he goes up; feathers are heard above, and are down; he
    /// falls, and is there; he is three.</summary>
    public const string StrangerFalters = "stranger.falters", CandlesOut = "candles.out", KingRises = "king.rises", WindRises = "king.winds", KingWhirls = "king.whirls", KingReels = "king.reels", InkWritten = "ink.written", InkBurns = "ink.burns", ShadowSinks = "shadow.sinks", ShadowBoils = "shadow.boils", ShadowBursts = "shadow.bursts",
        RavensAbreast = "ravens.abreast", RavensRush = "ravens.rush", WingsSoar = "wings.soar", FeathersAbove = "feathers.above", FeathersRain = "feathers.rain", KingFalls = "king.falls", KingCrashes = "king.crashes", HeIsThree = "he.is.three";

    /// <summary>A game of dice (decision 0150): the die in its box, pegs set, and the mole, who has eaten all of it.</summary>
    public const string DieRolls = "die.rolls", PegsSet = "pegs.set", MoleEats = "mole.eats";

    /// <summary>A frying pan that meets somebody, and a music box (decision 0146).</summary>
    public const string PanRings = "pan.rings";

    /// <summary>A blow that glances off bronze (decision 0196).</summary>
    public const string PlaysBox = "music.box";

    // Fishing (decision 0157), and what is held over a fire.
    public const string LineThrown = "line.thrown", FloatFalls = "float.falls", LineIn = "line.in", LineTurns = "line.turns", LineBreaks = "line.breaks";
    public const string FishNibbles = "fish.nibbles", FishBites = "fish.bites", FishStruck = "fish.struck", FishFights = "fish.fights", FishLeaps = "fish.leaps", FishFalls = "fish.falls", FishDives = "fish.dives", FishGone = "fish.gone", FishOut = "fish.out";
    public const string Sizzles = "sizzles", BellRung = "ships.bell", RodRings = "rod.rings", RareCaught = "rare.caught";

    // The flowers of the green book (decision 0158).
    public const string ShybellShuts = "shybell.shuts", ShybellRings = "shybell.rings", NightlampShuts = "nightlamp.shuts", NightlampOpens = "nightlamp.opens", EmberCatches = "ember.catches", EmberComes = "ember.comes", EmberFlowers = "ember.flowers";
    public const string PetalFalls = "petal.falls", QueenSheds = "queen.sheds", CrabRuns = "crab.runs", CrabDigs = "crab.digs", LiliesChorus = "lilies.chorus", LiliesRight = "lilies.right", LiliesWrong = "lilies.wrong", HeartBeats = "heart.beats", HeartBare = "heart.bare", PagePressed = "page.pressed";
    public static readonly string[] Lilies = ["lily.0", "lily.1", "lily.2", "lily.3"];
    public static readonly string[] LanternChimes = ["lantern.chime.0", "lantern.chime.1", "lantern.chime.2", "lantern.chime.3", "lantern.chime.4", "lantern.chime.5"];

    /// <summary>A wave that strikes a rock in the sea (decision 0167): the client has it heard of itself, at the moment it is seen.</summary>
    public const string WaveStrikes = "wave.strikes";

    // The shore's finds (decision 0168): a chest's lid and what is in it, one dug up, a cask, a net, what is pulled to pieces, sand, paper, a shell, a pearl; and what is blown, called and unrolled.
    public const string LidUp = "lid.up";
    public const string LidDown = "lid.down";
    public const string ChestCreaks = "chest.creaks";
    public const string ChestOpens = "chest.opens";
    public const string ChestFound = "chest.found";
    public const string CaskBursts = "cask.bursts";
    public const string NetTaken = "net.taken";
    public const string TakenApart = "taken.apart";
    public const string SandDug = "sand.dug";
    public const string LetterTaken = "letter.taken";
    public const string ShellTaken = "shell.taken";
    public const string PearlTaken = "pearl.taken";
    public const string HornBlown = "horn.blown";
    public const string WhistleBlown = "whistle.blown";
    public const string GullStrikes = "gull.strikes";
    public const string GullCries = "gull.cries";
    public const string ChartUnrolled = "chart.unrolled";
    public const string HarpoonHome = "harpoon.home";
    public const string GunEmpty = "gun.empty";

    // A bed of one's own (decision 0209): somebody lies down, and the night is over; and what lay where they fell, taken up again (decision 0210).
    public const string LiesDown = "lies.down", Slumbers = "slumbers", PackTaken = "pack.taken";

    // What the player's trinkets do (decision 0211): a hit that counts twice, one that goes past, the feather, a thorn; the hook thrown, biting and falling short; the canary; the bell that rings one home, broken off, and home; and the firefly.
    public const string HitEchoes = "hit.echoes", HitMisses = "hit.misses", FeatherHolds = "feather.holds", ThornStings = "thorn.stings", HookThrown = "hook.thrown", HookBites = "hook.bites", HookSlips = "hook.slips", CanarySings = "canary.sings",
        HomeBell = "home.bell", BellBreaks = "bell.breaks", HomeAgain = "home.again", FlyLetOut = "fly.let.out", FlyFinds = "fly.finds", FlyLeaves = "fly.leaves";

    // A chest of the lands that is locked (decision 0212): it holds, or its key turns; and the moon on the lid of one lights up as it is night.
    public const string LockHolds = "lock.holds", LockOpens = "lock.opens", MoonLights = "moon.lights";

    /// <summary>And the one with legs: it gets up, it is off, it has been caught and sits down.</summary>
    public const string ChestStirs = "chest.stirs", ChestRuns = "chest.runs", ChestSits = "chest.sits";

    // At the sites (decision 0213): dust out of a great glowcap; a fire poppy that swells, and spits; honey out of a hive, its bees as they come out, as one is struck among them and as they sting; crystal that rings, low, middling and high.
    public const string DustFalls = "dust.falls", PoppySwells = "poppy.swells", PoppySpits = "poppy.spits", HoneyTaken = "honey.taken", BeesRise = "bees.rise", BeesSting = "bees.sting", BeesHit = "bees.hit", ChestHit = "chest.hit",
        CrystalLow = "crystal.low", CrystalMid = "crystal.mid", CrystalHigh = "crystal.high";

    // In an old mine (decision 0214): somebody gets into a cart and out of it; it rolls on by a tile, squeals round a corner, runs into the end of its rails, over somebody; its ore is tipped out; a jar wakes; and a pick comes out of a stone.
    public const string CartBoards = "cart.boards", CartLeft = "cart.left", CartRolls = "cart.rolls", CartSqueals = "cart.squeals", CartBumps = "cart.bumps", CartHits = "cart.hits", CartTips = "cart.tips", JarWakes = "jar.wakes", PickComes = "pick.comes";

    // At the hermit's (decision 0215): something falls into his kettle; it boils up; it is done; he sets a mark on somebody's map; and a mushroom comes up behind whoever drank of it.
    public const string KettlePlop = "kettle.plop", KettleBoils = "kettle.boils", KettleDone = "kettle.done", HermitMarks = "hermit.marks", Sprouts = "mushroom.sprouts";

    // Stones in scalding water (Sites.Steps.cs): one shakes under somebody, goes down, and comes up again.
    public const string StoneShakes = "stone.shakes", StoneSinks = "stone.sinks", StoneRises = "stone.rises";

    // The great bell (Sites.Bell.cs, decision 0234): struck, humming on, and what comes back to it out of the rock.
    public const string BellStrikes = "bell.strikes", BellHums = "bell.hums", BellAnswers = "bell.answers";

    // Bees that have been brought a flower, and come along (Sites.Bees.cs, decision 0233).
    public const string BeesCome = "bees.come";

    // A cart through boards, off the end of its rails, and down on them again (Riding.cs, decision 0232).
    public const string CartCrashes = "cart.crashes", CartLeaps = "cart.leaps", CartLands = "cart.lands";

    // The roof of the mother lode (Sites.Roof.cs): it groans; a stone off it strikes; it gives way; it is down.
    public const string RoofGroans = "roof.groans", RoofStone = "roof.stone", RoofGives = "roof.gives", RoofFalls = "roof.falls";

    // The old shell (OldShells.cs): it snores; it eats; it gets up, or groans as it lies down; a foot of it comes down; rock breaks before it; and somebody climbs up on to it, or down.
    public const string ShellSnores = "shell.snores", ShellEats = "shell.eats", ShellRises = "shell.rises", ShellSteps = "shell.steps", ShellBreaks = "shell.breaks", ClimbsUp = "shell.climbs";

    // The drowned room (Drowned.cs): the chain runs over its drum; the stone comes out of the drain; the water goes down it, and the last of it; it gurgles, and is about to come back; it comes; somebody is washed out; and a heavy lid gives a little.
    public const string ChainRuns = "chain.runs", DrainOpens = "drain.opens", WaterDrains = "water.drains", DrainGulps = "drain.gulps", DrainWarns = "drain.warns", WaterRises = "water.rises", WashedOut = "washed.out", LidGives = "lid.gives";

    // The house of yesterday (Yesterdays.cs): the lantern is taken, and its light goes out over the hall; it is back on its stone; and its light is out.
    public const string LanternTaken = "lantern.taken", LanternBack = "lantern.back", LanternOut = "lantern.out", FeastCheers = "yester.cheer";

    // The place of five fires (Vigils.cs): a bowl catches; its fire is at the chest, a seal for each; something steps out of the flames; the chest draws them in, and opens.
    static readonly string[] seals = ["seal.1", "seal.2", "seal.3", "seal.4", "seal.5"];
    public static string Seal(int which) => seals[which];
    public const string FireCatches = "fires.catch", EmberSteps = "fires.step", FiresGather = "fires.gather", VigilOpens = "fires.open";

    // The slow lock of the watchers' chest, turned five times; and a lamp of theirs goes out (Watchers.cs).
    static readonly string[] lockTurns = ["lock.turns.1", "lock.turns.2", "lock.turns.3", "lock.turns.4", "lock.turns.5"];
    public static string LockTurns(int turn) => lockTurns[turn];
    public const string WatchLampDies = "watcher.lamp";

    // The singing stones: five notes; the great one jars, answers, and springs open (Chimes.cs).
    static readonly string[] chimeNotes = ["chime.1", "chime.2", "chime.3", "chime.4", "chime.5"];
    public static string Chime(int note) => chimeNotes[note];
    public const string ChimeJars = "chime.jars", ChimeAnswers = "chime.answers", ChimeOpens = "chime.opens";

    // A bounce cap throws somebody: six notes, up a scale (Sites.Bounce.cs); and they have come down on top of a great glowcap.
    static readonly string[] bounceNotes = ["cap.bounces.1", "cap.bounces.2", "cap.bounces.3", "cap.bounces.4", "cap.bounces.5", "cap.bounces.6"];
    public static string Bounce(int note) => bounceNotes[note];
    public const string Perches = "cap.perches";

    // A chest comes up out of the blind lake (Sites.Lake.cs).
    public const string ChestHauled = "chest.hauled";

    // Whoever sits in a spring with something in it has it now (Sites.Bath.cs).
    public const string BathSoaks = "bath.soaks";

    // The watchers (decision 0219): one goes a tile over the stone; one stands still, for somebody has looked round; it strikes; and the chest is open, and all of them know it.
    public const string WatcherScrapes = "watcher.scrapes", WatcherStops = "watcher.stops", WatcherStrikes = "watcher.strikes", WatchersWake = "watchers.wake";

    // The slime that ate a chest (decision 0218): it wakes; it swells before it spits, and spits; what it spat comes down; it swells to come down on somebody, or for the last time; it comes down; and it bursts.
    public const string GulpWakes = "gulp.wakes", GulpBulges = "gulp.bulges", GulpLeaps = "gulp.leaps", GulpSwallows = "gulp.swallows", GulpTugs = "gulp.tugs", GulpSpits = "gulp.spits", GulpSplats = "gulp.splats", GulpSwells = "gulp.swells", GulpSlams = "gulp.slams", GulpBursts = "gulp.bursts";

    // In a raven camp (decision 0216): one of them has seen somebody and caws; their bell; their fire goes out; the bolt of a cage; and what was in it, over one of them.
    public const string RookCaws = "rook.caws", CampBell = "camp.bell", FireDies = "fire.dies", CageOpens = "cage.opens", CageTramples = "cage.tramples";

    // The useful things out of the lands' chests (decision 0236; Game.Sim's Sim/Kit): a bomb goes off; a straw man is set up, and falls apart; a wren comes, pecks, and goes; a bridge rolls out by a tile, and lies; a torn map is read; a spark goes on to the next; and a draught: drunk, of stone, of rage, soon over, over.
    public const string BombBursts = "bomb.bursts", StrawUp = "straw.up", StrawFalls = "straw.falls", WrenComes = "wren.comes", WrenPecks = "wren.pecks", WrenGoes = "wren.goes", BridgeRolls = "bridge.rolls", BridgeLies = "bridge.lies", MapRead = "map.read", SparkJumps = "spark.jumps",
        DraughtDrunk = "draught.drunk", DraughtStone = "draught.stone", DraughtRage = "draught.rage", DraughtFades = "draught.fades", DraughtEnds = "draught.ends";
    static readonly string[] kit = [BombBursts, StrawUp, StrawFalls, WrenComes, WrenPecks, WrenGoes, BridgeRolls, BridgeLies, MapRead, SparkJumps, DraughtDrunk, DraughtStone, DraughtRage, DraughtFades, DraughtEnds];

    public static IEnumerable<string> Names => [.. kit, BellStrikes, BellHums, BellAnswers, BeesCome, CartCrashes, CartLeaps, CartLands, RoofGroans, RoofStone, RoofGives, RoofFalls, StoneShakes, StoneSinks, StoneRises, ShellSnores, ShellEats, ShellRises, ShellSteps, ShellBreaks, ClimbsUp, ChainRuns, DrainOpens, WaterDrains, DrainGulps, DrainWarns, WaterRises, WashedOut, LidGives, LanternTaken, LanternBack, LanternOut, FeastCheers, .. seals, FireCatches, EmberSteps, FiresGather, VigilOpens, .. lockTurns, WatchLampDies, .. chimeNotes, ChimeJars, ChimeAnswers, ChimeOpens, .. bounceNotes, Perches, ChestHauled, BathSoaks, WatcherScrapes, WatcherStops, WatcherStrikes, WatchersWake, GulpWakes, GulpLeaps, GulpSwallows, GulpTugs, GulpBulges, GulpSpits, GulpSplats, GulpSwells, GulpSlams, GulpBursts, RookCaws, CampBell, FireDies, CageOpens, CageTramples, KettlePlop, KettleBoils, KettleDone, HermitMarks, Sprouts, CartBoards, CartLeft, CartRolls, CartSqueals, CartBumps, CartHits, CartTips, JarWakes, PickComes, DustFalls, PoppySwells, PoppySpits, HoneyTaken, BeesRise, CrystalLow, CrystalMid, CrystalHigh, ChestStirs, ChestRuns, ChestSits, LockHolds, LockOpens, MoonLights, HitEchoes, HitMisses, FeatherHolds, ThornStings, HookThrown, HookBites, HookSlips, CanarySings, HomeBell, BellBreaks, HomeAgain, FlyLetOut, FlyFinds, FlyLeaves, LiesDown, Slumbers, PackTaken, RodRings, RareCaught, WaveStrikes, LidUp, LidDown, ChestCreaks, ChestOpens, ChestFound, CaskBursts, NetTaken, TakenApart, SandDug, LetterTaken, ShellTaken, PearlTaken, HornBlown, WhistleBlown, GullStrikes, GullCries, ChartUnrolled, HarpoonHome, GunEmpty,
        ShybellShuts, ShybellRings, NightlampShuts, NightlampOpens, EmberCatches, EmberComes, EmberFlowers, PetalFalls, QueenSheds, CrabRuns, CrabDigs, LiliesChorus, LiliesRight, LiliesWrong, HeartBeats, HeartBare, PagePressed, .. Lilies,
        Pickup, Craft, Melts, Beaten, Blown, Jewelled, CompassSet, Wake, LevelUp, WandDry, DoorOpens, DoorShuts, MossBack, MossIn, LampFlares, LampDies, SignLights, StoneWakes, StoneGrinds, StoneFalls, StoneChips,
        StoneBreaks, StoneDives, StoneBursts, StoneDrinks, BlockRises, BlockSinks, StoneFree, CofferOpens,
        WhaleSings, WhaleLeaps, WhaleFalls, StarWakes, StarsGather, StarsKnit, GiftComes, GiftLands,
        GlassTurns, RoomWakes, SandRuns, WaterSinks, FlowerOpens,
        GroveThinks, LeavesRustle, TeaPours, CupSet, Drinks, CrumbsFall, KoiLeaps, LightsSet, StepsInWater, HeartFills, ChestComes, FlameTaken, FlameOut, CordLights, AltarLights, FoxComes, OldCherryWakes, Cushion, BambooKnocks, FallRushes, FireCrackles, CricketsSing,
        TuneBreaks, TavernVoice, TavernLaugh, TavernMurmur, SitsDown, GetsUp, Eats, CoinsPaid, NoteTaken, FriendHeals, FlowersPop, MoleHums, DieRolls, PegsSet, MoleEats,
        CandlesTurn, CandlesTurnBack, ChairScrapes, WingsOpen, WingsSweep, WingsBeat, WingsShake, FeathersFly, FeatherStands, FeathersCalled, RavensBurst, RavenCaws, RavenScatters, RavenFound, StrangerDrops, StrangerYields, StrangerSits, MugThrown, GlassBreaks, TavernScream,
        StrangerFalters, CandlesOut, KingRises, WindRises, KingWhirls, KingReels, InkWritten, InkBurns, ShadowSinks, ShadowBoils, ShadowBursts, RavensAbreast, RavensRush, WingsSoar, FeathersAbove, FeathersRain, KingFalls, KingCrashes, HeIsThree, PanRings, PlaysBox, LineThrown, FloatFalls, LineIn, LineTurns, LineBreaks, FishNibbles, FishBites, FishStruck, FishFights, FishLeaps, FishFalls, FishDives, FishGone, FishOut, Sizzles, BellRung, GiftGiven, PutOn, HeartGiven, SetWhole, .. BellFlowers, .. WindBells, .. LanternChimes];
}
