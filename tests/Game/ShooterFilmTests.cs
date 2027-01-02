// The five things that shoot which there is only one of, each in a fight (decision 0247): a short scene for each, in the window (build/shots/shooters/film/). SANDBOX_SCENES=01,03 makes those alone; SANDBOX_FILM=1 makes a film to send.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class ShooterFilmTests
{
    const int TS = World.TS;

    static bool Rolls(string scene) => Environment.GetEnvironmentVariable("SANDBOX_SCENES") is not { } only || only.Split(',').Any(b => scene == b || scene.StartsWith(b + "-", StringComparison.Ordinal));

    [GpuTest]
    public static void EachInAFight(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(3);
        s.Spawning.Quiet = true;
        using var film = new Film(renderer, s, false, ["shooters", "film"]);
        Hands h = film.Hands;
        Keys[] walking = [Keys.W, Keys.A, Keys.S, Keys.D];
        (int X, int Y) = (-24, 6);
        h.Say("/time 21").For(0.2);

        // A hall of a land's own rock with torches in it, so many tiles from its middle to its rock across and down.
        void Hall(ushort ground, ushort rock, int wide, int high)
        {
            do X += 64;
            while (s.Generation.Plan!.PlacedIn(X - 30, Y - 20, X + 30, Y + 20).Any());
            s.Generation.EnsureAround(X * TS, Y * TS);
            for (int y = -14; y <= 14; y++)
                for (int x = -22; x <= 22; x++)
                {
                    foreach (TileLayer layer in (TileLayer[])[TileLayer.Object, TileLayer.Floor, TileLayer.Wall]) s.World.SetTile(layer, X + x, Y + y, Tiles.None);
                    s.World.SetTile(TileLayer.Ground, X + x, Y + y, ground);
                    if (Math.Abs(x) > wide - (Math.Abs(y) == high ? 2 : 0) || Math.Abs(y) > high - (Math.Abs(x) >= wide - 1 ? 1 : 0)) s.World.SetTile(TileLayer.Wall, X + x, Y + y, rock);
                }
            foreach ((int x, int y) in ((int, int)[])[(-wide + 1, -high + 2), (0, -high), (wide - 1, -high + 2), (-wide + 1, high - 2), (0, high), (wide - 1, high - 2), (-wide / 2, -high + 1), (wide / 2, -high + 1), (-wide / 2, high - 1), (wide / 2, high - 1)]) s.World.SetTile(TileLayer.Object, X + x, Y + y, Tiles.Torch);
        }
        void Clears()
        {
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            foreach (Drop drop in s.Drops.All.ToArray()) drop.Body.X -= 30000;
        }

        // Fights with it at a distance: backing off from whoever is near, aiming at the nearest; there are always some. The moth's bow is held until it is drawn full, twice in three times.
        void Fights(ushort item, double seconds, double near, double far, int many, ushort[] foes, (double X, double Y)[] from)
        {
            s.Player.Bag.Put(5, new ItemStack(item, 1));
            h.Hold(item);
            int come = 0, loosed = 0;
            void Comes()
            {
                (double x, double y) = from[come % from.Length];
                s.Mobs.Spawn(foes[come++ % foes.Length], (X + x + 0.5) * TS, (Y + y + 0.5) * TS);
            }
            while (come < many) Comes();
            for (double t = 0; t < seconds; t += 1 / 60.0)
            {
                Mob[] all = [.. s.Mobs.All.Where(static m => m.Alive)];
                if (all.Length < many && t % 0.6 < 1 / 60.0) Comes();
                if (all.Length == 0) { h.Button(false).Frame(); continue; }
                // (Whoever hangs on a bolt is let be while there is somebody else.)
                Mob at = all.MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y) + (m.Held > 0.2 ? 400 : 0))!;
                double dx = at.Body.X - s.Player.Body.X, dy = at.Body.Y - s.Player.Body.Y, off = Math.Sqrt(dx * dx + dy * dy) / TS;
                bool shoots = off < far + 2;
                if (item == Items.Moonbow)
                {
                    bool full = s.Player.DrawnFull, enough = loosed % 3 == 1 ? s.Player.DrawnFor > 0.3 : full;
                    if (enough) (shoots, loosed) = (false, loosed + 1);
                }
                h.PointAt(at.Body.X / TS, at.Body.Y / TS - 0.2).Up(walking).Button(shoots);
                double away = off < near ? -1 : off > far ? 1 : 0;
                if (away != 0 && Math.Abs(dx) > 6) h.Down(dx * away > 0 ? Keys.D : Keys.A);
                if (away != 0 && Math.Abs(dy) > 6) h.Down(dy * away > 0 ? Keys.S : Keys.W);
                h.Frame();
                s.Player.Health = s.Player.MaxHealth;
                // (What they leave would only lie in the way.)
                foreach (Drop drop in s.Drops.All) if (drop.Body.X > s.Player.Body.X - 2000) (drop.Body.X, drop.PreviousX) = (drop.Body.X - 30000, drop.PreviousX - 30000);
            }
            h.Button(false).Up(walking);
        }

        ushort Named(string name) => Creatures.Named(name)?.Id ?? Creatures.Mossback;
        if (Rolls("01-blackbeak"))
        {
            Clears();
            Hall(Tiles.StoneGround, Tiles.StoneWall, 9, 5);
            s.Player.StandAt((X - 1.5) * TS, (Y + 0.8) * TS);
            h.For(0.8);
            film.Scene("01-blackbeak");
            Fights(Items.Blackbeak, 8, 3.0, 5.5, 3, [Creatures.Cinderback, Named("raven-captain"), Named("bone-slime"), Creatures.Cinderback], [(5, 0), (5, -3), (6, 3), (-7, 2), (6, 0), (0, -4)]);
            h.For(0.6);
            film.Cut();
        }
        if (Rolls("02-moonbow"))
        {
            Clears();
            Hall(Tiles.Loam, Tiles.MossrockWall, 13, 6);
            s.Player.StandAt((X - 5) * TS, (Y + 0.8) * TS);
            h.For(0.8);
            film.Scene("02-moonbow");
            Fights(Items.Moonbow, 8, 3.6, 6.5, 4, [Named("raven-brute"), Creatures.Mossback, Named("moss-slime"), Named("raven-brute")], [(2, 0), (4, 1), (6, -1), (8, 1), (9, 0)]);
            h.For(0.6);
            film.Cut();
        }
        if (Rolls("03-skimmer"))
        {
            Clears();
            Hall(Tiles.Loam, Tiles.MossrockWall, 11, 6);
            s.Player.StandAt((X - 4) * TS, (Y + 0.8) * TS);
            h.For(0.8);
            film.Scene("03-skimmer");
            Fights(Items.Skimmer, 6.5, 2.6, 5, 5, [Creatures.Mossback, Named("raven-thief"), Named("petal-slime"), Creatures.Mossback, Named("moss-slime")], [(1, -3), (3, 1), (1, 4), (5, -2), (6, 3), (-8, -2)]);
            h.For(0.6);
            film.Cut();
        }
        if (Rolls("04-paper-cranes"))
        {
            Clears();
            Hall(Tiles.Loam, Tiles.MossrockWall, 11, 6);
            s.Player.StandAt((X - 2) * TS, (Y + 0.8) * TS);
            s.Player.Bag.Put(5, new ItemStack(Items.PaperCranes, 1));
            h.Hold(Items.PaperCranes).For(0.8);
            film.Scene("04-paper-cranes");
            // They go round for a while before anybody comes.
            h.PointAt(X + 3, Y).Button(true).For(0.1).Button(false).For(1.5);
            Fights(Items.PaperCranes, 6, 2.6, 4.5, 4, [Creatures.Mossback, Named("raven-thief"), Named("moss-slime")], [(5, -3), (6, 2), (-8, 3), (4, 5)]);
            h.For(0.8);
            film.Cut();
        }
        if (Rolls("05-weavers-bow"))
        {
            Clears();
            Hall(Tiles.StoneGround, Tiles.StoneWall, 13, 6);
            s.Player.StandAt((X - 5) * TS, (Y + 0.8) * TS);
            h.For(0.8);
            film.Scene("05-weavers-bow");
            Fights(Items.WeaversBow, 6.5, 3.6, 6.5, 3, [Creatures.Mossback, Named("raven-thief"), Named("moss-slime")], [(5, 0), (6, -3), (8, 3), (9, 0)]);
            h.For(0.8);
            film.Cut();
        }
    }
}
