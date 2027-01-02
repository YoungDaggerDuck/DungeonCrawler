// Every part of generation that draws from chance, in one table (engine guide §8.8; decisions 0019 and 0046).
// Each part draws from a generator of its own, or a salt of its own, so that a part added later leaves the
// numbers drawn by the others as they were. Version 3's parts keep their numbers; a part added since is named,
// not numbered, and takes the hash of its name (Hash.Text), so one added before it moves nothing: the warp, the
// wobble, and each zone's turn, drawn by the hash of the zone's name. The rules of
// the tables take their salts from the tables (BiomeRules). A test collects all of them and checks that no two
// share one.
//
// A generator is Mulberry32(Hash.Mix(seed, part)); a salt is xored with the seed and handed to Hash or Noise
// (a noise of n octaves draws with salt + i·1013 for each octave i).

using Engine;

namespace Game.Gen;

public static class Parts
{
    /// <summary>Generators, by number: the chambers, the session's chance (NewGame), the passages, what lives where.</summary>
    public const int Chambers = 1, Session = 2, Passages = 3, Life = 4;

    /// <summary>The salt of a chamber's cost to break ties: the seed alone.</summary>
    public const int ChamberCost = 0;

    /// <summary>The generator the first cave of a world is grown with (StartRoom.cs, decision 0248), and the field its edge is uneven by, mixed with how often it was drawn.</summary>
    public static readonly int StartRoom = Hash.Text("start-room"), StartRoomEdge = Hash.Text("start-room.edge");

    /// <summary>The salt of how far the edge of a chamber or a passage wanders.</summary>
    public const int Wander = 0x3A9D;

    /// <summary>The salts of the warp that moves the edges of zones, across and down, and of the wobble of borders between biomes (BiomeMap).</summary>
    public static readonly int WarpX = Hash.Text("warp.x"), WarpY = Hash.Text("warp.y"), Wobble = Hash.Text("wobble");

    /// <summary>
    /// Generators by name (decision 0053): where the first area's structures stand (one for each structure, mixed with
    /// its name's hash and its count), and the passages that join their doors.
    /// </summary>
    public static readonly int CentreSites = Hash.Text("centre-sites"), CentreWays = Hash.Text("centre-ways");

    /// <summary>The generator key places are placed with, mixed with each one's name (Plan.Keys.cs).</summary>
    public static readonly int Keys = Hash.Text("keys");

    /// <summary>The generator a plot plans with, mixed with its place (Plot.cs).</summary>
    public static readonly int Plots = Hash.Text("plots");

    /// <summary>The salts of where a door stands on an edge between plots: an edge across (between plots side by side), and down.</summary>
    public static readonly int PlotDoorsAcross = Hash.Text("plots.doors.across"), PlotDoorsDown = Hash.Text("plots.doors.down");

    /// <summary>The salt of a site's cost to break ties.</summary>
    public static readonly int SiteCost = Hash.Text("centre-sites.cost");

    /// <summary>The salt of the side a door's clearing has its lobe on (Clearing.cs), mixed with the seed.</summary>
    public static readonly int Clearings = Hash.Text("clearings");

    /// <summary>The salt of where the bays round a structure lie (Clearing.BaysOf), mixed with the seed.</summary>
    public static readonly int ClearingBays = Hash.Text("clearings.bays");

    /// <summary>
    /// The generator a line of a ringed place strews with, mixed with the place's own nature (decision 0080,
    /// Forms/Strewing.cs): by its place in the rule's lines and its letter, so no two lines of a place share one.
    /// </summary>
    public static int Strewn(int line, char letter) => (int)Hash.Bits(line, letter, 0x57E3);

    /// <summary>The generator a ringed place's pool is drawn with, mixed with the place's nature.</summary>
    public static readonly int Pool = Hash.Text("pool");
    public static readonly int Patch = Hash.Text("patch");

    /// <summary>The generator that says which lines of a ringed place, strewn in so many places of so many, are strewn in it (decision 0129), mixed with its nature.</summary>
    public static readonly int Shared = Hash.Text("shared");

    /// <summary>The generator of the line that parts a ringed place into two sides (decision 0090), mixed with its nature.</summary>
    public static readonly int Parting = Hash.Text("parting");

    /// <summary>The salt of how far moss has grown from what a stamp says (Laid.cs), mixed with the seed.</summary>
    public static readonly int Moss = Hash.Text("moss");

