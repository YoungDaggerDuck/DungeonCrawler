// What only a raven captain does, as a frame shows it (decision 0264; Scene.Rooks.cs is the hub, Game.Sim's States/Blink.cs says what happens): gone in a burst of feathers, which gather again behind somebody, and there he is; and the fan of them he flings out of his cloak. All of it is small quills, as the
// Stranger has them (QuillArt.cs): by the moment alone, but for the ones that come down afterwards (Scene.Dare.cs, Plumes).

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How many gather round him as he goes and as he comes, and from how far off, in art pixels.
    const int Gathers = 14;
    const double GathersFrom = 21;

    void GoneInFeathers(Mob mob, double fromX, double fromY, double clock)
    {
        Plumes(fromX, fromY - 14, 16, 120, 66);
        Temple.Dust.Burst(fromX, fromY + mob.Body.HalfH - 6, 12, 64, 54, 0.45, RookFeathers, 2, 5);
    }

    // As he goes they spin up round him; then they come in from all round to where he will stand, which is what one has to look for; and he is there.
    void AddFeathered(Mob mob, double t)
    {
        double x = mob.Body.X, feet = mob.Body.Y + mob.Body.HalfH;
        bool comes = t >= Blink.Goes;
        double u = comes ? (t - Blink.Goes) / (Blink.There - Blink.Goes) : t / Blink.Goes;
        if (u is < 0 or > 1) return;
        for (int k = 0; k < Gathers; k++)
        {
            double at = k * 2.39996 + (comes ? 5.5 : 9) * u, wide = comes ? GathersFrom * (1 - u) * (1 - u) + 3 : 5 + 9 * u, high = 3 + 22.0 * k / Gathers;
            if (!comes && k > Gathers * 1.5 * u) continue;
            double px = x + wide * Math.Cos(at), py = feet + 0.5 * wide * Math.Sin(at);
            PixelCanvas quill = comes ? art.DarkQuill((int)Math.Round((at + Math.PI * 0.72) / Math.Tau * QuillArt.Turns) & QuillArt.Turns - 1) : art.SmallQuill((int)(at * 1.7) & 3);
            Movers.Add(new Mover { Picture = quill, Glow = art.Tinted(quill, ColdSparks[1], 0.10), OriginX = quill.Width / 2, OriginY = quill.Height / 2, X = px, Y = py, H = high, Order = 4, Id = mob.Id * 32 + k });
        }
        if (comes) Temple.Burning.Add(new TempleView.Laid(art.Warn.Ring(9), x, feet - 1, 0.35 + 0.5 * u));
    }

    // One of his feathers on its way: a quill, its point foremost, with a pale line of air after it.
    void AddFeatherShot(Shot shot, double x, double y)
    {
        int way = (int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) / Math.Tau * QuillArt.Turns) & QuillArt.Turns - 1;
        PixelCanvas quill = art.DarkQuill(way);
        Movers.Add(new Mover { Picture = quill, Glow = art.Tinted(quill, ColdSparks[1], 0.16), OriginX = QuillArt.Side / 2, OriginY = QuillArt.Side / 2, X = x, Y = y, H = 9, Order = 5, Id = shot.Id, ShadowWidth = 6 });
        for (int k = 1; k <= 3; k++) Temple.Lights.Add(new TempleView.Point(Math.Round(x - shot.DirX * (6 + 3.0 * k)), Math.Round(y - 9 - shot.DirY * (6 + 3.0 * k)), RookFeathers[1], 0.55 - 0.15 * k, 1));
    }
}
