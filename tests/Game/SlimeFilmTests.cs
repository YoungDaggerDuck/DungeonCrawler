// The slimes filmed in the real window (decisions 0114 and 0171), each where it belongs, several of them, doing what they do to a player who plays with keys and the pointer: build/shots/slimes/film/<scene>/. The film is for the eye; what each does is
// held by SlimeTests and MannerTests. In the suite it is thin and silent; made to be watched: SANDBOX_FILM=1, then tools/film.sh build/shots/slimes/film slimes.mp4.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;

namespace Tests.Game;

public static class SlimeFilmTests
{
    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(string scene) => only.Length == 0 || only.Split(',').Contains(scene[..2]);

    [GpuTest]
    public static void TheFiveSlimesFilmed(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        using var film = new Film(renderer, session, false, ["slimes", "film"]);
        var stage = new FightStage(film, session);

        foreach ((string scene, string go, ushort ground, ushort wall, ushort grows, double wary, (ushort, double, double)[] them) in new (string, string, ushort, ushort, ushort, double, (ushort, double, double)[])[]
        {
            ("11-moss", "", Tiles.EarthGround, Tiles.EarthWall, Tiles.LooseStones, 5, [(Creatures.MossSlime, 6, -1), (Creatures.MossSlime, 6.5, 1), (Creatures.MossSlime, 5.6, 2.4)]),
            ("12-petal", "/go meadow", Tiles.SkyGrass, Tiles.None, Tiles.None, 3, [(Creatures.PetalSlime, 5, -1), (Creatures.PetalSlime, 5.5, 1.5)]),
            ("13-puddle", "/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap, 1, [(Creatures.PuddleSlime, 2.1, 0.4)]),
            ("14-ember", "/go cinderways", Tiles.Ash, Tiles.BasaltWall, Tiles.LooseStones, 5, [(Creatures.EmberSlime, 5.5, -1), (Creatures.EmberSlime, 6, 1.6)]),
            ("15-bone", "/go barrow", Tiles.StoneGround, Tiles.StoneWall, Tiles.None, 4, [(Creatures.BoneSlime, 5.5, -1), (Creatures.BoneSlime, 6, 1.6)]),
        })
        {
            if (!Wanted(scene)) continue;
            stage.Hollow(go, ground, wall, grows);
            stage.Stand(0, 0.5);
            film.Scene(scene);
            stage.Meets(wary, 16, them);
            film.Hands.For(0.9);
        }
    }
}
