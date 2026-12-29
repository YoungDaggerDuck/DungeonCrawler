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
        if ((open & Open.Crafting) != 0)
        {
            for (int i = 0; i < RecipeWells.Length; i++)
                if (RecipeShown(i) && RecipeWells[i].Contains(x, y)) return Spot.Recipe(i);
            for (int i = 0; i < MakeButtons.Length; i++)
                if (MakeButtons[i].Contains(x, y)) return Spot.MakeButton(i);
            // The crafting window, and the gap between it and the bag: the interface's, so a click there throws nothing.
            if (CraftingPanel.Contains(x, y) || CraftingGap.Contains(x, y)) return new Spot(SpotKind.Panel);
        }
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
        int slots = !bag ? Bag.Hotbar : chest || (open & Open.Skills) != 0 ? Bag.Slots : Bag.AllSlots;
        for (int i = 0; i < slots; i++)
            if (Slots[i].Contains(x, y)) return Spot.Slot(i);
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
            return ChestPanel.Contains(x, y) || BagPanel.Contains(x, y) ? new Spot(SpotKind.Panel) : Spot.World;
        }
        if (bag)
            for (int t = 0; t < Tabs.Length; t++)
                if (Tabs[t].Contains(x, y)) return new Spot(SpotKind.Tab, t);
        if (bag && ChestsNear && PutAway.Contains(x, y)) return new Spot(SpotKind.PutAway);
        // The page, the inventory and the gap between them are the interface's, so a click there throws nothing.
        if (bag ? BagPanel.Contains(x, y) || PagePanel.Contains(x, y) || (x >= BagPanel.X && x < BagPanel.Right && y >= PagePanel.Bottom && y < BagPanel.Y)
            : Hotbar.Contains(x, y)) return new Spot(SpotKind.Panel);
        return Spot.World;
    }

    /// <summary>True while the notes column would lie under an open window: then it waits.</summary>
    public bool NotesWait(Open open) =>
        ((open & Open.Trade) != 0 && (Notes.Intersects(CardPanel) || Notes.Intersects(ShelfPanel))) || ((open & Open.Board) != 0 && Notes.Intersects(BoardPanel)) ||
        ((open & Open.Chat) != 0 && Notes.Intersects(ChatLog)) || ((open & Open.Bag) != 0 && (Notes.Intersects((open & Open.Chest) != 0 ? ChestPanel : PagePanel) || Notes.Intersects(BagPanel)))
        || ((open & Open.Crafting) != 0 && Notes.Intersects(CraftingPanel));

    /// <summary>True while the panel of whoever walks with the player would lie under a chest's window: then it is not shown.</summary>
    public bool FriendWaits(Open open) => (open & Open.Chest) != 0 && Friend.Intersects(ChestPanel);

    /// <summary>True while what was promised is shown at the corner: while no window is open that would lie there.</summary>
    public static bool PromisesShow(Open open) => (open & (Open.Bag | Open.Crafting | Open.Trade | Open.Board)) == 0;

    // What the focus can be on, made once for the layout: it is asked for every frame. The two with recipes in them are made again when other recipes are listed.
    Spot[]? chestFocus, boardFocus, tradeFocus, talkFocus, pauseFocus, bagFocus, gearFocus, craftingBagFocus, craftingGearFocus;

    // The button that puts things away, while there are chests to put them in.
    Spot[] PutAwayFocus => chestsNear ? [new Spot(SpotKind.PutAway)] : [];

    // The crafting window's recipes and buttons, after the bag's slots in its focus list.
    IEnumerable<Spot> CraftingFocus() =>
        [.. PutAwayFocus, .. listed.Take(listedCount).Select(Spot.Recipe), .. Enumerable.Range(0, MakeButtons.Length).Select(Spot.MakeButton)];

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
                .. Enumerable.Range(0, ChestButtons.Length).Select(Spot.ChestButton), .. Enumerable.Range(0, Bag.Slots).Select(Spot.Slot),
            ];
        if ((open & Open.Crafting) != 0)
            return (open & Open.Skills) != 0
                ? craftingBagFocus ??= [.. Enumerable.Range(0, Bag.Slots).Select(Spot.Slot), .. CraftingFocus()]
                : craftingGearFocus ??= [.. Enumerable.Range(0, Bag.AllSlots).Select(Spot.Slot), .. CraftingFocus()];
        if ((open & Open.Skills) != 0) return bagFocus ??= [.. Enumerable.Range(0, Bag.Slots).Select(Spot.Slot), .. PutAwayFocus];
        if ((open & Open.Bag) != 0) return gearFocus ??= [.. Enumerable.Range(0, Bag.AllSlots).Select(Spot.Slot), .. PutAwayFocus];
        return [];
    }

    /// <summary>Where a thing of the interface is; an empty rectangle for the world.</summary>
    public Rect RectOf(Spot spot) => spot.Kind switch
    {
        SpotKind.Slot => Slots[spot.Index],
        SpotKind.PauseButton => PauseButtons[spot.Index],
        SpotKind.ChatField => ChatField,
        SpotKind.Recipe => RecipeWells[spot.Index],
        SpotKind.MakeButton => MakeButtons[spot.Index],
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
        yield return ("place name", PlaceName, null);
        if (!NotesWait(open)) yield return ("notes", Notes, null);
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
            if (ChestsNear) yield return ("put away", PutAway, "page panel");
            if ((open & Open.Skills) != 0)
                for (int k = 0; k < SkillRows.Length; k++) yield return ($"skill {k}", SkillRows[k], "page panel");
            else
                for (int i = Bag.FirstGear; i < Bag.AllSlots; i++) yield return ($"slot {i}", Slots[i], "page panel");
        }
        else
        {
            yield return ("held line", HeldLine, null);
            if ((open & Open.Chat) == 0) yield return ("bindings", Bindings, null);
            for (int i = 0; i < Bag.Hotbar; i++) yield return ($"slot {i}", Slots[i], null);
        }
        if ((open & Open.Crafting) != 0)
        {
            yield return ("crafting panel", CraftingPanel, null);
            for (int i = 0; i < RecipeWells.Length; i++)
                if (RecipeShown(i)) yield return ($"recipe {i}", RecipeWells[i], "crafting panel");
            yield return ("recipe bar", RecipeBar, "crafting panel");
            yield return ("recipe name", RecipeName, "crafting panel");
            for (int i = 0; i < Ingredients.Length; i++) yield return ($"ingredient {i}", Ingredients[i], "crafting panel");
            yield return ("station line", StationLine, "crafting panel");
            for (int i = 0; i < MakeButtons.Length; i++) yield return ($"make button {i}", MakeButtons[i], "crafting panel");
        }
        if ((open & Open.Chat) != 0)
        {
            yield return ("chat log", ChatLog, null);
            yield return ("chat field", ChatField, null);
        }
    }
}
