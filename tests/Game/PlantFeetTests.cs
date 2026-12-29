// Where what one walks through stands (decision 0191): its foot is the bottom row of its tile, so whoever has their feet lower on the screen is in front of it, and nobody is ever seen behind a plant they stand before (the owner, 28 December 2026:
// "we need to make sure foliage always is at the very bottom of its tile"). The picture build/shots/plant-feet.png has somebody behind a row of each, a pixel behind, and before it.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PlantFeetTests
{
    const int TS = World.TS;

    [Test]
    public static void EveryPlantOneWalksThroughStandsOnTheBottomOfItsTile()
    {
        var art = new ArtLibrary();
        int kinds = 0, pictures = 0;
        foreach (TileKind kind in Tiles.All.Where(k => k.Layer == TileLayer.Object && ObjectArt.IsFoliage(k.Id)))
        {
            kinds++;
            for (int i = 0; i < ObjectArt.Pictures(kind.Id); i++)
            {
                Picture picture = art.Object(kind.Id, i);
                int foot = ObjectArt.FootOf(picture.Colour);
                if (foot < 0) continue;
                pictures++;
                Check.Equal(foot, picture.OriginY, $"The lowest pixel of {kind.Name} {i} is on the bottom row of its tile.");
                Check.Equal(0, picture.Back, $"And {kind.Name} is told from the south side of its tile as to who is in front.");
            }
        }
        Check.That(kinds > 30 && pictures > 100, $"There are many ({kinds} kinds, {pictures} pictures).");
        foreach (ushort grows in new[] { Tiles.TallGrass, Tiles.Fern, Tiles.Reeds, Tiles.Sedge, Tiles.Flowers, Tiles.WhiteFlowers, Tiles.Mushrooms, Tiles.Glowcap, Tiles.SilverFern, Tiles.Fanleaf, Tiles.Curlfern })
            Check.That(ObjectArt.IsFoliage(grows), $"One walks through {Tiles.Of(grows).Name}.");
        foreach (ushort other in new[] { Tiles.Bush, Tiles.LeafTree, Tiles.Boulder, Tiles.Torch, Tiles.LilyPads })
            Check.That(!ObjectArt.IsFoliage(other), $"{Tiles.Of(other).Name} is none of these.");
    }

    [GpuTest]
    public static void WhoeverHasTheirFeetLowerIsInFront(Renderer2D renderer)
    {
        ushort[] kinds = [Tiles.TallGrass, Tiles.Fern, Tiles.Sedge, Tiles.Reeds, Tiles.Flowers, Tiles.WhiteFlowers, Tiles.Mushrooms, Tiles.Glowcap, Tiles.SeedGrass, Tiles.Pampas, Tiles.Fanleaf, Tiles.SilverFern];
        int across = kinds.Length * 2 + 1, down = 12;
        World world = new TextMap([.. Enumerable.Repeat(new string('^', across), down)]).ToWorld();
        var art = new ArtLibrary();
        Picture somebody = art.Figure(FigureLook.Player, Heading.South, FigurePose.Stand);
        // Three rows of them: with their feet five pixels up the tile, on its last row but one, and two pixels past it.
        int[] feet = [-5, -1, 2];
        PixelCanvas Seen(bool plants, bool people)
        {
            var movers = new List<Mover>();
            for (int k = 0; k < kinds.Length; k++)
                for (int r = 0; r < feet.Length; r++)
                {
                    (int x, int y) = (2 * k + 1, 3 * r + 3);
                    world.SetTile(TileLayer.Object, x, y, plants ? kinds[k] : Tiles.None);
                    if (people) movers.Add(new Mover { Picture = somebody.Colour, OriginX = somebody.OriginX, OriginY = somebody.OriginY, X = (x + 0.5) * TS, Y = (y + 1) * TS + feet[r], Id = movers.Count, Order = 1 });
                }
            using var canvas = new GpuCanvas(renderer, across * TS, down * TS, depth: true);
            using var drawn = new WorldRenderer(world, renderer, art) { Lit = false, Wind = 0 };
            renderer.Begin(canvas);
            drawn.Draw(new View(across * TS, down * TS, 1, 0, 0), 0, [.. movers]);
            renderer.End();
            return canvas.Read();
        }
        PixelCanvas both = Seen(true, true), alone = Seen(false, true);
        Repo.SaveShot("plant-feet.png", Pixels.Enlarged(both, 3));
        for (int k = 0; k < kinds.Length; k++)
            for (int r = 0; r < feet.Length; r++)
            {
                // How much of somebody is hidden: of what is seen of them with no plant there, what is another colour with it.
                int hidden = 0, x0 = (2 * k + 1) * TS + TS / 2 - somebody.OriginX, y0 = (3 * r + 4) * TS + feet[r] - somebody.OriginY;
                for (int v = 0; v < somebody.Height; v++)
                    for (int u = 0; u < somebody.Width; u++)
                        if (somebody.Colour.GetPixel(u, v).A > 127 && both.GetPacked(x0 + u, y0 + v) != alone.GetPacked(x0 + u, y0 + v)) hidden++;
                string name = Tiles.Of(kinds[k]).Name;
                if (feet[r] > 0) Check.Equal(0, hidden, $"Somebody whose feet are lower than {name} is wholly in front of it.");
                else Check.That(hidden > 0, $"Somebody whose feet are {-feet[r]} pixels up from its foot is behind {name}.");
            }
    }
}
