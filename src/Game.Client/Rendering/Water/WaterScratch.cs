// What a water is painted with and keeps nothing in (OpenWater.Paint.cs, WaterSurface.cs): room for a pixel each of its picture, which one water after another uses. The scene has one (Scene.Waters.cs), as large as the largest water it has painted; so a dozen waters near the
// player do not each keep what only the one being painted needs.

using System.Numerics;

namespace Game.Rendering;

public sealed class WaterScratch
{
    /// <summary>What lies under it, and what stands by it upside down with what moves past; and of that what gives light.</summary>
    public Vector4[] Under = [];
    public uint[] Shown = [];
    public bool[] ShownBurns = [];

    /// <summary>The height of its surface, by the pixel, and by the row of cells; how it leans, wave and chop, and the wave alone; and how far aside what lies under a pixel is seen.</summary>
    public float[] Height = [], Rows = [], Leans = [], Broads = [];
    public sbyte[] Aside = [], Along = [];

    /// <summary>Makes room for a picture of so many pixels, and rows of cells of so many.</summary>
    public void Fit(int pixels, int rows)
    {
        if (Rows.Length < rows) Rows = new float[rows];
        if (Under.Length >= pixels) return;
        (Under, Shown, ShownBurns) = (new Vector4[pixels], new uint[pixels], new bool[pixels]);
        (Height, Leans, Broads, Aside, Along) = (new float[pixels], new float[pixels], new float[pixels], new sbyte[pixels], new sbyte[pixels]);
    }
}
