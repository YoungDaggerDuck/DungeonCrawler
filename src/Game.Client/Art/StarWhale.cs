// The whale of the Starwell (decision 0125; the look is tools/mockups/whale.py, the owner's choice): a body that is round, laid along a spine, and drawn in flat tones. Her surface is a net of points
// close enough together that no pixel is missed. Each knows where on her it lies, which way it faces and what it is (her dark back, her pale belly, the line of her mouth), so when
// she turns over in the air her belly comes into the light of itself. For each pixel the nearest point wins; its tone is worked out from the way it faces, rounded to one of eight, and tidied so that
// no pixel stands alone. So what comes out is a pixel picture like any other, only that no two moments of it are the same.
//
// The view is the game's own, from the south and high up: a step north is seen FLAT of its length, and a step up is seen UP of it.
//
// One is made for a size and kept: it paints into its own picture, over and over, and makes nothing new. StarWhale.Surface.cs is how her surface is made.

using System.Numerics;
using Engine.Graphics;

namespace Game.Art;

public sealed partial class StarWhale
{
    /// <summary>How much of a step north, and of a step up, is seen.</summary>
    public const float Flat = 0.80f, Up = 0.62f;

    /// <summary>How many places of her spine are given, from a little before her snout to past her flukes, and where along her the first and the last of them are.</summary>
    public const int Joints = 64;
    public const float First = -0.02f, Last = 1.12f;

    static readonly Vector3 View = Vector3.Normalize(new Vector3(0, Up, Flat)), Sun = Vector3.Normalize(new Vector3(-0.55f, -0.28f, 0.80f)), Half = Vector3.Normalize(View + Sun);

    static readonly uint[] Back = Tones("#0b1236", "#122056", "#1b357e", "#2652a6", "#3a78c8", "#62a4e2", "#a4d8f6", "#ecfbff");
    static readonly uint[] Belly = Tones("#2a3a74", "#43599a", "#6680bc", "#8eaad8", "#b6cfec", "#d8ebf8", "#f2fbff", "#ffffff");
    static readonly uint EyeDark = Rgba.Hex("#0a0c22").Packed, EyeLight = Rgba.White.Packed;

    static uint[] Tones(params string[] hex) => [.. hex.Select(h => Rgba.Hex(h).Packed)];

    const byte Dark = 0, Pale = 1, Mouth = 2, Eye = 3, Nothing = 255;

    /// <summary>Her length, in art pixels.</summary>
    public double Length { get; }

    readonly float length, stout;
    readonly int wide, high;

    /// <summary>Her picture, large enough for any way she lies; and how high over the water each of its pixels is, under it where it is less than 0.</summary>
    public PixelCanvas Picture { get; }
    public float[] Height { get; }

    /// <summary>Where the picture's own corner lies on the ground's pixels, and which part of it is painted.</summary>
    public int Left { get; private set; }
    public int Top { get; private set; }
    public int PaintedWide { get; private set; }
    public int PaintedHigh { get; private set; }

    readonly float[] near, tone;
    readonly byte[] kinds, steps;
    readonly Vector3[] forward = new Vector3[Joints], aside = new Vector3[Joints], above = new Vector3[Joints];

    /// <summary>One of a length, and how much rounder than the great whale it is: a calf is stout.</summary>
    public StarWhale(double length, double stout = 1)
    {
        Length = length;
        this.stout = (float)stout;
        this.length = (float)length;
        wide = high = (int)(length * 1.42) + 24;
        Picture = new PixelCanvas(wide, high);
        int all = wide * high;
        (near, tone, Height, kinds, steps) = (new float[all], new float[all], new float[all], new byte[all], new byte[all]);
        MakeSurface();
    }

    /// <summary>How she holds herself: how wide her fins are held (1 for swimming), how far they hang under her, how far her flukes are bent, how much light comes up to her from below, the moment, for the slow rowing of her fins; and whether the stars in her skin are seen.</summary>
    public readonly record struct Pose(double Clock, double Spread = 1, double Hang = 0, double Beat = 0, double Glow = 0, bool Stars = false);

