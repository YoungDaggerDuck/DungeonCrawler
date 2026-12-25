// The tavern's notice board, as the interface works it (Interface.cs is the hub; decision 0147). It is open while the session says that the player reads it. A click on a note, a number, the arrows or the gamepad's cross holds one up; its button, or E, promises it, or takes the promise back, and that is
// an order. Escape, the gamepad's B, or walking away shuts it.

using Engine.Input;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    /// <summary>True while the notice board is read.</summary>
    public bool Reads => session?.Tavern.Reading == true;

    /// <summary>The place of the note that is held up; −1 for none.</summary>
    public int NoteChosen { get; private set; } = -1;

    bool readBefore, noteLit;

    // The note at a place of the board, if one hangs there.
    TavernNote? NoteAt(int place)
    {
        IReadOnlyList<TavernNote> notes = session!.Tavern.Notes;
        for (int k = 0; k < notes.Count; k++)
            if (notes[k].Place == place) return notes[k];
        return null;
    }

    Taken BoardInput(InputState input)
    {
        if (!readBefore) (readBefore, NoteChosen) = (true, -1);
        if (NoteAt(NoteChosen) == null) NoteChosen = Next(-1, 1);
        Hover = Layout.At(input.MouseX, input.MouseY, Open);
        noteLit = PadLast || Hover.Kind == SpotKind.NoteButton;

        int was = NoteChosen;
        // Left and right go to the note beside it, up and down to the one above or below, over the places where none hangs.
        if (input.Repeated(Keys.Right) || input.Repeated(Buttons.DPadRight) || input.WheelNotches < 0) NoteChosen = Next(NoteChosen, 1);
        if (input.Repeated(Keys.Left) || input.Repeated(Buttons.DPadLeft) || input.WheelNotches > 0) NoteChosen = Next(NoteChosen, -1);
        if (input.Repeated(Keys.Down) || input.Repeated(Buttons.DPadDown)) NoteChosen = Next(NoteChosen, 2);
        if (input.Repeated(Keys.Up) || input.Repeated(Buttons.DPadUp)) NoteChosen = Next(NoteChosen, -2);
        for (int n = 0; n < Tavern.Places; n++)
            if (input.Pressed(NumberKeys[n]) && NoteAt(n) != null) NoteChosen = n;

        bool promises = input.Pressed(Keys.E) || input.Pressed(Buttons.A);
        if (input.Pressed(MouseButton.Left))
        {
            if (Hover.Kind == SpotKind.NoteButton) promises = true;
            else if (Hover.Kind == SpotKind.Note && NoteAt(Hover.Index) != null) NoteChosen = Hover.Index;
        }
        if (NoteChosen != was) Sound(UiSounds.Click);
        if (promises && NoteAt(NoteChosen) is { } note && (note.Taken || Tavern.Following(session!.Tavern.State!) < Tavern.AtOnce))
        {
            Sound(UiSounds.Click);
            session!.Orders.Add(Order.Promise(NoteChosen));
        }
        return Taken.Pointer | Taken.Numbers | Taken.Wheel | Taken.Pad | Taken.Interact;
    }

    // The next note from a place on, so many places at a time, round the board; −1 if there is none at all.
    int Next(int from, int step)
    {
        for (int n = 1; n <= Tavern.Places; n++)
        {
            int place = ((from + n * step) % Tavern.Places + Tavern.Places) % Tavern.Places;
            if (NoteAt(place) != null) return place;
        }
        return NoteAt(from) != null ? from : -1;
    }
}
