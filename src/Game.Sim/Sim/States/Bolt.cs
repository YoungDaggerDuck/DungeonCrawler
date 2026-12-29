// Bolt: a chest that has legs, and has been found (decision 0212; the owner's choice of 29 December 2026: it "runs; catch it and it gives up"). It goes by bursts, away from the player and to where there is room, faster than anybody walks; after each it stands with its lid up and gets its breath back,
// longer each time, and that is when one catches it. Cornered, it goes past them. Every blow shakes some coins out of it, and after a few it gives up, as it does when somebody takes hold of it (Wild: E, or a click): it sits down where it is and is a chest from then on. Left far enough behind for a while it sits down of
// itself, and is again a chest that nobody has looked at.
//
// Its way and how long it holds it are its wander, as a flight's are (Idle.cs); the breath it takes is its rest; how often it has been hit is its grip.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Bolt
{
    const int TS = World.TS;

    /// <summary>How long it stands to get its breath back, in seconds, the first time, and how much longer each time, up to so many times; how far ahead it looks for room, in tiles; and how far it has to have got away, for how long, before it sits down again.</summary>
    public const int TiresUntil = 7;
    public const double Breath = 0.32, BreathMore = 0.12, LooksAhead = 6, Away = 13, AwayFor = 4;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        Player player = s.Player;
        double ax = mob.Body.X - player.Body.X, ay = mob.Body.Y - player.Body.Y, far = Math.Sqrt(ax * ax + ay * ay);
        if (mob.Health < mob.MaxHealth)
        {
            mob.Health = mob.MaxHealth;
            mob.Grip++;
            s.Drops.Burst(Items.Coin, 1 + s.Random.Below(3), mob.Body.X, mob.Body.Y);
            (mob.Wander, mob.Rest) = ((0, 0, 0), 0.1);
        }
        if (mob.Grip >= kind.GivesUpAfter && GivesUp(mob, s)) return MobState.Bolt;

        // It has got away.
        mob.Unseen = far > Away * TS || !player.Alive ? mob.Unseen + dt : 0;
        if (mob.Unseen > AwayFor)
        {
            (mob.Unseen, mob.Wander, mob.PushX, mob.PushY, mob.Struck) = (0, (0, 0, 0), 0, 0, 0);
            mob.Face(0, 1);
            return MobState.Idle;
        }

        mob.Wander.For -= dt;
        if (mob.Wander.For <= 0 && (mob.Wander.X != 0 || mob.Wander.Y != 0)) (mob.Wander, mob.Rest, mob.Struck) = ((0, 0, 0), Breath + BreathMore * Math.Min(mob.Struck, TiresUntil) + s.Random.Between(0.0, 0.2), Math.Min(9, mob.Struck + 1));
        if (mob.Wander is { X: 0, Y: 0 } && mob.Rest <= 0)
        {
            mob.Wander = Way(mob, s, ax / Math.Max(1e-6, far), ay / Math.Max(1e-6, far), kind.FleeFor);
            s.Sounds.At(Cues.ChestRuns, mob.Body.X, mob.Body.Y, 0.8);
        }
        // Run into something, it has had enough of that way.
        else if (mob.Wander.For > 0 && mob.Wander.For < kind.FleeFor - 0.15 && Math.Abs(mob.Body.VX) + Math.Abs(mob.Body.VY) < 24) mob.Wander.For = Math.Min(mob.Wander.For, 0.02);
        if (mob.Wander.X != 0 || mob.Wander.Y != 0) mob.Face(mob.Wander.X, mob.Wander.Y);
        (mob.PushX, mob.PushY) = (mob.Wander.X * kind.FleeSpeed * Body.Drag, mob.Wander.Y * kind.FleeSpeed * Body.Drag);
        return MobState.Bolt;
    }

    // The way it goes next: of sixteen, the one with the most room that leads away; and past the player rather than into a corner.
    static (double, double, double) Way(Mob mob, GameSession s, double ax, double ay, double lasts)
    {
        double best = double.NegativeInfinity;
        (double X, double Y) way = (ax, ay);
        for (int k = 0; k < 16; k++)
        {
            double turn = k * Math.PI / 8, dx = StableMath.Cos(turn), dy = StableMath.Sin(turn), room = 0;
            while (room < LooksAhead && Free(s.World, mob.Body.X + dx * (room + 0.75) * TS, mob.Body.Y + dy * (room + 0.75) * TS)) room += 0.5;
            double score = Math.Min(room, 4.5) + 2.6 * (dx * ax + dy * ay) + 0.5 * s.Random.Next();
            if (room < 1) score -= 6;
            if (score > best) (best, way) = (score, (dx, dy));
        }
        return (way.X, way.Y, lasts);
    }

    static bool Free(World world, double x, double y)
    {
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        return world.GetTile(TileLayer.Wall, tx, ty) == Tiles.None && !Tiles.NoFooting(world.GetTile(TileLayer.Ground, tx, ty)) && !Tiles.Of(world.GetTile(TileLayer.Object, tx, ty)).Blocks;
    }

    /// <summary>It is caught, or has had enough: it sits down as a chest nobody has opened, on the nearest two tiles there is room on. It says whether there was.</summary>
    public static bool GivesUp(Mob mob, GameSession s)
    {
        int tx = Num.FloorToInt(mob.Body.X / TS), ty = Num.FloorToInt(mob.Body.Y / TS), line = FoundChests.Of(mob.Kind.Bolts);
        ushort chest = Tiles.Named(FoundChests.All[line].Chest + "-chest")!.Id;
        (int X, int Y)? at = null;
        double least = double.MaxValue;
        for (int y = ty - 3; y <= ty + 3; y++)
            for (int x = tx - 3; x <= tx + 2; x++)
            {
                double dx = (x + 1) * TS - mob.Body.X, dy = (y + 1) * TS - 3 - (mob.Body.Y + mob.Body.HalfH), far = dx * dx + dy * dy;
                if (far >= least || !Sits(s, chest, x, y)) continue;
                (least, at) = (far, (x, y));
            }
        if (at is not { } sits) return false;
        Chests.Lay(s.World, sits.X, sits.Y, line);
        s.Mobs.LetGo(mob);
        s.Sounds.At(Cues.ChestSits, mob.Body.X, mob.Body.Y);
        s.Chests.Tell(ChestMoment.Sits, (sits.X + 1) * TS, (sits.Y + 1) * TS, chest);
        return true;
    }

    static bool Sits(GameSession s, ushort chest, int x, int y)
    {
        for (int i = 0; i < 2; i++)
        {
            ushort ground = s.World.GetTile(TileLayer.Ground, x + i, y);
            if (ground == Tiles.None || Tiles.NoFooting(ground) || s.World.GetTile(TileLayer.Wall, x + i, y) != Tiles.None || s.World.GetTile(TileLayer.Object, x + i, y) != Tiles.None) return false;
            // Nobody under it.
            if (Math.Abs(s.Player.Body.X - (x + i + 0.5) * TS) < TS / 2.0 + s.Player.Body.HalfW && Math.Abs(s.Player.Body.Y - (y + 0.5) * TS) < TS / 2.0 + s.Player.Body.HalfH) return false;
        }
        return true;
    }
}
