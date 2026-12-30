// The pools and springs near the player, and the open sea, drawn (decisions 0128 and 0162): each lies on the ground before any shadow falls on it, over what the terrain painter has there, and what shines in it (a flame, upside down) once more after the light. The pictures are
// OpenWater's; it is painted again when it has moved, or when the view has. Scene.Waters.cs finds them. WorldRenderer.cs is the hub.

using Engine.Graphics;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    /// <summary>The waters near the player that move. None where nobody says so.</summary>
    public List<OpenWater>? Waters { get; set; }

    // Where each was last painted for, and when: by its place in the list.
    readonly (OpenWater? Water, int Moment, double Left, double Top, double Right, double Bottom)[] waterSeen = new (OpenWater?, int, double, double, double, double)[Scene.WatersMost];

    // True if a tile's water is one of those, and so has its own light on it.
    bool Moves(int tx, int ty)
    {
        if (Waters == null) return false;
        foreach (OpenWater water in Waters)
            if (water.Ready && water.Holds(tx, ty)) return true;
        return false;
    }

    /// <summary>The open sea near the player (decision 0162, Rendering/Sea/OpenSea.cs). None where nobody says so.</summary>
    public OpenSea? Sea { get; set; }

    // The sea: one picture as large as the view, painted again when it has moved or the view has left it.
    void DrawSea(in View view, double clock, ReadOnlySpan<Mover> movers)
    {
        if (Sea is not { } sea) return;
        sea.Paint(clock, view.Left, view.Top, view.Right, view.Bottom, movers);
        if (sea.Any) renderer.DrawImage(sea.Under, view.SpeckX(sea.Left), view.SpeckY(sea.Top), sea.Wide * view.S, sea.High * view.S);
    }

    /// <summary>The water of the drowned room near the player (decision 0228, Rendering/Water/DrownedWater.cs), painted as the scene was made. None where nobody says so.</summary>
    public DrownedWater? Drowned { get; set; }

    void DrawWaters(in View view, double clock, ReadOnlySpan<Mover> movers)
    {
        DrawSea(view, clock, movers);
        if (Drowned is { } room) renderer.DrawImage(room.Under, view.SpeckX(room.Left), view.SpeckY(room.Top), DrownedWater.Across * view.S, DrownedWater.Down * view.S);
        if (Waters == null) return;
        for (int k = 0; k < Math.Min(Waters.Count, waterSeen.Length); k++)
        {
            OpenWater water = Waters[k];
            if (!InSight(water, view)) continue;
            ref var seen = ref waterSeen[k];
            // It is painted a little wider than the view (OpenWater.Paint), so a view that has moved less than that shows nothing old.
            bool moved = Math.Abs(view.Left - seen.Left) > 6 || Math.Abs(view.Top - seen.Top) > 6 || Math.Abs(view.Right - seen.Right) > 6 || Math.Abs(view.Bottom - seen.Bottom) > 6;
            if (seen.Water != water || seen.Moment != water.Surface!.Moment || moved)
            {
                water.Paint(clock, view.Left, view.Top, view.Right, view.Bottom, movers);
                seen = (water, water.Surface!.Moment, view.Left, view.Top, view.Right, view.Bottom);
            }
            renderer.DrawImage(water.Under, view.SpeckX(water.Left), view.SpeckY(water.Top), water.Wide * view.S, water.High * view.S);
        }
    }

    void DrawWatersLight(in View view)
    {
        if (Waters == null) return;
        for (int k = 0; k < Math.Min(Waters.Count, waterSeen.Length); k++)
            if (InSight(Waters[k], view) && Waters[k].Shines) renderer.DrawImage(Waters[k].Over, view.SpeckX(Waters[k].Left), view.SpeckY(Waters[k].Top), Waters[k].Wide * view.S, Waters[k].High * view.S);
    }

    static bool InSight(OpenWater water, in View view) =>
        water.Ready && view.Right > water.Left && view.Bottom > water.Top && view.Left < water.Left + water.Wide && view.Top < water.Top + water.High;
}
