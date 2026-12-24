// How the whale's surface is made and laid (StarWhale.cs is the hub): her body from the tip of her snout to the root of her flukes, by how wide, how high and how deep she is there; her eyes and the little fin on
// her back; her two long fins, and her flukes. Everything is a part of her length, so a calf is the same body smaller, with fewer points. Along her, 0 is her snout and 1 the root of her flukes;
// round her, 0 is her right side and a quarter turn her back.

using System.Numerics;

namespace Game.Art;

public sealed partial class StarWhale
{
    static readonly float[] Along = [0, 0.012f, 0.035f, 0.08f, 0.14f, 0.20f, 0.27f, 0.35f, 0.44f, 0.54f, 0.64f, 0.74f, 0.84f, 0.92f, 1];
    static readonly float[] Wide = Curve([0.050f, 0.053f, 0.060f, 0.073f, 0.087f, 0.098f, 0.106f, 0.110f, 0.105f, 0.090f, 0.070f, 0.048f, 0.029f, 0.018f, 0.014f]);
    static readonly float[] Tall = Curve([0.020f, 0.022f, 0.026f, 0.035f, 0.047f, 0.062f, 0.078f, 0.088f, 0.088f, 0.080f, 0.067f, 0.052f, 0.038f, 0.027f, 0.020f]);
    static readonly float[] Deep = Curve([0.034f, 0.038f, 0.048f, 0.068f, 0.092f, 0.110f, 0.118f, 0.114f, 0.102f, 0.084f, 0.064f, 0.046f, 0.032f, 0.022f, 0.016f]);

    // A fin: how far out, its leading edge and its trailing edge; and a fluke.
    static readonly (float Out, float Front, float Rear)[] FinShape = [(0, -0.036f, 0.034f), (0.12f, -0.040f, 0.040f), (0.30f, -0.028f, 0.044f), (0.50f, -0.012f, 0.050f), (0.70f, 0.012f, 0.054f), (0.86f, 0.034f, 0.058f), (0.96f, 0.050f, 0.062f), (1, 0.058f, 0.062f)];
    static readonly (float Out, float Front, float Rear)[] FlukeShape = [(0, -0.050f, 0.030f), (0.12f, -0.050f, 0.052f), (0.30f, -0.030f, 0.076f), (0.50f, 0.002f, 0.082f), (0.70f, 0.040f, 0.088f), (0.88f, 0.080f, 0.104f), (1, 0.112f, 0.114f)];

    const int Fine = 800;

    // A curve through places given with no corner in it, read at Fine + 1 places: its ends are kept, and her snout is round.
    static float[] Curve(float[] at)
    {
        var v = new double[Fine + 1];
        for (int i = 0; i <= Fine; i++) v[i] = Between(Along, at, (float)i / Fine);
        foreach (int w in new[] { 31, 31, 21 })
        {
            var next = new double[Fine + 1];
            for (int i = 0; i <= Fine; i++)
            {
                double sum = 0;
                for (int k = i - w; k <= i + w; k++) sum += k < 0 ? 2 * v[0] - v[-k] : k > Fine ? 2 * v[Fine] - v[2 * Fine - k] : v[k];
                next[i] = sum / (2 * w + 1);
            }
            v = next;
        }
        return [.. v.Select((q, i) => (float)(q * Math.Sqrt(Math.Clamp(1 - Math.Pow(1 - Math.Clamp((double)i / Fine / 0.045, 0, 1), 2), 0, 1))))];
    }

    static float Between(float[] xs, float[] ys, float x)
    {
        for (int i = 1; i < xs.Length; i++)
            if (x <= xs[i]) return ys[i - 1] + (ys[i] - ys[i - 1]) * (x - xs[i - 1]) / (xs[i] - xs[i - 1]);
        return ys[^1];
    }

    static float Of(float[] curve, float s)
    {
        float at = Math.Clamp(s, 0, 1) * Fine;
        int i = Math.Min((int)at, Fine - 1);
        return curve[i] + (curve[i + 1] - curve[i]) * (at - i);
    }

