// The small bats and the dead, filmed in the real window (decision 0256), a scene each, where they belong and doing what they do to somebody who plays with keys and the pointer: build/shots/foes/film/<scene>/. The film is for the eye; what they do is held by FoeTests. In the suite it is thin
// and silent; made to be watched: SANDBOX_FILM=1, then tools/film.sh build/shots/foes/film foes.mp4.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class FoeFilmTests
{
    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(params string[] scenes) => only.Length == 0 || scenes.Any(scene => only.Split(',').Contains(scene[..2]));

    [GpuTest]
    public static void TheBatsAndTheDeadWhereTheyBelong(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        using var film = new Film(renderer, session, false, ["foes", "film"]);
        var stage = new FightStage(film, session);
        Hands h = film.Hands;

        void Meets(string scene, double wary, double atMost, params (ushort, double, double)[] them)
        {
            if (!Wanted(scene)) return;
            stage.Stand(0, 0.5);
            film.Scene(scene);
            stage.Meets(wary, atMost, them);
            h.For(1.0);
        }

        if (Wanted("01", "02", "05", "06", "07", "08", "09"))
        {
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
            Meets("01-cave-bats", 4, 16, (Creatures.CaveBat, 7, -1), (Creatures.CaveBat, 6.4, 1), (Creatures.CaveBat, 7.6, 0.4));
            if (Wanted("02"))
            {
                // Three leaves on the floor; and somebody who walks among them.
                stage.Stand(-3, 0.5);
                film.Scene("02-leaf-bats");
                foreach ((double x, double y) in new[] { (2.4, 0.9), (4.0, -1.0), (5.2, 1.6) }) stage.Bring(Creatures.LeafBat, x, y);
                h.For(1.0).Down(Keys.D);
                h.Until(() => session.Mobs.All.Any(m => m.State != MobState.Idle), 5);
                h.Up(Keys.D).For(0.2);
                stage.Fights(12);
                h.For(1.0);
            }
            Meets("05-rattlers", 4, 22, (Creatures.Rattler, 7, -1), (Creatures.Rattler, 6.5, 1.5), (Creatures.Rattler, -7, 0.4));
            Meets("06-candlebones", 2, 22, (Creatures.Candlebones, 6, 0));
            Meets("07-old-guard", 2.5, 24, (Creatures.OldGuard, 6, 0.3));
            Meets("08-bone-archer", 3.5, 24, (Creatures.BoneArcher, 7.5, -1), (Creatures.Rattler, 6, 1));
            if (Wanted("09"))
            {
                // Two of them fall; they are called up again; and once whoever calls has fallen, so have they.
                stage.Stand(-1, 0.5);
                film.Scene("09-hexbones");
                Mob hexer = stage.Bring(Creatures.Hexbones, 7.5, -1);
                Mob[] others = [stage.Bring(Creatures.Rattler, 4.5, 1), stage.Bring(Creatures.Rattler, 5, -2)];
                stage.Fights(14, 0.5, () => others.All(m => m.State == MobState.Fallen));
                h.Until(() => others.Any(m => m.State != MobState.Fallen), 9);
                stage.Fights(3, 3);
                stage.Fights(24);
                Check.That(hexer.State == MobState.Fallen, "In the end it has fallen too.");
                h.For(1.6);
            }
        }
        if (Wanted("11", "12", "13", "14", "15"))
        {
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
            Meets("11-goblins", 5, 20, (Creatures.Goblin, 7, -1), (Creatures.Goblin, 6.5, 1.5), (Creatures.Goblin, -7, 0.4));
            Meets("12-archers", 4, 22, (Creatures.GoblinArcher, 7.5, -1), (Creatures.Goblin, 6, 1), (Creatures.GoblinArcher, -7, -1));
            Meets("13-brute", 5, 24, (Creatures.GoblinBrute, 6, 0.3));
            Meets("14-witch", 7, 34, (Creatures.GoblinWitch, 8, -1), (Creatures.Goblin, 5.5, 1), (Creatures.Goblin, 6, -2));
            Meets("15-horn", 5, 30, (Creatures.GoblinRunt, 5.5, 0), (Creatures.Goblin, 10.5, -1), (Creatures.Goblin, 10.5, 1), (Creatures.GoblinBrute, -10, 1));
        }
        if (Wanted("16"))
        {
            stage.Hollow("/go cinderways", Tiles.Ash, Tiles.BasaltWall, Tiles.LooseStones);
            Meets("16-soot-goblins", 5, 22, (Creatures.SootGoblin, 7, -1), (Creatures.SootGoblin, 6.4, 1.6), (Creatures.SootGoblin, -7, 0.4));
        }
        if (Wanted("17"))
        {
            stage.Hollow("/go slate-hollow", Tiles.SlateGround, Tiles.SlateWall, Tiles.LooseStones);
            Meets("17-mine-goblins", 4, 20, (Creatures.MineGoblin, 7, -1), (Creatures.MineGoblin, 6.4, 1.6));
        }
        if (Wanted("18"))
        {
            stage.Hollow("/go strand", Tiles.ShoreSand, Tiles.None, Tiles.None);
            Meets("18-shore-goblins", 4, 20, (Creatures.ShoreGoblin, 6, -1), (Creatures.ShoreGoblin, 5.4, 1.6), (Creatures.ShoreGoblin, -6, 0.4));
        }
        if (Wanted("03"))
        {
            stage.Hollow("/go cinderways", Tiles.Ash, Tiles.BasaltWall, Tiles.LooseStones);
            Meets("03-cinder-bats", 4, 16, (Creatures.CinderBat, 7, -1), (Creatures.CinderBat, 6.4, 1), (Creatures.CinderBat, 7.6, 0.4));
        }
        if (Wanted("04"))
        {
            stage.Hollow("/go slate-hollow", Tiles.SlateGround, Tiles.SlateWall, Tiles.LooseStones);
            Meets("04-slate-bats", 3, 18, (Creatures.SlateBat, 6, -1), (Creatures.SlateBat, 6.6, 1.4));
        }
    }
}
