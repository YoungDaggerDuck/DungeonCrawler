// What the player builds, as the game shows it (decisions 0109 to 0111): saved to build/shots/build/ to be looked at. A
// farmstead and a keep by day and by torchlight, each floor, each fence joined every way beside the game's own blocks, and
// the icons. And the game's own blocks alone at one pixel to an art pixel, for the mock-ups to be set beside
// (tools/mockups/look_fences2.py): walls/blocks-1x.png.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class BuildKitShots
{
    const int TS = World.TS;

    static World Meadow(int wide, int high, ushort ground)
    {
        var world = new World(5);
        for (int cy = -1; cy <= high / Chunk.Size + 1; cy++)
            for (int cx = -1; cx <= wide / Chunk.Size + 1; cx++)
            {
                var chunk = new Chunk(cx, cy);
                Array.Fill(chunk.Tiles(TileLayer.Ground), ground);
                world.AddChunk(chunk);
            }
        return world;
    }

    static void Line(World world, TileLayer layer, ushort kind, int x0, int y0, int x1, int y1)
    {
        for (int y = Math.Min(y0, y1); y <= Math.Max(y0, y1); y++)
            for (int x = Math.Min(x0, x1); x <= Math.Max(x0, x1); x++) world.SetTile(layer, x, y, kind);
    }

    static void Ring(World world, TileLayer layer, ushort kind, int x0, int y0, int x1, int y1)
    {
        Line(world, layer, kind, x0, y0, x1, y0);
        Line(world, layer, kind, x0, y1, x1, y1);
        Line(world, layer, kind, x0, y0, x0, y1);
        Line(world, layer, kind, x1, y0, x1, y1);
    }

    static void Clear(World world, TileLayer layer, params (int X, int Y)[] places)
    {
        foreach ((int x, int y) in places) world.SetTile(layer, x, y, Tiles.None);
    }

    static World Farmstead()
    {
        World w = Meadow(30, 17, Tiles.SkyGrass);
        Line(w, TileLayer.Floor, Tiles.OakFloor, 17, 3, 25, 7);
        Line(w, TileLayer.Floor, Tiles.OakFloor, 20, 8, 20, 9);
        Ring(w, TileLayer.Wall, Tiles.TimberWall, 16, 2, 26, 8);
        Clear(w, TileLayer.Wall, (20, 8));
        foreach ((int x, int y) in new[] { (22, 3), (22, 4), (22, 7) }) w.SetTile(TileLayer.Wall, x, y, Tiles.TimberWall);
        Ring(w, TileLayer.Object, Tiles.PicketFence, 16, 9, 26, 12);
        Line(w, TileLayer.Object, Tiles.None, 17, 9, 25, 9);
        Clear(w, TileLayer.Object, (20, 12));
        ushort[] flowers = Tiles.FlowerKinds;
        for (int x = 17; x <= 25; x++)
            for (int y = 10; y <= 11; y++)
                if (x is not (19 or 20 or 21)) w.SetTile(TileLayer.Object, x, y, flowers[(x * 3 + y * 5) % 6]);
        Ring(w, TileLayer.Object, Tiles.Fence, 2, 2, 12, 8);
        Clear(w, TileLayer.Object, (7, 8), (8, 8));
        w.SetTile(TileLayer.Object, 4, 5, Tiles.LeafTree);
        w.SetTile(TileLayer.Object, 10, 4, Tiles.Boulder);
        Ring(w, TileLayer.Object, Tiles.WattleFence, 2, 11, 7, 15);
        Clear(w, TileLayer.Object, (5, 11));
        Line(w, TileLayer.Object, Tiles.Fence, 10, 15, 27, 15);
        Line(w, TileLayer.Object, Tiles.Fence, 10, 12, 10, 15);
        w.SetTile(TileLayer.Object, 13, 12, Tiles.Birch);
        w.SetTile(TileLayer.Object, 28, 12, Tiles.LeafTree);
        w.SetTile(TileLayer.Object, 20, 8, Tiles.OakDoor);
        w.SetTile(TileLayer.Wall, 22, 5, Tiles.TimberWall);
        w.SetTile(TileLayer.Object, 22, 6, Tiles.OakDoor);
        foreach ((int x, int y) in new[] { (19, 9), (21, 9), (18, 4), (24, 4), (9, 11), (3, 9) }) w.SetTile(TileLayer.Object, x, y, Tiles.Torch);
        return w;
    }

    static World Keep()
    {
        World w = Meadow(30, 17, Tiles.SkyGrass);
        Line(w, TileLayer.Floor, Tiles.CherryFloor, 12, 2, 19, 5);
        Line(w, TileLayer.Floor, Tiles.CherryFloor, 15, 6, 16, 7);
        Ring(w, TileLayer.Wall, Tiles.CastleWall, 11, 1, 20, 6);
        Clear(w, TileLayer.Wall, (15, 6), (16, 6));
        Line(w, TileLayer.Floor, Tiles.PineFloor, 3, 4, 7, 7);
        Ring(w, TileLayer.Wall, Tiles.CastleWall, 2, 3, 8, 8);
        Clear(w, TileLayer.Wall, (5, 8));
        w.SetTile(TileLayer.Floor, 5, 8, Tiles.PineFloor);
        Line(w, TileLayer.Floor, Tiles.PalmFloor, 23, 4, 27, 7);
        Ring(w, TileLayer.Wall, Tiles.TimberWall, 22, 3, 28, 8);
        Clear(w, TileLayer.Wall, (25, 8));
        w.SetTile(TileLayer.Floor, 25, 8, Tiles.PalmFloor);
        foreach ((int x, int y, ushort door) in new[] { (15, 6, Tiles.CastleDoor), (16, 6, Tiles.CastleDoor), (5, 8, Tiles.PineDoor), (25, 8, Tiles.CherryDoor), (2, 5, Tiles.PineDoor) })
        {
            w.SetTile(TileLayer.Wall, x, y, Tiles.None);
            w.SetTile(TileLayer.Object, x, y, door);
        }
        // A bastion three deep: what lies inside a thick wall is paved.
        Line(w, TileLayer.Wall, Tiles.CastleWall, 2, 11, 5, 14);
        Line(w, TileLayer.Wall, Tiles.CastleWall, 6, 12, 13, 12);
        Line(w, TileLayer.Wall, Tiles.CastleWall, 18, 12, 27, 12);
        Line(w, TileLayer.Object, Tiles.Fence, 14, 12, 17, 12);
        Line(w, TileLayer.Object, Tiles.WattleFence, 8, 13, 8, 15);
        Line(w, TileLayer.Object, Tiles.PicketFence, 24, 13, 24, 15);
        foreach ((int x, int y) in new[] { (14, 7), (17, 7), (13, 3), (18, 3), (4, 5), (26, 5), (12, 10), (19, 10), (10, 14), (21, 14) }) w.SetTile(TileLayer.Object, x, y, Tiles.Torch);
        return w;
    }

    static void Save(string name, World world, int wide, int high)
    {
        var art = new ArtLibrary();
        PixelCanvas picture = Overview.Paint(world, art, 0, 0, wide, high);
        Repo.SaveShot($"build/{name}.png", Pixels.Enlarged(picture, 4));
        Repo.SaveShot($"build/{name}-lit.png", Pixels.Enlarged(ArtLab.Subjects.Lit(world, picture, 0, 0, wide, high), 4));
    }

    [Test]
    public static void WhatThePlayerBuildsAsTheGameShowsIt()
    {
        Save("farmstead", Farmstead(), 30, 17);
        Save("keep", Keep(), 30, 17);
        World dark = Farmstead();
        for (int y = -16; y < 32; y++)
            for (int x = -16; x < 47; x++) dark.SetTile(TileLayer.Ground, x, y, Tiles.EarthGround);
        Save("farmstead-in-a-cave", dark, 30, 17);

        // Every way a fence joins, beside a block of the game's own.
        World ways = Meadow(26, 16, Tiles.SkyGrass);
        int row = 0;
        foreach (ushort kind in new[] { Tiles.Fence, Tiles.PicketFence, Tiles.WattleFence })
        {
            int y = 1 + row++ * 5;
            ways.SetTile(TileLayer.Object, 1, y, kind);
            Line(ways, TileLayer.Object, kind, 3, y, 8, y);
            Line(ways, TileLayer.Object, kind, 3, y, 3, y + 3);
            Line(ways, TileLayer.Object, kind, 6, y, 6, y + 3);
            Line(ways, TileLayer.Object, kind, 8, y, 8, y + 3);
            Line(ways, TileLayer.Object, kind, 3, y + 3, 8, y + 3);
            Line(ways, TileLayer.Object, kind, 10, y + 1, 14, y + 1);
            ways.SetTile(TileLayer.Wall, 15, y + 1, Tiles.StoneWall);
            Line(ways, TileLayer.Object, kind, 17, y, 17, y + 2);
            ways.SetTile(TileLayer.Wall, 17, y + 3, Tiles.CastleWall);
            Line(ways, TileLayer.Object, kind, 19, y + 2, 21, y + 2);
            ways.SetTile(TileLayer.Wall, 20, y + 1, Tiles.TimberWall);
            ways.SetTile(TileLayer.Wall, 23, y + 1, Tiles.EarthWall);
            ways.SetTile(TileLayer.Wall, 24, y + 1, Tiles.CastleWall);
        }
        Save("joins", ways, 26, 16);

        var art = new ArtLibrary();
        ushort[] items = [Items.Wood, Items.PalmWood, Items.CherryWood, Items.PineWood, Items.Fence, Items.PicketFence, Items.WattleFence, Items.OakFloor, Items.PalmFloor, Items.CherryFloor, Items.PineFloor, Items.CastleWall, Items.TimberWall];
        var sheet = new PixelCanvas(items.Length * 20 + 2, 22);
        sheet.Fill(Rgba.Hex("#2a2333"));
        for (int i = 0; i < items.Length; i++)
        {
            PixelCanvas icon = art.Item(items[i]);
            sheet.DrawImage(icon, 2 + i * 20 + (18 - icon.Width) / 2, 2 + (18 - icon.Height) / 2);
        }
        Repo.SaveShot("build/icons.png", Pixels.Enlarged(sheet, 6));

        var map = new TextMap(
            "^^^^^^^^^^^^^^^^^^^^",
            "^#^^###^^#^^^^^^^^^^",
            "^^^^^^^^^#^^k^kkk^^^",
            "^^^^^^^^^#^^^^k^k^^^",
            "^k^^kk^^^^^^^^k^k^^^",
            "^^^^bb^^^^^^^^^^^^^^",
            "^^^^^^^^^^^^^^^^^^^^");
        Repo.SaveShot("walls/blocks-1x.png", Overview.Paint(map.ToWorld(), art, 0, 0, map.Width, map.Height));
        Check.That(art.Item(Items.CastleWall).Height <= 18, "An icon fits a slot.");
    }

    [GpuTest]
    public static void AHouseIsBuiltByHandInAMeadow(Renderer2D renderer)
    {
        // Played through the window's own frame in a real world's meadow: the recipes looked through at a workbench, a wall
        // made there, and a house and its garden put down tile by tile with clicks, everything within an arm's reach.
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.Session.Spawning.Quiet = true;
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "build"));
        h.Say("/go meadow").For(0.6);
        // A level place in it, cleared.
        (int px, int py) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        (int X, int Y) at = Nearest.Tile(px, py, 60, (x, y) =>
        {
            for (int v = -5; v <= 5; v++)
                for (int u = -4; u <= 4; u++)
                    if (h.World.IsWall(x + u, y + v) || !Tiles.IsSky[h.World.GetTile(TileLayer.Ground, x + u, y + v)] || Tiles.NoFooting(h.World.GetTile(TileLayer.Ground, x + u, y + v))) return false;
            return true;
        }) ?? throw new InvalidOperationException("There is no broad place in the meadow.");
        for (int v = -5; v <= 5; v++)
            for (int u = -5; u <= 5; u++) h.World.SetTile(TileLayer.Object, at.X + u, at.Y + v, Tiles.None);
        h.Player.StandAt((at.X + 0.5) * TS, (at.Y + 0.5) * TS);
        h.Say("/give workbench 1").Say("/give wood 60").Say("/give stone 60").Say("/give palm-wood 8").Say("/give cherry-wood 8").Say("/give pine-wood 8").For(0.2);

        void Put(ushort item, params (int X, int Y)[] places)
        {
            h.Hold(item);
            foreach ((int x, int y) in places)
            {
                TileKind kind = Tiles.Named(Items.Of(item).Places)!;
                // From a step or two inside it: an arm reaches under three tiles. (Set there, not walked: walking is other tests'.)
                h.Player.StandAt((at.X + 0.5 + x * 0.4) * TS, (at.Y + 0.5 + (y > 1 ? 2.2 : Math.Clamp(y * 0.4 - 0.2, -1, 0))) * TS);
                h.Frame();
                h.PointAtTile(at.X + x, at.Y + y).Button();
                Check.That(h.Until(() => h.World.GetTile(kind.Layer, at.X + x, at.Y + y) == kind.Id, 2), $"The {kind.Name} is put down at ({x}, {y}) by a click.");
                h.Button(false).Frame();
            }
        }

        Put(Items.Workbench, (-2, 0));
        h.Tap(Keys.Tab).For(0.3);
        int castle = Recipes.Named("castle-walls")!.Id;
        h.PointAtScreen(h.Layout.RecipeWells[4].CenterX, h.Layout.RecipeWells[4].CenterY);
        for (int i = 0; i < 12 && !h.Layout.RecipeShown(castle); i++) h.Turn(-1).Frame();
        h.PointAtScreen(h.Layout.RecipeWells[castle].CenterX, h.Layout.RecipeWells[castle].CenterY).Frame();
        window.Save("20-recipes");
        h.ClickAt(h.Layout.RecipeWells[castle]).For(0.2);
        Check.Equal(2, h.Player.Bag.CountOf(Items.CastleWall), "Two castle walls are made of three stone.");
        h.Tap(Keys.Tab).For(0.2);
        h.Session.World.SetTile(TileLayer.Object, at.X - 2, at.Y, Tiles.None);

        (ushort, int)[] carried = [(Items.OakFloor, 40), (Items.TimberWall, 40), (Items.PicketFence, 20), (Items.Torch, 6), (Items.WattleFence, 9), (Items.CastleWall, 9)];
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i < carried.Length ? new ItemStack(carried[i].Item1, carried[i].Item2) : ItemStack.Empty);
        h.For(0.1);
        List<(int, int)> floor = [], walls = [], fence = [];
        for (int y = -2; y <= 0; y++)
            for (int x = -2; x <= 2; x++) floor.Add((x, y));
        floor.AddRange([(0, 1), (0, 2)]);
        for (int x = -3; x <= 3; x++) walls.Add((x, -3));
        for (int y = -2; y <= 0; y++) walls.AddRange([(-3, y), (3, y)]);
        for (int x = -3; x <= 3; x++) if (x != 0) walls.Add((x, 1));
        for (int y = 2; y <= 3; y++) fence.AddRange([(-3, y), (3, y)]);
        foreach (int x in new[] { -2, -1, 1, 2 }) fence.Add((x, 3));
        Put(Items.OakFloor, [.. floor]);
        window.Save("21-floor");
        Put(Items.TimberWall, [.. walls]);
        Put(Items.PicketFence, [.. fence]);
        Put(Items.Torch, (-2, -1), (2, -1), (-1, 2), (1, 2));
        h.RestPointer().For(0.5);
        window.Save("22-a-house", pointer: false);
        // Out of the door, over the step.
        h.WalkTo(at.X + 0.5, at.Y + 4.5);
        h.For(0.4);
        window.Save("23-out-of-the-door", pointer: false);
        Check.That(h.Player.Body.Y / TS > at.Y + 4, "The door lets the player out.");
    }
}
