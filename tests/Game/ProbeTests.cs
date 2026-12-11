using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class ProbeTests
{
    [Test]
    public static void ProbeBiomeMap()
    {
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed);
            var pic = new PixelCanvas(700, 700);
            Rgba[] colours = [new(60,60,60), new(180, 120, 80), new(40, 90, 110), new(120, 160, 60), new(160, 150, 140), new(90, 50, 30)];
            for (int y = 0; y < 700; y++)
                for (int x = 0; x < 700; x++)
                {
                    int tx = x - 350, ty = y - 350;
                    Cell cell = ChunkGen.Cell(plan, tx, ty);
                    Rgba c = colours[cell.Biome.Biome + 1];
                    if (cell.Ground == 0) c = new Rgba(0, 0, 0); else if (cell.Wall != 0) c = new Rgba((byte)(c.R / 3), (byte)(c.G / 3), (byte)(c.B / 3));
                    if (cell.Biome.Weight > 0) c = new Rgba((byte)Math.Min(255, c.R + 40), c.G, c.B);
                    pic.SetPixel(x, y, c);
                }
            Repo.SaveShot($"probe/biome-map-{seed}.png", pic);
        }
    }
}
