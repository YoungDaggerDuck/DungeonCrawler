// The part of the window left to the world (Layout.cs is the hub): where the player is drawn while a window of
// the interface is open, so that no window but the pause menu ever covers them (decision 0027). It is the whole window, with
// them in its middle, for the bag and for a chest too, which stand round them (decisions 0169 and 0250); only the windows of the tavern, for trading and
// for its notice board, leave them a strip to the left, and that for talking what is over it. The camera eases the player there and back (Camera.Lead, Playing.Compose), and puts them there at once on any frame its
// easing would leave them under a part of the interface (Covers, Camera.SnapLead).

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>
    /// True if a part of the interface shown with these open lies over a rectangle of the window: where the
    /// player is drawn must never be under one, but the pause menu's. Made to be asked each frame: it makes
    /// nothing new.
    /// </summary>
    public bool Covers(Rect r, Open open)
    {
        // The world stands still behind the pause menu and the map.
        if ((open & (Open.Paused | Open.Map)) != 0) return false;
        if (Hearts.Intersects(r) || HeartsShown > HeartsInRow && HeartCell(HeartsInRow).Intersects(r) || Droplets.Intersects(r) || PlaceName.Intersects(r) || BossesShown > 0 && BossBar(0).Intersects(r) || BossesShown > 1 && BossBar(1).Intersects(r) || (!NotesWait(open) && NotesIn(open).Intersects(r))) return true;
        if ((open & Open.Chat) != 0 && (ChatLog.Intersects(r) || ChatField.Intersects(r))) return true;
        if (FriendShown && !FriendWaits(open) && Friend.Intersects(r)) return true;
        if ((open & Open.Board) != 0) return BoardPanel.Intersects(r);
        if (PromisesShow(open))
            for (int i = 0; i < PromisesShown; i++)
                if (Promises[i].Intersects(r)) return true;
        if ((open & Open.Trade) != 0) return ShelfPanel.Intersects(r) || BagPanel.Intersects(r) || CardPanel.Intersects(r);
        if ((open & Open.Talk) != 0) return TalkPanel.Intersects(r) || TalkLeans.Intersects(r) || DiceShown && DiceBox.Intersects(r);
        if ((open & Open.Chest) != 0) return BagPanel.Intersects(r) || LoadsPocket.Intersects(r) || CoinsPocket.Intersects(r) || ChestPanel.Intersects(r);
        if ((open & Open.Bag) != 0)
            return BagPanel.Intersects(r) || LoadsPocket.Intersects(r) || CoinsPocket.Intersects(r) || PagePanel.Intersects(r) || RecipesPanel.Intersects(r) || ChestsNear && PutAway.Intersects(r);
        return HeldLine.Intersects(r) || Hotbar.Intersects(r);
    }

    /// <summary>The part of the window where the world shows with these open: the player is drawn in its middle.</summary>
    public Rect Free(Open open)
    {
        // Talking, all that is over the window at the foot, and under the hearts; at dice, what is left of the box.
        if ((open & Open.Talk) != 0) return new Rect(0, Droplets.Bottom, DiceShown ? DiceBox.X : Width, Math.Max(0, TalkPanel.Y - Droplets.Bottom));
        // The bag's window, and a chest's, stand round the player: nothing moves for them.
        if ((open & (Open.Trade | Open.Board)) == 0) return new Rect(0, 0, Width, Height);
        double top = (FriendShown ? Friend.Bottom : Droplets.Bottom) + Gap * Scale, right = ((open & Open.Board) != 0 ? BoardPanel.X : BagPanel.X) - Gap * Scale;
        return new Rect(Edge * Scale, top, Math.Max(0, right - Edge * Scale), Math.Max(0, Height - Edge * Scale - top));
    }
}
