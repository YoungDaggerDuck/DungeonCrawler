// What is left of a pond where rock stands in it (decision 0271; ChunkGen.cs is the hub). A land's pools and its ice are never a tile broad by their own rule (Patch.cs), but rock knows nothing of them: it cuts one down to a tile or a row of them, which is no water but a
// hole in the grass. So a tile of one that is in no square of four of it, all open, has the land's own ground instead.
//
// It reads the eight tiles round it, as the passes before it left them.

using Game.Content;

namespace Game.Gen;

internal static class Puddles
{
    /// <summary>True for a tile that may be one: the floor there is a far land's pool, and it is open. (What a structure or a grotto laid there, of the same ground, is as it was written.)</summary>
    public static bool MayBe(in Cell cell) => cell.Patch != Tiles.None && cell.Ground == cell.Patch && cell.Wall == Tiles.None && !cell.Laid;

    /// <summary>Fills it if it is one, and says whether it was. around: the tiles about it row by row, three to a row, itself in the middle.</summary>
    public static bool Fills(Plan plan, ref Cell cell, ReadOnlySpan<Cell> around)
    {
        ushort pool = cell.Ground;
        for (int j = 0; j <= 1; j++)
            for (int i = 0; i <= 1; i++)
                if (Of(around[3 * j + i], pool) && Of(around[3 * j + i + 1], pool) && Of(around[3 * j + 3 + i], pool) && Of(around[3 * j + 4 + i], pool)) return false;
        cell.Ground = cell.Floor = plan.Rules.Biomes[cell.Biome.On].Ground;
        return true;
    }

    static bool Of(in Cell cell, ushort pool) => cell.Ground == pool && cell.Wall == Tiles.None;
}
