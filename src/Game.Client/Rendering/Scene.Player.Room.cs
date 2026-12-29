// The rock beside whoever uses something (decision 0201). A picture is flat, and stands before a wall or behind it as a whole; an arm with a pick is not. For a morning what one used was seen over every wall ("looks like you are above them ruining depth a bit"), and before that behind some ("sometimes hiding
// behind block when mining sideways"). The owner, 29 December 2026: "the wall should be relatively tall so to speak? So maybe it is behind the wall, but just the tip ... No swinging so much down as it would hit the side?" So a wall counts as higher than anybody reaches: whatever is past its edge is in it and not
// seen. And one who digs into rock close beside them makes room for it: they stand back from it, or a little nearer, as far as there is room behind them, and their stroke stops where the tip of the pick meets its side (FigurePose.Dig), so that only the tip is in the rock. The step is the picture's alone: where they
// are does not change. Scene.Player.cs is the hub, Scene.Player.Strokes.cs has the strokes.

using Engine;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How far from rock the middle of somebody is who digs into it to a side, so that the tip of the pick is in it, and how far they step for that: back, and nearer. Rock farther off than Close they dig with a whole swing.
    const double DigsFrom = 14, StepsBack = 10, StepsUp = 4, Close = DigsFrom + StepsUp;

    // The least room they leave behind them, and how fast they step, in art pixels a second.
    const double RoomBehind = 4, StepsFast = 110;

    // How far behind them a pick is that is lifted over their shoulder.
    const double LiftsWithin = 12;

    // How far they look for rock to either side, in art pixels.
    const double FeelsFor = 24;

    // How far they stand aside just now, over 0 to the east, and when that was worked out.
    double aside, asideAt = double.NegativeInfinity;

    // The rock on one side of them: how far off its edge is, and from which row of the world down it is seen there.
    readonly record struct Rock(double Far, double Top);

    // Who makes room for what they use: to a side one who digs, or swings what goes down as a pick does; toward us and away from us whoever strikes or shoots.
    static bool MakesRoom(Heading heading, ItemKind held, bool archer) => heading is Heading.East or Heading.West ? Blows.Named(held.Blow) is { Stroke: BlowStroke.Chop } : archer || Blows.Named(held.Blow) != null;

    // How far from rock they want to be on the side their hand is on, who use something toward us (it is to our left) or away from us (to our right).
    static double HandWants(Heading heading, ItemKind held) => (Blows.Named(held.Blow)?.Stroke, heading) switch
    {
        (BlowStroke.Chop or BlowStroke.Slam, Heading.South) => 8,
        (BlowStroke.Chop or BlowStroke.Slam, _) => 9,
        (not null, _) => 11,
        // A bow is held out before them toward us, and beside them away from us.
        (null, Heading.South) => 8,
        _ => 15,
    };

    // The nearest block on one side of a place (over 0 the east), in the row of tiles the place is in, with those that stand behind it.
    static Rock RockBeside(World world, double x, double y, int side)
    {
        int row = Num.FloorToInt(y / World.TS), tile = Num.FloorToInt(x / World.TS);
        for (int k = 1; ; k++)
        {
            double far = side > 0 ? (tile + k) * World.TS - x : x - (tile - k + 1) * World.TS;
            if (far >= FeelsFor) return new Rock(FeelsFor, double.PositiveInfinity);
            if (world.GetTile(TileLayer.Wall, tile + side * k, row) == Tiles.None) continue;
            int top = row;
            while (top > row - 3 && world.GetTile(TileLayer.Wall, tile + side * k, top - 1) != Tiles.None) top--;
            return new Rock(far, top * World.TS - Look.TopRise);
        }
    }

    // What room somebody has who digs one way: a pick that is lifted behind the head wants some behind them, where they have stepped to.
    static RoomToDig RoomOf(Heading heading, double west, double east)
    {
        if (heading is not (Heading.East or Heading.West)) return RoomToDig.Plenty;
        (double before, double behind) = heading == Heading.East ? (east, west) : (west, east);
        return before > Close ? RoomToDig.Plenty : behind + RoomFor(heading, Items.Of(Items.None), west, east) * (heading == Heading.East ? 1 : -1) < LiftsWithin ? RoomToDig.Tight : RoomToDig.Close;
    }

    // How far aside somebody stands who uses something one way with so much room to either side: to a side it is one who digs.
    static double RoomFor(Heading heading, ItemKind held, double west, double east)
    {
        double toEast = heading switch
        {
            Heading.East => east <= Close ? Math.Clamp(east - DigsFrom, -StepsBack, StepsUp) : 0,
            Heading.West => west <= Close ? -Math.Clamp(west - DigsFrom, -StepsBack, StepsUp) : 0,
            Heading.South => Math.Max(0, HandWants(heading, held) - west),
            _ => Math.Min(0, east - HandWants(heading, held)),
        };
        return toEast > 0 ? Math.Min(toEast, Math.Max(0, east - RoomBehind)) : Math.Max(toEast, -Math.Max(0, west - RoomBehind));
    }

    // They step to where they are to stand, a little each frame; seen for the first time in a while they stand there.
    void StepAside(double to, double now)
    {
        double past = now - asideAt;
        aside = past is < 0 or > 0.4 ? to : aside + Math.Clamp(to - aside, -StepsFast * past, StepsFast * past);
        asideAt = now;
    }

    // What of a part of them is in the rock on either side: it is laid where they are, and then steps aside with them, and leans so far into what they strike.
    RockCut InRock(Heading heading, in Mover part, Rock west, Rock east, int leans)
    {
        double left = part.X - part.OriginX + aside + (heading == Heading.East ? leans : heading == Heading.West ? -leans : 0), up = part.Y - part.H - part.OriginY;
        int from = (int)Math.Round(PlayerX - west.Far - left), to = (int)Math.Round(PlayerX + east.Far - left);
        return new RockCut(from > 0 || to < part.Picture.Width, from, Row(west.Top), to, Row(east.Top));

        int Row(double top) => double.IsPositiveInfinity(top) ? int.MaxValue : (int)Math.Ceiling(top - up);
    }
}
