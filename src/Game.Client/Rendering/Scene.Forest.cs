// The waystones of the forest path (decision 0131, tools/mockups/forest.py; Scene.cs is the hub): the sign on one lights as somebody comes near it, and goes out behind them. It is the client's alone.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How far off one begins to light, in pixels.
    const double WayLight = 104;

    static readonly Lazy<PixelCanvas[]> SignsLit = new(() => [.. ForestDrawings.Marks.Select(m => m.Lit.Colour())]);
    static readonly Rgba WaySign = new(110, 255, 242);

    void AddWaystones(GameSession session)
    {
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS), far = (int)(WayLight / World.TS) + 1;
        for (int ty = py - far; ty <= py + far; ty++)
            for (int tx = px - far; tx <= px + far; tx++)
            {
                if (session.World.GetTile(TileLayer.Object, tx, ty) != Tiles.Waystone) continue;
                double x = (tx + 0.5) * World.TS, y = (ty + 1) * World.TS, d = Math.Sqrt((x - PlayerX) * (x - PlayerX) + (y - PlayerY) * (y - PlayerY)), lit = Math.Clamp(1.3 - d / 80, 0, 1);
                if (lit <= 0) continue;
                int which = session.World.GetState(TileLayer.Object, tx, ty) % ForestDrawings.Marks.Length;
                Drawing sign = ForestDrawings.Marks[which].Lit;
                PixelCanvas shown = SignsLit.Value[which];
                Lights.Add(new MovingLight { X = x, Y = y - 18, Reach = 5, Colour = WaySign, Strength = 0.55 * lit });
                // The sign itself, once it is well lit.
                if (lit > 0.35) Movers.Add(new Mover { Picture = shown, Glow = shown, OriginX = sign.OriginX, OriginY = sign.OriginY, X = x, Y = y, Depth = y + 0.3, Order = 2, Id = 3_100_000 + which });
            }
    }
}
