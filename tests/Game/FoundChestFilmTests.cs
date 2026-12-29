// The chests of the lands in the window (decision 0212): each kind in rock of its own land, by the light of torches, shut and opened; the strongbox that holds, the moon's chest as the evening comes, and the one with legs, run after and caught. build/shots/found-chests/; SANDBOX_FILM=1 for a film to send.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class FoundChestFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void InEachLand(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(11);
        using var film = new Film(renderer, session, false, ["found-chests"]);
        var stage = new FightStage(film, session);
        Hands h = film.Hands;
        World w = h.World;
        void Row(params string[] lines)
        {
            stage.Alone();
            for (int k = 0; k < lines.Length; k++) Chests.Lay(w, stage.X - 2 * lines.Length + 4 * k + 1, stage.Y - 1, FoundChests.Of(lines[k]));
            h.For(0.4);
        }
        void Opens(int k, int of)
        {
            h.WalkTo(stage.X - 2 * of + 4 * k + 2, stage.Y + 0.6);
            h.Up(Keys.W, Keys.A, Keys.S, Keys.D).Tap(Keys.E).For(1.6).Tap(Keys.E).For(0.3);
        }

        stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
        Row("cave", "mossy", "golden", "deep");
        stage.Stand(-6, 2);
        film.Scene("01-moss");
        h.For(0.6);
        Opens(1, 4);
        Opens(2, 4);
        h.For(0.4);

        stage.Hollow("/go cinderways", Tiles.Ash, Tiles.BasaltWall, Tiles.None);
        Row("cave", "ember", "strongbox", "moon-day");
        stage.Stand(-5, 2);
        film.Scene("02-ash");
        h.For(0.6);
        Opens(1, 4);
        Opens(2, 4);
        h.For(0.3);
        h.Player.Bag.Put(8, new ItemStack(Items.RavenKey, 1));
        Opens(2, 4);
        h.Say("/time 21").For(1.6);
        Opens(3, 4);

        stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
        stage.Alone();
        stage.Stand(-8, 1);
        Mob mob = session.Mobs.Spawn(Creatures.LeggedChest, (stage.X + 1) * TS, (stage.Y + 0.5) * TS);
        film.Scene("03-legs");
        h.For(1.0);
        double took = 0;
        while (took < 14 && session.Mobs.All.Contains(mob))
        {
            h.WalkTowards(mob.Body.X / TS, mob.Body.Y / TS);
            if (session.Wild.Chosen.Thing == WildThing.Legs) h.Tap(Keys.E);
            else h.Frame();
            took += 1.0 / 60;
        }
        h.Up(Keys.W, Keys.A, Keys.S, Keys.D).For(0.8);
        Check.That(!session.Mobs.All.Contains(mob), "It is caught.");
        film.Cut();
    }
}
