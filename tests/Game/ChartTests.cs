// The player's map (decision 0155): what goes on it as they walk, and what does not; that it is kept and comes back; and how its sheet looks (build/shots/map/).

using Engine;
using Engine.Graphics;
using Engine.Input;
using Engine.Platform;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ChartTests
{
    const int TS = World.TS;

    // Two rooms with a wall between them, a door shut in it, and a third room beside.
    static Play Rooms() => new(new TextMap(
        "#############",
        "#....#......#",
        "#....#......#",
        "#..@.#......#",
        "#....#......#",
        "#....########",
        "#....#......#",
        "#############"));

    [Test]
    public static void ItShowsWhatCanBeSeenFromWhereTheyStood()
    {
        Play p = Rooms();
        p.Step(0.5);
        Chart chart = p.Session.Chart;
        Check.Equal(Tiles.EarthGround, chart.At(1, 1), "The room they stand in is on it, to its far corner.");
        Check.Equal(p.World.GetTile(TileLayer.Wall, 0, 0), chart.At(0, 0), "So is the wall round it.");
        Check.Equal(Tiles.None, chart.At(8, 2), "The room behind the wall is not.");
        int version = chart.Version;
        p.Step(2);
        Check.Equal(version, chart.Version, "Standing about puts nothing more on it.");

        // Where the wall is dug through, one sees on.
        p.World.SetTile(TileLayer.Wall, 5, 3, Tiles.None);
        p.Step(1.5);
        Check.Equal(Tiles.EarthGround, chart.At(8, 2), "Through a hole in the wall the next room is seen.");
        Check.Equal(Tiles.None, chart.At(8, 6), "The third is still hidden.");
        // What is built afterwards is seen too, for whoever stands by.
        p.World.SetTile(TileLayer.Object, 2, 2, Tiles.Workbench);
        p.Step(1.5);
        Check.Equal(Tiles.Workbench, chart.At(2, 2), "What stands in the way is on it.");
    }

    [Test]
    public static void NobodySeesThroughAShutDoor()
    {
        Play p = Rooms();
        p.World.SetTile(TileLayer.Wall, 5, 3, Tiles.None);
        p.World.SetTile(TileLayer.Object, 5, 3, Tiles.OakDoor);
        p.Player.StandAt(1.5 * TS, 1.5 * TS);
        p.Step(1);
        Check.Equal(Tiles.OakDoor, p.Session.Chart.At(5, 3), "The door is on it.");
        Check.Equal(Tiles.None, p.Session.Chart.At(8, 2), "What is behind it is not.");
    }

    [Test]
    public static void PlacesAreFoundAndMarksAreSet()
    {
        var h = new Hands(NewGame.Start(1));
        Chart chart = h.Session.Chart;
        Check.Equal(0, chart.Places.Count, "Nothing has been found to begin with.");
        h.Say("/go amberhollow").For(1);
        Check.That(chart.Found("amberhollow") && !chart.Found("blushgrove"), "One has found the hollow by standing in it, and nothing else.");
        int many = chart.Places.Count;
        h.Say("/go blushgrove").For(1).Say("/go amberhollow").For(1);
        Check.Equal(1, chart.Places.Count(static q => q.Name == "amberhollow"), "It is found once, however often one comes.");
        Check.Equal(many + 1, chart.Places.Count, "And the grove is found beside it.");
        foreach (ChartPlace place in chart.Places) Check.That(MapArt.Has(place.Name) || place.Name == "gate", $"There is a picture for the {place.Name}.");

        // A rare room in the rock is a place; one of its ordinary ones is none.
        many = chart.Places.Count;
        h.Say("/go stone-forest").For(1).Say("/go white-marble-hall").For(1).Say("/go rimstone-pools").For(1);
        Check.That(chart.Found("stone-forest") && chart.Found("white-marble-hall") && chart.Places.Count == many + 2, "The stone forest and the hall of marble are on it, and the pools are not.");
        foreach (StructureKind kind in Structures.All.Where(static k => k.Sites.Any(static q => q.InMass.Length > 0 && q.Weight == 0))) Check.That(MapArt.Has(kind.Name), $"There is a picture for the {kind.Name}.");

        chart.Mark(10, 10, 2);
        chart.Mark(40, 10, 2);
        Check.Equal(2, chart.Marks.Count, "Two marks.");
        chart.Mark(11, 9, 2);
        Check.That(chart.Marks.SequenceEqual([(40, 10)]), "A mark set on another takes it away.");
        for (int k = 0; k < 20; k++) chart.Mark(100 + 10 * k, 0, 2);
        Check.Equal(Chart.MarksMost, chart.Marks.Count, "There are never more than so many: the oldest goes.");
    }

    [Test]
    public static void ItIsKeptAndComesBack()
    {
        using var temp = new TempFolder("chart");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        for (int k = 0; k < 90; k++) s.Step();
        s.Chart.Mark(5, -7, 1);
        s.Chart.Look(3, 1);
        (int X, int Y, int Wide, int High) all = s.Chart.Bounds!.Value;
        ushort[] was = new ushort[all.Wide * all.High], now = new ushort[was.Length];
        s.Chart.Copy(all.X, all.Y, all.Wide, all.High, was);
        Check.That(was.Any(static q => q != Tiles.None), "Something is on it.");
        Check.That(first.Saving.SaveNow().Done && !s.Chart.Unsaved, "It is saved.");
        // What is seen after that is not in it, and does not change what was handed over.
        first.Dispose();

        string file = Path.Combine(SavedGame.FolderOf(storage, "w"), ChartFile.Name);
        using (OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2))
        {
            again.Session.Chart.Copy(all.X, all.Y, all.Wide, all.High, now);
            Check.That(was.SequenceEqual(now), "It comes back as it was, tile for tile.");
            Check.That(again.Session.Chart.Marks.SequenceEqual([(5, -7)]) && again.Notices.Count == 0, "And so do the marks.");
            Check.That(again.Saving.SaveNow().Done, "It can be saved again.");
        }

        // A map that cannot be read is begun again, and the world is none the worse.
        File.WriteAllBytes(file, [1, 2, 3]);
        File.Delete(file + Storage.Backup);
        using OpenedWorld without = SavedGame.Open(storage, "w", newSeed: 2);
        Check.That(without.Session.World.Seed == 1 && without.Notices.Any(static n => n.Contains("map", StringComparison.Ordinal)), $"The world opens, and says that the map is lost: {string.Join(" | ", without.Notices)}");
        Check.Equal(Tiles.None, without.Session.Chart.At(0, 0), "Nothing is on it.");
        for (int k = 0; k < 90; k++) without.Session.Step();
        Check.That(without.Session.Chart.At(0, 0) != Tiles.None, "It is drawn anew as they look about.");
    }

    [Test]
    public static void TheWorldStandsStillBehindIt()
    {
        var h = new Hands(NewGame.Start(1));
        h.For(0.5);
        h.Tap(Keys.M).For(0.2);
        Check.That(h.Interface.MapOpen && h.Interface.Still && !h.Interface.Paused, "M takes out the map.");
        long stood = h.Session.TickNo;
        (double x, double y) = (h.Player.Body.X, h.Player.Body.Y);
        double mapX = h.Interface.MapAt.X;
        h.Down(Keys.D).For(0.4).Up(Keys.D);
        Check.That(h.Session.TickNo == stood && h.Player.Body.X == x && h.Player.Body.Y == y, "Nothing goes on behind it, and nobody walks.");
        Check.That(h.Interface.MapAt.X > mapX + 1, "The keys that walk move the map.");
        h.Tap(Keys.Space).For(0.05);
        Check.That(Math.Abs(h.Interface.MapAt.X - x / TS) < 0.01, "Space goes back to where they are.");

        // A click marks, a drag moves.
        Rect paper = h.Layout.Map;
        h.ClickAt(new Rect(paper.CenterX + 60, paper.CenterY, 2, 2)).For(0.05);
        Check.Equal(1, h.Session.Chart.Marks.Count, "A click sets a mark.");
        (double wantX, _) = h.Interface.MapTile(paper.CenterX + 61, paper.CenterY + 1);
        Check.Equal((int)Math.Floor(wantX), h.Session.Chart.Marks[0].X, "It is where one pointed.");
        h.ClickAt(new Rect(paper.CenterX + 60, paper.CenterY, 2, 2)).For(0.05);
        Check.Equal(0, h.Session.Chart.Marks.Count, "Another click there takes it away.");
        int zoom = h.Interface.MapAt.Zoom;
        (double atX, double atY) = h.Interface.MapTile(h.Mouse.X, h.Mouse.Y);
        h.Turn(1).For(0.05);
        (double thenX, double thenY) = h.Interface.MapTile(h.Mouse.X, h.Mouse.Y);
        Check.That(h.Interface.MapAt.Zoom > zoom && Math.Abs(atX - thenX) < 0.6 && Math.Abs(atY - thenY) < 0.6, "The wheel goes nearer where the pointer is.");

        h.Tap(Keys.Escape).For(0.2);
        Check.That(!h.Interface.MapOpen && !h.Interface.Paused && h.Session.TickNo > stood, "Escape puts it away, and the world goes on.");
        h.Tap(Keys.M).For(0.1).Tap(Keys.M).For(0.2);
        Check.That(!h.Interface.MapOpen, "So does M.");
    }

    [GpuTest]
    public static void AFrameOfItMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.Say("/go amberhollow").For(1);
        h.Session.Chart.Mark((int)(h.Player.Body.X / TS) + 5, (int)(h.Player.Body.Y / TS) + 5, 0);
        h.Tap(Keys.M).For(0.1).Turn(1).For(0.1);
        Check.That(h.Interface.MapOpen, "The map is out.");
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: false);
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
        for (int i = 0; i < 60; i++) Frame();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 240; i++) Frame();
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "240 frames of the map make nothing new, in bytes all told.");
    }

    [GpuTest]
    public static void TheWindow(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: true, ["map", "window"]) { Step = 30 };
        film.Cut();
        Hands h = film.Hands;
        foreach (string place in (string[])["blushgrove", "meadow", "skywell", "beach", "amberhollow"])
        {
            h.Say("/go " + place).For(1.5);
            int px = (int)(h.Player.Body.X / TS), py = (int)(h.Player.Body.Y / TS);
            for (int y = py - 56; y <= py + 56; y += 5)
                for (int x = px - 60; x <= px + 60; x += 5)
                    if (h.World.ChunkAt(x, y) != null && h.World.IsOpen(x, y)) h.Session.Chart.Look(x, y);
        }
        h.Session.Chart.Mark((int)(h.Player.Body.X / TS) - 42, (int)(h.Player.Body.Y / TS) + 20, 0);
        h.For(1);
        film.Scene("01");
        h.For(0.5);
        h.Tap(Keys.M).For(1);
        h.PointAtScreen(700, 300).For(1);
        h.ClickAt(new Rect(400, 480, 2, 2)).For(0.5);
        h.PointAtScreen(660, 200).For(0.2).Turn(1).For(0.5).Turn(1).For(1);
        h.PointAtScreen(700, 400).For(0.2).Turn(-1).For(0.2).Turn(-1).For(0.2).Turn(-1).For(1);
        film.Cut();
    }

    [Test]
    public static void HowItLooks()
    {
        var h = new Hands(NewGame.Start(1));
        var inks = new MapInks(new ArtLibrary());
        var sheet = new MapSheet(inks);
        foreach (string place in (string[])["start", "amberhollow", "blushgrove", "meadow", "skywell", "beach"])
        {
            if (place != "start") h.Say("/go " + place).For(1);
            h.For(1);
            // Everything that is in the world round them is walked.
            int px = (int)(h.Player.Body.X / TS), py = (int)(h.Player.Body.Y / TS);
            for (int y = py - 56; y <= py + 56; y += 5)
                for (int x = px - 60; x <= px + 60; x += 5)
                    if (h.World.ChunkAt(x, y) != null && h.World.IsOpen(x, y)) h.Session.Chart.Look(x, y);
            foreach (int zoom in (int[])[2, 4])
            {
                sheet.Paint(h.Session.Chart, px * zoom - 200, py * zoom - 107, zoom, 400, 214);
                var large = new PixelCanvas(1200, 642);
                for (int y = 0; y < 642; y++)
                    for (int x = 0; x < 1200; x++) large.SetPixel(x, y, sheet.Picture.GetPixel(x / 3, y / 3));
                Repo.SaveShot($"map/{place}-{zoom}.png", large);
            }
        }
    }
}
