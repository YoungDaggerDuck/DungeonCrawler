// The rest of the dead, the eye that flies, and the living pots (decision 0265; Scene.Foes.cs is the hub): which of their poses shows at a moment, what of them gives light, how they lie in wait, and how each of them goes. All of it is read from the creature; only what has come down and is seen for a while (a thrown trident) is kept.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba MinersLamp = new(255, 214, 130), KeepersLight = new(255, 186, 96), EyeGlow = new(255, 186, 74);
    static readonly Rgba[] LinenBits = [Rgba.Hex("#ecdfbc"), Rgba.Hex("#d6c49c"), Rgba.Hex("#b4a07e")], SeaDrops = [Rgba.Hex("#b4dccc"), Rgba.Hex("#80bcb4"), Rgba.Hex("#52989a")], CloakBits = [Rgba.Hex("#8a90b4"), Rgba.Hex("#5a6090"), Rgba.Hex("#3a4070")];
    static readonly Rgba[] ClayBits_ = [Rgba.Hex("#f4ae6a"), Rgba.Hex("#dc8646"), Rgba.Hex("#48b09c")], PorcBits = [Rgba.Hex("#ffffff"), Rgba.Hex("#bfcde5"), Rgba.Hex("#5484e0")], TerraBits = [Rgba.Hex("#e89a70"), Rgba.Hex("#cc7450"), Rgba.Hex("#5e4642")], JellyBits = [Rgba.Hex("#ffd050"), Rgba.Hex("#a89ac0"), Rgba.Hex("#584a70")];
    static readonly Rgba[] SpiritBits = [Rgba.Hex("#d4f4e8"), Rgba.Hex("#a2d8d6"), Rgba.Hex("#6eb0c0")];
    static readonly Rgba SpiritLight = new(120, 214, 220);

    // How high an eye flies over its shadow.
    const double EyeFlies = 15;

    // Who has gone to pieces already, by number, so that it is seen to once; and the tridents that stand in the ground, from which side they came, and since when.
    readonly HashSet<int> wentDown = [];
    readonly List<(double X, double Y, bool FromLeft, double At)> forks = [];

    void AttachOdd(GameSession session)
    {
        session.Flight.Met += (shot, met) =>
        {
            if (shot.Kind.Name != "trident" || met != null) return;
            if (forks.Count > 8) forks.RemoveAt(0);
            forks.Add((shot.X, shot.Y + 4, shot.DirX > 0, session.Clock));
        };
    }

    // How a blow or a shot of an ordinary one is seen: it comes up, is held, comes down, and is taken back. A run is held until it goes, and bends forward while it does.
    FoePose StrikePose(Mob mob, double t)
    {
        if (mob.Shoots.Length > 0) return t < 0.13 ? FoePose.Ready0 : t < Attack.Aims ? FoePose.Ready : t < Attack.Aims + 0.05 ? FoePose.Strike0 : t < Attack.Aims + 0.16 ? FoePose.Strike1 : FoePose.Strike2;
        BlowKind blow = mob.Blow!;
        double since = t - blow.Windup;
        if (since < 0) return t < 0.12 ? FoePose.Ready0 : FoePose.Ready;
        if (blow.Leaps > 0) return since < blow.Leaps * 0.7 ? FoePose.Ready : since < blow.Leaps ? FoePose.Strike0 : since < blow.Leaps + 0.30 ? FoePose.Strike1 : since < blow.Leaps + 0.44 ? FoePose.Strike2 : FoePose.Stand;
        if (blow.Runs > 0) return Charge.Running(mob) ? since < 0.05 ? FoePose.Strike0 : FoePose.Strike1 : since < blow.Runs + 0.12 ? FoePose.Strike1 : since < blow.Runs + 0.22 ? FoePose.Strike2 : FoePose.Stand;
        return since < blow.LandsAt * 0.7 ? FoePose.Strike0 : since < blow.LandsAt + Gaze.LooksUpAfter ? FoePose.Strike1 : since < blow.LandsAt + Gaze.LooksUpAfter + 0.12 ? FoePose.Strike2 : FoePose.Stand;
    }

    // How far each goes with a whole walk, both feet, in art pixels; how broad a shade it throws.
    static (double Way, int Shade) GaitOf(ushort kind) => kind switch
    {
        Creatures.Shroud => (19, 15), Creatures.Drowned => (21, 17), Creatures.DeadMiner => (21, 18), Creatures.LanternKeeper => (26, 17),
        Creatures.Crockling or Creatures.Flowerpot => (15, 12), Creatures.Vase => (17, 11), Creatures.PotPile => (14, 12), Creatures.CrabJar => (15, 20), Creatures.LidPotling => (34, 9), Creatures.Potling or Creatures.TerraPotling => (15, 9), _ => (12, 8),
    };

    void AddOdd(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        if (Creatures.IsPeeper(kind))
        {
            AddPeeper(mob, session, between);
            return;
        }
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH;
        bool dying = mob.State == MobState.Dying, waits = mob.Kind.Hides && mob.State == MobState.Idle, pot = Creatures.IsPot(kind);
        if (dying && Goes(mob, x, feet, t)) return;
        (double way, int shade) = GaitOf(kind);
        int water = dying ? 0 : Wades(x, feet);
        double rises = mob.Kind.Hides && mob.State == MobState.Chase && mob.Held > 0 && mob.Kind.Rises > 0 ? Math.Clamp(1 - mob.Held / mob.Kind.Rises, 0, 1) : 1, aside = 0, high = 0;
        FoePose pose;
        if (dying) pose = FoePose.Down0 + Math.Min(3, (int)(t / (pot ? 0.07 : 0.10)));
        else if (waits) pose = kind == Creatures.Drowned ? FoePose.Stand : FoePose.Hides;
        else if (rises < 1 && pot)
        {
            // It rattles first, and then it is up on its feet, a hop high.
            aside = rises < 0.55 ? (int)(clock * 30) % 2 == 0 ? 0.5 : -0.5 : 0;
            pose = rises < 0.55 ? FoePose.Hides : FoePose.Stand;
            high = rises < 0.55 ? 0 : 5 * Math.Sin(Math.PI * (rises - 0.55) / 0.45);
        }
        else if (mob.State == MobState.Attack)
        {
            pose = StrikePose(mob, t);
            // The drowned stab with what they otherwise throw.
            if (kind == Creatures.Drowned && mob.Blow != null) pose = pose switch { FoePose.Ready0 or FoePose.Ready => FoePose.Other0, FoePose.Strike0 or FoePose.Strike1 => FoePose.Other1, _ => FoePose.Stand };
            if (mob.Blow is { Leaps: > 0 } leaps) high = Springs(mob, leaps, x, feet, t);
            if (mob.Blow is { Glints: true } glints) AddGlint(art.Foe(kind).Of(mob.Heading, pose, mob.Upward), x, feet, t - (glints.Windup - glints.SetFor));
        }
        else if (mob.State == MobState.Digs)
        {
            double u = t % Tunnel.Stroke;
            pose = u < 0.10 ? FoePose.Ready0 : u < Tunnel.Falls - 0.05 ? FoePose.Ready : u < Tunnel.Falls ? FoePose.Strike0 : u < Tunnel.Falls + 0.12 ? FoePose.Strike1 : FoePose.Strike2;
        }
        else if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs || mob.Dazed) pose = FoePose.Hurt;
        else if (mob.Out > 0) pose = FoePose.Empty;
        // (One whose trident is gone feels about for another.)
        else if (kind == Creatures.Drowned && mob.Before == 1 && mob.Rest > 0.7 && !Goes(mob)) pose = FoePose.Strike2;
        else pose = Goes(mob) ? FoeStep(mob, x, y, way) : FoePose.Stand;

        FoePictures own = kind == Creatures.PotPile ? PileOf(mob, x, feet, dying) : art.Foe(kind);
        Picture picture = own.Of(dying || waits ? Heading.South : mob.Heading, pose, mob.Upward);
        double struck = StruckLeft(mob), up = mob.Does == Ploy.Springs ? Math.Clamp(mob.MindFor / Ploys.SpringsFor, 0, 1) : 0;
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, struck);
        high += 16 * up * (1 - up);
        if (Creatures.IsPotling(kind) && mob.Lived < 0.42 && !dying) high += 34 * (mob.Lived / 0.42) * (1 - mob.Lived / 0.42);
        int wades = dying ? 0 : Math.Min(water, colour.Height / 4);
        // It lies in the shallows with its weed out, and comes up out of them.
        if (kind == Creatures.Drowned && water > 0) wades = waits ? 15 + (int)Math.Round(Math.Sin(clock * 1.9 + mob.Id)) : Math.Max(wades, (int)(15 * (1 - rises)));
        if (kind == Creatures.Drowned && rises is > 0 and < 1 && fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-7.0, 7.0), Y = feet, H = fishChance.Between(8.0, 22.0), VH = -40, Lasts = 0.35, Colour = SeaDrops[fishChance.Below(3)], Size = 1, Weight = 200 });
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x + aside, Y = feet + wades / 2, H = high, Sunk = wades, Order = 3, Id = mob.Id, ShadowWidth = wades > 0 ? 0 : waits && !pot ? 0 : shade });
        if (dying) return;
        if (waits) Glints(session, mob, x, feet, clock);
        else if (mob.Kind.Manner.Eyes) SettleOn(mob.Id, session.World, art.Foe(kind).Of(mob.Heading, FoePose.Stand, mob.Upward), picture, session.Clock, shows: struck <= 0 && wades == 0);
        Stars(mob, x, feet, clock, own.Top + 2, pot ? 7 : 9);
        (double lx, double ly) = mob.LooksAlong;
        if (kind == Creatures.DeadMiner) Lights.Add(new MovingLight { X = x + lx * 13, Y = feet - 6 + ly * 10, Reach = 4.2, Colour = MinersLamp, Strength = 0.86 + 0.04 * Math.Sin(clock * 7 + mob.Id) });
        else if (kind == Creatures.LanternKeeper && mob.Out <= 0) Lights.Add(new MovingLight { X = x + (mob.Heading == Heading.West ? -9 : 9), Y = feet - 8, Reach = mob.Kind.Rouses, Colour = KeepersLight, Strength = 0.95 + 0.04 * Math.Sin(clock * 6.3) + 0.03 * Math.Sin(clock * 17) });
        else if (kind == Creatures.LanternKeeper && mob.Out < Rousing.LightsFor && fishChance.Below(3) == 0) Temple.Dust.Add(new Dust.Speck { X = x + 9 + fishChance.Between(-2.0, 2.0), Y = feet, H = 12, VH = 14, Lasts = 0.4, Colour = BatSparks[fishChance.Below(3)], Size = 1, Shines = true });
        else if (Creatures.IsPotling(kind))
        {
            // A little light goes with it, and some of its mist stays behind. Out of its pot it comes with a leap.
            Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 2.6, Colour = SpiritLight, Strength = 0.62 + 0.05 * Math.Sin(clock * 5 + mob.Id) });
            if (Goes(mob) && fishChance.Below(3) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-3.0, 3.0), Y = feet - 1, H = fishChance.Between(1.0, 7.0), VH = 7, Lasts = fishChance.Between(0.3, 0.6), Colour = SpiritBits[fishChance.Below(3)], Size = fishChance.Below(3) == 0 ? 2 : 1, Shines = true });
        }
        if (pot && !Creatures.IsPotling(kind) && (mob.State == MobState.Flees || Charge.Running(mob)) && Goes(mob) && fishChance.Below(5) == 0) Temple.Dust.Burst(x, feet, 1, 18, 12, 0.35, PaleDust, 2, 3);
    }

    // How many pots of each pile stood when it was last seen.
    readonly Dictionary<int, int> stoodOf = [];

    // A pile as high as it still is; and the moment one of its pots is struck off, the pieces of that fly from where it was.
    FoePictures PileOf(Mob mob, double x, double feet, bool dying)
    {
        int stands = dying ? 1 : mob.Pieces;
        if (stoodOf.Count > 64) stoodOf.Clear();
        if (stoodOf.TryGetValue(mob.Id, out int before) && before > stands && !dying)
        {
            // (The top one is of red clay, the one under it of slate.)
            Rgba[] of = stands == 2 ? TerraBits : SlateBits;
            for (int k = 0; k < 16; k++) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-5.0, 5.0), Y = feet, H = fishChance.Between(1.0, 9.0) + 9 * stands, VX = fishChance.Between(-70.0, 70.0), VH = fishChance.Between(10.0, 90.0), Lasts = fishChance.Between(0.45, 0.8), Colour = of[fishChance.Below(of.Length)], Size = fishChance.Below(3) == 0 ? 3 : 2, Weight = 300 });
        }
        stoodOf[mob.Id] = stands;
        return stands == 3 ? art.Foe(mob.Kind.Id) : art.FoeCalled(stands == 2 ? "pile-of-two" : "pile-of-one");
    }

    static readonly Rgba[] SlateBits = [Rgba.Hex("#dfe4ee"), Rgba.Hex("#8fa0c0"), Rgba.Hex("#56688e")];

    // It is in the air, and a ring on the floor says where it comes down.
    double Springs(Mob mob, BlowKind blow, double x, double feet, double t)
    {
        double u = (t - blow.Windup) / blow.Leaps;
        if (u is < 0 or >= 1) return 0;
        double left = 1 - u;
        Marked(x + mob.Strikes.X * World.TS * left + mob.Strikes.X * 5, feet + mob.Strikes.Y * World.TS * left, blow.Radius * World.TS, 0.35 + 0.65 * u);
        return 13 * 4 * u * (1 - u);
    }

    // True once there is nothing more to be seen of it; and what flies as it goes, the once.
    bool Goes(Mob mob, double x, double feet, double t)
    {
        ushort kind = mob.Kind.Id;
        if (wentDown.Count > 64) wentDown.Clear();
        if (wentDown.Add(mob.Id))
        {
            Dust dust = Temple.Dust;
            switch (kind)
            {
                case Creatures.Shroud: dust.Burst(x, feet - 6, 20, 50, 60, 0.8, LinenBits, 2, 8); break;
                case Creatures.Drowned: dust.Burst(x, feet - 8, 34, 84, 96, 0.6, SeaDrops, 2, 7); break;
                case Creatures.DeadMiner: dust.Burst(x, feet, 12, 40, 30, 0.6, RockMotes, 2, 9); break;
                case Creatures.LanternKeeper: dust.Burst(x, feet - 8, 24, 40, 70, 0.9, CloakBits, 2, 9); break;
                case >= Creatures.Wraith and <= Creatures.Gleaner:
                    dust.Burst(x, feet - 8, 22, 46, 64, 0.8, ClothOf(kind), 2, 9);
                    dust.Burst(x, feet - 12, 16, 30, 86, 1.0, AirOf(kind), 2, 6, shines: true);
                    break;
                case Creatures.Potling or Creatures.TerraPotling or Creatures.LidPotling:
                    // Mist that comes apart, and the bit of a pot it had.
                    dust.Burst(x, feet - 6, 16, 44, 62, 0.55, SpiritBits, 2, 5, shines: true);
                    dust.Burst(x, feet - 3, 7, 60, 56, 0.5, kind == Creatures.LidPotling ? PorcBits : kind == Creatures.TerraPotling ? TerraBits : ClayBits_, 2, 4);
                    break;
                case Creatures.Vase: dust.Burst(x, feet - 8, 22, 92, 96, 0.55, PorcBits, 2, 6); break;
                case Creatures.Flowerpot: dust.Burst(x, feet - 7, 22, 86, 90, 0.55, TerraBits, 2, 6); break;
                case Creatures.Cactus or Creatures.CactusBarrel or Creatures.CactusPads: dust.Burst(x, feet - 8, 26, 70, 84, 0.6, CactusBits, 2, 7); break;
                case Creatures.Snapper: dust.Burst(x, feet - 6, 20, 56, 66, 0.6, SnapperBits, 2, 6); break;
                case Creatures.Stoolie or Creatures.StoolieSmall: dust.Burst(x, feet - 8, 18, 56, 70, 0.6, CapBits, 2, 6); break;
                case Creatures.StoolieGlow: dust.Burst(x, feet - 8, 18, 56, 70, 0.7, GlowBits, 2, 6, shines: true); break;
                case Creatures.Rootling or Creatures.RootlingCarrot or Creatures.RootlingBeet: dust.Burst(x, feet - 5, 14, 52, 62, 0.5, RootlingBits, 2, 5); break;
                case Creatures.Stumper or Creatures.StumperBirch or Creatures.StumperBurnt: dust.Burst(x, feet - 6, 30, 66, 74, 0.7, BarkBits, 2, 9); break;
                case Creatures.Pitcher: dust.Burst(x, feet - 8, 26, 72, 90, 0.6, SapBits, 2, 6); break;
                default: dust.Burst(x, feet - 7, 22, 88, 90, 0.55, ClayBits_, 2, 6); break;
            }
        }
        // What is left of it lies there, and then it is not there any more.
        return t > mob.Kind.GoesIn - 0.35 && (int)(t * 26) % 2 == 1;
    }

    // Whoever wears a glass eye sees what lies in wait: now and then it glints (ItemKind.Uncovers).
    void Glints(GameSession session, Mob mob, double x, double feet, double clock)
    {
        if (!session.Player.Bag.Uncovers) return;
        double u = (clock * 0.62 + mob.Id * 0.37) % 1;
        if (u > 0.16) return;
        double far = 4.2 * Math.Sin(Math.PI * u / 0.16), gx = Math.Round(x) + 2, gy = Math.Round(feet) - 11;
        Temple.Lights.Add(new TempleView.Point(gx, gy, Rgba.White, 1, 1));
        for (int k = 1; k <= (int)Math.Round(far); k++)
            foreach ((int dx, int dy) in Four) Temple.Lights.Add(new TempleView.Point(gx + k * dx, gy + k * dy, EyeGlow, 1 - 0.2 * k, 1));
    }

    static readonly (int, int)[] Four = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    // ---- the eye ----

    void AddPeeper(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH;
        if (mob.State == MobState.Dying)
        {
            if (wentDown.Count > 64) wentDown.Clear();
            if (wentDown.Add(mob.Id)) Temple.Dust.Burst(x, feet - 2, 26, 80, 90, 0.5, JellyBits, 2, 5);
            return;
        }
        double high = EyeFlies + 2.6 * Math.Sin(clock * 2.7 + mob.Id * 1.7), beats = 9;
        FoePose? held = null;
        if (mob.Dazed)
        {
            // It has knocked itself silly, and lies on the floor.
            (held, high) = (FoePose.Hurt, 1 + Math.Abs(Math.Sin(clock * 5)) * 1.5);
            beats = 0;
        }
        else if (mob.State == MobState.Stagger) held = FoePose.Hurt;
        else if (mob.State == MobState.Attack && mob.Blow is { } blow)
        {
            if (t < blow.Windup)
            {
                // It shuts its eye, and draws itself back and up.
                double u = Math.Clamp(t / blow.Windup, 0, 1);
                (held, high) = (t < 0.10 ? FoePose.Ready0 : FoePose.Ready, high + 7 * u);
                x -= 5 * u * mob.Strikes.X;
            }
            else
            {
                double u = Math.Clamp((t - blow.Windup) / 0.18, 0, 1);
                (held, high) = (Charge.Running(mob) ? FoePose.Strike1 : null, Num.Lerp(EyeFlies + 7, 7, u));
                // A streak of light after it.
                if (Charge.Running(mob))
                    for (int k = 1; k <= 7; k++) Temple.Lights.Add(new TempleView.Point(Math.Round(x - mob.Strikes.X * (4 + 3.4 * k)), Math.Round(feet - high - 5 - mob.Strikes.Y * (4 + 3.4 * k)), k < 4 ? EyeGlow : BatSparks[2], 0.75 - 0.095 * k, k < 3 ? 2 : 1));
            }
        }
        FoePose pose = held ?? (((int)Math.Floor(clock * beats + mob.Id * 0.73) & 3) switch { 0 => FoePose.Fly0, 2 => FoePose.Fly2, _ => FoePose.Fly1 });
        Picture picture = art.Foe(kind).Of(mob.Heading, pose);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = high > 20 ? 7 : 9 });
        if (held is not (FoePose.Ready0 or FoePose.Ready or FoePose.Hurt)) Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 1.9, Colour = EyeGlow, Strength = 0.5 });
        Stars(mob, x, feet, clock, 13, 7);
    }

    // ---- what was thrown, and stands there ----

    void AddForks(double clock)
    {
        for (int k = forks.Count - 1; k >= 0; k--)
        {
            (double x, double y, bool fromLeft, double at) = forks[k];
            double t = clock - at;
            if (t is < 0 or > 3.2)
            {
                forks.RemoveAt(k);
                continue;
            }
            if (t > 2.6 && (int)(t * 20) % 2 == 1) continue;
            PixelCanvas stands = art.StuckFork(fromLeft);
            Movers.Add(new Mover { Picture = stands, OriginX = 7, OriginY = 16, X = x + (t < 0.35 ? Math.Sin(t * 60) * (0.35 - t) * 4 : 0), Y = y, Order = 2, Id = 7000 + k, ShadowWidth = 6 });
        }
    }

    bool AddOddShot(Shot shot, double x, double y)
    {
        if (shot.Kind.Name is not ("trident" or "own-trident")) return false;
        PixelCanvas flies = art.Fork((int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) / Math.Tau * ForkArt.Turns) & ForkArt.Turns - 1);
        Movers.Add(new Mover { Picture = flies, OriginX = ForkArt.Side / 2, OriginY = ForkArt.Side / 2, X = x, Y = y, H = 9, Order = 5, Id = shot.Id, ShadowWidth = 10 });
        return true;
    }
}
