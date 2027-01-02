// The waking stone as a frame shows it (decision 0122; Scene.cs is the hub): which of its faces, how far down in the floor, its hands and the shade under them, the blocks of the floor going up and down, the light of its eyes and of the
// lock's signs, the dark it makes, and the dust of all it breaks. Everything is read from the fight's state (Game.Sim's Waking) and from what it tells of as it happens; nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] PaleDust = Palette.TempleStone[4..8], StoneDust = Palette.TempleStone[2..6], MossDust = Palette.Moss[2..6], SlabDust = [.. Palette.Slab[2..6], Palette.Moss[3], Palette.Moss[4]];
    static readonly Rgba[] Petals = [new(255, 244, 236), new(236, 214, 220), new(255, 222, 232)];

    /// <summary>The light of the stone's eyes: quiet, and once its mask has cracked.</summary>
    static readonly Rgba EyesCalm = new(107, 255, 235), EyesCross = new(255, 170, 76), Moonlight = new(120, 132, 205), SignLight = new(107, 255, 235);

    /// <summary>How long a cuff that has been struck is drawn white, and the stone jolts back from a blow on its mask, in seconds.</summary>
    const double StruckFor = 0.09;

    /// <summary>What of the temple is no tile: read by the renderer.</summary>
    public TempleView Temple { get; } = new();

    /// <summary>How far the screen shakes this frame, in whole art pixels.</summary>
    public (int X, int Y) Shake { get; private set; }

    // How hard it shakes yet and for how long, when the stone was last struck, when the mask came off, and how far the day has darkened for it.
    double shaking, shakes, shakeLasts, struckAt = double.NegativeInfinity, freedAt = double.NegativeInfinity, gloom, lastClock, petalsAt, dustAt;
    bool maskStruck;

    /// <summary>Listens to a session's fight and to what its wands throw, for the dust and the shaking. Once, by whoever plays it.</summary>
    public void Attach(GameSession session)
    {
        session.Waking.Told += (moment, x, y) => Happened(session, moment, x, y);
        session.Flight.CameDown += splash => CameDown(session, splash);
        session.Fighting.Landed += hit => Struck(session, hit);
        AttachDigs(session);
        AttachPool(session);
        AttachAngling(session);
        AttachHouse(session);
        AttachGrove(session);
        AttachGiving(session);
        AttachWaiting(session);
        AttachFlowers(session);
        AttachShore(session);
        AttachChests(session);
        AttachSites(session);
        AttachRiding(session);
        AttachHermit(session);
        AttachFeats(session);
        AttachGulps(session);
        AttachLake(session);
        AttachDrowned(session);
        AttachOldShells(session);
        AttachTrinkets(session);
        AttachKit(session);
        AttachShooters(session);
        AttachFarFinds(session);
        AttachRares(session);
        AttachArsenal(session);
        AttachAids(session);
        AttachCamps(session);
        AttachFoes(session);
        AttachTosses(session);
        AttachRest(session);
        AttachTavern(session);
        AttachDare(session);
        AttachFriend(session);
    }

    void Shaking(double hard, double lasts)
    {
        if (hard * lasts < shaking * Math.Max(0, shakeLasts - shakes)) return;
        (shaking, shakes, shakeLasts) = (hard, 0, lasts);
    }

    void Happened(GameSession session, StoneMoment moment, double x, double y)
    {
        Dust dust = Temple.Dust;
        switch (moment)
        {
            case StoneMoment.Falls:
                dust.Puff(x, y, 30, [Palette.TempleStone[2], Palette.TempleStone[4], Palette.TempleStone[6]]);
                dust.Burst(x, y + 2, 26, 100, 95, 0.7, SlabDust, 3, 6);
                Shaking(4, 0.4);
                break;
            case StoneMoment.Shakes:
                dust.Burst(x, y + 3, 12, 70, 85, 0.55, SlabDust, 2, 6);
                break;
            case StoneMoment.Lands:
                dust.Puff(x, y - 6, 38, [Palette.TempleStone[1], Palette.TempleStone[3], Palette.TempleStone[5]]);
                Shaking(3, 0.3);
                break;
            case StoneMoment.Chips:
                dust.Burst(x, y, 15, 85, 85, 0.55, PaleDust);
                Shaking(1.5, 0.14);
                dust.Spark(x, y + 8, 14);
                (struckAt, maskStruck) = (session.Clock, session.Waking.State is { } st && Waking.MaskInReach(st));
                break;
            case StoneMoment.Breaks:
                dust.Burst(x, y - 8, 46, 125, 130, 1, PaleDust, 3, 8);
                Shaking(3.5, 0.45);
                break;
            case StoneMoment.Dives:
                dust.Burst(x, y - 4, 34, 90, 80, 0.8, MossDust, 3, 24);
                Shaking(2, 0.5);
                break;
            case StoneMoment.Bursts:
                dust.Burst(x, y - 4, 44, 125, 130, 0.9, [.. MossDust, Palette.Slab[3]], 3, 20);
                Shaking(4, 0.35);
                break;
            case StoneMoment.Rises:
                dust.Burst(x, y + 4, 8, 65, 75, 0.5, StoneDust, 2, 5);
                Shaking(1, 0.12);
                break;
            case StoneMoment.Wakes:
                Shaking(1.3, 1.7);
                break;
            case StoneMoment.Grinds when session.Waking.State is { Act: StoneAct.Bows or StoneAct.Reels }:
                Shaking(1.5, 0.5);
                break;
            case StoneMoment.Frees:
                freedAt = session.Clock;
                dust.Burst(x, y - 12, 60, 150, 150, 1.2, PaleDust, 4, 8);
                Shaking(5, 0.7);
                break;
            case StoneMoment.Opens:
                dust.Burst(x, y - 6, 24, 40, 90, 1.1, Palette.TempleLight[2..5], 1, 4, shines: true);
                break;
        }
    }

    // The frame's part of the temple.
    void AddTemple(GameSession session, double between)
    {
        double clock = session.Clock + between * GameSession.Tick, dt = Math.Clamp(clock - lastClock, 0, 0.1);
        lastClock = clock;
        TempleView view = Temple;
        view.Shades.Clear();
        view.Warned.Clear();
        (view.Home, view.Drunk, view.TakesFire, view.Dark, view.Runs) = (null, null, false, 0, 1);
        WakingState? st = session.Waking.State;
        // The sky goes grey while it is awake, and comes back when it is not.
        gloom += ((session.Waking.Awake && st!.Act is not (StoneAct.Frees or StoneAct.Settles) && st.Mask > 0 ? 1 : 0) - gloom) * (1 - Math.Exp(-1.6 * dt));
        view.Day = 1 - 0.40 * gloom;
        if (st != null) AddStone(session, st, between, clock);
        double freed = clock - freedAt;
        view.Flash = freed is >= 0 and < 0.55 ? 0.9 * (1 - freed / 0.55) : 0;
        // Petals come down for a while over the lock of one that is free.
        if (freed is > 1.2 and < 12)
        {
            for (petalsAt = Math.Max(petalsAt, clock - 0.2); petalsAt < clock; petalsAt += 0.09) view.Dust.Petal(PlayerX, PlayerY, 170, 95, Petals[(int)(petalsAt * 31) % Petals.Length]);
        }
        view.Dust.Frame(clock);

        shakes += dt;
        double left = shakeLasts > 0 ? Math.Max(0, 1 - shakes / shakeLasts) : 0, hard = shaking * left;
        Shake = ((int)Math.Round(hard * Math.Sin(clock * 97)), (int)Math.Round(hard * 0.8 * Math.Cos(clock * 131)));
    }

    void AddStone(GameSession session, WakingState st, double between, double clock)
    {
        TempleView view = Temple;
        view.Home = (st.HomeX, st.HomeY);
        view.Dark = st.Dark;
        view.Day *= 1 - st.Dark;
        view.Runs = 1 - st.Dark;
        view.TakesFire = st.Act is StoneAct.Drinks or StoneAct.Frees;
        if (st.Act == StoneAct.Feeds && session.Waking.Drinking(st) is { } torch) view.Drunk = (torch.X, torch.Y, Math.Clamp(1.05 - st.For / Waking.FeedsFor, 0.12, 1));
        LightSigns(session, st, clock);

        double x = Num.Lerp(st.PreviousX, st.X, between), y = Num.Lerp(st.PreviousY, st.Y, between), lift = Num.Lerp(st.PreviousLift, st.Lift, between), t = st.For + between * GameSession.Tick;
        if (st.Act != StoneAct.Stirs)
        {
            AddBody(session, st, x, y, lift, t, clock);
            for (int k = 0; k < 2; k++) AddHand(session, st, k, between, t);
        }
        foreach (Wave wave in st.Waves) AddWave(session, st, wave, between);
        // In its dark a little light is left over the lock, as from a moon, so that the hall is not lost altogether.
        if (st.Dark > 0.02) Lights.Add(new MovingLight { X = (st.HomeX + 0.5) * World.TS, Y = (st.HomeY + 0.5) * World.TS, Reach = 10, Colour = Moonlight, Strength = 0.46 * st.Dark });

        // It drinks: what shone runs into it.
        if (st.Act == StoneAct.Drinks && t < 2.1)
            for (dustAt = Math.Max(dustAt, clock - 0.1); dustAt < clock; dustAt += 0.012)
            {
                int k = (int)(dustAt * 977) & 7;
                (double fx, double fy, Rgba tone) = k switch
                {
                    0 => (-56, -108, Palette.TempleLight[3]), 1 => (56, -108, Palette.TempleLight[4]), 2 => (0, -112, Palette.TempleLight[4]), 3 => (-90, 0, Palette.TempleLight[3]), 4 => (90, 0, Palette.TempleLight[3]),
                    5 => (PlayerX - x, PlayerY - y, Palette.Flame[3]), 6 => (-140, 40, Palette.Moss[6]), _ => (140, -40, Palette.Gold[^1]),
                };
                view.Dust.Draw(x + fx, y + fy, 14, x + (fx < 0 ? -9 : 9), y, 16, 0.7, tone);
            }
        if (view.Drunk is { } drunk)
            for (dustAt = Math.Max(dustAt, clock - 0.1); dustAt < clock; dustAt += 0.05)
                view.Dust.Draw((drunk.X + 0.5) * World.TS, (drunk.Y + 1) * World.TS - 2, 14, x, y, 10, 0.45, Palette.Flame[(int)(dustAt * 40) % 2 == 0 ? 3 : 4]);
        // Dust along its foot as it comes up out of the floor.
        if (st.Act == StoneAct.Rises)
            for (dustAt = Math.Max(dustAt, clock - 0.1); dustAt < clock; dustAt += 0.02) view.Dust.Burst(x + ((int)(dustAt * 733) % 60) - 30, y, 1, 30, 40, 0.7, SlabDust);
    }

    // How brightly each sign of the lock burns: as it stirs, one after another all round; then all of them, quietly; in its dark only the two that say where blocks will rise.
    void LightSigns(GameSession session, WakingState st, double clock)
    {
        double[] signs = Temple.Signs;
        for (int k = 0; k < signs.Length; k++)
        {
            double a = st.Act == StoneAct.Stirs ? Math.Clamp(st.Lit - k, 0, 1) : 1;
            signs[k] = a * (0.72 + 0.2 * Math.Sin(clock * 2.4 + k)) * (1 - 0.95 * st.Dark);
        }
        foreach (Wave wave in st.Waves)
        {
            double a = wave.For < Waking.Flashes ? ((int)(wave.For * 10) % 2 == 0 ? 1 : 0.35) : Math.Max(0, 1 - (wave.For - Waking.Flashes) / 0.6);
            signs[wave.From] = Math.Max(signs[wave.From], a);
            signs[wave.To % signs.Length] = Math.Max(signs[wave.To % signs.Length], a);
        }
        for (int k = 1; k < signs.Length; k += 4)
            if (signs[k] > 0.05)
                Lights.Add(new MovingLight { X = (st.HomeX + Waking.Ring[k].X + 0.5) * World.TS, Y = (st.HomeY + Waking.Ring[k].Y + 0.5) * World.TS, Reach = 3.4, Colour = SignLight, Strength = 0.30 * signs[k] });
    }

    static double Eased(double u) => Math.Clamp(u, 0, 1) is var v ? v * v * (3 - 2 * v) : 0;

    void AddBody(GameSession session, WakingState st, double x, double y, double lift, double t, double clock)
    {
        // How far down in the floor it is, and how low it bends.
        double down = st.Act switch
        {
            StoneAct.Rises => StoneArt.AsleepDown * (1 - Eased(t / 1.5)),
            StoneAct.Dives => StoneArt.MossDown * Eased(t / 0.85),
            StoneAct.Slides => t < 0.3 ? 4 + (StoneArt.MossDown - 4) * Eased(t / 0.3) : StoneArt.MossDown,
            StoneAct.Heaves => StoneArt.MossDown - 3 * Math.Abs(Math.Sin(t * 22)),
            StoneAct.Bursts => t < 0.1 ? StoneArt.MossDown * (1 - t / 0.1) : 4 * Eased((t - 0.3) / 0.25),
            StoneAct.Strands => StoneArt.MossDown * (1 - Eased(t / 0.5)),
            StoneAct.Settles => StoneArt.AsleepDown * Eased(t / 1.0),
            _ => 0,
        };
        double bow = st.Act switch
        {
            StoneAct.Bows or StoneAct.Feeds => 6 * Eased(t / 0.4),
            StoneAct.Reels => -3 * Math.Sin(Math.PI * Math.Clamp(t / 0.8, 0, 1)),
            StoneAct.Frees => 6 * (1 - Eased((t - 0.6) / 0.8)),
            StoneAct.Stamps => -4 * Eased(t / 0.3),
            StoneAct.Hungers when st.Waves.Exists(w => w.For is > Waking.Flashes - 0.12 and < Waking.Flashes + 0.1) => 3,
            _ => 0,
        };
        bool struck = maskStruck && session.Clock - struckAt < StruckFor;
        if (struck) bow -= 2;
        double breath = st.Act is StoneAct.Fists or StoneAct.Hungers or StoneAct.Bows or StoneAct.Feeds ? Math.Sin(clock * 1.7) * 0.6 : 0;
        bool blinks = clock * 0.31 % 1 < 0.035;
        bool angry = st.Times > 0 || st.Hands[0].Cuff <= 0 || st.Hands[1].Cuff <= 0;
        StoneFace face = st.Broken switch
        {
            0 => st.Act == StoneAct.Rises && t < 1.35 ? StoneFace.Asleep : blinks ? StoneFace.Shut : angry ? StoneFace.Cross : StoneFace.Calm,
            1 => blinks ? StoneFace.CrackedShut : StoneFace.CrackedCross,
            2 => blinks ? StoneFace.ChippedShut : StoneFace.ChippedCross,
            3 => blinks ? StoneFace.HalfShut : StoneFace.HalfCross,
            4 => blinks ? StoneFace.ShardShut : StoneFace.ShardCross,
            _ => st.Act == StoneAct.Frees && t < 0.9 || st.Act == StoneAct.Settles || blinks ? StoneFace.FreeShut : StoneFace.Free,
        };
        Picture picture = art.Stone(face, (int)Math.Round(down));
        PixelCanvas colour = picture.Colour;
        double foot = y + bow - breath;
        Movers.Add(new Mover
        {
            Picture = colour, Glow = picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = foot, H = lift, Depth = y, Order = 3, Id = 1_000_000,
            Clear = session.Player.Alive ? WorldRenderer.ClearFor(PlayerX, PlayerY, x - picture.OriginX, y - picture.OriginY, picture.Width, y - 3) : 0,
            Cast = picture.Cast, CastX = -picture.OriginX, CastY = -picture.OriginY,
        });
        if (face is StoneFace.Asleep or StoneFace.FreeShut) return;
        double sunk = down / StoneArt.MossDown;
        Lights.Add(new MovingLight { X = x, Y = y + 9, Reach = 4.6, Colour = st.Broken == 0 && !angry ? EyesCalm : EyesCross, Strength = (0.32 + 0.38 * st.Dark) * (1 - 0.5 * sunk) });
    }

    void AddHand(GameSession session, WakingState st, int k, double between, double t)
    {
        if (!Waking.HandShown(st, k)) return;
        StoneHand hand = st.Hands[k];
        double x = Num.Lerp(hand.PreviousX, hand.X, between), y = Num.Lerp(hand.PreviousY, hand.Y, between), up = Num.Lerp(hand.PreviousUp, hand.Up, between);
        if (st.Act == StoneAct.Rises)
        {
            // Out of the floor with it, and up into place.
            if (t < 0.7) return;
            up = 10 * Math.Sin(Math.PI * Math.Clamp((t - 0.7) / 0.9, 0, 1));
        }
        // It thumps the floor to send the blocks up.
        if (st.Act == StoneAct.Hungers)
            foreach (Wave wave in st.Waves)
                if (wave.For < Waking.Flashes + 0.06 && (wave.From & 1) == k) up = 16 * Eased((wave.For - 0.2) / 0.5) * (wave.For > Waking.Flashes - 0.06 ? Math.Max(0, (Waking.Flashes - wave.For) / 0.06) : 1);
        bool burns = hand.Act is HandAct.Lifts or HandAct.Hovers or HandAct.Aims or HandAct.Falls;
        int cuff = hand.Cuff <= 0 ? 2 : hand.Cuff < Waking.CuffHolds ? 1 : 0;
        // Loosened, it shakes the four tiles round its own as well: their edges burn while it aims.
        if (hand.Act is HandAct.Aims or HandAct.Falls && Waking.Shakes(hand))
            foreach ((int dx, int dy) in Waking.Beside)
                if (Tiles.IsTempleFloor(session.World.GetTile(TileLayer.Ground, hand.TileX + dx, hand.TileY + dy)))
                    Temple.Warned.Add(new TempleView.Warning(hand.TileX + dx, hand.TileY + dy, hand.Act == HandAct.Falls ? 1 : Math.Clamp(hand.For / Waking.AimsLong, 0, 1)));
        Picture picture = art.StoneHand(k, cuff, burns);
        bool struck = !maskStruck && hand.Act == HandAct.Sticks && session.Clock - struckAt < StruckFor;
        Movers.Add(new Mover
        {
            Picture = struck ? art.Flash(picture.Colour) : picture.Colour, Glow = struck ? art.Flash(picture.Colour) : picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = y + 0.5, H = up, Order = 3, Id = 1_000_001 + k,
            Cast = up < 3 ? picture.Cast : null, CastX = -picture.OriginX, CastY = -picture.OriginY,
        });
        double shade = hand.Act switch
        {
            HandAct.Lifts => 0.5 * Eased(hand.For / Waking.LiftsFor),
            HandAct.Hovers => 0.52,
            HandAct.Aims => 0.55 + 0.2 * Math.Clamp(hand.For / (Waking.Shakes(hand) ? Waking.AimsLong : Waking.AimsFor), 0, 1),
            HandAct.Falls => 0.95,
            _ => 0,
        };
        if (shade > 0.04) Temple.Shades.Add(new TempleView.Shade(x - 9, y - 16, 18, 17, shade));
        if (burns) Lights.Add(new MovingLight { X = x, Y = y - up * 0.5, Reach = 2.4, Colour = EyesCross, Strength = 0.4 });
    }

    // A line of the floor's blocks: the edges of its tiles burn, then each shoots up in its turn, and all go down together.
    void AddWave(GameSession session, WakingState st, Wave wave, double between)
    {
        (int X, int Y)[] line = session.Waking.LineOf(wave.From, wave.To);
        double t = wave.For + between * GameSession.Tick, until = Waking.StandsUntil(line.Length);
        for (int i = 0; i < line.Length; i++)
        {
            (int x, int y) = (st.HomeX + line[i].X, st.HomeY + line[i].Y);
            double since = t - Waking.Flashes - i * Waking.RisesEvery;
            if (i >= wave.Risen)
            {
                if (Tiles.IsTempleFloor(session.World.GetTile(TileLayer.Ground, x, y)) && !session.World.IsWall(x, y)) Temple.Warned.Add(new TempleView.Warning(x, y, Math.Clamp(t / Waking.Flashes, 0, 1)));
                continue;
            }
            if (!wave.Rose(i)) continue;
            double high = t >= until ? StoneArt.BlockHigh * (1 - (t - until) / Waking.SinksFor) : StoneArt.BlockHigh * Math.Min(1, 0.15 + since / 0.09);
            if (high < 2) continue;
            Picture picture = art.FloorBlock(wave.From + i, (int)Math.Round(high));
            Movers.Add(new Mover
            {
                Picture = picture.Colour, Glow = picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = (x + 0.5) * World.TS, Y = (y + 1) * World.TS, Order = 3, Id = 1_000_100 + wave.From * 20 + i,
                Cast = picture.Cast, CastX = -picture.OriginX, CastY = -picture.OriginY,
            });
            if (i % 3 == 1) Lights.Add(new MovingLight { X = (x + 0.5) * World.TS, Y = (y + 0.5) * World.TS, Reach = 2.7, Colour = SignLight, Strength = 0.42 * high / StoneArt.BlockHigh });
        }
    }
}
