// Figures (engine guide §6). A figure is put together from parts: head, body, arms and legs. Each part is rows
// of colour keys placed on a fixed frame, 16 wide and 24 tall, with the middle of the feet at (8, 22). A part
// laid over another darkens the pixels under its edge into a seam. Every look is built in three facings.
//
// A figure is about 21 pixels high and 12 wide, half of it head, as the owner's reference figure is
// (docs/art/style.md). It has no outline: where it ends, its own colours end, in a shade darker than the
// body of the part. So its edge is always a dark tone of the colour beside it and never ink.
//
// This file is the hub: the parts, and a figure standing still. FigureArt.Walk.cs has its walk, and FigureArt.Blows.cs how it
// strikes, shoots and reaches, the only times anything is seen in its hand (the owner: "character should never idle hold
// weapon"). The colours come from a palette for each person (FigureLook), so one set of drawings serves them all.
// ArtLibrary keeps each figure once made.

using Engine.Graphics;

namespace Game.Art;

public static partial class FigureArt
{
    public const int FrameWidth = 16, FrameHeight = 24;

    /// <summary>The pixel of the frame that sits on the figure's place on the ground.</summary>
    public const int FeetX = 8, FeetY = 22;

    readonly record struct Part(int X, int Y, string[] Rows);

    // ---- Heads ----

    static readonly Part HeadFront = new(2, 0,
    [
        "...nN..nN...",
        "..NMMNNMNNn.",
        ".NMMNNMMNNn.",
        "NMMNNNNMNNNn",
        "NMbbbbbbbbNn",
        "bhlLhbhlLhbb",
        "bhglhbhglhbn",
        "NNnsNNssNnnn",
        "nNssesseSnn.",
        ".nssesseSd..",
        "..xssssxS...",
        "...sSSSd....",
    ]);

    static readonly Part HeadSide = new(2, 0,
    [
        "..nN.nN.....",
        ".NMMNMMNNn..",
        "NMMNNMMNNNn.",
        "NMNNNNMMNNN.",
        "NNbbbbbbbbNn",
        "NbbbbbbhlLhb",
        "nNNNNbbhglh.",
        "nNNNnNNNssn.",
        "nNNNnSssses.",
        ".nNNndssses.",
        "..nnndxsssS.",
        "....ddsSS...",
    ]);

    static readonly Part HeadBack = new(2, 0,
    [
        "...nN..nN...",
        "..NMMNNMNNn.",
        ".NMMNNMMNNn.",
        "NMMNNNNMNNNn",
        "NMNNNNNNNNNn",
        "bbbbbbbbbbbb",
        "bbbbbbbbbbbn",
        "NNMNNNNMNNnn",
        "nNNNNnNNNnn.",
        ".nNNnnNNnn..",
        "..nnnnnnn...",
        "...dSSdd....",
    ]);

    // ---- Bodies ----

    static readonly Part BodyFront = new(4, 12, ["oyYyyYyo", "BVoyYotb", "BVTyotTb", "BVTTTTtb", "bBBGGBBb", ".BbbbbB."]);
    static readonly Part BodySide = new(5, 12, ["oyYYyo", "BBVTTu", "BBVTTu", "BBVTtu", "bBBBGb", ".Bbbb."]);
    static readonly Part BodyBack = new(4, 12, ["oyYYYYyo", "BBoyyoBb", "BBBooBBb", "BBBBBBbb", "bBBBBBbb", ".BbbbbB."]);

    // ---- Arms hanging: the lit one, the other, and the near one of a figure seen from its side, from the shoulder down ----

    static readonly string[] ArmLit = ["VT", "VT", "Tt", "sS", "sS"];
    static readonly string[] ArmFar = ["Tt", "Tt", "Tt", "sS", "sS"];
    static readonly string[] ArmNear = ["TT", "Tt", "sS", "sS"];

    // ---- Legs standing ----

    static readonly Part LegsFront = new(4, 18, ["pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"]);
    static readonly Part LegsSide = new(5, 18, [".pPPq.", ".pPPq.", ".KJKj.", ".KJJKj"]);

    /// <summary>A figure standing still, in one of its three facings, its hands empty.</summary>
    public static PixelCanvas Standing(FigureLook look, Facing facing) =>
        Put(look, facing, facing == Facing.Side ? LegsSide : LegsFront, 0, 0, 0);

    // A figure put together: its legs, then its body, arms and head. How far down each arm hangs (from the front and the back),
    // or how far forward the near one swings (from the side), is the walk's.
    static PixelCanvas Put(FigureLook look, Facing facing, Part legs, int left, int right, int swing)
    {
        var frame = new PixelCanvas(FrameWidth, FrameHeight);
        Lay(frame, legs, look);
        switch (facing)
        {
            case Facing.Side:
                Lay(frame, BodySide, look);
                Lay(frame, HeadSide, look);
                // The shoulder stays where it is and the hand goes: the upper half of the arm moves half as far.
                Lay(frame, new Part(FeetX - 1 + (swing - (swing < 0 ? 1 : 0)) / 2, 13, ArmNear[..2]), look, seam: true);
                Lay(frame, new Part(FeetX - 1 + swing, 15, ArmNear[2..]), look, seam: true);
                break;
            default:
                Lay(frame, facing == Facing.Front ? BodyFront : BodyBack, look);
                Lay(frame, new Part(2, 12 + left, ArmLit), look);
                Lay(frame, new Part(12, 12 + right, ArmFar), look);
                Lay(frame, facing == Facing.Front ? HeadFront : HeadBack, look);
                break;
        }
        return frame;
    }

    // Lays a part on the frame. With a seam, the pixels already there just outside the part's left and right
    // edges are darkened, so that an arm reads against the body it hangs in front of.
    static void Lay(PixelCanvas frame, Part part, FigureLook look, bool seam = false, int x = 0, int y = 0)
    {
        if (seam)
        {
            for (int j = 0; j < part.Rows.Length; j++)
            {
                string row = part.Rows[j];
                int first = row.IndexOfAny(Letters), last = row.LastIndexOfAny(Letters);
                if (first < 0) continue;
                Sprites.Seam(frame, x + part.X + first - 1, y + part.Y + j);
                Sprites.Seam(frame, x + part.X + last + 1, y + part.Y + j);
            }
        }
        Sprites.Stamp(frame, part.Rows, look.Palette, x + part.X, y + part.Y);
    }

    static readonly char[] Letters = [.. "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"];
}
