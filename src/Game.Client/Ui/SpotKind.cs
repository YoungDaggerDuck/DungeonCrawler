// What kind of thing is under a point of the window (Spot.cs, Layout.At).

namespace Game.Ui;

public enum SpotKind
{
    /// <summary>Nothing of the interface: the world.</summary>
    World,

    /// <summary>A window's background: a click there is the interface's and does nothing.</summary>
    Panel,

    /// <summary>A slot of the bag, by its number (0 to 39; the hotbar is 0 to 9), a gear slot, one for arrows or coins (Bag.Purse.cs), or one of an open chest (from Bag.FirstChest on).</summary>
    Slot,

    /// <summary>A button of the pause menu, by its place in the menu.</summary>
    PauseButton,

    /// <summary>The line of the chat being typed into.</summary>
    ChatField,

    /// <summary>A tab of the page beside the bag: 0 the gear, 1 the skills. A click shows that page.</summary>
    Tab,

    /// <summary>The button over the bag that puts what the bag holds into the chests nearby (decision 0208).</summary>
    PutAway,

    /// <summary>A recipe beside the bag, by its place in the table (Game.Content's Recipes): a click makes it.</summary>
    Recipe,

    /// <summary>The button over the recipes that turns them into a list, or back.</summary>
    CraftFold,

    /// <summary>A tab over the recipes that sorts them, by its place (RecipeSort); and what all that is worn adds up to, under the glass, which tells all of it.</summary>
    CraftSort, Sums,

    /// <summary>One of the things that can be said in the window for talking, by its place among them.</summary>
    TalkChoice,

    /// <summary>A ware of whoever the player trades with, by its place on their shelf; and a button of the card beside it (Layout.EnoughButton ends it).</summary>
    Ware, TradeButton,

    /// <summary>A note on the tavern's board, by the place it hangs at; and the button on the one held up, that promises it.</summary>
    Note, NoteButton,

    /// <summary>A button of the window of a chest, by its place (ChestButton).</summary>
    ChestButton,

    /// <summary>The well beside a chest's name that shows the logo on its lid; and one of the logos it can have, by its number, 0 for none.</summary>
    ChestLogo, Logo,

    /// <summary>A button of the title menu: Continue, New world, Quit (TitleMenu.Buttons).</summary>
    TitleButton,

    /// <summary>A line typed into on the title's new-world page: 0 the world's name, 1 its seed.</summary>
    TitleField,

    /// <summary>A button of the title's new-world page: 0 begins the world, 1 goes back.</summary>
    NewWorldButton,
}