    /// <summary>Paints her along a spine: Joints places (east, south, up) from her snout back, and how far she is turned over at each.</summary>
    public void Paint(ReadOnlySpan<Vector3> spine, ReadOnlySpan<float> roll, in Pose pose)
    {
        Frame(spine, roll);
        // Her picture is set round the middle of where she lies.
        (float x0, float y0, float x1, float y1) = (float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
        foreach (Vector3 p in spine)
        {
            float v = p.Y * Flat - p.Z * Up;
            (x0, y0, x1, y1) = (MathF.Min(x0, p.X), MathF.Min(y0, v), MathF.Max(x1, p.X), MathF.Max(y1, v));
        }
        Left = (int)MathF.Floor((x0 + x1) / 2) - wide / 2;
        Top = (int)MathF.Floor((y0 + y1) / 2) - high / 2;
        Array.Fill(near, float.NegativeInfinity);
        Array.Fill(kinds, Nothing);
        (float glow, float t) = ((float)pose.Glow, (float)pose.Clock);
        PaintBody(spine, glow);
        PaintFins(spine, glow, t, (float)pose.Spread, (float)pose.Hang);
        PaintFlukes(spine, glow, (float)pose.Beat);
        Finish();
        if (pose.Stars) PaintStars(spine, t);
    }

    // The three ways that belong to each place of the spine: on toward her snout, to her right, and up out of her back, turned over by as much as she is there.
    void Frame(ReadOnlySpan<Vector3> spine, ReadOnlySpan<float> roll)
    {
        for (int i = 0; i < Joints; i++)
        {
            Vector3 f = spine[Math.Max(0, i - 1)] - spine[Math.Min(Joints - 1, i + 1)];
            f = f.LengthSquared() < 1e-8f ? (i > 0 ? forward[i - 1] : Vector3.UnitX) : Vector3.Normalize(f);
            Vector3 side = Vector3.Cross(f, Vector3.UnitZ);
            side = side.LengthSquared() > 0.0144f ? Vector3.Normalize(side) : i > 0 ? aside[i - 1] : Vector3.UnitY;
            (forward[i], aside[i]) = (f, side);
        }
        for (int i = 1; i < Joints; i++)
            if (Vector3.Dot(aside[i], aside[i - 1]) < 0) aside[i] = -aside[i];
        for (int i = 0; i < Joints; i++)
        {
            Vector3 side = aside[i], up = Vector3.Cross(side, forward[i]);
            (float sin, float cos) = MathF.SinCos(roll[i]);
            aside[i] = side * cos + up * sin;
            above[i] = up * cos - side * sin;
        }
    }

    // The place of a spine at a part of her length, and its three ways.
    void At(ReadOnlySpan<Vector3> spine, float s, out Vector3 p, out Vector3 f, out Vector3 a, out Vector3 b)
    {
        float at = Math.Clamp((s - First) / (Last - First) * (Joints - 1), 0, Joints - 1.001f);
        int i = (int)at;
        float k = at - i;
        p = Vector3.Lerp(spine[i], spine[i + 1], k);
        f = Vector3.Lerp(forward[i], forward[i + 1], k);
        a = Vector3.Lerp(aside[i], aside[i + 1], k);
        b = Vector3.Lerp(above[i], above[i + 1], k);
    }

    // One point of her: if nothing nearer has been painted there, its tone.
    void Put(Vector3 at, Vector3 normal, byte kind, float lift, float glow)
    {
        int x = (int)MathF.Round(at.X) - Left, y = (int)MathF.Round(at.Y * Flat - at.Z * Up) - Top;
        if ((uint)x >= (uint)wide || (uint)y >= (uint)high) return;
        float facing = Vector3.Dot(normal, View), close = Vector3.Dot(at, View) - (facing < 0 ? 3 * normal.Length() : 0);
        int i = y * wide + x;
        if (close < near[i]) return;
        near[i] = close;
        kinds[i] = kind;
        Height[i] = at.Z;
        if (kind == Mouth)
        {
            tone[i] = 0.6f;
            return;
        }
        Vector3 n = Vector3.Normalize(normal);
        float light = MathF.Max(0, Vector3.Dot(n, Sun)), below = Math.Clamp(-n.Z * 0.75f + n.Y * 0.45f, 0, 1), t = 0.75f + 3.3f * light + 0.8f * (0.5f + 0.5f * n.Z) + 2 * glow * below;
        if (kind == Pale) t += lift + 0.15f;
        else
        {
            // A wet back shines along one line.
            float shine = MathF.Max(0, Vector3.Dot(n, Half));
            shine *= shine;
            shine *= shine;
            shine *= shine;
            shine *= shine * shine * shine; // to the power of 32
            t += lift * 0.8f + shine * 1.5f - (kind == Dark ? 0.35f : 0);
        }
        tone[i] = t;
    }

    // From tones to a picture: a pixel left out between two is filled, tones are made whole, one that agrees with none beside it takes the middle of those round it, and what faces the light has a pale edge.
    void Finish()
    {
        (int x0, int y0, int x1, int y1) = (wide, high, -1, -1);
        for (int y = 1; y < high - 1; y++)
            for (int x = 1; x < wide - 1; x++)
            {
                int i = y * wide + x;
                if (kinds[i] == Nothing)
                {
                    int from = kinds[i - wide] != Nothing && kinds[i + wide] != Nothing ? i - wide : kinds[i - 1] != Nothing && kinds[i + 1] != Nothing ? i - 1 : -1;
                    if (from < 0) continue;
                    (kinds[i], tone[i], Height[i]) = (kinds[from], tone[from], Height[from]);
                }
                (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
                steps[i] = (byte)Math.Clamp((int)MathF.Round(tone[i]), 0, 9);
            }
        Span<uint> pixels = Picture.Edit();
        pixels.Clear();
        (PaintedWide, PaintedHigh) = (Math.Max(0, x1 - x0 + 1), Math.Max(0, y1 - y0 + 1));
        (paintedX, paintedY) = (x0, y0);
        ReadOnlySpan<int> beside = [-1, 1, -wide, wide];
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                int i = y * wide + x;
                byte kind = kinds[i];
                if (kind == Nothing) continue;
                int step = steps[i];
                if (kind == Eye)
                {
                    pixels[i] = tone[i] > 5.6f ? EyeLight : EyeDark;
                    continue;
                }
                if (kind != Mouth)
                {
                    int same = 0, others = 0, sum = 0;
                    foreach (int d in beside)
                    {
                        if (kinds[i + d] != kind) continue;
                        others++;
                        sum += steps[i + d];
                        if (steps[i + d] == step) same++;
                    }
                    if (others == 4 && same < 2) step = (sum + 2) / 4;
                }
                uint c = kind == Pale ? Belly[Math.Clamp(step - 1, 0, 7)] : Back[Math.Clamp(step, 0, 7)];
                if (step >= 3 && (kinds[i - wide] == Nothing || kinds[i - 1] == Nothing)) c = Paler(c);
                pixels[i] = c;
            }
    }

    int paintedX, paintedY;

    /// <summary>The first column and row of the picture that hold anything of her.</summary>
    public (int X, int Y) Painted => (paintedX, paintedY);

    static uint Paler(uint c)
    {
        uint r = Math.Min(255, (c & 255) * 297 / 256 + 10), g = Math.Min(255, ((c >> 8) & 255) * 297 / 256 + 10), b = Math.Min(255, ((c >> 16) & 255) * 297 / 256 + 10);
        return r | (g << 8) | (b << 16) | 0xFF000000u;
    }
}
