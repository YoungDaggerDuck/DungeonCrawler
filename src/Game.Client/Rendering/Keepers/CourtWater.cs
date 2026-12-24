// The water of the keepers' court (decision 0126): a basin with a mosaic on its bottom, an island in it, and water that sinks from near its lip to a hand's depth. The higher it stands the darker it is; the lower, the more of the
// basin's side is seen and the clearer the bottom; and as it sinks the stones of a way come up out of it. Its surface is deep water as the Starwell's is (Art/DeepWater.cs), seen by its glints.
//
// It is a picture laid on the ground, so the world's light falls on it and colours the glints. A frame of it makes nothing new.

using System.Numerics;
using Engine.Graphics;
using Game.Art;
using Game.Worlds;

namespace Game.Rendering;

public sealed class CourtWater
{
    const int TS = World.TS;

    /// <summary>The part of the house it is, in tiles from the middle of the hall's flower.</summary>
    public const int West = -6, North = -14, TilesWide = 13, TilesHigh = 7;
    const int Wide = TilesWide * TS, High = TilesHigh * TS;

    // The way to the island, in this part's pixels.
    const int WayX = (0 - West) * TS, WayY = (-9 - North) * TS;

    static readonly Vector3[] Side = [.. Palette.TempleStone.Select(c => new Vector3(c.R, c.G, c.B))];
    static readonly Vector3 Dark = Of("#0c1a3a"), Darkest = Of("#070d22"), Lip = Of("#6fbfd0");
    static readonly Vector3[] Glint = [Of("#3380a8"), Of("#6fbfd0"), Of("#d6f8f4")];

    static Vector3 Of(string hex) { Rgba c = Rgba.Hex(hex); return new Vector3(c.R, c.G, c.B); }

    readonly bool[] water = new bool[Wide * High], way = new bool[Wide * High];
    readonly byte[] below = new byte[Wide * High];
    readonly float[] bank = new float[Wide * High], leans = new float[Wide * High];
    readonly Vector3[] bottom = new Vector3[Wide * High], stones = new Vector3[Wide * High];
    readonly DeepWater sheet;

    /// <summary>Its picture; and the kerb round it and round the island, which never changes.</summary>
    public PixelCanvas Picture { get; } = new(Wide, High);
    public PixelCanvas Kerb { get; } = HouseDrawings.CourtKerb.Colour();

    double steppedTo = double.NaN, lastLevel = 1;

