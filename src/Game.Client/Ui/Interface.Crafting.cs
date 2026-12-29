// The crafting window, as the interface works it (Interface.cs is the hub; decision 0039). It opens with the
// bag, beside it: by C anywhere, by E (or the gamepad's A) at a workbench the player aims at, or on the gamepad
// by the right shoulder in the open bag; it shuts as the bag does. A click on a recipe chooses it; "Make" and
// "Make 5" give an order to make it (Game.Sim's Order.Craft), carried out at the next tick. On the gamepad the
// shoulders move the focus between the bag and the crafting window, and A chooses or presses. When there are
// more recipes than rows shown, the wheel over the window scrolls them, and the focus scrolls to what it is on
// (Layout.RecipeTop).
//
// It lists what can be made where the player stands (decision 0205): by hand, and at every station near; opened by E at a
// station, what is made at that one alone, for as long as it is near. What can be made, and which stations are near, is
// asked of the session each frame (Game.Sim's Crafting): nothing about it is kept here but which recipe is chosen and what
// the list was last made for, and the layout keeps the list and how far its rows are scrolled.
using Engine.Input;
using Game.Content;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    /// <summary>The recipe chosen in the crafting window, by its place in the table: what the buttons make.</summary>
    public int ChosenRecipe { get; private set; }

    /// <summary>True while the crafting window is open, beside the bag.</summary>
    public bool Crafting => (open & Open.Crafting) != 0;

    /// <summary>
    /// The recipe the crafting window speaks of, by its place in the table (CraftingView.Shown): the one pointed at,
    /// or under the gamepad's focus, else the one chosen.
    /// </summary>
    public int ShownRecipe => CraftingView.Shown(ChosenRecipe, PadLast ? Spot.World : Hover, Focus, PadLast);

    // C, and E at a station, open the crafting window; C again shuts it with the bag. It gives back what it took.
    Taken CraftingKeys(InputState input, Player player)
    {
        if (input.Pressed(Keys.C))
        {
            if (Crafting) ShutBag();
            else if (player.Alive) OpenCrafting();
            return Taken.None;
        }
        bool interact = input.Pressed(Keys.E) || ((open & Open.Bag) == 0 && input.Pressed(Buttons.A));
        if (interact && (open & Open.Bag) == 0 && player.Alive && StationAimedAt(player) is { } station)
        {
            OpenCrafting(Game.Sim.Crafting.StationsWith(station));
            return Taken.Interact;
        }
        return Taken.None;
    }

    // The station some recipe is made at that the tile the player aims at, within reach, holds; nothing if none.
    string? StationAimedAt(Player player)
    {
        if (player.Target is not { } tile || session == null) return null;
        return Game.Sim.Crafting.StationOf(session.World.GetTile(TileLayer.Object, tile.X, tile.Y));
    }

    // Opens the window, for these stations alone (a bit each, Crafting.StationsNear), or for all that are near and what is made by hand.
    void OpenCrafting(uint stations = 0)
    {
        LeaveChest();
        Sound(UiSounds.Open);
        open |= Open.Bag | Open.Crafting;
        (onlyAt, listedFor) = (stations, null);
        Relayout();
        ListRecipes();
        Focus = Spot.Recipe(ChosenRecipe);
        Layout.ShowRecipe(ChosenRecipe);
    }

    // The stations the window was opened at, if at one; and what its list was last made for: which stations it is of, and whether it has what is made by hand.
    uint onlyAt;
    (uint Stations, bool ByHand)? listedFor;
    readonly int[] list = new int[Recipes.Count];

    // Lists what can be made where the player stands, if that is other than it was: asked each frame while the window is open. What was chosen stays chosen while it is listed.
    void ListRecipes()
    {
        if (session == null) return;
        uint near = session.Crafting.StationsNear();
        if ((near & onlyAt) == 0) onlyAt = 0;
        (uint, bool) wanted = onlyAt != 0 ? (near & onlyAt, false) : (near, true);
        if (listedFor == wanted) return;
        listedFor = wanted;
        int count = 0;
        foreach (RecipeKind recipe in Recipes.All)
            if (recipe.ByHand ? wanted.Item2 : (Game.Sim.Crafting.StationOf(recipe) & wanted.Item1) != 0) list[count++] = recipe.Id;
        Layout.List(list.AsSpan(0, count));
        if (!Layout.RecipeListed(ChosenRecipe)) ChosenRecipe = list[0];
        if (Focus.Kind == SpotKind.Recipe && !Layout.RecipeListed(Focus.Index)) Focus = Spot.Recipe(ChosenRecipe);
        Layout.ShowRecipe(ChosenRecipe);
    }

    // A press of the left button over the crafting window: a recipe is chosen, or a button gives its order.
    void CraftingClick(Spot spot)
    {
        if (spot.Kind == SpotKind.Recipe) ChosenRecipe = spot.Index;
        else if (spot.Kind == SpotKind.MakeButton) session!.Orders.Add(Order.Craft(ChosenRecipe, Layout.MakeTimes[spot.Index]));
    }

    // The gamepad's buttons over the crafting window: A chooses a recipe or presses a button.
    void CraftingPad(InputState input)
    {
        if (!input.Pressed(Buttons.A)) return;
        Sound(UiSounds.Click);
        CraftingClick(Focus);
    }

    // The gamepad's shoulders in the open bag: the left one swaps the page above the bag (the gear or the skills);
    // the right one opens the crafting window, or takes the focus to it, or back to the slot of the bag it left.
    // Neither changes the slot held.
    void ShoulderFocus(InputState input)
    {
        if (input.Pressed(Buttons.LeftShoulder)) SkillsPage = !SkillsPage;
        if (!input.Pressed(Buttons.RightShoulder)) return;
        if (Focus.Kind is SpotKind.Recipe or SpotKind.MakeButton)
        {
            Focus = slotLeft;
            return;
        }
        if (Focus.Kind == SpotKind.Slot) slotLeft = Focus;
        if (!Crafting) OpenCrafting();
        else Focus = Spot.Recipe(ChosenRecipe);
    }

    // The slot of the bag the focus was on when the right shoulder took it to the crafting window.
    Spot slotLeft = Spot.Slot(0);

    // The layout as it now should be: one made for the crafting window while it is open.
    void Relayout()
    {
        if (!Layout.IsFor(Layout.Width, Layout.Height, SizeSetting, Crafting, Wide, MoreHearts)) Layout = Made(Layout.Width, Layout.Height);
    }

    // A layout for a window of this size as things are open, its recipes scrolled as the last one's were.
    Layout Made(int width, int height)
    {
        Layout made = Layout.For(width, height, SizeSetting, Crafting, Wide, MoreHearts);
        if (made.Listed.Length != Layout.Listed.Length || !made.Listed.SequenceEqual(Layout.Listed)) made.List(Layout.Listed);
        (made.RecipeTop, made.PromisesShown, made.FriendShown, made.HeartsShown) = (Layout.RecipeTop, Layout.PromisesShown, Layout.FriendShown, Layout.HeartsShown);
        made.ChestRoom = Layout.ChestRoom;
        made.ChestTop = Layout.ChestTop;
        (made.TakesLogo, made.PicksLogo) = (Layout.TakesLogo, Layout.PicksLogo);
        return made;
    }
}
