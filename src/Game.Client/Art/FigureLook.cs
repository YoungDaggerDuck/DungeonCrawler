// Who a figure is: the palette its parts are painted with (FigureArt.cs).

using Engine.Graphics;

namespace Game.Art;

public sealed record FigureLook(string Name, Pal Palette)
{
    /// <summary>
    /// The player: the explorer, the owner's choice of four (decision 0113; tools/mockups/look_player.py). A shock of chestnut
    /// hair with brass goggles pushed up in it, a red neckerchief, a cream shirt under a leather waistcoat, blue trousers.
    /// The cream and the blue stand off the cave's clay and the meadow's green alike, and the glass of the goggles shows which
    /// way they face.
    /// </summary>
    public static readonly FigureLook Player = new("player", new Pal
    {
        // Hair, from its shade to its light.
        { 'n', "#50251e" }, { 'N', "#874625" }, { 'M', "#c47a3a" },
        // The goggles: their brass, their glass, its glint. And the strap, which is the waistcoat's leather; a buckle.
        { 'h', "#c98a34" }, { 'g', "#1f6d78" }, { 'l', "#3fb4b8" }, { 'L', "#b4f2ea" },
        { 'b', Art.Palette.Leather[1] }, { 'B', "#8a4e30" }, { 'G', Art.Palette.Flame[4] },
        // Skin: lit, shaded, deep; the cheek; the eyes.
        { 's', "#f6c391" }, { 'S', "#d99468" }, { 'd', Art.Palette.Skin[1] }, { 'x', "#ef9a7c" }, { 'e', "#2e1a2c" },
        // Neckerchief.
        { 'o', "#8a2338" }, { 'y', "#cc3a42" }, { 'Y', "#f4705a" },
        // Shirt, from its shade to its light.
        { 'u', "#9a8c90" }, { 't', "#c4b3a2" }, { 'T', "#e6d9c2" }, { 'V', "#fbf3df" },
        // Trousers and boots.
        { 'q', "#1f2450" }, { 'p', "#2f3f7c" }, { 'P', "#4a62a8" },
        { 'j', "#38202a" }, { 'K', "#5a3230" }, { 'J', "#84503a" },
    });
}
