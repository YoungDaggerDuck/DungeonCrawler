// Crafting (decision 0036): making things from what the bag holds, by the table of recipes (Game.Content's
// Recipes). A recipe made by hand is made anywhere; one made at a station needs a tile of that kind standing
// within reach of the player (Within). Which stations are near is worked out when it is asked, from the
// tiles: nothing about it is kept, saved or hashed.
//
// Making is an order (Order.Craft), carried out at the start of the next tick, before the player moves, so
// that what a click makes is decided by the simulation's own steps, and the interface's preview (Orders.Preview)
// shows the bag as the making will leave it. It takes what the recipe needs from the slots (the lifted stack is
// left alone), the bag's rows before the hotbar, and puts what is made into the bag as anything picked up goes
// in; what finds no room is laid at the player's feet, and the player is told. It never takes what is worn
// (the gear slots, Bag.FirstGear on). Each making trains crafting (Skills), given once the tick's orders are
// done (Settle), whose level lets a station stand a little farther off; it shuts no recipe away.
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Crafting(GameSession s)
{
    /// <summary>How near a station must stand for what is made at it, at crafting's first level: from the player's middle to the station's, in tiles. Each level of crafting adds to it (Skills).</summary>
    public const double Within = 4;

    /// <summary>
    /// True if a tile of the named kind stands within reach of the player, or always for "" (by hand). The
    /// tiles are looked at in a fixed order, so the answer is the same however often it is asked.
    /// </summary>
    public bool StationNear(string station)
    {
        if (station.Length == 0) return true;
        return Tiles.Named(station) is { } kind && Nearest(kind) != null;
    }

    /// <summary>
    /// The nearest tile within reach that holds a station some recipe is made at, or nothing: for the view,
    /// which shows it beside the player while the crafting window is open. Ties go to the first in a fixed order.
    /// </summary>
    public (int X, int Y)? NearestStation()
    {
        (int X, int Y)? best = null;
        double bestGap = double.MaxValue;
        foreach (TileKind kind in stations)
        {
            if (Nearest(kind) is not { } at) continue;
            double dx = (at.X + 0.5) * World.TS - s.Player.Body.X, dy = (at.Y + 0.5) * World.TS - s.Player.Body.Y;
            if (dx * dx + dy * dy < bestGap) (best, bestGap) = (at, dx * dx + dy * dy);
        }
        return best;
    }

    // Every kind of tile some recipe is made at, in the order of the table.
    static readonly TileKind[] stations = [.. Recipes.All.Where(r => !r.ByHand).Select(r => Tiles.Named(r.Station)!).Distinct()];

    // The nearest tile of a kind, at rest or at work (TileKind.Works), within reach of the player's middle, or nothing; the first of the nearest, row by row.
    (int X, int Y)? Nearest(TileKind kind)
    {
        double px = s.Player.Body.X, py = s.Player.Body.Y, reach = Within * World.TS * s.Player.Times(Skill.Crafting);
        int tx0 = (int)Math.Floor((px - reach) / World.TS), tx1 = (int)Math.Floor((px + reach) / World.TS);
        int ty0 = (int)Math.Floor((py - reach) / World.TS), ty1 = (int)Math.Floor((py + reach) / World.TS);
        (int X, int Y)? best = null;
        double bestGap = reach * reach;
        for (int ty = ty0; ty <= ty1; ty++)
        {
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (s.World.GetTile(kind.Layer, tx, ty) is var there && there != kind.Id && (there == Tiles.None || Tiles.AtRestOf[there] != kind.Id)) continue;
                double dx = (tx + 0.5) * World.TS - px, dy = (ty + 0.5) * World.TS - py;
                if (dx * dx + dy * dy <= bestGap && (best == null || dx * dx + dy * dy < bestGap)) (best, bestGap) = ((tx, ty), dx * dx + dy * dy);
            }
        }
        return best;
    }

    /// <summary>True for a recipe that everybody knows, and for one that somebody has written down for the player (decision 0158).</summary>
    public bool Known(RecipeKind recipe) => recipe.Learnt is not { } from || s.Errands[from.Line].Past(from.Errand);

    /// <summary>
    /// Why a recipe cannot be made once from a bag now, as a sentence for the player, or nothing if it can:
    /// the station is not near, or there is too little of something in the slots.
    /// </summary>
    public string? Refusal(RecipeKind recipe, Bag bag)
    {
        if (!Known(recipe)) return $"{Folks.Of(ErrandLines.Named(recipe.Learnt!.Value.Line)!.Who).Name} knows how. You do not, yet.";
        if (!StationNear(recipe.Station)) return $"Needs {Article(Tiles.Named(recipe.Station)?.Title ?? recipe.Station)} near.";
        foreach ((string name, int count) in recipe.Needs)
        {
            ItemKind need = Items.Named(name)!;
            int missing = count - bag.CountInSlots(need.Id);
            if (missing > 0) return $"Needs {missing} more {need.TitleFor(missing).ToLowerInvariant()}.";
        }
        return null;
    }

    /// <summary>
    /// Gives the player the crafting experience of the makings carried out since it was last called: once the
    /// orders of a tick are done (Orders), so that every making of a tick sees the one reach, as the preview
    /// does (a level of crafting lets a station be farther off).
    /// </summary>
    public void Settle()
    {
        if (made == 0) return;
        int amount = made * Skills.CraftExperience;
        made = 0;
        s.Player.Train(Skill.Crafting, amount);
    }

    // Things made by orders of this tick, not yet counted as experience (Settle). None between ticks.
    int made;

    /// <summary>How many times over a recipe could be made from a bag now, up to `most`.</summary>
    public int CanMake(RecipeKind recipe, Bag bag, int most)
    {
        if (most <= 0 || !Known(recipe) || !StationNear(recipe.Station)) return 0;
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
        this.made += made;
        double x = s.Player.Body.X, y = s.Player.Body.Y;
        s.Note(new Note(NoteKind.Made, Item: makes.Id, Count: recipe.Count * made));
        s.Sounds.At(PutToWork(recipe.Station), x, y);
        if (left > 0)
        {
            s.Drops.Spawn(makes.Id, left, x, y);
            s.Note(new Note(NoteKind.NoRoom, Item: makes.Id, Count: left));
        }
    }

    // A station that shows its work goes to it: its tile is the kind it is at work, which time turns back, or if it is already, its time begins again (decision 0189). It gives back what making there sounds like.
    string PutToWork(string station)
    {
        if (station.Length == 0 || Tiles.Named(station) is not { } kind || Tiles.AtWorkOf[kind.Id] is not (> 0 and var works) || Nearest(kind) is not { } at) return Cues.Craft;
        if (s.World.GetTile(kind.Layer, at.X, at.Y) == works) s.Growth.Again(kind.Layer, at.X, at.Y);
        else s.World.SetTile(kind.Layer, at.X, at.Y, works);
        return kind.Fire || Tiles.IsFire[works] ? Cues.Melts : Cues.Beaten;
    }

    /// <summary>The station a tile is, at rest or at work, by name, if anything is made at it; nothing for any other.</summary>
    public static string? StationOf(ushort tile)
    {
        TileKind kind = Tiles.Of(Tiles.AtRestOf[tile] != Tiles.None ? Tiles.AtRestOf[tile] : tile);
        return tile != Tiles.None && Array.IndexOf(stations, kind) >= 0 ? kind.Name : null;
    }

    /// <summary>"a workbench", "an anvil": the title of a station in a sentence, in small letters.</summary>
    public static string Article(string title)
    {
        string lower = title.ToLowerInvariant();
        return (lower.Length > 0 && "aeiou".Contains(lower[0]) ? "an " : "a ") + lower;
    }
}
