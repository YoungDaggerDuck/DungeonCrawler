// Ore and what is made of it, in the bag (decisions 0189 and 0203; ItemArt.cs is the hub): each ore in the shapes of its lumps, bars, gems, and the furnace, the anvil, the bellows and the jeweller's bench, each carved so much smaller than the one that stands
// (tools/mockups/export_ores.py).

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    static PixelCanvas? OfOres(ushort item) => OreDrawing(item)?.Colour();

    static Drawing? OreDrawing(ushort item)
    {
        if (item == Items.CopperOre) return OreItems.Ores[0];
        if (item == Items.TinOre) return OreItems.Ores[1];
        if (item == Items.Coal) return OreItems.Ores[2];
        if (item == Items.IronOre) return OreItems.Ores[3];
        if (item == Items.Lodestone) return OreItems.Ores[4];
        if (item >= Items.FirstGem && item < Items.FirstGem + Gems.Count) return OreItems.Gems[item - Items.FirstGem];
        if (item == Items.CopperBar) return SmithyDrawings.Bars[0];
        if (item == Items.BronzeBar) return SmithyDrawings.Bars[1];
        if (item == Items.IronBar) return OreItems.Bars[0];
        if (item == Items.SteelBar) return OreItems.Bars[1];
        if (item == Items.Furnace) return SmithyDrawings.FurnaceHeld[0];
        if (item == Items.Bellows) return SmithyDrawings.BellowsHeld[0];
        if (item == Items.GemBench) return SmithyDrawings.GemBenchHeld[0];
        return item == Items.Anvil ? SmithyDrawings.AnvilHeld[0] : null;
    }
}
