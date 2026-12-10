// Figures (engine guide §6). A figure is put together from parts: head, body, arms and legs. Each part is rows
// of colour keys placed on a fixed frame, 16 wide and 24 tall, with the middle of the feet at (8, 22). A part
// laid over another darkens the pixels under its edge into a seam. Every look is built in three facings.
//
// The colours come from a palette for each person (FigureLook), so one set of drawings serves them all.
// The finished figure gets a tinted outline. ArtLibrary keeps each one once made.

using Engine.Graphics;

namespace Game.Art;

/// <summary>Who a figure is: the palette its parts are painted with.</summary>
public sealed record FigureLook(string Name, Pal Palette)
{
    /// <summary>The player as they start out: brown hair, a blue tunic.</summary>
    public static readonly FigureLook Player = new("player", new Pal
    {
        { 'h', Art.Palette.Hair[1] }, { 'H', Art.Palette.Hair[2] }, { 'L', Art.Palette.Hair[3] },
        { 's', Art.Palette.Skin[3] }, { 'S', Art.Palette.Skin[2] }, { 'e', Art.Palette.Hair[0] },
        { 'c', Art.Palette.Cloth[2] }, { 'C', Art.Palette.Cloth[3] }, { 'd', Art.Palette.Cloth[1] },
        { 'b', Art.Palette.Leather[2] }, { 'B', Art.Palette.Leather[3] }, { 'y', Art.Palette.Flame[3] },
        { 'p', Art.Palette.Wood[2] }, { 'P', Art.Palette.Wood[3] }, { 'q', Art.Palette.Wood[1] },
        { 'k', Art.Palette.Leather[0] }, { 'K', Art.Palette.Leather[1] },
    });
}

public static class FigureArt
{
    public const int FrameWidth = 16, FrameHeight = 24;

    /// <summary>The pixel of the frame that sits on the figure's place on the ground.</summary>
    public const int FeetX = 8, FeetY = 22;

    readonly record struct Part(int X, int Y, string[] Rows);

    // ---- Towards the camera ----

    static readonly Part HeadFront = new(3, 1,
    [
        "..hhhhhh..",
        ".hHHLLHHh.",
        "hHHLHHHHHh",
        "hHHHHHHHHh",
        "hHhsssshHh",
        "hhssssssSh",
        ".sesssseS.",
        ".sesssseS.",
        ".ssssssSS.",
        "..ssssSS..",
    ]);

    static readonly Part BodyFront = new(4, 11,
    [
        "cCCCCCcd",
        "cCCCCccd",
        "cCCCcccd",
        "bbbyBbbb",
        "cCcccccd",
        ".ccccdd.",
    ]);

    static readonly Part ArmFrontLeft = new(2, 11, ["cC", "cC", "cC", "cc", "sS", "sS"]);
    static readonly Part ArmFrontRight = new(12, 11, ["cd", "cd", "cd", "dd", "sS", "sS"]);

    static readonly Part LegsFront = new(4, 17,
    [
        "pPp..ppq",
        "pPp..ppq",
        "pPp..ppq",
        "KKK..KKk",
        "KKK..KKk",
    ]);

    // ---- Sideways, facing east ----

    static readonly Part HeadSide = new(3, 1,
    [
        "..hhhhhh..",
        ".hHHLLHHh.",
        "hHHLHHHHHh",
        "hHHHHHHHHh",
        "hHHHhsssh.",
        "hHHhsssss.",
        "hHHhssesS.",
        "hhHhssesS.",
        ".hhsssssS.",
        "..hssssS..",
    ]);

    static readonly Part BodySide = new(5, 11,
    [
        "cCCCcd",
        "cCCCcd",
        "cCCccd",
        "bbbBbb",
        "cCcccd",
        ".cccd.",
    ]);

    static readonly Part ArmSide = new(7, 11, ["cC", "cC", "cC", "cd", "sS", "sS"]);

    static readonly Part LegsSide = new(6, 17,
    [
        "pPpq.",
        "pPpq.",
        "pPpq.",
        "KKKk.",
        "KKKKk",
    ]);

    // ---- Away from the camera ----

    static readonly Part HeadBack = new(3, 1,
    [
        "..hhhhhh..",
        ".hHHLLHHh.",
        "hHHLHHHHHh",
        "hHHHHHHHHh",
        "hHHHHHHHHh",
        "hHHHHHHHHh",
        "hHHHHHHHHh",
        ".hHHHHHHh.",
        ".shhhhhhS.",
        "..ssssSS..",
    ]);

    static readonly Part BodyBack = new(4, 11,
    [
        "cCCCCCcd",
        "cCCCCccd",
        "cCCCcccd",
        "bbbbbbbb",
        "cCcccccd",
        ".ccccdd.",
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
        Sprites.AddTintedOutline(frame);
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
