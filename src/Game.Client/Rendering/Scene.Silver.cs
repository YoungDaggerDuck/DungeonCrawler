// The silver meadow as it moves (decision 0175; Scene.cs is the hub; the look is tools/mockups/borderland2.py's, Silver, which the owner approved on 27 December 2026: "Ashe blows up from grass"). At every step in silver grass ash is blown up behind the heels, in a low puff that drifts off, and flakes of it go higher; where the foot came
// down the grass is green for a while, for that is what is under the ash. A few flakes are always in the air over it, and embers sink out of the ember tree. What settles on whoever walks there is Scene.Settles.cs's.
//
// Whoever walks there does it: the player, a friend, a beast that comes after them, each by how large they are. Everything is a step that is kept for as long as something of it is seen, and worked out from how long ago it was; so nothing of it is left behind.

using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>For how long the grass is green where somebody trod; how long the ash they knocked off is in the air; and how many steps are kept.</summary>
    const double GreenFor = 9, AirFor = 3;
    const int StepsKept = 40;

    // A step in silver grass: when, where, which way, how large who took it is (the player 1), a number of its own, and whether the crown of a tree is before it: then what is blown up there is behind the leaves.
    record struct SilverStep(double At, double X, double Y, double WayX, double WayY, double Large, int Number, bool Hidden);

    readonly SilverStep[] silverSteps = new SilverStep[StepsKept];
    int silverTrod;

    // How far each body has gone since its last step, by its number: the player's steps are their own stride's.
    readonly Dictionary<int, (double X, double Y, double Way, int Foot)> strides = [];
    double strideOfPlayer;
    bool silverFoot;

    static readonly Rgba FlakeLight = new(240, 246, 250), FlakeCold = new(188, 202, 220), DriftTone = new(206, 216, 240), EmberTone = new(255, 150, 60);

    /// <summary>How many steps in silver grass are still to be seen: for tests to read.</summary>
    public int SilverStepsSeen { get; private set; }

    void AddSilver(GameSession session, double clock)
    {
        World world = session.World;
        SilverStepsSeen = 0;
        if (silverNear || snowNear || glowNear) TreadSilver(session, world, clock);
        AddSnow(world, clock);
        AddSnowWind(world, clock);
        AddMarsh(world, clock);
        AddSpores(world, clock);
        AddAnswers(world, clock);
        AddSparks(world, clock);
        AddSeafire(world, clock);
        for (int k = 0; k < StepsKept; k++)
        {
            SilverStep step = silverSteps[k];
            double ago = clock - step.At;
            if (step.Number == 0 || ago < 0 || ago > GreenFor) continue;
            SilverStepsSeen++;
            if (Math.Abs(step.X - PlayerX) > seenX + 24 || Math.Abs(step.Y - PlayerY) > seenY + 24) continue;
            double left = ago / GreenFor;
            Temple.Trodden.Add(new TempleView.Tread(step.X, step.Y, Math.Min(1, 0.35 + 5 * ago) * (1 - left * left), step.Large, step.Number));
            if (ago < AirFor && !step.Hidden) BlownUp(step, ago);
        }
        if (silverNear) AddDrifting(world, clock);
        foreach ((int x, int y) in emberTrees) AddEmbers(x, y, clock);
    }

    void TreadSilver(GameSession session, World world, double clock)
    {
        Player player = session.Player;
        // A foot of the player's comes down as a stride begins, as it is heard.
        if (player.Stride < strideOfPlayer)
        {
            silverFoot = !silverFoot;
            Tread(world, clock, PlayerX, PlayerY + player.Body.HalfH - 1, player.Body.X - player.PreviousX, player.Body.Y - player.PreviousY, 1, silverFoot);
        }
        strideOfPlayer = player.Stride;
        for (int k = 0; k < session.Mobs.All.Count; k++)
        {
            Mob mob = session.Mobs.All[k];
            if (!mob.Kind.Flies && mob.Alive) Strides(world, clock, mob.Id, mob.Body.X, mob.Body.Y + mob.Body.HalfH - 1, mob.Kind.Radius >= 0.45 ? 0.9 : 0.45);
        }
        if (session.Company.With is { } friend && session.Tavern.Find(friend.Kind.Who) == null) Strides(world, clock, Life.Settlings.Friend, friend.Body.X, friend.Body.Y + friend.Body.HalfH - 1, 1);
        if (strides.Count > 96) strides.Clear();
    }

    void Strides(World world, double clock, int who, double x, double y, double large)
    {
        if (!strides.TryGetValue(who, out (double X, double Y, double Way, int Foot) at))
        {
            strides[who] = (x, y, 0, 0);
            return;
        }
        double dx = x - at.X, dy = y - at.Y, way = Math.Sqrt(dx * dx + dy * dy);
        if (way > 3 * World.TS) at = (x, y, 0, at.Foot);
        else if (at.Way + way >= World.TS)
        {
            Tread(world, clock, x, y, dx, dy, large, (at.Foot & 1) == 0);
            at = (x, y, 0, at.Foot + 1);
        }
        else at = (x, y, at.Way + way, at.Foot);
        strides[who] = at;
    }

    void Tread(World world, double clock, double x, double y, double dx, double dy, double large, bool left)
    {
        int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
        if (world.GetTile(TileLayer.Ground, tx, ty) == Tiles.Snow) Imprint(world, clock, x, y, dx, dy, large, left);
        if (world.GetTile(TileLayer.Ground, tx, ty) == Tiles.Threadsoil && world.GetTile(TileLayer.Floor, tx, ty) == Tiles.None) OnThreads(clock, x, y, large);
        if (world.GetTile(TileLayer.Ground, tx, ty) != Tiles.SilverGrass || world.GetTile(TileLayer.Floor, tx, ty) != Tiles.None) return;
        double way = Math.Max(1e-6, Math.Sqrt(dx * dx + dy * dy)), side = (left ? 2.6 : -2.6) * large;
        (dx, dy) = (dx / way, dy / way);
        silverSteps[silverTrod % StepsKept] = new SilverStep(clock, x - dy * side, y + dx * side * 0.6, dx, dy, large, ++silverTrod, UnderACrown(world, x, y - 5));
    }

    // True if a tree that stands nearer has leaves before a place.
    bool UnderACrown(World world, double x, double y)
    {
        int px = Num.FloorToInt(x / World.TS), py = Num.FloorToInt(y / World.TS);
        for (int ty = py; ty <= py + 7; ty++)
            for (int tx = px - 5; tx <= px + 5; tx++)
            {
                ushort kind = world.GetTile(TileLayer.Object, tx, ty);
                if (kind is not (Tiles.EmberTree or Tiles.SilverTree or Tiles.SilverBirch) || (ty + 1) * World.TS <= y + 6) continue;
                if (Behind(art.Object(kind, ObjectArt.PictureAt(kind, tx, ty, 0)), x - (tx + 0.5) * World.TS, y - (ty + 1) * World.TS)) return true;
            }
        return false;
    }

    // What a foot knocks off: a low puff behind the heel that spreads and thins, and flakes that go higher and farther, all of it a little east as the air goes.
    void BlownUp(in SilverStep step, double ago)
    {
        int own = step.Number;
        for (int k = 0; k < 7; k++)
        {
            double u = ago / (0.70 + 0.7 * Hash.Hash2(k, own, 0x5B51)), turn = Math.Tau * Hash.Hash2(k, own, 0x5B52);
            if (u >= 1) continue;
            Puff(art.Ashes, step.X - step.WayX * (2 + 6 * u) + (3 + 6 * u) * Math.Cos(turn) * step.Large + 6 * u, step.Y - step.WayY * 3 * u + 2.2 * Math.Sin(turn) - (3 + 6 * Hash.Hash2(k, own, 0x5B53)) * Math.Pow(u, 0.7) * step.Large,
                (1.8 + 4.2 * u) * step.Large, 0.80 * Math.Pow(1 - u, 0.9), k + 7 * own);
        }
        int many = (int)(20 * step.Large);
        for (int k = 0; k < many; k++)
        {
            double u = (ago - 0.10 * Hash.Hash2(k, own, 0x5B54)) / (0.9 + 1.7 * Hash.Hash2(k, own, 0x5B55));
            if (u is <= 0 or >= 1) continue;
            double x = step.X - step.WayX * 3 + 9 * (Hash.Hash2(k, own, 0x5B56) - 0.5) + (8 + 26 * Hash.Hash2(k, own, 0x5B57)) * u + 2.5 * Math.Sin(u * 8 + k), y = step.Y - 1 - (10 + 24 * Hash.Hash2(k, own, 0x5B58)) * Math.Sin(Math.PI * Math.Min(1, 0.62 * u + 0.02)) + 2 * Math.Sin(u * 5 + 2 * k);
            (x, y) = (Math.Round(x), Math.Round(y));
            // None of it before their face.
            if (OverFace(x, y) || OverFace(x + 1, y)) continue;
            double strength = 0.95 * Math.Min(1, 9 * u) * Math.Pow(1 - u, 0.6);
            Rgba tone = Hash.Hash2(k, own, 0x5B59) < 0.5 ? FlakeLight : FlakeCold;
            Temple.Lights.Add(new TempleView.Point(x, y, tone, strength, 1, Lit: true));
            if (Hash.Hash2(k, own, 0x5B5A) < 0.55) Temple.Lights.Add(new TempleView.Point(x + 1, y, tone, 0.4 * strength, 1, Lit: true));
        }
    }

    // How far apart the flakes are that always float over a silver meadow, in pixels.
    const int DriftEvery = 40;

    // One to a square of the ground, that sinks and swings, comes and goes; only where there is silver grass under it.
    void AddDrifting(World world, double clock)
    {
        for (int cy = Num.FloorToInt((PlayerY - seenY) / DriftEvery); cy <= Num.FloorToInt((PlayerY + seenY) / DriftEvery); cy++)
            for (int cx = Num.FloorToInt((PlayerX - seenX) / DriftEvery); cx <= Num.FloorToInt((PlayerX + seenX) / DriftEvery); cx++)
            {
                double pace = 0.5 + Hash.Hash2(cx, cy, 0x5B61), x = (cx + Hash.Hash2(cx, cy, 0x5B62)) * DriftEvery + 13 * Math.Sin(clock * 0.6 * pace + 7 * Hash.Hash2(cx, cy, 0x5B63)), y = (cy + Wrapped(Hash.Hash2(cx, cy, 0x5B64) + clock * 4 * pace / DriftEvery)) * DriftEvery;
                double strength = 0.62 * Math.Pow(Math.Max(0, Math.Sin(clock * pace + 9 * Hash.Hash2(cx, cy, 0x5B65))), 1.5);
                if (strength < 0.05 || OverFace(x, y) || world.GetTile(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS)) != Tiles.SilverGrass) continue;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(y), DriftTone, strength, 1, Lit: true));
            }
    }

    // Embers that come loose of an ember tree and sink round it, glow and go out. And whoever stands behind it is seen through its crown, faintly: it stays whole.
    void AddEmbers(int tx, int ty, double clock)
    {
        double left = tx * World.TS + World.TS / 2.0 - 60, top = (ty + 1) * World.TS - 90, wide = 124, high = 120;
        if (Math.Abs(left + wide / 2 - PlayerX) > seenX + wide || Math.Abs(top + high / 2 - PlayerY) > seenY + high) return;
        for (int k = 0; k < 26; k++)
        {
            int own = tx * 31 + ty;
            double pace = 0.5 + Hash.Hash2(k, own, 0x5B71), x = left + Hash.Hash2(k, own, 0x5B72) * wide + 9 * Math.Sin(clock * 0.6 * pace + k), y = top + Wrapped(Hash.Hash2(k, own, 0x5B73) + clock * 9 * pace / high) * high, strength = 0.95 * Math.Pow(Math.Max(0, Math.Sin(clock * 1.6 * pace + k * 2.4)), 1.5);
            if (strength < 0.05 || OverFace(x, y)) continue;
            (x, y) = (Math.Round(x), Math.Round(y));
            Temple.Lights.Add(new TempleView.Point(x, y, EmberTone, strength));
            if (Hash.Hash2(k, own, 0x5B74) >= 0.35) continue;
            foreach ((int dx, int dy) in Beside) Temple.Lights.Add(new TempleView.Point(x + dx, y + dy, EmberTone, 0.35 * strength));
        }
        double foot = (ty + 1) * World.TS, middle = (tx + 0.5) * World.TS;
        if (PlayerY > foot - 2 || PlayerY < foot - 110 || Math.Abs(PlayerX - middle) > 76) return;
        Picture tree = art.Object(Tiles.EmberTree, ObjectArt.PictureAt(Tiles.EmberTree, tx, ty, 0));
        // Of their head and their middle, whichever is behind a leaf of it.
        if (!Behind(tree, PlayerX - middle, PlayerY - 12 - foot) && !Behind(tree, PlayerX - middle, PlayerY - foot)) return;
        foreach (ref Mover mover in CollectionsMarshal.AsSpan(Movers))
            if (mover.Order == WorldRenderer.PlayerOrder) mover.Seen = SeenThroughEmbers;
    }

    // Its leaves are brighter than a cherry's: whoever is behind them is seen a little more clearly.
    const double SeenThroughEmbers = 0.66;

    static readonly (int, int)[] Beside = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    static bool Behind(Picture of, double x, double y) => of.Colour.GetPixel((int)Math.Round(x) + of.OriginX, (int)Math.Round(y) + of.OriginY).A > 0;
}
