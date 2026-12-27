// The island's coast as the window shows it (decisions 0160 and 0161), for the owner to judge and for the lead to look at
// after any change to it: frames of the game itself at the strand nearest home, waded out to where the shelf begins, and
// along the shore to where rock stands in the sea. They are saved to build/shots/coast/.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class CoastShotsTests
{
    const int TS = World.TS;

    static (int X, int Y) TileOf(Hands h) => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));

    [GpuTest]
    public static void TheCoastAsTheWindowShowsIt(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.Session.Spawning.Quiet = true;
        using var shots = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "coast"));
        h.Say("/go strand").For(2.5);
        World world = h.World;
        (int X, int Y) at = TileOf(h);
        Check.Equal(Tiles.ShoreSand, world.GetTile(TileLayer.Ground, at.X, at.Y), $"/go strand stands the player on the sand, at ({at.X}, {at.Y}).");
        Check.Equal(h.Session.Rules.IndexOf("strand"), h.Session.Felt.At(at.X, at.Y), "Where the strand is felt.");
        PixelCanvas strand = shots.Save("01-on-the-strand", pointer: false);

        // Out into the water, to the nearest tile of the shallows that has the shelf beside it.
        bool Edge(int x, int y) => world.GetTile(TileLayer.Ground, x, y) == Tiles.SeaShallows &&
            (world.GetTile(TileLayer.Ground, x + 1, y) == Tiles.SeaShelf || world.GetTile(TileLayer.Ground, x - 1, y) == Tiles.SeaShelf ||
             world.GetTile(TileLayer.Ground, x, y + 1) == Tiles.SeaShelf || world.GetTile(TileLayer.Ground, x, y - 1) == Tiles.SeaShelf);
        List<(int X, int Y)>? way = Hands.WayTo(world, at, Edge, furthest: 80);
        Check.That(way != null, "From the strand there is a way on foot out through the shallows to where the shelf begins.");
        int half = way!.Count / 2;
        Check.That(h.Follow(way.Take(half).ToList()), "The player wades half of it.");
        h.For(0.8);
        shots.Save("02-wading", pointer: false);
        Check.That(h.Follow(way.Skip(half).ToList()), "And the rest.");
        h.For(0.8);
        at = TileOf(h);
        Check.That(Tiles.IsWade[world.GetTile(TileLayer.Ground, at.X, at.Y)], $"They stand in the shallows at their outer edge ({at.X}, {at.Y}).");
        PixelCanvas edge = shots.Save("03-where-the-shelf-begins", pointer: false);
        Check.That(Differ(strand, edge) > 0.5, "The window shows another place there than on the strand.");
    }

    // The share of two frames' pixels that differ.
    static double Differ(PixelCanvas a, PixelCanvas b)
    {
        int differ = 0;
        ReadOnlySpan<uint> p = a.Pixels, q = b.Pixels;
        for (int i = 0; i < p.Length; i++) if (p[i] != q[i]) differ++;
        return differ / (double)p.Length;
    }
}
