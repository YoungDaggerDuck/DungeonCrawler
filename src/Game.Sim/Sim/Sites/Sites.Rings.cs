// Crystal rings when it is struck (Sites.cs is the hub): a large one low, a small one high, and what is of crystal round about answers. It is to be heard and seen, and does nothing.

using Game.Content;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>True for what rings: crystals large and small, in the rock and out of it, stones with crystals in them, and the shell of a geode.</summary>
    public static bool Rings(ushort tile) => tile is >= Tiles.CrystalFirst and < Tiles.StoneFlowerFirst || Tiles.OfHues(tile, Tiles.GeodeWallFirst);

    internal void Ring(ushort tile, int x, int y)
    {
        bool low = Tiles.OfHues(tile, Tiles.CrystalFirst) || Tiles.OfHues(tile, Tiles.CrystalWallFirst) || Tiles.OfHues(tile, Tiles.GeodeWallFirst), high = Tiles.OfHues(tile, Tiles.CrystalSeedFirst);
        s.Sounds.At(low ? Cues.CrystalLow : high ? Cues.CrystalHigh : Cues.CrystalMid, (x + 0.5) * TS, (y + 0.5) * TS);
        Tell(SiteMoment.Rings, (x + 0.5) * TS, (y + 0.5) * TS, tile);
    }
}
