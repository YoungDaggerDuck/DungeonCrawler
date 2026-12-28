// What stands in a hole dug into rock, with rock before it: the top of the wall south of it hides it to half a tile (decision 0021), a torch as much as whoever plays (the owner, 28 December 2026, of a mock-up that had it wrong: "the torch shows above the tile below it? When it
// should be half hidden"). A torch, a boulder and somebody stand in such holes, dug from a room; what shows of each is what is higher than half a tile. build/shots/behind/ has a close picture of each.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BehindWallsTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void WhatStandsInAHoleIsHalfHiddenByTheRockBeforeIt(Renderer2D renderer)
    {
        using var canvas = new GpuCanvas(renderer, Hands.Width, Hands.Height, depth: true);
        foreach ((string name, ushort obj) in new[] { ("torch", Tiles.Torch), ("boulder", Tiles.Boulder), ("somebody", (ushort)0) })
        {
            var h = new Hands(NewGame.Start(3));
            h.Session.Spawning.Quiet = true;
            World w = h.World;
            (int X, int Y) at = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
            // A room, a way dug north out of it, and at its end a hole to the east: (at.X + 1, at.Y - 3), rock south of it.
            for (int y = at.Y - 10; y <= at.Y + 9; y++)
                for (int x = at.X - 12; x <= at.X + 12; x++)
                {
                    w.SetTile(TileLayer.Object, x, y, Tiles.None);
                    w.SetTile(TileLayer.Floor, x, y, Tiles.None);
                    w.SetTile(TileLayer.Ground, x, y, Tiles.StoneGround);
                    bool open = (Math.Abs(x - at.X) <= 4 && y >= at.Y && y <= at.Y + 4) || (x == at.X && y >= at.Y - 3 && y < at.Y) || (x == at.X + 1 && y == at.Y - 3);
                    w.SetTile(TileLayer.Wall, x, y, open ? Tiles.None : Tiles.StoneWall);
                }
            w.SetTile(TileLayer.Object, at.X - 2, at.Y + 1, Tiles.Torch);
            (int hx, int hy) = (at.X + 1, at.Y - 3);
            h.Player.StandAt((at.X + 0.5) * TS, (at.Y + 0.6) * TS);
            using var world = new WorldRenderer(w, renderer, new ArtLibrary());
            h.For(0.6);
            PixelCanvas Seen()
            {
                renderer.Begin(canvas);
                h.Playing.DrawWorld(world, 0);
                renderer.End();
                return canvas.Read();
            }
            PixelCanvas without = Seen();
            if (obj != 0) w.SetTile(TileLayer.Object, hx, hy, obj);
            else h.Player.StandAt((hx + 0.5) * TS, (hy + 0.9) * TS);
            h.For(0.4);
            PixelCanvas with = Seen();
            if (obj == 0) // (the view goes with whoever plays: the same moment, with them left out)
            {
                h.Playing.Scene.Movers.RemoveAll(m => m.Order == WorldRenderer.PlayerOrder);
                without = Seen();
            }
            View view = h.View;
            int s = view.S, left = (int)view.TileX(hx), foot = (int)view.TileY(hy + 1);
            // The rock's top before it, half a tile high: the rows from half a tile over the hole's south side down to it. Nothing of what stands there is in them: they are as they are with nothing there, but for the light.
            Rgba Tone(PixelCanvas of, int px, int py) => of.GetPixel(px, py);
            int odd = 0, seen = 0;
            for (int py = foot - 7 * s; py < foot; py += s)
                for (int px = left + 3 * s; px < left + 13 * s; px += s)
                {
                    // A pixel of the same place under more light has the same colour, only lighter: what is of another thing has another.
                    Rgba a = Tone(with, px, py), b = Tone(without, px, py);
                    if (Hue(a) is { } u && Hue(b) is { } v && Math.Abs(u.R - v.R) + Math.Abs(u.B - v.B) > 0.30) odd++;
                }
            for (int py = foot - 18 * s; py < foot - 8 * s; py += s)
                for (int px = left + 3 * s; px < left + 13 * s; px += s)
                    if (Tone(with, px, py).Packed != Tone(without, px, py).Packed) seen++;
            var close = new PixelCanvas(96 * s, 96 * s);
            close.DrawImage(with, -(left - 44 * s), -(foot - 48 * s));
            Repo.SaveShot($"behind/{name}.png", Pixels.Enlarged(close, 2));
            Console.WriteLine($"  {name}: {odd} of 70 places of the rock before it are of another colour, {seen} of 100 over it show it");
            Check.That(odd <= 3, $"{name}: the rock before it is whole ({odd} places are not).");
            Check.That(seen >= 40, $"{name}: and over it, it is seen ({seen}).");
        }
    }

    // A colour's share of red and of blue, or nothing for one too dark to say.
    static (double R, double B)? Hue(Rgba c) => c.R + c.G + c.B < 45 ? null : ((double)c.R / (c.R + c.G + c.B), (double)c.B / (c.R + c.G + c.B));
}
