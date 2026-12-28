// What ore is made into, in the bag (decision 0189; ItemArt.cs is the hub): bars of copper and of bronze, and the furnace and the anvil, each carved so much smaller than the one that stands (tools/mockups/export_ores.py, SmithyDrawings.g.cs).

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    static PixelCanvas? OfOres(ushort item)
    {
        if (item == Items.CopperBar) return SmithyDrawings.Bars[0].Colour();
        if (item == Items.BronzeBar) return SmithyDrawings.Bars[1].Colour();
        if (item == Items.Furnace) return SmithyDrawings.FurnaceHeld[0].Colour();
        return item == Items.Anvil ? SmithyDrawings.AnvilHeld[0].Colour() : null;
    }
}
