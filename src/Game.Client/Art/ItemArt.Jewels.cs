// What is made at the jeweller's bench, as it lies in the bag (decision 0205; ItemArt.cs is the hub): the rings, each gem in a cut of its own and each metal in its own tones, the charm of lodestone, and the compass, whose needle turns (ArtLibrary.Needle). The pictures are
// JewelDrawings.g.cs, written by tools/mockups/export_jewels.py.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    static PixelCanvas? OfJewels(ushort item) =>
        GemRings.At(item) is var (gem, metal) ? JewelDrawings.Rings[gem * Items.Metals + (int)metal].Colour()
        : item == Items.LodeCharm ? JewelDrawings.Charm[0].Colour()
        : item == Items.Compass ? Pointing(0) : null;

    /// <summary>The compass with its needle pointing that many sixteenths of a round clockwise from straight up.</summary>
    public static PixelCanvas Pointing(int way) => JewelDrawings.Compass[way & 15].Colour();
}
