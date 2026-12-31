// Tests of the interface's layout (Game.Client's Ui/Layout.cs and its parts): at every window size and every
// interface size it fits inside the window with nothing over anything else; its scale is the world's unless
// that would not fit; every place is on the interface's own grid, the bag's columns over the hotbar's; what is
// under a point is what is drawn there; the layout is kept until the window or the setting changes; the chat
// stops short of the middle; and a choice of size changes the
// scale or says it cannot. Also that the client's layers never call up, as the simulation's do not.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Rendering;
using Game.Sim;
using Game.Ui;

namespace Tests.Game;

public static class LayoutTests
{
    static readonly (int W, int H)[] Windows =
    [
        (640, 360), (641, 363), (800, 600), (1024, 768), (1280, 720), (1280, 800), (1281, 721), (1366, 768), (1440, 900),
        (1600, 900), (1680, 1050), (1920, 1080), (1920, 1200), (2560, 1080), (2560, 1440), (2560, 1600), (3440, 1440),
        (3840, 2160), (1000, 1000), (720, 1280),
        // Windows whose scale the camera's floor makes a step larger (decision 0062): 32:9, and a short wide one.
        (3840, 1080), (1920, 620),
    ];

    static readonly Open[] Shown = [Open.None, Open.Bag, Open.Chat, Open.Paused, Open.Bag | Open.Paused, Open.Chat | Open.Paused];

    [Test]
    public static void TheInterfaceFitsEveryWindowAndNothingOverlaps()
    {
        int checkedParts = 0;
        foreach ((int w, int h) in Windows)
        {
            for (int setting = -Layout.MostSize; setting <= Layout.MostSize; setting++)
            {
                foreach (Open open in Shown)
                {
                    // (The open bag has a layout of its own, with all that stands round it: CraftingWindowTests has more of it.)
                    Layout layout = Layout.For(w, h, setting, forBag: (open & Open.Bag) != 0);
                    var parts = layout.Parts(open).ToList();
                    if ((open & Open.Paused) == 0)
                        Check.That(parts.Any(p => p.Name == "place name" && p.Rect == layout.PlaceName),
                            $"At {w} by {h}, with {open} open, the band where a place's name comes in is among the parts checked.");
                    foreach ((string name, Rect at, string? inside) in parts)
                    {
                        checkedParts++;
                        Check.That(at.X >= 0 && at.Y >= 0 && at.Right <= w && at.Bottom <= h,
                            $"At {w} by {h}, interface size {setting}, with {open} open, the {name} is inside the window ({at}).");
                        if (inside != null)
                        {
                            Rect outer = parts.Single(p => p.Name == inside).Rect;
                            Check.That(at.X >= outer.X && at.Y >= outer.Y && at.Right <= outer.Right && at.Bottom <= outer.Bottom,
                                $"At {w} by {h}, with {open} open, the {name} is inside the {inside}.");
                        }
                    }
                    for (int i = 0; i < parts.Count; i++)
                    {
                        for (int j = i + 1; j < parts.Count; j++)
                        {
                            var (a, b) = (parts[i], parts[j]);
                            if (a.Inside == b.Name || b.Inside == a.Name) continue;
                            Check.That(!a.Rect.Intersects(b.Rect), $"At {w} by {h}, interface size {setting}, with {open} open, the {a.Name} and the {b.Name} do not overlap.");
                        }
                    }
                    foreach (Spot spot in layout.Focusable(open))
                    {
                        Rect r = layout.RectOf(spot);
                        Check.That(r.W >= 8 * layout.Scale && r.H >= 8 * layout.Scale, $"What can be clicked is at least 8 of the interface's pixels each way: {spot} at {w} by {h}.");
                    }
                }
                {
                Layout layout = Layout.For(w, h, setting);
                Check.That(layout.ChatField.W >= 8 * layout.Scale && layout.ChatField.H >= 8 * layout.Scale, "So is the chat's line.");
                Check.That(layout.ChatLog.Right <= w / 2.0 - Layout.ChatClear * layout.Scale + layout.Scale && layout.ChatField.Right == layout.ChatLog.Right,
                    $"At {w} by {h}, interface size {setting}, the chat stops short of the middle, where the player is ({layout.ChatLog.Right} of {w}).");
                Check.That(layout.Notices.W >= 60 * layout.Scale, $"At {w} by {h}, the notices have room for a few words a line ({layout.Notices.W / layout.Scale} pixels).");
                }
            }
        }
        Check.That(checkedParts > Windows.Length * 5 * Shown.Length * 6, $"Every part was checked at every size and setting ({checkedParts} places).");
    }

