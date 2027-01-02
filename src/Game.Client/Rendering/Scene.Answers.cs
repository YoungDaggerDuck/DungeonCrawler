// The Underglow answers whoever walks in it (the owner, 1 January 2027: "mushroom cave and snow place look a bit like walking on a picture"; Scene.cs is the hub): each step sends a ring of light out through the threads in its earth; and a cap that is brushed nods (Life/Rustling.cs), shines up, lets go a few
// spores, and the light goes on from it to the caps round about. How bright that makes a place is asked of TempleView.Answer. It is the client's own, by the clock and where it began; nothing of it is saved, and it decides nothing.

using Engine;
using Engine.Graphics;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // Where a ring began, when, and how strong it was; and a handful of spores that were let go.
    record struct Began(double At, double X, double Y, double Strong);

    readonly Began[] rings = new Began[12], letGo = new Began[24];
    int ringsMade, letGoMade;
    double answersClock;

    const double SporesFor = 2.3;
    const int SporesAtOnce = 9;

    /// <summary>Whether what grows at a tile is of the Underglow: it nods, and answers.</summary>
    public static bool Answers(ushort kind) => kind is >= Tiles.GreatCap and <= Tiles.PaleFern;

    /// <summary>Somebody brushed what grows at a tile, and how hard (Life/Rustling.cs).</summary>
    public void Brushed(World world, int tx, int ty, double hard)
    {
        ushort kind = world.GetTile(TileLayer.Object, tx, ty);
        if (!Answers(kind)) return;
        (double x, double y) = ((tx + 0.5) * World.TS, (ty + 0.8) * World.TS);
        rings[ringsMade++ % rings.Length] = new Began(answersClock, x, y, Math.Min(1, 0.55 + 0.5 * hard));
        letGo[letGoMade++ % letGo.Length] = new Began(answersClock, x, y - (kind < Tiles.SmallCaps ? 22 : kind < Tiles.Puffball ? 8 : 5), Math.Min(1, 0.6 + 0.5 * hard));
    }

    // A foot on the threads: a small ring.
    void OnThreads(double clock, double x, double y, double large)
    {
        if (large < 0.6) return;
        rings[ringsMade++ % rings.Length] = new Began(clock, x, y, 0.5 * large);
    }

    void AddAnswers(World world, double clock)
    {
        answersClock = clock;
        if (!glowNear) return;
        foreach (ref readonly Began ring in rings.AsSpan())
        {
            double since = clock - ring.At;
            if (ring.Strong <= 0 || since < 0 || since > TempleView.AnswersFor || OffScreen(ring.X, ring.Y, 6 * World.TS)) continue;
            Temple.Rings.Add(new TempleView.Ring(ring.X, ring.Y, since, ring.Strong));
        }
        foreach (ref readonly Began one in letGo.AsSpan())
        {
            double since = clock - one.At;
            if (one.Strong <= 0 || since < 0 || since > SporesFor || OffScreen(one.X, one.Y, 30)) continue;
            int own = (int)(one.X * 7 + one.Y * 131 + one.At * 60);
            Rgba tone = sporeTones[TerrainPainter.UnderglowHue(Num.FloorToInt(one.X / World.TS), Num.FloorToInt(one.Y / World.TS))];
            for (int k = 0; k < SporesAtOnce; k++)
            {
                // Out in a puff, soon slow, then up and away as the others go.
                double waits = 0.12 * Hash.Hash2(own, k, 0x5E91), t = since - waits, lasts = SporesFor - waits - 0.7 * Hash.Hash2(own, k, 0x5E92);
                if (t < 0 || t > lasts) continue;
                double turn = 2 * Math.PI * Hash.Hash2(own, k, 0x5E93), far = (7 + 9 * Hash.Hash2(own, k, 0x5E94)) * (1 - Math.Exp(-3.2 * t));
                double x = one.X + far * Math.Cos(turn) + 2.5 * Math.Sin(t * 2.6 + k), y = one.Y + 0.6 * far * Math.Sin(turn) - 9 * t;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(y), tone, 0.95 * one.Strong * Math.Min(1, 8 * t) * Math.Clamp((lasts - t) / 0.7, 0, 1), k % 4 == 0 ? 2 : 1));
            }
        }
    }
}
