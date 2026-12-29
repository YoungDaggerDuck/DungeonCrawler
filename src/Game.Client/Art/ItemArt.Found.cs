// What the chests of the lands give, as it lies in the bag (decision 0211; ItemArt.cs is the hub; the drawings are TrinketDrawings.g.cs, written by tools/mockups/export_trinkets.py): one after another in the order of Content's Items.Found.cs.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    static PixelCanvas? OfTheLands(ushort item) =>
        item >= Items.FirstTrinket && item <= Items.RavenKey ? TrinketDrawings.Held[item - Items.FirstTrinket].Colour() : item >= Items.Honey && item < Items.Honey + SiteDrawings.Held.Length ? SiteDrawings.Held[item - Items.Honey].Colour() : item >= Items.RavenFeather && item < Items.RavenFeather + PropDrawings.Held.Length ? PropDrawings.Held[item - Items.RavenFeather].Colour() : null;
}