    [Test]
    public static void TheScaleIsTheWorldsUnlessItWouldNotFit()
    {
        foreach ((int w, int h, int scale) in new[] { (640, 360, 2), (800, 600, 2), (1024, 768, 3), (1280, 720, 3), (1366, 768, 3), (1600, 900, 4), (1920, 1080, 4), (2560, 1440, 6), (3840, 2160, 9) })
            Check.Equal(scale, Layout.For(w, h).Scale, $"At {w} by {h} the interface's pixel is the world's: {scale}.");
        foreach ((int w, int h) in Windows)
        {
            for (int setting = -Layout.MostSize; setting <= Layout.MostSize; setting++)
            {
                int scale = Layout.For(w, h, setting).Scale, world = Camera.ScaleFor(w, h);
                Check.That(scale >= 1 && scale <= Math.Max(1, world + setting), $"At {w} by {h} and size {setting}, the scale ({scale}) is never above the world's moved by the setting ({world + setting}).");
                Check.That(scale <= Layout.Fits(w, h), $"Nor above what fits ({Layout.Fits(w, h)}).");
                Check.That(scale == Layout.Fits(w, h) || scale == Math.Max(1, world + setting), "It is the one or the other.");
            }
        }
        Check.Equal(2, Layout.Fits(Layout.LeastWidth, Layout.LeastHeight), "The least window holds the interface at a scale of 2.");
        Check.That(Layout.For(1280, 720, 2).Scale == 4 && Layout.For(1280, 720, -2).Scale == 1, "At 1280 by 720, the setting makes it as large as fits, or small.");
    }

    [Test]
    public static void AChoiceOfSizeChangesTheScaleOrSaysItCannot()
    {
        int moved = 0, still = 0;
        foreach ((int w, int h) in Windows)
        {
            for (int setting = -Layout.MostSize; setting <= Layout.MostSize; setting++)
            {
                Layout layout = Layout.For(w, h, setting);
                foreach (int way in new[] { 1, -1 })
                {
                    int next = layout.NextSetting(way);
                    if (next == layout.SizeSetting)
                    {
                        still++;
                        Check.That(!layout.CanResize(way), "A choice that changes no setting says so.");
                        for (int k = setting + way; k >= -Layout.MostSize && k <= Layout.MostSize; k += way)
                            Check.Equal(layout.Scale, Layout.For(w, h, k).Scale, $"At {w} by {h}, from size {setting}, no setting {(way > 0 ? "above" : "below")} changes the scale: {k}.");
                        continue;
                    }
                    moved++;
                    int scale = Layout.For(w, h, next).Scale;
                    Check.That(layout.CanResize(way) && (way > 0 ? scale > layout.Scale : scale < layout.Scale),
                        $"At {w} by {h}, from size {setting}, the next setting {(way > 0 ? "up" : "down")} ({next}) makes the interface {(way > 0 ? "larger" : "smaller")} ({layout.Scale} to {scale}).");
                    for (int k = setting + way; k != next; k += way)
                        Check.Equal(layout.Scale, Layout.For(w, h, k).Scale, "No setting it passes over would have changed anything.");
                }
            }
        }
        Check.That(moved > 0 && still > 0, $"Both were seen: {moved} choices that change the scale, {still} that cannot.");
    }

    [Test]
    public static void SlotsSitOnTheGridAndTheBagsColumnsAreTheHotbars()
    {
        foreach ((int w, int h) in Windows)
        {
            Layout layout = Layout.For(w, h);
            int s = layout.Scale;
            IEnumerable<Rect> every = layout.Parts(Open.Bag).Concat(layout.Parts(Open.Chat)).Concat(layout.Parts(Open.Paused)).Select(p => p.Rect);
            foreach (Rect r in every)
                Check.That(r.X % s == 0 && r.Y % s == 0 && r.W % s == 0 && r.H % s == 0, $"At {w} by {h}, every place is on the interface's grid of {s} ({r}).");
            double left = layout.Slots[0].X, right = w - layout.Slots[Bag.Hotbar - 1].Right;
            Check.That(Math.Abs(left - right) < 2 * s, $"At {w} by {h} the hotbar is centred as near as its grid allows: within two of its art's pixels ({left} and {right}).");
            Check.Equal((double)(h / s - Layout.Foot) * s, layout.Slots[0].Bottom, $"At {w} by {h} it sits a little above the foot of the window.");
            for (int slot = Bag.Hotbar; slot < Bag.Slots; slot++)
            {
                Check.Equal(layout.Slots[slot % Bag.Columns].X, layout.Slots[slot].X, $"Slot {slot} stands over the hotbar's slot {slot % Bag.Columns}.");
                Check.That(layout.Slots[slot].Bottom < layout.Slots[0].Y, $"And above the hotbar.");
            }
            Check.That(layout.Slots[Bag.Slots - 1].Y > layout.Slots[Bag.Hotbar].Y, "The bag's rows go down from slot 10 at the top.");
            Check.That(layout.BagDivider.Y > layout.Slots[Bag.Slots - 1].Bottom && layout.BagDivider.Bottom <= layout.Slots[0].Y, "The line between the bag and the hotbar lies between their rows.");
        }
    }

