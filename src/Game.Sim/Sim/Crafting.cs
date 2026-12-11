// Crafting (decision 0036): making things from what the bag holds, by the table of recipes (Game.Content's
// Recipes). A recipe made by hand is made anywhere; one made at a station needs a tile of that kind standing
// within reach of the player (Within). Which stations are near is worked out when it is asked, from the
// tiles: nothing about it is kept, saved or hashed.
//
// Making is an order (Order.Craft), carried out at the start of the next tick, before the player moves, so
// that what a click makes is decided by the simulation's own steps, and the interface's preview (Orders.Preview)
// shows the bag as the making will leave it. It takes what the recipe needs from the slots (the lifted stack is
// left alone), the bag's rows before the hotbar, and puts what is made into the bag as anything picked up goes
// in; what finds no room is laid at the player's feet, and the player is told.
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Crafting(GameSession s)
{
    /// <summary>How near a station must stand for what is made at it: from the player's middle to the station's, in tiles.</summary>
    public const double Within = 4;

    /// <summary>
    /// True if a tile of the named kind stands within reach of the player, or always for "" (by hand). The
    /// tiles are looked at in a fixed order, so the answer is the same however often it is asked.
    /// </summary>
    public bool StationNear(string station)
    {
        if (station.Length == 0) return true;
        if (Tiles.Named(station) is not { } kind) return false;
        double px = s.Player.Body.X, py = s.Player.Body.Y, reach = Within * World.TS;
        int tx0 = (int)Math.Floor((px - reach) / World.TS), tx1 = (int)Math.Floor((px + reach) / World.TS);
        int ty0 = (int)Math.Floor((py - reach) / World.TS), ty1 = (int)Math.Floor((py + reach) / World.TS);
        for (int ty = ty0; ty <= ty1; ty++)
        {
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (s.World.GetTile(kind.Layer, tx, ty) != kind.Id) continue;
                double dx = (tx + 0.5) * World.TS - px, dy = (ty + 0.5) * World.TS - py;
                if (dx * dx + dy * dy <= reach * reach) return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Why a recipe cannot be made once from a bag now, as a sentence for the player, or nothing if it can:
    /// the station is not near, or there is too little of something in the slots.
    /// </summary>
    public string? Refusal(RecipeKind recipe, Bag bag)
    {
        if (!StationNear(recipe.Station)) return $"Needs {Article(Tiles.Named(recipe.Station)?.Title ?? recipe.Station)} near.";
        foreach ((string name, int count) in recipe.Needs)
        {
            ItemKind need = Items.Named(name)!;
            int missing = count - bag.CountInSlots(need.Id);
            if (missing > 0) return $"Needs {missing} more {need.TitleFor(missing).ToLowerInvariant()}.";
        }
        return null;
    }

    /// <summary>How many times over a recipe could be made from a bag now, up to `most`.</summary>
    public int CanMake(RecipeKind recipe, Bag bag, int most)
    {
        if (most <= 0 || !StationNear(recipe.Station)) return 0;
        int times = most;
        foreach ((string name, int count) in recipe.Needs)
            times = Math.Min(times, bag.CountInSlots(Items.Named(name)!.Id) / Math.Max(1, count));
        return times;
    }

    /// <summary>
    /// Makes a recipe, `times` over or as many times as it can be, in a bag: the player's, as an order is
    /// carried out (real), or a copy of it, for the preview, where nothing is said and what finds no room
    /// simply leaves the copy. A recipe there is not, or a number of times under one, makes nothing.
    /// </summary>
    public void MakeInto(Bag bag, int recipeId, int times, bool real)
    {
        if (recipeId < 0 || recipeId >= Recipes.Count || times < 1) return;
        RecipeKind recipe = Recipes.Of(recipeId);
        ItemKind makes = Items.Named(recipe.Makes)!;
        int made = CanMake(recipe, bag, times);
        if (made == 0)
        {
            if (real) s.Note(new Note(NoteKind.CannotMake, Refusal(recipe, bag) ?? "That cannot be made now.", makes.Id));
            return;
        }
        foreach ((string name, int count) in recipe.Needs) bag.TakeOut(Items.Named(name)!.Id, count * made, s.Player.Slot);
        int left = bag.Add(makes.Id, recipe.Count * made);
        if (!real) return;
        double x = s.Player.Body.X, y = s.Player.Body.Y;
        s.Note(new Note(NoteKind.Made, Item: makes.Id, Count: recipe.Count * made));
        s.Sound("craft", x, y);
        if (left > 0)
        {
            s.Drops.Spawn(makes.Id, left, x, y);
            s.Note(new Note(NoteKind.NoRoom, Item: makes.Id, Count: left));
        }
    }

    /// <summary>"a workbench", "an anvil": the title of a station in a sentence, in small letters.</summary>
    public static string Article(string title)
    {
        string lower = title.ToLowerInvariant();
        return (lower.Length > 0 && "aeiou".Contains(lower[0]) ? "an " : "a ") + lower;
    }
}
