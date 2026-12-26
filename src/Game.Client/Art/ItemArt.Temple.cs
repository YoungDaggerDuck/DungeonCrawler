// The stone mask that is laid on the temple's altar to wake the stone again (milestone 19). The temple's other prize, the crown of glowcaps, is drawn with what else is worn
// (tools/mockups/look_items.py, ItemArt.g.cs). Drawn as the other items are, on a square of sixteen in a few flat tones (decision 0115). ItemArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    // A face of pale stone, closed eyes under a brow, and the leaf of the temple's lock on it in light.
    static PixelCanvas StoneMask()
    {
        Rgba[] s = Palette.TempleStone, l = Palette.TempleLight;
        return Sprites.Sprite(
        [
            "................",
            "...HHHHHHHHHH...",
            "..HhhhhhhhhhhM..",
            "..HhhhhttthhhM..",
            "..HhhhtTTthhhM..",
            "..HhhhtTTthhhM..",
            "..HhhhhttthhhM..",
            "..HhhhhhthhhhM..",
            "..HddddhhddddM..",
            "..HhDDhhhhDDhM..",
            "..HhhhhhhhhhhM..",
            "..mhhhhhhhhhhM..",
            "..mhhhddddhhmM..",
            "...mhhhhhhhmM...",
            "....MMMMMMMM....",
            "................",
        ], new Pal { { 'H', s[7] }, { 'h', s[5] }, { 'm', s[4] }, { 'M', s[3] }, { 'd', s[3] }, { 'D', s[1] }, { 't', l[2] }, { 'T', l[3] } });
    }
}
