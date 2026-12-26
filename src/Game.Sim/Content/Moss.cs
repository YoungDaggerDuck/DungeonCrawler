// How moss over a floor is written in a tile (decision 0121): its state holds two numbers from 0 to Most, how far it has grown now, which is
// what is seen, and how far it would grow if nothing kept it back. Moss that fire has driven off is still there, grown to nothing, and grows
// again once the fire is gone. What moves it is Game.Sim's Overgrowth.

namespace Game.Content;

public static class Moss
{
    /// <summary>The most it grows: at 1 it is in the joints of the slabs, at 6 over all of them.</summary>
    public const int Most = 6;

    /// <summary>How far it must have grown for the waking stone to slide in it.</summary>
    public const int Deep = 3;

    /// <summary>How near a fire no moss is left, and how near it none that is deep: in tiles, squared (Kept).</summary>
    public const int Bare = 5, Scant = 13;

    /// <summary>
    /// The most moss grows at a place so far from the nearest fire, in tiles, squared: none within two tiles and a bit, a little at three, and past that as much as it
    /// likes. So a torch keeps a round ring of bare stone some five tiles across.
    /// </summary>
    public static int Kept(int far2) => far2 <= Bare ? 0 : far2 <= 8 ? 1 : far2 <= 10 ? 2 : far2 <= Scant ? 4 : Most;

    /// <summary>How far from it a fire keeps moss back at all, in whole tiles.</summary>
    public const int Reach = 3;

    /// <summary>The state of moss that has grown so far, and would grow so far.</summary>
    public static byte State(int now, int would) => (byte)(now | (would << 3));

    /// <summary>How far it has grown.</summary>
    public static int Now(byte state) => state & 7;

    /// <summary>How far it would grow.</summary>
    public static int Would(byte state) => state >> 3 & 7;
}
