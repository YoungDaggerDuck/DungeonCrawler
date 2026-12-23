// The temple's two things to carry (milestone 19): a crown of glowcaps, the prize of its coffer, and the stone mask that is laid on its altar to wake the stone again.
// Drawn as the other items are, on a square of sixteen in a few flat tones (decision 0115). ItemArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    // A ring of moss and bark with three glowcaps grown on it, the middle one tall.
    static PixelCanvas GlowcapCrown()
    {
        Rgba[] c = Palette.Glowcap, b = Palette.Bone, m = Palette.Moss;
        return Sprites.Sprite(
        [
            "................",
            "......aAAa......",
            ".....aAWWAa.....",
            ".....AWWAAA.....",
            ".....cddddc.....",
            ".aAa...Bb...aAa.",
            "aAWAa..Bb..aAWAa",
            "cdddc..Bb..cdddc",
            "..Bb...Bb...Bb..",
            "..BbhH.BbhH.Bb..",
            ".hHHHHhHHHHhHHh.",
            ".HHMHHHHMHHHHMM.",
            ".MHMMHMMHHMMHMg.",
            ".gMMMMMMMMMMMgg.",
            "..gggg.gggg.gg..",
            "................",
        ], new Pal { { 'W', c[4] }, { 'A', c[3] }, { 'a', c[2] }, { 'c', c[0] }, { 'd', c[1] }, { 'b', b[1] }, { 'B', b[2] }, { 'g', m[1] }, { 'M', m[2] }, { 'H', m[4] }, { 'h', m[5] } });
    }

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
