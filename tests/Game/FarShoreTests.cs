// The far lands that have a shore of their own and keep off sand (decision 0278: Whitefell, its black sand and its ice), asked of what generation makes (Gen/BiomeMap.cs, Content's FarLand): that no snow lies near warm sand anywhere on an island, a beach's, a valley's or an
// oasis's; that none comes to the water either, since the black sand always lies between; and that ice lies on that shore alone.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class FarShoreTests
{
    /// <summary>How many tiles there are between the nearest snow and the nearest warm sand, at the least.</summary>
    const int Apart = 12;

    // All the chunks of a far land and of what lies round it, and the box they fill, in tiles.
    static (int X, int Y, int Wide, int High, Chunk[] Chunks) Round(Plan plan, int which)
    {
        Island island = plan.Map.Island!;
        (int mx, int my) = island.FarMiddles[which];
        // As far out from its middle as any of it lies, and a margin.
        int reach = 0;
        for (int y = my - 640; y <= my + 640; y += 16)
            for (int x = mx - 640; x <= mx + 640; x += 16)
                if (island.Far(x, y, 0, out int of) > 0 && of == which) reach = Math.Max(reach, Math.Max(Math.Abs(x - mx), Math.Abs(y - my)));
        reach += 64;
        int cx0 = Num.FloorDiv(mx - reach, Chunk.Size), cy0 = Num.FloorDiv(my - reach, Chunk.Size), wide = Num.FloorDiv(mx + reach, Chunk.Size) - cx0 + 1, high = Num.FloorDiv(my + reach, Chunk.Size) - cy0 + 1;
        var chunks = new Chunk[wide * high];
        for (int k = 0; k < chunks.Length; k++) chunks[k] = ChunkGen.Make(plan, cx0 + k % wide, cy0 + k / wide);
        return (cx0 * Chunk.Size, cy0 * Chunk.Size, wide, high, chunks);
    }

    [Test]
    public static void SnowKeepsOffWarmSand()
    {
        int whitefell = Array.FindIndex(WorldShape.Zones[^1].Island!.Far, f => f.Biome == "whitefell");
        var nearest = new List<double>();
        for (int seed = 1; seed <= 3; seed++)
        {
            var plan = new Plan(seed);
            (int left, int top, int wide, int high, Chunk[] chunks) = Round(plan, whitefell);
            int w = wide * Chunk.Size, h = high * Chunk.Size, snow = 0, black = 0, ice = 0, floes = 0;
            ushort Ground(int x, int y) => chunks[y / Chunk.Size * wide + x / Chunk.Size].Tiles(TileLayer.Ground)[Chunk.Index(x % Chunk.Size, y % Chunk.Size)];
            // How far each tile lies from the nearest warm sand, by a chamfer there and back.
            var off = new float[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++) off[y * w + x] = Tiles.IsWarmSand(Ground(x, y)) ? 0 : 1e6f;
            for (int pass = 0; pass < 2; pass++)
                for (int n = 0; n < off.Length; n++)
                {
                    int at = pass == 0 ? n : off.Length - 1 - n, x = at % w, y = at / w, turn = pass == 0 ? 1 : -1;
                    foreach ((int dx, int dy, float far) in ((int, int, float)[])[(-1, 0, 1), (0, -1, 1), (-1, -1, 1.414f), (1, -1, 1.414f)])
                    {
                        int nx = x + dx * turn, ny = y + dy * turn;
                        if (nx >= 0 && ny >= 0 && nx < w && ny < h) off[at] = Math.Min(off[at], off[ny * w + nx] + far);
                    }
                }
            (double Far, int X, int Y) least = (1e6, 0, 0);
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                {
                    ushort ground = Ground(x, y);
                    ushort thing = chunks[y / Chunk.Size * wide + x / Chunk.Size].Tiles(TileLayer.Object)[Chunk.Index(x % Chunk.Size, y % Chunk.Size)];
                    if (ground == Tiles.RimeSand) black++;
                    if (thing is Tiles.ShoreIce or Tiles.IcePiece or Tiles.GreatIce) ice++;
                    if (thing is Tiles.Floe or Tiles.GreatFloe or Tiles.Iceberg) floes++;
                    if (!Tiles.IsWhitefell(ground)) continue;
                    snow++;
                    if (off[y * w + x] < least.Far) least = (off[y * w + x], left + x, top + y);
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            Check.That(!Tiles.IsCoast(Ground(x + dx, y + dy)) || Ground(x + dx, y + dy) == Tiles.RimeSand, $"Seed {seed}: what is of the snow land at ({left + x}, {top + y}) touches {Tiles.Of(Ground(x + dx, y + dy)).Name}: black sand lies between it and the sea.");
                }
            nearest.Add(least.Far);
            Console.WriteLine($"    seed {seed}: {snow} tiles of the snow land, {black} of black sand with {ice} of ice on it, {floes} of ice in the sea; the nearest warm sand {(least.Far < 1e5 ? $"{least.Far:0} tiles from snow, at ({least.X}, {least.Y})" : "farther than was looked")}");
            Check.That(snow > 20000 && (black == 0 || ice > 0), $"Seed {seed}: there is a snow land, and ice on its shore.");
            Check.That(least.Far >= Apart, $"Seed {seed}: snow lies {least.Far:0.0} tiles from warm sand, at ({least.X}, {least.Y}): never nearer than {Apart}.");
        }
        Check.That(nearest.Count == 3, "Three islands were looked at.");
    }
}
