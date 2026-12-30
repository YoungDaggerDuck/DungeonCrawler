// The place of five fires (decision 0226; Content's VigilPlan; picture 121). Five bowls of coals stand about a chest that nobody can force. Whoever lights one (E) sees its fire run along a channel in the floor to the chest and wake a seal on it; and out of the flames step beasts of ember. With none of them left the chest opens, and the better the more fires burn; but it opens once,
// and all the fires go into it. So one may stop at one, or light the next, whose beasts are worse; or all five at once. How far one goes is one's own to say.
//
// The beasts are creatures as any other but for what they are of (Mob.OfEmber): they shine, they leave nothing, and they go out with the fires if whoever lit those falls or goes away. A bowl that is burnt out has coals again after two days (the growth table). What is under way is saved and hashed. Nothing here draws a chance.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class Vigils(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How long a fire runs to the chest; how long after it is lit the first steps out of it, and how long between two, in seconds.</summary>
    public const double RunsFor = 0.9, FirstComes = 1.25, ComesEvery = 0.4;

    /// <summary>How long between two fires that the chest draws into itself, and how long after the last its lid goes up; and how long whoever lit them may be away before they go out.</summary>
    public const double DrawsEvery = 0.24, LidAfter = 0.7, AwayFor = 3;

    /// <summary>The state of the chest's tile once it is open; before that it is how many seals are alight.</summary>
    public const byte OpenState = 6;

    readonly GameSession s = session;
    readonly List<Vigil> all = [];
    (int Cx, int Cy)? looked;

    public IReadOnlyList<Vigil> All => all;

    /// <summary>What there is to be seen and heard: what, where in art pixels, and a number that goes with it.</summary>
    public event Action<VigilMoment, double, double, int>? Told;

    /// <summary>One tick, after the player and the creatures have moved.</summary>
    public void Step(double dt)
    {
        if (s.Generation.Plan is not { } plan) return;
        (int, int) chunk = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (looked != chunk)
        {
            looked = chunk;
            int x = Num.FloorToInt(s.Player.Body.X / TS), y = Num.FloorToInt(s.Player.Body.Y / TS);
            foreach (Laid laid in plan.PlacedIn(x - Rings.Ready, y - Rings.Ready, x + Rings.Ready, y + Rings.Ready))
                if (plan.Structures.All[laid.Kind].Kind.Name == "five-fires" && !all.Exists(v => v.X == laid.X && v.Y == laid.Y)) all.Add(new Vigil { X = laid.X, Y = laid.Y });
        }
        for (int k = 0; k < all.Count; k++)
        {
            Vigil v = all[k];
            v.Here = Rings.Within(s.Player.Body, v.X, v.Y, VigilPlan.Wide, VigilPlan.High, v.Here ? Rings.Leaves : Rings.Ready);
            if (v.Busy) StepOne(v, dt);
        }
    }

    void StepOne(Vigil v, double dt)
    {
        (double cx, double cy) = Foot(v, VigilPlan.MiddleX, VigilPlan.MiddleY);
        // Whoever lit them has fallen, or gone.
        int px = Num.FloorToInt(s.Player.Body.X / TS) - v.X, py = Num.FloorToInt(s.Player.Body.Y / TS) - v.Y;
        bool there = s.Player.Alive && px >= -4 && py >= -4 && px < VigilPlan.Wide + 4 && py < VigilPlan.High + 5;
        v.Away = there ? 0 : v.Away + dt;
        if (v.Away > AwayFor || !v.Here)
        {
            GoesOut(v);
            return;
        }
        if (v.Opening >= 0)
        {
            Opens(v, dt, cx, cy);
            return;
        }
        for (int k = 0; k < v.Burns.Length; k++)
        {
            if (v.Burns[k] < 0) continue;
            bool ran = v.Burns[k] < RunsFor;
            v.Burns[k] += dt;
            if (!ran || v.Burns[k] < RunsFor) continue;
            int seals = v.Seals;
            Shows(v, (byte)seals);
            s.Sounds.At(Cues.Seal(seals - 1), cx, cy);
            Tell(VigilMoment.Reaches, cx, cy, seals);
        }
        for (int k = v.Coming.Count - 1; k >= 0; k--)
        {
            (ushort kind, double left, int fire) = v.Coming[k];
            left -= dt;
            v.Coming[k] = (kind, left, fire);
            if (left > 0) continue;
            v.Coming.RemoveAt(k);
            Comes(v, kind, fire);
        }
    }

    // Something steps out of a fire, toward the middle, and is after whoever lit it.
    void Comes(Vigil v, ushort kind, int fire)
    {
        (int fx, int fy) = VigilPlan.Fires[fire];
        (double x, double y) = Foot(v, fx, fy);
        double dx = VigilPlan.MiddleX - fx, dy = VigilPlan.MiddleY - fy, far = Math.Sqrt(dx * dx + dy * dy);
        for (int n = 0; n < 7; n++)
        {
            // The first that way with room, or a little to one side of it, or to the other.
            double a = (n + 1) / 2 * (n % 2 == 0 ? 0.5 : -0.5), cos = StableMath.Cos(a), sin = StableMath.Sin(a), wx = (dx * cos - dy * sin) / far, wy = (dx * sin + dy * cos) / far, px = x + wx * 21, py = y - 6 + wy * 21;
            if (!Wayfinding.Open(s.World, Num.FloorToInt(px / TS), Num.FloorToInt(py / TS))) continue;
            Mob mob = s.Mobs.Spawn(kind, px, py);
            mob.OfEmber = true;
            (mob.Body.VX, mob.Body.VY) = (wx * 120, wy * 120);
            (mob.SafeFor, mob.Rest) = (0.3, 0.7);
            mob.Enter(MobState.Chase);
            s.Sounds.At(Cues.EmberSteps, px, py);
            Tell(VigilMoment.Steps, px, py, fire);
            return;
        }
    }

    /// <summary>How many of what has come out of the fires are alive.</summary>
    public int Left()
    {
        int n = 0;
        for (int k = 0; k < s.Mobs.All.Count; k++)
            if (s.Mobs.All[k] is { OfEmber: true, Alive: true }) n++;
        return n;
    }

    /// <summary>E at a bowl: it is lit, if it has coals. It says whether it was.</summary>
    internal bool Lights(int x, int y)
    {
        if (Of(x, y) is not { } v || v.Opening >= 0 || s.World.GetTile(TileLayer.Object, x, y) != Tiles.Brazier) return false;
        int k = Array.IndexOf(VigilPlan.Fires, (x - v.X, y - v.Y));
        if (k < 0) return false;
        s.World.SetTile(TileLayer.Object, x, y, Tiles.BrazierLit);
        v.Burns[k] = 0;
        // (Of an opened chest the lid falls shut: it begins again.)
        if (v.Lit == 1) Shows(v, 0);
        int n = 0;
        foreach ((string name, int count) in VigilPlan.Waves[v.Lit - 1])
            for (int c = 0; c < count; c++, n++) v.Coming.Add((Creatures.Named(name)!.Id, FirstComes + n * ComesEvery, k));
        (double fx, double fy) = Foot(v, x - v.X, y - v.Y);
        s.Sounds.At(Cues.FireCatches, fx, fy);
        Tell(VigilMoment.Lights, fx, fy, k);
        return true;
    }

    /// <summary>E at the chest: it opens for whoever has nothing left to fight, if a fire burns.</summary>
    internal bool Asks(int x, int y)
    {
        if (Of(x, y) is not { } v || v.Opening >= 0 || s.World.GetState(TileLayer.Object, x, y) == OpenState) return false;
        (double cx, double cy) = Foot(v, VigilPlan.MiddleX, VigilPlan.MiddleY);
        if (v.Seals == 0 || v.Seals < v.Lit || v.Coming.Count > 0 || Left() > 0)
        {
            s.Sounds.At(Cues.LockHolds, cx, cy);
            s.Note(new Note(NoteKind.Told, v.Lit == 0 ? "Five seals, and none of them alight" : "Not while anything of the fires is about"));
            Tell(VigilMoment.Holds, cx, cy, v.Lit);
            return true;
        }
        v.Opening = 0;
        s.Sounds.At(Cues.FiresGather, cx, cy);
        return true;
    }

    // It draws the fires into itself one after another; and then its lid goes up.
    void Opens(Vigil v, double dt, double cx, double cy)
    {
        int seals = v.Seals, before = (int)(v.Opening / DrawsEvery);
        v.Opening += dt;
        int drawn = 0;
        for (int k = 0; k < v.Burns.Length; k++)
        {
            if (v.Burns[k] < 0) continue;
            if (drawn == before && (int)(v.Opening / DrawsEvery) > before)
            {
                (int fx, int fy) = VigilPlan.Fires[k];
                s.World.SetTile(TileLayer.Object, v.X + fx, v.Y + fy, Tiles.BrazierSpent);
                (double x, double y) = Foot(v, fx, fy);
                Tell(VigilMoment.Draws, x, y, k);
            }
            drawn++;
        }
        if (v.Opening < DrawsEvery * seals + LidAfter) return;
        for (int k = 0; k < v.Burns.Length; k++) v.Burns[k] = -1;
        v.Opening = -1;
        Shows(v, OpenState);
        s.Sounds.At(Cues.VigilOpens, cx, cy);
        Tell(VigilMoment.Opens, cx, cy, seals);
        s.Shore.Spills("five-fires-" + seals, cx, cy + 6);
    }

    // Nobody keeps them: the fires go out, and with them all that came out of them.
    void GoesOut(Vigil v)
    {
        for (int k = 0; k < v.Burns.Length; k++)
        {
            if (v.Burns[k] < 0) continue;
            v.Burns[k] = -1;
            (int fx, int fy) = VigilPlan.Fires[k];
            if (s.World.GetTile(TileLayer.Object, v.X + fx, v.Y + fy) == Tiles.BrazierLit) s.World.SetTile(TileLayer.Object, v.X + fx, v.Y + fy, Tiles.BrazierSpent);
            (double x, double y) = Foot(v, fx, fy);
            Tell(VigilMoment.Dies, x, y, k);
        }
        v.Coming.Clear();
        (v.Opening, v.Away) = (-1, 0);
        Shows(v, 0);
        for (int k = s.Mobs.All.Count - 1; k >= 0; k--)
        {
            Mob mob = s.Mobs.All[k];
            if (!mob.OfEmber) continue;
            Tell(VigilMoment.Fades, mob.Body.X, mob.Body.Y, 0);
            s.Mobs.LetGo(mob);
        }
    }

    void Shows(Vigil v, byte state)
    {
        (int x, int y) = (v.X + VigilPlan.MiddleX, v.Y + VigilPlan.MiddleY);
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.VigilChest) s.World.SetTile(TileLayer.Object, x, y, Tiles.VigilChest, state);
    }

    Vigil? Of(int x, int y) => all.Find(v => v.Here && x >= v.X && y >= v.Y && x < v.X + VigilPlan.Wide && y < v.Y + VigilPlan.High);

    // The foot of what stands on a tile of the map.
    static (double X, double Y) Foot(Vigil v, int x, int y) => ((v.X + x + 0.5) * TS, (v.Y + y + 1) * TS);

    void Tell(VigilMoment moment, double x, double y, int number) => Told?.Invoke(moment, x, y, number);

    internal void Resume(IEnumerable<Vigil> kept)
    {
        all.Clear();
        all.AddRange(kept);
    }

    internal ulong Mixed(ulong h)
    {
        foreach (Vigil v in all)
        {
            if (!v.Busy) continue;
            h = Hashing.Mix(h, (ulong)(uint)v.X << 32 | (uint)v.Y);
            foreach (double b in v.Burns) h = Hashing.Mix(h, b);
            foreach ((ushort kind, double left, int fire) in v.Coming) h = Hashing.Mix(Hashing.Mix(h, kind | (ulong)(uint)fire << 32), left);
            h = Hashing.Mix(Hashing.Mix(h, v.Opening), v.Away);
        }
        return h;
    }
}
