// Where each flower grows (Herbal.cs is the hub; decision 0158). The errand says at what place; which tile of it is chosen here, once all of the place is made, from what is really there: what has been built or dug there since is no hindrance. The same world, played the
// same, has it at the same tile.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Herbal
{
    /// <summary>The stretch of rock that the rockheart is in: how far from the tavern at the least, and how broad, in tiles.</summary>
    public const int RockFrom = 58, RockWide = 22;

    // Gives a flower its place, if the world is made there; else it is tried again a moment later.
    void Settles(FlowerState f, (int X, int Y, int Wide, int High) at)
    {
        if (at.Wide == 0 || !Rings.Within(s.Player.Body, at.X, at.Y, at.Wide, at.High, Rings.Ready)) return;
        for (int y = at.Y; y < at.Y + at.High + Chunk.Size; y += Chunk.Size)
            for (int x = at.X; x < at.X + at.Wide + Chunk.Size; x += Chunk.Size)
                if (s.World.ChunkAt(Math.Min(x, at.X + at.Wide - 1), Math.Min(y, at.Y + at.High - 1)) == null) return;
        if (Best(f.Kind.Is, at) is not var (tx, ty)) return;
        (f.X, f.Y, f.Stands, f.For, f.Act) = ((tx + 0.5) * TS, (ty + 1) * TS - 2, true, 0, FlowerAct.Rests);
        switch (f.Kind.Is)
        {
            case Flower.Shybell:
                (f.Open, f.For) = (1, 60);
                break;
            case Flower.Nightlamp:
                Torches(tx, ty);
                break;
            case Flower.Skypad:
                f.Y = (ty + 0.5) * TS;
                (f.HomeX, f.HomeY) = (f.X, f.Y);
                break;
            case Flower.QueensPetal:
                (f.HomeX, f.HomeY) = (f.X, (ty + 0.5) * TS);
                break;
            case Flower.CrabThrift:
                int left = tx, right = tx;
                while (tx - left < 9 && Sand(left - 1, ty)) left--;
                while (right - tx < 9 && Sand(right + 1, ty)) right++;
                (f.HomeX, f.HomeY) = ((left + 0.7) * TS, (right + 0.3) * TS);
                break;
            case Flower.EchoLily:
                f.Y = (ty + 0.5) * TS + 6;
                break;
        }
    }

    // The tile that is worth most to a flower, of a place; among equals one by the world's seed. Nothing if none is worth anything.
    (int X, int Y)? Best(Flower flower, (int X, int Y, int Wide, int High) at)
    {
        (int X, int Y)? best = null;
        int most = 0;
        uint lot = 0;
        int[]? steps = flower == Flower.Emberwort ? Steps(at) : null;
        for (int y = at.Y; y < at.Y + at.High; y++)
            for (int x = at.X; x < at.X + at.Wide; x++)
            {
                int worth = flower switch
                {
                    Flower.Shybell => Grass(x, y) ? Round(x, y, 3, Grass) - (Round(x, y, 1, Grass) < 9 ? 20 : 0) : 0,
                    Flower.Nightlamp => Bare(x, y) && !Water(x, y) && Round(x, y, 1, Water) > 0 ? 1 + Round(x, y, 2, Dry) : 0,
                    Flower.Emberwort => steps![(y - at.Y) * at.Wide + x - at.X],
                    Flower.Skypad => Water(x, y) ? Round(x, y, 2, Water) + Round(x, y, 1, Water) - 9 : 0,
                    Flower.QueensPetal => Round(x, y, 2, Grass) >= 21 ? 1000 - Math.Abs(2 * (x - at.X) - at.Wide) - Math.Abs(2 * (y - at.Y) - at.High) : 0,
                    Flower.CrabThrift => Sand(x, y) && Sand(x, y - 1) && Sand(x, y + 1) ? Run(x, y) + (Round(x, y, 3, Water) > 0 ? 6 : 0) : 0,
                    Flower.EchoLily => Round(x, y, 3, Dry),
                    Flower.Rockheart => Round(x, y, 2, Rock) == 25 ? 1 : 0,
                    _ => 0,
                };
                if (worth <= 0 || worth < most) continue;
                uint own = Hash.Bits(x, y, s.World.Seed ^ (0x6EB + (int)flower));
                if (worth == most && own <= lot) continue;
                (most, lot, best) = (worth, own, (x, y));
            }
        return best;
    }

    // Three torches round the nightlamp, that somebody has stuck in the ground to see it better.
    void Torches(int tx, int ty)
    {
        int set = 0;
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-2, 0), (2, 0), (0, -2), (0, 2), (-1, 1), (1, 1), (-1, -1), (1, -1), (-1, 0), (1, 0)])
            if (set < 3 && Dry(tx + dx, ty + dy) && Apart(tx + dx, ty + dy))
            {
                s.World.SetTile(TileLayer.Object, tx + dx, ty + dy, Tiles.Torch);
                set++;
            }

        bool Apart(int x, int y)
        {
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                    if (s.World.GetTile(TileLayer.Object, x + i, y + j) == Tiles.Torch) return false;
            return true;
        }
    }

    // ---- What a tile is ----

    int Round(int x, int y, int reach, Func<int, int, bool> asks)
    {
        int many = 0;
        for (int j = -reach; j <= reach; j++)
            for (int i = -reach; i <= reach; i++) many += asks(x + i, y + j) ? 1 : 0;
        return many;
    }

    bool Bare(int x, int y) => !s.World.IsWall(x, y) && s.World.GetTile(TileLayer.Object, x, y) == Tiles.None;
    bool Dry(int x, int y) => Bare(x, y) && !Body.Blocked(s.World, x, y);
    bool Water(int x, int y) => Bare(x, y) && Fishes.WaterOf(s.World.GetTile(TileLayer.Ground, x, y)) != FishWater.None;
    bool Sand(int x, int y) => Dry(x, y) && s.World.GetTile(TileLayer.Ground, x, y) == sand;
    bool Grass(int x, int y) => Dry(x, y) && s.World.GetTile(TileLayer.Ground, x, y) is var ground && (ground == skyGrass || ground == skyDark) && s.World.GetTile(TileLayer.Floor, x, y) == Tiles.None;

    // Rock that a stone pick goes through, and nothing else.
    bool Rock(int x, int y) => Tiles.Of(s.World.GetTile(TileLayer.Wall, x, y)) is { Id: not Tiles.None } wall && wall.Threshold < Items.Of(Items.StonePick).Harm && wall.Drops.Length > 0;

    static readonly ushort sand = Tiles.Named("beach-sand")!.Id, skyGrass = Tiles.Named("sky-grass")!.Id, skyDark = Tiles.Named("sky-dark-grass")!.Id;

    // How long a run of sand there is to both sides, no more than nine tiles of each.
    int Run(int x, int y)
    {
        int left = 0, right = 0;
        while (left < 9 && Sand(x - left - 1, y)) left++;
        while (right < 9 && Sand(x + right + 1, y)) right++;
        return left + right < 8 ? 0 : left + right;
    }

    // How many steps each tile of a warren is from where one comes in, for those with room about them; 0 for the rest.
    int[] Steps((int X, int Y, int Wide, int High) at)
    {
        var far = new int[at.Wide * at.High];
        var queue = new Queue<(int X, int Y)>();
        (int X, int Y) from = (at.X + at.Wide / 2, at.Y + at.High / 2);
        if (s.Generation.Plan is { } plan)
            foreach (Laid laid in plan.PlacedIn(at.X, at.Y, at.X + at.Wide - 1, at.Y + at.High - 1))
                if (laid.X == at.X && laid.Y == at.Y) from = laid.Go;
        if (Dry(from.X, from.Y)) queue.Enqueue(from);
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            int now = far[(y - at.Y) * at.Wide + x - at.X];
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                int nx = x + dx - at.X, ny = y + dy - at.Y;
                if (nx < 0 || ny < 0 || nx >= at.Wide || ny >= at.High || (nx + at.X, ny + at.Y) == from || far[ny * at.Wide + nx] != 0 || !Dry(nx + at.X, ny + at.Y)) continue;
                far[ny * at.Wide + nx] = now + 1;
                queue.Enqueue((nx + at.X, ny + at.Y));
            }
        }
        for (int y = 0; y < at.High; y++)
            for (int x = 0; x < at.Wide; x++)
                if (far[y * at.Wide + x] > 0 && Round(at.X + x, at.Y + y, 1, Dry) < 5) far[y * at.Wide + x] = 0;
        return far;
    }

    /// <summary>A stretch of the rock not far from the tavern that is nearly nothing but rock, for the last flower: found from the plan, so that it is the same whether it is made yet or not. Nowhere if there is no tavern, or no plan.</summary>
    internal (int X, int Y, int Wide, int High) RockNear()
    {
        if (s.Tavern.State is not { } tavern || s.Generation.Plan is not { } plan) return default;
        int cx = tavern.X + AmberhollowPlan.Wide / 2, cy = tavern.Y + AmberhollowPlan.High / 2, most = -1;
        (int, int, int, int) best = default;
        for (int k = 0; k < 40 && most < 24; k++)
        {
            double way = Hash.Hash2(k, 11, plan.Seed ^ 0x40C) * 2 * Math.PI, far = RockFrom + 2 * k;
            int x = cx + (int)(StableMath.Cos(way) * far) - RockWide / 2, y = cy + (int)(StableMath.Sin(way) * far) - RockWide / 2, rock = 0;
            for (int j = 0; j < 5; j++)
                for (int i = 0; i < 5; i++)
                {
                    (_, ushort wall, _) = ChunkGen.Tile(plan, x + 1 + 5 * i, y + 1 + 5 * j);
                    rock += wall != Tiles.None && Tiles.Of(wall).Threshold < Items.Of(Items.StonePick).Harm ? 1 : 0;
                }
            if (rock > most) (most, best) = (rock, (x, y, RockWide, RockWide));
        }
        return best;
    }
}
