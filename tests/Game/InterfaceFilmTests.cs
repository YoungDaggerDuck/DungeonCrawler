// The interface, played through the window's own frame (tests/Support/Hands.cs) and drawn by the real renderer
// over the world: a frame for each thing a player does with it, saved to build/shots/interface/ to be looked
// at, at two window sizes. The pointer is drawn into each frame, since the system's cursor is not in the
// picture. Also: an open bag is drawn in few batches, and the interface paints alike on either painter.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Client;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class InterfaceFilmTests
{
    static readonly string Folder = Repo.PathOf("build", "shots", "interface");

    // Draws a frame of the window as it is: the world, then the interface over it, the pointer drawn in.
    sealed class Window(Renderer2D renderer, ArtLibrary art, Hands hands) : IDisposable
    {
        readonly WorldRenderer world = new(hands.World, renderer, art);
        readonly GpuCanvas canvas = new(renderer, hands.Wide, hands.High, depth: true);
        public static readonly Lettering Lettering = new(Tests.Engine.TextTests.Tiny);

        /// <summary>Batches the interface took to draw in the last frame.</summary>
        public int InterfaceBatches { get; private set; }

        public PixelCanvas Draw(bool pointer = true)
        {
            View view = hands.View;
            Scene scene = hands.Playing.Scene;
            renderer.Begin(canvas);
            world.Draw(view, hands.Session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
            int before = renderer.Batches;
            hands.Interface.Draw(renderer, Lettering, art, hands.Playing.Notices, view, hands.Mouse, drawPointer: pointer);
            renderer.End();
            InterfaceBatches = renderer.Batches - before;
            return canvas.Read();
        }

        public void Save(string name, bool pointer = true)
        {
            Directory.CreateDirectory(Folder);
            Png.Write(Path.Combine(Folder, name + ".png"), Draw(pointer));
        }

        public void Dispose()
        {
            world.Dispose();
            canvas.Dispose();
        }
    }

    [GpuTest]
    public static void TheInterfaceIsPlayedInAFilmOfFrames(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new Window(renderer, art, h);
        Layout l = h.Layout;

        // The heads-up display in the hall, after taking up what the console gave and digging some earth.
        // A hit taken and some Glow spent, so that a heart and a droplet show part full.
        h.For(0.5).Say("/give stone 30").Say("/give moss 12").Say("/give fence 6").Say("/glow 13").For(0.3);
        h.Session.Fighting.Land(h.Player, new Hit(27, 0, 0, null));
        h.Tap(Hands.SlotKeys[1]).For(0.2);
        Check.That(h.Player.Health < Player.MostHealth && h.Player.Glow < GlowStore.Most, "Hurt, and some Glow spent.");
        window.Save("01-the-hud-in-the-hall");
        Check.That(h.Interface.HeldName == "Torch", "Holding the torches names them over the hotbar.");

        // The bag open, with stacks in it and a hood and a tunic put on; the pointer over the sword names it, above
        // the pointer since the hotbar's row is at the bottom of the window, and hides no stack's count.
        h.Say("/give moss-hood").Say("/give moss-tunic").Say("/give pebble-charm").For(0.3);
        h.Tap(Keys.Tab).Frame();
        foreach (ushort piece in new[] { Items.MossHood, Items.MossTunic })
            h.ClickAt(l.Slots[h.Player.Bag.SlotOf(piece)], shift: true);
        int sword = h.Player.Bag.SlotOf(Items.WoodSword);
        h.PointAtScreen(l.Slots[sword].X + l.Slots[sword].W * 0.3, l.Slots[sword].Y + l.Slots[sword].H * 0.3).For(0.2);
        Check.That(h.Player.Armour == 6, "The hood and the tunic are worn: 6 armour.");
        window.Save("02-the-bag-open");
        // (Pictures and letters are on two textures, and every number on a stack is a change from one to the other and back; since decision 0251 there are the recipes and the gear beside the bag, and since 0250 what is shot and coins.)
        Check.That(window.InterfaceBatches <= 54, $"The open bag, with crafting and gear beside it, is drawn in few batches ({window.InterfaceBatches}).");

        // The other page: the skills, after a little digging and walking.
        h.Player.Train(Skill.Digging, 34);
        h.Player.Train(Skill.Walking, 12);
        h.ClickAt(l.Tabs[1]).For(0.1);
        window.Save("02b-the-skills");
        Check.That(h.Interface.SkillsPage, "The skills are shown.");
        h.ClickAt(l.Tabs[0]).For(0.1);

        // A stack lifted, hanging at the pointer over another slot; then half of one split off.
        h.ClickAt(l.Slots[4]).PointAtScreen(l.Slots[24].CenterX + 4, l.Slots[24].CenterY + 4).For(0.1);
        window.Save("03-a-stack-lifted");
        h.ClickAt(l.Slots[24]);
        h.ClickAt(l.Slots[24], right: true).PointAtScreen(l.Slots[26].CenterX + 4, l.Slots[26].CenterY + 4).For(0.1);
        window.Save("04-half-split-off");
        h.ClickAt(l.Slots[26]);

        // The gamepad: the focus's corners, the pointer hidden, a stack lifted at the focus.
        h.Press(Buttons.DPadUp).Press(Buttons.DPadRight).Press(Buttons.A).For(0.1);
        window.Save("05-the-gamepads-focus");
        h.Press(Buttons.A).Press(Buttons.B).For(0.2);

        // The chat with the console's help and a reply; then shut, its last lines fading.
        h.PointAtScreen(l.Width * 0.6, l.Height * 0.45).Frame();
        h.Say("/help").Say("/give torch 3").Tap(Keys.Enter).Type("/find mo").For(0.3);
        window.Save("06-chat-and-the-console");
        h.Tap(Keys.Escape).Say("/find stone wall").For(0.4);
        window.Save("07-a-place-found");

        // Paused: a world begun with --seed is never kept, and pausing says so, as it does in the game.
        h.Tap(Keys.Escape).PointAtScreen(l.PauseButtons[1].CenterX, l.PauseButtons[1].CenterY).For(0.2);
        Check.That(h.Playing.Notices.Showing.Contains(Playing.NotKept), "Pausing a world that is never kept says so.");
        window.Save("08-paused");
        h.Tap(Keys.Escape).For(0.3);
        Check.That(!h.Interface.Paused, "And it goes on.");

        // A note of what was taken up and what is too hard, from digging.
        h.Tap(Hands.SlotKeys[0]);
        (int sx, int sy) = StoneNear(h.World);
        h.WalkTo(sx + 0.5, sy + 1.6);
        h.PointAtTile(sx, sy).Button().For(0.6).Button(false).For(0.1);
        window.Save("09-too-hard");
        Check.That(h.Interface.Notes.Lines.Any(n => n.Kind == NoteKind.TooHard), "Striking stone with the wooden pick says it is too hard.");
    }

    [GpuTest]
    public static void TheInterfaceIsDrawnAtOtherSizesToo(Renderer2D renderer)
    {
        foreach ((int w, int hi, string name) in new[] { (1920, 1080, "1920x1080"), (640, 360, "640x360") })
        {
            var art = new ArtLibrary();
            var h = new Hands(NewGame.Start(1), art, wide: w, high: hi);
            using var window = new Window(renderer, art, h);
            h.For(0.3).Say("/give stone 30").Say("/give earth 64").For(0.3);
            window.Save($"10-the-hud-{name}", pointer: false);
            h.Tap(Keys.Tab).PointAtScreen(h.Layout.Slots[11].CenterX, h.Layout.Slots[11].CenterY).For(0.2);
            window.Save($"11-the-bag-{name}");
            Check.Equal(Layout.For(w, hi, forBag: true).Scale, h.Layout.Scale, $"At {name} the interface, the bag open, is at its scale.");
        }
    }

    [GpuTest]
    public static void TheInterfacePaintsAlikeOnEitherPainter(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art, wide: 640, high: 360);
        h.For(0.2).Say("/give stone 30").Tap(Keys.Tab).PointAtScreen(h.Layout.Slots[3].CenterX, h.Layout.Slots[3].CenterY).For(0.1);
        h.ClickAt(h.Layout.Slots[1]).PointAtScreen(h.Layout.Slots[20].CenterX, h.Layout.Slots[20].CenterY).Frame();

        // The interface alone, on a clear picture: once on the GPU, once on the CPU.
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: false);
        renderer.Begin(canvas);
        h.Interface.Draw(renderer, Window.Lettering, art, h.Playing.Notices, h.View, h.Mouse, drawPointer: true);
        renderer.End();
        PixelCanvas gpu = canvas.Read();
        var cpu = new PixelCanvas(h.Wide, h.High);
        h.Interface.Draw(cpu, Window.Lettering, art, h.Playing.Notices, h.View, h.Mouse, drawPointer: true);

        int opaque = 0, differ = 0, most = 0;
        for (int y = 0; y < h.High; y++)
        {
            for (int x = 0; x < h.Wide; x++)
            {
                Rgba a = gpu.GetPixel(x, y), b = cpu.GetPixel(x, y);
                int d = Math.Max(Math.Max(Math.Abs(a.R - b.R), Math.Abs(a.G - b.G)), Math.Max(Math.Abs(a.B - b.B), Math.Abs(a.A - b.A)));
                if (a.A == 255 && b.A == 255) opaque++;
                if (d > 2) differ++;
                most = Math.Max(most, d);
            }
        }
        Directory.CreateDirectory(Folder);
        Png.Write(Path.Combine(Folder, "either-painter-gpu.png"), gpu);
        Png.Write(Path.Combine(Folder, "either-painter-cpu.png"), cpu);
        Check.That(opaque > 10_000, $"The open bag paints many opaque pixels ({opaque}).");
        Check.That(differ <= opaque / 500, $"On either painter the interface is the same, to within 2 a channel, but for a few pixels at the edges of letters ({differ} differ, the most by {most}).");
    }

    static (int X, int Y) StoneNear(World world)
    {
        for (int r = 1; r < 14; r++)
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                    if (world.GetTile(TileLayer.Wall, x, y) == Tiles.StoneWall && world.IsOpen(x, y + 1)) return (x, y);
        throw new InvalidOperationException("There is no stone near the start.");
    }
}
