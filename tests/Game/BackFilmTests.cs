// The backs, filmed in the real window (decisions 0170 and 0171), a scene each, where they belong and doing what they do to somebody who plays with keys and the pointer: build/shots/backs/film/<scene>/. The film is for the eye; what they do is held by BackTests
// and MannerTests. In the suite it is thin and silent; made to be watched: SANDBOX_FILM=1, then tools/film.sh build/shots/backs/film backs.mp4.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class BackFilmTests
{
    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(string scene) => only.Length == 0 || only.Split(',').Contains(scene[..2]);

    [GpuTest]
    public static void TheEightBacksWhereTheyBelong(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        using var film = new Film(renderer, session, false, ["backs", "film"]);
        var stage = new FightStage(film, session);
        Hands h = film.Hands;

        foreach ((string land, ushort ground, ushort wall, ushort grows, string[] scenes, ushort[] kinds) in new[]
        {
            ("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap, new[] { "01-mossback", "02-stoneback", "03-plateback", "04-hornback" }, new[] { Creatures.Mossback, Creatures.Stoneback, Creatures.Plateback, Creatures.Hornback }),
            ("/go cinderways", Tiles.Ash, Tiles.BasaltWall, Tiles.LooseStones, ["05-cinderback", "06-slagback", "07-emberback", "08-scorchback"], [Creatures.Cinderback, Creatures.Slagback, Creatures.Emberback, Creatures.Scorchback]),
        })
        {
            if (!scenes.Any(Wanted)) continue;
            stage.Hollow(land, ground, wall, grows);
            for (int k = 0; k < 4; k++)
            {
                if (!Wanted(scenes[k])) continue;
                stage.Stand(0, 0.5);
                film.Scene(scenes[k]);
                if (k == 0) stage.Meets(5, 14, (kinds[0], 7, -1), (kinds[0], 6, 2), (kinds[0], 7.5, 0.6));
                else if (k == 1)
                {
                    stage.Bring(kinds[1], 3.4, -0.6);
                    h.For(1.0).Down(Keys.D);
                    Check.That(h.Until(() => session.Mobs.All.Any(m => m.State != MobState.Idle), 4), "It gets up when somebody is beside it.");
                    h.Up(Keys.D).For(0.3);
                    stage.Fights(14);
                }
                else if (k == 2) stage.Meets(6, 16, (kinds[2], 6.5, -2), (kinds[2], 7, 1), (kinds[2], 6, 0), (kinds[2], 7.5, -1), (kinds[2], 6.4, 2.4));
                else stage.Meets(4.5, 20, (kinds[3], 1.5, -5));
                h.For(0.9);
            }
        }
        if (!Wanted("09") && !Wanted("10")) return;
        stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
        if (Wanted("09"))
        {
            // Several sorts at once.
            stage.Stand(0, 0.5);
            film.Scene("09-together");
            stage.Meets(5, 18, (Creatures.Hornback, 7, 0), (Creatures.Mossback, -7, 1), (Creatures.Plateback, 5, -3), (Creatures.Plateback, 6, -2), (Creatures.Plateback, 6, 3));
            h.For(0.9);
        }
        if (Wanted("10"))
        {
            // And something heavy in hand, which puts them off their blow.
            stage.Stand(0, 0.5);
            h.Player.Bag.Put(0, new ItemStack(Items.FryingPan, 1));
            h.For(0.3);
            film.Scene("10-pan");
            stage.Meets(1.5, 14, (Creatures.Mossback, 6, -1), (Creatures.Mossback, 6.5, 1.5));
            h.For(0.9);
        }
    }
}
