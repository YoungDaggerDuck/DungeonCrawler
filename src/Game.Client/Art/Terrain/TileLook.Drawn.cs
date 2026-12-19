// A tile drawn as it is given (TileStyle.Drawn, decisions 0094 and 0095): the owner's grass and darker grass, rebuilt
// from the licensed picture docs/art/licensed/02-grass.jpg by tools/mockups/look_grass4.py, written as rows of tone numbers
// (TileLook.Rows) in TerrainLooks; and the meadow's bare earth, made from the grass's own marks (EarthRows). Its designs
// are the tile and the tile with a few inner light marks moved a pixel aside, all meeting along the same edge. Where
// darker grass and earth lie is the world's: generation lays them as grounds of their own (decision 0095), and the grass
// laps over them as it does over any lower ground (TerrainPainter.Autotile.cs). The rest of TileLook is in TileLook.cs.

using Engine;

namespace Game.Art.Terrain;

public sealed partial record TileLook
{
    /// <summary>For TileStyle.Drawn: the tile as sixteen rows of sixteen tone numbers into Ramp.</summary>
    public string[]? Rows { get; init; }

    byte[][] PaintDrawn() => Variants(Parse(Rows!), Salt);

    byte[][] Variants(byte[] first, int salt)
    {
        var all = new byte[Designs][];
        all[0] = first;
        for (int d = 1; d < Designs; d++)
        {
            var design = (byte[])first.Clone();
            for (int k = 0; k < 6; k++)
            {
                int x = 3 + Hash.Below(d, k, salt + 1, 10), y = 3 + Hash.Below(d, k, salt + 2, 10);
                int step = Hash.Below(d, k, salt + 3, 2) == 0 ? 1 : -1;
                int a = y * TS + x, b = y * TS + x + step;
                if (design[a] >= 3 && design[b] != design[a]) (design[a], design[b]) = (design[b], design[a]);
            }
            KeepMargin(design, first);
            // A design that moved nothing would be the first again: then one inner pixel is changed for certain.
            if (design.AsSpan().SequenceEqual(first))
            {
                int at = (6 + d) * TS + 7;
                design[at] = (byte)(first[at] == 3 ? 2 : 3);
            }
            all[d] = design;
        }
        return all;
    }

    static byte[] Parse(string[] rows)
    {
        var tile = new byte[TS * TS];
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
                tile[y * TS + x] = (byte)(rows[y][x] - '0');
        return tile;
    }

    /// <summary>
    /// The meadow's earth as rows of tone numbers, of the same hand as the grass whose rows are given: a body (2), a clod
    /// of light (3) where the grass has its brightest marks and lit on its top (4), a speck of shade (1, or 0 at some) at
    /// its darkest.
    /// </summary>
    public static string[] EarthRows(string[] grass, int salt)
    {
        byte[] g = Parse(grass);
        var e = new byte[TS * TS];
        for (int i = 0; i < TS * TS; i++)
        {
            int x = i % TS, y = i / TS;
            e[i] = g[i] == 4 ? (byte)3 : g[i] == 0 ? (Hash.Below(x, y, salt, 10) < 4 ? (byte)0 : (byte)1) : (byte)2;
        }
        for (int i = TS; i < TS * TS; i++)
            if (g[i] == 4 && g[i - TS] == 4) e[i - TS] = 4;
        var rows = new string[TS];
        for (int y = 0; y < TS; y++)
        {
            var row = new char[TS];
            for (int x = 0; x < TS; x++) row[x] = (char)('0' + e[y * TS + x]);
            rows[y] = new string(row);
        }
        return rows;
    }
}
