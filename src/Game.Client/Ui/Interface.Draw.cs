// The interface drawn (Interface.cs is the hub), over the world and after it (engine guide §5.6, the marks and
// interface passes), on either painter: the screen's renderer, or a picture on the CPU for tests and the art
// lab. Everything is placed from the layout and drawn by its view, at the interface's scale. No part of it is
// lit by the world's light.
//
// A place /find found is marked in the world first, blinking, where its tile is drawn. Then the health bar;
// the hotbar and the name of what is held, or, open, the bag; the notes; the notices; the chat; a stack lifted,
// at the pointer or at the gamepad's focus; the focus's corners; and over everything, paused, the menu.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Game.Ui;

public sealed partial class Interface
{
    /// <summary>
    /// Draws the interface. `view` places a mark found in the world; `pointer`, when given, is where the
    /// pointer is drawn into the picture (for screenshots: the system's own cursor is not in the picture).
    /// </summary>
    public void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Notices notices, View view, (int X, int Y) mouse, bool drawPointer = false)
    {
        if (session == null) return;
        Layout layout = Layout;
        int s = layout.Scale;
        Bag bag = ShownBag();
        Player player = session.Player;
        bool bagOpen = Open.HasFlag(Open.Bag);

        if (Marked is { } place && (Clock % 0.75) < 0.5) MarkTile(painter, view, place.X, place.Y);
        VitalsView.Draw(painter, art, layout, player);
        if (bagOpen) BagView.Draw(painter, lettering, art, layout, bag, player, player.Slot, PadLast ? Spot.World : Hover, SkillsPage);
        else HotbarView.Draw(painter, lettering, art, layout, bag, player.Slot, Hover, HeldName, Math.Clamp(HeldFor / 0.5, 0, 1));
        if (!NotesHidden) NotesView.Draw(painter, lettering, layout, Notes);
        NoticeView.Draw(painter, lettering, layout, notices, layout.NoticeBottom(Open));
        // The chat's last lines show while it is shut only when no window is open over where they would be.
        if (Chat.IsOpen || !bagOpen) ChatView.Draw(painter, lettering, layout, Chat, Clock);

        if (bagOpen && !bag.Lifted.IsEmpty)
        {
            // The lifted stack hangs just below and right of the pointer's point, where the arrow does not hide
            // its count; or at the top right of the slot the gamepad's focus is on.
            Rect at = PadLast && Focus.Kind == SpotKind.Slot
                ? layout.Slots[Focus.Index].Offset(Layout.SlotSize / 2 * s, -Layout.SlotSize / 2 * s)
                : new Rect(mouse.X + 3 * s, mouse.Y + 3 * s, Layout.SlotSize * s, Layout.SlotSize * s);
            SlotView.Icon(painter, art, layout, bag.Lifted.Item, at);
            SlotView.Count(painter, lettering, layout, bag.Lifted, at);
        }
        // The name of what is in the slot pointed at, or focused, beside it: the inventory has no title to say it in.
        Spot named = PadLast ? Focus : Hover;
        if (bagOpen && bag.Lifted.IsEmpty && named.Kind == SpotKind.Slot && !bag[named.Index].IsEmpty)
        {
            string name = Game.Content.Items.Of(bag[named.Index].Item).Title;
            Rect slot = layout.Slots[named.Index];
            double x = PadLast ? slot.X : mouse.X + 10 * s, baseline = PadLast ? slot.Y - 3 * s : mouse.Y + 18 * s;
            x = Math.Min(x, layout.Width - lettering.Measure(name, s) - 2 * s);
            lettering.Write(painter, name, x, baseline, s, InterfaceArt.Letters);
        }
        if (bagOpen && PadLast && Focus.Kind == SpotKind.Slot)
        {
            Rect slot = layout.Slots[Focus.Index];
            painter.DrawImage(art.Interface(InterfacePicture.Focus), slot.X - 2 * s, slot.Y - 2 * s, InterfaceArt.FocusSide * s, InterfaceArt.FocusSide * s);
        }
        if (Paused) PauseView.Draw(painter, lettering, art, layout, Hover, Focus, PadLast);
        if (drawPointer && !PadLast)
        {
            PixelCanvas arrow = art.Interface(InterfacePicture.Pointer);
            painter.DrawImage(arrow, mouse.X, mouse.Y, arrow.Width * s, arrow.Height * s);
        }
    }

    /// <summary>True while the notes column would lie under an open window: then it waits.</summary>
    public bool NotesHidden => Layout.NotesWait(Open);

    // A tile found, marked by four warm corners where it is drawn in the world, at the world's scale.
    static void MarkTile(IPainter painter, View view, int tx, int ty)
    {
        int S = view.S;
        var at = new Rect(view.TileX(tx), view.TileY(ty), World.TS * S, World.TS * S);
        PauseView.Corners(painter, at, S);
    }
}
