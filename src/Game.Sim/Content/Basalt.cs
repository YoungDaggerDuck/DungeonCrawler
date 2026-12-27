// What the state of a tile of basalt columns says (decision 0172; Tiles.Stillfire.cs): how much of it the moss has taken or the ash lies on, how much still glows low down between its columns, and, for the ground of them, what ground lies under
// it, which shows in its gaps and past its edge. Generation gives it from where the tile lies between the two lands; what a player sets down has 0: bare and cold.
//
//   bits 0 to 2   0 bare; 1 to 3 green by so many thirds; 4 to 7 dusted with ash by so many quarters, from 4
//   bits 3 to 5   how hot, 0 to 7
//   bits 6 and 7  for ground: which of Grounds lies under it
//
// The same bits, for a thing of columns that stands on the ground, say how green or dusted it is over which part of it a tile is (Tiles.PartOf).

namespace Game.Content;

public static class Basalt
{
    public const int MostGreen = 3, MostDust = 4, MostHeat = 7;

    /// <summary>The grounds that may lie under a floor of columns.</summary>
    public static readonly ushort[] Grounds = [Tiles.Loam, Tiles.Ash, Tiles.EarthGround, Tiles.StoneGround];

    /// <summary>The state of a tile so green (0 to MostGreen) or, if not green, so dusted (0 to MostDust), so hot, over one of Grounds.</summary>
    public static byte Of(int green, int dust, int heat, int under = 0) => (byte)((green > 0 ? green : dust > 0 ? MostGreen + dust : 0) | heat << 3 | under << 6);

    public static int Green(byte state) => (state & 7) <= MostGreen ? state & 7 : 0;

    public static int Dust(byte state) => Math.Max(0, (state & 7) - MostGreen);

    public static int Heat(byte state) => state >> 3 & 7;

    /// <summary>The ground under a floor of columns.</summary>
    public static ushort Under(byte state) => Grounds[state >> 6];

    /// <summary>Which of Grounds a ground is; the first for any other.</summary>
    public static int Of(ushort ground) => Math.Max(0, Array.IndexOf(Grounds, ground));
}
