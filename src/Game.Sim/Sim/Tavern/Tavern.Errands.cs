// What somebody asks for face to face (Tavern.cs is the hub; decision 0156; the owner, 25 December 2026: "you do one thing, then they ask for next, then next"): how it is told, a leaf at a time, and said yes to, and how it is handed over and thanked for. Whatever there is to ask comes before anything else
// there is to say to them. What is under way is Sim/Errands; what is said is ErrandLines.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    // What somebody says first who has something to ask, or has been waiting for something; nothing if they have neither.
    string? Hails(Folk who)
    {
        if (s.Errands.TakenBy(who) != null) return null;
        return s.Errands.AskedBy(who) is { Now: { Hail.Length: > 0 } now } ? now.Hail : null;
    }

    // What can be said of errands to somebody: that one is done, or to be told what they want, or what it was again.
    void AddErrands(Folk who)
    {
        if (s.Errands.TakenBy(who) is { Now: { } done } takes) choices.Add(new(TavernAnswer.Hand, done.Hands, Index: Errands.IndexOf(takes.Line.Name)));
        else if (s.Errands.AskedBy(who) is { Now: { } asked } asks) choices.Add(new(TavernAnswer.Errand, asked.Opens, Index: Errands.IndexOf(asks.Line.Name)));
        else if (s.Errands.UnderWay(who) is { Now: { } now } under) choices.Add(new(TavernAnswer.About, now.Asks, Index: Errands.IndexOf(under.Line.Name)));
    }

    // While they tell it: on, and at the last leaf yes or not now.
    void ForErrand(TavernVisit you)
    {
        if (s.Errands.Lines[you.Line].Now is not { } now) return;
        if (you.Leaf < now.Tells.Length - 1)
        {
            choices.Add(new(TavernAnswer.On, "Go on"));
            return;
        }
        choices.Add(new(TavernAnswer.Yes, "I will do it"));
        choices.Add(new(TavernAnswer.Later, "Not now"));
    }

    /// <summary>What is given for the errand that is being told, while its last leaf is open: what the window shows under the words.</summary>
    public Errand? Offered => State is { You: { Page: TavernPage.Errand } you } && s.Errands.Lines[you.Line].Now is { } now && you.Leaf == now.Tells.Length - 1 ? now : null;

    void SayOfErrand(TavernState st, in TavernChoice said)
    {
        TavernVisit you = st.You;
        if (said.Answer is TavernAnswer.Errand or TavernAnswer.About or TavernAnswer.Hand) you.Line = said.Index;
        ErrandState line = s.Errands.Lines[you.Line];
        switch (said.Answer)
        {
            case TavernAnswer.Errand when line.Now is { } now:
                (you.Page, you.Leaf, you.Says) = (TavernPage.Errand, 0, now.Tells[0]);
                break;
            case TavernAnswer.On when you.Page == TavernPage.Errand && line.Now is { } now && you.Leaf < now.Tells.Length - 1:
                you.Says = now.Tells[++you.Leaf];
                break;
            case TavernAnswer.On when you.Page == TavernPage.Thanks:
                Thanks(line.Line.Errands[line.Step - 1], you.Leaf + 1);
                break;
            case TavernAnswer.Yes when line.Now is { } now && s.Errands.Take(line):
                (you.Page, you.Says) = (TavernPage.Talk, now.Agreed);
                Gives(now.Lends);
                s.Sounds.At(Cues.NoteTaken, s.Player.Body.X, s.Player.Body.Y);
                break;
            case TavernAnswer.Later:
                (you.Page, you.Says) = (TavernPage.Talk, One(st, NotNow));
                break;
            case TavernAnswer.About when line.Now is { } now:
                you.Says = now.Reminds;
                // What was only lent, and has been lost, is lent once more.
                if (now.TakesBack)
                    foreach ((string item, int count) in now.Lends)
                        if (!s.Errands.Anywhere(Items.Named(item)!.Id)) you.Gives.Add((Items.Named(item)!.Id, count));
                break;
            case TavernAnswer.Hand when s.Errands.HandOver(line) is { } done:
                Gives(done.Gives);
                if (done.Coins > 0)
                {
                    int over = s.Player.Bag.Add(Items.Coin, done.Coins);
                    if (over > 0) s.Drops.Burst(Items.Coin, over, s.Player.Body.X, s.Player.Body.Y);
                    s.Sounds.At(Cues.CoinsPaid, s.Player.Body.X, s.Player.Body.Y);
                    Tell(TavernMoment.Paid, s.Player.Body.X, s.Player.Body.Y, Math.Min(9, done.Coins));
                }
                TavernTie tie = st.TieOf(line.Line.Who);
                (tie.Helped, tie.HelpedOn) = (tie.Helped + 1, DayNo);
                Thanks(done, 0);
                break;
        }

        // A leaf of their thanks: with the last of them there is everything to say again, and the next they ask for.
        void Thanks(Errand done, int leaf) => (you.Leaf, you.Says, you.Page) = (leaf, done.Thanks[leaf], leaf < done.Thanks.Length - 1 ? TavernPage.Thanks : TavernPage.Talk);

        void Gives((string Item, int Count)[] what)
        {
            foreach ((string item, int count) in what) you.Gives.Add((Items.Named(item)!.Id, count));
        }
    }

    static readonly string[] NotNow = ["It has waited this long.", "Another time, then.", "You know where I sit."];
}
