// What flies about when stone breaks (decision 0122): small squares of one tone each, thrown up from a place, that fall, lie a moment and are gone. The client's alone: it decides nothing and is neither saved nor hashed, and it
// draws its chances from a source of its own. It moves by the game's clock, so it stops while the game is paused, and it is held in an array of a set size, so a frame makes nothing new. TempleView holds it.

using Engine;
using Engine.Graphics;

namespace Game.Rendering;

public sealed class Dust
{
    /// <summary>One piece: its place on the ground, its height over it, and its speed, in art pixels and seconds.</summary>
    public struct Speck
    {
        public double X, Y, H, VX, VY, VH, Age, Lasts;
        public Rgba Colour;
        public int Size;

        /// <summary>How fast it falls; under nothing, it rises and drifts.</summary>
        public double Weight;

        /// <summary>True for one that shines of itself, whatever light there is.</summary>
        public bool Shines;
    }

    /// <summary>The most at once: a new one takes the place of the oldest.</summary>
    public const int Most = 420;

    readonly Speck[] all = new Speck[Most];
    readonly Mulberry32 chance = new(0xD057);
    int next;
    double last = double.NaN;

    /// <summary>How many are in the air or lie where they fell.</summary>
    public int Count { get; private set; }

    public ReadOnlySpan<Speck> All => all;

    public void Add(in Speck speck)
    {
        all[next] = speck;
        next = (next + 1) % Most;
    }

    double Between(double a, double b) => a + (b - a) * chance.Between(0.0, 1.0);

    /// <summary>Pieces thrown up and out from a place: how many, how fast, how high, for how long, in which tones.</summary>
    public void Burst(double x, double y, int many, double fast, double up, double lasts, Rgba[] tones, int big = 2, double from = 0, bool shines = false)
    {
        for (int i = 0; i < many; i++)
        {
            // A way out without an angle: a place in a square, brought to one length.
            double dx = Between(-1, 1), dy = Between(-1, 1), far = Math.Max(0.15, Math.Sqrt(dx * dx + dy * dy)), speed = fast * Between(0.35, 1);
            (dx, dy) = (dx / far, dy / far);
            Add(new Speck
            {
                X = x + dx * from, Y = y + dy * from * 0.8, H = Between(0, 5), VX = dx * speed, VY = dy * speed * 0.7, VH = up * Between(0.4, 1), Lasts = lasts * Between(0.6, 1.1),
                Colour = tones[chance.Below(tones.Length)], Size = chance.Below(3) == 0 ? big : 1, Weight = 260, Shines = shines,
            });
        }
    }

    /// <summary>A ring of dust rolling out along the ground from a square place.</summary>
    public void Puff(double x, double y, double reach, Rgba[] tones, double lasts = 0.5)
    {
        const int many = 44;
        for (int i = 0; i < many; i++)
        {
            // Round the edge of a square, so that what falls on a tile sends its dust out as one.
            double along = i / (double)many * 4, side = Math.Floor(along), t = (along - side) * 2 - 1;
            (double dx, double dy) = side switch { 0 => (t, -1.0), 1 => (1.0, t), 2 => (-t, 1.0), _ => (-1.0, -t) };
            double fast = reach / lasts * Between(1.3, 1.9);
            Add(new Speck { X = x + dx * 7, Y = y + dy * 6, H = Between(0, 2), VX = dx * fast, VY = dy * fast * 0.8, VH = Between(4, 16), Lasts = lasts * Between(0.7, 1.1), Colour = tones[chance.Below(tones.Length)], Size = 1 + chance.Below(2), Weight = 30 });
        }
    }

    /// <summary>A little dust pushed out low over the ground, every way and unevenly, as something small comes down on it.</summary>
    public void Settle(double x, double y, double reach, Rgba[] tones, double lasts = 0.4)
    {
        for (int i = 0; i < 16; i++)
        {
            double dx = Between(-1, 1), dy = Between(-1, 1), far = Math.Max(0.2, Math.Sqrt(dx * dx + dy * dy)), fast = reach / lasts * Between(0.4, 1.5);
            (dx, dy) = (dx / far, dy / far);
            Add(new Speck
            {
                X = x + dx * Between(3, 8), Y = y + dy * Between(2, 5), H = Between(0, 2), VX = dx * fast, VY = dy * fast * 0.6, VH = Between(4, 22), Lasts = lasts * Between(0.5, 1.1),
                Colour = tones[chance.Below(tones.Length)], Size = chance.Below(3) == 0 ? 2 : 1, Weight = 60,
            });
        }
    }

    /// <summary>A spark where a blow lands: a cross of light, there for a blink.</summary>
    public void Spark(double x, double y, double h)
    {
        for (int k = -6; k <= 6; k++)
            foreach ((int i, int j) in Math.Abs(k) > 2 ? [(k, 0), (0, k)] : (ReadOnlySpan<(int, int)>)[(k, 0), (0, k), (k, k), (k, -k)])
                Add(new Speck { X = x + i, Y = y, H = h + j, Lasts = 0.085, Colour = new Rgba(255, 250, 220), Size = 1, Weight = 0, Shines = true });
    }

    /// <summary>One piece of light on its way from a place to another, there as it ends.</summary>
    public void Draw(double x, double y, double h, double toX, double toY, double toH, double lasts, Rgba tone)
    {
        double long_ = lasts * Between(0.8, 1.2), jx = Between(-7, 7), jy = Between(-4, 4);
        Add(new Speck { X = x + jx, Y = y + jy, H = h, VX = (toX - x - jx) / long_, VY = (toY - y - jy) / long_, VH = (toH - h) / long_, Lasts = long_, Colour = tone, Size = 1 + chance.Below(2), Weight = 0, Shines = true });
    }

    /// <summary>A petal coming down somewhere in a box round a place.</summary>
    public void Petal(double x, double y, double wide, double high, Rgba tone) =>
        Add(new Speck { X = x + Between(-wide, wide), Y = y + Between(-high, high), H = Between(50, 110), VX = Between(-7, 7), VH = -Between(16, 26), Lasts = Between(3.4, 5), Colour = tone, Size = 2, Weight = 0, Shines = true });

    /// <summary>Moves everything on to a time of the game's clock.</summary>
    public void Frame(double clock)
    {
        double dt = double.IsNaN(last) ? 0 : Math.Clamp(clock - last, 0, 0.1);
        last = clock;
        Count = 0;
        for (int i = 0; i < all.Length; i++)
        {
            ref Speck speck = ref all[i];
            if (speck.Age >= speck.Lasts) continue;
            speck.Age += dt;
            speck.X += speck.VX * dt;
            speck.Y += speck.VY * dt;
            speck.H += speck.VH * dt;
            if (speck.Weight > 0) speck.VH -= speck.Weight * dt;
            if (speck.H <= 0 && speck.VH < 0)
            {
                // Down: it bounces once, a little, and lies.
                (speck.H, speck.VH) = (0, speck.VH < -60 ? -speck.VH * 0.3 : 0);
                (speck.VX, speck.VY) = (speck.VX * 0.35, speck.VY * 0.35);
            }
            if (speck.Age < speck.Lasts) Count++;
        }
    }
}
