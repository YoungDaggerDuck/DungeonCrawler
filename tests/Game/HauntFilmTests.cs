// Wraiths, ghosts and dragons of stone, filmed in the real window (decision 0274), a scene each: first what it does of itself while somebody only keeps out of its way, and then a fight. In the suite it is a few frames a second; on purpose it is made with
// SANDBOX_FILM=1, then tools/film.sh build/shots/haunts/film haunts.mp4. SANDBOX_SCENES=51,56 makes those alone.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class HauntFilmTests
{
    const int TS = World.TS;
    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(params string[] scenes) => only.Length == 0 || scenes.Any(scene => only.Split(',').Contains(scene[..2]));

    [GpuTest]
    public static void WraithsGhostsAndDragonsOfStone(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        using var film = new Film(renderer, session, false, ["haunts", "film"]);
        var stage = new FightStage(film, session) { Keeps = 3 };
        Hands h = film.Hands;
        // (They last longer than a stone sword does, decision 0275.)
        stage.Holds(Items.Named("iron-sword")!.Id);

        // More light than such a hollow has: one is to see how each of them is made.
        void Lit()
        {
            foreach ((int x, int y) in new[] { (-10, 0), (10, 0), (-3, 5), (2, -5), (8, 3), (-8, 3), (-5, -4), (5, -4), (2, 5) })
                if (!h.World.IsWall(stage.X + x, stage.Y + y) && h.World.GetTile(TileLayer.Object, stage.X + x, stage.Y + y) == Tiles.None) h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.Torch);
        }

        void Meets(string scene, double wary, double atMost, params (ushort, double, double)[] them)
        {
            if (!Wanted(scene)) return;
            stage.Stand(0, 0.5);
            film.Scene(scene);
            stage.Meets(wary, atMost, them);
            h.For(2.0);
        }

        // Somebody walks up to what lies in wait, and it is awake.
        void Walks(string scene, double wary, double atMost, params (ushort, double, double)[] them)
        {
            if (!Wanted(scene)) return;
            stage.Stand(-4.5, 0.5);
            foreach ((ushort kind, double x, double y) in them) stage.Bring(kind, x, y);
            film.Scene(scene);
            h.For(1.4).Down(Keys.D);
            h.Until(() => session.Mobs.All.Any(m => m.State != MobState.Idle), 6);
            h.Up(Keys.D).For(0.4);
            stage.Meets(wary, atMost);
            h.For(2.6);
        }

        if (Wanted("51", "53", "56", "57"))
        {
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
            Lit();
            Meets("51-hollow-cloak", 12, 26, (Creatures.Wraith, 4.5, -1.0));
            Meets("53-moth-cloak", 12, 26, (Creatures.MothWraith, 4.5, -1.0));
            Meets("56-ghost", 13, 16, (Creatures.Ghost, 7.5, -4.5), (Creatures.Ghost, -7.0, 4.0));
            if (Wanted("57"))
            {
                // He goes by, and is after nobody; until he is.
                stage.Stand(-1.5, 1.0);
                Mob him = stage.Bring(Creatures.Sleepwalker, 3.5, -1.5);
                film.Scene("57-sleepwalker");
                stage.WalksAfter(8.0);
                session.Fighting.Land(him, new Hit(6, 0, 0, h.Player));
                stage.Meets(10, 18);
                h.For(2.0);
            }
        }
        if (Wanted("52"))
        {
            stage.Hollow("/go cinderways", Tiles.Ash, Tiles.BasaltWall, Tiles.None);
            Lit();
            Meets("52-cold-flame", 12, 26, (Creatures.FlameWraith, 4.5, -1.0));
        }
        if (Wanted("54"))
        {
            stage.Hollow("/go white-marble-hall", Tiles.WhiteMarble, Tiles.WhiteMarbleWall, Tiles.None);
            Meets("54-white-cloak", 12, 26, (Creatures.SnowWraith, 4.5, -1.0));
        }
        if (Wanted("50"))
        {
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
            Lit();
            // (With less in hand, or he would be down before one has seen what he does.)
            stage.Holds(Items.Named("copper-sword")!.Id);
            Meets("50-gleaner", 17, 44, (Creatures.Gleaner, 4.5, -1.0));
        }
        if (Wanted("58", "59", "60", "61", "62"))
        {
            stage.Hollow("/go barrow", Tiles.StoneGround, Tiles.StoneWall, Tiles.None);
            Lit();
            Meets("58-grey-lady", 15, 18, (Creatures.GreyLady, 4.0, -1.0));
            Meets("59-gravedigger", 16, 24, (Creatures.Gravedigger, 4.0, -1.0));
            Meets("60-little-ghost", 14, 10, (Creatures.LittleGhost, 4.0, -1.0));
            Walks("61-gargoyle", 15, 26, (Creatures.Gargoyle, 2.5, 0.2));
            Walks("62-roof-gargoyle", 15, 26, (Creatures.RoofGargoyle, 2.5, 0.2));
        }
        film.Cut();
    }
}
