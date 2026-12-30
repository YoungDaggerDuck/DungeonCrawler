// The table of what the swords do that there is only one of (decision 0238; the owner, 30 December 2026: "Think terraria! And more more cool effects!"). One line for each word of Feat.cs. The same day he saw them, and said how much is enough: "really evaluate those in eg terraria! ... Think this is the right level of detail, particles, action vs doing too much cluttering fight scenes!" So each does one thing, small, and not with every stroke if it is not. The numbers are starting numbers, the owner's to judge.

namespace Game.Content;

public static class FeatKinds
{
    public static readonly FeatKind[] All =
    [
        new() { Feat = Feat.Fangs, Every = 3, Harm = 36, Push = 260, Far = 5.6, Broad = 0.72, Fast = 15 },
        new() { Feat = Feat.Feathers, Every = 1, Shot = "quill", Harm = 13 },
        new() { Feat = Feat.Jelly, Every = 1, Shot = "jelly-blob", Harm = 15 },
        new() { Feat = Feat.Light, Every = 2, Shot = "lamp-arc", Harm = 30, Lights = 5.5 },
        new() { Feat = Feat.Fire, Every = 5, Harm = 62, Push = 240, Far = 6, Broad = 1.35, Fast = 9.5 },
        new() { Feat = Feat.Splinters, Every = 1, Shot = "splinter", Harm = 20 },
        new() { Feat = Feat.Stars, Every = 2, Harm = 42, Push = 180, Far = 9, Broad = 1.25 },
        new() { Feat = Feat.Tide, Every = 3, Shot = "tide", Harm = 26 },
        new() { Feat = Feat.Petals, Every = 3, Harm = 48, Push = 60, Far = 2.9, Broad = 0.8, Fast = 21 },
        new() { Feat = Feat.Sting, Every = 4, Shot = "blade-bee", Harm = 4 },
        new() { Feat = Feat.Cart, Every = 3, Harm = 56, Push = 340, Far = 8, Broad = 0.85, Fast = 12 },
        new() { Feat = Feat.Whale, Every = 4, Harm = 70, Push = 300, Far = 4.6, Broad = 1.6, Fast = 0.8 },
    ];

    static readonly FeatKind?[] byFeat = [.. Enum.GetValues<Feat>().Select(static f => All.FirstOrDefault(k => k.Feat == f))];

    public static FeatKind? Of(Feat feat) => byFeat[(int)feat];

    /// <summary>For how long whom the bees' has stung goes on hurting, in seconds, how much a second for each sting, and how many of them count; and how much harder the watchers' hits in the dark, and the captain's in the sea.</summary>
    public const double StungFor = 4, StungHarm = 4, InTheDark = 1.5, InTheSea = 1.5;
    public const int StungMost = 4;
}
