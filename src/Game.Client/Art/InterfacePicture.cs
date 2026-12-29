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

    /// <summary>A heart of health, full, and empty (decision 0033). A heart part full is the full one cut off from the right.</summary>
    Heart,
    HeartEmpty,

    /// <summary>A droplet of Glow, full, and empty. One part full is the full one cut off from the top, as a liquid fills.</summary>
    Droplet,
    DropletEmpty,

    /// <summary>The faint shapes of what goes in an empty gear slot: a hood, a tunic, leggings, a charm, a rune.</summary>
    ShapeHead,
    ShapeBody,
    ShapeLegs,
    ShapeTrinket,
    ShapeRing,

    /// <summary>A little chest, beside what a making takes out of the chests nearby (decision 0208).</summary>
    FromChest,
    ShapeEnchantment,
}
