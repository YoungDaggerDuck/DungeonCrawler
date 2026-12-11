// What is under a point of the window, and what the gamepad's focus moves between (Layout.cs is the hub). Both
// depend on what is open: the pause menu covers everything; the chat takes the pointer whole; the bag's panel
// and its slots; with nothing open, only the hotbar. Drawing reads the same rectangles, so a click lands on
// what is drawn there (LayoutTests).

using Engine;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The thing of the interface under a point of the window, with these open; Spot.World if none.</summary>
    public Spot At(double x, double y, Open open)
    {
        if (open.HasFlag(Open.Paused))
        {
            for (int i = 0; i < PauseButtons.Length; i++)
                if (PauseButtons[i].Contains(x, y)) return Spot.PauseButton(i);
            // The veil covers the whole window: nothing under it can be reached.
            return new Spot(SpotKind.Panel);
        }
        if (open.HasFlag(Open.Chat) && ChatField.Contains(x, y)) return new Spot(SpotKind.ChatField);
        int slots = open.HasFlag(Open.Bag) ? Bag.Slots : Bag.Hotbar;
        for (int i = 0; i < slots; i++)
            if (Slots[i].Contains(x, y)) return Spot.Slot(i);
        if (open.HasFlag(Open.Bag) ? BagPanel.Contains(x, y) : Hotbar.Contains(x, y)) return new Spot(SpotKind.Panel);
        return Spot.World;
    }

    /// <summary>What the gamepad's focus can be on with these open, in the order of the layout.</summary>
    public IReadOnlyList<Spot> Focusable(Open open)
    {
        if (open.HasFlag(Open.Paused)) return [.. Enumerable.Range(0, PauseButtons.Length).Select(Spot.PauseButton)];
        if (open.HasFlag(Open.Bag)) return [.. Enumerable.Range(0, Bag.Slots).Select(Spot.Slot)];
        return [];
    }

    /// <summary>Where a thing of the interface is; an empty rectangle for the world.</summary>
    public Rect RectOf(Spot spot) => spot.Kind switch
    {
        SpotKind.Slot => Slots[spot.Index],
        SpotKind.PauseButton => PauseButtons[spot.Index],
        SpotKind.ChatField => ChatField,
        _ => default,
    };

    /// <summary>
    /// Every part shown with these open, by name, with the part it lies inside if it is meant to: what the
    /// layout's tests check is inside the window and overlaps nothing it should not.
    /// </summary>
    public IEnumerable<(string Name, Rect Rect, string? Inside)> Parts(Open open)
    {
        if (open.HasFlag(Open.Paused))
        {
            yield return ("pause panel", PausePanel, null);
            yield return ("pause title", PauseTitle, "pause panel");
            for (int i = 0; i < PauseButtons.Length; i++) yield return ($"pause button {i}", PauseButtons[i], "pause panel");
            yield break;
        }
        yield return ("health", Health, null);
        yield return ("notes", Notes, null);
        if (open.HasFlag(Open.Bag))
        {
            yield return ("bag panel", BagPanel, null);
            yield return ("bag title", BagTitle, "bag panel");
            for (int i = 0; i < Bag.Slots; i++) yield return ($"slot {i}", Slots[i], "bag panel");
        }
        else
        {
            yield return ("held line", HeldLine, null);
            for (int i = 0; i < Bag.Hotbar; i++) yield return ($"slot {i}", Slots[i], null);
        }
        if (open.HasFlag(Open.Chat))
        {
            yield return ("chat log", ChatLog, null);
            yield return ("chat field", ChatField, null);
        }
    }
}
