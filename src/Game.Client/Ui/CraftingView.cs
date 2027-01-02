// Crafting beside the bag (Layout.Crafting.cs, Interface.Crafting.cs; decisions 0250 and 0251): one frame of oak, with small tabs at its head that sort the recipes (or the name of the station the bag was opened at) and the button that turns them into a list and back. The recipes are those that can be made where the
// player stands: a well each with what it makes, how many if more than one, and a veil over those that cannot be made now, the one pointed at lighter; or a line for each, with its name and under it, small, what it needs, green what there is enough of and in the warning's colour what there is not. A bar
// beside them has the part shown lit. A click makes one: so there are no buttons.
//
// Beside the recipe pointed at, or under the gamepad's focus, stands its card (Card): what it is good for, all it needs, a line each, with how many of it there are, and how it is made. What can be made is asked of the session's crafting against the bag as it is shown, so it answers at once to a
// click.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class CraftingView
{
    /// <summary>What the last line of a recipe's card says, to whoever has the mouse in hand, and to whoever has the gamepad.</summary>
    public const string ByMouse = "Click for 1, shift for 5", ByPad = "A for 1, X for 5";

    /// <summary>What is said where nothing of the sort shown can be made here.</summary>
    const string None = "Nothing of it here";

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Crafting crafting, Bag bag, Spot hover, Spot focus, bool padLast, string title, RecipeSort sort)
    {
        int s = layout.Scale;
        BagView.Frame(painter, art, layout.RecipesPanel, s);
        if (layout.SortsShown)
            for (int i = 0; i < layout.Sorts.Length; i++)
            {
                Rect at = layout.Sorts[i];
                bool shown = (int)sort == i;
                BagView.Plate(painter, at, s, lit: shown || hover == new Spot(SpotKind.CraftSort, i));
                PixelCanvas sign = art.Interface(RecipeSorts.Pictures[i]);
                painter.Alpha = shown ? 1 : 0.5;
                painter.DrawImage(sign, at.X + (Layout.SortWide - sign.Width) / 2 * s, at.Y + (Layout.CraftHead - sign.Height) / 2 * s, sign.Width * s, sign.Height * s);
                painter.Alpha = 1;
            }
        else lettering.Write(painter, title, layout.CraftTitle.X + s, layout.CraftTitle.Bottom - 4 * s, s, InterfaceArt.Letters);
        BagView.Plate(painter, layout.CraftFold, s, lit: hover.Kind == SpotKind.CraftFold);
        PixelCanvas fold = art.Interface(layout.AsList ? InterfacePicture.Wells : InterfacePicture.Lines);
        painter.DrawImage(fold, layout.CraftFold.X + (Layout.FoldWide - fold.Width) / 2 * s, layout.CraftFold.Y + (Layout.CraftHead - fold.Height) / 2 * s, fold.Width * s, fold.Height * s);
        if (layout.Listed.Length == 0) lettering.Write(painter, None, layout.CraftTitle.X + s, layout.RecipeBar.Y + 10 * s, s, InterfaceArt.Dim);

        if (layout.AsList) Lines(painter, lettering, art, layout, crafting, bag, hover);
        else Wells(painter, lettering, art, layout, crafting, bag, hover);

        // The bar beside the rows, when some are not shown: its trough, and the part shown.
        if (layout.RecipeRows < layout.RecipeRowCount)
        {
            Rect bar = layout.RecipeBar, lit = layout.RecipeBarShown;
            painter.FillRect(bar.X, bar.Y, bar.W, bar.H, Palette.Wood[0]);
            painter.FillRect(lit.X, Math.Round(lit.Y / s) * s, lit.W, Math.Round(lit.H / s) * s, Palette.Wood[4]);
        }
        if (padLast && (focus.Kind is SpotKind.CraftFold or SpotKind.CraftSort || focus.Kind == SpotKind.Recipe && layout.RecipeShown(focus.Index))) PauseView.Corners(painter, layout.RectOf(focus), s);
    }

    // The recipes in wells: the wells, then what they make, then counts, then the veil over what cannot be made now.
    static void Wells(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Crafting crafting, Bag bag, Spot hover)
    {
        int s = layout.Scale;
        PixelCanvas well = art.Interface(InterfacePicture.Well), hoverWell = art.Interface(InterfacePicture.HoverWell);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (layout.RecipeShown(i)) painter.DrawImage(hover == Spot.Recipe(i) ? hoverWell : well, layout.RecipeWells[i].X, layout.RecipeWells[i].Y, layout.RecipeWells[i].W, layout.RecipeWells[i].H);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (layout.RecipeShown(i)) SlotView.Icon(painter, art, layout, Made(Recipes.Of(i)), layout.RecipeWells[i]);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (layout.RecipeShown(i) && Recipes.Of(i).Count > 1) SlotView.Count(painter, lettering, layout, new ItemStack(Made(Recipes.Of(i)), Recipes.Of(i).Count), layout.RecipeWells[i]);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (layout.RecipeShown(i) && crafting.CanMake(Recipes.Of(i), bag, 1) == 0) Veil(painter, layout.RecipeWells[i], s);
    }

    // The recipes as a list: a line each, what it makes at its head, its name beside that, and under the name what it needs.
    static void Lines(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Crafting crafting, Bag bag, Spot hover)
    {
        int s = layout.Scale;
        foreach (int i in layout.Listed)
        {
            if (!layout.RecipeShown(i)) continue;
            Rect at = layout.RecipeWells[i];
            RecipeKind recipe = Recipes.Of(i);
            bool can = crafting.CanMake(recipe, bag, 1) > 0;
            painter.FillRect(at.X, at.Y, at.W, at.H, hover == Spot.Recipe(i) ? OakArt.RowLit : can ? OakArt.Row : OakArt.RowDim);
            PixelCanvas icon = art.Item(Made(recipe));
            painter.Alpha = can ? 1 : 0.4;
            painter.DrawImage(icon, at.X + (2 + (16 - icon.Width) / 2) * s, at.Y + (2 + (16 - icon.Height) / 2) * s, icon.Width * s, icon.Height * s);
            painter.Alpha = 1;
            double x = at.X + TextFrom * s;
            // (A name too long for its line is cut off at the end of it: the card has all of it.)
            painter.Save();
            painter.ClipRect(x - s, at.Y, at.Right - x, at.H);
            lettering.Write(painter, Said(recipe), x, at.Y + 9 * s, s, can ? InterfaceArt.Letters : InterfaceArt.Dim);
            painter.Restore();
            for (int k = 0; k < recipe.Needs.Length; k++)
            {
                ItemKind need = Items.Named(recipe.Needs[k].Item)!;
                int takes = Crafting.Takes(bag, recipe, k);
                string count = Figures.Of(takes);
                PixelCanvas small = art.SmallItem(need.Id);
                painter.DrawImage(small, x + (8 - small.Width) / 2 * s, at.Bottom - (1 + small.Height) * s, small.Width * s, small.Height * s);
                x += 9 * s;
                lettering.Write(painter, count, x, at.Bottom - 2 * s, s, crafting.Has(bag, need.Id) >= takes ? Plenty : InterfaceArt.Warning);
                x += lettering.Measure(count, s) + 4 * s;
            }
        }
    }

    // In art pixels: how far into its line a recipe's name begins.
    const int TextFrom = 21;

    /// <summary>
    /// The card of a recipe, beside the panel and level with it: what it makes, what that is good for, and all it needs, a line each: how many, of what, and how many there are, those in chests nearby too.
    /// </summary>
    public static void Card(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Crafting crafting, Bag bag, int index, bool padLast)
    {
        int s = layout.Scale;
        RecipeKind recipe = Recipes.Of(index);
        string name = Said(recipe), says = Items.Of(Made(recipe)).Says, where = crafting.Known(recipe) ? "" : askedOf[index];
        const int row = 17;
        string how = padLast ? ByPad : ByMouse;
        double wide = Math.Max(Math.Max(lettering.Measure(name, s), lettering.Measure(how, s)), Math.Max(lettering.Measure(says, s), lettering.Measure(where, s)));
        for (int k = 0; k < recipe.Needs.Length; k++)
        {
            (string Item, int Count) need = (recipe.Needs[k].Item, Crafting.Takes(bag, recipe, k));
            wide = Math.Max(wide, 18 * s + lettering.Measure(NeededAs(need), s) + 10 * s + lettering.Measure(Figures.Of(crafting.Has(bag, Items.Named(need.Item)!.Id)), s));
        }
        wide += 10 * s;
        double high = (6 + Layout.Line + (says.Length > 0 ? Layout.Line : 0) + (where.Length > 0 ? Layout.Line : 0) + row * recipe.Needs.Length + Layout.Line + 1) * s;
        Rect of = layout.RecipeWells[index];
        var card = new Rect(Math.Min(layout.RecipesPanel.Right + 3 * s, layout.Width - wide - 2 * s), Math.Clamp(of.Y - 3 * s, 2 * s, Math.Max(2 * s, layout.Height - high - 2 * s)), wide, high);
        BagView.Card(painter, card, s);
        double x = card.X + 5 * s, y = card.Y + (Layout.Line + 1) * s;
        lettering.Write(painter, name, x, y, s, InterfaceArt.Letters);
        foreach (string line in (ReadOnlySpan<string>)[says, where])
        {
            if (line.Length == 0) continue;
            y += Layout.Line * s;
            lettering.Write(painter, line, x, y, s, ReferenceEquals(line, where) ? InterfaceArt.Warning : InterfaceArt.Answer);
        }
        y += 3 * s;
        for (int k = 0; k < recipe.Needs.Length; k++)
        {
            (string Item, int Count) need = (recipe.Needs[k].Item, Crafting.Takes(bag, recipe, k));
            ItemKind kind = Items.Named(need.Item)!;
            int has = crafting.Has(bag, kind.Id);
            bool enough = has >= need.Count;
            PixelCanvas icon = art.Item(kind.Id);
            painter.DrawImage(icon, x + (16 - icon.Width) / 2 * s, y + (16 - icon.Height) / 2 * s, icon.Width * s, icon.Height * s);
            // (A little chest where some of it comes out of those nearby: decision 0208.)
            if (enough && bag.CountInSlots(kind.Id) < need.Count) painter.DrawImage(art.Interface(InterfacePicture.FromChest), x - 2 * s, y + s, InterfaceArt.FromChestWide * s, InterfaceArt.FromChestHigh * s);
            lettering.Write(painter, NeededAs(need), x + 19 * s, y + 12 * s, s, enough ? Plenty : InterfaceArt.Warning);
            string all = Figures.Of(has);
            lettering.Write(painter, all, card.Right - 5 * s - lettering.Measure(all, s), y + 12 * s, s, InterfaceArt.Dim);
            y += row * s;
        }
        lettering.Write(painter, how, x, y + (Layout.Line - 1) * s, s, InterfaceArt.Dim);
    }

    // "6 wood", "2 copper bars": what a recipe needs of a thing, in words, all of them made as the game starts: the window is drawn every frame, and makes nothing new.
    static string NeededAs((string Item, int Count) need) => needed[need];

    static readonly Dictionary<(string Item, int Count), string> needed = Recipes.All.SelectMany(static r => r.Needs).SelectMany(static n => new (string Item, int Count)[] { (n.Item, n.Count), (n.Item, n.Count - n.Count / 4) }).Distinct().ToDictionary(static n => n, static n => Items.Named(n.Item)!.Counted(n.Count));

    // Who is to be asked for a recipe that is not known yet, made once: the window is drawn every frame, and makes nothing new.
    static readonly string[] askedOf = [.. Recipes.All.Select(static r => r.Learnt is { } from ? $"{Folks.Of(ErrandLines.Named(from.Line)!.Who).Name} knows how" : "")];

    /// <summary>The colour of a count of what is needed when there is enough of it.</summary>
    public static Rgba Plenty => Palette.Leaf[4];

    /// <summary>What a recipe makes, in words: its title for one, "2 torches" for more. Made once for each recipe.</summary>
    public static string Said(RecipeKind recipe) => said[recipe.Id];

    static readonly string[] said = [.. Recipes.All.Select(r =>
    {
        ItemKind made = Items.Named(r.Makes)!;
        return r.Count == 1 ? made.Title : made.Counted(r.Count);
    })];

    static ushort Made(RecipeKind recipe) => Items.Named(recipe.Makes)!.Id;

    // The veil over what cannot be used now, inside its rim.
    static void Veil(IPainter painter, Rect at, int s) => painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, InterfaceArt.Veil);
}
