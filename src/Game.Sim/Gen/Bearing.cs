// A bearing round the centre in whole numbers, from 0 to 65535 a full turn (decision 0047), worked out without
// an arctangent: Math.Atan2 comes from each system's own C library and may give other bits elsewhere. The
// quadrant comes from the signs; within its octant, a bearing is min·8192/max, in long arithmetic. So:
//   - it never goes back as the true angle goes round (an angle from +x towards +y, as atan2(y, x) has it);
//   - the axes are 0, 16384, 32768 and 49152 and the diagonals halfway between, exactly;
//   - a quarter turn adds exactly 16384, so four sectors are exact quarters whatever the turn;
//   - it is within about 4.1° of the true angle, and runs 8192·(1 + t²) units a radian, t = min/max within the
//     octant: twice as many at a diagonal as at an axis (UnitsPerTile turns a distance into it).
// Point goes the other way: a tile at a bearing and a radius, its length found with a square root.

namespace Game.Gen;

public static class Bearing
{
    /// <summary>A full turn.</summary>
    public const int Turn = 65536, Quarter = Turn / 4, Eighth = Turn / 8;

    /// <summary>The bearing of a point seen from the centre, 0 to 65535; the centre itself is 0.</summary>
    public static int Of(long x, long y)
    {
        if (x == 0 && y == 0) return 0;
        (int quadrant, long u, long v) = Turned(x, y);
        long within = v <= u ? v * Eighth / u : Quarter - u * Eighth / v;
        // Far out along an axis, just short of the next quadrant, the sum can come to a whole turn: that is 0.
        return (quadrant * Quarter + (int)within) & (Turn - 1);
    }

    /// <summary>
    /// How many bearing units one tile across the bearing is, at a point: 8192·(1 + t²) a radian, over the radius.
    /// For turning a distance in tiles (a wobble, a blend) into bearing units, and back.
    /// </summary>
    public static double UnitsPerTile(double x, double y)
    {
        double ax = Math.Abs(x), ay = Math.Abs(y), most = Math.Max(ax, ay), least = Math.Min(ax, ay);
        if (most == 0) return double.MaxValue;
        double t = least / most;
        return Eighth * (1 + t * t) / Math.Sqrt(x * x + y * y);
    }

    /// <summary>The tile at a bearing and a radius from the centre, its place rounded to the nearest tile.</summary>
    public static (int X, int Y) Point(int bearing, double radius)
    {
        int b = bearing & (Turn - 1), quadrant = b / Quarter, within = b % Quarter;
        // Within the quadrant, (u, v) with u along its first axis: v/u from 0 to 1, then u/v from 1 to 0.
        double u = within <= Eighth ? Eighth : Quarter - within, v = within <= Eighth ? within : Eighth;
        double length = Math.Sqrt(u * u + v * v);
        double pu = u * radius / length, pv = v * radius / length;
        (double x, double y) = quadrant switch
        {
            0 => (pu, pv),
            1 => (-pv, pu),
            2 => (-pu, -pv),
            _ => (pv, -pu),
        };
        return ((int)Math.Floor(x + 0.5), (int)Math.Floor(y + 0.5));
    }

    // The quadrant of a point, and the point turned back into the first: u > 0 along the quadrant's first axis, v >= 0.
    static (int Quadrant, long U, long V) Turned(long x, long y)
    {
        if (x > 0 && y >= 0) return (0, x, y);
        if (x <= 0 && y > 0) return (1, y, -x);
        if (x < 0 && y <= 0) return (2, -x, -y);
        return (3, -y, x);
    }
}
