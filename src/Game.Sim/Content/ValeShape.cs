// The valleys of an island (decision 0165; the owner, 26 December 2026: "Make sure there some places are natural pathways, open areas, etc. as well!"; and of roads, the same day: "not roads like that! The player builds his own path
// by mining and exploring!"). Numbers only; Game.Gen's Vales walks them out of the seed.
//
// A valley is a way nobody built: a stretch of ground open to the sky, of its own length and bent its own way, now eight or nine tiles broad and now a dell of twenty-six. They are no net: each is begun in a square of the island by
// chance, runs its length and ends, and between one and the next the player digs, or takes a cave. One leads away from each gate of home, so that leaving home there is somewhere to go; some come down to a beach.

namespace Game.Content;

public sealed record ValeShape
{
    /// <summary>The island is looked at a square of so many tiles at a time, and so many squares in a hundred begin a valley, somewhere in them.</summary>
    public int Square { get; init; } = 256;
    public int Chance { get; init; } = 62;

    /// <summary>How long one is, in tiles along its line, at the least and at the most; and the one that leads away from a gate of home.</summary>
    public int LengthLeast { get; init; } = 160;
    public int LengthMost { get; init; } = 620;
    public int GateLeast { get; init; } = 320;
    public int GateMost { get; init; } = 560;

    /// <summary>The one from a gate leads away from home: at each step it turns away from the middle of the world by so much of a step, so that it does not wind back to the wall it left.</summary>
    public double GatePull { get; init; } = 0.14;

    /// <summary>Its line is laid a step of so many tiles at a time; one of fewer steps than this is none.</summary>
    public int Step { get; init; } = 6;
    public int FewestSteps { get; init; } = 10;

    /// <summary>How far it may turn in a step, as a share of the step (about the angle, in radians), either way; and over how many tiles its turning changes its mind.</summary>
    public double Turn { get; init; } = 0.34;
    public double Winds { get; init; } = 17;

    /// <summary>
    /// How broad it is: from its middle line to the edge of its sky, in tiles, at its narrowest and at its broadest (a dell); over how many steps of its line that changes; and how much of its length is at its narrowest
    /// (the share of a soft field under which it is). The day is four tiles deep (the client's Daylight.Deep): at its narrowest a valley is still broad enough for the whole day to reach its middle, or it is a dim
    /// cleft and no way under the sky (the game's own frames of a valley three tiles broad showed that).
    /// </summary>
    public double HalfLeast { get; init; } = 4.2;
    public double HalfMost { get; init; } = 13;
    public double Swells { get; init; } = 10;
    public double Gorge { get; init; } = 0.34;

    /// <summary>
    /// Some come down to the sea: of those begun between so many tiles from the shore, so many in a hundred; such a one turns toward the water as it goes, by so much of a step, and may be so long. Any other turns toward it
    /// a little once it is within so many tiles of it.
    /// </summary>
    public int SeaFrom { get; init; } = 120;
    public int SeaTo { get; init; } = 420;
    public int SeaChance { get; init; } = 50;
    public double SeaPull { get; init; } = 0.16;
    public int LengthToSea { get; init; } = 640;
    public double NearPull { get; init; } = 0.10;
    public int Near { get; init; } = 120;

    /// <summary>How many tiles a valley keeps from the band of rock round home, and from the edge of the island's sure land (IslandShape.HomeLand), which none crosses: what lies within it never asks where the shore is.</summary>
    public int OffTheBand { get; init; } = 16;
    public int OffHomeLand { get; init; } = 20;
}
