// Nothing comes into view all at once (decision 0151; the owner, 25 December 2026: "it seems like some elements are loading after coming into view - this is not a good feel when playing!", "always load things at least up to 15
// tiles out of view in every direction"). What a window shows at its edge is to be what it shows of the same place in its middle: so each of the world's large places is drawn once as the broadest window sees it, and then through
// an ordinary window from places all round, at the same moment, and every pixel the two share is compared. Whatever were left out for being far off, looked for too near the view, lit only once it is well inside it, or not yet
// made, would show as a difference at the window's edge.

using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class InSightTests
{
    const int TS = World.TS, Wide = 427, High = 240, Broad = 2 * 27 * TS, Tall = 2 * 22 * TS;

    // How far in from its edge a window's rim goes, in art pixels: what has just come into sight; and how far apart two colours are that nobody can tell.
    const int Rim = 56, Same = 6;

    // From where round the middle of a place it is looked at, in art pixels.
    static (int X, int Y)[] From8() => [(-180, 0), (180, 0), (0, -200), (0, 200), (-200, -150), (150, 180), (90, -100), (-60, 90)];

    [Test]
    public static void NoPictureReachesFurtherThanIsLookedFor()
    {
        var art = new ArtLibrary();
        var far = new List<(int Side, int Up, int Down, string Name)>();
        foreach (TileKind kind in Tiles.All)
        {
            if (kind.Layer != TileLayer.Object || kind.Unseen) continue;
            (int side, int up, int down) = (0, 0, 0);
            for (int k = 0; k < ObjectArt.Pictures(kind.Id); k++)
            {
                (int left, int over, int right, int under) = art.Object(kind.Id, k).Reaches();
                (side, up, down) = (Math.Max(side, Math.Max(left, right)), Math.Max(up, over), Math.Max(down, under));
            }
            far.Add((side, up, down, kind.Name));
        }
        Console.WriteLine("  the broadest: " + string.Join(", ", far.OrderByDescending(static q => q.Side).Take(5).Select(static q => $"{q.Name} {q.Side}")));
        Console.WriteLine("  the tallest: " + string.Join(", ", far.OrderByDescending(static q => q.Up).Take(5).Select(static q => $"{q.Name} {q.Up}")));
        foreach ((int side, int up, int down, string name) in far)
            Check.That(Math.Max(side, Math.Max(up, down)) < WorldRenderer.Buffer * TS / 2, $"A {name} reaches {side} art pixels to a side, {up} up and {down} down from its foot: less than half as far as what stands is looked for past the view ({WorldRenderer.Buffer} tiles).");
    }

    [GpuTest]
    public static void WhatTheEdgeShowsIsWhatTheMiddleShows(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        using var broad = new GpuCanvas(renderer, Broad, Tall, depth: true);
        using var window = new GpuCanvas(renderer, Wide, High, depth: true);
        foreach (string place in new[] { "blushgrove", "amberhollow", "temple", "keepers", "starwell", "beach", "forest", "oasis", "grove", "strand", "stillfire", "silverlea", "warmwater", "whitefell", "reedmere", "underglow", "giants-sword", "isle-of-ruins", "palm-fall", "quiet-isle" })
        {
            var h = new Hands(NewGame.Start(1), art);
            GameSession session = h.Session;
            session.Spawning.Quiet = true;
            h.Say($"/go {place}").For(9);
            if (session.Tavern.State != null && place == "amberhollow") TavernViewTests.Turn(session, 20.2);
            h.For(1);
            (double cx, double cy) = (h.Player.Body.X, h.Player.Body.Y);
            using var drawn = new WorldRenderer(session.World, renderer, art);
            double clock = session.Clock;

            PixelCanvas From(GpuCanvas canvas, double x, double y, double seenX, double seenY)
            {
                h.Player.StandAt(x, y);
                Scene scene = h.Playing.Scene;
                scene.Shows(seenX, seenY);
                scene.Build(session, 1, showTarget: false, showPlayer: false);
                var view = new View(canvas.Width, canvas.Height, 1, (int)Math.Round(x) - canvas.Width / 2, (int)Math.Round(y) - canvas.Height / 2);
                drawn.Temple = scene.Temple;
                (drawn.Pool, drawn.InPool, drawn.Waters, drawn.Sea) = (scene.Pool, scene.InPool, scene.Waters, scene.Sea);
                // Twice: a window that has just been opened anywhere paints its moss over two frames (MossCover.MostAFrame).
                for (int k = 0; k < 2; k++)
                {
                    renderer.Begin(canvas);
                    drawn.Draw(view, clock, CollectionsMarshal.AsSpan(scene.Movers), CollectionsMarshal.AsSpan(scene.Lights));
                    renderer.End();
                }
                return canvas.Read();
            }

            // (Once for the waters to find their level, and once to look at.)
            From(broad, cx, cy, Broad / 2.0 + 8, Tall / 2.0 + 8);
            PixelCanvas whole = From(broad, cx, cy, Broad / 2.0 + 8, Tall / 2.0 + 8);
            Repo.SaveShot($"in-sight/{place}.png", whole);
            int most = 0, inside = 0;
            foreach ((int dx, int dy) in From8())
            {
                // (Not from where they would stand in moving water: their own ripples go out from there.)
                Scene now = h.Playing.Scene;
                if (now.Pool?.Wet(cx + dx, cy + dy) == true || now.Waters.Exists(w => w.Ready && w.Wet(cx + dx, cy + dy))) continue;
                PixelCanvas part = From(window, cx + dx, cy + dy, Wide / 2.0 + 24, High / 2.0 + 24);
                (int left, int top) = (Broad / 2 + dx - Wide / 2, Tall / 2 + dy - High / 2);
                int edge = 0;
                var shown = new PixelCanvas(Wide, High);
                for (int y = 0; y < High; y++)
                    for (int x = 0; x < Wide; x++)
                    {
                        Rgba a = part.GetPixel(x, y), b = whole.GetPixel(left + x, top + y);
                        int d = Math.Max(Math.Abs(a.R - b.R), Math.Max(Math.Abs(a.G - b.G), Math.Abs(a.B - b.B)));
                        if (d <= Same) continue;
                        // (Steam and mist keep off the face of whoever plays, and they stood in the middle when the whole of it was drawn.)
                        bool byThem = Math.Abs(left + x - Broad / 2) < 52 && Math.Abs(top + y - Tall / 2 + 12) < 52;
                        if (!byThem && (x < Rim || y < Rim || x >= Wide - Rim || y >= High - Rim)) edge++;
                        else inside++;
                        shown.SetPixel(x, y, new Rgba((byte)Math.Min(255, 60 + 3 * d), 40, 40));
                    }
                if (edge > 0) Repo.SaveShot($"in-sight/{place}-{dx}-{dy}.png", Pixels.Row(4, part, shown));
                most = Math.Max(most, edge);
                // A spark or two that drift may fall on either side of a pixel.
                Check.That(edge <= 6, $"At {place}, from ({dx}, {dy}) off its middle, a window shows at its edge what is shown there when it is the middle ({edge} pixels differ).");
            }
            Console.WriteLine($"    {place}: at most {most} pixels at a window's edge are not as they are in the middle, and {inside} well inside, which go by where the player stands");
        }
    }
}
