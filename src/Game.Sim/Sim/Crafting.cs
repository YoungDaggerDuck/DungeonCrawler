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
// (the gear slots, Bag.FirstGear on). What the bag has too little of is taken out of the chests nearby (decision 0208; Chests.Nearby.cs): they count as if they were carried. Each making trains crafting (Skills), given once the tick's orders are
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

    // Every kind of tile some recipe is made at, in the order of the table; and for each recipe the bit of its own, none for one made by hand.
    static readonly TileKind[] stations = [.. Recipes.All.Where(r => !r.ByHand).Select(r => Tiles.Named(r.Station)!).Distinct()];
    static readonly uint[] stationOf = [.. Recipes.All.Select(r => r.ByHand ? 0u : 1u << Array.IndexOf(stations, Tiles.Named(r.Station)!))];

    /// <summary>True for a tile one makes things at.</summary>
    public static bool IsStation(ushort tile) => Array.Exists(stations, k => k.Id == tile);

    /// <summary>Which stations stand within reach of the player: a bit for each (StationOf).</summary>
    public uint StationsNear()
    {
        uint near = 0;
        for (int i = 0; i < stations.Length; i++)
            if (Nearest(stations[i]) != null) near |= 1u << i;
        return near;
    }

    /// <summary>The bit of the station a recipe is made at; none for one made by hand.</summary>
    public static uint StationOf(RecipeKind recipe) => stationOf[recipe.Id];

    /// <summary>The bits of a station and of what works with it: a bellows and the furnace it blows on are one hearth (TileKind.Beside).</summary>
    public static uint StationsWith(string station)
    {
        uint all = 0;
        for (int i = 0; i < stations.Length; i++)
            if (stations[i].Name == station || stations[i].Beside == station || Tiles.Named(station)!.Beside == stations[i].Name) all |= 1u << i;
        return all;
    }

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
                if (kind.Beside.Length > 0 && Beside(kind, tx, ty) == null) continue;
                double dx = (tx + 0.5) * World.TS - px, dy = (ty + 0.5) * World.TS - py;
                if (dx * dx + dy * dy <= bestGap && (best == null || dx * dx + dy * dy < bestGap)) (best, bestGap) = ((tx, ty), dx * dx + dy * dy);
            }
        }
        return best;
    }

    // For a station that is of use beside another alone (TileKind.Beside): where that one stands, to its west, its east, its north or its south; nothing if it stands by none.
    (int X, int Y)? Beside(TileKind kind, int x, int y)
    {
        TileKind other = Tiles.Named(kind.Beside)!;
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-1, 0), (1, 0), (0, -1), (0, 1)])
            if (s.World.GetTile(other.Layer, x + dx, y + dy) is var there && (there == other.Id || there != Tiles.None && Tiles.AtRestOf[there] == other.Id)) return (x + dx, y + dy);
        return null;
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
        if (!StationNear(recipe.Station))
        {
            TileKind station = Tiles.Named(recipe.Station)!;
            return $"Needs {Article(station.Title)}{(station.Beside.Length > 0 ? " beside " + Article(Tiles.Named(station.Beside)!.Title) : "")} near.";
        }
        for (int k = 0; k < recipe.Needs.Length; k++)
        {
            (string name, int count) = (recipe.Needs[k].Item, Takes(bag, recipe, k));
            ItemKind need = Items.Named(name)!;
            int missing = count - Has(bag, need.Id);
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
        for (int k = 0; k < recipe.Needs.Length; k++)
            times = Math.Min(times, Has(bag, Items.Named(recipe.Needs[k].Item)!.Id) / Math.Max(1, Takes(bag, recipe, k)));
        return times;
    }

    /// <summary>How many of one of the things a recipe needs are taken for each making: as many as it says, and one bar in four less for whoever wears a smith's apron (Trick.Smiths, decision 0283).</summary>
    public static int Takes(Bag bag, RecipeKind recipe, int which)
    {
        (string name, int count) = recipe.Needs[which];
        return bag.Has(Trick.Smiths) && name.EndsWith("-bar", StringComparison.Ordinal) ? count - count / 4 : count;
    }

    /// <summary>How many of an item there are to make things of: what a bag's slots hold, and what lies in the chests nearby, less what makings foreseen in the bag will take of that.</summary>
    public int Has(Bag bag, ushort item) => bag.CountInSlots(item) + Math.Max(0, s.Chests.Stock(item) - bag.Owed(item));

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
        for (int k = 0; k < recipe.Needs.Length; k++)
        {
            (string name, int count) = (recipe.Needs[k].Item, Takes(bag, recipe, k));
            ushort item = Items.Named(name)!.Id;
            int more = count * made - bag.TakeOut(item, count * made, s.Player.Slot);
            if (more <= 0) continue;
            if (real) s.Chests.TakeOut(item, more);
            else bag.Owe(item, more);
        }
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

    // A station that shows its work goes to it: its tile is the kind it is at work, which time turns back, or if it is already, its time begins again (decision 0189); and so does the one it is of use beside (0203). It gives back what making there sounds like.
    string PutToWork(string station)
    {
        if (station.Length == 0 || Tiles.Named(station) is not { } kind) return Cues.Craft;
        if (kind.Id == Tiles.GemBench) return Cues.Jewelled;
        if (Tiles.AtWorkOf[kind.Id] is not > 0 || Nearest(kind) is not { } at) return Cues.Craft;
        bool fire = Works(kind, at);
        if (kind.Beside.Length > 0 && Beside(kind, at.X, at.Y) is { } by) fire |= Works(Tiles.Named(kind.Beside)!, by);
        return kind.Id == Tiles.Bellows ? Cues.Blown : fire ? Cues.Melts : Cues.Beaten;
    }

    // One station at a tile goes to work, or goes on; true if there is fire in it.
    bool Works(TileKind kind, (int X, int Y) at)
    {
        ushort works = Tiles.AtWorkOf[kind.Id];
        if (s.World.GetTile(kind.Layer, at.X, at.Y) == works) s.Growth.Again(kind.Layer, at.X, at.Y);
        else s.World.SetTile(kind.Layer, at.X, at.Y, works);
        return kind.Fire || Tiles.IsFire[works];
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
