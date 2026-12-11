// A stamp (decision 0052): a structure written by hand as rows of letters, laid as it is written or, if it may turn,
// in any of eight turnings: a quarter turn clockwise so many times, then mirrored west to east, as its generator
// chooses. Everything written in it turns with it: its doors, where it stands the player, its places for creatures.
// Laid.cs resolves the letters in the biome it is placed in.

using Engine;

namespace Game.Gen.Forms;

public static class Stamp
{
    /// <summary>How many ways a stamp may be laid: four quarter turns, each as it is and mirrored.</summary>
    public const int Turnings = 8;

    /// <summary>A stamp's letters as its generator lays them: in one of its eight turnings if it may turn, else as written.</summary>
    public static string[] Lay(StructureRule rule, Mulberry32 random) =>
        Turned(rule.Kind.Rows, rule.Kind.Turns ? random.Below(Turnings) : 0);

    /// <summary>
    /// Rows of letters turned: a quarter turn clockwise (as the screen shows it, north up) turning % 4 times, then
    /// mirrored west to east if turning is 4 or more.
    /// </summary>
    public static string[] Turned(IReadOnlyList<string> rows, int turning)
    {
        int quarters = ((turning % 4) + 4) % 4;
        bool mirrored = turning >= 4;
        string[] turned = [.. rows];
        for (int q = 0; q < quarters; q++)
        {
            // Clockwise: what was at (x, y) of a map h rows high is at (h − 1 − y, x).
            int width = turned[0].Length, height = turned.Length;
            var next = new string[width];
            var row = new char[height];
            for (int ny = 0; ny < width; ny++)
            {
                for (int nx = 0; nx < height; nx++) row[nx] = turned[height - 1 - nx][ny];
                next[ny] = new string(row);
            }
            turned = next;
        }
        if (mirrored)
            for (int y = 0; y < turned.Length; y++)
            {
                char[] row = turned[y].ToCharArray();
                Array.Reverse(row);
                turned[y] = new string(row);
            }
        return turned;
    }
}
