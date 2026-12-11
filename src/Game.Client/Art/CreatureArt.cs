// Creatures. Each is a small picture with hard edges and no outline, in three facings like a figure: towards
// the camera, sideways (drawn facing east, mirrored for west) and away. Eyes that shine are its glow picture,
// so they show in the dark (engine guide §5.10).
//
// The mossback is the first: a beetle of the cave with moss on its shell. Its green is far from the clay of
// the floor, and its eyes are the first thing seen of it.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class CreatureArt
{
    // Kept as a table that cannot grow, since it is handed to the painter to be read (guide §2).
    static readonly IReadOnlyDictionary<char, Rgba> MossbackPal = new Pal
    {
        // Shell: its edge, its shade, its body, its light, and the moss on top. Then the body under it, and the eyes.
        { 'g', Palette.Leaf[1] }, { 'm', "#27684a" }, { 'M', Palette.Leaf[2] }, { 'L', Palette.Leaf[3] }, { 'G', Palette.Leaf[4] },
        { 'k', "#4a2a34" }, { 'K', "#6a3a40" }, { 'E', Palette.Flame[4] },
    };

    static readonly string[] MossbackFront =
    [
        "....GGgGG....",
        "..gGMMMMMGg..",
        ".gMLLMMMMMMg.",
        ".gMLLMMMMMmg.",
        "gMMMMMMMMMmmg",
        "gMMMMMMMMmmmg",
        "gmmmmmmmmmmmg",
        ".kKEKKKKKEKk.",
        ".kkKKKKKKKkk.",
        "..k.k...k.k..",
    ];

    static readonly string[] MossbackSide =
    [
        "...GGgGG.....",
        ".gGMMMMMGg...",
        "gMLLMMMMMMg..",
        "gMLLMMMMMmg..",
        "gMMMMMMMMmmgK",
        "gMMMMMMMmmmKK",
        "gmmmmmmmmmkEK",
        ".kkKKKKKKKKKk",
        "..k..k..k....",
        ".k..k..k.....",
    ];

    static readonly string[] MossbackBack =
    [
        "....GGgGG....",
        "..gGMMMMMGg..",
        ".gMLLMMMMMMg.",
        ".gMLLMMMMMmg.",
        "gMMLMMMMMMmmg",
        "gMMMMMMMMmmmg",
        "gMMMMMMMmmmmg",
        ".gmmmmmmmmmg.",
        "..kk.....kk..",
        "..k.......k..",
    ];

    /// <summary>A mossback, in one of its three facings. Its eyes are its glow.</summary>
    public static Picture Mossback(Facing facing)
    {
        string[] rows = facing switch { Facing.Front => MossbackFront, Facing.Side => MossbackSide, _ => MossbackBack };
        PixelCanvas colour = Sprites.Sprite(rows, MossbackPal);
        PixelCanvas? glow = null;
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] == 'E') (glow ??= new PixelCanvas(colour.Width, colour.Height)).SetPixel(x, y, MossbackPal['E']);
        return new Picture(colour, colour.Width / 2, colour.Height, glow) { ShadowWidth = 12 };
    }

    /// <summary>The picture of a creature by its kind.</summary>
    public static Picture Paint(ushort kind, Facing facing) => kind switch
    {
        Creatures.Mossback => Mossback(facing),
        _ => throw new ArgumentException($"There is no picture for the creature '{Creatures.Of(kind).Name}'."),
    };
}
