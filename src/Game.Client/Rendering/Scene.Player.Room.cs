// The rock beside whoever uses something (decision 0201). A picture is flat, and stands before a wall or behind it as a whole; an arm with a pick is not. For a morning what one used was seen over every wall ("looks like you are above them ruining depth a bit"), before that never ("the pick sometimes hiding
// behind block when mining sideways"). The owner, 29 December 2026: "the wall should be relatively tall so to speak? So maybe it is behind the wall, but just the tip ... No swinging so much down as it would hit the side?" So a wall counts as higher than anybody's arm: what of a thing in the hand is past
// the edge of the block beside them is in the rock and is not seen. And one who digs beside rock has a stroke for how near it is (RoomToDig), that stops where the tip of the pick meets its side, so that only the tip is hidden. Their feet stay where they are: for two days they stood back from the rock for it, and
// the owner took that for being pushed (31 December, decision 0248). Scene.Player.cs is the hub, Scene.Player.Strokes.cs has the strokes.

using Engine;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How far off the rock before them may be, from the middle of somebody who digs into it to a side, for the tip of the pick to meet it: close before the chest, the elbow bent; at the end of an arm; and farther off they dig with a whole swing. In art pixels.
    const double Against = 10.5, Close = 18;

    // How far behind them a pick is that is lifted over their shoulder; and how near rock may be on the side of the hand that digs up or down the screen before it is held nearer to the middle.
    const double LiftsWithin = 12, HandWants = 8.5;

    // How far they look for rock to either side, in art pixels.
    const double FeelsFor = 24;

    // Rock beside them they are never seen nearer to than this, from their middle to its edge: their head is broader than their feet, and would be in it. How far that puts them aside goes by where they stand alone, whatever they do; where rock breaks beside them they are there in a moment. In art pixels, and a second.
    const double SeenOff = 7.5, StepsFast = 45;
    double aside, asideAt = double.NegativeInfinity;

    // The rock on one side of them: how far off its edge is, and from which row of the world down it is seen there.
    readonly record struct Rock(double Far, double Top);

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

    // What room somebody has who digs one way: to a side, how near the rock before them is, and whether there is some behind them, where a pick is that is lifted behind the head. Toward us the hand that digs is to our left, and away from us to our right.
    static RoomToDig RoomOf(Heading heading, double west, double east)
    {
        if (heading is Heading.South or Heading.North) return (heading == Heading.South ? west : east) < HandWants ? RoomToDig.Against : RoomToDig.Plenty;
        (double before, double behind) = heading == Heading.East ? (east, west) : (west, east);
        return before > Close ? RoomToDig.Plenty : (before < Against, behind < LiftsWithin) switch { (true, true) => RoomToDig.Wedged, (true, false) => RoomToDig.Against, (false, true) => RoomToDig.Tight, _ => RoomToDig.Close };
    }

    // How far aside they are seen of where they stand, for the rock on either side.
    void KeepsOff(double west, double east, double now)
    {
        double to = Math.Clamp(SeenOff - west, 0, SeenOff) - Math.Clamp(SeenOff - east, 0, SeenOff), past = now - asideAt;
        aside = past is < 0 or > 0.4 ? to : aside + Math.Clamp(to - aside, -StepsFast * past, StepsFast * past);
        asideAt = now;
    }

    // What of a part of them is in the rock on either side: it is laid where they are, and leans so far into what they strike.
    RockCut InRock(Heading heading, in Mover part, Rock west, Rock east, int leans)
    {
        double left = part.X - part.OriginX + aside + (heading == Heading.East ? leans : heading == Heading.West ? -leans : 0), up = part.Y - part.H - part.OriginY;
        int from = (int)Math.Round(PlayerX - west.Far - left), to = (int)Math.Round(PlayerX + east.Far - left);
        return new RockCut(from > 0 || to < part.Picture.Width, from, Row(west.Top), to, Row(east.Top));

        int Row(double top) => double.IsPositiveInfinity(top) ? int.MaxValue : (int)Math.Ceiling(top - up);
    }
}
