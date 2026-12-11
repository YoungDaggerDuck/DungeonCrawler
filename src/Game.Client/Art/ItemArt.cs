// Items: what is carried, and what lies on the ground as a drop. Each is a small picture with hard edges and
// no outline, ending in a darker shade of its own colour (docs/art/style.md). A thing that is also an object
// in the world (a torch, a fence) is shown by that object's own picture, so the two cannot drift apart.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class ItemArt
{
    /// <summary>A wooden pick: a pale head on a darker handle.</summary>
    public static PixelCanvas WoodPick()
    {
        Rgba[] w = Palette.Wood;
        var pal = new Pal { { 'h', w[2] }, { 'H', w[3] }, { 'L', w[4] }, { 'G', w[5] }, { 'b', w[1] }, { 'B', w[2] } };
        return Sprites.Sprite(
        [
            "...hHHHHh...",
            ".hHLGGLLHHh.",
            "hHLh.bB.hLHh",
            "hh...bB...Hh",
            "....bBb...hh",
            "....bBb.....",
            "...bBb......",
            "...bBb......",
            "..bBb.......",
            "..bBb.......",
            ".bBb........",
            ".bb.........",
        ], pal);
    }

    /// <summary>A lump of a material, in four tones from its edge to its light.</summary>
    public static PixelCanvas Lump(Rgba edge, Rgba shade, Rgba body, Rgba light)
    {
        var pal = new Pal { { 's', edge }, { 'm', shade }, { 'M', body }, { 'L', light } };
        return Sprites.Sprite(
        [
            "...sMMs...",
            "..sMLLMs..",
            ".sMLLLMMs.",
            "sMMLLMMMms",
            "sMMMMMMmms",
            "smMMMMmmms",
            ".smmmmmms.",
            "..ssssss..",
        ], pal);
    }

    /// <summary>The picture of an item by its kind.</summary>
    public static PixelCanvas Paint(ushort item) => item switch
    {
        Items.WoodPick => WoodPick(),
        Items.Earth => Lump(Palette.Ochre[2], Palette.Ochre[3], Palette.Ochre[4], Palette.Ochre[5]),
        Items.Stone => Lump(Rgba.Hex("#3a3552"), Palette.Stone[2], Palette.Stone[3], Palette.Stone[4]),
        Items.Torch => ObjectArt.Torch(0).Colour,
        Items.Fence => ObjectArt.Fence().Colour,
        _ => throw new ArgumentException($"There is no picture for the item '{Items.Of(item).Name}'."),
    };
}
