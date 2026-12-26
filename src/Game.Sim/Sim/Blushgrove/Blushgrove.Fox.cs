// The fox of light (Blushgrove.cs is the hub). It comes out of nothing beside the altar once a flame burns in its bowl, and goes before whoever lit it to the nearest lantern that is still dark, by the tiles one can walk; it waits where they do not follow, and
// sits by the lantern until it burns. When none is dark any more it gives its sandals, and stays until the old cherry is awake. The lantern on the island it cannot come to: it sits by the crock on the bridge, where lights are set out upon the water.
//
// Its way is worked out afresh from where it is, tile by tile, from how far each tile is from where it goes (a flood over the place's own tiles): so nothing of it has to be kept but the tile it is on its way to.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Blushgrove
{
    /// <summary>How fast it goes, in pixels a second; how long it takes to come out of nothing; how far off it lets whoever follows fall behind, in tiles; and how long after the last lantern it gives.</summary>
    public const double FoxSpeed = 46, FoxForms = 1.0, FoxWaits = 7, FoxGivesAfter = 1.1;

    // How far every tile of the place is from the one it goes to; worked out where it is used, and kept for nothing else.
    readonly int[] far = new int[BlushgrovePlan.Wide * BlushgrovePlan.High];
    readonly Queue<(int X, int Y)> flood = new();

    void FoxAppears(GroveState st)
    {
        if ((st.Gave & Sandals) != 0 || st.Fox != 0) return;
        // In the middle of the tile the plan names.
        (double x, double y) = (Math.Floor((double)BlushgrovePlan.FoxComes.X / TS) * TS + TS / 2, Math.Floor((double)BlushgrovePlan.FoxComes.Y / TS) * TS + TS / 2);
        (st.Fox, st.FoxFor, st.FoxX, st.FoxY, st.FoxToX, st.FoxToY, st.FoxWest) = (1, 0, x, y, x, y, false);
        Tell(GroveMoment.FoxComes, st.X * TS + st.FoxX, st.Y * TS + st.FoxY);
    }

    void Fox(GroveState st, double dt)
    {
        if (st.Fox == 0) return;
        st.FoxFor += dt;
        if (st.Fox == 1)
        {
            if (st.FoxFor >= FoxForms + 0.4) (st.Fox, st.FoxFor) = (3, 0);
            return;
        }
        // It goes with the evening, and once the old cherry is awake.
        if ((Awake(st) && st.WakesFor > PartyAfter) || (!st.Evening && st.Dusk < 0.3))
        {
            (st.Fox, st.FoxFor) = (0, 0);
            return;
        }
        double px = s.Player.Body.X - st.X * TS, py = s.Player.Body.Y - st.Y * TS;
        if (AllLit(st))
        {
            if (st.Fox == 2 && AtTile(st)) (st.Fox, st.FoxFor) = (3, 0);
            else if (st.Fox == 2) Go(st, dt);
            if (st.Fox == 3 && st.FoxFor >= FoxGivesAfter && (st.Gave & Sandals) == 0 && s.Giving.Now == null && Away(st.FoxX, st.FoxY, px, py) < 12 * TS)
            {
                st.Gave |= Sandals;
                st.FoxWest = px < st.FoxX;
                Tell(GroveMoment.FoxGives, st.X * TS + st.FoxX, st.Y * TS + st.FoxY);
                s.Giving.Give(Items.BlossomSandals, st.X * TS + st.FoxX, st.Y * TS + st.FoxY - 14);
            }
            return;
        }
        if (!AtTile(st))
        {
            Go(st, dt);
            return;
        }
        (int fx, int fy) = (Num.FloorToInt(st.FoxX / TS), Num.FloorToInt(st.FoxY / TS));
        // As it comes to a tile it looks anew; while it sits, on a beat. So what it does follows from where it is alone, and a world opened again goes on as it would have.
        if (st.Fox == 3 && s.TickNo % 10 != 0) return;
        Measure(st, Goal(st, fx, fy));
        int here = far[fy * BlushgrovePlan.Wide + fx];
        if (here <= 1 || Away(st.FoxX, st.FoxY, px, py) > FoxWaits * TS)
        {
            if (st.Fox == 2) (st.Fox, st.FoxFor) = (3, 0);
            if (here <= 1) return;
            st.FoxWest = px < st.FoxX;
            return;
        }
        // It rises a moment after whoever follows has come up to it.
        if (st.Fox == 3 && st.FoxFor < 0.5) return;
        (int X, int Y) next = (fx, fy);
        foreach ((int dx, int dy) in Sides)
        {
            (int nx, int ny) = (fx + dx, fy + dy);
            if (nx < 0 || ny < 0 || nx >= BlushgrovePlan.Wide || ny >= BlushgrovePlan.High) continue;
            int n = far[ny * BlushgrovePlan.Wide + nx];
            if (n >= 0 && n < far[next.Y * BlushgrovePlan.Wide + next.X]) next = (nx, ny);
        }
        if (next == (fx, fy)) return;
        if (st.Fox == 3) (st.Fox, st.FoxFor) = (2, 0);
        (st.FoxToX, st.FoxToY) = ((next.X + 0.5) * TS, (next.Y + 0.5) * TS);
        if (next.X != fx) st.FoxWest = next.X < fx;
    }

    static readonly (int X, int Y)[] Sides = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    static bool AtTile(GroveState st) => st.FoxX == st.FoxToX && st.FoxY == st.FoxToY;

    static void Go(GroveState st, double dt)
    {
        double dx = st.FoxToX - st.FoxX, dy = st.FoxToY - st.FoxY, l = Math.Sqrt(dx * dx + dy * dy), step = FoxSpeed * dt;
        if (l <= step) (st.FoxX, st.FoxY) = (st.FoxToX, st.FoxToY);
        else (st.FoxX, st.FoxY) = (st.FoxX + dx / l * step, st.FoxY + dy / l * step);
    }

    static double Away(double x, double y, double px, double py) => Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py));

    // The nearest dark lantern to it, as the crow flies; for the one on the island, the crock on the bridge.
    (int X, int Y) Goal(GroveState st, int fx, int fy)
    {
        (int X, int Y) goal = BlushgrovePlan.Crock;
        int best = int.MaxValue;
        for (int k = 0; k < BlushgrovePlan.Lanterns.Length; k++)
        {
            if (k == IsleLantern || Burns(st, k)) continue;
            (int x, int y) = BlushgrovePlan.Lanterns[k];
            int d = (x - fx) * (x - fx) + (y - fy) * (y - fy);
            if (d < best) (best, goal) = (d, (x, y));
        }
        return goal;
    }

    // How far every tile is from a goal, by the tiles one can walk; the goal itself may be a thing that stands. −1 where no way leads.
    void Measure(GroveState st, (int X, int Y) goal)
    {
        Array.Fill(far, -1);
        flood.Clear();
        far[goal.Y * BlushgrovePlan.Wide + goal.X] = 0;
        flood.Enqueue(goal);
        while (flood.Count > 0)
        {
            (int x, int y) = flood.Dequeue();
            foreach ((int dx, int dy) in Sides)
            {
                (int nx, int ny) = (x + dx, y + dy);
                // It never sits behind what it goes to, where nobody would see it.
                if ((x, y) == goal && dy < 0) continue;
                if (nx < 0 || ny < 0 || nx >= BlushgrovePlan.Wide || ny >= BlushgrovePlan.High || far[ny * BlushgrovePlan.Wide + nx] >= 0) continue;
                (int wx, int wy) = (st.X + nx, st.Y + ny);
                if (s.World.IsWall(wx, wy) || Tiles.NoFooting(s.World.GetTile(TileLayer.Ground, wx, wy)) || Tiles.Of(s.World.GetTile(TileLayer.Object, wx, wy)).Blocks) continue;
                far[ny * BlushgrovePlan.Wide + nx] = far[y * BlushgrovePlan.Wide + x] + 1;
                flood.Enqueue((nx, ny));
            }
        }
    }
}
