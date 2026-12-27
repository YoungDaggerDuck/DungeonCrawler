// Maps of where the island's lands run into each other (decision 0173), a few pixels to a tile, from the map and the cave alone: build/shots/stillfire/maps/. To tune the belt by, and to look at.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class BorderMaps
{
    [Test]
    public static void MapsOfTheBelt()
    {
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var plan = new Plan(seed);
            const int half = 420;
            var map = new PixelCanvas(2 * half, 2 * half);
            int moss = plan.Rules.IndexOf("mossdeep"), belt = 0, own = 0, land = 0;
            int[] share = new int[2];
            for (int y = -half; y < half; y++)
                for (int x = -half; x < half; x++)
                {
                    BiomeAt at = plan.Map.At(x, y);
                    var cell = new Cell { Biome = at };
                    Cave.Apply(plan, x, y, ref cell);
                    Rgba c = at.Zone < 2 ? new Rgba(30, 26, 40) : cell.Wall == Tiles.ColumnWall ? new Rgba(96, 88, 150) : cell.Ground == Tiles.ColumnGround ? new Rgba(170, 160, 225)
                        : cell.Wall != Tiles.None ? (at.Of == moss ? new Rgba(34, 66, 34) : new Rgba(72, 46, 38)) : at.On == moss ? new Rgba(104, 160, 74) : new Rgba(196, 140, 96);
                    if (at.Zone >= 2) share[at.On == moss ? 0 : 1]++;
                    if (at.Zone >= 2) (land, belt, own) = (land + 1, belt + (at.Weight > 0 ? 1 : 0), own + (at.Border != 0 ? 1 : 0));
                    map.SetPixel(x + half, y + half, c);
                }
            Repo.SaveShot($"stillfire/maps/seed-{seed}.png", map);
            Console.WriteLine($"    seed {seed}: of all of it the lands have {100.0 * share[0] / land:0} and {100.0 * share[1] / land:0} %");
            Console.WriteLine($"    seed {seed}: of {land} tiles round home {100.0 * belt / land:0.0} % lie in the belt, {100.0 * own / land:0.0} % are the border's own");
        }
    }
}
