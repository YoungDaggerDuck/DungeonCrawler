// One card that says what somebody was just given (GiftCards.cs; decision 0138): the thing, its name and what it is good for; and for a fish, how rare it is and how long this one was (decision 0159).

using Game.Content;

namespace Game.Ui;

public readonly record struct GiftCard(ushort Item, string Title, string Says)
{
    /// <summary>For a fish: how rare it is, which its name is written in the colour of, and a line of its own under that.</summary>
    public FishGrade? Grade { get; init; }
    public string Told { get; init; } = "";
}
