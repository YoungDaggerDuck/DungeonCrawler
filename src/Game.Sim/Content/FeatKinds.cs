// The table of what the swords do that there is only one of (decision 0238; the owner, 30 December 2026: "Think terraria! And more more cool effects!"). One line for each word of Feat.cs. The same day he saw them, and said how much is enough: "really evaluate those in eg terraria! ... Think this is the right level of detail, particles, action vs doing too much cluttering fight scenes!" So each does one thing, small, and not with every stroke if it is not. The numbers are starting numbers, the owner's to judge.

namespace Game.Content;

public static class FeatKinds
{
    public static readonly FeatKind[] All =
    [
        new() { Feat = Feat.Stones, Harm = 38, Push = 230, Row = [1.55, 2.7, 4.0, 5.4], Each = 5 / 60.0, Strikes = 6 / 60.0, Broad = 0.62, Wider = 0.07, Stays = 0.95 },
        new() { Feat = Feat.Feathers, Many = 3, Shot = "quill" },
        new() { Feat = Feat.Jelly, Many = 2, Shot = "jelly-blob" },
        new() { Feat = Feat.Light, Shot = "lamp-arc", Lights = 5.5 },
        new() { Feat = Feat.Fire, Harm = 44, Push = 200, Row = [2.25, 3.3, 4.2], Each = 4 / 60.0, Strikes = 1 / 60.0, Broad = 1.05, Wider = -0.12, Stays = 0.45 },
        new() { Feat = Feat.Splinters, Shot = "splinter" },
        new() { Feat = Feat.Stars, Harm = 58, Push = 180, Far = 9, Broad = 1.25 },
        new() { Feat = Feat.Tide, Shot = "tide" },
        new() { Feat = Feat.Petals, Harm = 48, Push = 60, Far = 2.9, Broad = 0.8, Fast = 21 },
        new() { Feat = Feat.Sting, Shot = "blade-bee" },
        new() { Feat = Feat.Cart, Harm = 56, Push = 340, Far = 8, Broad = 0.85, Fast = 12 },
        new() { Feat = Feat.Roots, Harm = 26, Push = 190, Row = [1.5, 2.2, 2.9, 3.6, 4.3], Each = 4 / 60.0, Strikes = 5 / 60.0, Broad = 0.5, Stays = 0.75 },
        new() { Feat = Feat.StumpRoots, Harm = 18, Push = 170, Row = [1.1, 1.78, 2.46, 3.14, 3.82], Each = 0.09, Strikes = 9 / 60.0, Broad = 0.4, Stays = 0.75 },
        new() { Feat = Feat.BoneHands, Harm = 16, Push = 90, Row = [1.2, 2.0, 2.8, 3.6, 4.4, 5.2], Each = 0.11, Strikes = 11 / 60.0, Broad = 0.42, Stays = 0.9 },
        new() { Feat = Feat.Rattle, Harm = 13, Push = 60, Broad = 0.95, Strikes = 0.26, Stays = 0.3 },
        new() { Feat = Feat.Lunge, Harm = 44, Push = 90, Far = 2.7, Broad = 0.62, Fast = 22, Stays = 0.22 },
        new() { Feat = Feat.Call, Harm = 40, Push = 430, Far = 3.9, Fast = 0.37 },
    ];

    static readonly FeatKind?[] byFeat = [.. Enum.GetValues<Feat>().Select(static f => All.FirstOrDefault(k => k.Feat == f))];

    public static FeatKind? Of(Feat feat) => byFeat[(int)feat];

    /// <summary>For how long whom the bees' has stung goes on hurting, in seconds, how much a second for each sting, and how many of them count; and how much harder the warden's hits in the dark, and the captain's in the sea.</summary>
    public const double StungFor = 4, StungHarm = 4, InTheDark = 1.5, InTheSea = 1.5;
    public const int StungMost = 4;

    /// <summary>How much a second the poison of a spider's tooth hurts (decision 0284).</summary>
    public const double VenomHarm = 12;
}
