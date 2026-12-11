// Sentences for the player, each shown for a while at the top of the window (NoticeView.cs draws them): that a
// save could not be read and the copy before it was opened, that the world could not be saved. The interface
// runs on real time, so a notice fades by the frame's seconds, paused or not (engine guide §7). The newest is
// shown first, and a few at most at once; one said again while it shows is not shown twice.

namespace Game.Ui;

public sealed class Notices
{
    /// <summary>Seconds a notice is shown for, how many show at once, and how many past ones are kept.</summary>
    public const double Shown = 10;
    public const int AtOnce = 3, Kept = 100;

    readonly List<(string Text, double Left)> showing = [];

    /// <summary>The notices given, in order, the last Kept of them: for tests, and for the console.</summary>
    public List<string> All { get; } = [];

    /// <summary>The notices showing now, the newest first.</summary>
    public IEnumerable<string> Showing => showing.Select(n => n.Text);

    /// <summary>The notice showing at a place, the newest at 0: for drawing, which goes through them every frame.</summary>
    public string TextOf(int index) => showing[index].Text;

    /// <summary>How much of a notice is still shown, from 1 down to 0, for it to fade in its last second.</summary>
    public double Fade(int index) => Math.Clamp(showing[index].Left, 0, 1);

    public int Count => showing.Count;

    public void Add(string text)
    {
        All.Add(text);
        if (All.Count > Kept) All.RemoveRange(0, All.Count - Kept);
        showing.RemoveAll(n => n.Text == text);
        showing.Insert(0, (text, Shown));
        if (showing.Count > AtOnce) showing.RemoveRange(AtOnce, showing.Count - AtOnce);
    }

    /// <summary>A frame's real seconds go by.</summary>
    public void Tick(double seconds)
    {
        for (int i = showing.Count - 1; i >= 0; i--)
        {
            double left = showing[i].Left - seconds;
            if (left <= 0) showing.RemoveAt(i);
            else showing[i] = (showing[i].Text, left);
        }
    }
}
