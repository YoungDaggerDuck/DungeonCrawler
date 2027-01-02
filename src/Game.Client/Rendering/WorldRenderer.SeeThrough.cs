// What the player stands behind is seen through (decision 0199; WorldRenderer.cs is the hub): a tree, a crag, a pillar, a basalt stand, whatever is tall enough to hide them, the whole of it. What stands is drawn whole or not at all, whichever first, since a pixel's depth says what is before what; so what
// is seen through is left out there, and drawn after all of that, the farthest first, hidden by what stands before it and hiding nothing. It fades as the player goes in behind it and out again, by how far they are in, and nothing is kept for it. (Until 29 December 2026 every other pixel of a crown was
// dropped. The owner: "I want trees etc. to just have regular transparency when behind them instead of this pixel stuff", and then: "Also transparent trunk - just whole tree - looks better".)

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    /// <summary>Whether what the player stands behind is seen through: the game's setting (Look.SeesThrough), which a test may turn off. For the player alone: a critter behind a tree is hidden still.</summary>
    public bool SeesThrough { get; init; } = Look.SeesThrough;

    /// <summary>How many things the last frame drew seen through.</summary>
    public int SeenThrough { get; private set; }

    // How far in behind something the player is once it is as clear as it gets, in art pixels; and how tall a thing is that hides them.
    const double ClearBy = 7;
    const int Hides = 36;

    readonly List<Standing> clear = [];

    /// <summary>How clearly what is behind something is seen through it by the player, whose feet are at a place, where it is a box that stands on a base line: 0 if they are not behind it, and 1 - Look.SeenThrough at the most.</summary>
    public static float ClearFor(double feetX, double feetY, double left, double top, double wide, double baseY)
    {
        double across = Math.Min(feetX + FigureArt.FrameWidth / 2.0 - left, left + wide - (feetX - FigureArt.FrameWidth / 2.0)), into = Math.Min(across, feetY - top);
        if (feetY >= baseY || into <= 0) return 0;
        double t = Math.Min(1, into / ClearBy);
        return (float)((1 - Look.SeenThrough) * (t * t * (3 - 2 * t)));
    }

    /// <summary>Whether something is seen through while the player stands behind it: whatever is taller than they are. Not a door, nor what hangs on a wall, nor what is too narrow to hide anybody.</summary>
    public static bool HidesThem(ushort kind, Picture picture) =>
        picture.OriginY >= Hides && (picture.Width >= Look.TS - 2 || Tiles.IsBroad[kind]) && !Tiles.IsDoor(kind) && !ObjectArt.OnWall(kind);

    // The same of something that stands on a tile. A part of a thing over several tiles is as clear as all of it.
    float ClearFor(in StandingTile obj, Picture picture, double feetX, double feetY)
    {
        double left = obj.X * TS + TS / 2 - picture.OriginX, wide = picture.Width;
        if (Tiles.IsBroad[obj.Kind])
        {
            int east = Tiles.PartOf(obj.Kind, world.GetState(TileLayer.Object, obj.X, obj.Y)).East;
            (left, wide) = ((obj.X - east) * TS, Tiles.Of(obj.Kind).Wide * TS);
        }
        // (Whoever opens a chest stands beside it, as they do at a bed: only what is over them hides them, not what stands at their side.)
        if (Tiles.IsChest[obj.Kind] || Tiles.IsBed(obj.Kind) && wide > TS) (left, wide) = (left + TS / 2, wide - TS);
        else if (obj.Kind is Tiles.SeaCragWest or Tiles.SeaCragEast) (left, wide) = ((obj.Kind == Tiles.SeaCragWest ? obj.X : obj.X - 1) * TS, 2 * TS);
        return ClearFor(feetX, feetY, left, (obj.Y + 1) * TS - picture.OriginY, wide, (obj.Y + 1) * TS);
    }

    // Over all that is whole: what is seen through, the farthest first.
    void DrawSeenThrough(double south, double span, int s)
    {
        if (SeenThrough == 0) return;
        clear.Clear();
        foreach (Standing item in standing)
            if (item.Clear > 0) clear.Add(item);
        clear.Sort(static (a, b) => a.BaseY != b.BaseY ? a.BaseY.CompareTo(b.BaseY) : a.Dx.CompareTo(b.Dx));
        renderer.Depth = DepthMode.Read;
        foreach (Standing item in clear)
        {
            renderer.Z = (south - item.BaseY) / span;
            renderer.Alpha = 1 - item.Clear;
            DrawLit(item, s);
            if (item.Side != 0) DrawSide(item, s);
        }
        renderer.Alpha = 1;
    }
}
