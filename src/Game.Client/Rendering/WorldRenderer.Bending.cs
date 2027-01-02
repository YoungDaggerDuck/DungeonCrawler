// What grows, bent by the wind (Breeze.cs) and by whoever walks through it (Life/Rustling.cs), a row of its picture at a time (decision 0192; WorldRenderer.cs is the hub). A row goes aside by whole art pixels, so the picture keeps every pixel it has; rows that go equally far are drawn as one piece, so a plant is two or
// three pieces where it was one.

using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Life;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    /// <summary>What is pushed aside by whoever walks (null: nobody pushes anything); the scene's, as its waters are.</summary>
    public Rustling? Rustling { get; set; }

    /// <summary>How much wind there is where the sky is open: 1, or 0 to hold every plant still (Look.Wind).</summary>
    public float Wind { get; init; } = Look.Wind;

    /// <summary>Whom fire poppies turn their heads after, where they stand (null: nobody); the scene's player. How far off they notice, in art pixels, and how far a head goes.</summary>
    public (double X, double Y)? Watched { get; set; }
    public const double WatchedFrom = 7.5 * World.TS, Turns = 3.4;

    // How far a poppy's head leans toward them: the nearer the more, and not at all right before or behind it.
    double Leans(int x, int y)
    {
        if (Watched is not { } who) return 0;
        double dx = who.X - (x + 0.5) * World.TS, dy = who.Y - (y + 0.8) * World.TS, far = Math.Sqrt(dx * dx + dy * dy);
        return far >= WatchedFrom ? 0 : Turns * Math.Min(1, 1.6 * (1 - far / WatchedFrom)) * dx / Math.Max(10, far);
    }

    /// <summary>How many plants were drawn bent in the last frame.</summary>
    public int Bent { get; private set; }

    // How far the top of a plant is bent just now, in art pixels: nothing if no row of it moves.
    float BendOf(in StandingTile plant, Pliant ply, double clock)
    {
        float bend = Rustling == null ? 0 : Rustling.BendOf(plant.X, plant.Y) * ply.Give;
        if (Wind > 0 && ply.Wind > 0 && Breeze.Over(world.GetTile(TileLayer.Ground, plant.X, plant.Y)) is > 0 and var over) bend += Wind * over * ply.Wind * Breeze.At(plant.X, plant.Y, clock);
        if (Wind > 0 && ply.Wind > 0 && world.GetTile(TileLayer.Ground, plant.X, plant.Y) == Tiles.Threadsoil) bend += Wind * ply.Wind * Breeze.Deep(plant.X, plant.Y, clock);
        if (plant.Kind == Tiles.FirePoppy) bend += (float)Leans(plant.X, plant.Y);
        return Math.Abs(bend) < 0.5f ? 0 : bend;
    }

    void DrawBent(PixelCanvas picture, in Standing item, int s)
    {
        Bent++;
        int high = Math.Min(picture.Height, Math.Max(item.Sh, item.Picture.Height)), from = 0, aside = item.Ply!.Aside(0, item.Bend);
        for (int row = 1; row <= high; row++)
        {
            int next = row == high ? int.MinValue : item.Ply.Aside(row, item.Bend);
            if (next == aside) continue;
            renderer.DrawImage(picture, 0, from, picture.Width, row - from, item.Dx + aside * s, item.Dy + from * s, picture.Width * s, (row - from) * s);
            (from, aside) = (row, next);
        }
    }
}
