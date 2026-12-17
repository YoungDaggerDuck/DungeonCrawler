// Creatures. Each is a small picture with hard edges and no outline, in three facings like a figure: towards
// the camera, sideways (drawn facing east, mirrored for west) and away. Eyes that shine are its glow picture,
// so they show in the dark (engine guide §5.10).
//
// The mossback is the first: a beetle of the cave with moss on its shell. The critters of natural places (decision
// 0074), a motewing and a mudhop, are specks beside it: a few pixels each, as small things are. Its green is far from the clay of
// the floor, and its eyes are the first thing seen of it.
//
// A creature may wear another's figure (CreatureKind.Figure) in tints of its own: its shape is its figure's
// rows, and its palette is the one kept under its own name. The cinderback wears the mossback's, with a shell of
// cinders and embers where the moss was (decision 0049).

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

    // The cinderback's: a shell of charcoal with embers on top, a dark red body, eyes of flame.
    static readonly IReadOnlyDictionary<char, Rgba> CinderbackPal = new Pal
    {
        { 'g', "#362d32" }, { 'm', "#3c3236" }, { 'M', "#4c4044" }, { 'L', "#62545a" }, { 'G', Palette.Copper[2] },
        { 'k', "#3e1e24" }, { 'K', "#64282a" }, { 'E', Palette.Flame[3] },
    };

    // The motewing's (decision 0074): pale wings with a warm edge, a small brown body.
    static readonly IReadOnlyDictionary<char, Rgba> MotewingPal = new Pal
    {
        { 'W', "#f2ead0" }, { 'w', "#d8c892" }, { 'v', "#b0965e" }, { 'b', "#6e4a38" }, { 'B', "#8a5e44" },
    };

    // The mudhop's: an olive back lit on top, a pale belly, dark eyes that are not ink.
    static readonly IReadOnlyDictionary<char, Rgba> MudhopPal = new Pal
    {
        { 'g', "#3e5428" }, { 'G', "#5a7432" }, { 'L', "#7c9a42" }, { 'Y', "#c8c08a" }, { 'e', "#2e3a24" }, { 'E', "#d8e0a0" },
    };

    // The palettes, by the name of the creature that wears each.
    static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<char, Rgba>> Palettes = new Dictionary<string, IReadOnlyDictionary<char, Rgba>>
    {
        ["mossback"] = MossbackPal,
        ["cinderback"] = CinderbackPal,
        ["motewing"] = MotewingPal,
        ["mudhop"] = MudhopPal,
    };

    // A motewing, wings open, seen from in front, from the side (wings raised over its back) and from behind.
    static readonly string[] MotewingFront = [".W...W.", "WwW.WwW", "WwvbvwW", ".wvbvw.", "..vBv..", "...b..."];
    static readonly string[] MotewingSide = ["..WW...", ".WwwW..", ".Wwvw..", "..vwv..", ".bBBbB.", "......."];
    static readonly string[] MotewingBack = [".v...v.", "WwW.WwW", "WwwbwwW", ".wvbvw.", "..vbv..", "...b..."];

    // A mudhop, squat and round, seen from in front, from the side and from behind.
    static readonly string[] MudhopFront = [".E....E.", "eGGLLGGe", "gGLLLLGg", "gGYYYYGg", ".gGYYGg.", "g.g..g.g"];
    static readonly string[] MudhopSide = ["....Ee..", "..gGLLg.", ".gGLLLGg", "gGGYYGg.", "ggGYYgg.", "g..g.g.."];
    static readonly string[] MudhopBack = ["........", ".gGLLGg.", "gGLLLLGg", "gGLGGLGg", ".gGGGGg.", "g.g..g.g"];

    // A small creature's figure in one of its facings: no glow, a small shadow.
    static Picture Small(string[] front, string[] side, string[] back, Facing facing, IReadOnlyDictionary<char, Rgba> pal, int shadow)
    {
        PixelCanvas colour = Sprites.Sprite(facing switch { Facing.Front => front, Facing.Side => side, _ => back }, pal);
        return new Picture(colour, colour.Width / 2, colour.Height) { ShadowWidth = shadow };
    }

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

    /// <summary>A mossback's figure, in one of its three facings, in a palette. Its eyes are its glow.</summary>
    static Picture Mossback(Facing facing, IReadOnlyDictionary<char, Rgba> pal)
    {
        string[] rows = facing switch { Facing.Front => MossbackFront, Facing.Side => MossbackSide, _ => MossbackBack };
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        PixelCanvas? glow = null;
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] == 'E') (glow ??= new PixelCanvas(colour.Width, colour.Height)).SetPixel(x, y, pal['E']);
        return new Picture(colour, colour.Width / 2, colour.Height, glow) { ShadowWidth = 12 };
    }

    /// <summary>The picture of a creature by its kind: its figure's shape, in its own palette.</summary>
    public static Picture Paint(ushort kind, Facing facing)
    {
        CreatureKind creature = Creatures.Of(kind);
        string figure = creature.Figure.Length > 0 ? creature.Figure : creature.Name;
        if (!Palettes.TryGetValue(creature.Name, out IReadOnlyDictionary<char, Rgba>? pal))
            throw new ArgumentException($"There is no palette for the creature '{creature.Name}'.");
        return figure switch
        {
            "mossback" => Mossback(facing, pal),
            "motewing" => Small(MotewingFront, MotewingSide, MotewingBack, facing, pal, 5),
            "mudhop" => Small(MudhopFront, MudhopSide, MudhopBack, facing, pal, 7),
            _ => throw new ArgumentException($"There is no figure '{figure}' for the creature '{creature.Name}'."),
        };
    }
}
