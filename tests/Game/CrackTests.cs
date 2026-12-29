// The cracks in what is being dug lie on that, and on nothing else (the owner, 28 December 2026: "Cracks when mining sometimes appear above player head though! Let's make sure this is layered correctly!"). Whoever stands before it, their tool too, is drawn over them; and
// they are dark where the rock is. Each case is played: somebody strikes a wall on each side of them, a tree from before and from behind, and boards they stand on; the frame before the first strike and the one after some are laid one on the other.
// build/shots/cracks/ has a close picture of each.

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

public static class CrackTests
{
    const int TS = World.TS;

    // A room of loam nine tiles across in stone, somebody in its middle at (0, 0) of it, with a torch in two corners.
    static Hands Room(out (int X, int Y) middle)
    {
        var h = new Hands(NewGame.Start(3));
        h.Session.Spawning.Quiet = true;
        World w = h.World;
        (int X, int Y) at = middle = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        for (int y = at.Y - 9; y <= at.Y + 9; y++)
            for (int x = at.X - 12; x <= at.X + 12; x++)
            {
                w.SetTile(TileLayer.Object, x, y, Tiles.None);
                w.SetTile(TileLayer.Floor, x, y, Tiles.None);
                w.SetTile(TileLayer.Ground, x, y, Tiles.StoneGround);
                w.SetTile(TileLayer.Wall, x, y, Math.Abs(x - at.X) <= 4 && Math.Abs(y - at.Y) <= 3 ? Tiles.None : Tiles.StoneWall);
            }
        w.SetTile(TileLayer.Object, at.X - 4, at.Y - 3, Tiles.Torch);
        w.SetTile(TileLayer.Object, at.X + 4, at.Y + 3, Tiles.Torch);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        return h;
    }

    // The world as the window shows it, with or without whoever plays.
    static PixelCanvas Drawn(Renderer2D renderer, GpuCanvas canvas, WorldRenderer world, Hands h, bool player)
    {
        List<Mover> movers = h.Playing.Scene.Movers;
        Mover[] all = [.. movers];
        if (!player) movers.RemoveAll(m => m.Order == WorldRenderer.PlayerOrder);
        renderer.Begin(canvas);
        h.Playing.DrawWorld(world, 0);
        renderer.End();
        movers.Clear();
        movers.AddRange(all);
        return canvas.Read();
    }

