// The fish of a pool (OpenWater.cs is the hub; decision 0128): a few small ones that go from place to place over its bottom, each in its own time, with their shade on the bottom under them. Now and then one comes up and touches the surface, and
// the water does the rest. They are the client's, by a chance of their own; nothing asks them anything.

using System.Numerics;
using Engine;
using Engine.Graphics;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    struct One
    {
        public double X, Y, ToX, ToY, Vx, Vy, Rests, Nose;
        public byte Coat;
    }

    One[] fish = [];
    Mulberry32 chance = new(0xF15);
    double swamTo = double.NaN;

    static readonly string[][] Shapes = [["a..bbb...", "aabbbbbc.", "aabccccbe", "a..dddd.."], ["...bbb...", "aabbbbbc.", "aabccccbe", "aa.dddd.."], [".a.bbb...", "aabbbbbc.", ".abccccbe", ".a.dddd.."]];

    // Gold ones and grey ones: fin, back, side, belly, eye.
    static readonly Vector4[][] Coats =
    [
        [Tone("#f08a3a"), Tone("#ff9e44"), Tone("#ffe2a0"), Tone("#c4502c"), Tone("#5a2a2a")],
        [Tone("#7c94a4"), Tone("#8aa6b4"), Tone("#dcecec"), Tone("#54707e"), Tone("#1e2c38")],
    ];

    static Vector4 Tone(string hex) => Wide4(Rgba.Hex(hex));

    void Stock()
    {
        if (look.FishOneTo == 0) return;
        chance = new Mulberry32(Hash.Bits(TileX, TileY, 0xF15));
        var put = new List<One>();
        for (int k = 0; k < Math.Clamp(Tiled / look.FishOneTo, 0, 9); k++)
            if (Somewhere() is { } at) put.Add(new One { X = at.X, Y = at.Y, ToX = at.X, ToY = at.Y, Rests = chance.Between(0.0, 3.0), Nose = chance.Between(4.0, 14.0), Coat = (byte)(chance.Below(5) < 3 ? 0 : 1) });
        fish = [.. put];
    }

    // A place well out in it, if a few tries find one.
    (double X, double Y)? Somewhere()
    {
        for (int k = 0; k < 24; k++)
        {
            double x = Left + chance.Between(0.0, 1.0) * Wide, y = Top + chance.Between(0.0, 1.0) * High;
            if (Out(x, y) > 9) return (x, y);
        }
        return null;
    }

    // Each goes to where it is going, fast at first and slower as it comes there, rests a little and goes on; it turns back from the shore.
    void Swim(float t)
    {
        double dt = double.IsNaN(swamTo) || t - swamTo is < 0 or > 0.5 ? 0 : t - swamTo;
        swamTo = t;
        SwimKoi(dt, t);
        SwimLights(dt, t);
        for (int k = 0; k < fish.Length; k++)
        {
            ref One f = ref fish[k];
            double dx = f.ToX - f.X, dy = f.ToY - f.Y, d = Math.Sqrt(dx * dx + dy * dy);
            if (d < 5 || Out(f.X + f.Vx * 0.4, f.Y + f.Vy * 0.4) < 6)
            {
                f.Rests -= dt;
                if (f.Rests <= 0 && Somewhere() is { } next) (f.ToX, f.ToY, f.Rests) = (next.X, next.Y, chance.Between(0.4, 3.5));
                (dx, dy, d) = (0, 0, 1);
            }
            double pull = Math.Min(1, dt * 1.6);
            f.Vx += (dx / d * 22 - f.Vx) * pull;
            f.Vy += (dy / d * 13 - f.Vy) * pull;
            double x = f.X + f.Vx * dt, y = f.Y + f.Vy * dt;
            if (Out(x, y) > 4) (f.X, f.Y) = (x, y);
            f.Nose -= dt;
            if (f.Nose <= 0 && dt > 0)
            {
                f.Nose = chance.Between(6.0, 18.0);
                Surface?.Drop(t, f.X, f.Y, 0.55, 3);
            }
            Draw(f, t, k);
        }
    }

    void Draw(in One f, float t, int k)
    {
        double speed = Math.Abs(f.Vx) + Math.Abs(f.Vy);
        string[] rows = Shapes[(int)(t * (2 + speed * 0.28) + k * 1.3) % Shapes.Length];
        Vector4[] coat = Coats[f.Coat];
        int x0 = (int)Math.Floor(f.X) - Left - 4, y0 = (int)Math.Floor(f.Y) - Top - 2;
        bool west = f.Vx < 0;
        for (int j = 0; j < rows.Length; j++)
            for (int i = 0; i < rows[j].Length; i++)
            {
                char c = rows[j][west ? rows[j].Length - 1 - i : i];
                if (c == '.') continue;
                int s = (y0 + j + 6) * Wide + x0 + i + 1;
                if (InView(x0 + i + 1, y0 + j + 6)) under[s] *= 0.88f;
                if (InView(x0 + i, y0 + j)) under[(y0 + j) * Wide + x0 + i] = coat[c - 'a'] * 0.92f;
            }
    }

    bool InView(int x, int y) => x >= ax && y >= ay && x < bx && y < by && water[y * Wide + x];
}
