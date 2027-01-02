// What belongs to the spiders and is no creature (decision 0268): a web on the ground, as it is spun from its middle outward; a thread; the air a skater carries, when it is about somebody's head; and a ball of silk on its way. All of it is painted once, ahead of the first time it is wanted.
//
// A web is as a garden spider's is, seen from above and a little from before, and so less deep than broad: spokes, no two turned alike, and round them threads that hang in a little between one spoke and the next.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class WebArt
{
    /// <summary>In how many stages a web grows from nothing to all of it, and how many there are that differ; how far one reaches, in art pixels, and how deep it is for its width.</summary>
    public const int Stages = 10, Looks = 3, WebReach = 23;
    public const double Deep = 0.72;

    /// <summary>How far from its middle the skin of the bubble is that is about somebody's head, in art pixels.</summary>
    public const int BubbleReach = 10;

    static readonly Rgba[] silk = [Rgba.Hex("#8e90b8"), Rgba.Hex("#b6b8d6"), Rgba.Hex("#dcdcee"), Rgba.Hex("#ffffff")];

    readonly PixelCanvas[,] webs = new PixelCanvas[Looks, Stages + 1];

    public WebArt()
    {
        for (int look = 0; look < Looks; look++)
            for (int stage = 0; stage <= Stages; stage++) webs[look, stage] = PaintWeb(look, stage / (double)Stages);
        Bubble = PaintBubble();
        Ball = Sprites.Sprite(["..aab..", ".aacbb.", "aacbbcb", "acbbcbd", "bbbcbbd", ".bcbdd.", "..ddd.."], new Pal { { 'a', "#ffffff" }, { 'b', "#ecebf4" }, { 'c', "#c6c8e0" }, { 'd', "#9698bc" } });
    }

    /// <summary>A web, so far grown, from 0 to 1.</summary>
    public PixelCanvas Web(int look, double grown) => webs[look % Looks, Math.Clamp((int)Math.Round(grown * Stages), 0, Stages)];

    /// <summary>The bubble about somebody's head, its middle the middle of the picture: a skin, a crescent of light in it, and nothing between.</summary>
    public PixelCanvas Bubble { get; }

    readonly PixelCanvas?[] wets = new PixelCanvas?[17];

    /// <summary>The ground where it rains, so far about a place in art pixels: darker, in three flat steps from its edge in.</summary>
    public PixelCanvas Wet(double reach)
    {
        int k = Math.Clamp((int)Math.Round(reach / 4), 2, 16);
        return wets[k] ??= PaintWet(k * 4);
    }

    /// <summary>Every size of that, so that none is made in the frame that first wants it.</summary>
    public void MakeReady()
    {
        for (int k = 2; k < wets.Length; k++) Wet(k * 4);
    }

    static PixelCanvas PaintWet(int reach)
    {
        int high = (int)Math.Ceiling(reach * 0.82);
        var picture = new PixelCanvas(2 * reach + 1, 2 * high + 1);
        for (int y = -high; y <= high; y++)
            for (int x = -reach; x <= reach; x++)
            {
                double turn = Math.Atan2(y, x), edge = 1 + 0.05 * Math.Sin(turn * 5 + reach) + 0.04 * Math.Sin(turn * 9), far = Math.Sqrt(x * x / (double)(reach * reach) + y * y / (double)(high * high)) / edge;
                if (far < 1) picture.SetPixel(x + reach, y + high, new Rgba(14, 30, 58, (byte)(far < 0.74 ? 78 : far < 0.88 ? 52 : 26)));
            }
        return picture;
    }

    /// <summary>A ball of silk in the air.</summary>
    public PixelCanvas Ball { get; }

    static PixelCanvas PaintWeb(int look, double grown)
    {
        int deep = (int)Math.Ceiling(WebReach * Deep);
        var picture = new PixelCanvas(2 * WebReach + 3, 2 * deep + 3);
        if (grown <= 0) return picture;
        const int spokes = 9;
        Span<double> turns = stackalloc double[spokes], ends = stackalloc double[spokes];
        for (int k = 0; k < spokes; k++)
        {
            turns[k] = (k + 0.34 * (Hash.Hash2(look, k, 0x7EB1) - 0.5)) * 2 * Math.PI / spokes + look * 0.5;
            ends[k] = WebReach * (0.84 + 0.16 * Hash.Hash2(look, k, 0x7EB2));
        }
        (double X, double Y) At(double turn, double far) => (WebReach + 1 + Math.Cos(turn) * far, deep + 1 + Math.Sin(turn) * far * Deep);
        void Put(double x, double y, Rgba tone)
        {
            int px = (int)Math.Round(x), py = (int)Math.Round(y);
            if (px >= 0 && py >= 0 && px < picture.Width && py < picture.Height) picture.SetPixel(px, py, tone);
        }
        // The threads that go round, from the middle out: closer together there. Each hangs in between its two spokes.
        ReadOnlySpan<double> rounds = [0.17, 0.31, 0.47, 0.64, 0.82];
        for (int r = 0; r < rounds.Length; r++)
        {
            if (rounds[r] > grown) break;
            for (int k = 0; k < spokes; k++)
            {
                // (Here and there one is torn.)
                if (r > 1 && Hash.Hash2(look * 16 + r, k, 0x7EB3) < 0.13) continue;
                (double ax, double ay) = At(turns[k], ends[k] * rounds[r]);
                (double bx, double by) = At(turns[(k + 1) % spokes], ends[(k + 1) % spokes] * rounds[r]);
                double mx = (ax + bx) / 2, my = (ay + by) / 2, ix = mx + (WebReach + 1 - mx) * 0.17, iy = my + (deep + 1 - my) * 0.17;
                int steps = (int)(Math.Abs(bx - ax) + Math.Abs(by - ay)) + 2;
                for (int i = 0; i <= steps; i++)
                {
                    double u = i / (double)steps, v = 1 - u;
                    Put(v * v * ax + 2 * u * v * (2 * ix - mx) + u * u * bx, v * v * ay + 2 * u * v * (2 * iy - my) + u * u * by, silk[r % 2 == 0 ? 1 : 0]);
                }
            }
        }
        for (int k = 0; k < spokes; k++)
        {
            double to = ends[k] * Math.Min(1, grown * 1.15);
            for (double far = 0; far <= to; far += 0.5)
            {
                (double x, double y) = At(turns[k], far);
                Put(x, y, silk[far < 3 ? 3 : Math.Cos(turns[k] + 2.3) > 0.1 ? 2 : 1]);
            }
        }
        // Drops on it, where a few threads meet.
        for (int k = 0; k < 7 && grown > 0.9; k++)
        {
            int s = (int)(Hash.Hash2(look, k, 0x7EB4) * spokes), r = 1 + (int)(Hash.Hash2(look, k, 0x7EB5) * 4);
            (double x, double y) = At(turns[s], ends[s] * rounds[r]);
            Put(x, y, silk[3]);
        }
        return picture;
    }

    static PixelCanvas PaintBubble()
    {
        var picture = new PixelCanvas(2 * BubbleReach + 3, 2 * BubbleReach + 3);
        const int mid = BubbleReach + 1;
        for (int y = -mid; y <= mid; y++)
            for (int x = -mid; x <= mid; x++)
            {
                double far = Math.Sqrt(x * x + y * y) / (BubbleReach + 0.3);
                if (far > 1) continue;
                double turn = Math.Atan2(-y, x) * 180 / Math.PI;
                double Near(double at, double wide) => Math.Max(0, 1 - Math.Abs((turn - at + 540) % 360 - 180) / wide);
                Rgba? tone = null;
                if (far > 1 - 1.2 / BubbleReach)
                    tone = Near(135, 58) > 0.35 ? Rgba.Hex("#f4fdff") : Near(315, 46) > 0.3 ? Rgba.Hex("#f2d4f0") : Near(20, 42) > 0.3 ? Rgba.Hex("#a8e6f0") : Near(235, 42) > 0.3 ? Rgba.Hex("#b8a8f4") : Rgba.Hex("#78c4dc");
                else if (far is > 0.66 and < 0.80 && Near(136, 34) > 0.15) tone = Rgba.White;
                else if (far is > 0.66 and < 0.80 && Near(318, 18) > 0.1) tone = Rgba.Hex("#d8f4fa");
                if (tone is { } t) picture.SetPixel(mid + x, mid + y, t);
            }
        return picture;
    }
}
