// Generation's fifth pass (ChunkGen.cs, decisions 0045 and 0052): what is laid as it is planned or written, over the
// cave. A planned torch stands on a tile that is open once the ways are done, on that tile's floor, so a torch beats
// a pit. Then the structures the plan placed (Laid.cs) lay their letters as they were resolved, each tile but their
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
        IReadOnlyList<Laid> placed = plan.Placed;
        for (int i = 0; i < placed.Count; i++)
        {
            if (placed[i].At(x, y) is not { } letter) continue;
            (cell.Ground, cell.Wall, cell.Object) = letter;
            cell.Laid = true;
        }
        if (!StartRoom.Covers(x, y)) return;
        cell.Laid = true;
        if (StartRoom.At(x, y) is { } written) (cell.Ground, cell.Wall, cell.Object) = written;
    }
}
