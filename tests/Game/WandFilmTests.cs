// The two wands filmed in the real window (decision 0124): each used a few times against slimes that come. build/shots/wands/film/, a frame of the window for each fifteenth of a second, or a thirtieth
// when a film to send is made (SANDBOX_FILM=1). The film is for the eye; what they do is held by WandTests.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class WandFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void BothWandsFilmed(Renderer2D renderer)
    {
        bool toSend = Environment.GetEnvironmentVariable("SANDBOX_FILM") == "1";
        string folder = Repo.PathOf("build", "shots", "wands", "film");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, folder);
        h.Session.Spawning.Quiet = true;
        (int cx, int cy) = ((int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS));
        for (int y = -7; y <= 7; y++)
            for (int x = -13; x <= 13; x++)
            {
                h.World.SetTile(TileLayer.Object, cx + x, cy + y, Tiles.None);
                h.World.SetTile(TileLayer.Ground, cx + x, cy + y, Tiles.EarthGround);
                h.World.SetTile(TileLayer.Wall, cx + x, cy + y, Math.Abs(x) == 13 || Math.Abs(y) == 7 ? Tiles.EarthWall : Tiles.None);
            }
        foreach ((int x, int y) in new[] { (-9, -5), (-3, -6), (4, -6), (10, -4), (-10, 4), (-4, 6), (5, 6), (10, 3) }) h.World.SetTile(TileLayer.Object, cx + x, cy + y, Tiles.Torch);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.Player.Bag.Put(0, new ItemStack(Items.BloomWand, 1));
        h.Player.Bag.Put(1, new ItemStack(Items.BreachWand, 1));
        h.Player.Bag.Put(2, new ItemStack(Items.StoneSword, 1));
        int saved = 0, step = toSend ? 2 : 4;
        void Roll(double seconds)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 60 / step); i++)
            {
                for (int k = 0; k < step; k++) h.Frame();
                window.Save($"{saved++:0000}", pointer: false);
            }
        }
        Mob Bring(ushort kind, double x, double y) => h.Session.Mobs.Spawn(kind, (cx + x) * TS, (cy + y) * TS);
        Mob? Nearest() => h.Session.Mobs.All.Where(m => m.Alive).OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)).FirstOrDefault();
        void Cast(double every, int times)
        {
            for (int i = 0; i < times && Nearest() is { } at; i++)
            {
                h.PointAt(at.Body.X / TS, at.Body.Y / TS).Button();
                Roll(0.1);
                h.Button(false);
                Roll(every - 0.1);
            }
            h.RestPointer();
        }

        h.Player.StandAt((cx - 1.5) * TS, (cy + 0.5) * TS);
        h.Tap(Keys.D1).RestPointer().For(1.0);
        foreach ((ushort kind, double x, double y) in new[] { (Creatures.MossSlime, 3.6, -1.0), (Creatures.PetalSlime, 4.2, 0.8), (Creatures.PuddleSlime, -7.5, 2.2) }) Bring(kind, x, y);
        Roll(0.5);
        Cast(1.0, 6);
        Roll(0.8);
        foreach (Mob mob in h.Session.Mobs.All.ToList()) h.Session.Mobs.LetGo(mob);
        h.Player.StandAt((cx - 2.5) * TS, (cy + 0.5) * TS);
        h.Tap(Keys.D2).For(0.6);
        h.Player.Glow = GlowStore.Most;
        foreach ((ushort kind, double x, double y) in new[] { (Creatures.MossSlime, 2.6, 0.2), (Creatures.PetalSlime, 5.2, 0.9), (Creatures.EmberSlime, -8.0, 2.4) }) Bring(kind, x, y);
        Roll(0.7);
        Cast(1.5, 5);
        Roll(1.2);
        Check.That(saved > 100, "Both are filmed.");
    }
}
