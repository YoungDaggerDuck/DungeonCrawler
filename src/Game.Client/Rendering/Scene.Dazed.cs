// Who is dazed (decision 0171): one that was making ready to strike and has been struck with something heavy, and has forgotten what it was about to do. Three stars go round over its head for as long as that lasts, by the clock. Scene.cs is the hub.

using Engine.Graphics;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>Stars over its head, `high` art pixels over its feet, going round a ring so broad.</summary>
    void Stars(Mob mob, double x, double feet, double clock, double high, double broad)
    {
        if (!mob.Alive || !mob.Dazed) return;
        for (int i = 0; i < 3; i++)
        {
            double at = clock * 5.2 + mob.Id + i * 2 * Math.PI / 3, near = Math.Sin(at);
            PixelCanvas star = art.DazeStar(near > -0.2);
            Movers.Add(new Mover { Picture = star, Glow = star, OriginX = star.Width / 2, OriginY = star.Height / 2, X = x + Math.Cos(at) * broad, Y = feet, H = high - near * broad * 0.36, Depth = feet + (near > 0 ? 2 : -2), Order = StrewnOrder, Id = mob.Id * 4 + i });
        }
    }
}
