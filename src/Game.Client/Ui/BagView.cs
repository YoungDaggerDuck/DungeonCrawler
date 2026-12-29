// The open bag (Layout.Bag.cs): the inventory, a panel with no title round the hotbar's row and the three rows
// above it; and over it the page, with its two tabs, showing the gear slots or the skills. An empty gear slot
// shows the faint shape of what goes in it. Its slots are drawn as the hotbar's are (SlotView.cs).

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

    /// <summary>What the button beside them says, and what it does (decision 0208).</summary>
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
        SlotView.Draw(painter, lettering, art, layout, bag, Bag.FirstGear, Bag.AllSlots, -1, hover);
        for (int g = Bag.FirstGear; g < Bag.AllSlots; g++)
        {
            if (!bag[g].IsEmpty) continue;
            PixelCanvas shape = art.Interface(ShapeOf(Bag.WearOf(g)));
            Rect at = layout.Slots[g];
            painter.DrawImage(shape, at.X + (Layout.SlotSize - shape.Width) / 2 * s, at.Y + (Layout.SlotSize - shape.Height) / 2 * s, shape.Width * s, shape.Height * s);
        }
    }

    /// <summary>The inventory alone, without the page over it: the hotbar's row and the three over it.</summary>
    public static void Inventory(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, int held, Spot hover)
    {
        Panel(painter, layout.BagPanel, layout.Scale);
        Rect divider = layout.BagDivider;
        painter.FillRect(divider.X, divider.Y, divider.W, divider.H, InterfaceArt.PanelShade);
        SlotView.Draw(painter, lettering, art, layout, bag, 0, Bag.Slots, held, hover);
    }

    /// <summary>The faint shape an empty gear slot shows, of what it takes.</summary>
    public static InterfacePicture ShapeOf(Wear wear) => wear switch
    {
        Wear.Head => InterfacePicture.ShapeHead,
        Wear.Body => InterfacePicture.ShapeBody,
        Wear.Legs => InterfacePicture.ShapeLegs,
        Wear.Trinket => InterfacePicture.ShapeTrinket,
        Wear.Ring => InterfacePicture.ShapeRing,
        _ => InterfacePicture.ShapeEnchantment,
    };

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
