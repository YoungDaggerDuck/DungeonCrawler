// The accessories that have a trick, and what is used from the hand, as they are seen (decision 0235): a short scene each, in the caves near home (build/shots/trinkets/film/). SANDBOX_SCENES=1,3 for some of them alone.

using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class TrinketFilmTests
{
    const int TS = World.TS;

    static bool Rolls(string scene) => Environment.GetEnvironmentVariable("SANDBOX_SCENES") is not { } only || only.Split(',').Any(b => scene.StartsWith(b, StringComparison.Ordinal));

    [GpuTest]
    public static void EachAsItIsUsed(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(3);
        s.Spawning.Quiet = true;
        using var film = new Film(renderer, s, false, ["trinkets", "film"]);
        Hands h = film.Hands;
        Keys[] walking = [Keys.W, Keys.A, Keys.S, Keys.D];

        // An open room to try things in: the ground bare, a hole across it, rock round it, ore in the rock.
        (int X, int Y) = (40, 6);
        s.Generation.EnsureAround(X * TS, Y * TS);
        void Room(Func<int, int, string> of)
        {
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            for (int y = -9; y <= 9; y++)
                for (int x = -15; x <= 15; x++)
                {
                    string what = Math.Abs(x) > 12 || Math.Abs(y) > 6 ? "rock" : of(x, y);
                    s.World.SetTile(TileLayer.Object, X + x, Y + y, Tiles.None);
                    s.World.SetTile(TileLayer.Floor, X + x, Y + y, Tiles.None);
                    s.World.SetTile(TileLayer.Ground, X + x, Y + y, what == "hole" ? Tiles.None : Tiles.EarthGround);
                    s.World.SetTile(TileLayer.Wall, X + x, Y + y, what == "rock" ? Tiles.StoneWall : what == "ore" ? Tiles.StoneCopper : Tiles.None);
                    if (what == "torch") s.World.SetTile(TileLayer.Object, X + x, Y + y, Tiles.Torch);
                }
        }
        void Wears(ushort item)
        {
            for (int slot = Bag.FirstGear; slot < Bag.FirstGear + Bag.GearWear.Length; slot++) if (Bag.GearWear[slot - Bag.FirstGear] == Wear.Trinket) s.Player.Bag.Put(slot, default);
            int at = Array.FindIndex(Bag.GearWear, w => w == Items.Of(item).Wear);
            s.Player.Bag.Put(Bag.FirstGear + at, new ItemStack(item, 1));
        }
        void Stand(double x, double y) => s.Player.StandAt((X + x) * TS, (Y + y) * TS);
        s.Player.Bag.Put(4, new ItemStack(Items.StoneSword, 1));

        if (Rolls("1"))
        {
            // The canary: it sits there, and sings of what lies behind the rock.
            Room((x, y) => x is >= 9 and <= 10 && y is >= -5 and <= -4 ? "ore" : x >= 7 && y <= -2 ? "rock" : x == -5 && y == -5 ? "torch" : "");
            Wears(Items.Canary);
            Stand(-4, 1);
            h.For(1);
            film.Scene("1-canary");
            h.For(1.2);
            // (Round once, so that it is seen from every side as they walk.)
            h.WalkTo(X - 1.0, Y + 1.0, 3);
            h.WalkTo(X - 1.0, Y + 3.6, 3);
            h.WalkTo(X - 4.0, Y + 3.6, 3);
            h.WalkTo(X - 4.0, Y - 1.0, 3);
            h.WalkTo(X + 5.4, Y - 2.6, 5);
            h.For(4.4);
            film.Cut();
        }
        if (Rolls("2"))
        {
            // The hook: over a hole one does not walk over.
            Room((x, y) => x is <= -7 or >= 4 ? "rock" : x is >= -3 and <= 0 ? "hole" : (x, y) is (-5, -3) or (2, -3) or (-5, 5) or (2, 5) ? "torch" : "");
            s.Player.Bag.Put(6, new ItemStack(Items.MagpiesHook, 1));
            Stand(-5.4, 1);
            h.For(1);
            film.Scene("2-hook");
            h.WalkTo(X - 4.2, Y + 1.5, 3);
            h.Hold(Items.MagpiesHook).PointAt(X + 6, Y + 0.9).For(0.4);
            h.Click();
            h.For(1.2);
            h.PointAt(X - 8, Y + 1.0).For(0.4);
            h.Click();
            h.For(1.6);
            film.Cut();
        }
        if (Rolls("3"))
        {
            // The glove, down a dark way.
            Room((x, y) => Math.Abs(y) > 1 ? "rock" : "");
            Wears(Items.LamplightersGlove);
            s.Player.Bag.Put(7, new ItemStack(Items.Torch, 20));
            Stand(-11.5, 0.5);
            h.For(1);
            film.Scene("3-glove");
            h.For(0.4);
            h.WalkTo(X + 11.5, Y + 0.5, 9);
            h.For(1.0);
            film.Cut();
        }
        if (Rolls("4"))
        {
            // The echo stone and the thorns: slimes, and what they come to.
            Room((x, y) => (x, y) is (-6, -5) or (6, -5) or (0, 5) ? "torch" : "");
            Wears(Items.EchoStone);
            s.Player.Bag.Put(Bag.FirstGear + Array.FindLastIndex(Bag.GearWear, w => w == Wear.Trinket), new ItemStack(Items.ThornCollar, 1));
            Stand(0, 0.5);
            for (int k = 0; k < 3; k++) s.Mobs.Spawn(Creatures.Named("moss-slime")?.Id ?? Creatures.Mossback, (X + 5 - 5 * k) * TS, (Y - 3.5) * TS);
            film.Scene("4-echo-and-thorns");
            var who = new BeastFighter(0.22);
            for (double t = 0; t < 12 && s.Mobs.All.Any(m => m.Alive); t += 1 / 60.0)
            {
                Mob? near = s.Mobs.All.Where(m => m.Alive).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y));
                if (near == null) break;
                h.Hold(Items.StoneSword).PointAt(near.Body.X / TS, near.Body.Y / TS);
                double off = Math.Sqrt(Math.Pow(near.Body.X - s.Player.Body.X, 2) + Math.Pow(near.Body.Y - s.Player.Body.Y, 2)) / TS;
                h.Button(off < 2.1);
                h.Frame();
                s.Player.Health = Math.Max(s.Player.Health, 40);
            }
            h.Button(false).For(0.8);
            film.Cut();
        }
        if (Rolls("5"))
        {
            // The feather: what would have been the last blow.
            Room((x, y) => (x, y) is (-6, -5) or (6, -5) ? "torch" : "");
            Wears(Items.GreyFeather);
            Stand(0, 1);
            Mob beast = s.Mobs.Spawn(Creatures.Mossback, (X + 4.5) * TS, (Y + 1) * TS);
            s.Player.Health = 6;
            film.Scene("5-feather");
            h.Until(() => s.Player.Health > 6, 9);
            h.For(2.6);
            if (beast.Alive) s.Mobs.LetGo(beast);
            film.Cut();
        }
        if (Rolls("6"))
        {
            // The firefly, let out of its jar, goes ahead to the nearest chest: one that lies out in the lands, some way off.
            (int X, int Y)? chest = null, from = null;
            for (int ring = 0; ring < 12 && from == null; ring++)
            {
                (int ox, int oy) = (150 + 22 * (ring % 6), -70 + 60 * (ring / 6));
                s.Generation.EnsureAround(ox * TS, oy * TS);
                for (int y = oy - 40; y <= oy + 40 && from == null; y++)
                    for (int x = ox - 40; x <= ox + 40 && from == null; x++)
                        if (Tiles.IsHomeChest(s.World.GetTile(TileLayer.Object, x, y)) && Tiles.SealOf(s.World.GetState(TileLayer.Object, x, y)) >= 0 && Wayfinding.Open(s.World, x, y + 1)
                            && Hands.WayTo(s.World, (x, y + 1), (wx, wy) => Math.Abs(wx - x) + Math.Abs(wy - y) >= 15, 60) is [.., (int sx, int sy)]) (chest, from) = ((x, y), (sx, sy));
            }
            Check.That(from != null, "there is a chest somewhere");
            s.Player.Bag.Put(6, new ItemStack(Items.FireflyJar, 1));
            s.Player.StandAt((from!.Value.X + 0.5) * TS, (from.Value.Y + 0.5) * TS);
            h.For(2);
            film.Scene("6-firefly");
            h.For(0.5);
            h.Hold(Items.FireflyJar).PointAt(from.Value.X + 2, from.Value.Y).For(0.3);
            h.Click();
            h.For(0.8);
            h.WalkTo(chest!.Value.X + 0.5, chest.Value.Y + 1.5, 20);
            h.Up(walking).For(1.8);
            film.Cut();
        }
        if (Rolls("7"))
        {
            // The bell: three seconds, and home.
            Room((x, y) => (x, y) is (-4, -4) or (5, 3) ? "torch" : "");
            s.Player.Bag.Put(6, new ItemStack(Items.HomewardBell, 1));
            Stand(0, 1);
            h.For(1);
            film.Scene("7-homeward-bell");
            h.For(0.4);
            h.Hold(Items.HomewardBell).PointAt(X, Y + 3).For(0.3);
            h.Click();
            h.For(5.2);
        }
    }
}
