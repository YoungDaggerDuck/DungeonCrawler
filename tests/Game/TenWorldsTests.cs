// Ten worlds, for the owner to judge whether their meadows and ponds differ enough (decision 0089; the owner, 19 December
// 2026: "generate 10 random worlds and show me the outcome"). For the first ten seeds from 1 that have one, the meadow nearest the start
// that holds a pool, painted and lit as the game shows it (the art lab's lit screen), whole and its pool close: saved to
// build/shots/worlds/, with a sheet of the ten ponds and one of the ten meadows. It checks that no two ponds are alike.
// And the oasis (the skywell, its palms the owner's own: decision 0103) nearest the start in six worlds.

using Game.Art.Terrain;
using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class TenWorldsTests
{
    const int Worlds = 10;

    [Test]
    public static void TenWorldsHaveMeadowsAndPondsOfTheirOwn()
    {
        var art = new ArtLibrary();
        var ponds = new List<PixelCanvas>();
        var meadows = new List<PixelCanvas>();
        var shapes = new HashSet<string>();
        int allDetails = 0;
        for (int seed = 1; ponds.Count < Worlds; seed++)
        {
            var plan = new Plan(seed);
            int index = plan.Structures.IndexOf("meadow");
            World world = new(seed);
            Laid? found = null;
            (int X0, int Y0, int X1, int Y1) pool = default;
            foreach (Laid laid in plan.PlacedIn(-640, -640, 639, 639).Where(l => l.Kind == index).OrderBy(l => Math.Abs(l.X) + Math.Abs(l.Y)))
            {
                for (int cy = Num.FloorDiv(laid.Y - 2, Chunk.Size); cy <= Num.FloorDiv(laid.Y + laid.Height + 2, Chunk.Size); cy++)
                    for (int cx = Num.FloorDiv(laid.X - 2, Chunk.Size); cx <= Num.FloorDiv(laid.X + laid.Width + 2, Chunk.Size); cx++)
                        if (world.GetChunk(cx, cy) == null) world.AddChunk(ChunkGen.Make(plan, cx, cy));
                pool = (int.MaxValue, int.MaxValue, int.MinValue, int.MinValue);
                for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                    for (int x = laid.X; x < laid.X + laid.Width; x++)
                        if (world.GetTile(TileLayer.Ground, x, y) == Tiles.PoolWater)
                            pool = (Math.Min(pool.X0, x), Math.Min(pool.Y0, y), Math.Max(pool.X1, x), Math.Max(pool.Y1, y));
                if (pool.X1 >= pool.X0) { found = laid; break; }
            }
            if (found == null)
            {
                Console.WriteLine($"    seed {seed}: no meadow with a pool within ten plots of the start");
                Check.That(seed < 2 * Worlds, "Most worlds have a meadow with a pool within ten plots of the start.");
                continue;
            }
            var shape = new System.Text.StringBuilder();
            for (int y = pool.Y0; y <= pool.Y1; y++)
            {
                for (int x = pool.X0; x <= pool.X1; x++) shape.Append(world.GetTile(TileLayer.Ground, x, y) == Tiles.PoolWater ? 'w' : '.');
                shape.Append('/');
            }
            shapes.Add(shape.ToString());

            (int mx, int my) = found!.Middle;
            PixelCanvas meadow = ArtLab.Subjects.LitScreen(plan, art, mx, my, found.Width + 2, found.Height + 2, world);
            int px = (pool.X0 + pool.X1 + 1) / 2, py = (pool.Y0 + pool.Y1 + 1) / 2;
            PixelCanvas pond = ArtLab.Subjects.LitScreen(plan, art, px, py, 22, 13, world);
            Repo.SaveShot($"worlds/seed-{seed:00}-meadow.png", Pixels.Enlarged(meadow, 2));
            Repo.SaveShot($"worlds/seed-{seed:00}-pond.png", Pixels.Enlarged(pond, 3));
            meadows.Add(meadow);
            ponds.Add(pond);
            // The grass's rare details (decision 0096): on tiles of grass with grass all round, about the owner's 25 a meadow (10 to 15, then doubled).
            TileLook grass = TerrainLooks.Ground(Tiles.SkyGrass).Tile!;
            int details = 0, plainTiles = 0, skyGrass = 0;
            for (int y = found.Y; y < found.Y + found.Height; y++)
                for (int x = found.X; x < found.X + found.Width; x++)
                {
                    bool plain = true;
                    if (world.GetTile(TileLayer.Ground, x, y) == Tiles.SkyGrass) skyGrass++;
                    for (int dy = -1; dy <= 1 && plain; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            if (world.GetTile(TileLayer.Ground, x + dx, y + dy) != Tiles.SkyGrass || world.GetTile(TileLayer.Wall, x + dx, y + dy) != Tiles.None) plain = false;
                    if (plain) plainTiles++;
                    if (plain && grass.DetailAt(x, y) >= 0) details++;
                }
            allDetails += details;
            Console.WriteLine($"    seed {seed}: the meadow at ({found.X}, {found.Y}), {found.Width} by {found.Height}; its pool {pool.X1 - pool.X0 + 1} by {pool.Y1 - pool.Y0 + 1}; {details} details in its grass ({plainTiles} tiles of plain grass of {skyGrass})");
        }
        Repo.SaveShot("worlds/ponds.png", Sheet(ponds, 2, 2));
        Repo.SaveShot("worlds/meadows.png", Sheet(meadows, 2, 1));
        Check.Equal(Worlds, shapes.Count, "No two of the ten worlds' ponds have the same shape.");
        Console.WriteLine($"    {allDetails / (double)Worlds:F1} details in a meadow's grass on the mean");
        Check.That(allDetails >= Worlds * 15 && allDetails <= Worlds * 40, $"A meadow's grass holds about the owner's 25 details ({allDetails / (double)Worlds:F1} on the mean).");
    }

    [Test]
    public static void SixWorldsHaveOases()
    {
        // The owner, 20 December 2026: "show me the meadow and the oasis!". The skywell nearest the start of six worlds,
        // painted and lit as the game shows it: saved to build/shots/worlds/, and a sheet of the six. Each holds palms.
        var art = new ArtLibrary();
        var oases = new List<PixelCanvas>();
        for (int seed = 1; seed <= 6; seed++)
        {
            var plan = new Plan(seed);
            int index = plan.Structures.IndexOf("skywell");
            World world = new(seed);
            Laid? laid = plan.PlacedIn(-640, -640, 639, 639).Where(l => l.Kind == index).OrderBy(l => Math.Abs(l.X) + Math.Abs(l.Y)).FirstOrDefault();
            Check.That(laid != null, $"World {seed} has a skywell within ten plots of the start.");
            for (int cy = Num.FloorDiv(laid!.Y - 4, Chunk.Size); cy <= Num.FloorDiv(laid.Y + laid.Height + 4, Chunk.Size); cy++)
                for (int cx = Num.FloorDiv(laid.X - 4, Chunk.Size); cx <= Num.FloorDiv(laid.X + laid.Width + 4, Chunk.Size); cx++)
                    if (world.GetChunk(cx, cy) == null) world.AddChunk(ChunkGen.Make(plan, cx, cy));
            int palms = 0, water = 0;
            for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                for (int x = laid.X; x < laid.X + laid.Width; x++)
                {
                    if (world.GetTile(TileLayer.Object, x, y) == Tiles.Greatfern) palms++;
                    if (world.GetTile(TileLayer.Ground, x, y) == Tiles.SpringWater) water++;
                }
            (int mx, int my) = laid.Middle;
            PixelCanvas oasis = ArtLab.Subjects.LitScreen(plan, art, mx, my, laid.Width + 4, laid.Height + 4, world);
            Repo.SaveShot($"worlds/seed-{seed:00}-oasis.png", Pixels.Enlarged(oasis, 3));
            oases.Add(oasis);
            Console.WriteLine($"    seed {seed}: the skywell at ({laid.X}, {laid.Y}), {laid.Width} by {laid.Height}, {palms} palms, {water} tiles of its spring");
            Check.That(water >= 20, $"The skywell of world {seed} holds its spring ({water} tiles).");
            Check.That(palms >= 3, $"The skywell of world {seed} holds its palms ({palms}).");
        }
        Repo.SaveShot("worlds/oases.png", Sheet(oases, 3, 2));
    }

    // Pictures side by side in rows of `across`, each enlarged so many times, a dark gap between.
    static PixelCanvas Sheet(List<PixelCanvas> pictures, int across, int times)
    {
        int w = pictures.Max(p => p.Width) * times, h = pictures.Max(p => p.Height) * times, gap = 8;
        int rows = (pictures.Count + across - 1) / across;
        var sheet = new PixelCanvas(across * (w + gap) + gap, rows * (h + gap) + gap);
        var dark = new Rgba(28, 24, 34);
        for (int y = 0; y < sheet.Height; y++)
            for (int x = 0; x < sheet.Width; x++) sheet.SetPixel(x, y, dark);
        for (int i = 0; i < pictures.Count; i++)
        {
            PixelCanvas big = Pixels.Enlarged(pictures[i], times);
            int ox = gap + i % across * (w + gap), oy = gap + i / across * (h + gap);
            for (int y = 0; y < big.Height; y++)
                for (int x = 0; x < big.Width; x++) sheet.SetPixel(ox + x, oy + y, big.GetPixel(x, y));
        }
        return sheet;
    }
}
