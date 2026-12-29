// The plots of a world (decision 0053): squares of Size tiles, the unit of planning past the first area, as the
// model's pieces of 64 are. Each is planned from the seed and its place alone (Plot.cs), when first asked for, and
// kept here as a cache: an instance's, never iterated to decide anything, never saved. Asked in any order, by any
// plan of the seed, a plot is the same plot; nothing about when a chunk is made depends on what this holds, so a
// world saved and opened again (its cache empty) is made as one played straight through.
//
// A plot's things never reach further than Reach tiles past its edge, so a tile asks only the plots within Reach of
// it (at most four), and a chunk, with its apron, at most four.

using Engine;
using Game.Worlds;

namespace Game.Gen;

public sealed class Plots
{
    /// <summary>A plot's side, in tiles: four chunks.</summary>
    public const int Size = 64;

    /// <summary>How far past its edge anything a plot plans may reach, in tiles.</summary>
    public const int Reach = 4;

    readonly Plan plan;
    readonly Dictionary<(int, int), Plot> made = [];

    public Plots(Plan plan) => this.plan = plan;

    /// <summary>How many plots this cache has planned: a counter for tests of what a tick may do (decision 0051).</summary>
    public int Planned { get; private set; }

    /// <summary>The plot at a place, by plots across and down, planned now if it is not yet.</summary>
    public Plot At(int px, int py)
    {
        if (made.TryGetValue((px, py), out Plot? plot)) return plot;
        plot = new Plot(plan, px, py);
        made[(px, py)] = plot;
        Planned++;
        return plot;
    }

    /// <summary>True if the plot at a place is planned already.</summary>
    public bool Has(int px, int py) => made.ContainsKey((px, py));

    /// <summary>Forgets every plot planned: a seam for tests that what is planned ahead never changes what happens.</summary>
    public void Forget() => made.Clear();

    /// <summary>The plot a tile is in, along one axis.</summary>
    public static int Of(int tile) => Num.FloorDiv(tile, Size);

    /// <summary>The plots whose things may reach a rectangle of tiles, from (x0, y0) to (x1, y1) inclusive: first and last, across and down.</summary>
    public static (int Px0, int Py0, int Px1, int Py1) Touching(int x0, int y0, int x1, int y1) =>
        (Of(x0 - Reach), Of(y0 - Reach), Of(x1 + Reach), Of(y1 + Reach));

    /// <summary>
    /// The plots a chunk's making may ask, its apron included. The lumps on its floor are looked for by whole squares of their own (Lumps.cs), which read a little past their edges, so it is the plots
    /// all those squares may ask: at most two across and two down still, since two squares and what they read are no broader than a plot.
    /// </summary>
    public static (int Px0, int Py0, int Px1, int Py1) For(int cx, int cy)
    {
        static (int, int) Read(int from)
        {
            int first = from * Chunk.Size - ChunkGen.Apron, last = first + Chunk.Size - 1 + 2 * ChunkGen.Apron;
            return (Num.FloorDiv(first, Lumps.Across) * Lumps.Across - Lumps.Past, (Num.FloorDiv(last, Lumps.Across) + 1) * Lumps.Across - 1 + Lumps.Past);
        }
        ((int x0, int x1), (int y0, int y1)) = (Read(cx), Read(cy));
        return Touching(x0, y0, x1, y1);
    }
}
