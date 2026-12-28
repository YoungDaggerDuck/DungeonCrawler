// Scratch: walls in the game's own frames (not to be kept).
using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class ScratchWallsTests
{
    [GpuTest]
    public static void ScratchWalls(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(3, tables: WorldTables.Game with { Ores = [] }), art);
        h.Session.Spawning.Quiet = true;
        string to = Environment.GetEnvironmentVariable("SANDBOX_TELL") ?? "0";
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "scratch", to));
        void Shot(string name, string where)
        {
            h.Say(where).For(1.0);
            (int px, int py) = ((int)Math.Floor(h.Session.Player.Body.X / 16), (int)Math.Floor(h.Session.Player.Body.Y / 16));
            foreach ((int dx, int dy) in new[] { (-5, -2), (4, 2), (6, -4), (-3, 5), (0, -5), (-9, 3), (10, 1) })
                if (h.Session.Building.CanPlace(Tiles.Of(Tiles.Torch), px + dx, py + dy)) h.World.SetTile(TileLayer.Object, px + dx, py + dy, Tiles.Torch);
            h.For(1.5);
            shots.Save(name, pointer: false);
        }
        Shot("home", "/go start"); Shot("hollows", "/go 40 20"); Shot("moss", "/go mossdeep"); Shot("cinder", "/go cinderways"); Shot("strand", "/go grotto");
    }
}
