// A spring with something in it (OpenWater.cs is the hub; Game.Sim's Sites.Bath.cs): from where that fell in, the water takes its colour, in a cloud that turns as it spreads, until all of it has it; and in the end it is clear again. The same bottom is seen through it, by the same depths, only in other tones; so it is worked out once
// for each colour, and laid over the clear water a pixel at a time.

using System.Numerics;
using Engine.Graphics;
using Game.Content;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    /// <summary>What is in it: where it fell in, in the world's art pixels; what it leans to; since when, in seconds; and how much of its colour there is yet, from 0 to 1. Nothing for clear water.</summary>
    public (double X, double Y, MealKind What, double For, double Strength)? Steeped { get; set; }

    // Its bottom as it lies bare, with how much of it is seen; how deep it is there, from 0 to 1; and the same water in another colour, and which.
    Vector4[]? beds, steeped;
    float[]? deeps;
    MealKind steepedAs;

    // From the shore out, as many as a clear water's own. By the savours of the hermit's kettle, so that whoever knows one knows the other.
    static Rgba[] TintsOf(MealKind what) => what switch
    {
        MealKind.Mends => Ramp("#ffd6cc", "#f8aeb0", "#ec8098", "#d05c88", "#a84478", "#7e3264", "#582450"),
        MealKind.Sight => Ramp("#dcfcc0", "#a8f0a0", "#6cdc90", "#3cbc88", "#269480", "#1c7070", "#165058"),
        MealKind.Glow => Ramp("#ecd4ff", "#cea6f8", "#ac7eea", "#8a5cd6", "#6a46b8", "#4e3494", "#38286e"),
        MealKind.Stout => Ramp("#f6e2ae", "#e4c07e", "#cc9a54", "#aa763c", "#845630", "#603e28", "#442c22"),
        MealKind.Digs => Ramp("#eceee6", "#ccd2ce", "#a6b2b8", "#828fa0", "#626f86", "#4a5570", "#363f58"),
        MealKind.Blows => Ramp("#ffe0a0", "#ffb866", "#fa883e", "#e25e2c", "#b83e26", "#882c26", "#5e2024"),
        MealKind.Strides => Ramp("#f4fcb8", "#dcf484", "#b8e058", "#8ec242", "#66a03c", "#467a38", "#305a32"),
        MealKind.Luck => Ramp("#fff6c0", "#ffe588", "#fccc50", "#e4a434", "#b87e28", "#885a22", "#5e3e20"),
        _ => Ramp("#ffffff", "#e8e8f4", "#c8c8e4", "#a4a4d0", "#8080b4", "#606094", "#444470"),
    };

    static Rgba[] Ramp(params string[] hex) => [.. hex.Select(h => Rgba.Hex(h))];

    static readonly Rgba[] glows = [.. Enum.GetValues<MealKind>().Select(static what => TintsOf(what)[2])];

    /// <summary>The light it throws about it from a place in it, in the world's art pixels: its own, or that of what is in it, as far as that has come.</summary>
    public Rgba Glow(Rgba own, double x, double y)
    {
        if (Steeped is not { } s) return own;
        double dx = x - s.X, dy = (y - s.Y) * 1.3, come = Math.Clamp((150 * Math.Pow(s.For, 0.62) - Math.Sqrt(dx * dx + dy * dy)) / 40, 0, 1) * s.Strength;
        Rgba to = glows[(int)s.What];
        return new Rgba((byte)(own.R + (to.R - own.R) * come), (byte)(own.G + (to.G - own.G) * come), (byte)(own.B + (to.B - own.B) * come));
    }

    // As its bottom is laid: what there is to remember of it.
    void Remember(int i, Vector3 bed, float see, float depth)
    {
        if (Kind != Tiles.HotSpring) return;
        beds ??= new Vector4[Wide * High];
        deeps ??= new float[Wide * High];
        (beds[i], deeps[i]) = (new Vector4(bed, see), depth);
    }

    // Before the rest of a frame: the colour over the clear water, as far as it has come.
    void Steep(float t)
    {
        if (Steeped is not { } s || beds == null || deeps == null) return;
        if (steeped == null || steepedAs != s.What)
        {
            steeped ??= new Vector4[Wide * High];
            steepedAs = s.What;
            Rgba[] tints = TintsOf(s.What);
            for (int i = 0; i < beds.Length; i++)
            {
                if (!water[i]) continue;
                Vector3 tone = Of(tints[Math.Clamp((int)MathF.Round(deeps[i] * (tints.Length - 1)), 0, tints.Length - 1)]), bed = new(beds[i].X, beds[i].Y, beds[i].Z);
                float see = beds[i].W;
                steeped[i] = new Vector4(bed * see * (new Vector3(0.35f) + tone * (0.65f * 1.35f / 255)) + tone * (1 - see), 0);
            }
        }
        // A cloud: it goes out fast at first, in tongues that turn slowly; its rim is loose, and it is thickest behind that.
        double cx = s.X - Left, cy = s.Y - Top;
        float gone = (float)s.For, front = 150 * MathF.Pow(gone, 0.62f), strength = (float)s.Strength;
        for (int y = ay; y < by; y++)
            for (int x = ax; x < bx; x++)
            {
                int i = y * Wide + x;
                if (!water[i]) continue;
                float dx = (float)(x - cx), dy = (float)(y - cy) * 1.3f, r = MathF.Sqrt(dx * dx + dy * dy);
                if (r > front + 40) continue;
                float share = 1;
                if (gone < 9)
                {
                    float a = MathF.Atan2(dy, dx) + r * 0.030f - gone * 0.9f, tongue = 15 * MathF.Sin(a * 3) + 8 * MathF.Sin(a * 5 + 1.7f + r * 0.05f);
                    share = Math.Clamp((front + tongue - r) / 26, 0, 1);
                    share = MathF.Floor(share * 4 + 0.3f + (SkyRough(Left + x, Top + y) ? 0.35f : 0)) / 4;
                    if (share <= 0) continue;
                }
                // (It is never quite still: here and there it is a little thicker.)
                float drift = 0.93f + 0.07f * MathF.Sin((Left + x) * 0.05f + t * 0.4f + 2 * MathF.Sin((Top + y) * 0.06f - t * 0.3f));
                under[i] = Vector4.Lerp(under[i], steeped[i], Math.Min(1, share) * strength * drift);
            }
    }
}
