// A figure using something (decision 0113): striking, shooting and reaching. Only here is anything seen in a hand. A blow is
// three pictures: the arm raised, the tool on its way, the tool down. A tool points where its picture is turned over to, so
// it is the owner's own pixels each time (ToolArt.cs).
//
// The frame is wider and taller than a figure's own, for the tool: its feet are at (BlowFeetX, BlowFeetY). From the side the near arm
// strikes; from the front the arm on the left of the screen, the tool going across in front of the figure; from the back the
// other, the tool beyond its head. FigureArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class FigureArt
{
    public const int BlowWidth = 56, BlowHeight = 52, BlowFeetX = 28, BlowFeetY = 36;

    // From a part's place on a figure's own frame to its place on this one.
    const int AcrossBy = BlowFeetX - FeetX, DownBy = BlowFeetY - FeetY;

    /// <summary>A figure doing something, with the tool it does it with, if any, at a step of its walk, or standing (-1).</summary>
    public static PixelCanvas Using(FigureLook look, Facing facing, Doing doing, ushort item, int step = -1)
    {
        var frame = new PixelCanvas(BlowWidth, BlowHeight);
        PixelCanvas? tool = doing == Doing.Reaching ? null : doing == Doing.Shooting ? ToolArt.BowInUse() : ToolArt.Paint(item);
        switch (facing)
        {
            case Facing.Side: FromTheSide(frame, look, doing, tool, step); break;
            case Facing.Front: FromTheFront(frame, look, doing, tool, step); break;
            default: FromBehind(frame, look, doing, tool, step); break;
        }
        return frame;
    }

    static void FromTheSide(PixelCanvas frame, FigureLook look, Doing doing, PixelCanvas? tool, int step)
    {
        // It steps into a blow, and leans with it.
        int lean = doing switch { Doing.Raised => -1, Doing.Down => 1, _ => 0 };
        At(frame, step >= 0 ? WalkSide[step] : doing is Doing.Raised or Doing.Over or Doing.Down ? WalkSide[0] : LegsSide, look);
        At(frame, BodySide with { X = BodySide.X + lean }, look);
        if (doing == Doing.Raised)
        {
            Hold(frame, tool, -3, -16, false, false);
            At(frame, new Part(FeetX - 3, FeetY - 14, ["sS", "Tt", "Tt", "Tt"]), look);
        }
        At(frame, HeadSide with { X = HeadSide.X + lean }, look);
        switch (doing)
        {
            case Doing.Over:
                Hold(frame, tool, 6, -9, true, false);
                At(frame, new Part(FeetX, FeetY - 9, ["TTTTs", "ttttS"]), look);
                break;
            case Doing.Down:
                Hold(frame, tool, 6, -4, true, true);
                At(frame, new Part(FeetX, FeetY - 8, ["TT...", "tTTT.", ".ttTs", "...tS"]), look);
                break;
            case Doing.Shooting:
                Bow(frame, tool, 0, 9, -8);
                At(frame, new Part(FeetX, FeetY - 9, ["TTTTTTss", "ttttttSS"]), look);
                break;
            case Doing.Reaching:
                At(frame, new Part(FeetX, FeetY - 9, ["TTTTs", "ttttS"]), look);
                break;
        }
    }

    static void FromTheFront(PixelCanvas frame, FigureLook look, Doing doing, PixelCanvas? tool, int step)
    {
        At(frame, step >= 0 ? WalkFront[step] : LegsFront, look);
        At(frame, BodyFront, look);
        At(frame, new Part(12, 12, ArmFar), look);
        if (doing == Doing.Raised)
        {
            Hold(frame, tool, -7, -15, false, false);
            At(frame, new Part(FeetX - 7, FeetY - 14, ["sS", "sT", "VT", "VT", ".T"]), look);
        }
        At(frame, HeadFront, look);
        switch (doing)
        {
            case Doing.Over:
                Hold(frame, tool, -8, -6, false, true);
                At(frame, new Part(FeetX - 8, FeetY - 10, ["..VT", ".VTt", "sTt.", "sS.."]), look);
                break;
            case Doing.Down:
                Hold(frame, tool, 0, -3, true, true);
                At(frame, new Part(FeetX - 6, FeetY - 10, ["VT....", "VTt...", ".VTTt.", "..ttsS", "....sS"]), look);
                break;
            case Doing.Shooting:
                Bow(frame, tool, 1, 0, -2);
                At(frame, new Part(FeetX - 6, FeetY - 10, ["VT..", "VTt.", ".VTt", "..sS", "..sS"]), look);
                break;
            case Doing.Reaching:
                At(frame, new Part(FeetX - 6, FeetY - 10, ["VT..", "VTt.", ".VTt", "..sS", "..sS"]), look);
                break;
        }
    }

    static void FromBehind(PixelCanvas frame, FigureLook look, Doing doing, PixelCanvas? tool, int step)
    {
        // What it does is beyond it: the tool first, and the figure over it.
        switch (doing)
        {
            case Doing.Raised: Hold(frame, tool, 8, -9, true, false); break;
            case Doing.Over: Hold(frame, tool, 5, -17, true, false); break;
            case Doing.Down: Hold(frame, tool, -2, -18, false, false); break;
            case Doing.Shooting: Bow(frame, tool, 3, 0, -24); break;
        }
        At(frame, step >= 0 ? WalkFront[step] : LegsFront, look);
        At(frame, BodyBack, look);
        At(frame, new Part(2, 12, ArmLit), look);
        Part arm = doing switch
        {
            Doing.Raised => new Part(12, 12, ["Tt..", "tTt.", ".tsS"]),
            Doing.Over => new Part(12, 5, [".sS", ".sS", ".Tt", ".Tt", ".Tt", "Tt.", "Tt.", "Tt."]),
            _ => new Part(12, 9, ["Tt", "Tt", "Tt", "Tt", "Tt"]),
        };
        At(frame, arm, look);
        At(frame, HeadBack, look);
    }

    static void At(PixelCanvas frame, Part part, FigureLook look) => Lay(frame, part, look, x: AcrossBy, y: DownBy);

    // Lays a tool with its grip in a hand that is so far from the feet. As drawn it points up and to the left: turned over
    // across, to the right; turned over down, downwards.
    static void Hold(PixelCanvas frame, PixelCanvas? tool, int handX, int handY, bool across, bool down)
    {
        if (tool == null) return;
        for (int y = 0; y < tool.Height; y++)
            for (int x = 0; x < tool.Width; x++)
            {
                if (tool.GetPacked(x, y) == 0) continue;
                int u = x - ToolArt.HandX, v = y - ToolArt.HandY;
                frame.SetPixel(BlowFeetX + handX + (across ? -u : u), BlowFeetY + handY + (down ? -v : v), tool.GetPixel(x, y));
            }
    }

    // Lays a bow in use, its belly towards the right, turned a quarter as often as is said: once for down, three times for up.
    static void Bow(PixelCanvas frame, PixelCanvas? bow, int quarters, int handX, int handY)
    {
        if (bow == null) return;
        for (int y = 0; y < bow.Height; y++)
            for (int x = 0; x < bow.Width; x++)
            {
                if (bow.GetPacked(x, y) == 0) continue;
                (int u, int v) = (x - ToolArt.GripX, y - ToolArt.GripY);
                for (int q = 0; q < quarters; q++) (u, v) = (-v, u);
                frame.SetPixel(BlowFeetX + handX + u, BlowFeetY + handY + v, bow.GetPixel(x, y));
            }
    }
}
