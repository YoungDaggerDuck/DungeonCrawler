// What the player has said they will do, gathered once a frame for the corner of the screen and the map (Interface.cs is the hub; decisions 0147 and 0156): what people have asked for face to face first, then the notes they have taken off the tavern's board. An errand they have put out of sight, in their book, is on
// the map all the same.

using Game.Sim;

namespace Game.Ui;

public sealed partial class Interface
{
    readonly Pledge[] pledges = new Pledge[16];
    int pledged;

    /// <summary>All of it, what is shown at the corner first.</summary>
    public ReadOnlySpan<Pledge> Pledges => pledges.AsSpan(0, pledged);

    // Gathers them; it gives back how many are shown at the corner.
    int GatherPledges()
    {
        pledged = 0;
        if (session == null) return 0;
        IReadOnlyList<ErrandState> lines = session.Errands.Lines;
        IReadOnlyList<TavernNote> notes = session.Tavern.Notes;
        for (int k = 0; k < lines.Count; k++)
            if (lines[k] is { Taken: true, Over: false, Shown: true }) Add(session.Errands.PledgeOf(lines[k]));
        for (int k = 0; k < notes.Count; k++)
            if (notes[k].Taken) Add(session.Tavern.PledgeOf(notes[k]) with { Title = BoardView.TitleOf(notes[k]) });
        int shown = Math.Min(pledged, Layout.PromisesMost);
        for (int k = 0; k < lines.Count; k++)
            if (lines[k] is { Taken: true, Over: false, Shown: false }) Add(session.Errands.PledgeOf(lines[k]));
        return shown;

        void Add(in Pledge pledge)
        {
            if (pledged < pledges.Length) pledges[pledged++] = pledge;
        }
    }
}
