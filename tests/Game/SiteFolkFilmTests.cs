// The sites that somebody lives in, in the window (milestone 29, decision 0215): each is come to and played as a player would, with keys alone (build/shots/sites/film/<scene>/). SANDBOX_FILM=1 for one to send; SANDBOX_SCENES=11,12 for those alone.

using Engine.Testing;
using Engine.Graphics;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SiteFolkFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void EachWithWhoeverLivesThere(Renderer2D renderer)
    {
        var v = new SiteFilmTests.Visit(renderer, 3);
        Hands h = v.H;
        GameSession s = v.Session;
        Film film = v.Film;
        h.Say("/time 17").For(0.2);
        if (v.Rolls("11"))
        {
            v.In("hermit");
            HermitState st = s.Hermit.State!;
            (int kx, int ky) = (st.X + HermitPlan.KettleAt.X, st.Y + HermitPlan.KettleAt.Y);
            foreach (ushort item in (ushort[])[Items.Moss, Items.Ember, Items.Honey]) h.Player.Bag.Add(item, 3);
            v.Stand(st.X + 1.5, st.Y + 8.4);
            // He is at his kettle as they come in.
            h.Until(() => st.There && st.Spot == 0, 90);
            film.Scene("11-hermit");
            h.For(1.6);
            h.WalkTo(st.X + 3.2, st.Y + 8.3);
            h.Tap(Keys.E).For(3.4);
            h.WalkTo(st.X + 5.9, st.Y + 9.4);
            h.PointAtTile(kx, ky).For(0.3);
            foreach (ushort item in (ushort[])[Items.Moss, Items.Ember, Items.Honey]) h.Hold(item).For(0.35).Click().For(1.5);
            h.For(Brews.Takes);
            h.Click().For(3.2);
            h.RestPointer();
            h.WalkTo(st.X + 10.5, st.Y + 8.5);
            h.WalkTo(st.X + 9.5, st.Y + 7.5);
            h.WalkTo(st.X + 9.5, st.Y + 4.6);
            h.For(1.6);
        }
        film.Cut();
    }
}
