// The cards that say what somebody was just given and what it is good for (decision 0138): one at a time, each a moment after the thing itself has come to their hands; and after the last piece of a set, one for the set. GiftCardView.cs draws them. They are the interface's alone, and count its real seconds.

using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed class GiftCards
{
    /// <summary>How long after the thing its card comes, how long it is there, and how long it takes to come and to go, in seconds.</summary>
    public const double Waits = 0.55, Shows = 4.6, Slides = 0.28;

    readonly Queue<GiftCard> waiting = [];
    double since;

    /// <summary>The card that is there, or is about to be; none if its item is Items.None.</summary>
    public GiftCard Now { get; private set; }

    /// <summary>How much of it has come, from 0 to 1 and back to 0 as it goes.</summary>
    public double Shown => Now.Item == Items.None ? 0 : Ease(Math.Clamp(Math.Min((since - Waits) / Slides, (Waits + Shows - since) / Slides), 0, 1));

    static double Ease(double t) => t * t * (3 - 2 * t);

    /// <summary>Something is being given: its card, if there is something to say of it.</summary>
    public void Given(ushort item)
    {
        ItemKind kind = Items.Of(item);
        // (A fish has said so itself, as it was landed.)
        if (kind.Says.Length > 0 && Fishes.Named(kind.Name) == null) Add(new GiftCard(item, kind.Title, kind.Says));
    }

    /// <summary>A fish is out of the water, so many centimetres long: a card for the first of a kind, and for one that is very rare whenever there is one.</summary>
    public void Landed(FishKind fish, int cm, bool first, bool best)
    {
        if (!first && fish.Grade < FishGrade.VeryRare || Items.Named(fish.Name) is not { } item) return;
        string which = first ? "the first" : best ? "the longest yet" : "another";
        Add(new GiftCard(item.Id, fish.Title, fish.Says) { Grade = fish.Grade, Told = $"{GradeInks.Word(fish.Grade)}, {cm} cm, {which}" });
    }

    /// <summary>Something has been taken; if it made a set whole, the set's card follows its own.</summary>
    public void Taken(ushort item, WornSet? whole)
    {
        if (whole != null) Add(new GiftCard(item, whole.Title, whole.Says));
    }

    void Add(GiftCard card)
    {
        if (Now.Item != Items.None)
        {
            waiting.Enqueue(card);
            return;
        }
        (Now, since) = (card, 0);
    }

    public void Frame(double seconds)
    {
        if (Now.Item == Items.None) return;
        since += seconds;
        // With another waiting, one is there only as long as it takes to read.
        if (since < Waits + (waiting.Count > 0 ? Shows * 0.6 : Shows)) return;
        (Now, since) = waiting.Count > 0 ? (waiting.Dequeue(), Waits * 0.5) : (default, 0);
    }

    /// <summary>Forgets all of them, for a session attached afresh.</summary>
    public void Reset()
    {
        waiting.Clear();
        (Now, since) = (default, 0);
    }
}
