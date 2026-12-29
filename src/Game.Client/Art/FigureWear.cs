// What something worn puts on the player (decision 0177): the number of its piece in each layer it changes; nothing (null) in a layer it leaves as it is. The table is FigureWears.cs.

namespace Game.Art;

public sealed class FigureWear(ushort item, string hat = "", string body = "", string neck = "", string legs = "", string feet = "", string cloak = "", bool brim = false, bool packs = true)
{
    public ushort Item { get; } = item;

    readonly byte? hat = Of(FigureLayer.Hat, hat), body = Of(FigureLayer.Body, body), neck = Of(FigureLayer.Neck, neck), legs = Of(FigureLayer.Legs, legs), feet = Of(FigureLayer.Feet, feet), cloak = Of(FigureLayer.Cloak, cloak);

    /// <summary>Its number on the head, if it is a hat with a broad brim: a flame is held further off from that.</summary>
    public byte? Brim { get; } = brim ? Of(FigureLayer.Hat, hat) : null;

    static byte? Of(FigureLayer layer, string name) => name.Length == 0 ? null : FigureWears.Number(layer, name);

    /// <summary>A look with this put on. A cloak is told from one up, since nobody has one of their own.</summary>
    public FigureLook On(in FigureLook look) => look with
    {
        Hat = hat ?? look.Hat, Body = body ?? look.Body, Neck = neck ?? look.Neck, Legs = legs ?? look.Legs, Feet = feet ?? look.Feet, Pack = packs ? look.Pack : FigureLook.None, Cloak = cloak is { } over ? (byte)(over + 1) : look.Cloak,
    };
}
