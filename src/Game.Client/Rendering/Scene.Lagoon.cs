// The warm lagoon as it moves (decision 0176; Scene.cs is the hub; the look is tools/mockups/borderland2.py's, Lagoon): steam that rises off it in soft puffs, one after another, grows and is gone; and who bathes in it. The beasts of either land lie in it side by side, up to their bellies, and do
// nothing: they breathe, and look up now and then, and turn. They are the client's alone, as gulls and crabs are (decision 0101): which of them lie where is told by the lagoon's own place. What the water does round them, and round its stones, is OpenWater.Things.cs's.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // Who lies in a lagoon: which beast, where, and a number of its own.
    readonly record struct Bather(ushort Kind, double X, double Y, int Own);

    readonly Dictionary<OpenWater, Bather[]> bathers = [];

    /// <summary>How many beasts lie in the lagoons near: for tests to read.</summary>
    public int Bathing { get; private set; }

    // How far the water comes up them, in rows of their picture; how near another, a stone, a fall or the shore one lies, in pixels; and to how many tiles of water there is one.
    const int BathersDeep = 2, BathersApart = 54, BathersClear = 22, BathersOneTo = 48;

    static readonly ushort[] bathes = [Creatures.Mossback, Creatures.Cinderback, Creatures.Plateback, Creatures.Hornback, Creatures.Slagback];

    void AddLagoons(GameSession session, double clock)
    {
        Bathing = 0;
        // (By index: a foreach over a list behind an interface would make an enumerator each frame.)
        for (int w = 0; w < Waters.Count; w++)
        {
            OpenWater water = Waters[w];
            if (!Tiles.IsWarm(water.Kind) || !water.Ready) continue;
            if (!bathers.TryGetValue(water, out Bather[]? here))
            {
                if (bathers.Count > 8) bathers.Clear();
                // (A hot spring is for people.)
                bathers[water] = here = water.Kind is Tiles.HotSpring or Tiles.ScaldWater ? [] : WhoBathes(session.World, water);
            }
            water.Bathers.Clear();
            foreach (Bather bather in here) Bathe(water, bather, clock);
            // One puff to every six tiles or so; a hot spring has a good many more, and they are thicker.
            bool hot = water.Kind is Tiles.HotSpring or Tiles.ScaldWater;
            int many = Math.Min(60, hot ? water.Tiled * 2 / 5 : water.Tiled / 6);
            if (water.Kind == Tiles.HotSpring) SteepsIn(session, water, clock);
            for (int k = 0; k < many; k++)
            {
                double u = Wrapped(clock * 0.10 + Hash.Hash2(k, water.TileX, 0x5B21)), x = water.Left + Hash.Hash2(k, water.TileX, 0x5B22) * water.Wide, y = water.Top + Hash.Hash2(k, water.TileY, 0x5B23) * water.High;
                if (Math.Abs(x - PlayerX) > seenX + 30 || Math.Abs(y - PlayerY) > seenY + 60 || !water.Wet(x, y)) continue;
                Puff(art.Steams, x + 6 * Math.Sin(u * 5 + k) * u, y - 46 * u, 4 + 13 * u, (hot ? 0.27 : 0.17) * Math.Pow(Math.Sin(Math.PI * u), 0.8), k);
            }
        }
    }

    // Who lies in a lagoon, and where: places of its deep water by its own numbers, each clear of the others, of its stones and pads and of the fall.
    static Bather[] WhoBathes(World world, OpenWater water)
    {
        var luck = new Mulberry32(Hash.Bits(water.TileX, water.TileY, 0x5B30));
        var here = new List<Bather>();
        int wanted = Math.Clamp(water.Tiled / BathersOneTo, 1, 4), first = luck.Below(bathes.Length);
        for (int tries = 0; tries < 200 && here.Count < wanted; tries++)
        {
            double x = water.Left + luck.Between(0.0, 1.0) * water.Wide, y = water.Top + luck.Between(0.0, 1.0) * water.High;
            bool free = true;
            for (int k = 0; k < 12 && free; k++) free = water.Wet(x + 1.3 * BathersClear * Math.Cos(k * Math.PI / 6), y - 4 + 0.8 * BathersClear * Math.Sin(k * Math.PI / 6));
            for (int ty = Num.FloorToInt(y / World.TS) - 1; ty <= Num.FloorToInt(y / World.TS) + 1 && free; ty++)
                for (int tx = Num.FloorToInt(x / World.TS) - 1; tx <= Num.FloorToInt(x / World.TS) + 1 && free; tx++) free = world.GetTile(TileLayer.Object, tx, ty) == Tiles.None;
            for (int up = 0; up < 5 && free; up++) free = world.GetTile(TileLayer.Wall, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS) - up) == Tiles.None;
            foreach (Bather other in here) free &= Math.Abs(other.X - x) + 1.4 * Math.Abs(other.Y - y) > BathersApart;
            // One of the moss, one of the ash, and so on by turns.
            if (free) here.Add(new Bather(bathes[(first + here.Count) % bathes.Length], Math.Floor(x), Math.Floor(y), luck.Below(1000)));
        }
        return [.. here];
    }

    void Bathe(OpenWater water, Bather bather, double clock)
    {
        if (Math.Abs(bather.X - PlayerX) > seenX + 40 || Math.Abs(bather.Y - PlayerY) > seenY + 40) return;
        Bathing++;
        // Which way it looks: another now and then, some eighteen seconds each, never all of them at once.
        double own = bather.Own * 0.173, turn = clock / 18 + own;
        Heading heading = (Hash.Below((int)Math.Floor(turn), bather.Own, 0x5B31, 5)) switch { 0 => Heading.South, 1 or 2 => Heading.East, _ => Heading.West };
        BackPose pose = Math.Sin(2 * Math.PI * (clock / 3.4 + own)) > 0 ? BackPose.Breath : BackPose.Stand;
        Picture picture = art.Back(bather.Kind).Of(heading, pose);
        double bob = Math.Round(0.6 + 0.6 * Math.Sin(clock * 0.9 + own));
        Movers.Add(new Mover { Picture = picture.Colour, Glow = picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = bather.X, Y = bather.Y, H = -bob, Sunk = BathersDeep + (int)bob, Order = 3, Id = -1 - bather.Own });
        water.Bathers.Add((bather.X, bather.Y - BathersDeep - 1, picture.Width / 2.0 + 2.5));
        if (BackArt.Of(bather.Kind) == BackStuff.Fire) Lights.Add(new MovingLight { X = bather.X, Y = bather.Y - 4, Reach = 3.0, Colour = CinderLight, Strength = 0.62 + 0.06 * Math.Sin(clock * 2.4 + own) });
    }
}