    /// <summary>The number a zone's turn of its sectors is drawn with: the hash of its name (BiomeMap).</summary>
    public static int TurnOf(string zone) => Hash.Text(zone);

    /// <summary>The island's own generator (Island.cs, decision 0160): its lobes, and which way its wet side lies.</summary>
    public static readonly int Island = Hash.Text("island");

    /// <summary>The fields its shore is made of: how deeply it is cut, its three sizes of turn, and the two that give the shore its last turns.</summary>
    public static readonly int IslandRagged = Hash.Text("island.ragged"), IslandBroad = Hash.Text("island.broad"), IslandBays = Hash.Text("island.bays"), IslandCoves = Hash.Text("island.coves"),
        IslandShore = Hash.Text("island.shore"), IslandShoreFine = Hash.Text("island.shore.fine");

    /// <summary>
    /// The fields of its bands: where rock stands in the sea along a shore, where a pocket of sand lies among it all the
    /// same, how broad the beach and the shallows are, where the sea's kinds end; and of its lands, and their pockets.
    /// </summary>
    public static readonly int IslandRocky = Hash.Text("island.rocky"), IslandSand = Hash.Text("island.sand"), IslandBeach = Hash.Text("island.beach"), IslandShallows = Hash.Text("island.shallows"),
        IslandSea = Hash.Text("island.sea"), IslandLands = Hash.Text("island.lands"), IslandLandsFine = Hash.Text("island.lands.fine"), IslandLandsRagged = Hash.Text("island.lands.ragged"), IslandPockets = Hash.Text("island.pockets"), IslandFolds = Hash.Text("island.folds");

    /// <summary>The far lands (Island.Far.cs, decision 0271): the generator of where they lie, the fields they grow by, broad and fine, and the folds and turns of their edge; and the isles out at sea (Island.Isles.cs, decision 0272): the generator of where they lie, and the two fields of their shore.</summary>
    public static readonly int IslandFar = Hash.Text("island.far"), IslandFarBroad = Hash.Text("island.far.broad"), IslandFarFine = Hash.Text("island.far.fine"), IslandFarFolds = Hash.Text("island.far.folds"),
        IslandIsles = Hash.Text("island.isles"), IslandIsleBays = Hash.Text("island.isle.bays"), IslandIsleCoves = Hash.Text("island.isle.coves");

    /// <summary>A far land's own shore (BiomeMap.ShoreOf, decision 0278): how broad it is, and how it ends, by lobes and by single tiles.</summary>
    public static readonly int FarShore = Hash.Text("island.far.shore"), FarShoreFine = Hash.Text("island.far.shore.fine");

    /// <summary>How the necks of land between two pieces of a water wind, across and down (Patch.cs, decision 0271).</summary>
    public static readonly int Necks = Hash.Text("necks.across"), NecksDown = Hash.Text("necks.down");

    /// <summary>The fields of its coast's own rock (decision 0163): how deep in it goes, and where it stands in the shallows, small and broad.</summary>
    public static readonly int IslandRock = Hash.Text("island.rock"), IslandStacks = Hash.Text("island.stacks"), IslandStacksBroad = Hash.Text("island.stacks.broad");

    /// <summary>
    /// The valleys' (Vales.cs, decision 0165): the one that leads away from each gate; which squares of the island begin one, where in the square, which way, how long, and whether it makes for the sea; the fields it
    /// turns by and is broad by; where its way is worn; and the nature of what a plot strews over it.
    /// </summary>
    public static readonly int ValeGates = Hash.Text("vale.gates"), ValeSquares = Hash.Text("vale.squares"), ValeBeginsX = Hash.Text("vale.begins.x"), ValeBeginsY = Hash.Text("vale.begins.y"), ValeWay = Hash.Text("vale.way"),
        ValeLength = Hash.Text("vale.length"), ValeToSea = Hash.Text("vale.to-sea"), ValeTurns = Hash.Text("vale.turns"), ValeBroad = Hash.Text("vale.broad"), ValeWorn = Hash.Text("vale.worn"), ValeStrewn = Hash.Text("vale.strewn");

    /// <summary>Where a place on the border of two lands gives way from what is the one's to what is the other's (Laid.cs, decision 0175).</summary>
    public static readonly int Leans = Hash.Text("leans");

