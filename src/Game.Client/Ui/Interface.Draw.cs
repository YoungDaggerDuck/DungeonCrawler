// The interface drawn (Interface.cs is the hub), over the world and after it (engine guide §5.6, the marks and
// interface passes), on either painter: the screen's renderer, or a picture on the CPU for tests and the art
// lab. Everything is placed from the layout and drawn by its view, at the interface's scale. No part of it is
// lit by the world's light.
//
// First the hearts and the droplets; the notes; while a waking stone is awake, the three stones that bind it (BindingsView.cs); what was just given (GiftCardView.cs); the name of a place come into, and the notices; the chat's last
// lines while it is shut. Then a
// place /find found, blinking, where its tile is drawn (a wall's top TopRise up the screen): over the lines of
// the heads-up display, so that none hides it, but under any window; while paused it is not drawn, and its
// time does not run. Then the hotbar and the name of what is held, or, open, the bag; the chat open; a stack
// lifted, at the pointer or at the gamepad's focus; the name of what is pointed at; the focus's corners; and
// over everything, paused, the menu. The recipes (CraftingView.cs) are drawn with the bag, beside it.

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
        bool bagOpen = (Open & Open.Bag) != 0;
        art.Needle = Homeward(session);

        // Asleep, at the tavern or at home: the light goes, and comes back of a morning.
        double sleeps = session.Rest.Holds ? session.Rest.SleepsFor - (Rest.FallsAsleep - Tavern.FallsAsleep) : session.Tavern.State?.You.SleepsFor ?? -1;
        double dark = Math.Max(sleeps >= 0 ? Dark(sleeps) : 0, Fallen(session.Player));
        if (dark > 0) painter.FillRect(0, 0, layout.Width, layout.Height, Palette.Ink.WithAlpha((byte)(255 * dark)));

        // Behind the map nothing else of the interface is shown (Interface.Map.cs), but the pause menu over it.
        if (MapOpen)
        {
            map ??= new MapView(art);
            (book ??= new BookView(art)).Tabs(painter, lettering, layout, Page, PadLast ? null : mouse, before: true, flowers: Pages((int)BookPage.Flowers));
            if (Page == BookPage.Map) map.Draw(painter, lettering, layout, session, Pledges, MapAt, PadLast ? null : mouse, Rendering.Scene.LookOf(player), Clock);
            else book.Draw(painter, lettering, layout, session, Page, bookChosen, PadLast ? null : mouse, Clock);
            book.Tabs(painter, lettering, layout, Page, PadLast ? null : mouse, before: false, flowers: Pages((int)BookPage.Flowers));
            if (Paused) PauseView.Draw(painter, lettering, art, layout, Hover, Focus, PadLast, MusicLevel, SoundLevel);
            DrawPointer();
            return;
        }

        VitalsView.Draw(painter, art, layout, player);
        MealsView.Draw(painter, lettering, art, layout, player, Clock);
        if (!NotesHidden) NotesView.Draw(painter, lettering, layout, Notes, Open);
        if (layout.FriendShown && !layout.FriendWaits(Open)) FriendView.Draw(painter, lettering, art, layout, session, Clock);
        if (layout.PromisesShown > 0 && Layout.PromisesShow(Open)) PromisesView.Draw(painter, lettering, art, layout, session, Pledges[..layout.PromisesShown]);
        double noticeBottom = layout.NoticeBottom(Open);
        PlaceNameView.Draw(painter, lettering, layout, Place, noticeBottom);
        NoticeView.Draw(painter, lettering, layout, notices, noticeBottom, PlaceNameView.Drawn(layout, Place, noticeBottom) ? layout.PlaceName.Bottom : layout.Notices.Y);
        // The chat's last lines show while it is shut only when no window is open over where they would be.
        if (!Chat.IsOpen && !bagOpen) ChatView.Draw(painter, lettering, layout, Chat, Clock);
        if (Marked is { } place && !Paused && (markClock % MarkBlinks) < MarkBlinks * 2 / 3)
            MarkTile(painter, view, session.World.IsWall(place.X, place.Y), place.X, place.Y);
        if (AtChest) ChestView.Draw(painter, lettering, art, layout, bag, chestKind, session.Chests.Logo, player.Slot, PadLast ? Spot.World : Hover, PadLast ? Focus : Spot.World, ChestFor, ChestIsNew, Clock);
        else if (bagOpen)
        {
            sums.Read(player, bag);
            BagView.Draw(painter, lettering, art, layout, bag, player, sums, player.Slot, PadLast ? Spot.World : Hover, SkillsPage, Clock);
        }
        else if (Reads) BoardView.Draw(painter, lettering, art, layout, session, NoteChosen, PadLast ? Spot.World : Hover, noteLit && !Paused, Clock);
        else if (Trading) TradeView.Draw(painter, lettering, art, layout, talkView, session.Tavern, bag, player.Slot, talkLetters, Clock, Looked, PadLast ? Focus : Hover, Paused ? -1 : LitButton);
        else if (Talks)
        {
            talkView.Draw(painter, lettering, art, layout, session.Tavern, bag.Coins, talkLetters, Clock, talkFocus, !Paused);
            if (layout.DiceShown && session.Tavern.Dice is { } dice) DiceView.Draw(painter, lettering, art, layout, session.Tavern.State!.You, dice, Rendering.Scene.LookOf(player), Clock);
        }
        else HotbarView.Draw(painter, lettering, art, layout, bag, player.Slot, Hover, HeldName, Math.Clamp(HeldFor / 0.5, 0, 1));
        if (!bagOpen && !Talks && !Trading && !Reads && !Chat.IsOpen && !Paused) GiftCardView.Draw(painter, lettering, art, layout, Gifts);
        if (!bagOpen && !Chat.IsOpen && session.Waking is { Awake: true, State: { } waking }) BindingsView.Draw(painter, art, layout, waking);
        if (!bagOpen && !Chat.IsOpen && session.Dare is { On: true, State: { Act: not DareAct.Leaves } dare }) DareView.Draw(painter, art, layout, dare);
        if (Crafting) CraftingView.Draw(painter, lettering, art, layout, session.Crafting, bag, PadLast ? Spot.World : Hover, Focus, PadLast, RecipesTitle, Sort);
        if (Chat.IsOpen) ChatView.Draw(painter, lettering, layout, Chat, Clock);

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
        // The name of what is in the slot pointed at, or focused, beside it, and what it is good for: the inventory has no title to say it in. A chest's buttons the same.
        Spot named = PadLast ? Focus : Hover;
        if (bagOpen && !Paused && bag.Lifted.IsEmpty)
        {
            if (named.Kind == SpotKind.Slot && layout.SlotShown(named.Index) && !bag[named.Index].IsEmpty) Tell(painter, lettering, layout, Game.Content.Items.Of(bag[named.Index].Item).Title, Game.Content.Items.Of(bag[named.Index].Item).Says, layout.Slots[named.Index], mouse);
            else if (named.Kind == SpotKind.Slot && layout.SlotShown(named.Index) && bag[named.Index].IsEmpty && BagView.NameOf(named.Index) is { Length: > 0 } takes) Tell(painter, lettering, layout, takes, "", layout.RectOf(named), mouse);
            else if (ShownRecipe >= 0) CraftingView.Card(painter, lettering, art, layout, session.Crafting, bag, ShownRecipe, PadLast);
            else if (named.Kind == SpotKind.CraftFold) Tell(painter, lettering, layout, layout.AsList ? "Show as pictures" : "Show as a list", "", layout.RectOf(named), mouse);
            else if (named.Kind == SpotKind.CraftSort) Tell(painter, lettering, layout, RecipeSorts.Names[named.Index], "", layout.RectOf(named), mouse);
            else if (named.Kind == SpotKind.Sums) BagView.SumsCard(painter, lettering, layout, sums);
            else if (named.Kind == SpotKind.PutAway) Tell(painter, lettering, layout, BagView.PutAwayWords, BagView.PutAwaySays, layout.RectOf(named), mouse);
            else if (named.Kind == SpotKind.ChestLogo) Tell(painter, lettering, layout, "Logo", layout.PicksLogo ? "Back to what is in it" : "Choose one for its lid", layout.RectOf(named), mouse);
            else if (named.Kind == SpotKind.Logo) Tell(painter, lettering, layout, Game.Content.Logos.TitleOf(named.Index), "", layout.RectOf(named), mouse);
            else if (named.Kind == SpotKind.ChestButton) Tell(painter, lettering, layout, ChestView.Of((ChestButton)named.Index).Name, ChestView.Of((ChestButton)named.Index).Says, layout.RectOf(named), mouse);
        }
        if (bagOpen && PadLast && Focus.Kind == SpotKind.Slot && layout.SlotShown(Focus.Index))
        {
            Rect slot = layout.Slots[Focus.Index];
            PixelCanvas corners = art.Interface(Game.Sim.Bag.IsSmall(Focus.Index) ? InterfacePicture.SmallFocus : InterfacePicture.Focus);
            painter.DrawImage(corners, slot.X - 2 * s, slot.Y - 2 * s, corners.Width * s, corners.Height * s);
        }
        if (Paused) PauseView.Draw(painter, lettering, art, layout, Hover, Focus, PadLast, MusicLevel, SoundLevel);
        DrawPointer();

        void DrawPointer()
        {
            if (!drawPointer || PointerHidden) return;
            PixelCanvas arrow = art.Interface(InterfacePicture.Pointer);
            painter.DrawImage(arrow, mouse.X, mouse.Y, arrow.Width * s, arrow.Height * s);
        }
    }

    // What all that is worn adds up to, read again each frame the mirror is there.
    readonly GearSums sums = new();

    // Two lines on a plate of their own: under the pointer and to its right, or over what the gamepad's focus is on; and the other side of it where the window ends.
    void Tell(IPainter painter, Lettering lettering, Layout layout, string name, string says, Rect of, (int X, int Y) mouse)
    {
        int s = layout.Scale, lines = says.Length > 0 ? 2 : 1;
        double wide = Math.Max(lettering.Measure(name, s), lines > 1 ? lettering.Measure(says, s) : 0) + 8 * s, high = (lines * Layout.Line + 4) * s;
        double x = PadLast ? of.X - 2 * s : mouse.X + 8 * s, y = PadLast ? of.Y - high - 3 * s : mouse.Y + 11 * s;
        if (PadLast && y < 2 * s) y = of.Bottom + 3 * s;
        else if (!PadLast && y + high > layout.Height - 2 * s) y = mouse.Y - high - 3 * s;
        (x, y) = (Math.Max(2 * s, Math.Min(x, layout.Width - wide - 2 * s)), Math.Max(2 * s, y));
        BagView.Card(painter, new Rect(x, y, wide, high), s);
        lettering.Write(painter, name, x + 4 * s, y + (Layout.Line - 1) * s, s, InterfaceArt.Letters);
        if (lines > 1) lettering.Write(painter, says, x + 4 * s, y + (2 * Layout.Line - 1) * s, s, InterfaceArt.Answer);
    }

    static double Dark(double asleep) => Math.Clamp(Math.Min((asleep - 0.5) / (Tavern.FallsAsleep - 0.7), (Tavern.GetsUp - 0.1 - asleep) / 1.0), 0, 1);

    // Whoever fell: the light goes before they are somewhere else, and comes back there.
    static double Fallen(Player player) => player.Alive
        ? Math.Clamp((player.SafeFor - (Player.SafeOnWaking - 0.7)) / 0.6, 0, 1)
        : Math.Clamp((player.DeadFor - (Player.WakesAfter - 0.8)) / 0.7, 0, 1);

    /// <summary>True while the notes column would lie under an open window: then it waits.</summary>
    public bool NotesHidden => Layout.NotesWait(Open);

    /// <summary>Seconds a blink of a place found takes: shown for two thirds of it.</summary>
    public const double MarkBlinks = 0.75;

    // A tile found, marked by four warm corners where it is drawn in the world, at the world's scale: a wall's
    // top, TopRise up the screen from its square, is where a wall is seen and aimed at.
    static void MarkTile(IPainter painter, View view, bool wall, int tx, int ty)
    {
        int S = view.S;
        var at = new Rect(view.TileX(tx), view.TileY(ty) - (wall ? Look.TopRise * S : 0), World.TS * S, World.TS * S);
        PauseView.Corners(painter, at, S);
    }

    /// <summary>Where the mark of a place found is drawn in the window, with its corners: nothing if none is shown.</summary>
    public Rect? MarkAt(View view)
    {
        if (session == null || Marked is not { } place || Paused) return null;
        int S = view.S;
        int rise = session.World.IsWall(place.X, place.Y) ? Look.TopRise * S : 0;
        return new Rect(view.TileX(place.X), view.TileY(place.Y) - rise, World.TS * S, World.TS * S).Inflate(2 * S);
    }

    // Which of sixteen ways home lies from the player, as a compass shows it; within two steps of it the needle goes round.
    static int Homeward(GameSession session)
    {
        (double x, double y) = session.Player.Home;
        double dx = x - session.Player.Body.X, dy = y - session.Player.Body.Y;
        if (dx * dx + dy * dy < 4 * World.TS * World.TS) return (int)(session.Clock * 5) & 15;
        return ((int)Math.Round(Math.Atan2(dx, -dy) / Math.Tau * 16) + 16) & 15;
    }
}
