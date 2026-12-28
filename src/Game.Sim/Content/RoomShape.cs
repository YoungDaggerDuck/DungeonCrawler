// The shape of a hollow in a mass of harder rock (decision 0181), for a ringed place that says it is one (RingedRule.Room): no row of round lobes, but a chamber, broader than it is deep, with smaller ones opening off its sides, its outline worn uneven, and here and
// there a block of the rock left standing in it. Game.Gen's Forms/Room.cs lays it; data only.

namespace Game.Content;

public sealed record RoomShape
{
    /// <summary>Half the breadth and half the depth of its first chamber, in tiles, from the least to the most.</summary>
    public required int AcrossLeast { get; init; }
    public required int AcrossMost { get; init; }
    public required int DownLeast { get; init; }
    public required int DownMost { get; init; }

    /// <summary>How many smaller chambers open off it.</summary>
    public int MoreLeast { get; init; } = 1;
    public int MoreMost { get; init; } = 3;

    /// <summary>How many blocks of rock are left standing in it, and the letter of that rock.</summary>
    public int BlocksLeast { get; init; }
    public int BlocksMost { get; init; } = 2;
    public char Rock { get; init; } = 'R';

    /// <summary>False for a room whose blocks are a tile deep each, so that none of them shows a dark middle.</summary>
    public bool DeepBlocks { get; init; } = true;

    /// <summary>The most tiles it may be across or down: its first chamber, and one off either side of it, as worn as they get, and a margin.</summary>
    public int Across => 2 * (Math.Max(AcrossMost + Side(AcrossMost), DownMost + Side(DownMost)) + 3) + 1;

    /// <summary>Half the breadth, or the depth, of the largest chamber that opens off one so large.</summary>
    public static int Side(int half) => Math.Max(2, half * 3 / 4);
}
