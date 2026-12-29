// Creatures arriving from past what the window shows, played and looked at (decision 0062; engine guide §11: "for
// anything that moves, save frames and look at them in order"). In mossdeep, with the game's own spawn lines, the player
// stands still until a creature comes of itself: it comes in the band, 30 to 44 tiles away, with its middle off the
// window (what the test checks; the frame it came in is looked at). Then the player walks towards it until it stands in
// the light they carry. Every frame is drawn as the window draws it, the world dark past 28 tiles, with a caption
// saying where the creature is and whether it is on the window; the frames are saved to build/shots/living/, and a
// sheet of them, arrive-film.png.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SpawnFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void CreaturesArriveFromPastWhatTheWindowShows(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var hands = new Hands(NewGame.Start(1), art);
        GameSession s = hands.Session;
        using var shots = new WindowShots(renderer, art, hands, Repo.PathOf("build", "shots", "living"));
        hands.For(0.3).Say("/go mossdeep").For(0.5);
        var frames = new List<PixelCanvas> { shots.Save("arrive-0-mossdeep", pointer: false, caption: "In mossdeep, standing still: nothing roams yet") };

        (int X, int Y) Tile(double x, double y) => (Num.FloorToInt(x / TS), Num.FloorToInt(y / TS));
        bool OnScreen(Mob mob)
        {
            View view = hands.View;
            int sx = view.MoverX(mob.Body.X), sy = view.MoverY(mob.Body.Y);
            return sx >= 0 && sx < hands.Wide && sy >= 0 && sy < hands.High;
        }

        // Standing still in mossdeep until a creature comes that can be walked to: none is seen to come. (By no longer a way than that: one that is far off for a while is let go, decision 0063.)
        Mob? came = null;
        List<(int X, int Y)>? way = null;
        int seen = 0;
        // How far the creature is from the player, across or down, for the captions.
        int Far()
        {
            (int ax, int ay) = Tile(s.Player.Body.X, s.Player.Body.Y);
            (int bx, int by) = Tile(came!.Body.X, came.Body.Y);
            return Math.Max(Math.Abs(bx - ax), Math.Abs(by - ay));
        }
        bool found = hands.Until(() =>
        {
            foreach (Mob mob in s.Mobs.All)
            {
                if (!mob.Roaming || mob.Id < seen) continue;
                seen = mob.Id + 1;
                Check.That(!OnScreen(mob), $"A {mob.Kind.Name} came at {Tile(mob.Body.X, mob.Body.Y)}, out of sight.");
                way = Hands.WayTo(s.World, Tile(s.Player.Body.X, s.Player.Body.Y), (x, y) => Math.Abs(x - Tile(mob.Body.X, mob.Body.Y).X) <= 1 && Math.Abs(y - Tile(mob.Body.X, mob.Body.Y).Y) <= 1, furthest: 90);
                if (way != null)
                {
                    came = mob;
                    return true;
                }
            }
            return false;
        }, 240);
        Check.That(found && came != null, "In mossdeep, standing still, a creature came of itself that can be walked to.");
        (int px, int py) = Tile(s.Player.Body.X, s.Player.Body.Y);
        (int cx, int cy) = Tile(came!.Body.X, came.Body.Y);
        Console.WriteLine($"  living: a {came.Kind.Name} came at ({cx}, {cy}), {Math.Max(Math.Abs(cx - px), Math.Abs(cy - py))} tiles from the player, after {s.Clock:0} s of play; walking to it");
        frames.Add(shots.Save("arrive-1-came", pointer: false, caption: $"{s.Clock:0} s: a {came.Kind.Name} came {Far()} tiles off, off the window"));

        // Walking towards it, a frame every second or so, until it stands in the light the player carries: in the dark
        // nothing is seen but what glows, so it is seen only there.
        bool Seen()
        {
            double dx = came.Body.X - s.Player.Body.X, dy = came.Body.Y - s.Player.Body.Y;
            return OnScreen(came) && dx * dx + dy * dy <= 3.0 * TS * 3.0 * TS;
        }
        int shot = 2;
        string Where() => $"{s.Clock:0} s: the {came.Kind.Name} is {Far()} tiles off, " + (Seen() ? "in the carried light" : OnScreen(came) ? "on the window, in the dark" : "off the window");
        for (int step = 0; step < 120 && !Seen(); step++)
        {
            (int X, int Y) target = Tile(came.Body.X, came.Body.Y);
            way = Hands.WayTo(s.World, Tile(s.Player.Body.X, s.Player.Body.Y), (x, y) => Math.Abs(x - target.X) <= 1 && Math.Abs(y - target.Y) <= 1, furthest: 300);
            if (way == null || way.Count == 0) break;
            hands.Follow(way.Take(4).ToList(), stop: Seen, secondsATile: 0.5);
            if (step % 3 == 2 || Seen()) frames.Add(shots.Save($"arrive-{shot++}", pointer: false, caption: Where()));
        }
        Check.That(Seen() && s.Mobs.All.Contains(came), "Walking towards it, the player comes to see it in the light they carry.");
        hands.For(0.5);
        frames.Add(shots.Save($"arrive-{shot}", pointer: false, caption: Where()));

        // The sheet: the frames at half size, three to a row.
        var rows = new List<PixelCanvas>();
        for (int i = 0; i < frames.Count; i += 3)
            rows.Add(Pixels.Row(6, [.. frames.Skip(i).Take(3).Select(f => Pixels.Shrunk(f, 2))]));
        string path = Repo.SaveShot("living/arrive-film.png", Pixels.Column(6, [.. rows]));
        Console.WriteLine($"  living: {frames.Count} frames; the film is {path}");
    }
}
