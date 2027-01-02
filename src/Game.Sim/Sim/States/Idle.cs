// Idle: a creature with nothing to chase. It stands a while, wanders a while, and goes after the player as
// soon as it sees them. A critter (decision 0074) never looks: it only wanders, and where the ground half a tile ahead
// is none it keeps to, standing on one that is, it turns its wander back. A shy one flees the player (decision 0083),
// and a flight goes along such an edge where a wander would turn back. It draws as any creature does.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Idle
{
    // One of its pack, near it, is after somebody already (decision 0171).
    static bool Called(Mob mob, GameSession s)
    {
        if (!s.Player.Alive) return false;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
            if (all[i] is { State: MobState.Chase or MobState.Attack, Unseen: 0 } other && other.Kind == mob.Kind && Crowd.Far2(other, mob) < 7 * World.TS * 7 * World.TS) return true;
        return false;
    }

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        // One of the raven thieves may be asleep (decision 0216).
        if (mob.Camp > 0 && s.Camps.Sleeps(mob)) return MobState.Idle;
        if (!kind.Critter && !(kind.LetsBe && mob.Health >= mob.MaxHealth) && (Mobs.Sees(mob, s) || Tunnel.Hears(mob, s) || (mob.Camp > 0 ? s.Camps.Called(mob) : kind.Manner.Calls && Called(mob, s))))
        {
            if (mob.Camp > 0) s.Camps.Notices(mob);
            Ploys.Notices(mob, s);
            // One that has been lying there gets up first (decision 0170): it is held where it is until it stands.
            if (kind.Hides && kind.Rises > 0)
            {
                (mob.Held, mob.Rest) = (Math.Max(mob.Held, kind.Rises), Math.Max(mob.Rest, kind.Rises + 0.15));
                s.Sounds.At(kind.Wakes, mob.Body.X, mob.Body.Y);
                mob.Face(s.Player.Body.X - mob.Body.X, s.Player.Body.Y - mob.Body.Y);
            }
            return kind.Bolts.Length > 0 ? MobState.Bolt : kind.Flees ? MobState.Flees : MobState.Chase;
        }

        // One with a camp has a place in it.
        if (mob.Camp > 0)
        {
            s.Camps.Idles(mob, dt);
            return MobState.Idle;
        }

        // One that hides lies where it is and draws nothing (decision 0114).
        if (kind.Hides) return MobState.Idle;

        if (kind.Slips > 0 && Slip.Step(mob, kind, s, dt)) return MobState.Idle;

        if (kind.Fancies != Fancy.None) Flit.Step(mob, kind, s, dt);
        else if (!(kind.Files && Line.Goes(mob, s))) Ambles(mob, kind, s, dt);
        return MobState.Idle;
    }

    static bool Beside(Mob mob, GameSession s, double tiles)
    {
        double dx = s.Player.Body.X - mob.Body.X, dy = s.Player.Body.Y - mob.Body.Y, far = tiles * (1 - Flit.Calm(s.Player)) * World.TS;
        return s.Player.Alive && dx * dx + dy * dy < far * far;
    }

    // One that comes to whoever has something to eat in their hand, as near as its water goes.
    static bool Begs(Mob mob, CreatureKind kind, GameSession s)
    {
        if (s.Player.Held is not { IsEmpty: false } held || Items.Of(held.Item) is not ({ Drinks: > 0 } or { Feeds: > 0 } or { Grills.Length: > 0 }) || !Beside(mob, s, kind.Begs)) return false;
        double dx = s.Player.Body.X - mob.Body.X, dy = s.Player.Body.Y - mob.Body.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        mob.Wander = (0, 0, 0.3);
        mob.Face(dx, dy);
        bool[]? keeps = Creatures.KeepsTo(kind.Id);
        if (far < 1.1 * World.TS || keeps != null && !keeps[s.World.GetTile(TileLayer.Ground, Num.FloorToInt((mob.Body.X + dx / far * 11) / World.TS), Num.FloorToInt((mob.Body.Y + dy / far * 11) / World.TS))]) return true;
        (mob.PushX, mob.PushY) = (dx / far * kind.Speed * 0.55 * Body.Drag, dy / far * kind.Speed * 0.55 * Body.Drag);
        return true;
    }

    // The way to the next of its kind, for one that has strayed from all of them (CreatureKind.Flocks); null while it is among them, or alone. It draws no chance.
    static (double X, double Y)? Back(Mob mob, CreatureKind kind, GameSession s)
    {
        const double looks = 20 * World.TS;
        (double least, double dx, double dy) = (looks * looks, 0, 0);
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            if (all[i] == mob || all[i].Kind != kind || !all[i].Alive) continue;
            double x = all[i].Body.X - mob.Body.X, y = all[i].Body.Y - mob.Body.Y, far = x * x + y * y;
            if (far < least) (least, dx, dy) = (far, x, y);
        }
        double away = Math.Sqrt(least);
        return away <= kind.Flocks * World.TS || least >= looks * looks ? null : (dx / away, dy / away);
    }

    /// <summary>A tick of its own way, with nobody to go after: it stands a while, and goes a while.</summary>
    internal static void Ambles(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        // One that shuts itself up, or stands its ground, for as long as somebody is beside it and a moment more (decision 0270).
        if (kind.Curls > 0 && Beside(mob, s, kind.Curls))
        {
            mob.Held = Math.Max(mob.Held, 0.9);
            mob.Face(s.Player.Body.X - mob.Body.X, s.Player.Body.Y - mob.Body.Y);
            return;
        }
        if (kind.Begs > 0 && Begs(mob, kind, s)) return;
        bool flew = mob.Fleeing;
        mob.Wander.For -= dt;
        if (mob.Wander.For <= 0)
        {
            // (One that has just leapt gets its breath back before it leaps again.)
            if (flew && kind.Pauses > 0) mob.Rest = kind.Pauses;
            // It stands (half the time, if its kind does not say how restless it is); else it ambles some way in a
            // direction of its own. The draws are the same in number and order whatever the chance.
            if (s.Random.Chance(1 - kind.Restless)) mob.Wander = (0, 0, s.Random.Between(1.0, 2.5));
            else
            {
                double turn = s.Random.Next() * Math.PI * 2;
                mob.Wander = (Engine.StableMath.Cos(turn), Engine.StableMath.Sin(turn), kind.Darts > 0 ? kind.Darts * s.Random.Between(0.6, 1.2) : s.Random.Between(0.6, 1.6));
                if (kind.Flocks > 0 && Back(mob, kind, s) is { } way) mob.Wander = (way.X, way.Y, mob.Wander.For);
            }
        }
        // A shy critter with the player near takes flight (decision 0083): straight away from them, for its kind's
        // time, at its kind's speed. The flight is held in the wander itself, whose vector is then longer than 1 (the
        // push is the wander times 0.4 of the kind's speed), so it is saved and hashed as every wander is and nothing
        // new is kept. It draws no chance.
        Player player = s.Player;
        double awayX = mob.Body.X - player.Body.X, awayY = mob.Body.Y - player.Body.Y;
        // (One already in flight keeps its way until its time is up: aimed afresh each tick it would shake at an edge.)
        double shy = kind.Shy * (1 - Flit.Calm(player)) * World.TS;
        if (kind.Shy > 0 && !mob.Fleeing && mob.Rest <= 0 && player.Alive && awayX * awayX + awayY * awayY < shy * shy)
        {
            double far = Math.Sqrt(awayX * awayX + awayY * awayY), fast = kind.FleeSpeed / (0.4 * kind.Speed);
            mob.Wander = far < 1e-6 ? (fast, 0, kind.FleeFor) : (awayX / far * fast, awayY / far * fast, kind.FleeFor);
            // (But for those that have something to lose as they go: decision 0282. One that slips loses it then.)
            if (kind.Slips <= 0) Shedding.Startled(mob, s);
        }
        else Shedding.Going(mob, s, dt);
        if (Creatures.KeepsTo(kind.Id) is { } keeps && (mob.Wander.X != 0 || mob.Wander.Y != 0))
        {
            double length = Math.Sqrt(mob.Wander.X * mob.Wander.X + mob.Wander.Y * mob.Wander.Y);
            bool flight = length > 1.0001;
            // A wander looks half a tile ahead; a flight, which is fast and carries on a little after it turns, a whole one.
            double ahead = flight ? World.TS : World.TS / 2.0;
            double ux = flight ? mob.Wander.X / length : mob.Wander.X, uy = flight ? mob.Wander.Y / length : mob.Wander.Y;
            int here = Num.FloorToInt(mob.Body.X / World.TS), hereY = Num.FloorToInt(mob.Body.Y / World.TS);
            bool Kept(double dx, double dy) => keeps[s.World.GetTile(TileLayer.Ground, Num.FloorToInt((mob.Body.X + dx * ahead) / World.TS), Num.FloorToInt((mob.Body.Y + dy * ahead) / World.TS))];
            if (keeps[s.World.GetTile(TileLayer.Ground, here, hereY)] && !Kept(ux, uy))
            {
                if (!flight) mob.Wander = (-mob.Wander.X, -mob.Wander.Y, mob.Wander.For);
                else
                {
                    // Only a flight turns aside: of the eight ways, it takes the one whose ground a tile ahead it keeps
                    // to that leads furthest from the player (the first of two as good, from east round by south), so
                    // it runs along the meadow's edge and, cornered, slips out past them; and it stands if none will
                    // do. It never shakes at the edge: the way taken is held until the flight's time is up.
                    const double d = 0.7071067811865476;
                    ReadOnlySpan<(double X, double Y)> ways = [(1, 0), (d, d), (0, 1), (-d, d), (-1, 0), (-d, -d), (0, -1), (d, -d)];
                    double best = double.NegativeInfinity;
                    (double X, double Y) taken = (0, 0);
                    foreach ((double wx, double wy) in ways)
                    {
                        double score = wx * awayX + wy * awayY;
                        if (score <= best || !Kept(wx, wy)) continue;
                        (best, taken) = (score, (wx, wy));
                    }
                    mob.Wander = (taken.X * length, taken.Y * length, mob.Wander.For);
                }
            }
        }
        mob.Face(mob.Wander.X, mob.Wander.Y);
        // (Said too, for one that has somebody near and minds them, and would look at them else: Line.cs.)
        if (kind.Files && (mob.Wander.X != 0 || mob.Wander.Y != 0)) mob.Looks = (mob.Wander.X, mob.Wander.Y);
        (mob.PushX, mob.PushY) = (mob.Wander.X * kind.Speed * 0.4 * Body.Drag, mob.Wander.Y * kind.Speed * 0.4 * Body.Drag);
    }
}
