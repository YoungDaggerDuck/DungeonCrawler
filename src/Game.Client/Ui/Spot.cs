// A thing of the interface, by kind and number: what is under the pointer, or what the gamepad's focus is on
// (Layout.At, Layout.Focusable). The world is a spot too, so that every point of the window is one.

namespace Game.Ui;

public readonly record struct Spot(SpotKind Kind, int Index = -1)
{
    /// <summary>No part of the interface: the world.</summary>
    public static readonly Spot World = new(SpotKind.World);

    public static Spot Slot(int slot) => new(SpotKind.Slot, slot);

    public static Spot PauseButton(int button) => new(SpotKind.PauseButton, button);

    public static Spot Recipe(int recipe) => new(SpotKind.Recipe, recipe);

    public static Spot MakeButton(int button) => new(SpotKind.MakeButton, button);

    /// <summary>True for any part of the interface, which then takes a click.</summary>
    public bool IsInterface => Kind != SpotKind.World;
}