    public CourtWater()
    {
        PixelCanvas floor = HouseDrawings.CourtFloor.Colour(), step = HouseDrawings.CourtWay.Colour();
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                int i = y * Wide + x;
                water[i] = floor.GetPacked(x, y) != 0;
                if (!water[i]) continue;
                Rgba c = floor.GetPixel(x, y);
                bottom[i] = new Vector3(c.R, c.G, c.B);
                way[i] = x >= WayX && x < WayX + TS && y >= WayY && y < WayY + TS;
                if (!way[i]) continue;
                Rgba s = step.GetPixel(x - WayX, y - WayY);
                stones[i] = new Vector3(s.R, s.G, s.B);
            }
        // How many pixels south of a lip each is, to sixteen; and how far from any bank.
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                int i = y * Wide + x;
                if (!water[i]) continue;
                int k = 1;
                while (k <= 16 && y - k >= 0 && water[i - k * Wide]) k++;
                below[i] = (byte)(k > 16 ? 0 : k);
                float near = 40;
                for (int dy = -18; dy <= 18; dy += 2)
                    for (int dx = -18; dx <= 18; dx += 2)
                        if (y + dy < 0 || y + dy >= High || x + dx < 0 || x + dx >= Wide || !water[i + dy * Wide + dx]) near = Math.Min(near, MathF.Sqrt(dx * dx + dy * dy));
                bank[i] = near;
            }
        sheet = new DeepWater(Wide, High, (x, y) => water[y * 2 * Wide + x * 2]);
    }

    /// <summary>Something touches it, in this part's pixels.</summary>
    public void Press(double x, double y, double how, double wide) => sheet.Press(x, y, how, wide);

    /// <summary>Moves it on to a moment of the game's clock, with the water as high as it stands: 1 when it is full, 0 when it has sunk.</summary>
    public void Run(double clock, double level)
    {
        if (double.IsNaN(steppedTo) || clock - steppedTo is > 1 or < 0) steppedTo = clock - 1 / DeepWater.Rate;
        if (clock - steppedTo < 1 / DeepWater.Rate - 1e-6) return;
        while (clock - steppedTo >= 1 / DeepWater.Rate - 1e-6)
        {
            steppedTo += 1 / DeepWater.Rate;
            // While it sinks it is drawn to the sluice, and is never quiet there.
            if (level < lastLevel) sheet.Press(WayX + 8 + 5 * Math.Sin(steppedTo * 9), WayY + 12, 0.35 * Math.Sin(steppedTo * 13), 4);
            // A drop off the roof now and then.
            int beat = (int)(steppedTo * DeepWater.Rate);
            if (beat % 97 == 0) sheet.Press(24 + beat * 37 % (Wide - 48), 24 + beat * 13 % (High - 48), 0.8, 3.4);
            sheet.Run();
        }
        lastLevel = level;
        Paint((float)clock, (float)level);
    }

    void Paint(float t, float level)
    {
        float[] now = sheet.Heights;
        int w = sheet.CellsWide;
        const int mask = DeepWater.Sheet - 1;
        (int ox1, int oy1, int ox2, int oy2) = ((int)MathF.Floor(t * 5.1f), (int)MathF.Floor(t * 2.3f), (int)MathF.Floor(-t * 3.7f), (int)MathF.Floor(t * 3.1f));
        float Height(int x, int y)
        {
            (int cx, int cy, int sx, int sy) = ((x >> 1) + DeepWater.Round, (y >> 1) + DeepWater.Round, (x & 1) == 0 ? -1 : 1, (y & 1) == 0 ? -1 : 1);
            return 0.5625f * now[cy * w + cx] + 0.1875f * (now[cy * w + cx + sx] + now[(cy + sy) * w + cx]) + 0.0625f * now[(cy + sy) * w + cx + sx];
        }
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x;
                if (!water[i]) { leans[i] = -1; continue; }
                Vector2 one = DeepWater.Chop[((y + oy1) & mask) * DeepWater.Sheet + ((x + ox1) & mask)], other = DeepWater.Chop[((y + oy2) & mask) * DeepWater.Sheet + ((ox2 - x) & mask)];
                float gy = (Height(x, y + 1) - Height(x, y - 1)) * 0.5f, gx = (Height(x + 1, y) - Height(x - 1, y)) * 0.5f, held = 1 / (1 + 5 * (MathF.Abs(gx) + MathF.Abs(gy)));
                leans[i] = -(gx * 0.1f + gy) * held - (one.Y + other.Y) * 0.030f;
            }
        Span<uint> pixels = Picture.Edit();
        int side = (int)MathF.Round(4 + 9 * (1 - level));
        float dry = Math.Clamp((0.55f - level) / 0.3f, 0, 1);
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x, b = below[i];
                if (!water[i]) { pixels[i] = 0; continue; }
                Vector3 c;
                if (b > 0 && b <= side && !way[i])
                {
                    // The basin's own side, over the water: courses of stone, dark under the lip.
                    int tone = b == 1 ? 0 : (x + (b > 6 ? 6 : 0)) % 12 == 0 ? 0 : b == 6 ? 1 : b > side - 3 ? 1 : 2;
                    c = Side[tone];
                }
                else if (b == side + 1 && !way[i]) c = Lip * 0.8f;
                else
                {
                    // Its bottom through it, moved by the slope of the water over it.
                    int from = Math.Clamp(y + (int)MathF.Round(leans[i] * -14), 1, High - 2) * Wide + x;
                    if (!water[from]) from = i;
                    Vector3 seen = bottom[from] * new Vector3(0.62f, 0.80f, 1) * (1 + 0.55f * (1 - level));
                    float far = Math.Clamp(bank[i] / 40, 0, 0.45f), clear = Math.Clamp(0.20f + 0.76f * (1 - level) + 0.22f * Math.Clamp(1 - bank[i] / 12, 0, 1) * level, 0, 1);
                    c = Vector3.Lerp(Vector3.Lerp(Dark, Darkest, far), seen, clear);
                    if (way[i]) c = Vector3.Lerp(c, stones[i], dry);
                    // Its glints: none on the stones once they are out.
                    float lean = leans[i];
                    if ((!way[i] || dry < 0.5f) && lean > 0.045f && lean >= leans[i - Wide] && lean > leans[i + Wide])
                    {
                        (int k, float a) = lean > 0.15f ? (2, 0.9f) : lean > 0.10f ? (1, 0.8f) : lean > 0.07f ? (1, 0.45f) : (0, 0.45f);
                        c = Vector3.Lerp(c, Glint[k], a);
                    }
                    if (x > 1 && !water[i - 2]) c *= 0.66f; // the shade of its west side
                }
                c = Vector3.Min(c, new Vector3(255));
                pixels[i] = (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | 0xFF000000u;
            }
    }
}
