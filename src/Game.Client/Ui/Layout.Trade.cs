// The window for trading with somebody of the tavern (Layout.cs is the hub; decision 0146), as it was shown to the owner on 24 December 2026: over the bag, which is where it always is, whoever sells, with what they have in two rows of wells and its price under each; and beside both a card with the
// thing that is looked at, what it is good for, and what it costs or fetches. The world is seen on the left, with the player in it.

using Engine;
using Game.Content;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In art pixels: how high the seller's window is, how broad their portrait's frame, how broad and high the card; and the room all of it needs, with a strip of the world beside it.</summary>
    public const int ShelfHigh = 104, ShelfFaceWide = 74, CardWide = 92, CardStageHigh = 58, TradeNeedWide = 396, TradeNeedHigh = 232;

    /// <summary>Wares to a row, how far one well is from the next, and how far one row is from the other.</summary>
    public const int WaresAcross = 6, WareStep = 23, WareRow = 32;

    /// <summary>The largest scale at which the window for trading fits a window.</summary>
    public static int FitsTrade(int width, int height) => Math.Max(1, Math.Min(width / TradeNeedWide, height / TradeNeedHigh));

    /// <summary>The seller's window; the frame of their portrait; who they are; what they say; and a well for each thing they may have.</summary>
    public Rect ShelfPanel { get; private set; }
    public Rect ShelfFace { get; private set; }
    public Rect ShelfName { get; private set; }
    public Rect ShelfWords { get; private set; }
    public Rect[] WareWells { get; } = new Rect[TavernWares.Most];

    /// <summary>The card; the stage the thing is shown on; its name; what is told of it; its two buttons; what the seller is after; and the button that ends it.</summary>
    public Rect CardPanel { get; private set; }
    public Rect CardStage { get; private set; }
    public Rect CardName { get; private set; }
    public Rect CardWords { get; private set; }
    public Rect[] TradeButtons { get; } = new Rect[3];
    public Rect CardWants { get; private set; }

    /// <summary>The last of the card's buttons: enough of it.</summary>
    public const int EnoughButton = 2;

    void PlaceTrade()
    {
        int left = (int)(BagPanel.X / Scale), wide = (int)(BagPanel.W / Scale), bagTop = (int)(BagPanel.Y / Scale), top = bagTop - Gap - ShelfHigh;
        ShelfPanel = At(left, top, wide, ShelfHigh);
        ShelfFace = At(left + Pad, top + Pad, ShelfFaceWide, ShelfHigh - 2 * Pad);
        int x = left + Pad + ShelfFaceWide + 6;
        ShelfName = At(x, top + Pad, left + wide - Pad - x, Line);
        ShelfWords = At(x, top + Pad + Line + 1, left + wide - Pad - x, 2 * Line);
        for (int i = 0; i < WareWells.Length; i++) WareWells[i] = At(x + i % WaresAcross * WareStep, top + 40 + i / WaresAcross * WareRow, SlotSize, SlotSize);

        int cardLeft = left + wide + Gap, card = Math.Clamp(gridW - Edge - cardLeft, 60, CardWide), bottom = (int)(BagPanel.Bottom / Scale), high = bottom - top;
        CardPanel = At(cardLeft, top, card, high);
        CardStage = At(cardLeft + Pad, top + Pad, card - 2 * Pad, CardStageHigh);
        CardName = At(cardLeft + Pad + 1, top + Pad + CardStageHigh + 3, card - 2 * Pad - 2, Line);
        CardWords = At(cardLeft + Pad + 1, top + Pad + CardStageHigh + 3 + Line, card - 2 * Pad - 2, 4 * Line);
        for (int i = 0; i < 2; i++) TradeButtons[i] = At(cardLeft + Pad, top + 118 + i * 15, card - 2 * Pad, 13);
        CardWants = At(cardLeft + Pad + 1, top + 152, card - 2 * Pad - 2, Line + SlotSize);
        TradeButtons[EnoughButton] = At(cardLeft + Pad, top + high - Pad - 13, card - 2 * Pad, 13);
    }
}