    [Test]
    public static void WhatIsUnderAPointIsWhatIsDrawnThere()
    {
        var art = new ArtLibrary();
        foreach ((int w, int h) in new[] { (640, 360), (1280, 720), (1366, 768) })
        {
            Layout layout = Layout.For(w, h, forBag: true);
            int s = layout.Scale;
            // The slots painted alone on the CPU: each slot's painted pixels fill its rectangle, cut corners and all.
            var canvas = new PixelCanvas(w, h);
            var bag = new Bag();
            var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
            SlotView.Draw(canvas, lettering, art, layout, bag, 0, Bag.Slots, held: 0, hover: Spot.World);
            for (int slot = 0; slot < Bag.Slots; slot++)
            {
                Rect at = layout.Slots[slot];
                (int x0, int y0, int x1, int y1) = Painted(canvas, at.Inflate(2 * s));
                Check.Equal(((int)at.X, (int)at.Y, (int)at.Right, (int)at.Bottom), (x0, y0, x1, y1), $"At {w} by {h}, slot {slot} is painted exactly where its rectangle is.");
                foreach ((double px, double py) in new[] { (at.CenterX, at.CenterY), (at.X + 1, at.Y + 1), (at.Right - 1, at.Bottom - 1), (at.X + 1, at.Bottom - 1) })
                    Check.Equal(Spot.Slot(slot), layout.At(px, py, Open.Bag), $"A point painted as slot {slot} is that slot under the pointer.");
                foreach ((double px, double py) in new[] { (at.X - 1, at.CenterY), (at.Right, at.CenterY), (at.CenterX, at.Y - 1), (at.CenterX, at.Bottom) })
                    Check.That(layout.At(px, py, Open.Bag) != Spot.Slot(slot), $"A pixel outside slot {slot} is not that slot.");
            }
            Check.Equal(new Spot(SpotKind.Panel), layout.At(layout.BagPanel.X + s, layout.BagPanel.Y + s, Open.Bag), "The bag's panel between its slots is the interface's.");
            Check.Equal(Spot.World, layout.At(layout.BagPanel.X + s, layout.BagPanel.Y + s, Open.None), "With the bag shut, the same point is the world.");
            Check.Equal(Spot.Slot(4), layout.At(layout.Slots[4].CenterX, layout.Slots[4].CenterY, Open.None), "With the bag shut, the hotbar's slots are still there.");
            Check.Equal(Spot.World, layout.At(layout.Slots[14].CenterX, layout.Slots[14].CenterY, Open.None), "But not the bag's.");
            Check.Equal(new Spot(SpotKind.Panel), layout.At(layout.Hotbar.X + 21 * s, layout.Hotbar.CenterY, Open.None), "The gap between two of the hotbar's slots is the interface's too.");
            for (int i = 0; i < layout.PauseButtons.Length; i++)
                Check.Equal(Spot.PauseButton(i), layout.At(layout.PauseButtons[i].CenterX, layout.PauseButtons[i].CenterY, Open.Paused | Open.Bag), "Paused, a button is under the pointer where it is, whatever is open under the menu.");
            Check.Equal(new Spot(SpotKind.Panel), layout.At(1, 1, Open.Paused), "And the veil covers the rest.");
            Check.Equal(new Spot(SpotKind.ChatField), layout.At(layout.ChatField.CenterX, layout.ChatField.CenterY, Open.Chat), "The chat's line is where it is drawn.");
        }

        static (int, int, int, int) Painted(PixelCanvas canvas, Rect around)
        {
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            for (int y = Math.Max(0, (int)around.Y); y < Math.Min(canvas.Height, (int)around.Bottom); y++)
                for (int x = Math.Max(0, (int)around.X); x < Math.Min(canvas.Width, (int)around.Right); x++)
                    if (canvas.GetPixel(x, y).A > 0) (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x + 1), Math.Max(y1, y + 1));
            return (x0, y0, x1, y1);
        }
    }

    [Test]
    public static void TheLayoutIsKeptUntilTheWindowOrTheSettingChanges()
    {
        var ui = new Interface();
        Layout first = ui.LayoutFor(1280, 720);
        Check.That(ReferenceEquals(first, ui.LayoutFor(1280, 720)), "Asked again for the same window, it is the same record.");
        Layout wider = ui.LayoutFor(1600, 720);
        Check.That(!ReferenceEquals(first, wider) && wider.Width == 1600, "A window of another size has a layout of its own.");
        ui.SizeSetting = 1;
        Layout larger = ui.LayoutFor(1600, 720);
        Check.That(!ReferenceEquals(wider, larger) && larger.SizeSetting == 1, "So does another setting.");
    }

    [Test]
    public static void TheGamepadsFocusMovesByWhereThingsAre()
    {
        Layout layout = Layout.For(1280, 720, forBag: true);
        IReadOnlyList<Spot> slots = layout.Focusable(Open.Bag);
        void Goes(int from, int dx, int dy, int to, string what) => Check.Equal(Spot.Slot(to), Navigation.Next(Spot.Slot(from), dx, dy, layout, slots), what);
        Goes(3, 0, -1, 33, "Up from the hotbar is the bag's bottom row, in the same column.");
        Goes(23, 0, -1, 13, "Up again goes up a row.");
        Goes(3, 1, 0, 4, "Right is the next slot in the row.");
        Goes(33, 0, 1, 3, "Down from the bag's bottom row is the hotbar.");
        // Up from the bag's first row are its two pockets, for arrows and for coins.
        Goes(10, 0, -1, Bag.FirstLoad, "Up from the bag's first slot is the pocket for arrows.");
        Goes(Bag.FirstLoad, 1, 0, Bag.FirstLoad + 1, "Right again is the one beside it.");
        Goes(Bag.FirstLoad + Bag.LoadSlots - 1, 1, 0, Bag.FirstCoin, "And after the last of them, over to gold.");
        Goes(19, 0, -1, Bag.FirstCoin + 2, "Up from the end of the first row is copper.");
        Goes(Bag.FirstLoad, 0, 1, 10, "Down from the arrows is the bag again.");
        // From the end of a row it goes on to the mirror: the accessories in a row, over them head, body and legs to one side of the glass, rings and artifacts to the other.
        Goes(19, 1, 0, 43, "From the end of the bag's first row, right is the first accessory.");
        Goes(43, 1, 0, 44, "And then the next.");
        Goes(43, 0, -1, 42, "Up from the first of them are the legs.");
        Goes(42, 0, -1, 41, "Then the body.");
        Goes(41, 0, -1, 40, "And the head.");
        Goes(40, 1, 0, Bag.FirstRingSlot, "Over the glass from the head is a ring.");
        Goes(46, 0, -1, 48, "Up from the last accessory are the artifacts.");
        Goes(47, 0, -1, Bag.FirstRingSlot + 1, "And over those the rings.");
        // Left of the bag are the recipes, and only there is another window gone to.
        Spot left = Navigation.Next(Spot.Slot(10), -1, 0, layout, slots);
        Check.That(left.Kind == SpotKind.Recipe, $"Left of the bag is the crafting ({left}).");
        IReadOnlyList<Spot> withSkills = layout.Focusable(Open.Bag | Open.Skills);
        Check.That(withSkills.All(static p => p.Kind != SpotKind.Slot || !Bag.IsGear(p.Index)), "With the skills shown, what is worn is not there to go to.");
        IReadOnlyList<Spot> buttons = layout.Focusable(Open.Paused);
        Check.Equal(Spot.PauseButton(1), Navigation.Next(Spot.PauseButton(0), 0, 1, layout, buttons), "In the pause menu, down is the next button.");
    }

    static readonly string[] ClientLayers = ["Art", "Rendering", "Ui", "Audio", "Input", "Client"];

    [Test]
    public static void TheClientsLayersNeverCallUp()
    {
        // Each folder of the client is a layer, named by its namespace: Program's is Game.Client.
        string[] folders = ["Art", "Rendering", "Ui", "Audio", "Input", "Program"];
        for (int lower = 0; lower < folders.Length; lower++)
        {
            foreach (string file in Directory.EnumerateFiles(Repo.PathOf("src", "Game.Client", folders[lower]), "*.cs", SearchOption.AllDirectories))
            {
                // What the code names, without its comments, which may name anything.
                string code = string.Join('\n', File.ReadAllLines(file).Select(line => line.Split("//")[0]));
                for (int higher = lower + 1; higher < ClientLayers.Length; higher++)
                    Check.That(!System.Text.RegularExpressions.Regex.IsMatch(code, $@"\bGame\.{ClientLayers[higher]}\b"),
                        $"{Path.GetFileName(file)} is in {folders[lower]} and must not name Game.{ClientLayers[higher]}, which is above it.");
            }
        }
    }
}