    /// <summary>Where two lands run into each other (Meeting.cs, decision 0173): how broad the belt is, and the patches of rock and of floor they lie strewn in.</summary>
    public static readonly int MeetingBroad = Hash.Text("meeting.broad"), MeetingLobes = Hash.Text("meeting.lobes"), MeetingRock = Hash.Text("meeting.rock"), MeetingFloor = Hash.Text("meeting.floor");

    /// <summary>What the sea has washed up (Washed.cs, decision 0168): which squares of the shore have a find on their sand, and which one in their shallows; of which kind; where in the square; and what comes in its stead once it was taken.</summary>
    public static readonly int WashedUp = Hash.Text("washed.up"), WashedOut = Hash.Text("washed.out"), WashedKind = Hash.Text("washed.kind"), WashedWhere = Hash.Text("washed.where"), WashedAgain = Hash.Text("washed.again");

    /// <summary>Where goblins have come ashore (Landings.cs, decision 0258): which squares of the shore have such a place, and where in the square it is.</summary>
    public static readonly int LandingSquares = Hash.Text("landing.squares"), LandingWhere = Hash.Text("landing.where"), LandingRanks = Hash.Text("landing.ranks");

    /// <summary>How the back of a beach goes in and out (BiomeMap.cs).</summary>
    public static readonly int BeachBack = Hash.Text("beach.back"), BeachBackFine = Hash.Text("beach.back.fine");

    /// <summary>The grottos' (Grottos.cs, decision 0169): which squares of the shore have one, where in the square and how it is dug, and the unevenness of its walls.</summary>
    public static readonly int GrottoSquares = Hash.Text("grotto.squares"), GrottoWhere = Hash.Text("grotto.where"), GrottoShape = Hash.Text("grotto.shape");

    /// <summary>
    /// The masses of harder rock (Masses.cs, decision 0181): the generator of one, of its hollows, and which kind it is; which squares have one, and how the squares of each size are moved; and the fields its edge is moved by and its layers are thicker by.
    /// </summary>
    public static readonly int Masses = Hash.Text("masses"), MassHollows = Hash.Text("masses.hollows"), MassKind = Hash.Text("masses.kind"), MassSquares = Hash.Text("masses.squares"), MassEdge = Hash.Text("masses.edge"), MassEdgeFine = Hash.Text("masses.edge.fine"),
        MassThick = Hash.Text("masses.thick"), MassFinds = Hash.Text("masses.finds"), MassHues = Hash.Text("masses.hues"), MassHeld = Hash.Text("masses.held");

    /// <summary>The ruined city (City.cs, decision 0272): where its streets run and how rough their edges are, what each lot was, how much of it is left, which slabs are gone, by ones and by patches, where a wall still stands, and which columns.</summary>
    public static readonly int CityStreets = Hash.Text("city.streets"), CityRough = Hash.Text("city.rough"), CityLots = Hash.Text("city.lots"), CityGates = Hash.Text("city.gates"), CityLeft = Hash.Text("city.left"), CityStones = Hash.Text("city.stones"), CityHoles = Hash.Text("city.holes"), CityWalls = Hash.Text("city.walls"),
        CityColumns = Hash.Text("city.columns");

    /// <summary>Which masses lie in a far land (Masses.cs, decision 0271).</summary>
    public static readonly int MassFar = Hash.Text("masses.far");

    /// <summary>The groups of lumps of ore (Lumps.cs, decision 0187): where in its square one lies, and what it is made of. (Which squares have one, and all of the veins, is told by salts of the ores' own names: BiomeRules.)</summary>
    public static readonly int Lumps = Hash.Text("lumps");

    /// <summary>The chests that lie about (Caches.cs, decision 0212): which squares have one, where in the square, and which it is.</summary>
    public static readonly int CacheSquares = Hash.Text("caches.squares"), CacheWhere = Hash.Text("caches.where"), CacheKind = Hash.Text("caches.kind");

    /// <summary>How far the rock round an oasis goes, and what of its floor lies bare (Girdles.cs, decision 0185).</summary>
    public static readonly int Girdles = Hash.Text("girdles"), GirdleFloors = Hash.Text("girdles.floors");

    /// <summary>Every generator, by name and number.</summary>
    public static IEnumerable<(string Name, int Number)> Generators =>
        [("chambers", Chambers), ("session", Session), ("passages", Passages), ("life", Life), ("start room", StartRoom), ("centre-sites", CentreSites), ("centre-ways", CentreWays), ("plots", Plots), ("keys", Keys), ("island", Island), ("island far", IslandFar), ("island isles", IslandIsles)];

