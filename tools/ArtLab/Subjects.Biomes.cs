// The biomes as the game shows them (decision 0047), for the owner to judge: screens of real cave from a fresh
// plan of seed 1, painted by the overview's painter (Overview.Paint) and put under a torch. Each biome that can be
// stood in at its middle, on open ground; each band at its inner border, where the cave beside it is most open;
// the rimstone band's outer border into the ring; and a border of the ring's two biomes, where both are most
// open. The hub is Subjects.cs; the sheet is written by Lab.Report.cs as biomes.png.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace ArtLab;

public static partial class Subjects
{
    /// <summary>A screen's size in tiles: about what the game shows at 1280 × 720.</summary>
    public const int ScreenWide = 30, ScreenHigh = 17;

    /// <summary>The biome screens of seed 1, with their names.</summary>
    public static List<(string Name, PixelCanvas Picture)> Biomes()
    {
        var art = new ArtLibrary();
        var plan = new Plan(1);
        BiomeRules rules = plan.Rules;
        var screens = new List<(string, PixelCanvas)>();
        void Add(string name, (int X, int Y) at) => screens.Add((name, Under(Screen(plan, art, at.X, at.Y), TorchLight)));

        for (int b = 0; b < rules.Biomes.Count; b++)
        {
            BiomeRule biome = rules.Biomes[b];
            if (biome.Open != null)
            {
                (int mx, int my) = plan.Map.MiddleOf(b);
                Add($"{biome.Kind.Title}: its middle", ChunkGen.OpenNear(plan, b, mx, my, 32) ?? (mx, my));
            }
            else Add($"{biome.Kind.Title}: its inner border", Round(plan, rules.Zones[biome.Zone].Inner, b, -1));
        }

        int rimstone = rules.IndexOf("rimstone"), mossdeep = rules.IndexOf("mossdeep"), cinderways = rules.IndexOf("cinderways");
        Add("Rimstone into the ring", Round(plan, rules.Zones[rules.Biomes[rimstone].Zone].Outer, rimstone, -1));
        int ring = rules.Biomes[mossdeep].Zone;
        ZoneRule zone = rules.Zones[ring];
        var across = new List<(int X, int Y)>();
        for (int k = 0; k < 4; k++)
            for (int r = zone.Inner + 12; r <= zone.Outer - 12; r += 8)
                across.Add(Bearing.Point((plan.Map.TurnOf(ring) + k * Bearing.Quarter) & (Bearing.Turn - 1), r));
        Add("Mossdeep into Cinderways", Best(plan, across, mossdeep, cinderways));
        return screens;
    }

    // The place on a circle round the centre, at 64 bearings, where a screen shows most of both sides.
    static (int X, int Y) Round(Plan plan, int radius, int one, int other) =>
        Best(plan, [.. Enumerable.Range(0, 64).Select(k => Bearing.Point(k * (Bearing.Turn / 64), radius))], one, other);

    // Of some places, the one whose screen shows most of the side that shows less: of a biome that can be stood
    // in, its open tiles; of a band, any of its tiles. A side of -1 is any biome but the other. Ties to the first.
    static (int X, int Y) Best(Plan plan, List<(int X, int Y)> places, int one, int other)
    {
        (int X, int Y) best = places[0];
        int most = -1;
        foreach ((int x, int y) in places)
        {
            int a = 0, b = 0;
            for (int j = -ScreenHigh / 2; j <= ScreenHigh / 2; j += 2)
                for (int i = -ScreenWide / 2; i < ScreenWide / 2; i += 2)
                {
                    Cell cell = ChunkGen.Cell(plan, x + i, y + j);
                    int biome = cell.Biome.Biome;
                    bool shows = plan.Rules.Biomes[biome].Open == null || (cell.Ground != 0 && cell.Wall == 0);
                    if (!shows) continue;
                    if (biome == one || (one == -1 && biome != other)) a++;
                    else if (biome == other || other == -1) b++;
                }
            if (Math.Min(a, b) > most) (most, best) = (Math.Min(a, b), (x, y));
        }
        return best;
    }

    // A screen of the world a fresh plan makes, centred on a tile, in full light: a screen of the game, or so many tiles.
    static PixelCanvas Screen(Plan plan, ArtLibrary art, int x, int y, int wide = ScreenWide, int high = ScreenHigh)
    {
        int tx = x - wide / 2, ty = y - high / 2;
        var world = new World(plan.Seed);
        for (int cy = Num.FloorDiv(ty - 2, Chunk.Size); cy <= Num.FloorDiv(ty + high + 2, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(tx - 2, Chunk.Size); cx <= Num.FloorDiv(tx + wide + 2, Chunk.Size); cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        return Overview.Paint(world, art, tx, ty, wide, high);
    }
}
