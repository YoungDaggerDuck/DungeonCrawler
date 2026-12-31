// Those who live in a camp while nobody disturbs them (Camps.cs is the hub; decision 0216; what only goblins do is in Camps.Huts.cs): each has a place in the camp, and a second one they go to now and then; they sit by the fire, watch, rummage. At night all but the watch sleep, and sleep soundly: whoever comes on foot and keeps two tiles off is not heard, until somebody
// calls or the bell is rung. As one of them notices the player the others nearby are after them a moment later; the one on watch runs to the bell first. The bell may be rung by anybody: then they come to see who it was.
//
// Whoever wears one of their masks (Trick.Masks) is one of them, until they strike one or lay hands on what is theirs.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Camps
{
    /// <summary>How near a sleeper one may come, in tiles; how long the bell is heard; how long they stand where it hangs and look about; and how far a call carries.</summary>
    public const double Soundly = 1.9, RingsFor = 3.2, LooksFor = 7, Calls = 13;

    /// <summary>How long a place of theirs keeps them, and how many of every three such whiles they are at the first of their two, in seconds.</summary>
    public const double Stays = 24;

    public bool Night => s.Tavern.Hour is >= 22 or < 6;

    // Everybody who is alive, each at their place.
    void Stand(Camp c)
    {
        for (int k = 0; k < c.Setting.Posts.Length; k++)
        {
            if ((c.Alive & 1 << k) == 0) continue;
            CampPost post = c.Setting.Posts[k];
            CreatureKind kind = Creatures.Named(post.WhoIn(c.Land))!;
            double half = kind.Radius * TS - 1;
            // (Up in their tower if it stands; if not, on the ground.)
            bool up = post.Act == CampAct.Perches && TowerOf(c) != null;
            (double px, double py) = post.Act == CampAct.Perches ? post.Else : (post.X, post.Y);
            Mob mob = s.Mobs.Spawn(kind.Id, c.X * TS + px, c.Y * TS + py - half);
            (mob.Camp, mob.Post) = (c.Number, k);
            mob.Asleep = Sleepy(c, post);
            mob.LooksTo(post.Way);
            if (up) Climbs(c, mob);
            else if (mob.Asleep && post.Hut > 0 && HomeUp(c, post.Hut - 1)) GoesIn(c, mob, post);
        }
    }

    bool Sleepy(Camp c, CampPost post) => (Night && !post.Awake || post.Act == CampAct.Within) && c.Rings <= 0 && c.Alarm <= 0;

    /// <summary>True if one of them takes the player for what they are, and not for one of their own.</summary>
    public bool Minds(Mob mob) => !s.Player.Bag.Has(Trick.Masks) || Of(mob.Camp) is not { Folk: CampFolk.Ravens } c || c.Angry;

    /// <summary>One of them sleeps, or wakes this very tick: it can do nothing else.</summary>
    internal bool Sleeps(Mob mob)
    {
        if (Of(mob.Camp) is not { } c) return false;
        if (!mob.Asleep) return false;
        if (mob.Inside) return StaysIn(c, mob);
        double dx = s.Player.Body.X - mob.Body.X, dy = s.Player.Body.Y - mob.Body.Y, near = Soundly * TS;
        bool hears = s.Player.Alive && Minds(mob) && dx * dx + dy * dy < near * near || c.Rings > 0 && c.Rings < RingsFor - 0.3 - 0.5 * Math.Abs(mob.Own(3)) || c.Alarm > 0.8 + 0.7 * mob.Own(4) || !Night || mob.Health < mob.MaxHealth;
        if (!hears) return true;
        mob.Asleep = false;
        mob.Held = Math.Max(mob.Held, 0.45);
        mob.Rest = Math.Max(mob.Rest, 0.7);
        Tell(CampMoment.Wakes, mob.Body.X, mob.Body.Y, mob.Id);
        return true;
    }

    /// <summary>True if one of its camp has been after somebody near it for long enough that it has heard.</summary>
    internal bool Called(Mob mob)
    {
        if (Of(mob.Camp) is not { } c || !Minds(mob) || !s.Player.Alive || c.Alarm < 0.35 + 0.3 * (1 + mob.Own(5))) return false;
        double dx = s.Player.Body.X - mob.Body.X, dy = s.Player.Body.Y - mob.Body.Y;
        return dx * dx + dy * dy < Calls * TS * Calls * TS;
    }

    /// <summary>One of them has seen somebody: it says so, once.</summary>
    internal void Notices(Mob mob) => Tell(CampMoment.Notices, mob.Body.X, mob.Body.Y, mob.Id);

    // Where one of them is at just now, in art pixels, and which way it looks there: at its first place or its second, by the time alone; or at the bell, if somebody has rung it; or before its hut, when it is time to go in.
    (double X, double Y, SpotWay? Way) Place(Camp c, Mob mob)
    {
        CampPost post = c.Setting.Posts[mob.Post];
        if (c.Lured > 0 && c.Setting.Bell is { } bell) return Round(c, bell, mob.Post);
        if (post.Hut > 0 && Sleepy(c, post) && HomeUp(c, post.Hut - 1)) return (DoorOf(c, post.Hut - 1).X, DoorOf(c, post.Hut - 1).Y, SpotWay.North);
        if (post.Act == CampAct.Perches) return (c.X * TS + post.Else.X, c.Y * TS + post.Else.Y, post.Way);
        bool other = post.Else != default && !Sleepy(c, post) && (s.TickNo / (int)(Stays * 60) + mob.Post * 2) % 3 == 1;
        return other ? (c.X * TS + post.Else.X, c.Y * TS + post.Else.Y, null) : (c.X * TS + post.X, c.Y * TS + post.Y, post.Way);
    }

    /// <summary>Where one of them means to be just now, while nobody disturbs it: its feet, in art pixels.</summary>
    public (double X, double Y) Bound(Mob mob) => Of(mob.Camp) is { } c && Place(c, mob) is var at ? (at.X, at.Y) : (mob.Body.X, mob.Body.Y + mob.Body.HalfH);

    // Round the bell, each on a tile of its own that feet can stand on: the nearest ones first, by a fixed list.
    static readonly (int X, int Y)[] Rounds = [(-1, 0), (1, 0), (0, -1), (-1, -1), (1, -1), (0, 1), (-2, 0), (2, 0), (-1, 1), (1, 1), (-2, -1), (2, -1), (0, -2), (-1, -2), (1, -2), (-3, 0), (3, 0), (-3, -1), (3, -1)];

    (double X, double Y, SpotWay? Way) Round(Camp c, (int X, int Y) bell, int post)
    {
        int bx = c.X + bell.X, by = c.Y + bell.Y, left = post;
        foreach ((int dx, int dy) in Rounds)
            if (Wayfinding.Open(s.World, bx + dx, by + dy) && left-- == 0) return ((bx + dx + 0.5) * TS, (by + dy + 0.7) * TS, null);
        return ((bx + 0.5) * TS, (by + 1.5) * TS, null);
    }

    /// <summary>True while one of them stands at its own place and is about what it does there: for whoever draws it.</summary>
    public CampAct? Does(Mob mob)
    {
        if (Of(mob.Camp) is not { } c || mob.State != MobState.Idle || c.Lured > 0) return null;
        CampPost post = c.Setting.Posts[mob.Post];
        if (mob.Perched) return CampAct.Perches;
        double dx = c.X * TS + post.X - mob.Body.X, dy = c.Y * TS + post.Y - mob.Body.Y - mob.Body.HalfH;
        return dx * dx + dy * dy < 20 ? post.Act : null;
    }

    /// <summary>One tick of one of them with nobody to go for: it goes to its place, or is there.</summary>
    internal void Idles(Mob mob, double dt)
    {
        if (Of(mob.Camp) is not { } c) return;
        CampPost post = c.Setting.Posts[mob.Post];
        (double x, double y, SpotWay? way) = Place(c, mob);
        double feet = mob.Body.Y + mob.Body.HalfH, dx = x - mob.Body.X, dy = y - feet, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 2.5)
        {
            mob.Wander = (0, 0, 0);
            if (way is { } looks) mob.LooksTo(looks);
            if (Sleepy(c, post)) mob.Asleep = true;
            if (mob.Asleep && post.Hut > 0 && HomeUp(c, post.Hut - 1)) GoesIn(c, mob, post);
            return;
        }
        // Its way is looked for afresh a few times a second, round whatever stands there; what it is to be until then is held in its wander.
        mob.Wander.For -= dt;
        if (mob.Wander.For <= 0)
        {
            int tx = Num.FloorToInt(mob.Body.X / TS), ty = Num.FloorToInt(feet / TS), gx = Num.FloorToInt(x / TS), gy = Num.FloorToInt(y / TS);
            if (tx == gx && ty == gy || Math.Abs(dx) + Math.Abs(dy) < 14) mob.Wander = (dx / far, dy / far, 0.1);
            else if (s.Wayfinding.Next(tx, ty, gx, gy, out (int X, int Y) next))
            {
                // (Its body to the middle of the tile, or a broad one would not get between two things.)
                double nx = (next.X + 0.5) * TS - mob.Body.X, ny = (next.Y + 0.5) * TS - mob.Body.Y, n = Math.Max(1e-6, Math.Sqrt(nx * nx + ny * ny));
                mob.Wander = (nx / n, ny / n, 0.12);
            }
            else mob.Wander = (0, 0, 0.8);
        }
        double pace = mob.Kind.Speed * (c.Lured > 0 ? 0.95 : 0.5);
        mob.Turn(mob.Wander.X, mob.Wander.Y);
        (mob.PushX, mob.PushY) = (mob.Wander.X * pace * Body.Drag, mob.Wander.Y * pace * Body.Drag);
    }

    /// <summary>The one on watch has seen somebody, and there is a bell: it runs there first, and rings. True while it does.</summary>
    internal bool Runs(Mob mob, double dt)
    {
        if (Of(mob.Camp) is not { } c || c.Setting.Bell is not { } bell || !c.Setting.Posts[mob.Post].Awake || c.Rings > 0 || c.Alarm > 6 || c.Stage < CampPlan.Stages) return false;
        int bx = c.X + bell.X, by = c.Y + bell.Y;
        if (s.World.GetTile(TileLayer.Object, bx, by) != Tiles.CampBell) return false;
        double x = (bx + 0.5) * TS, y = (by + 1) * TS, dx = x - mob.Body.X, dy = y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > 9 * TS) return false;
        if (far < 21)
        {
            Ring(c, bell);
            return false;
        }
        (int X, int Y) next = default;
        bool way = s.Wayfinding.Next(Num.FloorToInt(mob.Body.X / TS), Num.FloorToInt((mob.Body.Y + mob.Body.HalfH) / TS), bx, by, out next);
        if (!way) return false;
        double nx = (next.X == bx && next.Y == by ? x : (next.X + 0.5) * TS) - mob.Body.X, ny = (next.X == bx && next.Y == by ? y : (next.Y + 0.5) * TS) - mob.Body.Y, n = Math.Max(1e-6, Math.Sqrt(nx * nx + ny * ny));
        double pace = mob.Kind.Speed * 1.35;
        mob.Looks = (nx, ny);
        (mob.PushX, mob.PushY) = (nx / n * pace * Body.Drag, ny / n * pace * Body.Drag);
        return true;
    }

    /// <summary>The bell, on a tile: whoever uses it rings it, and has all of them there in a moment.</summary>
    internal bool RingsBell(int x, int y)
    {
        Camp? c = all.Find(k => k.Here && k.Setting.Bell is { } b && (k.X + b.X, k.Y + b.Y) == (x, y));
        if (c?.Setting.Bell is not { } bell)
        {
            // (A bell that hangs nowhere any more is only a bell.)
            s.Sounds.At(Cues.CampBell, (x + 0.5) * TS, y * TS);
            Tell(CampMoment.Rings, (x + 0.5) * TS, (y + 1) * TS);
            return true;
        }
        Ring(c, bell);
        c.Lured = LooksFor;
        return true;
    }

    void Ring(Camp c, (int X, int Y) bell)
    {
        c.Rings = RingsFor;
        double x = (c.X + bell.X + 0.5) * TS, y = (c.Y + bell.Y + 1) * TS;
        s.Sounds.At(Cues.CampBell, x, y - 20);
        Tell(CampMoment.Rings, x, y, c.Number);
    }

    /// <summary>One of them has struck the player: if it is one of light fingers, a few coins go with the blow, and it is off with them.</summary>
    internal void Snatches(Mob mob)
    {
        int has = s.Player.Bag.Coins;
        if (mob.Kind.Snatches == 0 || has == 0) return;
        int many = Math.Min(has, 1 + s.Random.Below(mob.Kind.Snatches));
        s.Player.Bag.Pay(many);
        mob.Purse += many;
        s.Sounds.At(Cues.CoinsPaid, mob.Body.X, mob.Body.Y);
        Tell(CampMoment.Snatches, s.Player.Body.X, s.Player.Body.Y, many);
    }

    /// <summary>One of them has been struck, or something of theirs has been touched: no mask helps now.</summary>
    internal void Angers(int number)
    {
        if (Of(number) is { } c) c.Angry = true;
    }

    /// <summary>What belongs to a camp whose people are about has been opened or broken by the player, on a tile.</summary>
    internal void Touched(int x, int y)
    {
        foreach (Camp c in all)
            if (c.Here && c.Lived && x >= c.X && y >= c.Y && x < c.X + c.Layout.Wide && y < c.Y + c.Layout.High)
            {
                c.Angry = true;
                if (c.Folk == CampFolk.Goblins && c.Alive != 0) Cries(c);
            }
    }
}
