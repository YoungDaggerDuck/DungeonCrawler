// Bounce caps (Sites.cs is the hub; decision 0222): low broad mushrooms that give as somebody steps on one and throw them, the way they were going, three tiles and more; over a hole or water as far as the other side; and toward a great glowcap that is near, on top of it. One who stands still on one goes up and down.
//
// Each sounds as it throws, and one thrown from cap to cap without a foot on the ground between hears them go up a scale; the last of it wakes the great one, if one is near.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How many notes the scale has; and for how long after one has landed the next still goes on from it, in seconds.</summary>
    public const int BounceNotes = 6;
    public const double GoesOnFor = 0.32;

    /// <summary>From how far off, in tiles, one is thrown on top of a great glowcap, and how far to a side of the way it may stand, in art pixels; and how far the last note of the scale is heard by one.</summary>
    public const double PerchFrom = 5.2, PerchAside = 15, WakesWithin = 14;

    /// <summary>How far apart two caps may be for one to throw somebody onto the other, in tiles; and how nearly they must be going that way (a cosine: some thirty degrees to a side).</summary>
    public const double CapsApart = 5.4, CapsToward = 0.85;

    int bounces;
    double landedFor = 99;

    /// <summary>How many caps one has been thrown by without a foot on the ground between.</summary>
    public int Bounces => bounces;

    // The cap somebody's feet are on, after they have moved.
    void StepBounces(double dt)
    {
        Player p = s.Player;
        landedFor = Math.Min(99, landedFor + dt);
        if (!p.IsGoing && landedFor > GoesOnFor) bounces = 0;
        if (!p.Alive || p.IsGoing || p.IsRavens || p.SwallowedBy != 0 || Holds) return;
        int x = Num.FloorToInt(p.Body.X / TS), y = Num.FloorToInt((p.Body.Y + p.Body.HalfH - 2) / TS);
        if (s.World.GetTile(TileLayer.Object, x, y) != Tiles.BounceCap) return;
        // (Not at its very edge.)
        if (Math.Abs(p.Body.X - (x + 0.5) * TS) > 7.5) return;
        double vx = s.Input.MoveX, vy = s.Input.MoveY;
        if (Math.Abs(vx) + Math.Abs(vy) < 0.3) (vx, vy) = landedFor < 0.05 ? (0, 0) : (p.Body.VX, p.Body.VY);
        if (vx * vx + vy * vy < 0.09) (vx, vy) = (0, 0);
        bool goes = vx != 0 || vy != 0;
        (int X, int Y)? perch = goes ? PerchThatWay(p.Body.X, p.Body.Y, vx, vy) : null, next = goes && perch == null ? CapThatWay(p.Body.X, p.Body.Y, vx, vy) : null;
        if (!p.Toss(vx, vy, perch, next)) return;
        int note = Math.Min(bounces, BounceNotes - 1);
        bounces++;
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        s.Sounds.At(Cues.Bounce(note), fx, fy);
        Tell(SiteMoment.Bounces, fx, fy, note);
        if (bounces == BounceNotes && Tallest(fx, fy) is { } great && s.World.GetTile(TileLayer.Object, great.X, great.Y) == Tiles.GreatGlowcap) Shake(great.X, great.Y);
    }

    // A great glowcap near enough the way they go to land on.
    (int X, int Y)? PerchThatWay(double x, double y, double wayX, double wayY)
    {
        double length = Math.Sqrt(wayX * wayX + wayY * wayY), least = double.MaxValue;
        (wayX, wayY) = (wayX / length, wayY / length);
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS), round = (int)PerchFrom + 1;
        (int X, int Y)? best = null;
        for (int j = ty - round; j <= ty + round; j++)
            for (int i = tx - round; i <= tx + round; i++)
            {
                if (s.World.GetTile(TileLayer.Object, i, j) is not (Tiles.GreatGlowcap or Tiles.GreatGlowcapDark)) continue;
                double dx = (i + 0.5) * TS - x, dy = (j + 0.5) * TS - y, along = dx * wayX + dy * wayY, aside = Math.Abs(dx * wayY - dy * wayX);
                if (along < 10 || along > PerchFrom * TS || aside > PerchAside || along >= least) continue;
                (least, best) = (along, (i, j));
            }
        return best;
    }

    // Another of them, about that way: they are thrown so that they come down on it, and it throws them on.
    (int X, int Y)? CapThatWay(double x, double y, double wayX, double wayY)
    {
        double length = Math.Sqrt(wayX * wayX + wayY * wayY), most = 0;
        (wayX, wayY) = (wayX / length, wayY / length);
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt((y + 2) / TS), round = (int)CapsApart + 1;
        (int X, int Y)? best = null;
        for (int j = ty - round; j <= ty + round; j++)
            for (int i = tx - round; i <= tx + round; i++)
            {
                if ((i, j) == (tx, ty) || s.World.GetTile(TileLayer.Object, i, j) != Tiles.BounceCap) continue;
                double dx = (i + 0.5) * TS - x, dy = (j + 0.5) * TS - y, far = Math.Sqrt(dx * dx + dy * dy), toward = (dx * wayX + dy * wayY) / far;
                if (far < 1.3 * TS || far > CapsApart * TS || toward < CapsToward) continue;
                // The one most nearly that way, and of those the nearer.
                double worth = toward - 0.03 * far / TS;
                if (worth <= most || Collision.FirstTile(s.World, x, y, x + dx, y + dy, Layers.Terrain) != null) continue;
                (most, best) = (worth, (i, j));
            }
        return best;
    }

    (int X, int Y)? Tallest(double x, double y)
    {
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS), round = (int)WakesWithin;
        for (int j = ty - round; j <= ty + round; j++)
            for (int i = tx - round; i <= tx + round; i++)
                if (s.World.GetTile(TileLayer.Object, i, j) == Tiles.GreatGlowcap) return (i, j);
        return null;
    }

    /// <summary>They are down again.</summary>
    internal void Landed(double x, double y)
    {
        landedFor = 0;
        Tell(SiteMoment.Lands, x, y);
    }

    /// <summary>Somebody has come down on top of a great glowcap: all its dust flies up at once; and what lies in the nest there is theirs. There is something in it again when it has made new dust.</summary>
    internal void Perched(int x, int y)
    {
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        s.Sounds.At(Cues.Perches, fx, fy);
        Tell(SiteMoment.Perches, fx, fy);
        byte state = s.World.GetState(TileLayer.Object, x, y);
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.GreatGlowcap) Shake(x, y);
        if (state != 0) return;
        s.World.SetTile(TileLayer.Object, x, y, s.World.GetTile(TileLayer.Object, x, y), 1);
        s.Shore.Spills("nest", fx, fy + 6);
    }
}
