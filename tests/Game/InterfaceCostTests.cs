// What a frame of the interface costs (decision 0028): with the bag open, stacks in it, a stack lifted, a name
// shown under the pointer, notes, a notice and the chat's lines about, or with the crafting window open at a
// workbench, or the name of a place come into showing and its song followed, or stood on a natural place, whose felt
// biome is counted from the tiles round it, or on the title, a frame of the interface's input and drawing makes nothing new for the collector,
// once the lines are broken and the glyphs made; nor does the
// window's reading of the hardware, nor a change of song. What is counted is the whole of what the frames made, so that a few bytes
// now and then are not lost in a share a frame. A frame of the window should not make garbage that pauses the
// game now and then.

using Engine;
using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Engine.Audio;
using Game.Art;
using Game.Audio;
using Game.Client;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class InterfaceCostTests
{
    /// <summary>How many frames the crafting window's and the title's tests count, after some to make the glyphs and break the lines.</summary>
    const int Frames = 240;

    [GpuTest]
    public static void AFrameWithTheBagOpenMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.For(0.3).Say("/give stone 30").Say("/give moss 12").Say("/give moss-hood").Say("/find start").For(0.2);
        h.Playing.Notices.Add("A notice long enough to be broken into two lines in the band at the top of the window.");
        Layout l = h.Layout;
        h.Tap(Keys.Tab).ClickAt(l.Slots[4]).PointAtScreen(l.Slots[23].CenterX, l.Slots[23].CenterY).For(0.1);
        Check.That(h.Interface.Open.HasFlag(Open.Bag) && !h.Player.Bag.Lifted.IsEmpty, "The bag is open with a stack lifted.");

        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: false);
        // The same input each frame, nothing pressed: the pointer over a slot of the bag.
        var input = new InputState();
        var frame = new InputFrame { MouseX = h.Mouse.X, MouseY = h.Mouse.Y, PadConnected = true };
        Func<string> clipboard = () => "";
        void Frame()
        {
            input.Feed(frame, GameSession.Tick);
            h.Interface.Update(input, GameSession.Tick, clipboard);
            renderer.Begin(canvas);
            h.Interface.Draw(renderer, lettering, art, h.Playing.Notices, h.View, h.Mouse, drawPointer: true);
            renderer.End();
        }

        for (int i = 0; i < 60; i++) Frame(); // the glyphs are made, the lines broken and kept
        long before = GC.GetAllocatedBytesForCurrentThread();
        const int Frames = 240;
        for (int i = 0; i < Frames; i++) Frame();
        // The whole of what the frames made, not a share of it a frame: a few bytes now and then are not nothing.
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, $"{Frames} frames of the interface with the bag open make nothing new, in bytes all told.");
    }

    [GpuTest]
    public static void AFrameWithTheCraftingWindowOpenMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.For(0.3).Say("/give wood 9").Say("/give stone 4").Say("/give moss 6").For(0.2);
        // A workbench beside the player, the window open at it, and the pointer on a recipe made there.
        int tx = (int)Math.Floor(h.Player.Body.X / World.TS) + 2, ty = (int)Math.Floor(h.Player.Body.Y / World.TS);
        h.World.SetTile(TileLayer.Object, tx, ty, Tiles.Workbench);
        h.Tap(Keys.Tab).For(0.1);
        Layout l = h.Layout;
        h.PointAtScreen(l.RecipeWells[2].CenterX, l.RecipeWells[2].CenterY).For(0.1);
        Check.That(h.Interface.Crafting && h.Interface.ShownRecipe >= 0 && h.Session.Crafting.StationNear("workbench"),
            "The crafting window is open at a workbench, speaking of what is made there.");
        // Each frame the camera looks for the station near too (Playing.Compose).
        long made = Made(renderer, art, h, () => h.Session.Crafting.NearestStation());
        Check.Equal(0L, made, $"{Frames} frames with the crafting window open make nothing new, in bytes all told.");
    }

    [GpuTest]
    public static void AFrameNamingAPlaceMakesNothingNew(Renderer2D renderer)
    {
        // The name of the biome come into shows at the top (decision 0060): each frame the felt biome is asked where the
        // player stands, and the name is drawn.
        // The song follows it (Playing.FollowSong): here mossdeep is given the title's song, heard through a soundscape over
        // an offline mixer.
        var art = new ArtLibrary();
        WorldTables tables = WorldTables.Game with
        {
            Biomes = [.. WorldTables.Game.Biomes.Select(b => b.Name == "mossdeep" ? b with { Song = Music.Title } : b)],
        };
        var mixer = new Mixer(new SoundBank([]), Music.Make());
        var scape = new Soundscape(mixer.Bank, mixer, 1);
        var h = new Hands(NewGame.Start(1, tables: tables), art, sound: scape);
        h.Session.Spawning.Quiet = true;
        h.For(0.3).Say("/go mossdeep").For(1.05);
        Check.That(h.Interface.Place.Showing && h.Interface.Place.Text == "Mossdeep", "The name of mossdeep shows.");
        Check.Equal(Music.Title, scape.Song, "Its song plays.");
        long made = Made(renderer, art, h, h.Playing.FollowSong);
        Check.Equal(0L, made, $"{Frames} frames asking the felt biome, naming the place and following its song make nothing new, in bytes all told.");
    }

    [GpuTest]
    public static void AFrameStoodOnGrassMakesNothingNew(Renderer2D renderer)
    {
        // On a natural place each frame asks what is felt from the tiles round the player (decision 0073): a gate on the
        // ground underfoot, then a square of tiles counted into a kept array. Seed 1's glade is felt as a meadow, and its
        // song, daylight's, is followed.
        var art = new ArtLibrary();
        var mixer = new Mixer(new SoundBank([]), Music.Make());
        var scape = new Soundscape(mixer.Bank, mixer, 1);
        var h = new Hands(NewGame.Start(1), art, sound: scape);
        h.Session.Spawning.Quiet = true;
        h.For(0.3).Say("/go glade").For(1.05);
        int x = Num.FloorToInt(h.Player.Body.X / World.TS), y = Num.FloorToInt(h.Player.Body.Y / World.TS);
        Check.That(Tiles.Of(h.World.GetTile(TileLayer.Ground, x, y)).Family == "grass", "The player stands on grass.");
        Check.Equal(h.Session.Rules.IndexOf("meadow"), h.Interface.Place.Biome, "The glade is felt as a meadow.");
        Check.Equal(Music.Daylight, scape.Song, "Daylight's song plays.");
        long made = Made(renderer, art, h, h.Playing.FollowSong);
        Check.Equal(0L, made, $"{Frames} frames stood on grass, feeling the place from its tiles and following its song, make nothing new, in bytes all told.");
    }

    [Test]
    public static void ChangingTheSongMakesNothingNew()
    {
        // In play the song changes at every biome whose song differs: the change itself makes nothing either.
        var mixer = new Mixer(new SoundBank([]), Music.Make());
        var scape = new Soundscape(mixer.Bank, mixer, 1);
        BiomeKind singing = WorldTables.Game.Biomes[0] with { Song = Music.Title }, quiet = WorldTables.Game.Biomes[0] with { Song = "" };
        for (int i = 0; i < 60; i++) scape.PlaySong(Music.For(i % 2 == 0 ? singing : quiet));
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < Frames; i++) scape.PlaySong(Music.For(i % 2 == 0 ? singing : quiet));
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, $"{Frames} changes of song make nothing new, in bytes all told.");
    }

    [GpuTest]
    public static void AFrameOfTheTitleMakesNothingNew(Renderer2D renderer)
    {
        using var temp = new TempFolder("title-cost");
        var art = new ArtLibrary();
        const int Wide = 1280, High = 720;
        var running = new Running(new Options { DataFolder = temp.Folder, Exact = true }, art, Wide, High, TestLuck.Never, () => 7);
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        using var canvas = new GpuCanvas(renderer, Wide, High, depth: false);
        var input = new InputState();
        Func<string> clipboard = () => "";
        double now = 0;
        void Frame(InputFrame frame)
        {
            input.Feed(frame, GameSession.Tick);
            running.Update(input, GameSession.Tick, Wide, High, clipboard);
            now += GameSession.Tick;
            renderer.Begin(canvas);
            TitleView.Draw(renderer, lettering, running.TitleLayout, running.Title, running.Notices, now);
            renderer.End();
        }
        long Counted(InputFrame frame)
        {
            for (int i = 0; i < 60; i++) Frame(frame);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < Frames; i++) Frame(frame);
            return GC.GetAllocatedBytesForCurrentThread() - before;
        }

        Check.That(running.OnTitle, "The game is on its title.");
        Rect quit = running.TitleLayout.TitleButtons[^1], newWorld = running.TitleLayout.TitleButtons[1];
        long main = Counted(new InputFrame { MouseX = (int)quit.CenterX, MouseY = (int)quit.CenterY, PadConnected = true });
        Check.Equal(0L, main, $"{Frames} frames of the title, the pointer resting on a button, make nothing new, in bytes all told.");

        // The new world's page, its name being typed into, the caret blinking and nothing more typed.
        var over = new InputFrame { MouseX = (int)newWorld.CenterX, MouseY = (int)newWorld.CenterY, PadConnected = true };
        Frame(over);
        Frame(over with { LeftButton = true });
        Frame(over);
        Frame(over with { Typed = "cave" });
        Check.That(running.Title.NewWorldPage && running.Title.Typing && running.Title.Name.Text.EndsWith("cave", StringComparison.Ordinal),
            $"The new world's page is open and its name is typed into ({running.Title.Name.Text}).");
        long typing = Counted(over);
        Check.Equal(0L, typing, $"{Frames} frames of the new world's page, typed into, make nothing new, in bytes all told.");
    }

    // What the interface's input and drawing make over the frames counted, all told, with the same input each frame
    // and nothing pressed: the pointer where it is. The first frames make the glyphs and break the lines, and are not counted.
    internal static long Made(Renderer2D renderer, ArtLibrary art, Hands h, Action? alsoEachFrame = null)
    {
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: false);
        var input = new InputState();
        var frame = new InputFrame { MouseX = h.Mouse.X, MouseY = h.Mouse.Y, PadConnected = true };
        Func<string> clipboard = () => "";
        void Frame()
        {
            input.Feed(frame, GameSession.Tick);
            h.Interface.Update(input, GameSession.Tick, clipboard);
            alsoEachFrame?.Invoke();
            renderer.Begin(canvas);
            h.Interface.Draw(renderer, lettering, art, h.Playing.Notices, h.View, h.Mouse, drawPointer: true);
            renderer.End();
        }

        for (int i = 0; i < 60; i++) Frame();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < Frames; i++) Frame();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    [GpuTest]
    public static void ReadingTheHardwareMakesNothingNew(Renderer2D renderer)
    {
        // The window's own reading of the keyboard, the mouse and the gamepad, as each frame does it (InputState.Read).
        Check.That(renderer != null, "There is a window, so the hardware can be read.");
        var input = new InputState();
        for (int i = 0; i < 60; i++) input.Read(active: true, GameSession.Tick);   // its events are listened to once
        for (int i = 0; i < 10; i++) input.Read(active: false, GameSession.Tick);
        long before = GC.GetAllocatedBytesForCurrentThread();
        const int Frames = 240;
        for (int i = 0; i < Frames; i++) input.Read(active: i % 8 != 0, GameSession.Tick);
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, $"Reading the hardware {Frames} times makes nothing new, in bytes all told, whether the window is active or not.");
    }
}
