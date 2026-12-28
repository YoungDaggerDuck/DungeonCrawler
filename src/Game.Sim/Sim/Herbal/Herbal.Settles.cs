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
        if (!Spots.Made(s, at)) return;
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
        int[]? steps = flower == Flower.Emberwort ? Spots.Steps(s, at) : null;
        for (int y = at.Y; y < at.Y + at.High; y++)
            for (int x = at.X; x < at.X + at.Wide; x++)
            {
                int worth = flower switch
                {
                    Flower.Shybell => Grass(x, y) ? Round(x, y, 3, Grass) - (Round(x, y, 1, Grass) < 9 ? 20 : 0) + (Open(x, y) ? 20 : 0) : 0,
                    Flower.Nightlamp => Bare(x, y) && !Water(x, y) && Round(x, y, 1, Water) > 0 ? 1 + Round(x, y, 2, Dry) : 0,
                    // (Not within reach of a fire that burns there already, a structure's torch: it would never be found asleep.)
                    Flower.Emberwort => Round(x, y, 2, Fire) > 0 ? 0 : steps![(y - at.Y) * at.Wide + x - at.X],
                    Flower.Skypad => Afar(x, y),
                    Flower.QueensPetal => Round(x, y, 2, Grass) >= 21 ? 1000 - Math.Abs(2 * (x - at.X) - at.Wide) - Math.Abs(2 * (y - at.Y) - at.High) : 0,
                    Flower.CrabThrift => Sand(x, y) && Sand(x, y - 1) && Sand(x, y + 1) ? Run(x, y) + (Round(x, y, 3, Water) > 0 ? 6 : 0) : 0,
                    Flower.EchoLily => Clearing(x, y),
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

    bool Fire(int x, int y) => Tiles.IsFire[s.World.GetTile(TileLayer.Object, x, y)];
    bool Bare(int x, int y) => Spots.Bare(s.World, x, y);
    bool Dry(int x, int y) => Spots.Dry(s.World, x, y);
    bool Water(int x, int y) => Spots.Wet(s.World, x, y);
    bool Sand(int x, int y) => Dry(x, y) && s.World.GetTile(TileLayer.Ground, x, y) == sand;
    bool Grass(int x, int y) => Dry(x, y) && s.World.GetTile(TileLayer.Ground, x, y) is var ground && (ground == skyGrass || ground == skyDark) && s.World.GetTile(TileLayer.Floor, x, y) == Tiles.None;

    // Rock that a stone pick goes through, and nothing else: not the great wall, which nothing goes through and which leaves nothing.
    bool Rock(int x, int y) => Dug(s.World.GetTile(TileLayer.Wall, x, y));
    static bool Dug(ushort wall) => wall != Tiles.None && Tiles.Of(wall) is var kind && kind.Drops.Length > 0 && kind.Threshold < Items.Of(Items.StonePick).Harm;

    static readonly ushort sand = Tiles.Named("beach-sand")!.Id, skyGrass = Tiles.Named("sky-grass")!.Id, skyDark = Tiles.Named("sky-dark-grass")!.Id;

    // Whether no tree stands so near to the south of a place that its crown would hide what grows there.
    bool Open(int x, int y)
    {
        for (int j = -2; j <= 6; j++)
            for (int i = -4; i <= 4; i++)
                if (s.World.GetTile(TileLayer.Object, x + i, y + j) is not Tiles.None and var stands && Tiles.Of(stands) is { Blocks: true, Low: false }) return false;
        return true;
    }

    // What a tile of water is worth to the skypad: open water all round it, and yet no farther from where one can stand than even an old rod throws.
    int Afar(int x, int y)
    {
        if (!Water(x, y) || Round(x, y, 2, Water) is var round && round < 25) return 0;
        int bank = 99;
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            for (int k = 3; k < bank && k < 9; k++)
                if (!Water(x + dx * k, y + dy * k))
                {
                    if (Dry(x + dx * k, y + dy * k)) bank = k;
                    break;
                }
        return bank > 8 ? 0 : 20 - 4 * Math.Abs(bank - 4) + (round - 25);
    }

    // What a clearing is worth to the four lilies: each needs ground of its own, and hardly one of them a crown before it.
    int Clearing(int x, int y)
    {
        int worth = 40 + Round(x, y, 3, Dry) + Round(x, y, 3, Grass);
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-2, 0), (0, -2), (2, 0), (0, 2), (0, 0)])
        {
            if (Round(x + dx, y + dy, 1, Dry) < (dx == 0 && dy == 0 ? 9 : 6) || !Dry(x + dx, y + dy)) return 0;
            for (int j = 1; j <= 4; j++)
                for (int i = -2; i <= 2; i++)
                    if (s.World.GetTile(TileLayer.Object, x + dx + i, y + dy + j) is not Tiles.None and var stands && Tiles.Of(stands) is { Blocks: true, Low: false }) worth -= Math.Abs(i) < 2 ? 6 : 2;
        }
        return Math.Max(1, worth);
    }

    // How long a run of sand there is to both sides, no more than nine tiles of each.
    int Run(int x, int y)
    {
        int left = 0, right = 0;
        while (left < 9 && Sand(x - left - 1, y)) left++;
        while (right < 9 && Sand(x + right + 1, y)) right++;
        return left + right < 8 ? 0 : left + right;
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
                    rock += Dug(wall) ? 1 : 0;
                }
            if (rock > most) (most, best) = (rock, (x, y, RockWide, RockWide));
        }
        return best;
    }
}