    static float Slope(float[] curve, float s) => (Of(curve, s + 0.0025f) - Of(curve, s - 0.0025f)) / (Math.Min(1, s + 0.0025f) - Math.Max(0, s - 0.0025f));

    // One point of her skin: how far to her right and up from her spine, the way it faces (on, right, up), what it is, and a touch more or less light.
    struct Point
    {
        public float S, Y, Z, Lift;
        public Vector3 Faces;
        public byte Kind;
    }

    Point[] skin = [], small = [];
    int rows, round;

    // A blade: how far out and how far back each of its points is, how far across it, and how thick there.
    (float Out, float Back, float Across, float Thick)[] fin = [], fluke = [];

    void MakeSurface()
    {
        float k = length / 158;
        (rows, round) = ((int)(300 * k) + 50, (int)(205 * k * stout) + 44);
        skin = new Point[rows * round];
        for (int i = 0; i < rows; i++)
        {
            float s = (float)i / (rows - 1), w = stout * Of(Wide, s), u = stout * Of(Tall, s), d = stout * Of(Deep, s), sw = stout * Slope(Wide, s), su = stout * Slope(Tall, s), sd = stout * Slope(Deep, s);
            // Above this she is dark and under it pale: it climbs behind her fins, and is gone by her tail.
            float line = -0.16f + 0.10f * MathF.Sin(s * 9.5f - 0.6f) - 0.95f * MathF.Pow(Math.Clamp((s - 0.50f) / 0.34f, 0, 1), 1.4f);
            for (int j = 0; j < round; j++)
            {
                float a = -MathF.PI + 2 * MathF.PI * j / round;
                (float sin, float cos) = MathF.SinCos(a);
                float ny = cos / MathF.Max(w, 1e-3f), nz = sin / MathF.Max(sin > 0 ? u : d, 1e-3f), l = MathF.Sqrt(ny * ny + nz * nz);
                float back = Math.Clamp(MathF.Abs(cos) * sw + MathF.Abs(sin) * (sin > 0 ? su : sd), -0.9f, 0.9f);
                float lift = sin < -0.18f && s is > 0.02f and < 0.50f ? 0.45f * MathF.Sin(a * 23) : 0; // the pleats of her throat
                byte kind = sin > line + 0.05f * MathF.Sin(s * 71 + a * 3) * MathF.Sin(a * 9 + s * 23) ? Dark : Pale;
                if (MathF.Abs(sin - (-0.10f - 0.55f * Math.Clamp(s - 0.13f, 0, 1))) < 0.055f && s < 0.185f) (kind, lift) = (Mouth, 0);
                if (MathF.Abs(MathF.Sin(s * 95)) > 0.86f && MathF.Abs(sin - 0.55f) < 0.07f && s is > 0.015f and < 0.12f) lift += 1; // the knobs on her head
                float off = MathF.Abs(MathF.Abs(a - MathF.PI / 2) - 0.10f);
                if (off < 0.05f && s is > 0.02f and < 0.15f) lift += 0.9f;                                                      // a ridge up her snout,
                if (off < 0.07f && MathF.Abs(s - 0.165f) < 0.014f) lift -= 2;                                                  // and her two blowholes
                skin[i * round + j] = new Point
                {
                    S = s, Y = w * Bent(cos, 0.92f), Z = (sin > 0 ? u : d) * Bent(sin, 0.94f), Lift = lift, Kind = kind, Faces = Vector3.Normalize(new Vector3(-back, ny / l, nz / l)),
                };
            }
        }
        var more = new List<Point>();
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = -3; i <= 3; i++)
                for (int j = -3; j <= 3; j++)
                {
                    (float q, float v) = (i / 3f, j / 3f);
                    if (q * q + v * v >= 1.1f) continue;
                    float s = 0.172f + q * 0.008f;
                    more.Add(new Point { S = s, Y = stout * Of(Wide, s) * 1.02f * side, Z = v * 0.008f, Lift = q < -0.2f && v > 0.1f ? 7 : 0, Kind = Eye, Faces = new Vector3(0, side, 0) });
                }
            int n = (int)(26 * k) + 8, m = (int)(18 * k) + 6;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    (float q, float v) = ((float)i / (n - 1), (float)j / (m - 1));
                    float s = 0.625f + q * 0.085f + v * 0.045f * (1 - q);
                    more.Add(new Point { S = s, Y = 0.004f * side, Z = stout * Of(Tall, s) + v * 0.040f * stout * MathF.Pow(MathF.Max(0, MathF.Sin(Math.Min(q * 1.25f, 1) * MathF.PI)), 0.8f), Kind = Dark, Faces = Vector3.Normalize(new Vector3(-0.3f, 0.85f * side, 0.4f)) });
                }
        }
        small = [.. more];
        fin = Blade(FinShape, 0.34f, k, knobs: true);
        fluke = Blade(FlukeShape, 0.20f, k, knobs: false);
    }

    static float Bent(float v, float power) => MathF.Sign(v) * MathF.Pow(MathF.Abs(v), power);

    static (float, float, float, float)[] Blade((float Out, float Front, float Rear)[] shape, float reach, float k, bool knobs)
    {
        int n = (int)(reach * 190 * k) + 22, m = (int)(32 * k) + 10;
        var points = new (float, float, float, float)[n * m];
        float[] at = [.. shape.Select(p => p.Out)], front = [.. shape.Select(p => p.Front)], rear = [.. shape.Select(p => p.Rear)];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
            {
                float o = (float)i / (n - 1), c = (float)j / (m - 1), a = Between(at, front, o), b = Between(at, rear, o), back = a + (b - a) * c;
                if (knobs && c < 0.12f && o > 0.1f) back += 0.0035f * MathF.Sin(o * 40);
                points[i * m + j] = (o, back, c, 0.012f * MathF.Sqrt(c) * (1 - c) * 2.2f * (1 - 0.72f * o));
            }
        return points;
    }

    void PaintBody(ReadOnlySpan<Vector3> spine, float glow)
    {
        for (int i = 0; i < rows; i++)
        {
            At(spine, skin[i * round].S, out Vector3 p, out Vector3 f, out Vector3 a, out Vector3 b);
            (Vector3 al, Vector3 bl) = (a * length, b * length);
            for (int j = 0; j < round; j++)
            {
                ref readonly Point q = ref skin[i * round + j];
                Put(p + al * q.Y + bl * q.Z, f * q.Faces.X + a * q.Faces.Y + b * q.Faces.Z, q.Kind, q.Lift, glow);
            }
        }
        foreach (ref readonly Point q in small.AsSpan())
        {
            At(spine, q.S, out Vector3 p, out Vector3 f, out Vector3 a, out Vector3 b);
            Put(p + a * (q.Y * length) + b * (q.Z * length), f * q.Faces.X + a * q.Faces.Y + b * q.Faces.Z, q.Kind, q.Lift, glow);
        }
    }

    // Her long fins, from low on her sides: out, back and down, and they row slowly.
    void PaintFins(ReadOnlySpan<Vector3> spine, float glow, float t, float spread, float hang)
    {
        At(spine, 0.255f, out Vector3 p, out Vector3 f, out Vector3 a, out Vector3 b);
        float reach = 0.325f * length;
        for (int side = -1; side <= 1; side += 2)
        {
            float row = 0.22f * MathF.Sin(t * 1.1f + (side > 0 ? 0.4f : 0)), down = 0.42f - 0.62f * (spread - 1) + row + hang, swept = 0.62f - 0.42f * (spread - 1);
            Vector3 level = a * (side * MathF.Cos(down)) - b * MathF.Sin(down);
            Vector3 outward = level * MathF.Cos(swept) - f * MathF.Sin(swept), onward = f * MathF.Cos(swept) + level * MathF.Sin(swept), top = Vector3.Normalize(Vector3.Cross(onward, outward));
            if (Vector3.Dot(top, b) < 0) top = -top;
            Vector3 root = p + a * (side * 0.080f * stout * length) - b * (0.040f * stout * length);
            foreach ((float o, float back, float c, float thick) in fin)
            {
                Vector3 at = root + outward * (o * reach) - onward * (back * stout * length) - b * (0.10f * o * o * reach * (1 + 2 * row)), edge = onward * (0.5f * (1 - 2 * c));
                float lift = c < 0.10f ? 0.9f : MathF.Abs(c - 0.45f) < 0.05f && o < 0.8f ? -0.5f : 0;
                Put(at + top * (thick * length), top + edge, Dark, lift, glow);
                Put(at - top * (thick * length), edge - top, Pale, lift, glow);
            }
        }
    }

    void PaintFlukes(ReadOnlySpan<Vector3> spine, float glow, float beat)
    {
        At(spine, 0.985f, out Vector3 p, out Vector3 f, out Vector3 a, out Vector3 b);
        (float sin, float cos) = MathF.SinCos(beat);
        Vector3 on = f * cos + b * sin, up = b * cos - f * sin;
        for (int side = -1; side <= 1; side += 2)
            foreach ((float o, float back, float c, float thick) in fluke)
            {
                Vector3 at = p + a * (side * o * 0.172f * stout * length) - on * (back * length) - up * (0.028f * length * o * o), edge = on * (0.4f * (1 - 2 * c)) + a * (side * 0.25f * o);
                float lift = c < 0.10f ? 0.8f : MathF.Abs(c - 0.5f) < 0.04f ? -0.5f : 0;
                Put(at + up * (thick * length * 0.9f), up + edge, Dark, lift, glow);
                Put(at - up * (thick * length * 0.9f), edge - up, Pale, lift, glow);
            }
    }

    // The stars in her skin: on her back, thicker toward her tail. How far along her and round her each is, and how bright.
    (float S, float Sin, float Cos, float Bright)[] specks = [];

    static readonly uint[] SpeckTones = Tones("#62a4e2", "#a4d8f6", "#ecfbff");

    // Laid on her picture once it is made: one is seen where nothing of her is nearer.
    void PaintStars(ReadOnlySpan<Vector3> spine, float t)
    {
        if (specks.Length == 0)
        {
            var chance = new Engine.Mulberry32(0x57A5);
            specks = [.. Enumerable.Range(0, (int)(150 * length / 172)).Select(_ =>
            {
                float s = 0.10f + 0.86f * (float)Math.Sqrt(chance.Between(0.0, 1.0)), a = (float)chance.Between(0.12, 0.88) * MathF.PI;
                return (s, MathF.Sin(a), MathF.Cos(a), (float)Math.Pow(chance.Between(0.0, 1.0), 2.2));
            })];
        }
        Span<uint> pixels = Picture.Edit();
        for (int i = 0; i < specks.Length; i++)
        {
            (float s, float sin, float cos, float bright) = specks[i];
            At(spine, s, out Vector3 p, out _, out Vector3 a, out Vector3 b);
            Vector3 at = p + a * (stout * Of(Wide, s) * cos * length) + b * (stout * Of(Tall, s) * sin * length);
            int x = (int)MathF.Round(at.X) - Left, y = (int)MathF.Round(at.Y * Flat - at.Z * Up) - Top;
            if (x < 1 || y < 1 || x >= wide - 1 || y >= high - 1) continue;
            int here = y * wide + x;
            if (kinds[here] is Nothing or Eye || Vector3.Dot(a * cos + b * sin, View) < 0.18f || Vector3.Dot(at, View) < near[here] - 2) continue;
            float k = bright * (0.7f + 0.3f * MathF.Sin(t * 1.6f + i * 2.4f));
            pixels[here] = SpeckTones[k > 0.55f ? 2 : k > 0.16f ? 1 : 0];
        }
    }
}
