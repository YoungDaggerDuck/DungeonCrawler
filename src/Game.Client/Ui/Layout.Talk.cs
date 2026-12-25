// The window for talking with somebody of the tavern (Layout.cs is the hub; decision 0145), as it was shown to the owner on 24 December 2026: along the foot of the window where the hotbar is else, their portrait on the left, leaning out over its top, who they are and what they say in the
// middle, and on the right up to five things to answer, one under the other.

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In art pixels: how broad the window is where there is room, how high, how broad the portrait's frame, how broad and high an answer, how many there may be, and how far a portrait may lean out over the window.</summary>
    public const int TalkWide = 340, TalkHigh = 68, TalkFaceWide = 74, TalkChoiceWide = 122, TalkChoiceHigh = 11, TalkChoicesMost = 5, TalkLean = 42;

    const int TalkPad = 4;

    /// <summary>The window; the frame of the portrait in it; the line that says who it is, and under it what they say.</summary>
    public Rect TalkPanel { get; private set; }
    public Rect TalkFace { get; private set; }
    public Rect TalkName { get; private set; }
    public Rect TalkWords { get; private set; }

    /// <summary>What of the world the portrait covers over the window's top.</summary>
    public Rect TalkLeans { get; private set; }

    /// <summary>The answers, from the top.</summary>
    public Rect[] TalkChoices { get; private set; } = [];

    /// <summary>The box for dice, over the answers (decision 0150); and whether it is there now, which the interface says each frame.</summary>
    public Rect DiceBox { get; private set; }
    public bool DiceShown { get; set; }

    void PlaceTalk()
    {
        int wide = Math.Min(TalkWide, gridW - 2 * Edge), x = (gridW - wide) / 2, y = gridH - Foot - TalkHigh, choices = Math.Min(TalkChoiceWide, (wide - TalkFaceWide) * 2 / 5);
        TalkPanel = At(x, y, wide, TalkHigh);
        TalkFace = At(x + TalkPad, y + TalkPad, TalkFaceWide, TalkHigh - 2 * TalkPad);
        TalkLeans = At(x + TalkPad, y - TalkLean, TalkFaceWide, TalkLean);
        int left = x + TalkPad + TalkFaceWide + 7, right = x + wide - TalkPad - choices;
        TalkName = At(left, y + TalkPad, right - left - 5, Line);
        TalkWords = At(left, y + TalkPad + Line + 1, right - left - 5, 4 * Line + 8);
        TalkChoices = new Rect[TalkChoicesMost];
        for (int i = 0; i < TalkChoicesMost; i++) TalkChoices[i] = At(right, y + TalkPad + i * (TalkChoiceHigh + 1), choices, TalkChoiceHigh);
        DiceBox = At(x + wide - Art.GamePictures.Wide, y - 2 - Art.GamePictures.High, Art.GamePictures.Wide, Art.GamePictures.High);
    }
}
