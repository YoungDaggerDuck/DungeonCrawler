// Fish that live in a bowl (decision 0159; Scene.cs is the hub): bowls stand in somebody's room, or wherever the player has set one down. Which fish is in one is Game.Sim's to say (Bowls); where in its water it is just now is told here from the clock alone, and decides nothing.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    void AddBowls(GameSession session, double clock)
    {
        int x0 = Num.FloorToInt((PlayerX - seenX) / World.TS) - 1, x1 = Num.FloorToInt((PlayerX + seenX) / World.TS) + 1, y0 = Num.FloorToInt((PlayerY - seenY) / World.TS) - 1, y1 = Num.FloorToInt((PlayerY + seenY) / World.TS) + 2;
        for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                ushort tile = session.World.GetTile(TileLayer.Object, tx, ty);
                if (Nets.IsDome(tile)) AddDome(session, tx, ty, clock);
                else if (tile == Tiles.FireflyLamp) AddJar(tx, ty, clock);
                if (tile != Tiles.FishBowl) continue;
                double x = (tx + 0.5) * World.TS, y = (ty + 1) * World.TS;
                int id = 3_200_000 + (ty & 511) * 512 + (tx & 511);
                if (Bowls.In(session.World.GetState(TileLayer.Object, tx, ty)) is { } fish) Swims(fish, x, y - 7, 1.6, 0.9, clock + 13.7 * Hash.Hash2(tx, ty, 77), y + 0.3, id);
                PixelCanvas front = art.Fish.Glass(1);
                Movers.Add(new Mover { Picture = front, OriginX = front.Width / 2, OriginY = front.Height, X = x, Y = y, Depth = y + 0.4, Order = 2, Id = id + 1 });
            }
    }

    // A fish in its water about a place, so many pixels to each side and up and down. It goes over, stands a while, turns and comes back; what lives on the bottom hardly leaves its place.
    void Swims(FishKind fish, double x, double y, double wide, double high, double t, double depth, int id)
    {
        double pace = fish.Creeps ? 0.10 : 0.30 / (0.7 + 0.3 * fish.Weight), a = t * pace, turn = a - Math.Floor(a), way = turn < 0.5 ? 1 : -1, over = Smooth((turn < 0.5 ? turn : turn - 0.5) * 2 * 1.35);
        double at = way > 0 ? -1 + 2 * over : 1 - 2 * over, up = fish.Creeps ? high : high * Math.Sin(t * 0.9 + 1.3 * Math.Sin(t * 0.37));
        PixelCanvas picture = art.Fish.Tiny(fish, way < 0);
        Movers.Add(new Mover { Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height / 2, X = x + Math.Round(wide * at), Y = y + Math.Round(up), Depth = depth, Order = 2, Id = id });
    }
}
