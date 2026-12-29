// Where a line may lie, and where the fish are (Angling.cs is the hub). A line lies on water with water all round it, within the rod's reach and in sight; pointed at the bank, or too far out, it goes to the nearest place that is all of that. Where bubbles rise there are fish just now: some places in every water,
// others each half a minute, worked out from the seed, the place and the time, so that the client shows the same.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Angling
{
    /// <summary>For how long bubbles rise at a place, in seconds; how wide the squares are of which each may have one, in tiles; and how near it one must throw, in pixels.</summary>
    public const double BubblesLast = 26, BubblesReach = 15;
    public const int BubblesEvery = 5;

    // How far from the shore a float lies at the least, in pixels.
    const double Clear = 6;

    /// <summary>The water at a place; none where there is none, or where something lies on it.</summary>
    public FishWater WaterAt(double x, double y)
    {
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        return s.World.IsWall(tx, ty) || s.World.GetTile(TileLayer.Object, tx, ty) is not (Tiles.None or Tiles.SunkenChest) ? FishWater.None : Fishes.WaterOf(s.World.GetTile(TileLayer.Ground, tx, ty));
    }

    /// <summary>True where a float can lie: water, and water round it.</summary>
    public bool Wet(double x, double y) => WaterAt(x, y) is not FishWater.None and var water && WaterAt(x - Clear, y) == water && WaterAt(x + Clear, y) == water && WaterAt(x, y - Clear) == water && WaterAt(x, y + Clear) == water;

    /// <summary>How far a rod throws in the player's hands, in tiles: further with lead on the line.</summary>
    public double Throws(ItemKind rod) => rod.Rod > 0 ? rod.Rod + (Has(Tackle.LeadSinker) ? 2.5 : 0) : 0;

    /// <summary>True for a place with water that many tiles every way.</summary>
    public bool FarOut(double x, double y, int tiles)
    {
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (WaterAt(x + i * tiles * TS, y + j * tiles * TS) == FishWater.None) return false;
        return true;
    }

    /// <summary>Where a line thrown at a place would come down; nothing if there is no water near it that the rod reaches.</summary>
    public (double X, double Y)? Reaches(ItemKind rod, double aimX, double aimY)
    {
        double px = s.Player.Body.X, py = s.Player.Body.Y, dx = aimX - px, dy = aimY - py, far = Math.Sqrt(dx * dx + dy * dy), most = Throws(rod) * TS;
        if (far > most) (aimX, aimY) = (px + dx / far * most, py + dy / far * most);
        if (Can(aimX, aimY)) return (aimX, aimY);
        // Round what is pointed at, the nearest first.
        foreach (int ring in (ReadOnlySpan<int>)[6, 13, 20])
            foreach ((int rx, int ry) in Near8)
                if (Can(aimX + rx * ring, aimY + ry * ring)) return (aimX + rx * ring, aimY + ry * ring);
        return null;

        bool Can(double x, double y)
        {
            double ax = x - px, ay = y - py, d = Math.Sqrt(ax * ax + ay * ay);
            if (d > most + 1 || d < 14 || !Wet(x, y)) return false;
            for (double t = 6; t < d; t += 6)
                if (s.World.IsWall(Num.FloorToInt((px + ax / d * t) / TS), Num.FloorToInt((py + ay / d * t) / TS))) return false;
            return true;
        }
    }

    static readonly (int, int)[] Near8 = [(0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, 1), (1, -1), (-1, -1)];

    // The last of the water on the way from a place to whoever stands there with the rod.
    (double X, double Y) Bank(double x, double y)
    {
        double dx = s.Player.Body.X - x, dy = s.Player.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
        (double bx, double by) = (x, y);
        for (double t = 0; t < far - 9; t += 2)
        {
            (double nx, double ny) = (x + dx / far * t, y + dy / far * t);
            if (WaterAt(nx, ny) == FishWater.None) break;
            (bx, by) = (nx, ny);
        }
        return (bx, by);
    }

    // The way out from the bank along the line.
    static (double X, double Y) Out(AnglingState st)
    {
        double dx = st.ToX - st.BankX, dy = st.ToY - st.BankY, far = Math.Sqrt(dx * dx + dy * dy);
        return far < 1 ? (0, -1) : (dx / far, dy / far);
    }

    // Where what is on the line is now: so far out, and so far aside, as long as that is water.
    void Lies(AnglingState st)
    {
        (double ux, double uy) = Out(st);
        double dx = st.ToX - st.BankX, dy = st.ToY - st.BankY, long_ = Math.Max(26, Math.Sqrt(dx * dx + dy * dy));
        double x = st.BankX + ux * long_ * st.Far, y = st.BankY + uy * long_ * st.Far;
        if (WaterAt(x - uy * st.Aside, y + ux * st.Aside) != FishWater.None) (st.X, st.Y) = (x - uy * st.Aside, y + ux * st.Aside);
        else
        {
            // At the shore it turns.
            if (st.Fighting) st.Side = -st.Side;
            st.Aside *= 0.9;
            if (WaterAt(x - uy * st.Aside, y + ux * st.Aside) != FishWater.None) (st.X, st.Y) = (x - uy * st.Aside, y + ux * st.Aside);
            else if (WaterAt(x, y) != FishWater.None) (st.X, st.Y) = (x, y);
        }
    }

    /// <summary>The place in one of the squares where bubbles rise at a time of the clock, and how strongly, from 0 to 1; nothing where none do.</summary>
    public (double X, double Y, double Much)? BubblesIn(int squareX, int squareY, double clock)
    {
        // Not all begin at once.
        double shift = Hash.Hash2(squareX, squareY, 0xF1500 + s.World.Seed) * BubblesLast, at = (clock + shift) / BubblesLast;
        int turn = (int)Math.Floor(at);
        double in_ = (at - turn) * BubblesLast;
        for (int k = 0; k < 4; k++)
        {
            double x = (squareX + Hash.Hash2(squareX * 7 + k, squareY, 0xF1501 + turn)) * BubblesEvery * TS, y = (squareY + Hash.Hash2(squareX, squareY * 7 + k, 0xF1502 + turn)) * BubblesEvery * TS;
            if (WaterAt(x, y) == FishWater.Star || !Wet(x, y)) continue;
            return (x, y, Math.Clamp(Math.Min(in_ / 1.5, (BubblesLast - in_) / 1.5), 0, 1));
        }
        return null;
    }

    /// <summary>True for a place where bubbles rise now.</summary>
    public bool Bubbles(double x, double y)
    {
        int cx = Num.FloorToInt(x / (BubblesEvery * TS)), cy = Num.FloorToInt(y / (BubblesEvery * TS));
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (BubblesIn(cx + i, cy + j, s.Clock) is var (bx, by, much) && much > 0.2 && (bx - x) * (bx - x) + (by - y) * (by - y) <= BubblesReach * BubblesReach) return true;
        return false;
    }
}
