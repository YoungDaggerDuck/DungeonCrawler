// The interface (engine guide §9): the heads-up display, the bag, the chat and the pause menu. It belongs to
// the window; a session is attached to it, whose notes it shows and to which it gives orders. Each frame it
// acts on input first (Interface.Input.cs), says what it took (Taken), and the controls turn the rest into the
// player's intents; then it is drawn (Interface.Draw.cs). Everything is placed from one layout (Layout.cs).
//
// What it holds is only what is shown: which windows are open, the line being typed, where the pointer and the
// gamepad's focus are, the notes on screen. What it asks of the world is an order (Game.Sim's Orders), carried
// out at the next tick, and it shows the bag as those orders will leave it (Orders.Preview). It runs on real
// time, so it still answers while the game is paused, and its lines fade as the seconds go.

using Engine;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Interface
{
    /// <summary>Seconds the name of what is held is shown after it changes, and that a place found is marked.</summary>
    public const double HeldShown = 2, MarkShown = 10;

    GameSession? session;

    // Completes a line of the chat from the attached session's plan: made once, so a frame makes no delegate.
    readonly Func<string, IReadOnlyList<string>> complete;

    public Interface() => complete = line => Commands.Complete(line, session?.Generation.Plan);

    /// <summary>The layout of the window as it was last asked for.</summary>
    public Layout Layout { get; private set; } = Layout.For(Layout.LeastWidth, Layout.LeastHeight);

    /// <summary>The interface-size setting: −2 to 2 steps from the world's scale. The pause menu changes it.</summary>
    public int SizeSetting { get; set; }

    /// <summary>The volumes, from 0 to 10 tenths (PauseMenu.Loudest). The pause menu changes them; the window keeps them.</summary>
    public int MusicLevel { get; set; } = PauseMenu.DefaultMusic;
    public int SoundLevel { get; set; } = PauseMenu.DefaultSounds;

    /// <summary>True while the recipes beside the bag are folded out into a list (decision 0250): a click on the button over them changes it, and the window keeps it.</summary>
    public bool RecipesAsList { get; set; }

    // Which windows are open; the page beside the bag is kept apart, so that it is remembered while the bag is shut.
    Open open;

    /// <summary>Which windows are open, and with the bag, whether its page shows the skills.</summary>
    public Open Open => open | ((open & Open.Bag) != 0 && SkillsPage ? Open.Skills : Open.None) | Wide | (Talks ? Open.Talk : Open.None);

    // Which of the windows that need a layout of their own is open: the one for trading, the notice board, or a chest's.
    Open Wide => Trading ? Open.Trade : Reads ? Open.Board : AtChest ? Open.Chest : Open.None;

    // The hearts beyond ten, given or worn, which a chest's window and the recipes keep clear of; no other window comes near them.
    int MoreHearts => (AtChest || Crafting) && session != null ? Math.Max(0, VitalsView.HeartsFor(session.Player.MaxHealth) - Layout.VitalsCount) : 0;

    /// <summary>True when the page beside the bag shows the skills, not the gear: a click on a tab, or a shoulder of the gamepad, swaps it.</summary>
    public bool SkillsPage { get; private set; }
    public bool Paused => (Open & Open.Paused) != 0;

    public Chat Chat { get; } = new();
    public Notes Notes { get; } = new();

    /// <summary>What is under the pointer this frame.</summary>
    public Spot Hover { get; private set; } = Spot.World;

    /// <summary>Where the gamepad's focus is, in the bag or the pause menu.</summary>
    public Spot Focus { get; private set; } = Spot.Slot(0);

    /// <summary>True when the gamepad was used last: the focus is shown and the pointer hidden.</summary>
    public bool PadLast { get; private set; }

    /// <summary>True while no pointer is shown: the gamepad was used last, or a line is in the water and the pointer would only lie over the float (decision 0157).</summary>
    public bool PointerHidden => PadLast || Open == Open.None && session?.Angling.State != null;

    /// <summary>Real seconds the interface has run: what fades go by.</summary>
    public double Clock { get; private set; }

    /// <summary>The place a /find found, in tiles, while it is marked.</summary>
    public (int X, int Y)? Marked { get; private set; }

    /// <summary>The name of what is held, and how long it has still to show; empty when nothing is shown.</summary>
    public string HeldName { get; private set; } = "";
    public double HeldFor { get; private set; }

    /// <summary>True on the frame the game was paused: the window saves then.</summary>
    public bool PauseBegan { get; private set; }

    /// <summary>
    /// Raised with the name of a sound the interface makes (UiSounds): a click on what it takes, a window opening
    /// or shutting. The window's soundscape plays it; nothing here knows how.
    /// </summary>
    public event Action<string>? Cue;

    void Sound(string name) => Cue?.Invoke(name);

    /// <summary>True once "Save and quit" was chosen: the window closes, saving.</summary>
    public bool QuitAsked { get; private set; }

    /// <summary>True once "Save, go to title" was chosen: the world is saved and let go, and the title shown (Running).</summary>
    public bool LeaveAsked { get; private set; }

    /// <summary>True on a frame the interface's size was changed: the window keeps the setting.</summary>
    public bool SizeChanged { get; private set; }

    /// <summary>True on a frame the recipes were folded out or in: the window keeps that too.</summary>
    public bool ListChanged { get; private set; }

    /// <summary>True on a frame a volume was changed: the window keeps it, and the soundscape follows it.</summary>
    public bool VolumeChanged { get; private set; }

    /// <summary>True while text is typed into the chat: the window turns the system's text input on.</summary>
    public bool Typing => Chat.IsOpen && !Paused;

    // How long a place found is still marked, and the seconds it has been marked for its blinking: neither runs while paused.
    double markedFor, markClock;
    int heldSlot = -1;
    ushort heldItem;

    /// <summary>
    /// Attaches a session: its notes are shown from now on, and its orders given. Lets go of the one before.
    /// </summary>
    public void Attach(GameSession attached)
    {
        if (session != null)
        {
            session.Noted -= Noted;
            session.Giving.Gave -= Gifts.Given;
            session.Angling.Landed -= Gifts.Landed;
            session.Giving.Took -= Gifts.Taken;
        }
        session = attached;
        session.Noted += Noted;
        session.Giving.Gave += Gifts.Given;
        session.Angling.Landed += Gifts.Landed;
        session.Giving.Took += Gifts.Taken;
        Place.Reset();
        Gifts.Reset();
        Bosses.Clear();
        (atChest, leftChest) = (false, false);
    }

    /// <summary>The name of the biome the player comes into, shown at the top of the window (decision 0060).</summary>
    public PlaceName Place { get; } = new();

    /// <summary>What is left of the great foes one fights (decision 0253).</summary>
    public BossBars Bosses { get; } = new();

    /// <summary>The card of what was just given to the player (decision 0138).</summary>
    public GiftCards Gifts { get; } = new();

    /// <summary>The layout for a window of this size: the one kept, unless the size, the setting or the bag's being open changed.</summary>
    public Layout LayoutFor(int width, int height)
    {
        if (!Layout.IsFor(width, height, SizeSetting, Crafting, Wide, MoreHearts)) Layout = Made(width, height);
        if (Crafting) ListRecipes();
        if (AtChest) Layout.ChestRoom = session!.Player.Bag.ChestRoom;
        Layout.ChestsNear = session is { Chests.NearbyCount: > 0 };
        if (session != null) Layout.HeartsShown = VitalsView.HeartsFor(session.Player.MaxHealth);
        Layout.PromisesShown = GatherPledges();
        Layout.FriendShown = session?.Company.With != null;
        // (A chest, the board and whoever trades have the head of the window to themselves, and the chat's lines may come up as far as a second bar.)
        Layout.BossesShown = Wide != Open.None ? 0 : Chat.IsOpen ? Math.Min(1, Bosses.Count) : Bosses.Count;
        Layout.DiceShown = Talks && session!.Tavern.Dice != null;
        return Layout;
    }

    // A note from the session: the column's, or the chat's.
    void Noted(Note note)
    {
        switch (note.Kind)
        {
            case NoteKind.Reply or NoteKind.Refused:
                Chat.Add(note.Text, note.Kind, Clock);
                break;
            case NoteKind.Found:
                Chat.Add(note.Text, note.Kind, Clock);
                (Marked, markedFor, markClock) = ((note.X, note.Y), MarkShown, 0);
                break;
            default:
                Notes.Take(note);
                break;
        }
    }

    // The seconds go by for what fades, and the name of what is held is shown when it changes.
    void Age(double seconds)
    {
        Clock += seconds;
        Notes.Tick(seconds);
        TalkAges(seconds);
        if (!Paused)
        {
            markedFor -= seconds;
            markClock += seconds;
            Gifts.Frame(seconds);
        }
        if (markedFor <= 0) Marked = null;
        HeldFor = HeldFor - seconds < 1e-9 ? 0 : HeldFor - seconds;
        if (session == null) return;
        Player player = session.Player;
        ItemStack held = player.Held;
        if (player.Slot != heldSlot || held.Item != heldItem)
        {
            (heldSlot, heldItem) = (player.Slot, held.Item);
            HeldName = held.IsEmpty ? "" : Items.Of(held.Item).Title;
            HeldFor = HeldName.Length > 0 ? HeldShown : 0;
        }
    }

    /// <summary>The bag as the orders waiting will leave it: what the interface shows and decides by.</summary>
    public Bag ShownBag() => session == null ? new Bag() : session.Orders.Preview(session.Player.Bag);
}
