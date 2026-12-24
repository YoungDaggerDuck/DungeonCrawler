// Figures (engine guide §6). A figure is put together from parts: head, body, arms and legs. Each part is rows
// of colour keys placed on a fixed layout, 16 wide and 24 tall, with the middle of the feet at (8, 22), and the picture is
// Rise rows higher than that, for what is worn on a head. A part laid over another darkens the pixels under its edge into a
// seam. Every look is built in three facings; what is worn brings parts of its own (FigureLook.Wearing, decision 0138).
//
// A figure is about 21 pixels high and 12 wide, half of it head, as the owner's reference figure is
// (docs/art/style.md). It has no outline: where it ends, its own colours end, in a shade darker than the
// body of the part. So its edge is always a dark tone of the colour beside it and never ink.
//
// This file is the hub: the parts, and a figure standing still. FigureArt.Walk.cs has its walk, and FigureArt.Blows.cs how it
// strikes, shoots and reaches, the only times anything is seen in its hand (the owner: "character should never idle hold
// weapon") but a flame it carries: that, and sitting, and holding up what it was given, are FigureArt.Gestures.cs's. The colours come from a palette for each person (FigureLook), so one set of drawings serves them all.
// ArtLibrary keeps each figure once made.

using Engine.Graphics;

namespace Game.Art;

public static partial class FigureArt
{
    /// <summary>The middle of the feet on the layout the parts are written in, and how many rows more a picture has above it: a hood stands higher than hair.</summary>
    internal const int LaidFeetX = 8, LaidFeetY = 22;
    const int Rise = 4;

    public const int FrameWidth = 16, FrameHeight = 24 + Rise;

    /// <summary>The pixel of the frame that sits on the figure's place on the ground.</summary>
    public const int FeetX = LaidFeetX, FeetY = LaidFeetY + Rise;

    // ---- Heads ----

    static readonly FigurePart HeadFront = new(2, 0,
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

    static readonly FigurePart HeadSide = new(2, 0,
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

    static readonly FigurePart HeadBack = new(2, 0,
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

    static readonly FigurePart BodyFront = new(4, 12, ["oyYyyYyo", "BVoyYotb", "BVTyotTb", "BVTTTTtb", "bBBGGBBb", ".BbbbbB."]);
    static readonly FigurePart BodySide = new(5, 12, ["oyYYyo", "BBVTTu", "BBVTTu", "BBVTtu", "bBBBGb", ".Bbbb."]);
    static readonly FigurePart BodyBack = new(4, 12, ["oyYYYYyo", "BBoyyoBb", "BBBooBBb", "BBBBBBbb", "bBBBBBbb", ".BbbbbB."]);

    // ---- Arms hanging: the lit one, the other, and the near one of a figure seen from its side, from the shoulder down ----

    static readonly string[] ArmLit = ["VT", "VT", "Tt", "sS", "sS"];
    static readonly string[] ArmFar = ["Tt", "Tt", "Tt", "sS", "sS"];
    static readonly string[] ArmNear = ["TT", "Tt", "sS", "sS"];

    // ---- Legs standing ----

    static readonly FigurePart LegsFront = new(4, 18, ["pPp..Ppq", "pPp..Ppq", "KJK..JKj", "KKj..KKj"]);
    static readonly FigurePart LegsSide = new(5, 18, [".pPPq.", ".pPPq.", ".KJKj.", ".KJJKj"]);

    /// <summary>A figure standing still, in one of its three facings, its hands empty.</summary>
    public static PixelCanvas Standing(FigureLook look, Facing facing) =>
        Put(look, facing, facing == Facing.Side ? LegsSide : LegsFront, 0, 0, 0);

    // What a look has of a head, a body and arms.
    static FigurePart HeadOf(FigureLook look, Facing facing) => look.Heads?[(int)facing] ?? (facing switch { Facing.Side => HeadSide, Facing.Front => HeadFront, _ => HeadBack });
    static FigurePart BodyOf(FigureLook look, Facing facing) => look.Bodies?[(int)facing] ?? (facing switch { Facing.Side => BodySide, Facing.Front => BodyFront, _ => BodyBack });

    // Its arm hanging: the lit one, the one away from the light, a tone darker, and the near one of a figure seen from its side.
    static string[] Lit(FigureLook look) => look.Arm ?? ArmLit;
    static string[] Far(FigureLook look) => look.Arm is { } arm ? [.. arm.Select(r => r == "sS" ? r : $"{(r[0] == 'V' ? 'T' : r[0])}{(r[1] is 'V' or 'T' ? 't' : r[1])}")] : ArmFar;
    static string[] Near(FigureLook look) => look.Arm is { } arm ? [.. arm.Skip(1).Select(r => r.Replace('V', 'T'))] : ArmNear;

    // A figure put together: its legs, then its body, arms and head. How far down each arm hangs (from the front and the back),
    // or how far forward the near one swings (from the side), is the walk's.
    static PixelCanvas Put(FigureLook look, Facing facing, FigurePart legs, int left, int right, int swing)
    {
        var frame = new PixelCanvas(FrameWidth, FrameHeight);
        Lay(frame, legs, look, y: Rise);
        Lay(frame, BodyOf(look, facing), look, y: Rise);
        if (facing == Facing.Side)
        {
            Lay(frame, HeadOf(look, facing), look, y: Rise);
            // The shoulder stays where it is and the hand goes: the upper half of the arm moves half as far.
            string[] near = Near(look);
            Lay(frame, new FigurePart(LaidFeetX - 1 + (swing - (swing < 0 ? 1 : 0)) / 2, 13, near[..2]), look, seam: true, y: Rise);
            Lay(frame, new FigurePart(LaidFeetX - 1 + swing, 15, near[2..]), look, seam: true, y: Rise);
            return frame;
        }
        Lay(frame, new FigurePart(2, 12 + left, Lit(look)), look, y: Rise);
        Lay(frame, new FigurePart(12, 12 + right, Far(look)), look, y: Rise);
        Lay(frame, HeadOf(look, facing), look, y: Rise);
        return frame;
    }

    // Lays a part on the frame. With a seam, the pixels already there just outside the part's left and right
    // edges are darkened, so that an arm reads against the body it hangs in front of.
    static void Lay(PixelCanvas frame, FigurePart part, FigureLook look, bool seam = false, int x = 0, int y = 0)
    {
        if (seam)
        {
            for (int j = 0; j < part.Rows.Length; j++)
            {
                string row = part.Rows[j];
                int first = 0, last = row.Length - 1;
                while (first < row.Length && row[first] == '.') first++;
                while (last >= 0 && row[last] == '.') last--;
                if (first > last) continue;
                Sprites.Seam(frame, x + part.X + first - 1, y + part.Y + j);
                Sprites.Seam(frame, x + part.X + last + 1, y + part.Y + j);
            }
        }
        Sprites.Stamp(frame, part.Rows, look.Palette, x + part.X, y + part.Y);
    }
}
