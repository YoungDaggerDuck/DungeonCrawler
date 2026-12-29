// Generation's fifth pass (ChunkGen.cs, decisions 0045 and 0052): what is laid as it is planned or written, over the
// cave. A planned torch stands on a tile that is open once the ways are done, on that tile's floor, so a torch beats
// a pit. Then the structures the plan placed, and those of the tile's plot (Laid.cs, Plot.cs), lay their letters as
// they were resolved, each tile but their
// '?' letters, where the cave stays and what lies loose may lie; nothing else lies loose inside them. Last of all,
// the start room (StartRoom.cs) overrules everything in its rectangle but its '?' letters, and nothing lies loose
// anywhere in that rectangle, '?' included.

using Game.Content;

namespace Game.Gen;

public static class Lay
{
    /// <summary>Lays the plan's torch, its structures and the start room at a tile.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Open && plan.Torches.Contains((x, y)))
        {
            cell.Ground = cell.Floor;
            cell.Object = Tiles.Torch;
        }
        LayFrom(plan, plan.Placed, x, y, ref cell);
        // A plot's structures lie inside it by Plots.Reach, so only the tile's own plot can hold one over it; and no
        // tile of a band is asked, a structure standing with its whole edge in ground that opens.
        if (cell.Biome.Zone != 0 && plan.Rules.Biomes[cell.Biome.Biome].Open != null)
            LayFrom(plan, plan.Plots.At(Plots.Of(x), Plots.Of(y)).Placed, x, y, ref cell);
        if (!StartRoom.Covers(x, y)) return;
        cell.Laid = true;
        if (StartRoom.At(x, y) is { } written) (cell.Ground, cell.Wall, cell.Object) = written;
    }

    // Lays what any of a list of structures writes at a tile.
    static void LayFrom(Plan plan, IReadOnlyList<Laid> placed, int x, int y, ref Cell cell)
    {
        for (int i = 0; i < placed.Count; i++)
        {
            if (placed[i].At(x, y) is not { } letter) continue;
            (cell.Ground, cell.Wall, cell.Object) = letter;
            (cell.Over, cell.GroundState, cell.ObjectState, cell.OverState) = placed[i].DetailAt(x, y);
            cell.WallState = placed[i].WallStateAt(x, y);
            // A geode is of one colour, which is its middle's (decision 0213).
            if (placed[i].Crystal) (cell.Wall, cell.Object) = (Masses.InColour(cell.Wall, placed[i].HueOf(plan)), Masses.InColour(cell.Object, placed[i].HueOf(plan)));
            cell.Laid = true;
        }
    }
}
