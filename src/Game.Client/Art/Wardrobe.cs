// The pictures of the player in what they wear (decision 0177): each is laid together from its layers when it is first wanted (FigureParts.cs), and kept for as long as that outfit is one of the last few they had on. So however much there is to wear, and in however many ways, it takes no more room than a handful of outfits do. The art
// library asks it.

using Engine.Graphics;
using Game.Sim;

namespace Game.Art;

public sealed class Wardrobe
{
    /// <summary>How many outfits are kept: the one that is worn, and those it was changed from.</summary>
    public const int Kept = 6;

    // What has been made of one.
    sealed class Outfit
    {
        public readonly Dictionary<(Heading Heading, FigurePose Pose, FigurePose Legs, int Up), Picture> Figures = [];
        public readonly Dictionary<(Heading Heading, FigurePose Pose, FigurePose Legs, int Up), Picture?> Fists = [];
        public readonly Dictionary<(Heading Heading, FigurePose Pose, FigurePose Legs, int Up), Picture?> Reaches = [];
        public readonly Dictionary<(PixelCanvas Tool, int Left, int Top, Heading Heading, FigurePose Pose, FigurePose Legs, int Up), PixelCanvas> Behind = [];
        public readonly Dictionary<(Heading Heading, FigurePose Legs, int Up), Picture> Bearers = [];
        public readonly SettleMap?[] Maps = new SettleMap?[4];
        public long Worn;
    }

    readonly Dictionary<FigureLook, Outfit> outfits = [];
    readonly SettleField field = new();
    FigureLook lately;
    Outfit? worn;
    long clock;

    public FigureParts Parts { get; } = new();

    /// <summary>How many pictures have been made so far, and how many outfits are kept: tests watch them.</summary>
    public int Made { get; private set; }
    public int Outfits => outfits.Count;

    /// <summary>True once after an outfit was let go: whatever was made from its pictures can go too.</summary>
    public bool LetGo { get; set; }

    Outfit Of(in FigureLook look)
    {
        if (worn != null && look == lately) return worn;
        if (!outfits.TryGetValue(look, out Outfit? outfit))
        {
            if (outfits.Count >= Kept)
            {
                FigureLook oldest = default;
                long first = long.MaxValue;
                foreach ((FigureLook other, Outfit its) in outfits)
                    if (its.Worn < first) (oldest, first) = (other, its.Worn);
                outfits.Remove(oldest);
                LetGo = true;
            }
            outfits[look] = outfit = new Outfit();
        }
        outfit.Worn = ++clock;
        (lately, worn) = (look, outfit);
        return outfit;
    }

    /// <summary>The player as they are dressed, facing a way and doing something; their legs may do another thing, and a step lifts what is over them so many pixels.</summary>
    public Picture Figure(in FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up)
    {
        Outfit outfit = Of(look);
        if (!outfit.Figures.TryGetValue((heading, pose, legs, up), out Picture? picture))
        {
            outfit.Figures[(heading, pose, legs, up)] = picture = Parts.Whole(look, heading, pose, legs, up);
            Made++;
        }
        return picture;
    }

    /// <summary>Their hand that holds something, to be laid over what it holds; nothing if it is not seen.</summary>
    public Picture? Fist(in FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up)
    {
        Outfit outfit = Of(look);
        if (!outfit.Fists.TryGetValue((heading, pose, legs, up), out Picture? picture))
        {
            outfit.Fists[(heading, pose, legs, up)] = picture = Parts.Fist(look, heading, pose, legs, up);
            Made++;
        }
        return picture;
    }

    /// <summary>What of them reaches out past their own breadth as they use something, to be laid over a block close beside them; nothing if nothing does.</summary>
    public Picture? Reach(in FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up)
    {
        Outfit outfit = Of(look);
        if (!outfit.Reaches.TryGetValue((heading, pose, legs, up), out Picture? picture))
        {
            outfit.Reaches[(heading, pose, legs, up)] = picture = Parts.Reach(look, heading, pose, legs, up);
            Made++;
        }
        return picture;
    }

    /// <summary>What is seen of a tool that is behind them: all of it but what they hide. Its top left lies so far from their feet, over 0 to the east and down.</summary>
    public PixelCanvas Behind(in FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up, PixelCanvas tool, int left, int top)
    {
        Picture figure = Figure(look, heading, pose, legs, up);
        Outfit outfit = Of(look);
        if (!outfit.Behind.TryGetValue((tool, left, top, heading, pose, legs, up), out PixelCanvas? picture))
        {
            picture = tool.Clone();
            for (int y = 0; y < tool.Height; y++)
                for (int x = 0; x < tool.Width; x++)
                    if (figure.Colour.GetPacked(x + left + figure.OriginX, y + top + figure.OriginY) != 0) picture.SetPixel(x, y, Rgba.Clear);
            outfit.Behind[(tool, left, top, heading, pose, legs, up)] = picture;
            Made++;
        }
        return picture;
    }

    /// <summary>The player with a torch held up, standing or walking, and what the flame's light does to them (FigureArt.Bearing).</summary>
    public Picture Bearing(in FigureLook look, Heading heading, FigurePose legs, int up)
    {
        Outfit outfit = Of(look);
        if (!outfit.Bearers.TryGetValue((heading, legs, up), out Picture? picture))
        {
            outfit.Bearers[(heading, legs, up)] = picture = FigureArt.Bearing(Parts, look, heading, legs, up);
            Made++;
        }
        return picture;
    }

    /// <summary>Where things settle on the player in what they wear, seen from one side (SettleMap.cs).</summary>
    public SettleMap Map(in FigureLook look, Heading heading)
    {
        Outfit outfit = Of(look);
        if (outfit.Maps[(int)heading] is { } known) return known;
        Parts.Fill(field, look, heading, FigurePose.Stand, FigurePose.Stand);
        return outfit.Maps[(int)heading] = new SettleMap(field);
    }

    /// <summary>What settling needs to know of the player in one moment. It is filled again at the next asking.</summary>
    public SettleField Moment(in FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up)
    {
        Parts.Fill(field, look, heading, pose, legs, up);
        return field;
    }
}
