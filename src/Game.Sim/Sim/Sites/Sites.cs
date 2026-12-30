// What comes of whoever comes to a site (milestone 29, decision 0213; the owner, 29 December 2026: "More stuff that sort of not only looks like someone has been there but feels alive - can be interacted with"). One system for all of them, in a file for each thing they do; what is done for good is
// tiles, what comes back of itself is the growth table's, and only what is under way is kept here, saved and hashed.
//
//   Sites.Bath.cs      sitting in warm water, which gives hearts back; and what one throws into it, which does more
//   Sites.Dust.cs      a great glowcap shaken: its dust is light, for a while
//   Sites.Bounce.cs    caps that throw whoever steps on them, and one who lands on top of a great one
//   Sites.Poppies.cs   flowers that spit fire at whatever has brushed them, and set each other off
//   Sites.Bees.cs      honey out of a hive, and what comes of taking too much
//   Sites.Rings.cs     what is of crystal rings when it is struck
//   Sites.Lake.cs      a chest on the bottom of the blind lake, and how it comes up
//   Sites.Steps.cs     stones in black water that sink under whoever stops on them
//   Sites.Roof.cs      the roof of the mother lode, which its ore holds up
//   Sites.Bell.cs      the great bell, whose note the rock answers
//
// What is used is used with E or with a click on the thing itself (Wild.cs): a tile that says it is Handy, as far off as it says.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites(GameSession session)
{
    const int TS = World.TS;

    readonly GameSession s = session;

    /// <summary>What there is to be seen and heard of it: what, where in art pixels, and a number that goes with it.</summary>
    public event Action<SiteMoment, double, double, int>? Told;

    /// <summary>True while the player goes nowhere of their own: they sit in the water, or are on their way in or out.</summary>
    public bool Holds => Bathes;

    /// <summary>What can be used from where the player is.</summary>
    internal void Offers(ref Wild.Search look)
    {
        if (Holds) return;
        OffersBath(ref look);
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt(s.Player.Body.Y / TS);
        for (int y = py - 3; y <= py + 3; y++)
            for (int x = px - 3; x <= px + 3; x++)
            {
                ushort tile = s.World.GetTile(TileLayer.Object, x, y);
                double off = Tiles.Handy[tile];
                if (off <= 0) continue;
                // (A click with a pick on what a pick breaks is the pick's: it takes up a cart, fells a great glowcap, breaks a hive.)
                if (look.Pointed && Tiles.Of(tile).Health > 0 && !s.Chimes.Whole(tile, x, y) && Items.Of(s.Player.Held.Item).Blow == "pick") continue;
                // (Nothing is to be done with a bell that is just being rung.)
                if (tile == Tiles.GreatBell && bells.Exists(b => b.X == x && b.Y == y && b.For < 10)) continue;
                (double wide, double high) = tile switch { Tiles.GreatBell => (44.0, 44.0), Tiles.GreatGlowcap => (44.0, 40.0), Tiles.MineCart or Tiles.MineCartFull => (28.0, 28.0), Tiles.CampBell => (20.0, 36.0), Tiles.YesterChest or Tiles.DrownedChest => (30.0, 28.0), Tiles.DrownedPost => (22.0, 20.0), Tiles.YesterPlinth => (18.0, 34.0), >= Tiles.GreatCrystalFirst and < Tiles.GreatCrystalOpenFirst => (26.0, 50.0), Tiles.VigilChest => (32.0, 26.0), Tiles.Brazier => (22.0, 28.0), _ => (22.0, 24.0) };
                // (The chest of yesterday is over two tiles, and there is nothing more in it once it is open.)
                if (tile == Tiles.YesterChest && s.World.GetState(TileLayer.Object, x, y) != 0 || tile == Tiles.DrownedChest && s.World.GetState(TileLayer.Object, x, y) >= Drowned.LidTurns || tile == Tiles.DrownedPost && s.World.GetState(TileLayer.Object, x, y) != 0) continue;
                // A cage is used by its front row alone, and only while somebody is in it.
                if (tile == Tiles.CampCage && (Tiles.PartOf(tile, s.World.GetState(TileLayer.Object, x, y)) is not (1, 0) || Tiles.OwnOf(s.World.GetState(TileLayer.Object, x, y)) > 0)) continue;
                if (tile == Tiles.CampCage) (wide, high) = (46, 44);
                look.Offer(WildThing.Site, Wild.Pack(x, y), (x + (tile is Tiles.YesterChest or Tiles.DrownedChest ? 1.0 : 0.5)) * TS, (y + 1) * TS - 1, wide, high, off);
            }
    }

    /// <summary>Uses what stands on a tile. It says whether anything came of it.</summary>
    internal bool Use(int x, int y) => s.World.GetTile(TileLayer.Object, x, y) switch
    {
        Tiles.GreatGlowcap => Shake(x, y),
        Tiles.Hive => UsesHive(x, y),
        Tiles.GreatBell => PullsRope(x, y),
        Tiles.MineCart => s.Riding.Boards(x, y),
        Tiles.MineCartFull => s.Riding.Tips(x, y),
        Tiles.StuckPick => PullsPick(x, y),
        Tiles.Kettle => s.Hermit.UsesKettle(x, y),
        Tiles.CampBell => s.Camps.RingsBell(x, y),
        Tiles.CampCage => s.Camps.OpensCage(x, y),
        Tiles.Brazier => s.Vigils.Lights(x, y),
        Tiles.DrownedPost => s.Drowned.Pulls(x, y),
        Tiles.DrownedChest => s.Drowned.Heaves(x, y),
        Tiles.YesterPlinth => s.Yesterdays.Takes(x, y),
        Tiles.YesterChest => s.Yesterdays.Opens(x, y),
        Tiles.VigilChest => s.Vigils.Asks(x, y),
        >= Tiles.GreatCrystalFirst and < Tiles.GreatCrystalOpenFirst => s.Chimes.Asks(x, y),
        >= Tiles.ChimeFirst and < Tiles.ChimeFirst + Chimes.Notes => s.Chimes.Rings_(x, y) || true,
        _ => Tiles.IsWarm(s.World.GetTile(TileLayer.Ground, x, y)) && UsesSpring(x, y),
    };

    /// <summary>One tick, after everybody has moved.</summary>
    public void Step(in PlayerInput input, double dt)
    {
        StepBath(input, dt);
        StepSteeps(dt);
        StepBounces(dt);
        StepStones(dt);
        StepRoofs(dt);
        StepBells(dt);
        StepPoppies();
        StepBees(dt);
    }

    // A pick somebody drove into a stone: it comes out, and the stone comes apart.
    bool PullsPick(int x, int y)
    {
        s.World.SetTile(TileLayer.Object, x, y, Tiles.LooseStones);
        s.Sounds.At(Cues.PickComes, (x + 0.5) * TS, (y + 1) * TS);
        Tell(SiteMoment.PickComes, (x + 0.5) * TS, (y + 1) * TS);
        s.Giving.Give(Items.CopperPick, (x + 0.5) * TS, (y + 0.6) * TS);
        return true;
    }

    void Tell(SiteMoment moment, double x, double y, int number = 0) => Told?.Invoke(moment, x, y, number);

    /// <summary>What is under way, for a save.</summary>
    public SitesKept Keep() => new(bath, [.. fuses], stirred) { Steeps = [.. steeps], Bounces = bounces, LandedFor = bounces > 0 ? landedFor : 99, Stepped = [.. stepped], Roofs = [.. roofs], Falling = [.. falling], Swarm = swarm, Bells = [.. bells] };

    internal void Resume(SitesKept kept)
    {
        (bath, stirred) = (kept.Bath, kept.Stirred);
        fuses.Clear();
        fuses.AddRange(kept.Fuses);
        steeps.Clear();
        steeps.AddRange(kept.Steeps);
        (bounces, landedFor) = (kept.Bounces, kept.LandedFor);
        stepped.Clear();
        stepped.AddRange(kept.Stepped);
        roofs.Clear();
        roofs.AddRange(kept.Roofs);
        falling.Clear();
        falling.AddRange(kept.Falling);
        swarm = kept.Swarm;
        bells.Clear();
        bells.AddRange(kept.Bells);
    }

    internal ulong Mixed(ulong h)
    {
        if (bath is { } b)
            foreach (double v in (ReadOnlySpan<double>)[b.X, b.Y, b.FromX, b.FromY, b.For, b.OutFor]) h = Hashing.Mix(h, v);
        foreach ((int x, int y, long at) in fuses) h = Hashing.Mix(Hashing.Mix(h, ((ulong)(uint)x << 32) | (uint)y), (ulong)at);
        foreach (SiteSteep steep in steeps) h = Hashing.Mix(Hashing.Mix(h, ((ulong)(uint)steep.X << 32 | (uint)steep.Y) ^ (ulong)steep.What << 60), steep.Left);
        foreach (SiteStep step in stepped) h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)step.X << 32 | (uint)step.Y), step.For);
        foreach (SiteRoof roof in roofs) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)roof.X << 32 | (uint)roof.Y), (ulong)roof.Taken), roof.Gives);
        foreach (SiteStone stone in falling) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, stone.X), stone.Y), stone.For);
        if (swarm is { } bees) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(Hashing.Mix(h, bees.X), bees.Y), bees.Left), bees.Next);
        foreach (SiteBell bell in bells) h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)bell.X << 32 | (uint)bell.Y), bell.For);
        if (bounces > 0) h = Hashing.Mix(Hashing.Mix(h, (ulong)bounces), landedFor);
        return stirred > 0 ? Hashing.Mix(h, stirred) : h;
    }
}
