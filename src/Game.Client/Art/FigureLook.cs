// What the player looks like (decisions 0138, 0144 and 0177): a number for each layer, which is the place of a piece in its layer's list (FigureDrawings.Names); 0 is what they have of their own, and None is nothing at all. Any piece goes with any other. A look says nothing of how their hair lies or how low their face sits: the hat says that
// (FigureParts.cs). What an item puts on them is a line of FigureWears.cs. Their skin, the colour of their hair and of their eyes are a number each too (FigureDrawings.Skins, Hairs, Eyes), and no picture: every pixel is told as what it is of.

using Game.Content;

namespace Game.Art;

public readonly record struct FigureLook(byte Feet = 0, byte Legs = 0, byte Body = 0, byte Neck = 0, byte Pack = 0, byte Hair = 0, byte Hat = 0, byte Cloak = 0, byte Skin = 0, byte HairColour = 0, byte Eyes = 0)
{
    /// <summary>Nothing of a layer.</summary>
    public const byte None = 255;

    /// <summary>The player with nothing worn: their own hair and goggles, coat, scarf and boots, and their pack.</summary>
    public static FigureLook Player => default;

    /// <summary>The player in the hot spring: a towel on their head, their shoulders bare.</summary>
    public static FigureLook Bathing { get; } = new(Body: FigureWears.Number(FigureLayer.Body, "skin"), Neck: None, Pack: None, Hat: FigureWears.Number(FigureLayer.Hat, "towel"));

    /// <summary>True under a broad brim: a flame is held further off.</summary>
    internal bool Brimmed => FigureWears.Brimmed(Hat);

    /// <summary>This look with something put on: each layer the item has a piece for.</summary>
    public FigureLook With(ushort item) => FigureWears.Of(item) is { } wear ? wear.On(this) : this;

    /// <summary>The player with what they wear on their head, body and legs (Items.None for nothing), and whether the cloak of ravens is about their shoulders. What has no picture of its own as worn is not seen.</summary>
    public static FigureLook Wearing(ushort head, ushort body, ushort legs, bool ravens = false) => Player.With(head).With(body).With(legs).With(ravens ? Items.RavenCloak : Items.None);
}
