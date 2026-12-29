// The first loop of gathering and making (FirstCraftTests), played through the window's own frame and drawn
// by the real renderer: a frame at each moment worth a look, saved to build/shots/crafting/. Also the crafting
// window at two other window sizes, and in few batches; and the edge of the first area, where rimstone stands.
using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class FirstCraftFilmTests
{
    static readonly string Folder = Repo.PathOf("build", "shots", "crafting");

    [GpuTest]
    public static void RimstoneStandsDarkerThanTheStoneBesideItInATealOfItsOwn(Renderer2D renderer)
    {
        // The edge of the first area as a player meets it: clay and slate with what lies loose on them, stone and
        // earth a stone pick digs, and rimstone beyond, which it rings off; under torches.
        World world = new TextMap(
            "%%%%%%%%%%%%%%%%%%%%%%",
            "%%%%%%%%%%%%%%%%%%%%%%",
            "%%%%;;;;;;;;%%%%%#####",
            "%%%;;;;;;;;;;;%%%,,,##",
            "%%;;;;;;;;;;;;;;,,,O,#",
            "%%;;;;;;;;;;;;,,,,,,,#",
            "%%%;;;;;;;;;;,,,,,,,##",
            "###,,,,,,,,,,,.....t.e",
            "#O,,,,,....t.....r..ee",
            "#,,,,...........r..eee",
            "##,,....t...o.....eeee",
            "eeeeeeeeeeeeeeeeeeeeee").ToWorld();
        // Torches on the rimstone's floor and on the slate's, standing on the ground that is there.
        world.SetTile(TileLayer.Object, 7, 4, Tiles.Torch);
        world.SetTile(TileLayer.Object, 4, 9, Tiles.Torch);
        const int S = 3, TS = World.TS;
        var view = new View(22 * TS * S, (12 * TS + Look.TopRise) * S, S, 0, -Look.TopRise * S);
        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        worldRenderer.Draw(view, 0, default);
        renderer.End();
        PixelCanvas shown = canvas.Read();
        Repo.SaveShot("crafting/10-rimstone.png", shown);

        // The faces of a rimstone wall and of a stone wall, both lit by the room in front of them.
        (double Light, double Green, double Red) Face(int tx, int ty)
        {
            double r = 0, g = 0, b = 0;
            int n = 0;
            for (int v = TS / 4; v < TS - TS / 4; v++)
                for (int u = 2; u < TS - 2; u++, n++)
                {
                    Rgba c = shown.GetPixel((tx * TS + u) * S - view.CamX, (ty * TS + v) * S - view.CamY);
                    (r, g, b) = (r + c.R, g + c.G, b + c.B);
                }
            return ((r + g + b) / (3.0 * n), g / Math.Max(1, r + g + b), r / Math.Max(1, r + g + b));
        }
        (double rimLight, double rimGreen, double rimRed) = Face(5, 1);
        (double stoneLight, double stoneGreen, double stoneRed) = Face(1, 7);
        Check.That(rimLight > 8, $"The rimstone's face is seen, lit by the room in front of it ({rimLight:F1}).");
        Check.That(rimLight < stoneLight * 1.15, $"Rimstone reads no lighter than stone ({rimLight:F1} against {stoneLight:F1}).");
        // Slate is a violet grey, red and blue over green; rimstone a teal, green and blue over red.
        Check.That(rimGreen > stoneGreen + 0.05 && rimRed < stoneRed - 0.05,
            $"And of a hue of its own, so that the two are told apart where they meet: greener and less red ({rimGreen:F3} and {rimRed:F3} against {stoneGreen:F3} and {stoneRed:F3}).");
    }

    [GpuTest]
    public static void TheFirstLoopIsPlayedInAFilmOfFrames(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Folder);
        int mostBatches = 0;
        renderer.Images.StartOver();
        FirstCraftTests.PlayTheFirstLoop(h, name =>
        {
            window.Save(name);
            if (h.Interface.Crafting) mostBatches = Math.Max(mostBatches, window.InterfaceBatches);
        });
        Check.Equal(6, window.Saved.Count, "A frame was saved for each moment of the loop.");
        // (The atlas is empty as it begins: where other tests have filled its pages before, the pictures of one window lie on several, and it takes half as many again.)
        Check.That(mostBatches is > 0 and <= 34, $"The bag and the crafting window beside it are drawn in few batches ({mostBatches}).");
    }

    [GpuTest]
    public static void TheThingsToWearAreMadeAtTheWorkbench(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Folder);
        h.For(0.3).Say("/give moss 14").Say("/give wood 6").Say("/give stone 4").For(0.3);
        int tx = (int)Math.Floor(h.Player.Body.X / World.TS) + 2, ty = (int)Math.Floor(h.Player.Body.Y / World.TS);
        h.World.SetTile(TileLayer.Object, tx, ty, Tiles.Workbench);
        h.Tap(Keys.C).For(0.8);
        h.PointAtScreen(h.Layout.CraftingPanel.CenterX, h.Layout.CraftingPanel.CenterY).Turn(-1);
        foreach (string name in new[] { "moss-hood", "moss-tunic", "moss-leggings", "pebble-charm" })
        {
            int id = Recipes.Named(name)!.Id;
            Check.That(h.Layout.RecipeShown(id), $"Scrolled a row down, the {name} is shown.");
            h.ClickAt(h.Layout.RecipeWells[id]).ClickAt(h.Layout.MakeButtons[0]).Frame();
            Check.Equal(1, h.Player.Bag.CountOf(Items.Named(name)!.Id), $"The {name} is made at the workbench.");
        }
        Rect tunic = h.Layout.RecipeWells[Recipes.Named("moss-tunic")!.Id];
        h.PointAtScreen(tunic.CenterX, tunic.CenterY).For(0.2);
        window.Save("11-the-things-to-wear");
        Check.Equal(2, h.Player.LevelIn(Skill.Crafting), "Four makings brought crafting's second level.");
        Check.That(h.Interface.Notes.Lines.Any(l => l.Kind == NoteKind.LevelUp && NotesView.Said(l).Colour == InterfaceArt.Gain),
            "And it is told among the notes, in the golden tone of a level gained.");
        h.ClickAt(h.Layout.Tabs[1]).PointAtScreen(tunic.CenterX, tunic.CenterY).For(0.2);
        Check.That(h.Interface.SkillsPage && h.Interface.Crafting, "The skills page shows above the inventory, the crafting window beside them.");
        window.Save("12-the-skills-with-crafting");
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
            h.World.SetTile(TileLayer.Object, (int)Math.Floor(h.Player.Body.X / World.TS) + 2, (int)Math.Floor(h.Player.Body.Y / World.TS), Tiles.Workbench);
            h.Tap(Keys.C).Frame().PointAtScreen(h.Layout.RecipeWells[Recipes.Named("stone-pick")!.Id].CenterX, h.Layout.RecipeWells[Recipes.Named("stone-pick")!.Id].CenterY).For(0.2);
            window.Save($"07-the-crafting-window-{name}");
            Check.Equal(Layout.For(w, hi, forCrafting: true).Scale, h.Layout.Scale, $"At {name} the crafting window is drawn at the scale made for it.");
            Check.That(h.Layout.CraftingFits, $"At {name} it fits.");
        }
    }
}
