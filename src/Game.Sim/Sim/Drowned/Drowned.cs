// The drowned room (decision 0228; Content's DrownedPlan; picture 115). A hall whose floor is under water. A chain hangs on a post at its side: whoever pulls it (E) lifts the stone out of the drain, and the water sinks, from the rim in. What lay under it is dry: a floor of a thousand small stones, pots, coins, fish that have had their water taken from under them, puddles, some of which are none; and in the
// middle, where it falls dry last, a chest whose lid gives a little each time one heaves at it.
//
// But the stone sinks back. After a while the drain gurgles, and the water comes up out of it again, from the middle out, slower than one runs. Whoever is still down there is washed out of it, onto the ledge. One may pull the chain as often as one likes.
//
// The basin's ground is water or floor tile by tile (Content's DrownedPlan.Order says in which order); what lies in it is there while its tile is dry. All of it is saved and hashed. Which fish are left is by the day and the place, and no chance is drawn for it.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class Drowned(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How long the chain takes to come up; the water to sink; how long it is out; how long before it comes that is told; and how long it takes to rise, in seconds.</summary>
    public const double PullsFor = 0.55, SinksFor = 4.6, OutFor = 25, WarnsFor = 4, RisesFor = 7;

    /// <summary>How often the lid of the chest has to be heaved at, and how long each heave takes.</summary>
    public const int LidTurns = 3;
    public const double GivesFor = 0.6;

    /// <summary>What it costs to be washed out of it.</summary>
    public const double Washes = 12;

    readonly GameSession s = session;
    readonly List<DrownedRoom> all = [];
    (int Cx, int Cy)? looked;

    public IReadOnlyList<DrownedRoom> All => all;

    /// <summary>What happens there, for whoever shows it: the moment, where, and which of so many.</summary>
    public event Action<DrownedMoment, double, double, int>? Told;

    /// <summary>One tick, after the player has moved.</summary>
    public void Step(double dt)
    {
        if (s.Generation.Plan is not { } plan) return;
        (int, int) chunk = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (looked != chunk)
        {
            looked = chunk;
            int x = Num.FloorToInt(s.Player.Body.X / TS), y = Num.FloorToInt(s.Player.Body.Y / TS);
            foreach (Laid laid in plan.PlacedIn(x - Rings.Ready, y - Rings.Ready, x + Rings.Ready, y + Rings.Ready))
                if (plan.Structures.All[laid.Kind].Kind.Name == "drowned-room" && !all.Exists(r => r.X == laid.X && r.Y == laid.Y)) all.Add(new DrownedRoom { X = laid.X, Y = laid.Y });
        }
        for (int k = 0; k < all.Count; k++) StepOne(all[k], dt);
    }

    void StepOne(DrownedRoom r, double dt)
    {
        r.Here = Rings.Within(s.Player.Body, r.X, r.Y, DrownedPlan.Wide, DrownedPlan.High, r.Here ? Rings.Leaves : Rings.Ready);
        if (r.Phase == DrownedPhase.Full) return;
        if (!r.Here)
        {
            // Nobody is there to see it: it is full again.
            Fills(r);
            return;
        }
        r.Since += dt;
        if (r.Gives >= 0 && (r.Gives += dt) >= GivesFor) r.Gives = -1;
        (double dx, double dy) = Drain(r);
        switch (r.Phase)
        {
            case DrownedPhase.Pulled:
                Post(r, Math.Min(3, (int)(r.Since / PullsFor * 4)));
                if (r.Since < PullsFor) break;
                Goes(r, DrownedPhase.Sinks);
                s.Sounds.At(Cues.DrainOpens, dx, dy);
                Tell(DrownedMoment.Opens, dx, dy, 0);
                break;
            case DrownedPhase.Sinks:
                Shifts(r, Math.Max(0, 1 - r.Since / SinksFor));
                if (Every(r, 1.15, dt)) s.Sounds.At(Cues.WaterDrains, dx, dy);
                if (r.Level > 0) break;
                Goes(r, DrownedPhase.Out);
                s.Sounds.At(Cues.DrainGulps, dx, dy);
                Tell(DrownedMoment.Gulps, dx, dy, 0);
                break;
            case DrownedPhase.Out:
                double left = OutFor - r.Since;
                if (left <= WarnsFor && left + dt > WarnsFor)
                {
                    s.Sounds.At(Cues.DrainWarns, dx, dy);
                    Tell(DrownedMoment.Warns, dx, dy, 0);
                }
                // The chain runs back over its drum, a notch at a time.
                Post(r, 1 + (int)(2.99 * Math.Clamp(left / OutFor, 0, 1)));
                if (left > 0) break;
                Goes(r, DrownedPhase.Rises);
                Tell(DrownedMoment.Comes, dx, dy, 0);
                break;
            case DrownedPhase.Rises:
                Post(r, 1);
                Shifts(r, Math.Min(1, r.Since / RisesFor));
                if (Every(r, 1.15, dt)) s.Sounds.At(Cues.WaterRises, dx, dy);
                if (r.Level < 1) break;
                Fills(r);
                break;
        }
    }

    static bool Every(DrownedRoom r, double seconds, double dt) => (int)(r.Since / seconds) != (int)((r.Since - dt) / seconds) || r.Since <= dt * 1.5;

    static void Goes(DrownedRoom r, DrownedPhase to) => (r.Phase, r.Since) = (to, 0);

    void Fills(DrownedRoom r)
    {
        Shifts(r, 1);
        Goes(r, DrownedPhase.Full);
        Post(r, 0);
        r.Gives = -1;
    }

    static (double X, double Y) Drain(DrownedRoom r) => ((r.X + DrownedPlan.BasinX) * TS + DrownedPlan.DrainX, (r.Y + DrownedPlan.BasinY) * TS + DrownedPlan.DrainY);

    void Post(DrownedRoom r, int state)
    {
        (int x, int y) = (r.X + DrownedPlan.PostX, r.Y + DrownedPlan.PostY);
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.DrownedPost && s.World.GetState(TileLayer.Object, x, y) != state) s.World.SetTile(TileLayer.Object, x, y, Tiles.DrownedPost, (byte)state);
    }

    // So much water is in it now: tiles fall dry, or are under water again, and what lies on them with them.
    void Shifts(DrownedRoom r, double level)
    {
        r.Level = level;
        double top = level * DrownedPlan.Full;
        for (int k = 0; k < DrownedPlan.TileOrder.Length; k++)
        {
            int x = r.X + DrownedPlan.BasinX + k % DrownedPlan.BasinWide, y = r.Y + DrownedPlan.BasinY + k / DrownedPlan.BasinWide;
            bool wet = DrownedPlan.TileOrder[k] < top;
            ushort ground = s.World.GetTile(TileLayer.Ground, x, y), will = wet ? Tiles.DrownedWater : Tiles.DrownedFloor;
            if (ground == will || ground is not (Tiles.DrownedWater or Tiles.DrownedFloor)) continue;
            if (wet) Drowns(r, x, y);
            s.World.SetTile(TileLayer.Ground, x, y, will, (byte)k);
            if (!wet) Dries(r, x, y);
        }
        // Whoever is still in it.
        Player p = s.Player;
        int px = Num.FloorToInt(p.Body.X / TS), py = Num.FloorToInt(p.Body.Y / TS);
        if (p.Alive && s.World.GetTile(TileLayer.Ground, px, py) == Tiles.DrownedWater && Of(px, py) == r)
        {
            (double tx, double ty) = Ledge(r, p.Body.X, p.Body.Y);
            (double fx, double fy) = (p.Body.X, p.Body.Y);
            // (The harm first: nothing reaches them in the air.)
            if (!p.IsGoing && p.SwallowedBy == 0 && s.Fighting.Land(p, new Hit(Washes, 0, 0, null, Slight: true)) | p.Washed(tx, ty))
            {
                s.Sounds.At(Cues.WashedOut, fx, fy);
                Tell(DrownedMoment.Washes, fx, fy, 0);
            }
        }
    }

    // A tile falls dry: what lay on it stands there.
    void Dries(DrownedRoom r, int x, int y)
    {
        int i = x - r.X, j = y - r.Y;
        double cx = (x + 0.5) * TS, cy = (y + 0.5) * TS;
        if (j == DrownedPlan.ChestY && i is DrownedPlan.ChestX or DrownedPlan.ChestX + 1)
        {
            // Both halves of the chest at once, as soon as its own tile is dry.
            Lays(r.X + DrownedPlan.ChestX, y, Tiles.DrownedChest, (byte)r.Turns);
            Lays(r.X + DrownedPlan.ChestX + 1, y, Tiles.DrownedChestSide, 0);
            Tell(DrownedMoment.Dries, cx, cy, 1);
        }
        for (int k = 0; k < DrownedPlan.Pots.Length; k++)
            if (DrownedPlan.Pots[k] is var pot && (pot.X, pot.Y) == (i, j) && (r.Broken >> k & 1) == 0) Lays(x, y, Tiles.Named(pot.Tile)!.Id, 0);
        if (!r.Strewn && Array.IndexOf(DrownedPlan.Coins, (i, j)) >= 0) s.Drops.Burst(Items.Named("coin")!.Id, 1 + Hash.Below(x, y, 0x9E63, 3), cx, cy);
        int day = s.Tavern.DayNo;
        if (r.FishOn != day && Array.IndexOf(DrownedPlan.Fish, (i, j)) is >= 0 and var which) s.Drops.Burst(FishLeft(r, which, day), 1, cx, cy);
        if (Array.IndexOf(DrownedPlan.Slimes, (i, j)) is >= 0 and var slime && slime < r.Slimes)
        {
            Mob mob = s.Mobs.Spawn(Creatures.PuddleSlime, cx, cy);
            mob.OfWater = true;
        }
        // The last tile of all: what is left only once has been left.
        if (DrownedPlan.LastTile == (j - DrownedPlan.BasinY) * DrownedPlan.BasinWide + i - DrownedPlan.BasinX) (r.Strewn, r.FishOn) = (true, day);
    }

    void Lays(int x, int y, ushort tile, byte state)
    {
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.None) s.World.SetTile(TileLayer.Object, x, y, tile, state);
    }

    /// <summary>Which fish is left in one of the places of a room on a day: any that are caught in water under the ground, the rarer the seldomer.</summary>
    static ushort FishLeft(DrownedRoom r, int which, int day)
    {
        int roll = Hash.Below(r.X * 7 + which, r.Y * 5 + day, 0x9E64, 100), of = Hash.Below(r.X + which * 3, r.Y + day * 11, 0x9E65, 64);
        FishGrade grade = roll < 62 ? FishGrade.Common : roll < 92 ? FishGrade.Uncommon : FishGrade.Rare;
        int n = 0;
        foreach (FishKind fish in Fishes.All) if (fish.Grade == grade && Suits(fish)) n++;
        of %= Math.Max(1, n);
        foreach (FishKind fish in Fishes.All) if (fish.Grade == grade && Suits(fish) && of-- == 0) return Items.Named(fish.Name)!.Id;
        return Items.Named(Fishes.All[0].Name)!.Id;
    }

    // Those of still water under the ground.
    static bool Suits(FishKind fish) => (fish.Waters & FishWater.Still) != 0;

    // A tile is under water: what lies on it is under it, and whatever floats is carried to the ledge.
    void Drowns(DrownedRoom r, int x, int y)
    {
        int i = x - r.X, j = y - r.Y;
        ushort thing = s.World.GetTile(TileLayer.Object, x, y);
        for (int k = 0; k < DrownedPlan.Pots.Length; k++)
        {
            (string tile, int px, int py) = DrownedPlan.Pots[k];
            if ((px, py) != (i, j)) continue;
            if (thing != Tiles.Named(tile)!.Id) r.Broken |= 1 << k;
            else s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
        }
        if (thing == Tiles.DrownedChest) s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
        if (thing == Tiles.DrownedChestSide) s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
        for (int k = 0; k < s.Drops.All.Count; k++)
        {
            Drop drop = s.Drops.All[k];
            if (!drop.Body.Covers(x, y)) continue;
            (drop.Body.X, drop.Body.Y) = Ledge(r, drop.Body.X, drop.Body.Y);
            (drop.PreviousX, drop.PreviousY, drop.VH) = (drop.Body.X, drop.Body.Y, 70);
        }
        for (int k = s.Mobs.All.Count - 1; k >= 0; k--)
        {
            Mob mob = s.Mobs.All[k];
            if (!mob.Alive || !mob.Body.Covers(x, y) || (mob.Body.Crosses & Layers.Water) != 0) continue;
            if (mob.OfWater)
            {
                // It is in its water again, and forgets whom it had.
                if (s.Player.SwallowedBy == mob.Id) s.Player.GoesInto(0);
                s.Mobs.LetGo(mob);
            }
            else (mob.Body.X, mob.Body.Y) = Ledge(r, mob.Body.X, mob.Body.Y);
        }
    }

    /// <summary>The nearest place on the ledge from one in the basin, in art pixels.</summary>
    static (double X, double Y) Ledge(DrownedRoom r, double x, double y)
    {
        double west = (r.X + DrownedPlan.BasinX) * TS, north = (r.Y + DrownedPlan.BasinY) * TS, east = west + DrownedPlan.BasinWide * TS, south = north + DrownedPlan.BasinHigh * TS;
        double w = x - west, e = east - x, n = y - north, o = south - y, least = Math.Min(Math.Min(w, e), Math.Min(n, o));
        // (Beside the post, not into it.)
        double at = Math.Clamp(x, west + 9, east - 9), post = (r.X + DrownedPlan.PostX + 0.5) * TS;
        if (Math.Abs(at - post) < 16) at = post - 17;
        return least == o ? (at, south + 11) : least == n ? (Math.Clamp(x, west + 9, east - 9), north - 12) : least == w ? (west - 11, Math.Clamp(y, north + 9, south - 9)) : (east + 11, Math.Clamp(y, north + 9, south - 9));
    }

    DrownedRoom? Of(int x, int y) => all.Find(r => r.Here && x >= r.X && y >= r.Y && x < r.X + DrownedPlan.Wide && y < r.Y + DrownedPlan.High);

    /// <summary>E at the post: the chain is pulled, if the stone is in the drain.</summary>
    internal bool Pulls(int x, int y)
    {
        if (Of(x, y) is not { } r) return false;
        double fx = (x + 0.5) * TS, fy = (y + 1) * TS;
        if (r.Phase != DrownedPhase.Full)
        {
            s.Sounds.At(Cues.LockHolds, fx, fy);
            return true;
        }
        Goes(r, DrownedPhase.Pulled);
        s.Sounds.At(Cues.ChainRuns, fx, fy);
        Tell(DrownedMoment.Pulls, fx, fy, 0);
        return true;
    }

    /// <summary>E at the chest: its lid gives a little, and the third time it is open.</summary>
    internal bool Heaves(int x, int y)
    {
        if (Of(x, y) is not { Turns: < LidTurns } r || r.Gives >= 0) return false;
        double fx = (x + 1) * TS, fy = (y + 1) * TS;
        r.Turns++;
        r.Gives = 0;
        s.World.SetTile(TileLayer.Object, x, y, Tiles.DrownedChest, (byte)r.Turns);
        s.Sounds.At(r.Turns < LidTurns ? Cues.LidGives : Cues.ChestCreaks, fx, fy);
        if (r.Turns == LidTurns) s.Chests.Fills(x, y, s.Chests.DrawnFrom("drowned"));
        Tell(r.Turns < LidTurns ? DrownedMoment.Loosens : DrownedMoment.Lid, fx, fy, r.Turns);
        return true;
    }

    void Tell(DrownedMoment moment, double x, double y, int number) => Told?.Invoke(moment, x, y, number);

    /// <summary>One of its slimes is slain: it does not come back with the water.</summary>
    internal void Slain(Mob mob)
    {
        if (mob.OfWater && Of(Num.FloorToInt(mob.Body.X / TS), Num.FloorToInt(mob.Body.Y / TS)) is { Slimes: > 0 } r) r.Slimes--;
    }

    internal void Resume(IEnumerable<DrownedRoom> kept)
    {
        all.Clear();
        all.AddRange(kept);
    }

    internal ulong Mixed(ulong hash)
    {
        foreach (DrownedRoom r in all)
        {
            if (!r.Told) continue;
            hash = Hashing.Mix(Hashing.Mix(hash, (ulong)(uint)r.X << 32 | (uint)r.Y), (ulong)(uint)((int)r.Phase | r.Broken << 4 | r.Slimes << 16 | r.Turns << 20 | (r.Strewn ? 1 << 24 : 0)) | (ulong)(uint)r.FishOn << 32);
            foreach (double v in (ReadOnlySpan<double>)[r.Since, r.Level, r.Gives]) hash = Hashing.Mix(hash, v);
        }
        return hash;
    }
}