    /// <summary>Every salt the code draws with itself, by name, with the octaves of noise drawn with it.</summary>
    public static IEnumerable<(string Name, int Salt, int Octaves)> Salts =>
        [("chamber cost", ChamberCost, 1), ("wander", Wander, 1), ("start room edge", StartRoomEdge, 2), ("warp across", WarpX, 2), ("warp down", WarpY, 2), ("wobble", Wobble, 2), ("site cost", SiteCost, 1), ("plot doors across", PlotDoorsAcross, 1), ("plot doors down", PlotDoorsDown, 1), ("clearings", Clearings, 1), ("clearing bays", ClearingBays, 1), ("moss", Moss, 1),
         ("city streets", CityStreets, 1), ("city rough", CityRough, 1), ("city lots", CityLots, 1), ("city gates", CityGates, 1), ("city left", CityLeft, 2), ("city stones", CityStones, 1), ("city holes", CityHoles, 1), ("city walls", CityWalls, 1), ("city columns", CityColumns, 1), ("mass far", MassFar, 1), ("necks across", Necks, 1), ("necks down", NecksDown, 1), ("island far broad", IslandFarBroad, 1), ("island far fine", IslandFarFine, 1), ("island far folds", IslandFarFolds, 2), ("far shore", FarShore, 1), ("far shore fine", FarShoreFine, 1), ("island isle bays", IslandIsleBays, 1), ("island isle coves", IslandIsleCoves, 1),
         ("island ragged", IslandRagged, 1), ("island broad", IslandBroad, 1), ("island bays", IslandBays, 1), ("island coves", IslandCoves, 1), ("island shore", IslandShore, 2), ("island shore fine", IslandShoreFine, 1),
         ("island rocky", IslandRocky, 2), ("island sand", IslandSand, 2), ("island beach", IslandBeach, 2), ("island shallows", IslandShallows, 2), ("island sea", IslandSea, 2), ("island lands", IslandLands, 1), ("island lands fine", IslandLandsFine, 1), ("island folds", IslandFolds, 2), ("island lands ragged", IslandLandsRagged, 2), ("island pockets", IslandPockets, 2),
         ("island rock", IslandRock, 2), ("island stacks", IslandStacks, 1), ("island stacks broad", IslandStacksBroad, 1),
         ("vale gates", ValeGates, 1), ("vale squares", ValeSquares, 1), ("vale begins x", ValeBeginsX, 1), ("vale begins y", ValeBeginsY, 1), ("vale way", ValeWay, 1), ("vale length", ValeLength, 1),
         ("vale to sea", ValeToSea, 1), ("vale turns", ValeTurns, 1), ("vale broad", ValeBroad, 1), ("vale worn", ValeWorn, 1), ("vale strewn", ValeStrewn, 1),
         ("washed up", WashedUp, 1), ("washed out", WashedOut, 1), ("washed kind", WashedKind, 1), ("washed where", WashedWhere, 1), ("washed again", WashedAgain, 1),
         ("landing squares", LandingSquares, 1), ("landing where", LandingWhere, 1), ("landing ranks", LandingRanks, 1), ("beach back", BeachBack, 1), ("beach back fine", BeachBackFine, 1),
         ("cache squares", CacheSquares, 1), ("cache where", CacheWhere, 1), ("cache kind", CacheKind, 1),
         ("grotto squares", GrottoSquares, 1), ("grotto where", GrottoWhere, 1), ("grotto shape", GrottoShape, 1),
         ("meeting broad", MeetingBroad, 1), ("meeting lobes", MeetingLobes, 2), ("meeting rock", MeetingRock, 2), ("meeting floor", MeetingFloor, 1),
         ("leans", Leans, 1),
         ("masses", Masses, 1), ("masses hollows", MassHollows, 1), ("masses kind", MassKind, 1), ("masses squares", MassSquares, 1), ("masses edge", MassEdge, 1), ("masses edge fine", MassEdgeFine, 1), ("masses thick", MassThick, 1), ("masses finds", MassFinds, 1), ("masses hues", MassHues, 3), ("masses held", MassHeld, 1), ("girdles", Girdles, 1), ("girdles floors", GirdleFloors, 1)];
}
