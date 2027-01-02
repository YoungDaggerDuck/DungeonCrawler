// The rest of the dead, the eye that flies, and the living pots, filmed in the real window (decision 0265), a scene each, where they belong and doing what they do to somebody who plays with keys and the pointer: build/shots/odd/film/<scene>/. As FoeFilmTests is: a few pictures a second in the suite; made to be watched with
// SANDBOX_FILM=1, then tools/film.sh build/shots/odd/film odd.mp4. SANDBOX_SCENES=31,38 makes those alone.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class OddFilmTests
{
    const int TS = World.TS;
    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(params string[] scenes) => only.Length == 0 || scenes.Any(scene => only.Split(',').Contains(scene[..2]));

    [GpuTest]
    public static void TheDeadTheEyeAndThePotsWhereTheyBelong(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        using var film = new Film(renderer, session, false, ["odd", "film"]);
        var stage = new FightStage(film, session);
        Hands h = film.Hands;

        void Meets(string scene, double wary, double atMost, params (ushort, double, double)[] them)
        {
            if (!Wanted(scene)) return;
            stage.Stand(0, 0.5);
            film.Scene(scene);
            stage.Meets(wary, atMost, them);
            h.For(1.4);
        }

        // Somebody walks up to what lies in wait, and it is awake.
        void Walks(string scene, double atMost, params (ushort, double, double)[] them)
        {
            if (!Wanted(scene)) return;
            stage.Stand(-3.5, 0.5);
            foreach ((ushort kind, double x, double y) in them) stage.Bring(kind, x, y);
            film.Scene(scene);
            h.For(1.2).Down(Keys.D);
            h.Until(() => session.Mobs.All.Any(m => m.State != MobState.Idle), 6);
            h.Up(Keys.D).For(0.5);
            stage.Fights(atMost);
            h.For(1.4);
        }

        if (Wanted("30", "31", "32", "33", "34", "38", "39", "40"))
        {
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
            if (Wanted("30"))
            {
                // Who lives in them: each pot is broken, and one watches what comes out of it run off (decision 0273).
                stage.Stand(-2.5, 0.5);
                film.Scene("30-who-lives-in-them");
                foreach ((ushort kind, double x, double y) in new[] { (Creatures.Crockling, 1.0, 0.4), (Creatures.Flowerpot, 1.4, -0.4), (Creatures.PotPile, 1.0, 0.6) })
                {
                    // (Where there is room to run to: on the side that is open.)
                    double side = h.Player.Body.X / TS - stage.X > 2 ? -1 : 1;
                    Mob pot = stage.Bring(kind, h.Player.Body.X / TS - stage.X + side * (x + 1.6), h.Player.Body.Y / TS - stage.Y + y * 0.5);
                    Keys way = side > 0 ? Keys.D : Keys.A;
                    h.For(0.5).Down(way);
                    h.Until(() => pot.State != MobState.Idle, 4);
                    h.Up(way);
                    stage.Fights(22, 0, () => session.Mobs.All.Any(m => m.Alive && Creatures.IsPotling(m.Kind.Id)));
                    h.Button(false).For(2.6);
                    foreach (Mob mob in session.Mobs.All.ToArray()) session.Mobs.LetGo(mob);
                    h.For(0.5);
                }
            }
            Walks("31-crocklings", 24, (Creatures.Crockling, 2.0, 0.6), (Creatures.Crockling, 3.0, -0.6), (Creatures.Crockling, 5.2, 1.4));
            if (Wanted("32"))
            {
                // The good one: it is up and off, and one runs after it.
                stage.Stand(-5, 0.5);
                Mob vase = stage.Bring(Creatures.Vase, 2, 0.4);
                film.Scene("32-vase");
                h.For(1.0).Down(Keys.D);
                h.Until(() => vase.State != MobState.Idle, 6);
                h.Up(Keys.D);
                stage.Fights(20);
                h.For(1.2);
            }
            Walks("33-pile", 26, (Creatures.PotPile, 2.2, 0.5));
            Walks("34-flowerpot", 22, (Creatures.Flowerpot, 2.0, 0.6), (Creatures.Flowerpot, 4.6, -0.8));
            Meets("38-peepers", 4, 26, (Creatures.MossPeeper, 7, -1), (Creatures.MossPeeper, -6.5, 1));
            if (Wanted("39"))
            {
                // Somebody stands about, and there is a sound in the rock.
                stage.Stand(4.5, 0.5);
                foreach (int x in Enumerable.Range(7, 9))
                    foreach (int y in Enumerable.Range(-3, 8))
                    {
                        bool his = x is 13 or 14 && y is 0 or 1;
                        h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.None);
                        h.World.SetTile(TileLayer.Ground, stage.X + x, stage.Y + y, Tiles.Loam);
                        h.World.SetTile(TileLayer.Wall, stage.X + x, stage.Y + y, his ? Tiles.None : y < 2 ? Tiles.MossrockWall : Tiles.EarthWall);
                    }
                h.For(0.6);
                film.Scene("39-dead-miner");
                Mob miner = stage.Bring(Creatures.DeadMiner, 14, 1);
                h.For(2.2);
                h.Until(() => miner.State is MobState.Attack || Math.Abs(miner.Body.X - h.Player.Body.X) < 4 * TS, 12);
                stage.Fights(30);
                h.For(1.6);
            }
            if (Wanted("40"))
            {
                // They get up again wherever its light falls, until somebody strikes it.
                stage.Stand(-1, 0.5);
                film.Scene("40-lantern-keeper");
                Mob keeper = stage.Bring(Creatures.LanternKeeper, 8, -0.6);
                Mob[] others = [stage.Bring(Creatures.Rattler, 5, 1), stage.Bring(Creatures.Rattler, 5.4, -1.8)];
                stage.Fights(14, 0.5, () => others.All(m => m.State == MobState.Fallen));
                h.Until(() => others.Any(m => m.State == MobState.Fallen && m.Up >= 0), 6);
                h.For(1.4);
                stage.Fights(36);
                h.For(1.8);
            }
        }
        if (Wanted("35", "37"))
        {
            // On the sand at the edge of the sea, where nothing stands about: the water on one side, and dry sand on the other.
            film.Cut();
            h.Say("/go shallows").For(8);
            int px = (int)Math.Floor(h.Player.Body.X / TS), py = (int)Math.Floor(h.Player.Body.Y / TS), side = 0;
            (int X, int Y) at = (px, py);
            bool Is(int x, int y, ushort ground) => h.World.GetTile(TileLayer.Ground, x, y) == ground && !h.World.IsWall(x, y);
            for (int far = 0; far < 36 && side == 0; far++)
                for (int y = -far; y <= far && side == 0; y++)
                    for (int x = -far; x <= far && side == 0; x++)
                        foreach (int way in new[] { 1, -1 })
                            if (Enumerable.Range(-2, 5).All(r => Enumerable.Range(0, 8).All(k => Is(px + x - way * k, py + y + r, Tiles.ShoreSand))) && Enumerable.Range(0, 3).All(r => Enumerable.Range(3, 5).All(k => Is(px + x + way * k, py + y + r, Tiles.SeaShallows))))
                            {
                                (at, side) = ((px + x, py + y), way);
                                break;
                            }
            Check.That(side != 0, "There is such a place on the strand.");
            foreach (int y in Enumerable.Range(-6, 13))
                foreach (int x in Enumerable.Range(-10, 21))
                    if (Collision.At(h.World, at.X + x, at.Y + y) != Layers.None && !h.World.IsWall(at.X + x, at.Y + y)) h.World.SetTile(TileLayer.Object, at.X + x, at.Y + y, Tiles.None);
            void Waits(double x)
            {
                film.Cut();
                stage.Alone();
                h.Player.StandAt((at.X + side * x + 0.5) * TS, (at.Y + 0.5) * TS);
                h.Player.Health = h.Player.MaxHealth;
                h.RestPointer().For(1.6);
            }
            void Goes(Keys key)
            {
                h.For(1.2).Down(key);
                h.Until(() => session.Mobs.All.Any(m => m.State != MobState.Idle), 6);
                h.Up(key).For(0.4);
            }
            if (Wanted("35"))
            {
                Waits(1);
                session.Mobs.Spawn(Creatures.CrabJar, (at.X - side * 4.2) * TS, (at.Y + 0.9) * TS);
                session.Mobs.Spawn(Creatures.CrabJar, (at.X - side * 6.8) * TS, (at.Y - 0.6) * TS);
                film.Scene("35-crabs-in-jars");
                Goes(side > 0 ? Keys.A : Keys.D);
                stage.Fights(24);
                h.For(1.4);
            }
            if (Wanted("37"))
            {
                Waits(-5);
                session.Mobs.Spawn(Creatures.Drowned, (at.X + side * 4.4) * TS, (at.Y + 0.2) * TS);
                session.Mobs.Spawn(Creatures.Drowned, (at.X + side * 5.8) * TS, (at.Y + 2.4) * TS);
                film.Scene("37-the-drowned");
                Goes(side > 0 ? Keys.D : Keys.A);
                stage.Fights(34);
                h.For(1.6);
            }
        }
        if (Wanted("36"))
        {
            stage.Hollow("/go skywell", Tiles.SkySilt, Tiles.None, Tiles.None);
            Meets("36-shrouds", 4, 26, (Creatures.Shroud, 6.5, -0.6), (Creatures.Shroud, -6, 0.8));
        }
    }
}
