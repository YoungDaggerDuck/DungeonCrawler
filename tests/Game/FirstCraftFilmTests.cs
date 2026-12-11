// The first loop of gathering and making (FirstCraftTests), played through the window's own frame and drawn
// by the real renderer: a frame at each moment worth a look, saved to build/shots/crafting/. Also the crafting
// window at two other window sizes, and in few batches.
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class FirstCraftFilmTests
{
    static readonly string Folder = Repo.PathOf("build", "shots", "crafting");

    [GpuTest]
    public static void TheFirstLoopIsPlayedInAFilmOfFrames(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Folder);
        int mostBatches = 0;
        FirstCraftTests.PlayTheFirstLoop(h, name =>
        {
            window.Save(name);
            if (h.Interface.Crafting) mostBatches = Math.Max(mostBatches, window.InterfaceBatches);
        });
        Check.Equal(6, window.Saved.Count, "A frame was saved for each moment of the loop.");
        Check.That(mostBatches is > 0 and <= 24, $"The bag and the crafting window beside it are drawn in few batches ({mostBatches}).");
    }

    [GpuTest]
    public static void TheCraftingWindowIsDrawnAtOtherSizesToo(Renderer2D renderer)
    {
        foreach ((int w, int hi, string name) in new[] { (1920, 1080, "1920x1080"), (1024, 768, "1024x768"), (640, 360, "640x360") })
        {
            var art = new ArtLibrary();
            var h = new Hands(NewGame.Start(1), art, wide: w, high: hi);
            using var window = new WindowShots(renderer, art, h, Folder);
            h.For(0.3).Say("/give wood 9").Say("/give stone 4").For(0.3);
            h.Tap(Keys.C).PointAtScreen(h.Layout.RecipeWells[Recipes.Named("stone-pick")!.Id].CenterX, h.Layout.RecipeWells[Recipes.Named("stone-pick")!.Id].CenterY).For(0.2);
            window.Save($"07-the-crafting-window-{name}");
            Check.Equal(Layout.For(w, hi, forCrafting: true).Scale, h.Layout.Scale, $"At {name} the crafting window is drawn at the scale made for it.");
            Check.That(h.Layout.CraftingFits, $"At {name} it fits.");
        }
    }
}
