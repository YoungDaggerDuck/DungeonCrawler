// The open bag (Layout.Bag.cs): the inventory, a panel with no title round the hotbar's row and the three rows
// above it; to its right the slots for arrows and bullets and those for coins; and over those the page, with its two tabs, showing the gear slots or the skills. An empty gear slot
// shows the faint shape of what goes in it, and so do those for arrows and coins. All of them are drawn as the hotbar's are (SlotView.cs). (Crafting, to its left, is CraftingView.cs.)

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class BagView
{
    /// <summary>The tabs' words, in the order of the layout's tabs.</summary>
    public static readonly string[] TabWords = ["Gear", "Skills"];

    /// <summary>What the button over the bag says, and what it does (decision 0208).</summary>
    public const string PutAwayWords = "Put away", PutAwaySays = "Q: into chests near that hold the same";

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, Player player, int held, Spot hover, bool skills)
    {
        int s = layout.Scale;
        Inventory(painter, lettering, art, layout, bag, held, hover);
        Panel(painter, layout.PagePanel, s);
        for (int t = 0; t < layout.Tabs.Length; t++)
        {
            Rect tab = layout.Tabs[t];
            bool shown = (t == 1) == skills;
            PauseView.Button(painter, tab, s, lit: shown || hover == new Spot(SpotKind.Tab, t));
            lettering.Write(painter, TabWords[t], tab.CenterX - lettering.Measure(TabWords[t], s) / 2, tab.Bottom - 3 * s, s, shown ? InterfaceArt.Letters : InterfaceArt.Dim);
        }
        if (layout.ChestsNear)
        {
            bool lit = hover.Kind == SpotKind.PutAway;
            PauseView.Button(painter, layout.PutAway, s, lit);
            lettering.Write(painter, PutAwayWords, layout.PutAway.CenterX - lettering.Measure(PutAwayWords, s) / 2, layout.PutAway.Bottom - 3 * s, s, lit ? InterfaceArt.Letters : InterfaceArt.Answer);
        }
        if (skills)
        {
            SkillsView.Draw(painter, lettering, layout, player);
            return;
        }
        SlotView.Draw(painter, lettering, art, layout, bag, Bag.FirstGear, Bag.PastGear, -1, hover);
        for (int g = Bag.FirstGear; g < Bag.PastGear; g++)
            if (bag[g].IsEmpty) Shape(painter, art, layout, g, ShapeOf(Bag.WearOf(g)));
        // How much armour all of it is, in a shield, in the one place no slot takes.
        PixelCanvas shield = art.Interface(InterfacePicture.Shield);
        Rect sum = layout.ArmourSum;
        double left = sum.X + (Layout.SlotSize - shield.Width) / 2 * s, top = sum.Y + (Layout.SlotSize - shield.Height) / 2 * s;
        painter.DrawImage(shield, left, top, shield.Width * s, shield.Height * s);
        string armour = Figures.Of(bag.Armour);
        lettering.Write(painter, armour, Math.Round((left + shield.Width * s / 2.0 - lettering.Measure(armour, s) / 2) / s) * s, top + 12 * s, s, InterfaceArt.Letters);
    }

    /// <summary>The inventory alone, without the page: the hotbar's row and the three over it, and those for arrows and coins beside them.</summary>
    public static void Inventory(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, int held, Spot hover)
    {
        int s = layout.Scale;
        Panel(painter, layout.BagPanel, s);
        Rect divider = layout.BagDivider;
        painter.FillRect(divider.X, divider.Y, divider.W, divider.H, InterfaceArt.PanelShade);
        SlotView.Draw(painter, lettering, art, layout, bag, 0, Bag.Slots, held, hover);

        Panel(painter, layout.SmallPanel, s);
        Name(painter, lettering, LoadsWord, layout.LoadsName, s);
        Name(painter, lettering, CoinsWord, layout.CoinsName, s);
        SlotView.Draw(painter, lettering, art, layout, bag, Bag.FirstLoad, Bag.AllSlots, -1, hover);
        for (int i = Bag.FirstLoad; i < Bag.AllSlots; i++)
            if (bag[i].IsEmpty) Shape(painter, art, layout, i, Bag.IsCoin(i) ? InterfacePicture.ShapeCoin : InterfacePicture.ShapeLoad);
    }

    static void Shape(IPainter painter, ArtLibrary art, Layout layout, int slot, InterfacePicture which)
    {
        int s = layout.Scale;
        PixelCanvas shape = art.Interface(which);
        Rect at = layout.Slots[slot];
        int side = (int)Math.Round(at.W / s);
        painter.DrawImage(shape, at.X + (side - shape.Width) / 2 * s, at.Y + (side - shape.Height) / 2 * s, shape.Width * s, shape.Height * s);
    }

    /// <summary>What is written over the smaller slots.</summary>
    public const string LoadsWord = "Ammo", CoinsWord = "Coins";

    // A name over a few slots, in small letters, over the middle of them.
    static void Name(IPainter painter, Lettering lettering, string word, Rect at, int s)
    {
        int small = SlotView.Small(s);
        lettering.Write(painter, word, at.CenterX - lettering.Measure(word, small) / 2, at.Y + 6 * s, small, InterfaceArt.Answer);
    }

    /// <summary>What an empty slot of those that take only some things is for, in words; nothing for one that takes anything.</summary>
    public static string NameOf(int slot) => Bag.IsCoin(slot) ? "Coins" : Bag.IsLoad(slot) ? "Arrows and bullets" : Bag.WearOf(slot) switch
    {
        Wear.Head => "Head", Wear.Body => "Body", Wear.Legs => "Legs", Wear.Trinket => "Accessory", Wear.Ring => "Ring", Wear.Artifact => "Artifact", _ => "",
    };

    /// <summary>The faint shape an empty gear slot shows, of what it takes.</summary>
    public static InterfacePicture ShapeOf(Wear wear) => wear switch
    {
        Wear.Head => InterfacePicture.ShapeHead,
        Wear.Body => InterfacePicture.ShapeBody,
        Wear.Legs => InterfacePicture.ShapeLegs,
        Wear.Trinket => InterfacePicture.ShapeTrinket,
        Wear.Ring => InterfacePicture.ShapeRing,
        _ => InterfacePicture.ShapeArtifact,
    };

    /// <summary>The same for a card that lies over other panels for a moment: nothing of them is seen through it.</summary>
    public static void Card(IPainter painter, Rect at, int s)
    {
        painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, Palette.Stone[0]);
        Panel(painter, at, s);
    }

    /// <summary>A panel of any size: indigo, its rim lit along the top and left and in shade along the bottom and right, its corners cut.</summary>
    public static void Panel(IPainter painter, Rect at, int s)
    {
        painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, InterfaceArt.PanelFill);
        painter.FillRect(at.X + s, at.Y, at.W - 2 * s, s, InterfaceArt.PanelLight);
        painter.FillRect(at.X, at.Y + s, s, at.H - 2 * s, InterfaceArt.PanelLight);
        painter.FillRect(at.X + s, at.Bottom - s, at.W - 2 * s, s, InterfaceArt.PanelShade);
        painter.FillRect(at.Right - s, at.Y + s, s, at.H - 2 * s, InterfaceArt.PanelShade);
    }
}
