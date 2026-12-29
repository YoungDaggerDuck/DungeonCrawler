// What the layers of rock give (milestone 25, Game.Content's Items.Layers.cs). A block of a rock is shown as the world shows it, by the painter of walls itself, so that the two cannot drift apart (BuiltIcons.Rock); the picks are the owner's own shapes
// (ToolArt.Picks.g.cs). ItemArt.cs is the hub.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    static PixelCanvas? OfLayers(ushort item)
    {
        if (item == Items.IronOre) return IronOre();
        return item >= Items.Rimstone && item <= Items.NavyMarble ? BuiltIcons.Rock(Tiles.Named(Items.Of(item).Places)!.Id) : null;
    }

    // As the ores of the shore's chests are drawn, its metal the red of rust.
    static PixelCanvas IronOre() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".....aaab.......",
        "...aacaade......",
        "...afcaade......",
        "...aaaaddfc.....",
        "..daaaadffcg....",
        "..daaaafccchi...",
        ".daaaaaachhhii..",
        ".ddffaadddheeei.",
        ".bdffcddddbbeei.",
        "..ffhhhddbbfbei.",
        "..ighgbbbbffcei.",
        "...ggieeeeffjj..",
        ".....icciihgj...",
    ], new Pal { { 'a', "#8e92a8" }, { 'b', "#4e5268" }, { 'c', "#d88c68" }, { 'd', "#6c7088" }, { 'e', "#363a4e" }, { 'f', "#f0b89c" }, { 'g', "#8a4032" }, { 'h', "#b46248" }, { 'i', "#262a38" }, { 'j', "#5e2c28" } });
}
