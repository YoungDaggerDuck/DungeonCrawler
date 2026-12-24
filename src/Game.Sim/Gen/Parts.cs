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

    /// <summary>Every generator, by name and number.</summary>
    public static IEnumerable<(string Name, int Number)> Generators =>
        [("chambers", Chambers), ("session", Session), ("passages", Passages), ("life", Life), ("centre-sites", CentreSites), ("centre-ways", CentreWays), ("plots", Plots), ("keys", Keys)];

    /// <summary>Every salt the code draws with itself, by name, with the octaves of noise drawn with it.</summary>
    public static IEnumerable<(string Name, int Salt, int Octaves)> Salts =>
        [("chamber cost", ChamberCost, 1), ("wander", Wander, 1), ("warp across", WarpX, 2), ("warp down", WarpY, 2), ("wobble", Wobble, 2), ("site cost", SiteCost, 1), ("plot doors across", PlotDoorsAcross, 1), ("plot doors down", PlotDoorsDown, 1), ("clearings", Clearings, 1), ("clearing bays", ClearingBays, 1), ("moss", Moss, 1)];
}
