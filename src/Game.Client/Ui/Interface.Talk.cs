// The window for talking with somebody of the tavern, as the interface works it (Interface.cs is the hub; decision 0145). It is open for as long as the session says that the player talks (Game.Sim's Tavern): E or a click on somebody begins it, and it is over with goodbye, with Escape, or as
// soon as the player walks away. What they say comes a letter at a time; E, or a click on what is said, lets all of it come at once. Then an answer is chosen with the pointer, a number, the arrows and E, or the gamepad's cross and A: each is an order (Order.Say).

using Engine.Input;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    readonly TalkView talkView = new();

    // Which of the answers is lit; what was said when the letters began to come, and how many have.
    int talkFocus;
    string talkSays = "";
    double talkLetters;

    /// <summary>True while the window for talking is open.</summary>
    public bool Talks => session?.Tavern is { State.You: { With: not Game.Content.Folk.None, Page: not TavernPage.Trade } };

    /// <summary>How many letters of what is said have come.</summary>
    public double TalkLetters => talkLetters;

    // The letters come as the seconds go; something new said begins them again.
    void TalkAges(double seconds)
    {
        string says = Talks || Trading ? session!.Tavern.State!.You.Says : "";
        if (!ReferenceEquals(says, talkSays))
        {
            if (talkSays.Length == 0) talkFocus = 0;
            (talkSays, talkLetters) = (says, 0);
            return;
        }
        if (says.Length > 0 && !Paused) talkLetters += seconds / TalkView.Letter;
    }

    // Acts on the input while somebody is talked with. It gives back what it took.
    Taken TalkInput(InputState input)
    {
        int many = Math.Min(session!.Tavern.Choices.Count, Layout.TalkChoices.Length);
        Hover = Layout.At(input.MouseX, input.MouseY, Open);
        bool whole = talkLetters >= talkView.Plain(talkSays).Length;
        if (many == 0) return Taken.Pointer | Taken.Numbers | Taken.Wheel | Taken.Pad | Taken.Interact;
        talkFocus = Math.Clamp(talkFocus, 0, many - 1);
        if (Hover.Kind == SpotKind.TalkChoice && Hover.Index < many && (input.MouseMoved || input.Pressed(MouseButton.Left))) talkFocus = Hover.Index;
        int step = input.Repeated(Buttons.DPadDown) || input.Repeated(Keys.Down) ? 1 : input.Repeated(Buttons.DPadUp) || input.Repeated(Keys.Up) ? -1 : -Math.Sign(input.WheelNotches);
        if (step != 0) talkFocus = (talkFocus + step + many) % many;

        int says = -1;
        for (int n = 0; n < many; n++)
            if (input.Pressed(NumberKeys[n])) says = talkFocus = n;
        bool click = input.Pressed(MouseButton.Left), presses = input.Pressed(Keys.E) || input.Pressed(Keys.Enter) || input.Pressed(Buttons.A);
        if (click && Hover.Kind == SpotKind.TalkChoice && Hover.Index < many) says = Hover.Index;
        // All of it at once first, for whoever presses before it is all there; at dice nobody waits for the other to have spoken.
        else if ((presses || click && Hover.Kind == SpotKind.Panel) && !whole && session.Tavern.Dice == null) talkLetters = 1e6;
        else if (presses) says = talkFocus;
        if (says >= 0 && session.Tavern.Choices[says].Can)
        {
            Sound(UiSounds.Click);
            session.Orders.Add(Order.Say(says));
        }
        return Taken.Pointer | Taken.Numbers | Taken.Wheel | Taken.Pad | Taken.Interact;
    }

    // Goodbye, by a key: the talk is over at the next tick; or only the trade is.
    void EndTalk()
    {
        Sound(UiSounds.Shut);
        if (Trading)
        {
            session!.Orders.Add(Order.LeaveShelf());
            return;
        }
        session!.Orders.Add(Order.Say(-1));
    }
}
