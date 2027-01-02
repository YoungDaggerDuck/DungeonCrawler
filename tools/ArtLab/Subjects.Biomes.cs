// The biomes as the game shows them (decision 0047), for the owner to judge: screens of real cave from a fresh
// plan of seed 1, painted by the overview's painter (Overview.Paint) and put under a torch. Each biome that can be
// stood in at its middle, on open ground with room round it (the island's strand and its shallows too, decision
// 0160); each band where most of its rock is seen beside the cave (the rimstone from the island); the sea past its
// shallows once for each name it has, where it lies nearest the centre; and a border of the island's two lands round
// home, where both are most open. The hub is Subjects.cs; the sheet is written by Lab.Report.cs as biomes.png.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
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

        var seas = new HashSet<string>();
        for (int b = 0; b < rules.Biomes.Count; b++)
        {
            BiomeRule biome = rules.Biomes[b];
            // A biome of places is on no map: its places are on the places' sheet (decision 0073).
            if (biome.OfPlaces) continue;
            if (biome.Stands)
            {
                // About its middle: the first place whose screen is a third open, or the one that is most; for narrow ways in dark rock are mostly black.
                (int mx, int my) = plan.Map.MiddleOf(b);
                (int X, int Y) shown = (mx, my);
                int most = -1;
                foreach ((int ox, int oy) in new[] { (0, 0), (24, 0), (-24, 0), (0, 24), (0, -24), (24, 24), (-24, -24), (24, -24), (-24, 24) })
                {
                    if (most * 3 >= ScreenWide * ScreenHigh || ChunkGen.OpenNear(plan, b, mx + ox, my + oy, Commands.GoSeeks, Commands.GoRoom) is not { } place) continue;
                    RockSeen(plan, place.X, place.Y, biome.Wall, out int open);
                    if (open > most) (most, shown) = (open, place);
                }
                Add($"{biome.Kind.Title}: its middle", shown);
            }
            else if (!biome.Flat) Add($"{biome.Kind.Title}: where the cave meets it", BandPlace(plan, b));
            // The sea past its shallows: once for each name its kinds have, where the first of that name lies nearest the centre.
            else if (seas.Add(biome.Kind.Title)) Add($"{biome.Kind.Title}: out from the shore", plan.Map.MiddleOf(b));
        }

        // Where the island's two lands meet round home: of places a chunk apart whose cave blends toward the other
        // land, the one whose screen shows most of both.
        int mossdeep = rules.IndexOf("mossdeep"), cinderways = rules.IndexOf("cinderways");
        var across = new List<(int X, int Y)>();
        for (int y = -RoundHome; y <= RoundHome; y += 16)
            for (int x = -RoundHome; x <= RoundHome; x += 16)
            {
                BiomeAt at = plan.Map.At(x, y);
                if (at.Weight >= 0.35 && ((at.Biome == mossdeep && at.Other == cinderways) || (at.Biome == cinderways && at.Other == mossdeep))) across.Add((x, y));
            }
        if (across.Count == 0) across.Add((0, 160));
        Add("Mossdeep into Cinderways", Best(plan, across, mossdeep, cinderways));
        return screens;
    }

    /// <summary>How far round home the lab looks for what lies there, in tiles across or down: as far as the ring went before the world was an island (decision 0160).</summary>
    public const int RoundHome = 320;

    /// <summary>
    /// Where a band of solid rock is best seen: of 64 bearings at its inner border and 64 at its outer (if it has
    /// one), the place whose screen shows most faces of the band's own rock. The first area closes in
    /// its own rock before the rimstone, so the band is seen from the ring (the review of milestone 12, S5).
    /// </summary>
    public static (int X, int Y) BandPlace(Plan plan, int band)
    {
        ZoneRule zone = plan.Rules.Zones[plan.Rules.Biomes[band].Zone];
        IEnumerable<int> radii = zone.Endless ? [zone.Inner] : [zone.Inner, zone.Outer];
        (int X, int Y) best = (0, 0);
        int most = -1;
        foreach (int radius in radii)
            for (int k = 0; k < 64; k++)
            {
                (int x, int y) = Bearing.Point(k * (Bearing.Turn / 64), radius);
                // Most faces, of the screens at least a third open: a band seen over a cave, not a wall of black.
                int seen = RockSeen(plan, x, y, plan.Rules.Biomes[band].Wall, out int open);
                if (open * 3 < ScreenWide * ScreenHigh) seen /= 4;
                if (seen > most) (most, best) = (seen, (x, y));
            }
        return best;
    }

    /// <summary>How many faces of a kind of wall a screen centred on a tile shows (RockSeen below).</summary>
    public static int RockSeen(Plan plan, int x, int y, ushort wall) => RockSeen(plan, x, y, wall, out _);

    /// <summary>
    /// How many tiles of a kind of wall a screen centred on a tile shows with their faces: open ground south of them.
    /// A face is where a rock is seen whole; a top shows only a rim before its black. And how many of its tiles are open.
    /// </summary>
    public static int RockSeen(Plan plan, int x, int y, ushort wall, out int open)
    {
        int x0 = x - ScreenWide / 2, y0 = y - ScreenHigh / 2;
        var cells = new Cell[(ScreenWide + 2) * (ScreenHigh + 2)];
        for (int j = 0; j < ScreenHigh + 2; j++)
            for (int i = 0; i < ScreenWide + 2; i++)
                cells[j * (ScreenWide + 2) + i] = ChunkGen.Cell(plan, x0 + i - 1, y0 + j - 1);
        bool Open(int i, int j) => cells[j * (ScreenWide + 2) + i] is { Ground: not 0, Wall: 0 };
        int seen = 0;
        open = 0;
        for (int j = 1; j <= ScreenHigh; j++)
            for (int i = 1; i <= ScreenWide; i++)
            {
                if (Open(i, j)) open++;
                if (cells[j * (ScreenWide + 2) + i].Wall == wall && Open(i, j + 1)) seen++;
            }
        return seen;
    }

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
