// Ore in the rock's own blocks (ChunkGen.cs, decision 0187): a tile of natural rock is its rock with ore in it, where a vein of that rock's ore runs through it. It changes nothing else: what was rock is rock.
//
// The rock is told in squares of tiles, a row of them moved along by a hash so that no lattice shows, and one square in so many has a vein. A vein is a run of blocks that leans one way, a block or two thick with a stray here and there, grown a block at a time by the square's own generator and never out
// of its square. It lies where it lies, whatever is there: where a cave runs through it, its end is seen in the wall, and whoever digs after it finds the rest. A tile asks one hash, and only in a square with a vein the few steps that vein is grown by; nothing is kept.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Veins
{
    /// <summary>How many tiles a square is across, and the most blocks a vein may have.</summary>
    public const int Across = 10, Longest = 12;

    /// <summary>Puts ore into a tile of natural rock where a vein runs through it: never into what a structure has laid.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (!cell.Laid) Lay(plan, x, y, ref cell);
    }

    /// <summary>The same for a tile of a mass of harder rock, all of which is laid (Masses.cs).</summary>
    public static void Lay(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Wall != Tiles.None && plan.Rules.OreIn(cell.Wall) is { } ore && Runs(ore, plan.Seed, x, y)) cell.Wall = ore.Vein;
    }

    /// <summary>Whether a vein of an ore runs through a tile, if the tile is of its rock.</summary>
    public static bool Runs(OreRule ore, int seed, int x, int y)
    {
        int salt = seed ^ ore.VeinSalt, sy = Num.FloorDiv(y, Across), moved = x + Hash.Below(sy, 0, salt ^ 0x31, Across), sx = Num.FloorDiv(moved, Across);
        if (Hash.Below(sx, sy, salt, ore.Kind.VeinOneIn) != 0) return false;
        int px = moved - sx * Across, py = y - sy * Across;
        Span<(int X, int Y)> blocks = stackalloc (int, int)[Longest];
        int count = Grown(ore, new Mulberry32(Hash.Bits(sx, sy, salt ^ 0x5E1)), blocks);
        for (int i = 0; i < count; i++)
            if (blocks[i].X == px && blocks[i].Y == py) return true;
        return false;
    }

    // The blocks of a square's vein, by their places in it. It leans east, south, south-east or north-east; each block goes on from one of the last three, mostly the way it leans.
    static int Grown(OreRule ore, Mulberry32 chance, Span<(int X, int Y)> blocks)
    {
        int most = Math.Min(Longest, ore.Kind.Least + chance.Below(ore.Kind.Most - ore.Kind.Least + 1)), lean = chance.Below(4), count = 1;
        (int ex, int ey) = lean switch { 0 => (1, 0), 1 => (0, 1), 2 => (1, 1), _ => (1, -1) };
        int back = most / 3;
        blocks[0] = (Math.Clamp(3 + chance.Below(Across - 6) - ex * back, 0, Across - 1), Math.Clamp(3 + chance.Below(Across - 6) - ey * back, 0, Across - 1));
        for (int tries = 0; count < most && tries < most * 5; tries++)
        {
            (int x, int y) = blocks[Math.Max(0, count - 1 - chance.Below(Math.Min(3, count)))];
            int roll = chance.Below(20);
            // (Across the way it leans by turns, so that a slanting one is a stair of whole blocks and never of corners.)
            bool along = ex != 0 && (ey == 0 ? roll < 15 : roll < 9), down = ey != 0 && (ex == 0 ? roll < 15 : roll is >= 9 and < 18);
            if (along) x += ex;
            else if (down) y += ey;
            else if (ex == 0) x += roll % 2 == 0 ? 1 : -1;
            else y += roll % 2 == 0 ? 1 : -1;
            if (x < 0 || y < 0 || x >= Across || y >= Across || blocks[..count].Contains((x, y))) continue;
            blocks[count++] = (x, y);
        }
        return count;
    }
}
