// Whoever wades in a water that is shallow enough for it, and what comes up through it (decision 0237; OpenWater.cs is the hub; the owner, 30 December 2026: "just walk in ... Maybe shallower, more see-through water and some bubbles"): the hot spring's. What of somebody is under the water lies
// on its bottom as the bottom is seen, bent with it by the waves; rings go out from their shins. Bubbles come up one by one, here and there, grow, and break.
//
// All of it is by the clock and the place alone.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    /// <summary>True for water one walks into.</summary>
    public bool Wades => Tiles.IsWade[Kind];

    /// <summary>How far a place lies from its shore, in pixels; 0 on land.</summary>
    public double Deep(double x, double y) => Ready ? Out(x, y) : 0;

    // What of somebody is under it: laid into its bottom, before the waves move that.
    void Sink(in Mover m)
    {
        if (m.Sunk <= 0) return;
        ReadOnlySpan<uint> pixels = m.Picture.Pixels;
        int wide = m.Picture.Width, left = Num.RoundToInt(m.X) - m.OriginX - Left, top = Num.RoundToInt(m.Y - m.H) - m.OriginY - Top;
        for (int row = Math.Max(0, m.OriginY + 1 - m.Sunk); row < m.Picture.Height; row++)
        {
            int y = top + row;
            if (y < ay || y >= by) continue;
            for (int k = 0; k < wide; k++)
            {
                uint p = pixels[row * wide + k];
                int x = left + k;
                if (p >> 24 < 200 || x < ax || x >= bx || !water[y * Wide + x]) continue;
                Vector4 bed = under[y * Wide + x];
                under[y * Wide + x] = Vector4.Lerp(bed, new Vector4(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0) * new Vector4(0.78f, 0.90f, 0.92f, 0) + new Vector4(8, 24, 26, 0), 0.80f) with { W = bed.W };
            }
        }
    }

    // The rings that go out from their shins: two, one after the other, broken as they go.
    void Ripple(in Mover m, Span<uint> low, Span<uint> over, float t)
    {
        if (m.Sunk <= 0) return;
        int cx = Num.RoundToInt(m.X) - Left, cy = Num.RoundToInt(m.Y) - m.Sunk - Top;
        for (int y = Math.Max(ay + 1, cy - 9); y <= Math.Min(by - 2, cy + 9); y++)
            for (int x = Math.Max(ax + 1, cx - 17); x <= Math.Min(bx - 2, cx + 17); x++)
            {
                int i = y * Wide + x;
                if (!water[i]) continue;
                float far = MathF.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy) * 3.6f);
                for (int ring = 0; ring < 2; ring++)
                {
                    float r = 5f + (t * 5 + ring * 5.5f + (m.Id & 7) * 3.1f) % 11;
                    if (MathF.Abs(far - r) < 0.6f && Hash.Hash2((Left + x) / 2, Top + y, 0x3E50 + ring) > 0.12 + 0.055 * r) Tint(low, over, i, 0.45, 0.55);
                }
            }
    }

    // A bubble, from a speck to a round one with the light on it, and as it breaks: 'w' white, 'o' its rim, 'i' the water within it, a little lighter.
    static readonly string[][] BubbleRows = [["w"], ["wo", "oi"], [".oo.", "owio", "oiio", ".oo."], [".ooo.", "owwio", "owiio", "oiiio", ".ooo."], ["w...w", ".....", ".....", ".....", "w...w"]];

    void Bubble(Span<uint> low, Span<uint> over, float t)
    {
        int many = (int)(Tiled * look.Bubbles);
        for (int n = 0; n < many; n++)
        {
            double own = Hash.Hash2(n, TileX * 31 + TileY, 0x3E60), lasts = 1.1 + 1.3 * own, now = t / lasts + own * 7, u = now - Math.Floor(now);
            // (Each time somewhere else; and one in three times none.)
            int turn = (int)Math.Floor(now) & 0xFFFF;
            if (Hash.Below(n, turn, 0x3E61, 3) == 0) continue;
            int cx = (int)(Hash.Hash2(n, turn, 0x3E62) * Wide), cy = (int)(Hash.Hash2(n, turn, 0x3E63) * High);
            if ((uint)cx >= (uint)Wide || (uint)cy >= (uint)High || far[cy * Wide + cx] < 5) continue;
            int largest = 1 + Hash.Below(n, turn, 0x3E64, 3), stage = u > 0.93 ? 4 : Math.Min(largest, (int)(u / 0.93 * (largest + 1)));
            if (stage == 4 && largest < 2) continue;
            string[] rows = BubbleRows[stage];
            for (int j = 0; j < rows.Length; j++)
                for (int k = 0; k < rows[j].Length; k++)
                {
                    int x = cx + k - rows[j].Length / 2, y = cy + j - rows.Length / 2;
                    char what = rows[j][k];
                    if (what == '.' || x <= ax || x >= bx - 1 || y <= ay || y >= by - 1 || !water[y * Wide + x]) continue;
                    if (what == 'w') Tint(low, over, y * Wide + x, 0.15, 0.95);
                    else if (what == 'o') Tint(low, over, y * Wide + x, 0.55, 0.42);
                    else Tint(low, over, y * Wide + x, 0.90, 0.10);
                }
        }
    }
}
