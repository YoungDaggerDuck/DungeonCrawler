// The player asleep in a bed of their own, and what they left where they fell, as a frame shows them (decisions 0209 and 0210; Scene.cs is the hub; Game.Sim's Rest and Packs say what): their head on the pillow, letters of sleep that go up from it, and light as they wake; a rucksack with its lantern burning, which lights the ground round it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How long a letter of sleep takes to go up, and how long after one another they do, in seconds.
    const double SnoreTakes = 1.5, SnoreApart = 0.55;

    static readonly Rgba[] SnoreTones = [Rgba.Hex("#e8eeff"), Rgba.Hex("#a9bdf2")];
    static readonly string[] SnoreLetter = ["####", "..#.", ".#..", "####"];

    void AttachRest(GameSession session)
    {
        session.Rest.Told += (moment, x, y) =>
        {
            flowerClock = session.Clock;
            if (moment != RestMoment.Morning) return;
            for (int k = 0; k < 14; k++) Sparkle(x, y - 26, 18, 16, k % 2 == 0 ? HeartReds : CoinLights, 1.6);
        };
        session.Packs.Tossed += toss => tosses.Add((toss, session.Clock + Chests.TossApart * Math.Min(toss.Nth, Chests.TossMost) * GameSession.Tick));
    }

    // The player where they lie. It says whether that is what is seen of them.
    bool AddAsleep(GameSession session, double between)
    {
        if (!session.Rest.Holds) return false;
        (int x, int y) = session.Rest.Bed;
        ushort bed = session.World.GetTile(TileLayer.Object, x, y);
        if (!Tiles.IsBed(bed)) return false;
        Picture head = art.Asleep;
        double fx = (x + Tiles.Of(bed).Wide / 2.0) * World.TS, fy = (y + 1) * World.TS, chin = fy - ObjectArt.PillowOf(bed), t = session.Rest.SleepsFor + (between - 1) * GameSession.Tick;
        Movers.Add(new Mover { Picture = head.Colour, OriginX = head.OriginX, OriginY = head.OriginY, X = fx, Y = chin, Depth = fy + 0.5, Order = WorldRenderer.PlayerOrder });
        for (int k = 0; k < 6; k++)
        {
            double v = (t - 0.5 - k * SnoreApart) / SnoreTakes;
            if (v is <= 0 or >= 1) continue;
            double px = fx + 9 + 9 * v + 2 * Math.Sin(v * 7 + k), py = chin - 16 - 20 * v, much = Math.Sin(Math.PI * v);
            for (int r = 0; r < SnoreLetter.Length; r++)
                for (int c = 0; c < SnoreLetter[r].Length; c++)
                    if (SnoreLetter[r][c] == '#') Temple.Lights.Add(new TempleView.Point(Math.Round(px) + c, Math.Round(py) + r, SnoreTones[r < 2 ? 0 : 1], much, 1, true));
        }
        return true;
    }

    // The last one that was left while somebody looked on, and since when it lies there: it is seen to come down.
    (int Id, double Since) left = (0, 0);
    int packsSeen;

    // How high over the ground something is that was let fall so many seconds ago: down, and up again a little.
    static double Falling(double t) => t < 0.28 ? 15 * (1 - t / 0.28 * (t / 0.28)) : t < 0.46 ? 3.4 * Math.Sin(Math.PI * (t - 0.28) / 0.18) : 0;

    void AddPacks(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        if (session.Packs.All.Count > packsSeen && !session.Player.Alive) left = (session.Packs.All[^1].Id, clock);
        packsSeen = session.Packs.All.Count;
        for (int at = 0; at < session.Packs.All.Count; at++)
        {
            Pack pack = session.Packs.All[at];
            if (Math.Abs(pack.X - PlayerX) > Rings.Ready * World.TS || Math.Abs(pack.Y - PlayerY) > Rings.Ready * World.TS) continue;
            Picture look = art.Pack;
            Movers.Add(new Mover
            {
                Picture = look.Colour, Glow = look.Glow, OriginX = look.OriginX, OriginY = look.OriginY, X = pack.X, Y = pack.Y, H = pack.Id == left.Id ? Falling(clock - left.Since) : 0, Order = 1, Id = 3_400_000 + pack.Id, Cast = look.Cast, CastX = -look.OriginX, CastY = -look.OriginY,
            });
            (double lx, double ly) = (pack.X + 11, pack.Y - 6);
            Lights.Add(new MovingLight { X = lx, Y = ly, Reach = 6.4, Colour = LanternLight, Strength = 0.92 + 0.04 * Math.Sin(clock * 9 + pack.Id) * Math.Sin(clock * 3.1), HaloRadius = 15, HaloHeight = 12 });
        }
    }
}
