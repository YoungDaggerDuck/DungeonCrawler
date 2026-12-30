// The past in the light of the lantern of yesterday (WorldRenderer.cs is the hub; PastView.cs; decision 0227): the hall as it was is drawn as any world is, by a renderer of its own into a picture of its own; and of that only what lies in the light is laid over the world as it is, an art pixel's row at a time, so that its edge is as rough as one likes and wholly there or not. Along the edge runs a line of
// gold, and sparks go off it.
//
// The light ends at the walls of the house: past them there is only what is.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    static readonly Rgba EdgeGold = Rgba.Hex("#f4d27a"), EdgeWhite = Rgba.Hex("#fff6cc"), EdgeDeep = Rgba.Hex("#b8783a");

    /// <summary>What is seen in that light, if a house of yesterday is near: the scene's.</summary>
    public PastView? Past { get; set; }

    WorldRenderer? past;
    Worlds.World? pastOf;
    GpuCanvas? pastCanvas;

    /// <summary>How many rows of the past were laid over the world in the last frame.</summary>
    public int PastRows { get; private set; }

    void DrawPast(in View view, double clock)
    {
        PastRows = 0;
        if (Past is not { Shows: true, World: { } then, House: { } house } p) return;
        int s = view.S, camX = view.CamX;
        double cx = view.MoverX(p.X) / (double)s, cy = view.MoverY(p.Y) / (double)s;
        if (cx + p.Reach + 6 < 0 || cy + p.Reach + 6 < 0 || (cx - p.Reach - 6) * s > view.Width || (cy - p.Reach - 6) * s > view.Height) return;
        WorldRenderer drawn = PastOf(then);
        if (pastCanvas == null || pastCanvas.Width != view.Width || pastCanvas.Height != view.Height)
        {
            pastCanvas?.Dispose();
            pastCanvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        }
        renderer.PushTarget(pastCanvas);
        pastCanvas.ResetState();
        renderer.Clear();
        drawn.Temple = Temple;
        drawn.Draw(view, clock, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(p.Movers), System.Runtime.InteropServices.CollectionsMarshal.AsSpan(p.Lights));
        renderer.PopTarget();

        renderer.Depth = DepthMode.Off;
        renderer.Blend = BlendMode.SourceOver;
        renderer.Alpha = 1;
        renderer.Tint = Rgba.White;
        // From where to where the round goes in each row of art pixels, and one row more at either end in which there is none of it.
        int middle = Num.FloorToInt(p.Y), high = Math.Min((int)(p.Reach * Flat) + 6, MostRows / 2 - 2), rows = 2 * high + 3;
        Span<(int From, int To)> spans = stackalloc (int, int)[rows];
        for (int k = 1; k < rows - 1; k++)
        {
            double dy = (middle - high + k - 0.5 - p.Y) / Flat, wide = Math.Sqrt(Math.Max(0, p.Reach * p.Reach - dy * dy)), west = Goes(-wide, dy), east = Goes(wide, dy);
            if (west + east > 0) spans[k] = ((int)Math.Round(p.X - west), (int)Math.Round(p.X + east));
        }
        for (int k = 1; k < rows - 1; k++)
        {
            (int u0, int u1) = spans[k];
            int row = middle - high + k - 1, top = row * s - view.CamY, tile = Num.FloorDiv(row + 8, TS) - house.Y;
            // Seen of it is what lies inside the walls of the hall, and of the room beside it.
            if (u1 <= u0 || top + s <= 0 || top >= view.Height || tile < 0 || row >= (house.Y + YesterdayPlan.High - 2) * TS) continue;
            // (South of the hall there is its door alone.)
            bool door = tile > YesterdayPlan.High - 3;
            int x0 = Math.Max(u0, (house.X + (door ? 10 : 0)) * TS), x1 = Math.Min(u1, (house.X + (door ? 15 : tile is >= 4 and <= 10 ? YesterdayPlan.Wide : 25)) * TS), from = Math.Max(0, x0 * s - camX), to = Math.Min(view.Width, x1 * s - camX);
            if (x1 <= x0 || to <= from) continue;
            renderer.DrawImage(pastCanvas, from, top, to - from, s, from, top, to - from, s);
            PastRows++;
            // Its edge is what of the round has none of it beside it, over it or under it: a line an art pixel broad, all the way round.
            (int a0, int a1) = spans[k - 1];
            (int b0, int b1) = spans[k + 1];
            bool ends = a1 <= a0 || b1 <= b0;
            int inWest = ends ? u1 : Math.Max(u0 + 1, Math.Max(a0, b0)), inEast = ends ? u1 : Math.Min(u1 - 1, Math.Min(a1, b1));
            for (int x = x0; x < Math.Min(x1, inWest); x++) Gold(x, top, row);
            for (int x = Math.Max(x0, Math.Max(inWest, inEast)); x < x1; x++) Gold(x, top, row);
        }

        // How far out it goes the way of a place on its round: the round itself, and slow waves along it.
        double Goes(double dx, double dy)
        {
            double turn = Math.Atan2(dy, dx), far = p.Reach + 2.4 * Math.Sin(3 * turn + clock * 0.7) + 1.7 * Math.Sin(5 * turn - clock * 0.9 + 1.3) + 1.2 * Math.Sin(9 * turn + clock * 1.6 + 4) + 0.8 * Math.Sin(16 * turn - clock * 2.1);
            double half = far * far - dy * dy;
            return half <= 0 ? -1 : Math.Sqrt(half);
        }

        void Gold(int x, int top, int row)
        {
            double lit = Hash.Hash2(x + (int)(clock * 9) * 31, row, 0x9E57);
            renderer.FillRect(x * s - camX, top, s, s, lit > 0.84 ? EdgeWhite : lit < 0.22 ? EdgeDeep : EdgeGold);
        }
    }

    /// <summary>How much lower than broad the round of the light is; and in how many rows of art pixels it may lie at the most.</summary>
    const double Flat = 0.94;
    const int MostRows = 256;

    // Paints of the past what is not painted yet, when all of the world as it is has been.
    bool PaintPastAhead(in View view, double movingX, double movingY) => Past is { World: { } then } && PastOf(then).PaintAhead(view, movingX, movingY);

    WorldRenderer PastOf(Worlds.World then)
    {
        if (past != null && pastOf == then) return past;
        past?.Dispose();
        (past, pastOf) = (new WorldRenderer(then, renderer, art), then);
        return past;
    }
}
