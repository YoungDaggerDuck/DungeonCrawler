// What is under a point of the window, and what the gamepad's focus moves between (Layout.cs is the hub). Both
// depend on what is open: the pause menu covers everything; the chat takes the pointer whole; the bag's panels,
// its slots and the recipes; with nothing open, only the hotbar. Drawing reads the same rectangles, so a click lands on
// what is drawn there (LayoutTests).

using Engine;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The thing of the interface under a point of the window, with these open; Spot.World if none.</summary>
    public Spot At(double x, double y, Open open)
    {
        if ((open & Open.Paused) != 0)
        {
            for (int i = 0; i < PauseButtons.Length; i++)
                if (PauseButtons[i].Contains(x, y)) return Spot.PauseButton(i);
            // The veil covers the whole window: nothing under it can be reached.
            return new Spot(SpotKind.Panel);
        }
        // The map takes the pointer whole (Interface.Map.cs).
        if ((open & Open.Map) != 0) return new Spot(SpotKind.Panel);
        if ((open & Open.Chat) != 0 && ChatField.Contains(x, y)) return new Spot(SpotKind.ChatField);
        if ((open & Open.Board) != 0)
        {
            if (NoteButton.Contains(x, y)) return new Spot(SpotKind.NoteButton);
            for (int i = 0; i < NotePapers.Length; i++)
                if (NotePapers[i].Contains(x, y)) return Spot.Note(i);
            return BoardPanel.Contains(x, y) ? new Spot(SpotKind.Panel) : Spot.World;
        }
        if ((open & Open.Trade) != 0)
        {
            for (int i = 0; i < WareWells.Length; i++)
                if (WareWells[i].Contains(x, y)) return Spot.Ware(i);
            for (int i = 0; i < TradeButtons.Length; i++)
                if (TradeButtons[i].Contains(x, y)) return Spot.TradeButton(i);
            for (int i = 0; i < Bag.Slots; i++)
                if (Slots[i].Contains(x, y)) return Spot.Slot(i);
            return ShelfPanel.Contains(x, y) || BagPanel.Contains(x, y) || CardPanel.Contains(x, y) ? new Spot(SpotKind.Panel) : Spot.World;
        }
        if ((open & Open.Talk) != 0)
        {
            for (int i = 0; i < TalkChoices.Length; i++)
                if (TalkChoices[i].Contains(x, y)) return Spot.TalkChoice(i);
            return TalkPanel.Contains(x, y) ? new Spot(SpotKind.Panel) : Spot.World;
        }
        bool bag = (open & Open.Bag) != 0, chest = (open & Open.Chest) != 0;
        if (!bag)
        {
            for (int i = 0; i < Bag.Hotbar; i++)
                if (Slots[i].Contains(x, y)) return Spot.Slot(i);
            return Hotbar.Contains(x, y) ? new Spot(SpotKind.Panel) : Spot.World;
        }
        for (int i = 0; i < Bag.AllSlots; i++)
            if (Shows(i, open) && Slots[i].Contains(x, y)) return Spot.Slot(i);
        if (chest)
        {
            for (int i = Bag.FirstChest; i < Bag.PastChest; i++)
                if (SlotShown(i) && Slots[i].Contains(x, y)) return Spot.Slot(i);
            for (int i = 0; i < ChestButtons.Length; i++)
                if (ChestButtons[i].Contains(x, y)) return Spot.ChestButton(i);
            if (takesLogo && ChestLogo.Contains(x, y)) return new Spot(SpotKind.ChestLogo);
            for (int i = 0; picksLogo && i < LogoWells.Length; i++)
                if (LogoWells[i].Contains(x, y)) return Spot.Logo(i);
            // Between the two windows is the world, with the player and the chest in it.
            return ChestPanel.Contains(x, y) || BagPanel.Contains(x, y) || LoadsPocket.Contains(x, y) || CoinsPocket.Contains(x, y) ? new Spot(SpotKind.Panel) : Spot.World;
        }
        for (int t = 0; t < Tabs.Length; t++)
            if (Tabs[t].Contains(x, y)) return new Spot(SpotKind.Tab, t);
        if (ChestsNear && PutAway.Contains(x, y)) return new Spot(SpotKind.PutAway);
        for (int i = 0; i < RecipeWells.Length; i++)
            if (RecipeShown(i) && RecipeWells[i].Contains(x, y)) return Spot.Recipe(i);
        if (CraftFold.Contains(x, y)) return new Spot(SpotKind.CraftFold);
        for (int i = 0; sortsShown && i < Sorts.Length; i++)
            if (Sorts[i].Contains(x, y)) return new Spot(SpotKind.CraftSort, i);
        if ((open & Open.Skills) == 0 && Sums.Contains(x, y)) return new Spot(SpotKind.Sums);
        // The panels and the gaps between them are the interface's, so a click there throws nothing.
        int near = 0;
        foreach (Rect panel in (ReadOnlySpan<Rect>)[BagPanel, LoadsPocket, CoinsPocket, PagePanel, RecipesPanel])
        {
            if (panel.Contains(x, y)) return new Spot(SpotKind.Panel);
            if (panel.Inflate(Gap * Scale).Contains(x, y)) near++;
        }
        return near > 1 ? new Spot(SpotKind.Panel) : Spot.World;
    }

    /// <summary>True for a slot of the bag that is seen with these open: the gear's not beside a chest, nor while the skills are.</summary>
    static bool Shows(int slot, Open open) => !Bag.IsGear(slot) || (open & (Open.Chest | Open.Skills)) == 0;

    /// <summary>The notes column as it is with these open: beside the bag no farther down than to what is worn (decision 0250).</summary>
    public Rect NotesIn(Open open) => (open & Open.Bag) != 0 && (open & Open.Chest) == 0 ? Notes with { H = Math.Max(0, Math.Min(Notes.H, PagePanel.Y - Gap * Scale - Notes.Y)) } : Notes;

    /// <summary>True while the notes column would lie under an open window, or there is no room for a line of it: then it waits.</summary>
    public bool NotesWait(Open open) =>
        ((open & Open.Trade) != 0 && (Notes.Intersects(CardPanel) || Notes.Intersects(ShelfPanel))) || ((open & Open.Board) != 0 && Notes.Intersects(BoardPanel)) ||
        ((open & Open.Chat) != 0 && Notes.Intersects(ChatLog)) || ((open & Open.Chest) != 0 && (Notes.Intersects(ChestPanel) || Notes.Intersects(BagPanel))) || NotesIn(open).H < NoteLine * Scale;

    /// <summary>True while the panel of whoever walks with the player would lie under a chest's window, or the recipes: then it is not shown.</summary>
    public bool FriendWaits(Open open) => (open & Open.Chest) != 0 ? Friend.Intersects(ChestPanel) : (open & Open.Bag) != 0 && Friend.Intersects(RecipesPanel);

    /// <summary>True while what was promised is shown at the corner: while no window is open that would lie there.</summary>
    public static bool PromisesShow(Open open) => (open & (Open.Bag | Open.Trade | Open.Board)) == 0;

    // What the focus can be on, made once for the layout: it is asked for every frame. The bag's two are made again when other recipes are listed, or listed in another order.
    Spot[]? chestFocus, boardFocus, tradeFocus, talkFocus, pauseFocus, gearFocus, skillsFocus;

    // All of the bag's window: its slots, the page's tabs, the button that puts things away while there are chests to put them in, and the crafting.
    Spot[] BagFocus(Open open) =>
    [
        .. Enumerable.Range(0, Bag.AllSlots).Where(i => Shows(i, open)).Select(Spot.Slot), .. chestsNear ? [new Spot(SpotKind.PutAway)] : Array.Empty<Spot>(),
        .. listed.Take(listedCount).Select(Spot.Recipe), new Spot(SpotKind.CraftFold), .. sortsShown ? Enumerable.Range(0, Sorts.Length).Select(static i => new Spot(SpotKind.CraftSort, i)) : [],
    ];

    /// <summary>What the gamepad's focus can be on with these open, in the order of the layout.</summary>
    public IReadOnlyList<Spot> Focusable(Open open)
    {
        if ((open & Open.Paused) != 0) return pauseFocus ??= [.. Enumerable.Range(0, PauseButtons.Length).Select(Spot.PauseButton)];
        if ((open & Open.Board) != 0) return boardFocus ??= [.. Enumerable.Range(0, NotePapers.Length).Select(Spot.Note), new Spot(SpotKind.NoteButton)];
        if ((open & Open.Trade) != 0) return tradeFocus ??= [.. Enumerable.Range(0, WareWells.Length).Select(Spot.Ware), .. Enumerable.Range(0, TradeButtons.Length).Select(Spot.TradeButton), .. Enumerable.Range(0, Bag.Slots).Select(Spot.Slot)];
        if ((open & Open.Talk) != 0) return talkFocus ??= [.. Enumerable.Range(0, TalkChoices.Length).Select(Spot.TalkChoice)];
        if ((open & Open.Chest) != 0)
            return chestFocus ??=
            [
                .. picksLogo ? Enumerable.Range(0, LogoWells.Length).Select(Spot.Logo) : Enumerable.Range(Bag.FirstChest, chestRoom).Select(Spot.Slot), .. takesLogo ? [new Spot(SpotKind.ChestLogo)] : Array.Empty<Spot>(),
                .. Enumerable.Range(0, ChestButtons.Length).Select(Spot.ChestButton), .. Enumerable.Range(0, Bag.AllSlots).Where(static i => Shows(i, Open.Chest)).Select(Spot.Slot),
            ];
        if ((open & Open.Bag) != 0) return (open & Open.Skills) != 0 ? skillsFocus ??= BagFocus(open) : gearFocus ??= BagFocus(open);
        return [];
    }

    /// <summary>Where a thing of the interface is; an empty rectangle for the world.</summary>
    public Rect RectOf(Spot spot) => spot.Kind switch
    {
        SpotKind.Slot => Slots[spot.Index],
        SpotKind.PauseButton => PauseButtons[spot.Index],
        SpotKind.ChatField => ChatField,
        SpotKind.Recipe => RecipeWells[spot.Index],
        SpotKind.CraftFold => CraftFold,
        SpotKind.CraftSort => Sorts[spot.Index],
        SpotKind.Sums => Sums,
        SpotKind.Tab => Tabs[spot.Index],
        SpotKind.PutAway => PutAway,
        SpotKind.TalkChoice => TalkChoices[spot.Index],
        SpotKind.Ware => WareWells[spot.Index],
        SpotKind.TradeButton => TradeButtons[spot.Index],
        SpotKind.Note => NotePapers[spot.Index],
        SpotKind.NoteButton => NoteButton,
        SpotKind.ChestButton => ChestButtons[spot.Index],
        SpotKind.ChestLogo => ChestLogo,
        SpotKind.Logo => LogoWells[spot.Index],
        _ => default,
    };

    /// <summary>
    /// Every part shown with these open, by name, with the part it lies inside if it is meant to: what the
    /// layout's tests check is inside the window and overlaps nothing it should not.
    /// </summary>
    public IEnumerable<(string Name, Rect Rect, string? Inside)> Parts(Open open)
    {
        if ((open & Open.Paused) != 0)
        {
            yield return ("pause panel", PausePanel, null);
            yield return ("pause title", PauseTitle, "pause panel");
            for (int i = 0; i < PauseButtons.Length; i++) yield return ($"pause button {i}", PauseButtons[i], "pause panel");
            yield break;
        }
        yield return ("hearts", Hearts, null);
        yield return ("droplets", Droplets, null);
        if (MoreHearts > 0) yield return ("more hearts", MoreHeartsAt, null);
        if (HeartsShown > HeartsInRow) yield return ("second hearts", HeartCell(HeartsInRow), null);
        for (int i = 0; i < BossesShown; i++) yield return ($"boss bar {i}", BossBar(i), null);
        yield return ("place name", PlaceName, null);
        if (!NotesWait(open)) yield return ("notes", NotesIn(open), null);
        if (FriendShown && !FriendWaits(open))
        {
            yield return ("friend", Friend, null);
            yield return ("friend's face", FriendFace, "friend");
        }
        if (PromisesShow(open))
            for (int i = 0; i < PromisesShown; i++) yield return ($"promise {i}", Promises[i], null);
        if ((open & Open.Board) != 0)
        {
            yield return ("board panel", BoardPanel, null);
            yield return ("board", BoardWood, "board panel");
            for (int i = 0; i < NotePapers.Length; i++) yield return ($"note {i}", NotePapers[i], "board");
            yield return ("note held up", NoteLarge, "board");
            yield return ("note face", NoteFace, "note held up");
            yield return ("note title", NoteTitle, "note held up");
            yield return ("note words", NoteWords, "note held up");
            yield return ("note from", NoteFrom, "note held up");
            yield return ("note pays", NotePays, "note held up");
            yield return ("note button", NoteButton, "note held up");
            yield return ("note stands", NoteStands, "note held up");
        }
        else if ((open & Open.Trade) != 0)
        {
            yield return ("shelf panel", ShelfPanel, null);
            yield return ("shelf face", ShelfFace, "shelf panel");
            yield return ("shelf name", ShelfName, "shelf panel");
            yield return ("shelf words", ShelfWords, "shelf panel");
            for (int i = 0; i < WareWells.Length; i++) yield return ($"ware {i}", WareWells[i], "shelf panel");
            yield return ("bag panel", BagPanel, null);
            for (int i = 0; i < Bag.Slots; i++) yield return ($"slot {i}", Slots[i], "bag panel");
            yield return ("card panel", CardPanel, null);
            yield return ("card stage", CardStage, "card panel");
            yield return ("card name", CardName, "card panel");
            yield return ("card words", CardWords, "card panel");
            for (int i = 0; i < TradeButtons.Length; i++) yield return ($"trade button {i}", TradeButtons[i], "card panel");
            yield return ("card wants", CardWants, "card panel");
        }
        else if ((open & Open.Talk) != 0)
        {
            yield return ("talk panel", TalkPanel, null);
            yield return ("talk face", TalkFace, "talk panel");
            yield return ("talk name", TalkName, "talk panel");
            yield return ("talk words", TalkWords, "talk panel");
            for (int i = 0; i < TalkChoices.Length; i++) yield return ($"talk choice {i}", TalkChoices[i], "talk panel");
            if (DiceShown) yield return ("dice box", DiceBox, null);
        }
        else if ((open & Open.Bag) != 0)
        {
            yield return ("bag panel", BagPanel, null);
            for (int i = 0; i < Bag.Slots; i++) yield return ($"slot {i}", Slots[i], "bag panel");
            yield return ("pocket for arrows", LoadsPocket, null);
            yield return ("arrows' name", LoadsName, "pocket for arrows");
            for (int i = Bag.FirstLoad; i < Bag.FirstCoin; i++) yield return ($"slot {i}", Slots[i], "pocket for arrows");
            yield return ("pocket for coins", CoinsPocket, null);
            yield return ("coins' name", CoinsName, "pocket for coins");
            for (int i = Bag.FirstCoin; i < Bag.AllSlots; i++) yield return ($"slot {i}", Slots[i], "pocket for coins");
            if ((open & Open.Chest) != 0)
            {
                yield return ("chest panel", ChestPanel, null);
                yield return ("chest name", ChestName, "chest panel");
                for (int i = 0; i < ChestButtons.Length; i++) yield return ($"chest button {i}", ChestButtons[i], "chest panel");
                if (takesLogo) yield return ("chest logo", ChestLogo, "chest panel");
                for (int i = 0; picksLogo && i < LogoWells.Length; i++) yield return ($"logo {i}", LogoWells[i], "chest panel");
                for (int i = Bag.FirstChest; i < Bag.PastChest; i++)
                    if (SlotShown(i)) yield return ($"slot {i}", Slots[i], "chest panel");
                yield break;
            }
            yield return ("page panel", PagePanel, null);
            for (int t = 0; t < Tabs.Length; t++) yield return ($"tab {t}", Tabs[t], "page panel");
            if (ChestsNear) yield return ("put away", PutAway, null);
            if ((open & Open.Skills) != 0)
                for (int k = 0; k < SkillRows.Length; k++) yield return ($"skill {k}", SkillRows[k], "page panel");
            else
            {
                for (int i = Bag.FirstGear; i < Bag.PastGear; i++) yield return ($"slot {i}", Slots[i], "page panel");
                yield return ("armour sum", ArmourSum, "page panel");
                yield return ("glass", Glass, "page panel");
                yield return ("sums", Sums, "page panel");
            }
            yield return ("recipes panel", RecipesPanel, null);
            if (sortsShown)
                for (int i = 0; i < Sorts.Length; i++) yield return ($"sort {i}", Sorts[i], "recipes panel");
            else yield return ("craft title", CraftTitle, "recipes panel");
            yield return ("craft fold", CraftFold, "recipes panel");
            for (int i = 0; i < RecipeWells.Length; i++)
                if (RecipeShown(i)) yield return ($"recipe {i}", RecipeWells[i], "recipes panel");
            yield return ("recipe bar", RecipeBar, "recipes panel");
        }
        else
        {
            yield return ("held line", HeldLine, null);
            for (int i = 0; i < Bag.Hotbar; i++) yield return ($"slot {i}", Slots[i], null);
        }
        if ((open & Open.Chat) != 0)
        {
            yield return ("chat log", ChatLog, null);
            yield return ("chat field", ChatField, null);
        }
    }
}
