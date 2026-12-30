// Where an old shell goes, and how it finds the way (OldShells.cs is the hub; decision 0229): to the nearest place the player has not found, of those there is one or two of near home and somebody has a word for (HermitLines). It thinks as far as the world is there, a leg at a time, by the shortest way that touches nothing it goes round; rock is no hindrance to it.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class OldShells
{
    /// <summary>How far a place it goes to lies from it, at the least and at the most, in tiles, and from where on it counts as a journey: a nearer one it goes to only if it knows no other; and how far it thinks ahead.</summary>
    public const double Least = 22, Most = 190, Journey = 48;
    const int Ahead = 34, Wide = 2 * Ahead + 1;

    // The nearest place it could go to that has not been found.
    (int X, int Y)? Knows(OldShell o)
    {
        (int X, int Y)? best = null, close = null;
        double least = Most * Most, closest = Journey * Journey;
        foreach (Laid laid in s.Generation.Plan!.Landmarks.Everywhere())
        {
            string name = s.Generation.Plan.Structures.All[laid.Kind].Kind.Name;
            if (name == "old-shell" || HermitLines.Of(name) == null || s.Chart.Places.Contains(new ChartPlace(name, laid.X, laid.Y, laid.Width, laid.Height))) continue;
            double dx = laid.Middle.X - o.AtX / TS, dy = laid.Middle.Y - o.AtY / TS, far = dx * dx + dy * dy;
            if (far >= Journey * Journey && far < least) (least, best) = (far, (laid.X, laid.Y));
            if (far >= Least * Least && far < closest) (closest, close) = (far, (laid.X, laid.Y));
        }
        return best ?? close;
    }

    Laid? PlaceAt((int X, int Y) goal)
    {
        foreach (Laid laid in s.Generation.Plan!.Landmarks.Everywhere()) if (laid.X == goal.X && laid.Y == goal.Y) return laid;
        return null;
    }

    // Before the door of a place it goes to, or beside it where it has none.
    static (int X, int Y) DoorOf(Laid place, double fromX, double fromY)
    {
        (int X, int Y) best = place.Go;
        double least = double.MaxValue;
        foreach (Door door in place.Doors)
        {
            (int x, int y) = (door.X + 4 * door.Dx, door.Y + 4 * door.Dy);
            double far = (x - fromX) * (x - fromX) + (y - fromY) * (y - fromY);
            if (far < least) (least, best) = (far, (x, y));
        }
        return best;
    }

    bool Reached(OldShell o, (int X, int Y) goal)
    {
        if (PlaceAt(goal) is not { } place) return true;
        (int cx, int cy) = o.Corner;
        (int dx, int dy) = DoorOf(place, cx, cy);
        return Math.Max(Math.Abs(cx - dx), Math.Abs(cy - dy)) <= 3 || place.Near(cx, cy, 5) && Math.Abs(cx - dx) + Math.Abs(cy - dy) <= 12;
    }

    /// <summary>
    /// True for a tile it does not go over nor break: where there is no world yet; water and holes; rock a stone pick rings off; what is built; what somebody keeps things in, works at, sleeps in or goes through; and any place but the one it is going to, with a tile round it.
    /// </summary>
    bool Bars(int x, int y, (int X, int Y)? goal)
    {
        World world = s.World;
        if (world.ChunkAt(x, y) == null) return true;
        ushort wall = world.GetTile(TileLayer.Wall, x, y), thing = world.GetTile(TileLayer.Object, x, y), floor = world.GetTile(TileLayer.Floor, x, y);
        if (wall == Tiles.None && Tiles.NoFooting(world.GetTile(TileLayer.Ground, x, y))) return true;
        if (wall != Tiles.None && Tiles.Of(wall) is var rock && (rock.Built || rock.Threshold >= StonePick)) return true;
        if (floor != Tiles.None && floor != Tiles.MossCarpet) return true;
        if (thing != Tiles.None && Tiles.Of(thing) is var kind && kind.Blocks && thing != Tiles.OldShellSide && (kind.Stores || Tiles.IsDoor(thing) || kind.Health == 0 || Crafting.IsStation(thing) || Tiles.IsBed(thing) || kind.Threshold >= StonePick)) return true;
        foreach (Laid laid in near)
            if (laid.Near(x, y, 1) && s.Generation.Plan!.Structures.All[laid.Kind].Kind.Name != "old-shell") return true;
        return false;
    }

    static readonly double StonePick = Items.Of(Items.StonePick).Harm;

    // The places round where it is, for Bars: found once for each leg.
    readonly List<Laid> near = [];

    // Thinks out the next leg. It says whether there is one.
    bool Thinks(OldShell o)
    {
        o.Route.Clear();
        o.Along = 0;
        (int cx, int cy) = o.Corner;
        if (o.Goal is not { } goal || PlaceAt(goal) is not { } place) return false;
        near.Clear();
        near.AddRange(s.Generation.Plan!.PlacedIn(cx - Ahead - 2, cy - Ahead - 2, cx + Ahead + 2, cy + Ahead + 2));
        (int gx, int gy) = DoorOf(place, cx, cy);
        // Which tiles it keeps off, and from those which corners it could stand at: it is four tiles broad and three deep.
        var bars = new bool[(Wide + 6) * (Wide + 6)];
        for (int j = 0; j < Wide + 6; j++)
            for (int i = 0; i < Wide + 6; i++) bars[j * (Wide + 6) + i] = Bars(cx - Ahead - 3 + i, cy - Ahead - 3 + j, goal);
        var cost = new double[Wide * Wide];
        var from = new int[Wide * Wide];
        Array.Fill(cost, double.PositiveInfinity);
        var open = new PriorityQueue<int, (double, int)>();
        int start = Ahead * Wide + Ahead, end = -1, seen = 0;
        cost[start] = 0;
        from[start] = -1;
        open.Enqueue(start, (Far(cx, cy), seen++));
        while (open.TryDequeue(out int at, out (double Full, int) key))
        {
            int i = at % Wide, j = at / Wide, x = cx - Ahead + i, y = cy - Ahead + j;
            if (key.Full > cost[at] + Far(x, y) + 1e-6) continue;
            // As near as it wants to be; or at the edge of what it can think of, the way that looks shortest.
            if (Math.Max(Math.Abs(x - gx), Math.Abs(y - gy)) <= 1 || at != start && (i is 0 or Wide - 1 || j is 0 or Wide - 1))
            {
                end = at;
                break;
            }
            for (int k = 0; k < 8; k++)
            {
                (int u, int v) = Round[k];
                int a = i + u, b = j + v;
                if ((uint)a >= Wide || (uint)b >= Wide || !Stands(a, b)) continue;
                double by = cost[at] + (u != 0 && v != 0 ? 1.4143 : 1.0) + (Rock(a, b) ? 0.12 : 0);
                if (by >= cost[b * Wide + a]) continue;
                cost[b * Wide + a] = by;
                from[b * Wide + a] = at;
                open.Enqueue(b * Wide + a, (by + Far(x + u, y + v), seen++));
            }
        }
        if (end < 0)
        {
            // Nowhere on: as near as it can come, if that is anywhere.
            double least = double.PositiveInfinity;
            for (int at = 0; at < cost.Length; at++)
                if (at != start && cost[at] < double.PositiveInfinity && Far(cx - Ahead + at % Wide, cy - Ahead + at / Wide) is var left && left < least) (least, end) = (left, at);
            if (end < 0 || least > Far(cx, cy) - 1.5) return false;
        }
        for (int at = end; at >= 0; at = from[at]) o.Route.Add((cx - Ahead + at % Wide, cy - Ahead + at / Wide));
        o.Route.Reverse();
        o.Route.RemoveAt(0);
        return o.Route.Count > 0;

        double Far(int x, int y) => Math.Sqrt((double)(x - gx) * (x - gx) + (double)(y - gy) * (y - gy));

        // (Where it is standing it can stand, whatever is there.)
        bool Stands(int a, int b)
        {
            for (int j = b + 1; j <= b + 3; j++)
                for (int i = a + 1; i <= a + 4; i++) if (bars[j * (Wide + 6) + i]) return false;
            return true;
        }

        bool Rock(int a, int b) => s.World.IsWall(cx - Ahead + a, cy - Ahead + b) || s.World.IsWall(cx - Ahead + a - 1, cy - Ahead + b - 1);
    }

    static readonly (int X, int Y)[] Round = [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, 1), (1, -1), (-1, -1)];
}
