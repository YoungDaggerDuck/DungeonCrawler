// The title menu (decision 0038): what the window shows before a world is played and after one is left. Its
// main page has three buttons: Continue (the world played last), New world, and Quit. The new-world page has
// a line for the world's name, one for its seed (a whole number; one of its own is offered), and Begin and
// Back. This keeps what the menu shows and where the pointer, the focus and the caret are, takes a frame's
// input, and says what was chosen; Running (Game.Client/Program) carries it out. Positions come from the layout
// (Layout.Title.cs) and drawing is TitleView's.
//
//   the pointer     points; a click presses a button or puts the caret in a line
//   Up, Down, Tab   move the focus;  Enter presses what it is on, or Begin from a line;  Escape goes back
//   the gamepad     the d-pad moves the focus, A presses, B goes back
using System.Globalization;
using Engine.Input;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed class TitleMenu
{
    /// <summary>The main page's buttons, top to bottom.</summary>
    public static readonly (TitleChoice Choice, string Words)[] MainButtons =
    [
        (TitleChoice.Continue, "Continue"),
        (TitleChoice.NewWorld, "New world"),
        (TitleChoice.Quit, "Quit"),
    ];

    /// <summary>The new-world page's buttons, left to right.</summary>
    public static readonly string[] NewWorldWords = ["Begin", "Back"];

    /// <summary>The labels of the new-world page's lines.</summary>
    public static readonly string[] FieldLabels = ["Name", "Seed"];

    /// <summary>The game's name as the title shows it: the window's name until the owner names the game.</summary>
    public const string GameName = "sandbox";

    /// <summary>True while the new-world page is shown.</summary>
    public bool NewWorldPage { get; private set; }

    /// <summary>True if there is a world to go on with: Continue is veiled and does nothing without one.</summary>
    public bool CanContinue { get; set; }

    /// <summary>The lines typed into on the new-world page: the world's name, and its seed.</summary>
    public LineEditor Name { get; } = new();

    public LineEditor Seed { get; } = new();

    /// <summary>What is wrong with the name or the seed, said under them; empty when nothing is.</summary>
    public string Problem { get; set; } = "";

    public Spot Hover { get; private set; } = Spot.World;

    public Spot Focus { get; private set; } = Spot.TitleButton(0);

    /// <summary>True when the gamepad or the keys were used last: the focus is shown.</summary>
    public bool FocusShown { get; private set; }

    /// <summary>True while a line is typed into: the window turns the system's text input on.</summary>
    public bool Typing => NewWorldPage && Focus.Kind == SpotKind.TitleField;

    /// <summary>The line the caret is in, while one is typed into.</summary>
    public LineEditor? Field => Typing ? (Focus.Index == 0 ? Name : Seed) : null;

    /// <summary>Shows the main page, its focus on Continue if there is a world to go on with, else on New world.</summary>
    public void Main()
    {
        NewWorldPage = false;
        Focus = Spot.TitleButton(CanContinue ? 0 : 1);
        Problem = "";
    }

    /// <summary>Shows the new-world page with a name and a seed offered, the caret in the name.</summary>
    public void NewWorld(string name, int seed)
    {
        NewWorldPage = true;
        Name.Set(name);
        Seed.Set(seed.ToString(CultureInfo.InvariantCulture));
        Focus = Spot.TitleField(0);
        Problem = "";
    }

    /// <summary>The seed typed, if it is a whole number that fits; nothing if not.</summary>
    public int? SeedTyped => int.TryParse(Seed.Text.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int seed) ? seed : null;

    /// <summary>Takes a frame's input, and says what was chosen: nothing, mostly.</summary>
    public TitleChoice Update(InputState input, Layout layout, Func<string>? clipboard = null)
    {
        if (input.MouseMoved || input.Pressed(MouseButton.Left)) FocusShown = false;
        Hover = layout.TitleAt(input.MouseX, input.MouseY, NewWorldPage);
        IReadOnlyList<Spot> focusable = layout.TitleFocusable(NewWorldPage);
        if (Hover.Kind != SpotKind.World && Hover.Kind != SpotKind.Panel && (input.MouseMoved || input.Pressed(MouseButton.Left))) Focus = Hover;

        if (Typing)
        {
            // Typing: what is typed goes into the line; Tab moves on, as Down does. A frame with nothing typed
            // makes nothing new (InterfaceCostTests).
            if (input.Typed.Length > 0) TypeInto(Field!, Focus.Index == 1 ? SeedHolds : NameHolds, input.Typed, clipboard);
            if (input.Repeated(Keys.Left)) Field!.Move(-1);
            if (input.Repeated(Keys.Right)) Field!.Move(1);
        }

        int step = input.Repeated(Keys.Up) || input.Repeated(Buttons.DPadUp) ? -1
            : input.Repeated(Keys.Down) || input.Repeated(Buttons.DPadDown) || input.Pressed(Keys.Tab) ? 1
            : NewWorldPage && (input.Repeated(Buttons.DPadLeft) || input.Repeated(Buttons.DPadRight)) && Focus.Kind == SpotKind.NewWorldButton ? (Focus.Index == 0 ? 1 : -1)
            : 0;
        if (step != 0)
        {
            FocusShown = true;
            int at = Math.Max(0, IndexOf(focusable, Focus));
            Focus = focusable[(at + step + focusable.Count) % focusable.Count];
        }

        if (input.Pressed(Keys.Escape) || input.Pressed(Buttons.B))
        {
            FocusShown |= input.Pressed(Buttons.B);
            if (NewWorldPage) Main();
            return TitleChoice.None;
        }
        if (input.Pressed(MouseButton.Left) && Hover.Kind is SpotKind.TitleButton or SpotKind.NewWorldButton) return Press(Hover);
        if (input.Pressed(Keys.Enter) || input.Pressed(Buttons.A))
        {
            FocusShown = true;
            // Enter in a line begins the world, as a form is sent.
            return Press(Focus.Kind == SpotKind.TitleField ? Spot.NewWorldButton(0) : Focus);
        }
        return TitleChoice.None;
    }

    // What is typed into a line of the new world's page: the name takes what a new world's name may hold, the
    // seed digits and a sign, typed or pasted alike.
    static void TypeInto(LineEditor field, Func<char, bool> fits, string typed, Func<string>? clipboard)
    {
        string kept = new([.. typed.Where(c => c != LineEditor.Tab && c != LineEditor.Enter && (fits(c) || c < ' ' || c == LineEditor.Delete))]);
        field.Type(kept, () => new string([.. (clipboard?.Invoke() ?? "").Where(fits)]), _ => []);
    }

    static bool NameHolds(char c) => char.IsAsciiLetterOrDigit(c) || c == '-';

    static bool SeedHolds(char c) => char.IsAsciiDigit(c) || c == '-';

    /// <summary>What of each line shows in its field, kept while the line is the same (TitleView).</summary>
    public LineFit NameFit { get; } = new();

    /// <summary>The same for the seed's line.</summary>
    public LineFit SeedFit { get; } = new();

    TitleChoice Press(Spot spot)
    {
        if (spot.Kind == SpotKind.TitleButton)
        {
            TitleChoice choice = MainButtons[spot.Index].Choice;
            return choice == TitleChoice.Continue && !CanContinue ? TitleChoice.None : choice;
        }
        if (spot.Kind == SpotKind.NewWorldButton)
        {
            if (spot.Index == 1)
            {
                Main();
                return TitleChoice.None;
            }
            return TitleChoice.Begin;
        }
        return TitleChoice.None;
    }

    static int IndexOf(IReadOnlyList<Spot> spots, Spot spot)
    {
        for (int i = 0; i < spots.Count; i++)
            if (spots[i] == spot) return i;
        return -1;
    }
}
