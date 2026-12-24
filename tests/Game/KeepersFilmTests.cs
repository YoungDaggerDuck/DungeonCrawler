// The keepers' house filmed in the real window (decision 0126): each room woken as a player wakes it, with keys and the pointer alone, the chest on the island, and the flower at the end. build/shots/keepers/film/, a frame of the window
// for each fifteenth of a second, or a thirtieth when a film to send is made (SANDBOX_FILM=1).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class KeepersFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void EveryRoomIsWokenAndTheFlowerOpens(Renderer2D renderer)
    {
        bool toSend = Environment.GetEnvironmentVariable("SANDBOX_FILM") == "1";
        string folder = Repo.PathOf("build", "shots", "keepers", "film");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, folder);
        h.Say("/go keepers").For(1);
        h.Session.Spawning.Quiet = true;
        foreach (Mob mob in h.Session.Mobs.All.ToList()) h.Session.Mobs.LetGo(mob);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        int saved = 0, step = toSend ? 2 : 4;
        void Roll(double seconds)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 60 / step); i++)
            {
                for (int k = 0; k < step; k++) h.Frame();
                window.Save($"{saved++:0000}", pointer: false);
            }
        }
        GameSession session = h.Session;
        h.Tap(Keys.D1).RestPointer().For(0.3);
        Check.That(session.Keepers.State != null, "Where /go stands the player, the house is near.");
        HouseState st = session.Keepers.State!;
        (int hx, int hy) = (st.HomeX, st.HomeY);
        // By the way a player finds: from tile to tile, a leg at a time.
        void Go(int tx, int ty)
        {
            List<(int X, int Y)>? way = Hands.WayTo(h.World, (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS)), (x, y) => x == hx + tx && y == hy + ty);
            Check.That(way != null, $"There is a way to ({tx}, {ty}) from the flower.");
            foreach ((int x, int y) in way!)
            {
                double gx = (x + 0.5) * TS, gy = (y + 0.5) * TS;
                for (int k = 0; k < 90 && Math.Abs(gx - h.Player.Body.X) + Math.Abs(gy - h.Player.Body.Y) > 5; k++)
                {
                    double dx = gx - h.Player.Body.X, dy = gy - h.Player.Body.Y;
                    foreach ((Keys key, bool down) in new[] { (Keys.D, dx > 1.5), (Keys.A, dx < -1.5), (Keys.S, dy > 1.5), (Keys.W, dy < -1.5) })
                        if (down) h.Down(key); else h.Up(key);
                    Roll(step / 60.0);
                }
            }
            foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) h.Up(key);
        }
        void Hit((int X, int Y) at, double seconds)
        {
            h.PointAtTile(hx + at.X, hy + at.Y).Button();
            Roll(seconds);
            h.Button(false).RestPointer();
        }

        Go(0, 6);
        Roll(1.2);
        // The garden.
        Go(-12, 0);
        Roll(0.4);
        for (int k = 0; k < 5; k++)
        {
            Hit(Keepers.Glass, 0.1);
            Roll(0.95);
        }
        Check.That(session.Keepers.GardenAwake(session.Keepers.State!), "Five turns, and the daylight lies on the mural.");
        int grown = KeepersPlan.Grows.Count(g => h.World.GetTile(TileLayer.Object, hx + g.X, hy + g.Y) != Tiles.None);
        Check.Equal(KeepersPlan.Grows.Length, grown, "Everything it passed over has grown.");
        Roll(2.4);
        // The room of the sun.
        Go(12, 0);
        for (int k = 0; k < 12 && h.World.GetTile(TileLayer.Object, hx + 14, hy) != Tiles.None; k++) Hit(Keepers.Lid, 0.4);
        Check.Equal(Tiles.None, h.World.GetTile(TileLayer.Object, hx + 14, hy), "The lid is struck off the grate.");
        Roll(Keepers.SandFor + 2.2);
        Check.That(session.Keepers.SunAwake(session.Keepers.State!) && h.World.GetTile(TileLayer.Object, hx + 10, hy - 3) == Tiles.FireLamp, "The sand has run away, and the bowls have taken fire.");
        // The court.
        Go(0, -5);
        for (int k = 0; k < 12 && h.World.GetTile(TileLayer.Object, hx, hy - 7) != Tiles.None; k++) Hit(Keepers.Sluice, 0.4);
        Go(0, -8);
        Roll(Keepers.WaterFor + 0.6);
        Check.That(session.Keepers.CourtAwake(session.Keepers.State!), "The water has sunk, and there is a way.");
        Go(0, -10);
        Hit(Keepers.Coffer, 0.1);
        Check.Equal(Tiles.HouseCofferOpen, h.World.GetTile(TileLayer.Object, hx, hy - 11), "The chest on the island is open.");
        Roll(1);
        // Back in the hall.
        Go(0, 3);
        h.Until(() => false, 0);
        for (double t = 0; t < 9 && !session.Keepers.Given(session.Keepers.State!); t += 0.5) Roll(0.5);
        Check.That(session.Keepers.Given(session.Keepers.State!), "The flower has opened.");
        Roll(0.8);
        Go(0, 1);
        Roll(1.5);
        Check.Equal(1, h.Player.Bag.CountOf(Items.BloomWand), "And what lay under it is taken up: the Bloom wand.");
    }
}
