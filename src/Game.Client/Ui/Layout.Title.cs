// The title menu (Layout.cs is the hub; TitleMenu.cs, decision 0038): the game's name large, a third of the way
// down the window, and under it its three buttons one over another. On the new-world page, a panel in the
// middle instead: its title, the world's name and its seed each with a line to type into, a line for what is
// wrong with them, and two buttons side by side, Begin and Back. Notices go in a band above the name.
using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The name's letters are this many times the interface's text; the title's buttons' width; the new-world panel's width; a label's width, in art pixels.</summary>
    public const int NameLarge = 3, TitleButtonWide = 96, NewWorldWide = 168, LabelWide = 30;

    /// <summary>The height of the new-world page's heading line, in art pixels.</summary>
    public const int PageTitleHigh = 10;

    /// <summary>Where the game's name is written.</summary>
    public Rect TitleName { get; private set; }

    /// <summary>The band above the name where notices are: that a world could not be read, say.</summary>
    public Rect TitleNotices { get; private set; }

    /// <summary>The title's buttons, in the order of TitleMenu.MainButtons.</summary>
    public Rect[] TitleButtons { get; } = new Rect[TitleMenu.MainButtons.Length];

    public Rect NewWorldPanel { get; private set; }

    public Rect NewWorldTitle { get; private set; }

    /// <summary>The lines typed into: 0 the world's name, 1 its seed; and the labels before them.</summary>
    public Rect[] TitleFields { get; } = new Rect[2];

    public Rect[] TitleLabels { get; } = new Rect[2];

    /// <summary>Where what is wrong with the name or the seed is said.</summary>
    public Rect TitleProblem { get; private set; }

    /// <summary>The new-world page's buttons: 0 Begin, 1 Back.</summary>
    public Rect[] NewWorldButtons { get; } = new Rect[2];

    void PlaceTitle()
    {
        int nameHigh = TextSize * NameLarge + 4, top = Math.Max(Edge, gridH / 3 - nameHigh);
        TitleName = At(Edge, top, gridW - 2 * Edge, nameHigh);
        TitleNotices = At(Edge, Edge, gridW - 2 * Edge, Math.Max(Line, top - Edge - 2));
        int left = (gridW - TitleButtonWide) / 2, y = top + nameHigh + 8;
        for (int i = 0; i < TitleButtons.Length; i++) TitleButtons[i] = At(left, y + i * (ButtonHigh + 4), TitleButtonWide, ButtonHigh);

        int high = Pad + PageTitleHigh + 2 * (FieldHigh + 4) + Line + 2 + ButtonHigh + Pad;
        int panelLeft = (gridW - NewWorldWide) / 2, panelTop = (gridH - high) / 2;
        NewWorldPanel = At(panelLeft, panelTop, NewWorldWide, high);
        int inner = NewWorldWide - 2 * Pad, x = panelLeft + Pad;
        y = panelTop + Pad;
        NewWorldTitle = At(x, y, inner, PageTitleHigh);
        y += PageTitleHigh;
        for (int i = 0; i < 2; i++)
        {
            TitleLabels[i] = At(x, y + i * (FieldHigh + 4), LabelWide, FieldHigh);
            TitleFields[i] = At(x + LabelWide, y + i * (FieldHigh + 4), inner - LabelWide, FieldHigh);
        }
        y += 2 * (FieldHigh + 4);
        TitleProblem = At(x, y, inner, Line);
        y += Line + 2;
        int half = (inner - Gap) / 2;
        NewWorldButtons[0] = At(x, y, half, ButtonHigh);
        NewWorldButtons[1] = At(x + inner - half, y, half, ButtonHigh);
    }

    /// <summary>What of the title is under a point of the window, on a page of it.</summary>
    public Spot TitleAt(double x, double y, bool newWorld)
    {
        if (newWorld)
        {
            for (int i = 0; i < TitleFields.Length; i++)
                if (TitleFields[i].Contains(x, y)) return Spot.TitleField(i);
            for (int i = 0; i < NewWorldButtons.Length; i++)
                if (NewWorldButtons[i].Contains(x, y)) return Spot.NewWorldButton(i);
            return NewWorldPanel.Contains(x, y) ? new Spot(SpotKind.Panel) : Spot.World;
        }
        for (int i = 0; i < TitleButtons.Length; i++)
            if (TitleButtons[i].Contains(x, y)) return Spot.TitleButton(i);
        return Spot.World;
    }

    /// <summary>What the focus moves between on a page of the title, in the order of the layout.</summary>
    public IReadOnlyList<Spot> TitleFocusable(bool newWorld) => newWorld
        ? newWorldFocus ??= [Spot.TitleField(0), Spot.TitleField(1), Spot.NewWorldButton(0), Spot.NewWorldButton(1)]
        : titleFocus ??= [.. Enumerable.Range(0, TitleButtons.Length).Select(Spot.TitleButton)];

    // What the focus can be on, made once for the layout: it is asked for every frame.
    Spot[]? titleFocus, newWorldFocus;

    /// <summary>Where a thing of the title is.</summary>
    public Rect TitleRectOf(Spot spot) => spot.Kind switch
    {
        SpotKind.TitleButton => TitleButtons[spot.Index],
        SpotKind.TitleField => TitleFields[spot.Index],
        SpotKind.NewWorldButton => NewWorldButtons[spot.Index],
        _ => default,
    };

    /// <summary>Every part of a page of the title, by name, with the part it lies inside: what the title's tests check.</summary>
    public IEnumerable<(string Name, Rect Rect, string? Inside)> TitleParts(bool newWorld)
    {
        yield return ("notices", TitleNotices, null);
        if (!newWorld)
        {
            yield return ("name", TitleName, null);
            for (int i = 0; i < TitleButtons.Length; i++) yield return ($"button {i}", TitleButtons[i], null);
            yield break;
        }
        yield return ("panel", NewWorldPanel, null);
        yield return ("panel title", NewWorldTitle, "panel");
        for (int i = 0; i < 2; i++)
        {
            yield return ($"label {i}", TitleLabels[i], "panel");
            yield return ($"field {i}", TitleFields[i], "panel");
        }
        yield return ("problem", TitleProblem, "panel");
        for (int i = 0; i < NewWorldButtons.Length; i++) yield return ($"new-world button {i}", NewWorldButtons[i], "panel");
    }
}
