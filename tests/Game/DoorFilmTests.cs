// Doors filmed in the real window (decision 0117), played with keys: build/shots/doors/film/, a frame of the window for each
// fifteenth of a second. A row of houses in a cave, a slime at the player's heels, in at one door, through the wall between two
// rooms and out of another; then along the row, each door in turn. What a door does is held by DoorTests.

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

public static class DoorFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void GoingHome(Renderer2D renderer)
    {
        string folder = Repo.PathOf("build", "shots", "doors", "film");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.Session.Spawning.Quiet = true;
        using var window = new WindowShots(renderer, art, h, folder);
        World w = h.World;
        (int ox, int oy) = (Num.FloorToInt(h.Player.Body.X / TS) - 8, Num.FloorToInt(h.Player.Body.Y / TS) - 9);
        void Set(TileLayer layer, int x, int y, ushort kind) => w.SetTile(layer, ox + x, oy + y, kind);
        for (int y = -1; y <= 15; y++)
            for (int x = -3; x <= 38; x++)
            {
                Set(TileLayer.Object, x, y, Tiles.None);
                Set(TileLayer.Wall, x, y, y == -1 || y == 15 || x == -3 || x == 38 ? Tiles.EarthWall : Tiles.None);
                Set(TileLayer.Ground, x, y, Tiles.EarthGround);
            }
        void House(int x0, int y0, int x1, int y1, ushort wall, ushort floor)
        {
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    bool rim = x == x0 || x == x1 || y == y0 || y == y1;
                    Set(TileLayer.Wall, x, y, rim ? wall : Tiles.None);
                    if (!rim) Set(TileLayer.Floor, x, y, floor);
                }
        }
        void Hang(ushort door, ushort floor, params (int X, int Y)[] at)
        {
            foreach ((int x, int y) in at)
            {
                Set(TileLayer.Wall, x, y, Tiles.None);
                Set(TileLayer.Floor, x, y, floor);
                Set(TileLayer.Object, x, y, door);
            }
        }
        House(2, 2, 12, 8, Tiles.TimberWall, Tiles.OakFloor);
        for (int y = 3; y <= 7; y++) Set(TileLayer.Wall, 7, y, Tiles.TimberWall);
        Hang(Tiles.OakDoor, Tiles.OakFloor, (4, 8), (7, 5), (12, 5));
        House(15, 3, 21, 8, Tiles.CastleWall, Tiles.CherryFloor);
        Hang(Tiles.CastleDoor, Tiles.CherryFloor, (18, 8), (19, 8));
        House(23, 3, 28, 8, Tiles.TimberWall, Tiles.CherryFloor);
        Hang(Tiles.CherryDoor, Tiles.CherryFloor, (25, 8), (26, 8));
        House(30, 3, 36, 8, Tiles.CastleWall, Tiles.PineFloor);
        Hang(Tiles.PineDoor, Tiles.PineFloor, (32, 8));
        Hang(Tiles.PalmDoor, Tiles.PineFloor, (35, 8));
        foreach ((int x, int y) in new[] { (3, 3), (11, 3), (16, 4), (20, 4), (24, 4), (27, 4), (31, 4), (35, 4), (1, 10), (14, 11), (29, 11) }) Set(TileLayer.Object, x, y, Tiles.Torch);
        Set(TileLayer.Object, 6, 3, Tiles.Workbench);
        // Right behind the front wall, whose top hides a whole tile: they show through it (decision 0118).
        Set(TileLayer.Object, 9, 7, Tiles.Torch);
        Set(TileLayer.Object, 11, 7, Tiles.Workbench);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.Player.Bag.Put(0, new ItemStack(Items.StoneSword, 1));
        h.Player.Bag.Put(1, new ItemStack(Items.OakDoor, 6));
        h.Player.Bag.Put(2, new ItemStack(Items.PalmDoor, 6));
        h.Player.Bag.Put(3, new ItemStack(Items.CherryDoor, 6));
        h.Player.Bag.Put(4, new ItemStack(Items.PineDoor, 6));
        h.Player.Bag.Put(5, new ItemStack(Items.CastleDoor, 6));

        int saved = 0;
        void Roll(double seconds)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 15); i++)
            {
                for (int k = 0; k < 4; k++) h.Frame();
                window.Save($"{saved++:000}", pointer: false);
            }
        }
        // Walks to a place, along the screen and then down it or the other way about, as a player does with four keys.
        void To(double x, double y, bool acrossFirst = true)
        {
            for (int leg = 0; leg < 2; leg++)
                for (int guard = 0; guard < 150; guard++)
                {
                    bool across = leg == 0 == acrossFirst;
                    double left = across ? (ox + x) * TS - h.Player.Body.X : (oy + y) * TS - h.Player.Body.Y;
                    if (Math.Abs(left) < 3) break;
                    Keys key = across ? left > 0 ? Keys.D : Keys.A : left > 0 ? Keys.S : Keys.W;
                    h.Down(key);
                    Roll(1 / 15.0);
                    h.Up(key);
                }
        }

        foreach (Mob mob in h.Session.Mobs.All.ToList()) h.Session.Fighting.Land(mob, new Hit(10000, 0, 0, h.Player));
        h.Player.StandAt((ox + 9.5) * TS, (oy + 11.5) * TS);
        h.Tap(Keys.D1).RestPointer().For(1.2);
        Mob slime = h.Session.Mobs.Spawn(Creatures.MossSlime, (ox + 14.5) * TS, (oy + 11.5) * TS);
        Roll(0.5);
        To(4.5, 11.5);
        To(4.5, 6.5, false);
        Check.Equal(Tiles.OakDoor, w.GetTile(TileLayer.Object, ox + 4, oy + 8), "The door is shut behind them.");
        Roll(2);
        Check.That(slime.Body.Y > (oy + 8) * TS && slime.Alive, "And the slime is outside.");
        To(4.5, 5.5);
        To(8.2, 5.5);
        To(8.2, 7.75, false);
        Roll(0.5);
        window.Save("behind-the-wall", pointer: false);
        To(8.2, 5.5, false);
        To(10.5, 5.5);
        Roll(0.5);
        slime.Body.X = (ox + 0.5) * TS;
        To(13.5, 5.5);
        To(13.5, 10.5);
        To(18.9, 10.5);
        Roll(0.4);
        To(18.9, 6.5);
        Roll(0.3);
        To(18.9, 10.5);
        To(26, 10.5);
        Roll(0.6);
        To(26, 6.5);
        Roll(0.3);
        To(26, 10.5);
        To(32.5, 10.5);
        Roll(0.4);
        To(32.5, 6.5);
        To(35.5, 6.5);
        To(35.5, 10.5);
        Roll(0.6);
    }
}
