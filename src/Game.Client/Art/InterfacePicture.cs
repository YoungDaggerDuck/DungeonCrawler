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

    /// <summary>The same two for the smaller slots of arrows and coins (decision 0250).</summary>
    SmallWell,
    SmallHoverWell,

    /// <summary>Where the gamepad's focus is: four warm corners just outside a slot.</summary>
    Focus,

    /// <summary>The same round a smaller slot.</summary>
    SmallFocus,

    /// <summary>The pointer: a pale arrow, its point at the top-left pixel.</summary>
    Pointer,

    /// <summary>A heart of health, full, and empty (decision 0033). A heart part full is the full one cut off from the right.</summary>
    Heart,
    HeartEmpty,

    /// <summary>A droplet of Glow, full, and empty. One part full is the full one cut off from the top, as a liquid fills.</summary>
    Droplet,
    DropletEmpty,

    /// <summary>The faint shapes of what goes in an empty gear slot: a hood, a tunic, leggings, a charm, a ring.</summary>
    ShapeHead,
    ShapeBody,
    ShapeLegs,
    ShapeTrinket,
    ShapeRing,

    /// <summary>The same for a slot for coins.</summary>
    ShapeCoin,

    /// <summary>The same for a slot for arrows and bullets; and a small shield, before how much armour is worn in all.</summary>
    ShapeLoad,
    Shield,

    /// <summary>On the button over the recipes: what it turns them into, lines of a list or wells side by side.</summary>
    Lines,
    Wells,

    /// <summary>A little chest, beside what a making takes out of the chests nearby (decision 0208).</summary>
    FromChest,

    /// <summary>The faint shape of an artifact: a small idol.</summary>
    ShapeArtifact,

    /// <summary>Beams of oak round the bag's window, across and down, and the brass where two meet; the same thinner, for its pockets; and the glass one sees oneself in (OakArt.cs, decision 0251).</summary>
    OakAcross, OakDown, OakCorner, ThinAcross, ThinDown, ThinCorner, Glass,

    /// <summary>What the recipes are sorted by, on the tabs over them: all of them, tools and supplies, weapons, what is worn, what one builds with.</summary>
    SortAll, SortTools, SortWeapons, SortWear, SortBuild,
}
