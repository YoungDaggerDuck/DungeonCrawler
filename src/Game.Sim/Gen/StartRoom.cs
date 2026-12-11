// The room every game starts in: a set piece, written by hand as text, that generation stamps into the cave
// round the world's centre (engine guide §8.8). It is a torch-lit hall that holds one of everything a new
// player first does:
//   earth to dig, with roots round it to cut for wood, and a pillar of stone too hard for a first pick,
//   with loose stones round its foot to take up by hand: just enough for a workbench and a stone pick, so
//   that no new player is ever stuck, whatever the cave round the room holds (decision 0037);
//   fences to shoot over, with that pillar beyond them;
//   an unlit closet off its north-east corner: light falls in through the doorway, and the floor behind the
//   wall on either side of it stays dark, whatever is lit in the hall;
//   a pen off its east side with a creature in it, behind a fence. The creature can be seen through the
//   bars and shot at over them, but it cannot come out until the player takes a fence down: it is met when
//   the player chooses, and not sprung.
//
// A '?' leaves whatever the cave has there: the three doors, where passages come in, and the rock that
// the closet and the pen do not need.
// '@' is where the player starts, and 'm' a mossback.

using Game.Content;

namespace Game.Gen;

public static class StartRoom
{
    public static readonly TextMap Map = new(
        "eeeeeeeeeeee??eeeeeeeeeeeee",
        "e...................e.....e",
        "e..t......t......t..e.....e",
        "e.........................e",
        "e......ff..oo#o.....eeeeeee",
        "?.....@....o.o......f.....e",
        "e...........reer....f..m..e",
        "e............rr.....eeeeeee",
        "e..t......t......t..e??????",
        "e...................e??????",
        "eeeeeeeeeeee??eeeeeee??????");

    static readonly (int X, int Y) at = Map.Mark('@');

    /// <summary>Where the room's first tile is when the player's tile is the world's (0, 0).</summary>
    public static int OriginX => -at.X;
    public static int OriginY => -at.Y;

    /// <summary>The first tile of each of its three doors, in the world's tiles: north, south, west.</summary>
    public static readonly (int X, int Y)[] Doors =
    [
        (OriginX + 12, OriginY), (OriginX + 12, OriginY + Map.Height - 1), (OriginX, OriginY + at.Y),
    ];

    /// <summary>True if a tile of the world is inside the room's rectangle.</summary>
    public static bool Covers(int x, int y) => x >= OriginX && x < OriginX + Map.Width && y >= OriginY && y < OriginY + Map.Height;

    /// <summary>What the room has at a tile of the world, or nothing where it leaves the cave as it is.</summary>
    public static (ushort Ground, ushort Wall, ushort Object)? At(int x, int y)
    {
        if (!Covers(x, y)) return null;
        char letter = Map.Letter(x - OriginX, y - OriginY);
        if (letter == '?') return null;
        return TextMap.Meaning(letter);
    }

    /// <summary>The places of a mark, in the world's tiles.</summary>
    public static IEnumerable<(int X, int Y)> Marks(char mark) => Map.Marks(mark).Select(m => (m.X + OriginX, m.Y + OriginY));
}
