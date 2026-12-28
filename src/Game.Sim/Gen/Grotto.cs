// One grotto (Grottos.cs; decision 0169): the box of tiles it lies in, and what each of them is, by a letter.
//
//   #  the coast's rock round it          .  sand under the roof        o  sand where the roof has fallen in, in the day
//   ~  a pool                             C  its chest                   c  a cask         p  pebbles
//   and a space for a tile it leaves as it is

namespace Game.Gen;

public sealed class Grotto
{
    /// <summary>How many tiles the box is across and down.</summary>
    public const int Box = 45;

    public required int X { get; init; }
    public required int Y { get; init; }

    readonly char[] what = new char[Box * Box];

    /// <summary>Its letter at a tile of the world; a space outside its box.</summary>
    public char At(int x, int y) => (uint)(x - X) < Box && (uint)(y - Y) < Box ? what[(y - Y) * Box + x - X] : ' ';

    internal ref char Of(int i, int j) => ref what[j * Box + i];

    /// <summary>Where its chest stands, and where its way comes out on the beach, in tiles; and whether rock has fallen across that way, so that one has to dig.</summary>
    public (int X, int Y) Chest { get; internal set; }
    public (int X, int Y) Mouth { get; internal set; }
    public bool Shut { get; internal set; }

    /// <summary>How many tiles of its walls are missing, where ways somebody planned go in and out of it: 0 for one with no way in but from the beach.</summary>
    public int Open { get; internal set; }

    /// <summary>True if it has a pool under the hole in its roof; else it is dry, and there are casks by the chest.</summary>
    public bool Pool { get; internal set; }
}
