// Figures (engine guide §6). A figure is put together from parts: head, body, arms and legs. Each part is rows
// of colour keys placed on a fixed frame, 16 wide and 24 tall, with the middle of the feet at (8, 22). A part
// laid over another darkens the pixels under its edge into a seam. Every look is built in three facings.
//
// A figure is about 20 pixels high and 12 wide, half of it head, as the owner's reference figure is
// (docs/art/style.md). It has no outline: where it ends, its own colours end, in a shade darker than the
// body of the part. So its edge is always a dark tone of the colour beside it and never ink.
//
// The colours come from a palette for each person (FigureLook), so one set of drawings serves them all.
// ArtLibrary keeps each figure once made.

using Engine.Graphics;

namespace Game.Art;

/// <summary>Who a figure is: the palette its parts are painted with.</summary>
public sealed record FigureLook(string Name, Pal Palette)
{
    /// <summary>
    /// The player as they start out: a delver in a blue hood and tunic with a yellow scarf. Blue is the
    /// colour furthest from the cave's clay, so the figure is never lost against the floor, and the scarf is
    /// a warm mark that shows which way they face.
    /// </summary>
    public static readonly FigureLook Player = new("player", new Pal
    {
        // Hood: its edge, its body, its lit side, its glint.
        { 'h', Art.Palette.Cloth[1] }, { 'H', Art.Palette.Cloth[2] }, { 'L', Art.Palette.Cloth[3] }, { 'W', Art.Palette.Cloth[4] },
        // Skin: lit, shaded, and in the hood's shadow. Eyes.
        { 's', Art.Palette.Skin[3] }, { 'S', Art.Palette.Skin[2] }, { 'k', Art.Palette.Skin[1] }, { 'e', Art.Palette.Leather[0] },
        // Scarf.
        { 'y', Art.Palette.Flame[3] }, { 'Y', Art.Palette.Flame[4] }, { 'o', Art.Palette.Flame[2] },
        // Tunic: its body, its lit side, its edge.
        { 'c', Art.Palette.Cloth[1] }, { 'C', Art.Palette.Cloth[2] }, { 'd', "#1f2a5e" },
        // Belt, trousers, boots.
        { 'b', Art.Palette.Leather[2] }, { 'B', Art.Palette.Leather[3] },
        { 'p', Art.Palette.Leather[2] }, { 'P', Art.Palette.Leather[3] }, { 'q', Art.Palette.Leather[1] },
        { 'K', Art.Palette.Leather[1] }, { 'j', "#3e2028" },
    });
}

public static class FigureArt
{
    public const int FrameWidth = 16, FrameHeight = 24;

    /// <summary>The pixel of the frame that sits on the figure's place on the ground.</summary>
    public const int FeetX = 8, FeetY = 22;

    readonly record struct Part(int X, int Y, string[] Rows);

    // ---- Towards the camera ----

    static readonly Part HeadFront = new(2, 2,
    [
        "...HHHHHH...",
        "..HLLLLLHH..",
        ".HLWWLLLHHh.",
        ".HLWLLHHHHh.",
        "HLLHkkkkkHhh",
        "HLHksssssshh",
        "HHksessesshh",
        "hHksessesSh.",
        "hhhssssssSh.",
        "..hhsssSSh..",
    ]);

    static readonly Part BodyFront = new(4, 12,
    [
        "oyYYYYyo",
        "cCCyYCCd",
        "cCCCCCcd",
        "bbBYBbbb",
        "cCCCCccd",
        ".cccccd.",
    ]);

    static readonly Part ArmFrontLeft = new(2, 12, ["HL", "cC", "cC", "cc", "sS"]);
    static readonly Part ArmFrontRight = new(12, 12, ["Hh", "cd", "cd", "dd", "sS"]);

    static readonly Part LegsFront = new(4, 18,
    [
        "pPp..ppq",
        "pPp..ppq",
        "KKK..KKj",
        "KKj..KKj",
    ]);

    // ---- Sideways, facing east ----

    static readonly Part HeadSide = new(2, 2,
    [
        "...HHHHHH...",
        "..HLLLLLHH..",
        ".HLWWLLLHHh.",
        ".HLWLLLHHHh.",
        "HLLLHHHHkkh.",
        "HLLHHHHksss.",
        "HHLHHHkssess",
        "hHHHHHksessS",
        "hhHHHHkssssS",
        ".hhhhhhsSSS.",
    ]);

    static readonly Part BodySide = new(5, 12,
    [
        "oyYYyo",
        "cCCCcd",
        "cCCCcd",
        "bbBbbb",
        "cCCccd",
        ".cccd.",
    ]);

    static readonly Part ArmSide = new(7, 13, ["cC", "cC", "cd", "sS"]);

    static readonly Part LegsSide = new(6, 18,
    [
        "pPpq.",
        "pPpq.",
        "KKKj.",
        "KKKKj",
    ]);

    // ---- Away from the camera ----

    static readonly Part HeadBack = new(2, 2,
    [
        "...HHHHHH...",
        "..HLLLLLHH..",
        ".HLWWLLLHHh.",
        ".HLWLLLHHHh.",
        "HLLLLHHHHHhh",
        "HLLLHHHHHHhh",
        "HHLHHHHHHhhh",
        "hHHHHHHHHhh.",
        "hhHHHHHhhhh.",
        "..hhhhhhhh..",
    ]);

    static readonly Part BodyBack = new(4, 12,
    [
        "oyYYYYyo",
        "cCCyoCCd",
        "cCCyCCcd",
        "bbbbbbbb",
        "cCCCCccd",
        ".cccccd.",
    ]);

    /// <summary>A figure standing still, in one of its three facings.</summary>
    public static PixelCanvas Standing(FigureLook look, Facing facing)
    {
        var frame = new PixelCanvas(FrameWidth, FrameHeight);
        switch (facing)
        {
            case Facing.Front:
                Lay(frame, LegsFront, look);
                Lay(frame, BodyFront, look);
                Lay(frame, ArmFrontLeft, look);
                Lay(frame, ArmFrontRight, look);
                Lay(frame, HeadFront, look);
                break;
            case Facing.Side:
                Lay(frame, LegsSide, look);
                Lay(frame, BodySide, look);
                Lay(frame, HeadSide, look);
                Lay(frame, ArmSide, look, seam: true);
                break;
            default:
                Lay(frame, LegsFront, look);
                Lay(frame, BodyBack, look);
                Lay(frame, ArmFrontLeft, look);
                Lay(frame, ArmFrontRight, look);
                Lay(frame, HeadBack, look);
                break;
        }
        return frame;
    }

    // Lays a part on the frame. With a seam, the pixels already there just outside the part's left and right
    // edges are darkened, so that an arm reads against the body it hangs in front of.
    static void Lay(PixelCanvas frame, Part part, FigureLook look, bool seam = false)
    {
        if (seam)
        {
            for (int j = 0; j < part.Rows.Length; j++)
            {
                string row = part.Rows[j];
                int first = row.IndexOfAny(Letters), last = row.LastIndexOfAny(Letters);
                if (first < 0) continue;
                Sprites.Seam(frame, part.X + first - 1, part.Y + j);
                Sprites.Seam(frame, part.X + last + 1, part.Y + j);
            }
        }
        Sprites.Stamp(frame, part.Rows, look.Palette, part.X, part.Y);
    }

    static readonly char[] Letters = [.. "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"];
}
