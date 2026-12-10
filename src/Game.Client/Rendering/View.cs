// Where the world lands on the screen in one frame (engine guide §5.1): the size of the screen in window
// pixels, the scale S (window pixels to one art pixel, a whole number), and the camera's corner in window
// pixels. Camera.cs makes one each frame; everything that draws, and the pointer, reads it.
//
//   sx = x·S − CamX        sy = (y − h)·S − CamY
//
// A step north and a step up move a thing the same way up the screen.

using Engine;
using Game.Art;
using Game.Worlds;

namespace Game.Rendering;

public readonly record struct View(int Width, int Height, int S, int CamX, int CamY)
{
    const int TS = World.TS;

    /// <summary>The edges of the screen on the ground, in art pixels.</summary>
    public double Left => CamX / (double)S;
    public double Top => CamY / (double)S;
    public double Right => (CamX + Width) / (double)S;
    public double Bottom => (CamY + Height) / (double)S;

    /// <summary>Where a tile's left edge and top edge land. Tiles sit exactly on the art-pixel grid.</summary>
    public int TileX(int tx) => tx * TS * S - CamX;
    public int TileY(int ty) => ty * TS * S - CamY;

    /// <summary>Where something that moves lands: on a whole window pixel, which is smoother than a whole art pixel at a large S.</summary>
    public int MoverX(double x) => Num.RoundToInt(x * S) - CamX;
    public int MoverY(double y) => Num.RoundToInt(y * S) - CamY;

    /// <summary>Where a speck lands: on a whole art pixel.</summary>
    public int SpeckX(double x) => Num.RoundToInt(x) * S - CamX;
    public int SpeckY(double y) => Num.RoundToInt(y) * S - CamY;

    /// <summary>The place on the ground, in art pixels, under a point of the screen.</summary>
    public (double X, double Y) GroundAt(double screenX, double screenY) => ((screenX + CamX) / S, (screenY + CamY) / S);

    /// <summary>
    /// The tile a pointer is on (engine guide §5.5). A wall's top is drawn WallH higher than the ground it
    /// stands on, so the row a wall's top would be in is tried first; if that tile holds no wall, the
    /// pointer is on the ground, or on the front face of the wall in that row.
    /// </summary>
    public (int X, int Y) TileAt(World world, double screenX, double screenY)
    {
        (double gx, double gy) = GroundAt(screenX, screenY);
        int tx = Num.FloorToInt(gx / TS);
        int raised = Num.FloorToInt((gy + Look.WallH) / TS);
        return world.IsWall(tx, raised) ? (tx, raised) : (tx, Num.FloorToInt(gy / TS));
    }
}
