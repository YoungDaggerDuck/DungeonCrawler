// The player's intents for one step (engine guide §9): what the simulation reads. It never reads a key. The
// client's Controls fills this in from the keyboard, the mouse and a gamepad; tests write it directly.

namespace Game.Sim;

public record struct PlayerInput
{
    /// <summary>Which way to walk: each from −1 to 1. East and south are positive.</summary>
    public double MoveX, MoveY;

    /// <summary>The point aimed at, on the ground, in art pixels.</summary>
    public double AimX, AimY;

    /// <summary>Use is being held: dig with a tool, place what is held.</summary>
    public bool UseHeld;

    /// <summary>Use went down since the last step. A press is kept until a step has seen it.</summary>
    public bool UsePressed;

    /// <summary>The second use is being held. Nothing answers it yet.</summary>
    public bool SecondHeld;

    /// <summary>Interact went down since the last step. Nothing answers it yet.</summary>
    public bool InteractPressed;

    /// <summary>They have gone one way twice, quickly, since the last step: the way they walk now. Whoever wears the Stranger's cloak goes it as ravens (decision 0149); for anybody else it is nothing.</summary>
    public bool Dashes;

    /// <summary>The hotbar slot to hold, counted from 0, or nothing to keep the one held.</summary>
    public int? Slot;

    /// <summary>These intents once a step has seen them: what is held stays, what was pressed is spent.</summary>
    public readonly PlayerInput Seen() => this with { UsePressed = false, InteractPressed = false, Dashes = false, Slot = null };
}
