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

    public static Spot TalkChoice(int choice) => new(SpotKind.TalkChoice, choice);

    public static Spot Ware(int ware) => new(SpotKind.Ware, ware);

    public static Spot Note(int place) => new(SpotKind.Note, place);

    public static Spot ChestButton(int button) => new(SpotKind.ChestButton, button);

    public static Spot Logo(int logo) => new(SpotKind.Logo, logo);

    public static Spot TradeButton(int button) => new(SpotKind.TradeButton, button);

    public static Spot TitleButton(int button) => new(SpotKind.TitleButton, button);

    public static Spot TitleField(int field) => new(SpotKind.TitleField, field);

    public static Spot NewWorldButton(int button) => new(SpotKind.NewWorldButton, button);

    /// <summary>True for any part of the interface, which then takes a click.</summary>
    public bool IsInterface => Kind != SpotKind.World;
}
