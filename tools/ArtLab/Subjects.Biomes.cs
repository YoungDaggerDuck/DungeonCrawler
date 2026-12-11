// The biomes as the game shows them (decision 0047), for the owner to judge: screens of real cave from a fresh
// plan of seed 1, painted by the overview's painter (Overview.Paint) and put under a torch. Each biome that can be
// stood in at its middle, on open ground; each band at its inner border; and a screen across each border: the
// first area into rimstone, rimstone into the ring, mossdeep into cinderways, the ring into the great wall. The
// hub is Subjects.cs; the sheet is written by Lab.Report.cs as biomes.png.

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
        PixelCanvas At(int x, int y) => Under(Screen(plan, art, x, y), TorchLight);

        for (int b = 0; b < rules.Biomes.Count; b++)
        {
            BiomeRule biome = rules.Biomes[b];
            (int mx, int my) = plan.Map.MiddleOf(b);
            if (biome.Open != null)
            {
                (int x, int y) = ChunkGen.OpenNear(plan, b, mx, my, 32) ?? (mx, my);
                screens.Add(($"{biome.Kind.Name}: its middle", At(x, y)));
            }
            else
            {
                // A band at its inner border, on the bearing of its middle.
                (int x, int y) = Bearing.Point(Bearing.Of(mx, my), rules.Zones[biome.Zone].Inner);
                screens.Add(($"{biome.Kind.Name}: its inner border", At(x, y)));
            }
        }

        int ring = rules.Zones.Count - 2;
        ZoneRule zone = rules.Zones[ring];
        (int ax, int ay) = plan.Map.MiddleOf(rules.IndexOf("mossdeep"));
        (int cx, int cy) = plan.Map.MiddleOf(rules.IndexOf("cinderways"));
        (int x0, int y0) = Bearing.Point(Bearing.Of(ax, ay), rules.Zones[0].Outer);
        screens.Add(("across: the first area into rimstone", At(x0, y0)));
        (int x1, int y1) = Bearing.Point(Bearing.Of(ax, ay), zone.Inner);
        screens.Add(("across: rimstone into mossdeep", At(x1, y1)));
        (int x2, int y2) = Bearing.Point(plan.Map.TurnOf(ring), (zone.Inner + zone.Outer) / 2.0);
        screens.Add(("across: mossdeep into cinderways", At(x2, y2)));
        (int x3, int y3) = Bearing.Point(Bearing.Of(cx, cy), zone.Outer);
        screens.Add(("across: cinderways into the great wall", At(x3, y3)));
        return screens;
    }

    // A screen of the world a fresh plan makes, centred on a tile, in full light.
    static PixelCanvas Screen(Plan plan, ArtLibrary art, int x, int y)
    {
        int tx = x - ScreenWide / 2, ty = y - ScreenHigh / 2;
        var world = new World(plan.Seed);
        for (int cy = Num.FloorDiv(ty - 2, Chunk.Size); cy <= Num.FloorDiv(ty + ScreenHigh + 2, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(tx - 2, Chunk.Size); cx <= Num.FloorDiv(tx + ScreenWide + 2, Chunk.Size); cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        return Overview.Paint(world, art, tx, ty, ScreenWide, ScreenHigh);
    }
}
