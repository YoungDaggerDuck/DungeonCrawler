// Structures for the console (Commands.cs is the hub; decisions 0048 and 0053): `/go` and `/find` know a structure by
// its name or title in full. The nearest of a kind is the nearest of what generation placed: the plan's own (the
// first area's and the key places) and those of the plots within FindsPlotsWithin plots of the player's, which are
// planned if they are not yet (at most 121 plots, a few milliseconds, once). Nearer by the rule everything that
// looks for the nearest keeps (Engine's Nearest): ties to the lower row, then the column further west. What generation placed is a list; what is there now is read from the tiles: where all of a
// structure's chunks are in the world, the tiles that are not as it laid them are counted.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Commands
{
    /// <summary>How many plots each way from the player's /go and /find look for a structure in: the whole ring from the centre.</summary>
    public const int FindsPlotsWithin = 5;

    /// <summary>The structures of a plan's tables, as /go and /find know them: by their place in the table, name and title.</summary>
    static (ushort Id, string Name, string Title)[] StructureNames(Plan plan) =>
        [.. plan.Structures.All.Select((r, i) => ((ushort)i, r.Kind.Name, r.Kind.Title))];

    /// <summary>The nearest structure of a kind to a tile that generation placed, by where it stands the player; or none within reach: and then the nearest to the nearest tile of a land it stands in, for a far land's are not to be found from home.</summary>
    public static Laid? NearestStructure(Plan plan, int kind, int px, int py)
    {
        if (NearestPlaced(plan, kind, px, py) is { } near) return near;
        foreach ((int biome, _, _) in plan.Structures.All[kind].Sites)
            if (plan.Rules.Biomes[biome] is { OfPlaces: false } && plan.Rules.Biomes[biome].Zone > 0)
                foreach ((int x, int y) in plan.Map.MiddlesOf(biome).OrderBy(m => Nearest.Far(m.X, m.Y, px, py)))
                    if (NearestPlaced(plan, kind, x, y) is { } far) return far;
        return null;
    }

    static Laid? NearestPlaced(Plan plan, int kind, int px, int py)
    {
        int reach = FindsPlotsWithin * Plots.Size;
        int x0 = (Plots.Of(px) - FindsPlotsWithin) * Plots.Size, y0 = (Plots.Of(py) - FindsPlotsWithin) * Plots.Size;
        // The plan's own and those there are a set number of in the world, wherever they are, and the plots' near: each once (PlacedIn lists those it covers too).
        IEnumerable<Laid> placed = plan.Placed.Union(plan.Landmarks.Everywhere()).Union(plan.Structures.All[kind].OnIsle.Length > 0 ? plan.IsleMarks.Everywhere() : []).Union(plan.PlacedIn(x0, y0, x0 + 2 * reach + Plots.Size - 1, y0 + 2 * reach + Plots.Size - 1));
        (Laid Laid, long Far)? best = null;
        foreach (Laid laid in placed)
        {
            if (laid.Kind != kind) continue;
            long far = Nearest.Far(laid.Go.X, laid.Go.Y, px, py);
            if (best is not { } b || Nearest.Before(far, laid.Go.X, laid.Go.Y, b.Far, b.Laid.Go.X, b.Laid.Go.Y)) best = (laid, far);
        }
        // A hollow in the rock is placed with its mass (decision 0181), and only the one that is asked for is laid out.
        return best?.Laid ?? plan.Masses?.Nearest(kind, px, py, reach)?.Laid(plan);
    }

    /// <summary>How many of a structure's tiles are not as it laid them, read from the world; none if not all its chunks are in it.</summary>
    int? Changed(Laid laid)
    {
        int changed = 0;
        for (int y = laid.Y; y < laid.Y + laid.Height; y++)
            for (int x = laid.X; x < laid.X + laid.Width; x++)
            {
                if (laid.At(x, y) is not { } written) continue;
                if (s.World.ChunkAt(x, y) == null) return null;
                if (written != (s.World.GetTile(TileLayer.Ground, x, y), s.World.GetTile(TileLayer.Wall, x, y), s.World.GetTile(TileLayer.Object, x, y))) changed++;
            }
        return changed;
    }
}