    [GpuTest]
    public static void CracksLieOnWhatIsDugAndNeverOnWhoDigsIt(Renderer2D renderer)
    {
        // Where somebody stands from the tile they strike, in tiles; what that is; and what stands there, or lies there.
        (string Name, double X, double Y, int Tx, int Ty, ushort Object, ushort Floor)[] cases =
        [
            ("wall-north", 0.5, -2.56, 0, -4, 0, 0), ("wall-south", 0.5, 3.4, 0, 4, 0, 0), ("wall-east", 4.55, 0.5, 5, 0, 0, 0), ("wall-west", -3.55, 0.5, -5, 0, 0, 0), ("wall-north-aslant", 0.95, -2.56, 0, -4, 0, 0),
            ("boulder-from-before", 0.5, 1.45, 0, 0, Tiles.Boulder, 0), ("boulder-from-behind", 0.5, -0.45, 0, 0, Tiles.Boulder, 0), ("tree-from-beside", 1.5, 0.75, 0, 0, Tiles.LeafTree, 0), ("tree-from-before", 0.6, 1.45, 0, 0, Tiles.LeafTree, 0),
            ("stone-tree", -0.5, 0.75, 0, 0, Tiles.OpalTree, 0), ("great-shell", -0.5, 0.35, 0, 0, Tiles.GreatFossil, 0), ("boards-underfoot", -0.15, 0.95, 0, 0, 0, Tiles.OakFloor),
        ];
        using var canvas = new GpuCanvas(renderer, Hands.Width, Hands.Height, depth: true);
        List<(string Name, int Over, int Astray)> wrong = [];
        foreach ((string name, double x, double y, int tx, int ty, ushort obj, ushort floor) in cases)
        {
            Hands h = Room(out (int X, int Y) at);
            using var world = new WorldRenderer(h.World, renderer, new ArtLibrary());
            // (What they stand behind is seen through, so that all of it looks otherwise while they are there: where they themselves are is told with nothing seen through.)
            using var whole = new WorldRenderer(h.World, renderer, new ArtLibrary()) { SeesThrough = false };
            TileKind kind = Tiles.Of(obj);
            for (int north = 0; north < kind.Deep && obj != 0; north++)
                for (int east = 0; east < kind.Wide; east++) h.World.SetTile(TileLayer.Object, at.X + tx + east, at.Y + ty - north, obj, Tiles.IsBroad[obj] ? Tiles.PartState(obj, east, north) : (byte)0);
            if (floor != 0)
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -2; dx <= 2; dx++) h.World.SetTile(TileLayer.Floor, at.X + dx, at.Y + dy, floor);
            h.Player.StandAt((at.X + x) * TS, (at.Y + y) * TS);
            // (A stone pick takes a board up at a stroke, and rings off a stone tree.)
            ushort pick = floor != 0 ? Items.WoodPick : obj == Tiles.OpalTree ? Items.BronzePick : Items.StonePick;
            h.Player.Bag.Put(0, new ItemStack(pick, 1));
            h.Hold(pick).PointAtTile(at.X + tx, at.Y + ty).For(3);
            // Some strikes, short of what breaks it; then their arm at rest again, and the chips fallen.
            h.Button();
            var hurt = new List<(TileLayer Layer, int X, int Y, double Left)>();
            Check.That(h.Until(() =>
            {
                h.Session.Digging.Hurt(hurt);
                return hurt.Count > 0 && hurt[0].Left < 0.7;
            }, 4), $"{name}: it is struck.");
            h.Button(false).For(1.2);
            h.Session.Digging.Hurt(hurt);
            Check.Equal(1, hurt.Count, $"{name}: one thing is hurt.");
            // The same moment four times: as it is, with nobody there, with no cracks, and with neither.
            PixelCanvas after = Drawn(renderer, canvas, world, h, player: true), nobody = Drawn(renderer, canvas, world, h, player: false);
            h.Playing.Scene.Cracks.Clear();
            PixelCanvas before = Drawn(renderer, canvas, world, h, player: true), without = Drawn(renderer, canvas, world, h, player: false);
            PixelCanvas them = Drawn(renderer, canvas, whole, h, player: true), gone = Drawn(renderer, canvas, whole, h, player: false);
            int cracked = 0, seen = 0, over = 0, astray = 0;
            View view = h.View;
            Rect tile = new(view.TileX(at.X + tx), view.TileY(at.Y + ty - kind.Deep + 1) - Look.TopRise * view.S, kind.Wide * TS * view.S, (kind.Deep * TS + Look.TopRise) * view.S);
            for (int py = 0; py < after.Height; py++)
                for (int px = 0; px < after.Width; px++)
                {
                    if (nobody.GetPacked(px, py) != without.GetPacked(px, py))
                    {
                        cracked++;
                        if (!tile.Contains(px, py)) astray++;
                    }
                    if (after.GetPacked(px, py) == before.GetPacked(px, py)) continue;
                    seen++;
                    if (them.GetPacked(px, py) != gone.GetPacked(px, py)) over++; // where their figure is
                }
            int s = view.S, cx = (int)view.TileX(at.X + tx) + 8 * s, cy = (int)view.TileY(at.Y + ty) + 8 * s;
            var close = new PixelCanvas(80 * s, 80 * s);
            close.DrawImage(after, -Num.Clamp(cx - 40 * s, 0, after.Width - 80 * s), -Num.Clamp(cy - 40 * s, 0, after.Height - 80 * s));
            Repo.SaveShot($"cracks/{name}.png", Pixels.Enlarged(close, 2));
            Console.WriteLine($"  {name}: {cracked} pixels of cracks, {seen} of them seen, {over} over whoever digs, {astray} off the tile");
            Check.That(cracked >= 8 * s * s, $"{name}: there are cracks ({cracked} pixels).");
            Check.That(seen > 0 || name == "wall-north" || name.EndsWith("-before"), $"{name}: and some of them are seen past whoever digs (who hides a tile that is right behind them).");
            if (over + astray > 0) wrong.Add((name, over, astray));
        }
        Check.That(wrong.Count == 0, "No crack is over whoever digs, nor off what is dug: " + string.Join(", ", wrong.Select(w => $"{w.Name} ({w.Over} over, {w.Astray} astray)")) + ".");
    }

    static double Light(Rgba c) => 0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B;

    // The kinds of rock there are, each with its cracks from a little hurt to nearly broken (rocks.png): they are seen in the darkest as well.
    [GpuTest]
    public static void TheyAreSeenInEveryRock(Renderer2D renderer)
    {
        using var canvas = new GpuCanvas(renderer, Hands.Width, Hands.Height, depth: true);
        ushort[] rocks = [Tiles.StoneWall, Tiles.MossrockWall, Tiles.BasaltWall, Tiles.SandstoneWall, Tiles.RimstoneWall, Tiles.SlateWall, Tiles.DeeprockWall, Tiles.WhiteMarbleWall, Tiles.RoseMarbleWall, Tiles.NavyMarbleWall];
        PixelCanvas? sheet = null;
        List<string> faint = [];
        for (int k = 0; k < rocks.Length; k++)
        {
            Hands h = Room(out (int X, int Y) at);
            using var world = new WorldRenderer(h.World, renderer, new ArtLibrary());
            for (int y = at.Y - 9; y <= at.Y + 9; y++)
                for (int x = at.X - 12; x <= at.X + 12; x++)
                    if (h.World.IsWall(x, y)) h.World.SetTile(TileLayer.Wall, x, y, rocks[k]);
            h.World.SetTile(TileLayer.Object, at.X, at.Y - 2, Tiles.Torch);
            h.Player.StandAt((at.X + 0.5) * TS, (at.Y + 1.5) * TS);
            h.For(1);
            List<Crack> cracks = h.Playing.Scene.Cracks;
            cracks.Clear();
            PixelCanvas before = Drawn(renderer, canvas, world, h, player: false);
            for (int stage = 1; stage <= 3; stage++) cracks.Add(new Crack(TileLayer.Wall, at.X - 4 + 2 * stage, at.Y - 4, stage));
            PixelCanvas after = Drawn(renderer, canvas, world, h, player: false);
            cracks.Clear();
            View view = h.View;
            int s = view.S, left = (int)view.TileX(at.X - 3), top = (int)view.TileY(at.Y - 5) + 8 * s, wide = 7 * TS * s, high = 40 * s;
            sheet ??= new PixelCanvas(2 * wide, (rocks.Length + 1) / 2 * high);
            var close = new PixelCanvas(wide, high);
            close.DrawImage(after, -left, -top);
            sheet.DrawImage(close, k % 2 * wide, k / 2 * high);
            // How far a pixel of a crack is from what it was, of those that changed.
            double far = 0;
            int changed = 0;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    Rgba a = before.GetPixel(left + x, top + y), b = after.GetPixel(left + x, top + y);
                    if (a == b) continue;
                    far += Math.Abs(Light(a) - Light(b));
                    changed++;
                }
            Console.WriteLine($"  {Tiles.Of(rocks[k]).Title}: {far / Math.Max(1, changed):0.0} of 255 from the rock, {changed / (s * s)} pixels");
            if (far < 6 * changed) faint.Add(Tiles.Of(rocks[k]).Title);
        }
        Repo.SaveShot("cracks/rocks.png", sheet!);
        Check.That(faint.Count == 0, "The cracks are seen in every rock; faint in " + string.Join(", ", faint) + ".");
    }
}
