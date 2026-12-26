// The lines of errands there are (ErrandLine.cs; decision 0156), each in a file of its own, ErrandLines.Who.cs, with everything that is said in it:
//
//   ErrandLines.Birger.cs    fishing
//   ErrandLines.Agnete.cs    the green book: eight rare flowers, and what a book like that takes
//
// Each asks for things of its own, near and far, quiet and loud, turn by turn, and gives what is of use.

namespace Game.Content;

public static partial class ErrandLines
{
    static readonly ErrandLine[] all = Checked(Birger(), Agnete());

    public static ReadOnlySpan<ErrandLine> All => all;

    /// <summary>A line by its name; nothing if there is none of it.</summary>
    public static ErrandLine? Named(string name) => Array.Find(all, line => line.Name == name);

    // Two of a name in one line, or something given that is no item, would only be found out by whoever comes so far.
    static ErrandLine[] Checked(params ErrandLine[] lines)
    {
        foreach (ErrandLine line in lines)
        {
            if (line.Errands.Length == 0 || line.Errands.DistinctBy(static e => e.Name).Count() != line.Errands.Length) throw new InvalidOperationException($"The errands of '{line.Name}' need a name each.");
            foreach (Errand e in line.Errands)
            {
                if (e.Kind == ErrandKind.Bring && Items.Named(e.What) == null) throw new InvalidOperationException($"'{line.Name}/{e.Name}' asks for '{e.What}', which is no item.");
                foreach (Lead lead in e.Leads)
                {
                    if (lead.Where != Lead.Rock && Structures.Named(lead.Where) == null) throw new InvalidOperationException($"'{line.Name}/{e.Name}' leads to '{lead.Where}', which is no kind of place.");
                    if (lead.With.Length > 0 && Tiles.Named(lead.With) == null) throw new InvalidOperationException($"'{line.Name}/{e.Name}' leads to a place with '{lead.With}', which is no tile.");
                    if (lead.Thing.Length > 0 && Items.Named(lead.Thing) == null) throw new InvalidOperationException($"'{line.Name}/{e.Name}' has '{lead.Thing}' lie somewhere, which is no item.");
                }
                foreach ((string item, _) in (ReadOnlySpan<(string, int)>)[.. e.Lends, .. e.Gives])
                    if (Items.Named(item) == null) throw new InvalidOperationException($"'{line.Name}/{e.Name}' gives '{item}', which is no item.");
            }
        }
        return lines;
    }
}
