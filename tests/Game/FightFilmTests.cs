// Fighting, looked at (engine guide §13 step 6: "a creature winds up, strikes and is knocked back, in a film
// of frames"). The scripted fight of FightTests is played through the real renderer, and frames are taken
// round each thing that happens.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class FightFilmTests
{
    [GpuTest]
    public static void ACreatureWindsUpStrikesAndIsKnockedBackInAFilmOfFrames(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var scene = new Scene(art);
        var frames = new List<PixelCanvas>();
        WorldRenderer? worldRenderer = null;
        const int s = 3, wide = 9 * World.TS * s, high = 4 * World.TS * s;
        bool sawRearing = false, sawFlash = false;
        MobState last = MobState.Idle;
        int since = 99;

        FightTests.Fight((play, mob) =>
        {
            worldRenderer ??= new WorldRenderer(play.World, renderer, art) { Lit = false };
            // A frame at each change of the creature's state, and every third tick for a little while after.
            bool changed = mob.State != last;
            last = mob.State;
            since = changed ? 0 : since + 1;
            if (!(changed || (since < 24 && since % 3 == 0)) || frames.Count >= 60) return;

            scene.Build(play.Session, 0, showTarget: false);
            sawRearing |= mob.WindingUp;
            sawFlash |= mob.FlashFor > 0 || play.Player.FlashFor > 0;
            var view = new View(wide, high, s, 5 * World.TS * s, World.TS / 2 * s);
            using var canvas = new GpuCanvas(renderer, wide, high, depth: true);
            renderer.Begin(canvas);
            worldRenderer.Draw(view, play.Session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
            // The hearts at the film's scale: laid out for the film in art pixels, then drawn s times as large.
            renderer.Save();
            renderer.Scale(s, s);
            VitalsView.Draw(renderer, art, Layout.For(wide / s, high / s), play.Player);
            renderer.Restore();
            renderer.End();
            frames.Add(canvas.Read());
        });
        worldRenderer?.Dispose();

        Check.That(frames.Count >= 20, $"The fight is long enough to look at ({frames.Count} frames).");
        Check.That(sawRearing, "A frame shows the creature winding up.");
        Check.That(sawFlash, "A frame shows something flashing as it is hit.");

        const int perRow = 6, gap = 4;
        int rows = (frames.Count + perRow - 1) / perRow;
        var sheet = new PixelCanvas(perRow * (wide + gap) + gap, rows * (high + gap) + gap);
        sheet.Fill(Rgba.Hex("#2a2438"));
        for (int i = 0; i < frames.Count; i++)
            sheet.DrawImage(frames[i], gap + i % perRow * (wide + gap), gap + i / perRow * (high + gap));
        Repo.SaveShot("fight/fight-film.png", sheet);

        // The creature's review sheet: its three facings, mirrored and flashing, on our floor.
        var review = new PixelCanvas(140, 24);
        review.Fill(Palette.Clay[4]);
        int x = 4;
        foreach ((Facing facing, bool mirrored) in new[] { (Facing.Front, false), (Facing.Side, false), (Facing.Side, true), (Facing.Back, false) })
        {
            Picture picture = art.Creature(Creatures.Mossback, facing, mirrored);
            review.DrawImage(picture.Colour, x, 8);
            x += 18;
        }
        review.DrawImage(art.Flash(art.Creature(Creatures.Mossback, Facing.Front).Colour), x, 8);
        for (int i = 0; i < 8; i++) review.DrawImage(art.Arrow(2 * i), x + 20 + i * 5, 8);
        Repo.SaveShot("fight/mossback.png", Pixels.Enlarged(review, 6));
    }
}
