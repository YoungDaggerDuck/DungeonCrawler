// The camps (milestone 29, decisions 0216 and 0258; the owner, 29 December 2026: "to keep the work alive and not turn stale over time! This also makes sure they are not one offs eg if they drop items the player wants to farm!"). There are clearings in the world with an old fireplace in them, more than there are camps. In some of them
// raven thieves live, and in some goblins. A camp grows by the day (CampPlan.cs). Whoever is beaten there is gone; if the last of them is, the fire goes out, and after two days one comes back to look, and after three all are there again, with something new in the chest. But with every tent or hut of it down the camp is no more, and a day later another of the same folk settles in
// a clearing far from the player, whoever lived there before.
//
//   Camps.Lays.cs      what stands in a camp, set up as it grows, while nobody is near
//   Camps.Folk.cs      its people while nobody disturbs them: by the fire, on watch, asleep; how they wake, call each other and ring
//   Camps.Huts.cs      goblins alone: in their huts and out of them, up in their tower and down with it
//   Camps.Cage.cs      whoever is in the cage, and what comes of letting them out
//
// Its people are creatures (Mob.Camp says of which camp, Mob.Post which place is theirs) while the player is near, and only a bit each while not: they are let go as the player leaves, and stand at their places again as they come back.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Camps(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How long the fire burns on once the last of them has fallen, in seconds; and how far from the player a new camp settles at the least, in tiles.</summary>
    public const double FireLasts = 14;
    public const int FarOff = 70;

    readonly GameSession s = session;
    readonly List<Camp> all = [];

    // The hours at which another camp settles somewhere, whose, and whether that is on the strand.
    readonly List<(double At, CampFolk Folk, bool Ashore)> settles = [];
    bool begun;
    (int Cx, int Cy)? looked;

    /// <summary>What there is to be seen and heard: what, where in art pixels, and a number that goes with it.</summary>
    public event Action<CampMoment, double, double, int>? Told;

    /// <summary>The clearings that are known, lived in or not.</summary>
    public IReadOnlyList<Camp> All => all;

    /// <summary>Whether somebody of the tavern sits in one of their cages, and so is nowhere else.</summary>
    public bool Holds(Folk who) => who == Captive && all.Exists(c => c.Captive == 1);

    public Camp? Of(int number) => number > 0 && number <= all.Count ? all[number - 1] : null;

    /// <summary>The camp whose clearing has its corner on a tile; nothing if that is no clearing one knows.</summary>
    public Camp? At(int x, int y)
    {
        foreach (Camp c in all)
            if (c.X == x && c.Y == y) return c;
        return null;
    }

    double Now => s.Tavern.Hours;

    /// <summary>What a clearing of the plan is called by whoever knows who lives there (CampPlan.NameOf); nothing while nobody does, or for what is no clearing.</summary>
    public string? NameOf(string structure, int x, int y) => CampPlan.Of(structure) >= 0 && At(x, y) is { Lived: true } c ? CampPlan.NameOf(c.Folk) : null;

    /// <summary>The nearest camp of a folk to a tile, of those that are lived in; nothing if there is none.</summary>
    public Camp? Nearest(CampFolk folk, int x, int y)
    {
        Camp? best = null;
        foreach (Camp c in all)
            if (c.Lived && c.Folk == folk && (best == null || Far2(c, x, y) < Far2(best, x, y))) best = c;
        return best;

        static long Far2(Camp c, long x, long y) => (c.X - x) * (c.X - x) + (c.Y - y) * (c.Y - y);
    }

    /// <summary>One tick, before the creatures move.</summary>
    public void Step(double dt)
    {
        if (s.Generation.Plan is not { } plan) return;
        if (!begun) Begins(plan);
        (int, int) chunk = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (looked != chunk)
        {
            looked = chunk;
            Finds(plan);
            FindsLandings(plan);
        }
        if (s.TickNo % 60 == 0) Settle();
        for (int k = 0; k < all.Count; k++)
        {
            Camp c = all[k];
            if (!c.Here)
            {
                if (Rings.Within(s.Player.Body, c.X, c.Y, c.Layout.Wide, c.Layout.High, Rings.Ready) && Made(c)) Arrives(c);
                continue;
            }
            if (!Rings.Within(s.Player.Body, c.X, c.Y, c.Layout.Wide, c.Layout.High, Rings.Leaves)) Leaves(c);
            else StepHere(c, dt);
        }
        StepFreed(dt);
    }

    // The clearings on home's land, as a world begins: in some of them a camp has been for a while, the oldest farthest from home.
    void Begins(Plan plan)
    {
        begun = true;
        foreach (Laid laid in plan.Landmarks.Everywhere()) Knows(plan, laid, true);
        List<Camp> order = [.. all.OrderBy(c => Hash.Bits(c.X, c.Y, 0xCA3B))];
        ReadOnlySpan<double> ages = [0.2, 1.4, 3.2, 6.5];
        for (int folk = 0; folk < 2; folk++)
        {
            List<Camp> some = [.. order.Skip(folk * CampPlan.NearHome).Take(CampPlan.NearHome).OrderBy(c => Math.Abs((long)c.X) + Math.Abs((long)c.Y))];
            for (int k = 0; k < some.Count; k++) (some[k].Folk, some[k].Since) = ((CampFolk)folk, Calendar.Begins - 24 * ages[Math.Min(k, ages.Length - 1)]);
        }
    }

    Camp? Knows(Plan plan, Laid laid, bool nearHome)
    {
        int shape = CampPlan.Of(plan.Structures.All[laid.Kind].Kind.Name);
        if (shape < 0 || At(laid.X, laid.Y) != null) return null;
        BiomeRule land = plan.Rules.Biomes[plan.Map.At(laid.X + laid.Width / 2, laid.Y + laid.Height / 2).Biome];
        var camp = new Camp { Number = all.Count + 1, X = laid.X, Y = laid.Y, Shape = shape, NearHome = nearHome, Seen = Now, Land = land.Kind.Name == "cinderways" ? CampLand.Ash : CampLand.Moss };
        all.Add(camp);
        return camp;
    }

    // Clearings farther out, as somebody comes near one: in two of three somebody lives.
    void Finds(Plan plan)
    {
        int x = Num.FloorToInt(s.Player.Body.X / TS), y = Num.FloorToInt(s.Player.Body.Y / TS);
        foreach (Laid laid in plan.PlacedIn(x - Rings.Ready, y - Rings.Ready, x + Rings.Ready, y + Rings.Ready))
            if (Knows(plan, laid, false) is { } camp && Hash.Hash2(camp.X, camp.Y, 0xCA3C) < 0.67) (camp.Folk, camp.Since) = ((CampFolk)Hash.Below(camp.X, camp.Y, 0xCA3E, 2), Now - 24 * (0.3 + 9 * Hash.Hash2(camp.X, camp.Y, 0xCA3D)));
    }

    // And the places on the strand where goblins have come ashore (Gen/Landings.cs): there is somebody at each of them, some lately come and some long there.
    void FindsLandings(Plan plan)
    {
        if (plan.Landings is not { } landings) return;
        int x = Num.FloorToInt(s.Player.Body.X / TS), y = Num.FloorToInt(s.Player.Body.Y / TS);
        (int X, int Y) from = Landings.SquareOf(x - Rings.Ready, y - Rings.Ready), to = Landings.SquareOf(x + Rings.Ready, y + Rings.Ready);
        for (int sy = from.Y; sy <= to.Y; sy++)
            for (int sx = from.X; sx <= to.X; sx++)
                if (landings.In(sx, sy) is { } l && At(l.X, l.Y) == null)
                    all.Add(new Camp { Number = all.Count + 1, X = l.X, Y = l.Y, Shape = l.Shape, Seen = Now, Land = CampLand.Shore, Folk = CampFolk.Goblins, Since = Now - 24 * (0.3 + 9 * Hash.Hash2(l.X, l.Y, 0xCA3D)) });
    }

    bool Made(Camp c) => s.World.ChunkAt(c.X, c.Y) != null && s.World.ChunkAt(c.X + c.Layout.Wide - 1, c.Y + c.Layout.High - 1) != null && s.World.ChunkAt(c.X + c.Layout.Wide - 1, c.Y) != null && s.World.ChunkAt(c.X, c.Y + c.Layout.High - 1) != null;

    // The player comes near: what has become of the camp since somebody was here last is so now, before anything of it can be seen.
    void Arrives(Camp c)
    {
        (c.Here, c.Alarm, c.Rings, c.Lured, c.Angry, c.Dims) = (true, 0, 0, 0, false, 0);
        double away = Now - c.Seen;
        c.Seen = Now;
        if (c.Since is not { } since)
        {
            Burns(c, false);
            return;
        }
        double days = (Now - since) / 24;
        int stage = days < CampPlan.Second ? 1 : days < CampPlan.Third ? 2 : CampPlan.Stages, everybody = Everybody(c, stage);
        bool back = false;
        if (c.Beaten is { } beaten)
        {
            double still = (Now - beaten) / 24;
            if (still < CampPlan.Still)
            {
                c.Alive = 0;
                Burns(c, false);
                return;
            }
            if (still < CampPlan.Still + CampPlan.Back)
            {
                // One of them has come back to look, and has lit the fire.
                c.Alive = 1;
                Burns(c, true);
                Stand(c);
                return;
            }
            (c.Beaten, back) = (null, true);
        }
        bool grows = stage > c.Stage;
        // (Whoever was missing is made up for once they have been left alone for a day.)
        if (grows || back || away >= 24) c.Alive = everybody;
        if (grows || back || away >= 24) Furnish(c, stage, back);
        Burns(c, true);
        if (!Standing(c))
        {
            // Nothing of it could be set up, because somebody has built there: they go elsewhere.
            Ends(c);
            return;
        }
        Stand(c);
    }

    static int Everybody(Camp c, int stage)
    {
        int bits = 0;
        for (int k = 0; k < c.Setting.Posts.Length; k++)
            if (c.Setting.Posts[k].Stage <= stage) bits |= 1 << k;
        return bits;
    }

    // And leaves: its people are let go, and are only counted from here on.
    void Leaves(Camp c)
    {
        // (Who of them is alive it knows already, to a few ticks: with a jump they may be gone before this.)
        c.Here = false;
        c.Seen = Now;
        for (int k = s.Mobs.All.Count - 1; k >= 0; k--)
            if (s.Mobs.All[k].Camp == c.Number) s.Mobs.LetGo(s.Mobs.All[k]);
        if (freed?.Camp == c.Number) freed = null;
    }

    void StepHere(Camp c, double dt)
    {
        if (c.Rings > 0)
        {
            c.Rings = c.Rings - dt < dt / 2 ? 0 : c.Rings - dt;
            if (c.Rings == 0 || s.TickNo % 9 == 0) Swings(c);
        }
        c.Lured = Math.Max(0, c.Lured - dt);
        if (c.Folk == CampFolk.Goblins) StepHuts(c);
        if (c.Dims > 0)
        {
            c.Dims = c.Dims - dt < dt / 2 ? 0 : c.Dims - dt;
            if (c.Dims == 0 && c.Beaten != null) Burns(c, false, told: true);
        }
        if (!c.Lived) return;
        bool after = false;
        IReadOnlyList<Mob> mobs = s.Mobs.All;
        for (int k = 0; k < mobs.Count; k++)
            if (mobs[k].Camp == c.Number && mobs[k].Alive && mobs[k].State is not (MobState.Idle or MobState.Dying)) after = true;
        c.Alarm = after ? c.Alarm + dt : 0;
        if (s.TickNo % 6 != 0) return;
        if (c.Alive != 0)
        {
            c.Alive = Living(c);
            if (c.Alive == 0)
            {
                (c.Beaten, c.Dims) = (Now, FireLasts);
                Tell(CampMoment.Beaten, c);
                if (Standing(c)) s.Note(new Note(NoteKind.Told, c.Folk == CampFolk.Goblins ? "Quiet now. While a hut stands, they will be back" : "Quiet now. While a tent stands, they will be back"));
            }
        }
        if (s.TickNo % 30 == 0 && c.Stage > 0 && !Standing(c))
        {
            Ends(c);
            Tell(CampMoment.TornDown, c, (int)c.Folk);
            s.Note(new Note(NoteKind.Told, "That camp is gone. They will settle somewhere else"));
        }
    }

    // The bell goes to and fro while it is rung, and hangs still again: which of its three pictures it is, is its tile's state.
    void Swings(Camp c)
    {
        if (c.Setting.Bell is not { } bell) return;
        int x = c.X + bell.X, y = c.Y + bell.Y;
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.CampBell) s.World.SetTile(TileLayer.Object, x, y, Tiles.CampBell, (byte)(c.Rings > 0 ? 1 + s.TickNo / 9 % 2 : 0));
    }

    int Living(Camp c)
    {
        int bits = 0;
        IReadOnlyList<Mob> mobs = s.Mobs.All;
        for (int k = 0; k < mobs.Count; k++)
            if (mobs[k].Camp == c.Number && mobs[k].Alive) bits |= 1 << mobs[k].Post;
        return bits;
    }

    // A camp that is no more: whoever is left of it goes their own way.
    void Ends(Camp c)
    {
        (c.Since, c.Beaten, c.Left, c.Stage, c.Alive, c.Captive) = (null, null, Now, 0, 0, 0);
        settles.Add((Now + 24 * CampPlan.Settles, c.Folk, c.Layout.Ashore));
        for (int k = 0; k < s.Mobs.All.Count; k++)
            if (s.Mobs.All[k].Camp == c.Number) (s.Mobs.All[k].Camp, s.Mobs.All[k].Roaming) = (0, true);
    }

    // Another camp settles: in the empty clearing that is farthest from the player, of those that are known.
    void Settle()
    {
        for (int k = settles.Count - 1; k >= 0; k--)
        {
            if (settles[k].At > Now) continue;
            Camp? best = null;
            double most = FarOff;
            foreach (Camp c in all)
            {
                // (Who came over the sea comes ashore again, but not where they have just been driven out; and nobody else lives there.)
                if (c.Lived || c.Here || c.Layout.Ashore != settles[k].Ashore || c.Layout.Ashore && c.Left is { } gone && Now - gone < 24 * CampPlan.Shuns) continue;
                double far = Math.Max(Math.Abs(s.Player.Body.X / TS - c.X), Math.Abs(s.Player.Body.Y / TS - c.Y));
                // (Where somebody has just been driven out they go last; and they would rather stay on home's land, where they are met.)
                if (far > FarOff && !(c.Left is { } left && Now - left < 24 * CampPlan.Shuns)) far += c.NearHome ? 2e6 : 1e6;
                if (far > most) (most, best) = (far, c);
            }
            if (best == null) continue;
            (best.Folk, best.Since, best.Stage, best.Alive) = (settles[k].Folk, Now, 0, 0);
            settles.RemoveAt(k);
        }
    }

    void Tell(CampMoment moment, Camp c, int number = 0) => Told?.Invoke(moment, (c.X + c.Layout.Wide / 2.0) * TS, (c.Y + c.Layout.High / 2.0) * TS, number);

    void Tell(CampMoment moment, double x, double y, int number = 0) => Told?.Invoke(moment, x, y, number);

    /// <summary>One captain in so many has his crossbow with him (decision 0247), and the last of so many always, if none before him had. There is one in a world.</summary>
    public const int CaptainsToOne = 3;

    // How many have fallen without it.
    int captains;

    /// <summary>A captain has fallen.</summary>
    internal void CaptainFell(Mob mob)
    {
        if (s.Shore.Had(Items.Blackbeak)) return;
        if (s.Random.Below(Math.Max(1, CaptainsToOne - captains)) != 0)
        {
            captains++;
            return;
        }
        s.Shore.First(Items.Blackbeak);
        s.Drops.Burst(Items.Blackbeak, 1, mob.Body.X, mob.Body.Y);
    }

    /// <summary>What is saved of it: every clearing known, when others settle, and whoever has just been let out.</summary>
    public CampsKept Keep() => new(begun, [.. all], [.. settles], freed, seized) { Captains = captains };

    internal void Resume(CampsKept kept)
    {
        begun = kept.Begun;
        all.Clear();
        all.AddRange(kept.All);
        settles.Clear();
        settles.AddRange(kept.Settles);
        (freed, seized, captains) = (kept.Freed, kept.Seized, kept.Captains);
    }

    internal ulong Mixed(ulong h)
    {
        foreach (Camp c in all)
        {
            h = Hashing.Mix(h, ((ulong)(uint)c.X << 32) | (uint)c.Y);
            foreach (double v in (ReadOnlySpan<double>)[c.Since ?? -1e9, c.Beaten ?? -1e9, c.Left ?? -1e9, c.Seen, c.Alarm, c.Rings, c.Lured, c.Dims]) h = Hashing.Mix(h, v);
            h = Hashing.Mix(h, (ulong)(uint)c.Alive << 16 | (uint)(c.Stage | c.Captive << 4 | (c.Here ? 64 : 0) | (c.Angry ? 128 : 0) | (c.NearHome ? 256 : 0) | (int)c.Folk << 9 | (int)c.Land << 11));
        }
        foreach ((double at, CampFolk folk, bool ashore) in settles) h = Hashing.Mix(Hashing.Mix(h, at), (uint)folk + (ashore ? 8u : 0));
        if (freed is { } f)
        {
            h = f.Self.Mixed(h);
            foreach (double v in (ReadOnlySpan<double>)[f.For, f.DX, f.DY]) h = Hashing.Mix(h, v);
            h = Hashing.Mix(h, (uint)(f.Camp | f.What << 12 | f.Met << 16 | (f.Leaves ? 1 << 24 : 0)));
        }
        if (captains > 0) h = Hashing.Mix(h, 0xCA97UL + (ulong)(uint)captains);
        return seized > 0 ? Hashing.Mix(h, (ulong)seized) : h;
    }
}
