// A figure using something (decision 0113): its body, and its arm where a swing has got to. Only while something is used is
// anything seen in a hand, and what is seen is a picture of its own (ToolArt.Turned), laid over the figure or behind it by the
// scene (Scene.Player.cs) with its hand where Hand says.
//
// A swing goes round the shoulder in so many places (Arms): from the side, from behind the head, over it, and down in front;
// from the front, from the left of the screen round before the feet; from behind, from the right up over the head. The arm
// is drawn to the hand from the shoulder, two pixels thick. FigureArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class FigureArt
{
    /// <summary>The places of a swing, 0 its beginning.</summary>
    public const int Arms = 9;

    /// <summary>An arm held out the way it faces, as a hand is that puts something down or draws a bow.</summary>
    public const int HeldOut = Arms;

    /// <summary>A figure using something has a frame of its own, wide enough for the arm: its feet are at (UseFeetX, UseFeetY).</summary>
    public const int UseWidth = 32, UseHeight = 32, UseFeetX = 16, UseFeetY = 28;

    /// <summary>Which way a tool points at a place of a swing (ToolArt.Ways), from the side facing east, the front, or behind.</summary>
    public static int Way(Facing facing, int arm) => (facing switch
    {
        // From up behind the head to down in front: half a turn.
        Facing.Side => 10 + arm,
        // From up at the left, round the left and before the feet, to down at the right.
        Facing.Front => 10 - arm,
        // From down at the right, up the right and over the head, to up at the left.
        _ => 2 - arm,
    } + 2 * ToolArt.Ways) % ToolArt.Ways;

    /// <summary>Where the hand is at a place of a swing, from the feet.</summary>
    public static (int X, int Y) Hand(Facing facing, int arm)
    {
        (double shoulderX, double shoulderY, double wide, double high) = facing switch
        {
            Facing.Side => (0.0, -10.0, 6.0, 5.5),
            Facing.Front => (-1.0, -8.5, 6.5, 5.0),
            _ => (1.0, -10.0, 6.5, 7.5),
        };
        double angle = (arm == HeldOut ? facing switch { Facing.Side => 0, Facing.Front => 5, _ => 13 } : Way(facing, arm)) * 2 * Math.PI / ToolArt.Ways;
        return ((int)Math.Round(shoulderX + Math.Cos(angle) * wide), (int)Math.Round(shoulderY + Math.Sin(angle) * high));
    }

    /// <summary>True if the tool, and the hand with it, are beyond the figure at a place of a swing.</summary>
    public static bool Beyond(Facing facing, int arm) => facing switch { Facing.Side => arm <= 2, Facing.Front => arm <= 1, _ => true };

    /// <summary>A figure with its arm at a place of a swing, or held out (HeldOut).</summary>
    public static PixelCanvas Using(FigureLook look, Facing facing, int arm, int step)
    {
        var frame = new PixelCanvas(UseWidth, UseHeight);
        const int across = UseFeetX - FeetX, down = UseFeetY - FeetY;
        void At(Part part) => Lay(frame, part, look, x: across, y: down);
        bool side = facing == Facing.Side, blow = arm != HeldOut;
        // It steps into a blow standing, and leans with it.
        int lean = side && blow ? arm <= 2 ? -1 : arm >= 6 ? 1 : 0 : 0;
        At(side ? step >= 0 ? WalkSide[step] : blow ? WalkSide[0] : LegsSide : step >= 0 ? WalkFront[step] : LegsFront);
        Part body = side ? BodySide : facing == Facing.Front ? BodyFront : BodyBack, head = side ? HeadSide : facing == Facing.Front ? HeadFront : HeadBack;
        At(body with { X = body.X + lean });
        if (facing == Facing.Front) At(new Part(12, 12, ArmFar));
        if (facing == Facing.Back) At(new Part(2, 12, ArmLit));
        bool beyond = Beyond(facing, arm);
        if (beyond) Arm(frame, look, facing, arm);
        At(head with { X = head.X + lean });
        if (!beyond) Arm(frame, look, facing, arm);
        return frame;
    }

    // The arm that strikes, from its shoulder to its hand: a sleeve, then the wrist.
    static void Arm(PixelCanvas frame, FigureLook look, Facing facing, int arm)
    {
        (int handX, int handY) = Hand(facing, arm);
        (int fromX, int fromY) = facing switch { Facing.Side => (0, -9), Facing.Front => (-5, -9), _ => (4, -9) };
        int steps = Math.Max(Math.Abs(handX - fromX), Math.Abs(handY - fromY));
        for (int i = 0; i <= steps; i++)
        {
            double t = steps == 0 ? 1 : (double)i / steps;
            int x = UseFeetX + (int)Math.Round(fromX + (handX - fromX) * t), y = UseFeetY + (int)Math.Round(fromY + (handY - fromY) * t);
            bool sleeve = t < 0.7;
            (char light, char shade) = sleeve ? ('T', 't') : ('s', 'S');
            frame.SetPixel(x - 1, y - 1, look.Palette[light]);
            frame.SetPixel(x, y - 1, look.Palette[light]);
            frame.SetPixel(x - 1, y, look.Palette[shade == 't' ? 'T' : 's']);
            frame.SetPixel(x, y, look.Palette[shade]);
        }
    }
}
