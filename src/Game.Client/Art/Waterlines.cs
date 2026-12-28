// The waterlines of what stands in a sea (decision 0167; Waterline.cs says what one is): each told from its thing's own picture when it is first asked for, and kept by the thing's kind and which of its pictures that is. A sea has one of these.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class Waterlines
{
    readonly Dictionary<(ushort Kind, int Picture), Waterline> told = [];

    /// <summary>
    /// Where what stands in water at a tile meets it: how far across from the middle of its tile's south edge that picture's foot lies, and how many tiles east of it the tile is that speaks for all of the thing (a crag is one thing over
    /// two tiles, and its west one speaks for both).
    /// </summary>
    public (Waterline Line, int Across, int Tile) At(ushort kind, int x, int y)
    {
        int picture = ObjectArt.PictureAt(kind, x, y, 0);
        bool crag = kind is Tiles.SeaCragWest or Tiles.SeaCragEast;
        (ushort Kind, int Picture) key = crag ? (Tiles.SeaCragWest, picture % ObjectArt.CragDesigns) : (kind, picture);
        if (!told.TryGetValue(key, out Waterline? line)) told[key] = line = crag ? OfCrag(key.Picture) : Of(kind, picture);
        return (line, !crag ? 0 : kind == Tiles.SeaCragWest ? Look.TS / 2 : -Look.TS / 2, kind == Tiles.SeaCragEast ? -1 : 0);
    }

    static Waterline OfCrag(int design)
    {
        (PixelCanvas colour, int footX, int footY) = ObjectArt.WholeCrag(design);
        return Waterline.Of(colour, footX, footY);
    }

    static Waterline Of(ushort kind, int picture)
    {
        Picture painted = ObjectArt.Paint(kind, picture);
        return Waterline.Of(painted.Colour, painted.OriginX, painted.OriginY);
    }
}
