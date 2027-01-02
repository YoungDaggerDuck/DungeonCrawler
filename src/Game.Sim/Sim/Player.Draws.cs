// A bow that is drawn for as long as the button is held (decision 0247; ItemKind.FullAfter; Player.cs is the hub): it is loosed as the button is let go, and what flies depends on whether it was drawn full. Whoever draws goes on facing where they aim, walks as they like, and draws nothing any
// more once they have something else in hand, are inside something or are dead. How long they have been drawing is saved and hashed.

using Game.Content;

namespace Game.Sim;

public sealed partial class Player
{
    // With what they are drawing: it is over if that is not in the hand any more.
    ushort drawnWith;

    /// <summary>For how long they have been drawing what they hold, in seconds; 0 while they draw nothing.</summary>
    public double DrawnFor { get; private set; }

    /// <summary>True once what they are drawing is drawn full.</summary>
    public bool DrawnFull => DrawnFor > 0 && Held is { IsEmpty: false } held && DrawnFor >= Items.Of(held.Item).FullAfter - GameSession.Tick / 2;

    // Another tick of it, with the button down.
    void Draws(ItemKind held)
    {
        if (DrawnFor == 0 || drawnWith != held.Id)
        {
            if (Bag.LoadOf(held) < 0 && held.Loads.Length > 0)
            {
                Dry(held);
                return;
            }
            (DrawnFor, drawnWith) = (0, held.Id);
            s.Sounds.At(Cues.BowDrawn, Body.X, Body.Y, 0.8);
        }
        bool full = DrawnFull;
        DrawnFor += GameSession.Tick;
        if (!full && DrawnFull) s.Sounds.At(Cues.MoonFull, Body.X, Body.Y);
    }

    // The button is let go, or they cannot go on with it: the arrow flies, or nothing comes of it.
    void LetsGo(in PlayerInput input)
    {
        ItemKind held = Held.IsEmpty ? Items.Of(Items.None) : Items.Of(Held.Item);
        bool still = Alive && SwallowedBy == 0 && held.Id == drawnWith && held.FullAfter > 0 && !s.Tavern.Holds && !s.Riding.Holds && s.Giving.Now == null && !IsRavens && !IsGoing;
        if (still && input.UseHeld && !heldSpent) return;
        bool full = DrawnFull;
        DrawnFor = 0;
        if (!still || Shots.Named(full ? held.FullShot : held.Shoots) is not { } shot) return;
        double dirX = input.AimX - Body.X, dirY = input.AimY - Body.Y;
        if (s.Dare.Aimed(input.AimX, input.AimY) is var (atX, atY)) (dirX, dirY) = (atX - Body.X, atY - Body.Y);
        // (It was there as they began to draw; if it is gone since, nothing flies.)
        if (held.Loads.Length > 0 && Bag.Take(Math.Max(0, Bag.LoadOf(held)), Bag.LoadOf(held) < 0 ? 0 : 1) == 0) return;
        s.Flight.Loose(shot, this, Body.X, Body.Y, dirX, dirY);
        Used(held.Swing, dirX, dirY);
    }
}
