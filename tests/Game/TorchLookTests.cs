// What a torch looks like in the real window (decision 0186): one set down, one in the hand while standing and walking, and in the bag, on earth, in slate and on marble: build/shots/torch/*.png. They are looked at beside the picture the owner approved.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TorchLookTests
{
    [GpuTest]
    public static void ATorchOnTheGroundInTheHandAndInTheBag(Renderer2D renderer)
    {
        string folder = Repo.PathOf("build", "shots", "torch");
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(2), art);
        h.Session.Spawning.Quiet = true;
        using var window = new WindowShots(renderer, art, h, folder);
        foreach (string place in new[] { "start", "slate-hollow", "white-marble-hall" })
        {
            if (place != "start") h.Say($"/go {place}").For(1.5);
            for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
            h.Player.Bag.Put(0, new ItemStack(Items.Torch, 20));
            h.Player.Bag.Put(1, new ItemStack(Items.CopperPick, 1));
            h.Tap(Microsoft.Xna.Framework.Input.Keys.D1);
            (int px, int py) = ((int)Math.Floor(h.Player.Body.X / World.TS), (int)Math.Floor(h.Player.Body.Y / World.TS));
            foreach ((int dx, int dy) in new[] { (-3, -1), (3, 1) })
                if (h.World.GetTile(TileLayer.Wall, px + dx, py + dy) == Tiles.None && h.World.GetTile(TileLayer.Object, px + dx, py + dy) == Tiles.None) h.World.SetTile(TileLayer.Object, px + dx, py + dy, Tiles.Torch);
            h.For(0.6);
            window.Save($"{place}-stands", pointer: false);
            h.Down(Microsoft.Xna.Framework.Input.Keys.A);
            h.For(0.35);
            window.Save($"{place}-walks", pointer: false);
            h.Up(Microsoft.Xna.Framework.Input.Keys.A);
            h.For(0.2);
        }
        Check.Equal(8, ObjectArt.TorchFrames, "A torch burns in eight pictures.");
    }
}
