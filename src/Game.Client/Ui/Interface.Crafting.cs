// Crafting, as the interface works it (Interface.cs is the hub; decisions 0039, 0205 and 0250). It is there whenever the bag is open and no chest is,
// to the bag's left. A click on a recipe makes it (Game.Sim's Order.Craft, carried out at the next tick), with shift five of it, and held it goes on, one after the other. On the gamepad the
// right shoulder moves the focus between the bag and the recipes; A makes one, X five. When there are
// more recipes than rows shown, the wheel over them scrolls them, and the focus scrolls to what it is on
// (Layout.RecipeTop). The button over them turns them into a list, and back (RecipesAsList).
//
// It lists what can be made where the player stands: by hand, and at every station near; or, the bag opened by E at a
// station, what is made at that one alone, for as long as it is near. What can be made now stands first (the owner, 31 December 2026: "Always craftable items top"), each half in the order of the table. The order is made again when what is carried, or what is near, changes; but never
// under the pointer: while that is over the recipes, or the gamepad's focus on one, they stay where they are. What can be made, and which stations are near, is
// asked of the session (Game.Sim's Crafting): nothing about it is kept here but which recipe was made last and what
// the list was last made for, and the layout keeps the list and how far its rows are scrolled.
using Engine;
using Engine.Input;
using Game.Content;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    /// <summary>The recipe made last, by its place in the table, or, as the bag opens, the first that can be made: where the gamepad's focus goes as it comes to the recipes.</summary>
    public int LastRecipe { get; private set; }

    /// <summary>True while the recipes are there: with the bag open, and no chest.</summary>
    public bool Crafting => (open & Open.Bag) != 0 && !AtChest;

    /// <summary>The recipe whose card is shown, by its place in the table: the one pointed at, or under the gamepad's focus when that was used last; −1 if none is.</summary>
    public int ShownRecipe => !Crafting ? -1 : (PadLast ? Focus : Hover) is { Kind: SpotKind.Recipe } spot && Layout.RecipeShown(spot.Index) ? spot.Index : -1;

    // E at a station opens the bag with what is made there. It gives back what it took.
    Taken StationKeys(InputState input, Player player)
    {
        bool interact = input.Pressed(Keys.E) || ((open & Open.Bag) == 0 && input.Pressed(Buttons.A));
        if (!interact || (open & Open.Bag) != 0 || !player.Alive || StationAimedAt(player) is not { } station) return Taken.None;
        OpenBag(Game.Sim.Crafting.StationsWith(station));
        openedAt = Tiles.Named(station)?.Title ?? "Crafting";
        return Taken.Interact;
    }

    // The station some recipe is made at that the tile the player aims at, within reach, holds; nothing if none.
    string? StationAimedAt(Player player)
    {
        if (player.Target is not { } tile || session == null) return null;
        return Game.Sim.Crafting.StationOf(session.World.GetTile(TileLayer.Object, tile.X, tile.Y));
    }

    // As the bag opens: the recipes of these stations alone, or of all that are near and what is made by hand, those first that can be made now.
    void OpenRecipes(uint stations)
    {
        (onlyAt, listedFor, listedOf) = (stations, null, 0);
        Relayout();
        ListRecipes(opening: true);
        Focus = stations != 0 && Layout.Listed.Length > 0 ? Spot.Recipe(LastRecipe) : Spot.Slot(session?.Player.Slot ?? 0);
        Layout.ShowRecipe(LastRecipe);
    }

    // The stations the bag was opened at, if at one; what its list was last made for: which stations it is of, and whether it has what is made by hand; and what of all that is carried and near it was last put in order for.
    uint onlyAt;
    (uint Stations, bool ByHand, RecipeSort Sort)? listedFor;
    ulong listedOf;
    readonly int[] list = new int[Recipes.Count];

    // Lists what can be made where the player stands, if that is other than it was, and puts it in order if what is carried is: asked each frame while the bag is open. 
    void ListRecipes(bool opening = false)
    {
        if (session == null) return;
        Crafting crafting = session.Crafting;
        uint near = crafting.StationsNear();
        if ((near & onlyAt) == 0) onlyAt = 0;
        // (What is made at one station is few enough: only the whole list is sorted.)
        (uint Stations, bool ByHand, RecipeSort Sort) wanted = onlyAt != 0 ? (near & onlyAt, false, RecipeSort.All) : (near, true, Sort);
        Layout.SortsShown = onlyAt == 0;
        bool others = listedFor != wanted;
        Bag bag = ShownBag();
        ulong of = CarriedNow(bag);
        if (!others && (of == listedOf || OverRecipes)) return;
        (listedFor, listedOf) = (wanted, of);
        int count = 0;
        for (int half = 0; half < 2; half++)
            foreach (RecipeKind recipe in Recipes.All)
                if (RecipeSorts.Has(wanted.Sort, recipe) && (recipe.ByHand ? wanted.ByHand : (Game.Sim.Crafting.StationOf(recipe) & wanted.Stations) != 0) && crafting.CanMake(recipe, bag, 1) > 0 == (half == 0)) list[count++] = recipe.Id;
        if (!others && Layout.Listed.SequenceEqual(list.AsSpan(0, count))) return;
        Layout.List(list.AsSpan(0, count), fromTop: others);
        if (count == 0)
        {
            if (Focus.Kind == SpotKind.Recipe) Focus = new Spot(SpotKind.CraftSort, (int)Sort);
            return;
        }
        if (!Layout.RecipeListed(LastRecipe) || opening && crafting.CanMake(Recipes.Of(LastRecipe), bag, 1) == 0) LastRecipe = list[0];
        if (Focus.Kind == SpotKind.Recipe && !Layout.RecipeListed(Focus.Index)) Focus = Spot.Recipe(LastRecipe);
        if (others) Layout.ShowRecipe(LastRecipe);
    }

    // True while the recipes are being looked at: the pointer over them, or the gamepad's focus on one.
    bool OverRecipes => PadLast ? Focus.Kind == SpotKind.Recipe : Hover.Kind == SpotKind.Recipe;

    // A number for all that is carried and how many chests are near, which changes when any of it does.
    ulong CarriedNow(Bag bag)
    {
        ulong all = (ulong)session!.Chests.NearbyCount + 1;
        for (int i = 0; i < Bag.AllSlots; i++)
            if (!bag[i].IsEmpty) all = (all ^ ((ulong)bag[i].Item << 20 | (uint)bag[i].Count)) * 0x9E3779B97F4A7C15UL + (uint)i;
        return all;
    }

    /// <summary>What the recipes are sorted by (RecipeSort.cs), kept for as long as the world is played.</summary>
    public RecipeSort Sort { get; private set; }

    /// <summary>What is said over the recipes while the bag is open at a station: which it is.</summary>
    public string RecipesTitle => onlyAt == 0 ? "Crafting" : openedAt;
    string openedAt = "Crafting";

    // A press over the recipes, or the gamepad's: one is made, or five, or they are turned into a list or back.
    void CraftingClick(Spot spot, bool five)
    {
        if (spot.Kind == SpotKind.Recipe)
        {
            (LastRecipe, goesOn, goesOnIn) = (spot.Index, spot.Index, GoesOnAfter);
            session!.Orders.Add(Order.Craft(spot.Index, five ? 5 : 1));
        }
        else if (spot.Kind == SpotKind.CraftFold)
        {
            (RecipesAsList, ListChanged) = (!RecipesAsList, true);
            Layout.AsList = RecipesAsList;
        }
        else if (spot.Kind == SpotKind.CraftSort)
        {
            // Asked for once more, all of them again.
            Sort = Sort == (RecipeSort)spot.Index ? RecipeSort.All : (RecipeSort)spot.Index;
            ListRecipes();
        }
    }

    // In seconds: how long a press is held on a recipe before it goes on making, and how long from one to the next.
    const double GoesOnAfter = 0.45, GoesOnEvery = 0.12;
    int goesOn = -1;
    double goesOnIn;

    // A press that stays on the recipe it began on goes on making it, one after the other, for as long as there is what it needs.
    void GoOnMaking(InputState input, double seconds)
    {
        if (goesOn < 0) return;
        bool held = Crafting && (PadLast ? input.Down(Buttons.A) && Focus == Spot.Recipe(goesOn) : input.Down(MouseButton.Left) && Hover == Spot.Recipe(goesOn));
        if (held && (goesOnIn -= seconds) > 0) return;
        if (!held || session!.Crafting.CanMake(Recipes.Of(goesOn), ShownBag(), 1) == 0)
        {
            goesOn = -1;
            return;
        }
        goesOnIn += GoesOnEvery;
        session.Orders.Add(Order.Craft(goesOn, 1));
    }

    // The gamepad's buttons over the recipes: A makes one, or presses the button over them, and X makes five.
    void CraftingPad(InputState input)
    {
        bool five = input.Pressed(Buttons.X);
        if (!five && !input.Pressed(Buttons.A)) return;
        Sound(UiSounds.Click);
        CraftingClick(Focus, five);
    }

    // The gamepad's shoulders in the open bag: the left one swaps the page beside the bag (the gear or the skills);
    // the right one takes the focus to the recipes, or back to the slot of the bag it left.
    // Neither changes the slot held.
    void ShoulderFocus(InputState input)
    {
        if (input.Pressed(Buttons.LeftShoulder)) SkillsPage = !SkillsPage;
        if (!input.Pressed(Buttons.RightShoulder)) return;
        if (Focus.Kind is SpotKind.Recipe or SpotKind.CraftFold or SpotKind.CraftSort)
        {
            Focus = slotLeft;
            return;
        }
        if (Focus.Kind == SpotKind.Slot) slotLeft = Focus;
        Focus = Layout.Listed.Length == 0 ? new Spot(SpotKind.CraftSort, (int)Sort) : Spot.Recipe(LastRecipe);
    }

    // The slot of the bag the focus was on when the right shoulder took it to the recipes.
    Spot slotLeft = Spot.Slot(0);

    // The layout as it now should be: one made for the bag while it is open.
    void Relayout()
    {
        if (!Layout.IsFor(Layout.Width, Layout.Height, SizeSetting, Crafting, Wide, MoreHearts)) Layout = Made(Layout.Width, Layout.Height);
    }

    // A layout for a window of this size as things are open, its recipes scrolled as the last one's were.
    Layout Made(int width, int height)
    {
        Layout made = Layout.For(width, height, SizeSetting, Crafting, Wide, MoreHearts);
        (made.AsList, made.SortsShown) = (RecipesAsList, Layout.SortsShown);
        if (made.Listed.Length != Layout.Listed.Length || !made.Listed.SequenceEqual(Layout.Listed)) made.List(Layout.Listed);
        (made.RecipeTop, made.PromisesShown, made.FriendShown, made.HeartsShown, made.BossesShown) = (Layout.RecipeTop, Layout.PromisesShown, Layout.FriendShown, Layout.HeartsShown, Layout.BossesShown);
        made.ChestRoom = Layout.ChestRoom;
        made.ChestTop = Layout.ChestTop;
        (made.TakesLogo, made.PicksLogo) = (Layout.TakesLogo, Layout.PicksLogo);
        return made;
    }
}
