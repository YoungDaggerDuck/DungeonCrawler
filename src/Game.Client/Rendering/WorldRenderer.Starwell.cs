// What a Starwell adds to the drawing of the world (decision 0125): its water, laid on the ground before any shadow falls on it, so the world's light falls on it as on the floor; and the same water once more after the light, as strongly
// at each pixel as it shines of itself, so that the lights in it are never dimmed. Both are StarPool's pictures; it paints them when it has moved, or when the view has. WorldRenderer.cs is the hub.

using Engine.Graphics;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    /// <summary>The Starwell to draw, and what lies in it. None in most places.</summary>
    public StarPool? Pool { get; set; }
    public PoolView? InPool { get; set; }

    (double Left, double Top, double Right, double Bottom) poolSeen;
    StarPool? poolPainted;
    int poolMoment;
    Func<double, double, Rgba>? waterLight;
    bool poolShown;

    void DrawPool(in View view, double clock)
    {
        poolShown = false;
        if (Pool is not { Ready: true } pool || InPool is not { } inside) return;
        double left = view.Left, top = view.Top, right = view.Right, bottom = view.Bottom;
        if (right <= pool.Left || bottom <= pool.Top || left >= pool.Left + pool.Wide || top >= pool.Top + pool.High) return;
        poolShown = true;
        // It is painted a little wider than the view (StarPool.Paint), so a view that has moved less than that shows nothing old.
        bool moved = Math.Abs(left - poolSeen.Left) > 6 || Math.Abs(top - poolSeen.Top) > 6 || Math.Abs(right - poolSeen.Right) > 6 || Math.Abs(bottom - poolSeen.Bottom) > 6;
        if (pool.Moment != poolMoment || moved || poolPainted != pool)
        {
            pool.Paint(inside, clock, left, top, right, bottom, waterLight ??= light.FloorAt);
            (poolSeen, poolPainted, poolMoment) = ((left, top, right, bottom), pool, pool.Moment);
        }
        renderer.DrawImage(pool.Under, view.SpeckX(pool.Left), view.SpeckY(pool.Top), pool.Wide * view.S, pool.High * view.S);
    }

    void DrawPoolLight(in View view)
    {
        if (poolShown && Pool is { } pool) renderer.DrawImage(pool.Over, view.SpeckX(pool.Left), view.SpeckY(pool.Top), pool.Wide * view.S, pool.High * view.S);
    }
}
