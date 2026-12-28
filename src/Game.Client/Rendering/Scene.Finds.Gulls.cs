// The gulls a whistle has called (decision 0168; Scene.Finds.cs is the hub; when each strikes and whom is Game.Sim's, Shore.Calls.cs): each comes in from out of sight and high up, by turns out of the west and out of the east, folds its wings, falls on what it was sent at, and beats its way up and off on the other side. Its shadow runs along the ground to meet it.
// Its whole way is worked out from how many ticks it is before or after it strikes.

using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] GullFeathers = [Rgba.Hex("#ffffff"), Rgba.Hex("#e6ebf0"), Rgba.Hex("#a9b5c2")];

    void AddDives(GameSession session, double between)
    {
        IReadOnlyList<GullDive> dives = session.Shore.InTheAir;
        for (int k = 0; k < dives.Count; k++)
        {
            GullDive g = dives[k];
            double t = g.In - between;
            if (t > Sim.Shore.GullsIn) continue;
            (double x, double y, double h) = Dive(g, t);
            (double nx, double ny, _) = Dive(g, t - 1);
            // Out of the sky with its wings held out, folded for the fall; then it beats hard.
            int beat = t > 26 ? GullArt.Glides : t > 0 ? 4 : (int)(-t * 0.42) % GullArt.Beats;
            Flies(x, y, h, GullArt.WayOf(nx - x, (ny - y) * 1.6), beat, 3_500_010 + k);
        }
    }

    // Where one of them is so many ticks before it strikes, or after: over which place, and how high.
    static (double X, double Y, double H) Dive(GullDive g, double t)
    {
        if (t >= 0)
        {
            double u = t / Sim.Shore.GullsIn;
            return (g.X - g.Way * 210 * Math.Pow(u, 1.12), g.Y - 34 * u, 5 + 122 * Math.Pow(u, 1.45));
        }
        double v = -t / Sim.Shore.GullLeaves;
        return (g.X + g.Way * 230 * Math.Pow(v, 1.15), g.Y - 40 * v, 5 + 132 * Math.Pow(v, 1.25));
    }

    /// <summary>A gull on the wing over a place, so high, with its shadow on the ground under it.</summary>
    void Flies(double x, double y, double h, int way, int beat, int id)
    {
        Picture bird = art.Gulls.OnWing(way, beat);
        (PixelCanvas shade, int sx, int sy) = art.Gulls.Shadow(way, beat);
        (int cx, int cy) = BirdArt.CastAt(h);
        Movers.Add(new Mover { Picture = bird.Colour, OriginX = bird.OriginX, OriginY = bird.OriginY, X = x, Y = y, H = h, Depth = h > 16 ? double.MaxValue : y + 1, Order = 5, Id = id, Cast = shade, CastX = cx - sx, CastY = cy - sy });
    }
}
