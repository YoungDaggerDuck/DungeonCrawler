// What a window shows (decision 0062): creatures come 30 to 44 tiles from the player on every window, so no window
// shows the world as far as that. A window wider or taller than 28 tiles each way allows is drawn a step larger
// (Camera.Floor), and past 28 tiles from where the player is drawn the world is dark (WorldRenderer.ShownOn), which paints
// nothing on any of these, since the camera is on the player whatever is open (decision 0248). At every shape from the least window to 32:9, with each window of the interface open.
// The sheet to look at is ViewFilmTests'.

using Engine;
using Engine.Testing;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ViewTests
{
    const int TS = World.TS;

    /// <summary>The windows looked at: 4:3, 16:9, 21:9 and 32:9, the least, a short wide one and a tall one.</summary>
    public static readonly (int W, int H)[] Windows =
    [
        (1024, 768), (1600, 1200), (1280, 720), (1920, 1080), (3840, 2160), (2560, 1080), (3440, 1440), (3840, 1080), (5120, 1440),
        (640, 360), (1920, 620), (1080, 1920),
    ];

    // The scale before this milestone: the window's own fit, with no floor.
    static int Before(int w, int h) => Num.Clamp(Num.RoundToInt(Math.Min(h / 250.0, w / 330.0)), 2, 12);

    // The interface's windows, opened from nothing by their keys.
    static readonly (string Name, Keys[] Keys, Open Open)[] States =
    [
        ("nothing open", [], Open.None), ("the bag", [Keys.Tab], Open.Bag), ("the bag, by its other key", [Keys.C], Open.Bag),
        ("the chat", [Keys.Enter], Open.Chat), ("paused", [Keys.Escape], Open.Paused),
    ];

    [Test]
    public static void NoWindowShowsTheWorldAsFarAsTheBand()
    {
        foreach ((int w, int hi) in Windows)
        {
            int s = Camera.ScaleFor(w, hi);
            Check.That(w / (2.0 * s) <= Spawning.Shown * TS && hi / (2.0 * s) <= Spawning.Shown * TS,
                $"At {w} by {hi}, the scale of {s} shows no more than {Spawning.Shown} tiles from the middle across or down.");
            bool usual = Math.Abs(w * 9 - hi * 16) <= 16 || Math.Abs(w * 3 - hi * 4) <= 4;
            if (usual) Check.Equal(Before(w, hi), s, $"At {w} by {hi}, a usual shape, the scale is what it was.");
        }
        Check.Equal(5, Camera.ScaleFor(3840, 1080), "A window of 32:9, 3840 by 1080, is drawn a step larger: 5, where it was 4.");
        Check.Equal(3, Camera.ScaleFor(1920, 620), "A short wide window, 1920 by 620, is drawn at 3, where it was 2.");
        Check.That(Camera.ScaleFor(3840, 1080, -3) >= Camera.Floor(3840, 1080), "No zoom takes the scale below the floor.");

        var dark = new List<string>();
        foreach ((int w, int hi) in Windows)
            foreach ((string name, Keys[] keys, Open open) in States)
            {
                var h = new Hands(NewGame.Start(1), wide: w, high: hi);
                h.Session.Spawning.Quiet = true;
                h.For(0.2);
                foreach (Keys key in keys) h.Tap(key);
                h.For(1.5);
                Check.Equal(open, h.Interface.Open & ~Open.Skills, $"At {w} by {hi}, {name} is open.");
                (double px, double py) = (h.Playing.Scene.PlayerX, h.Playing.Scene.PlayerY);
                View view = h.View;
                Rect shown = WorldRenderer.ShownOn(view, px, py);
                // What of the world shows is the window within the square: no pixel of it farther than Shown tiles.
                double left = (shown.X + view.CamX) / view.S, right = (shown.Right + view.CamX) / view.S;
                double top = (shown.Y + view.CamY) / view.S, bottom = (shown.Bottom + view.CamY) / view.S;
                double reach = Spawning.Shown * TS + 1;
                Check.That(px - left <= reach && right - px <= reach && py - top <= reach && bottom - py <= reach,
                    $"At {w} by {hi} with {name}, the world shown reaches no farther than {Spawning.Shown} tiles from the player.");
                bool all = shown.X <= 0 && shown.Y <= 0 && shown.Right >= w && shown.Bottom >= hi;
                if (open == Open.None) Check.That(all, $"At {w} by {hi} with nothing open, the dark paints nothing: the whole window is within {Spawning.Shown} tiles.");
                bool usual = Math.Abs(w * 9 - hi * 16) <= 16 || Math.Abs(w * 3 - hi * 4) <= 4;
                if (usual) Check.That(all, $"At {w} by {hi}, a usual shape, with {name} the dark paints nothing.");
                if (!all)
                {
                    double farthest = Math.Max(Math.Max(px - view.Left, view.Right - px), Math.Max(py - view.Top, view.Bottom - py)) / TS;
                    dark.Add($"{w}x{hi} {name} (the window reaches {farthest:0.0} tiles)");
                }
            }
        Console.WriteLine($"  views: dark past {Spawning.Shown} tiles at: {string.Join("; ", dark)}");
        Check.Equal(0, dark.Count, "The camera is on the player whatever is open (decision 0248), so there is no dark at the edge of any window.");
    }
}
