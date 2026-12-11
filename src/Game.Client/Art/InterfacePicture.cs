// The interface's own pictures (InterfaceArt.cs paints them; ArtLibrary.Interface keeps them).

namespace Game.Art;

public enum InterfacePicture
{
    /// <summary>A slot: a well sunk into the screen, lit from the upper left.</summary>
    Well,

    /// <summary>The slot held: the well with a pale rim all round.</summary>
    HeldWell,

    /// <summary>A slot under the pointer: the well a little lighter inside.</summary>
    HoverWell,

    /// <summary>Where the gamepad's focus is: four warm corners just outside a slot.</summary>
    Focus,

    /// <summary>The pointer: a pale arrow, its point at the top-left pixel.</summary>
    Pointer,
}
