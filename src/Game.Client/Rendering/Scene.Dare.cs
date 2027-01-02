// The fight with the Stranger as a frame shows it (decision 0149; Scene.cs is the hub): the candles that turn blue from his table outwards, he as he rises and hangs over the tables, his feathers in the air and in the floor, his ravens and the one that has his eyes, the mug that comes flying, and what falls and shakes. How the house takes it is in
// Scene.Dare.House.cs, and of his second form in Scene.Dare.King.cs and Scene.Dare.Whirl.cs. All of it comes from the session (Game.Sim's Dare) and from what it tells of as it happens; nothing here decides anything.

using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba HisLight = new(120, 132, 255), HisEyes = new(255, 186, 84), MugGlow = new(255, 226, 150);
    static readonly Rgba[] FeatherTones = [Rgba.Hex("#2f3f66"), Rgba.Hex("#48648c"), Rgba.Hex("#6f95b4")], ColdSparks = [Rgba.Hex("#6ea0ff"), Rgba.Hex("#cfe6ff"), Rgba.Hex("#3b5cf0")], GlassBits = [Rgba.Hex("#cfe6ff"), Rgba.Hex("#9ab8c8"), Rgba.Hex("#ffffff")];

    /// <summary>How fast the candles turn, from his table outwards, and turn back, in pixels a second; and how far off the last of them is.</summary>
    const double ColdPace = 96, ColdBack = 300, ColdFar = 420;

    // A small feather in the air: where it is over the floor, how fast it goes, and which way it lies.
    struct Plume
    {
        public double X, Y, H, VX, VY, VH, Since, Lasts;
        public int Turn;
    }

    readonly Plume[] plumes = new Plume[140];
    int nextPlume;
    readonly Mulberry32 plumeChance = new(0x9A7E);

    // How far the cold has come, how dark the house is with it, how high over a table he is held, and when he last struck, beat or was struck.
    double cold, dareDark, dareGloom, dareOver, dareClock = double.NaN;

    void AttachDare(GameSession session) => session.Dare.Told += (moment, x, y) => DareHappened(session, moment, x, y);

    void DareHappened(GameSession session, DareMoment moment, double x, double y)
    {
        Dust dust = Temple.Dust;
        switch (moment)
        {
            case DareMoment.Rises:
                Plumes(x, y - 24, 46, 150, 95);
                dust.Burst(x, y - 6, 22, 110, 60, 0.7, DustTones, 2, 10);
                dust.Burst(x + 8, y + 26, 14, 90, 90, 0.8, GlassBits, 1, 4);
                Shaking(4, 0.55);
                break;
            case DareMoment.Sweeps: Plumes(x, y - 18, 9, 60, 40); break;
            case DareMoment.Strikes:
                Plumes(x, y - 16, 14, 110, 70);
                Shaking(3, 0.22);
                break;
            case DareMoment.Looses: Plumes(x, y - 24, 7, 70, 40); break;
            case DareMoment.Stands: dust.Burst(x, y, 3, 26, 34, 0.35, DustTones, 1, 2); break;
            case DareMoment.Beats:
                Plumes(x, y - 14, 20, 190, 50);
                dust.Burst(x, y, 34, 190, 30, 0.55, DustTones, 2, 12);
                Shaking(3, 0.3);
                break;
            case DareMoment.Bursts:
                Plumes(x, y - 24, 34, 130, 90);
                Shaking(2.4, 0.3);
                break;
            case DareMoment.Scatters: Plumes(x, y - 6, 9, 70, 60); break;
            case DareMoment.Found:
                Plumes(x, y - 6, 16, 100, 80);
                for (int k = 0; k < 14; k++) dust.Burst(x, y, 1, 90, 90, 0.6, ColdSparks, 1, 8, shines: true);
                Shaking(2, 0.2);
                break;
            case DareMoment.Drops:
                Plumes(x, y - 10, 26, 90, 60);
                dust.Burst(x, y + 2, 20, 90, 50, 0.6, DustTones, 2, 6);
                Shaking(4, 0.35);
                break;
            case DareMoment.Wakes: Plumes(x, y - 20, 10, 80, 60); break;
            case DareMoment.Yields:
                Plumes(x, y - 20, 40, 60, 80);
                Shaking(2, 0.4);
                break;
            case DareMoment.Won or DareMoment.Lost: Plumes(x, y - 18, 8, 40, 40); break;
            case DareMoment.Falters:
                Plumes(x, y - 20, 30, 70, 70);
                dust.Burst(x, y + 2, 16, 70, 40, 0.6, DustTones, 2, 6);
                Shaking(3, 0.3);
                break;
            case DareMoment.Darkens: Shaking(1.6, 2.1); break;
            case DareMoment.Crowned:
                Plumes(x, y - 26, 90, 230, 120);
                dust.Burst(x, y, 50, 210, 60, 0.8, DustTones, 2, 12);
                for (int k = 0; k < 40; k++) dust.Burst(x, y - 20, 1, 170, 130, 0.9, ColdSparks, 1, 10, shines: true);
                Shaking(6, 0.8);
                break;
            case DareMoment.Whirls:
                Plumes(x, y - 22, 12, 170, 60);
                dust.Burst(x, y, 14, 150, 20, 0.5, DustTones, 1, 10);
                break;
            case DareMoment.Reels: DropWhirl(x, y); break;
            case DareMoment.Writes: Plumes(x, y - 14, 8, 70, 40); break;
            case DareMoment.Burns: Shaking(1.4, 0.2); break;
            case DareMoment.Sinks: Plumes(x, y - 12, 16, 50, 60); break;
            case DareMoment.Erupts:
                Plumes(x, y - 16, 34, 150, 110);
                dust.Burst(x, y, 30, 150, 80, 0.6, DustTones, 2, 8);
                for (int k = 0; k < 18; k++) dust.Burst(x, y, 1, 110, 120, 0.6, ColdSparks, 1, 6, shines: true);
                Shaking(4, 0.35);
                break;
            case DareMoment.Soars:
                Plumes(x, y - 10, 24, 110, 60);
                dust.Burst(x, y, 26, 140, 20, 0.6, DustTones, 2, 8);
                break;
            case DareMoment.Rains:
                (fellLast, fellAt) = (session.Dare.State!.Shower, session.Clock);
                Shaking(2, 0.2);
                break;
            case DareMoment.Crashes:
                Plumes(x, y - 10, 40, 170, 90);
                dust.Burst(x, y, 46, 190, 60, 0.7, DustTones, 2, 12);
                Shaking(6, 0.5);
                break;
            case DareMoment.Splits: Plumes(x, y - 20, 34, 140, 80); break;
            case DareMoment.Lands: dust.Burst(x, y, 6, 30, 44, 0.4, FoamLights, 1, 3); break;
            case DareMoment.Drinks: for (int k = 0; k < 14; k++) Sparkle(x, y - 12, 10, 14, HeartReds, 1.1); break;
        }
        Cries(session, moment, x, y);
    }

    // Feathers thrown up from a place, some of them large.
    void Plumes(double x, double y, int many, double fast, double up)
    {
        for (int k = 0; k < many; k++)
        {
            double turn = plumeChance.Next() * Math.Tau, goes = fast * (0.25 + 0.75 * plumeChance.Next());
            plumes[nextPlume++ % plumes.Length] = new Plume
            {
                X = x + 6 * Math.Cos(turn), Y = y + 22, H = 14 + 12 * plumeChance.Next(), VX = goes * Math.Cos(turn), VY = 0.6 * goes * Math.Sin(turn), VH = up * (0.3 + 0.7 * plumeChance.Next()), Since = 0, Lasts = 1.6 + 1.6 * plumeChance.Next(), Turn = plumeChance.Below(64),
            };
        }
    }

    void AddPlumes(double passed)
    {
        for (int k = 0; k < plumes.Length; k++)
        {
            ref Plume p = ref plumes[k];
            if (p.Lasts <= 0) continue;
            p.Since += passed;
            if (p.Since >= p.Lasts)
            {
                p.Lasts = 0;
                continue;
            }
            // The air takes all their speed at once; and then they come down, from side to side.
            double keep = Math.Exp(-3.4 * passed);
            (p.VX, p.VY, p.VH) = (p.VX * keep, p.VY * keep, p.VH * keep - 26 * passed);
            if (p.VH < -15) p.VH = -15;
            p.H = Math.Max(0, p.H + p.VH * passed);
            double sways = p.H > 0 ? 9 * Math.Cos(p.Since * 4.4 + p.Turn) : 0;
            (p.X, p.Y) = (p.X + (p.VX + sways) * passed, p.Y + p.VY * passed);
            if (p.H <= 0 && p.Lasts - p.Since < 0.4 && (int)(p.Since * 24) % 2 == 0) continue;
            int turn = p.H > 0 ? (int)(p.Since * 5 + p.Turn) & 3 : p.Turn & 1;
            PixelCanvas picture = art.SmallQuill(turn);
            Movers.Add(new Mover { Picture = picture, OriginX = 2, OriginY = 1, X = p.X, Y = p.Y, H = p.H, Depth = p.Y + (p.H > 6 ? 14 : 0.5), Order = 4, Id = 5000 + k });
        }
    }

    void AddDare(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, passed = double.IsNaN(dareClock) ? 0 : Math.Clamp(clock - dareClock, 0, 0.1);
        dareClock = clock;
        AddPlumes(passed);
        DareState? st = session.Dare.State;
        TurnWhirl(st, between, passed);
        AddDropped();
        // The cold goes out from his table as he looks up, and back to it when he sits again.
        bool turning = st is { Act: not DareAct.Leaves };
        cold = Math.Clamp(cold + (turning ? st!.Act == DareAct.Stares ? ColdPace : 3 * ColdPace : -ColdBack) * passed, 0, ColdFar);
        // In the last part of his first form it is darker; then the candles go out, and are lit again only as far as he wants it.
        double darkens = st == null || st.Act is DareAct.Stares or DareAct.Leaves or DareAct.Yields or DareAct.Falters ? 0 : st.Act == DareAct.Crowns ? st.For < Dare.CrownedAt ? 1.34 : 1 : st.Part >= 2 ? 1 : 0.42;
        dareDark += (darkens - dareDark) * (1 - Math.Exp(-1.8 * passed));
        // And as he gets up as what he is even the evening that falls in from above goes out of the house: what one sees by then is his light, the hearth and the kitchen.
        double gloom = st == null ? 0 : st.Act == DareAct.Crowns && st.For < Dare.CrownedAt ? 1 : Dare.IsCrowned(st) && st.Act is not (DareAct.Leaves or DareAct.Yields) ? 0.74 : 0;
        dareGloom += (gloom - dareGloom) * (1 - Math.Exp(-(gloom > dareGloom ? 1.5 : 1.1) * passed));
        Temple.Gloom = dareGloom;
        if (session.Tavern.State is { } tavern)
        {
            TavernSpot his = AmberhollowPlan.Spots[Tavern.HisSeat];
            (Temple.ColdX, Temple.ColdY, Temple.Cold) = (tavern.X * World.TS + his.X, tavern.Y * World.TS + his.Y, cold);
        }
        if (st == null || !session.Tavern.Near) return;
        StrangerPictures own = art.Stranger;
        double t = st.For + between * GameSession.Tick, x = Num.Lerp(st.Him.PreviousX, st.Him.Body.X, between), y = Num.Lerp(st.Him.PreviousY, st.Him.Body.Y, between);
        switch (st.Act)
        {
            case DareAct.Stares:
                // He has not moved; only his eyes burn.
                Lights.Add(new MovingLight { X = x, Y = y - 4, Reach = 2.6 + 1.2 * Math.Min(1, t / Dare.StaresFor), Colour = HisLight, Strength = 0.8 * Math.Min(1, t / 1.2) });
                if (t > 0.4) Temple.InAir.Add(new TempleView.Laid(art.Halo(9, HisEyes), x, y - 23, 0.35 + 0.65 * Math.Min(1, t / Dare.LetsGoUntil)));
                break;
            case DareAct.Flocks or DareAct.Falls or DareAct.Mends: break;
            case DareAct.Rains: break;
            case DareAct.Splits:
                AddShades(st, own, between, t, clock);
                break;
            case DareAct.Leaves:
                AddHomeward(session, st, t, clock);
                break;
            default:
                AddHim(st, own, x, y, t, clock, passed);
                break;
        }
        if (st.Ravens.Count > 0) AddRavens(st, between, clock);
        AddWritten(session, st, between, clock);
        AddPool(st, x, y, t, clock);
        AddShower(st, t, clock);
        AddFalling(st, x, y, t, clock);
        AddQuills(st, between, clock);
        if (st.Mug is { } mug) AddMug(mug, between, clock);
    }

    // Which picture of him it is.
    static StrangerPose PoseOf(DareState st, double t, double clock)
    {
        StrangerPose hovers = StrangerPose.Hover0 + (int)(clock * 7) % 4;
        switch (st.Act)
        {
            case DareAct.Rises:
                return t < 0.36 ? StrangerPose.Rise0 : t < 0.72 ? StrangerPose.Rise1 : t < 1.02 ? StrangerPose.Rise2 : t < Dare.WingsOpenAt - 0.06 ? StrangerPose.Rise3 : t < Dare.WingsOpenAt + 0.05 ? StrangerPose.Sweep0 : t < Dare.WingsOpenAt + 0.34 ? StrangerPose.Hover2 : hovers;
            case DareAct.Draws: return StrangerPose.Sweep0;
            case DareAct.Sweeps: return t < Dare.SweepsFor * 0.8 ? StrangerPose.Sweep1 : StrangerPose.Sweep2;
            case DareAct.Spent: return st.Again > 0 ? StrangerPose.Sweep2 : t < 0.62 ? StrangerPose.Sweep2 : StrangerPose.Hover2;
            case DareAct.Aims: return StrangerPose.Throw0;
            case DareAct.Looses: return StrangerPose.Throw1;
            case DareAct.Gathers: return t < 0.12 ? StrangerPose.Hover0 : StrangerPose.Sweep0;
            case DareAct.Beats: return t < 0.12 ? StrangerPose.Hover2 : t < 0.26 ? StrangerPose.Sweep2 : hovers;
            case DareAct.Folds: return t < 0.12 ? StrangerPose.Rise3 : StrangerPose.Fold;
            case DareAct.Calls: return StrangerPose.Sweep0;
            case DareAct.Sinks or DareAct.Creeps or DareAct.Boils: return StrangerPose.Fold;
            case DareAct.Erupts: return t < 0.16 ? StrangerPose.Sweep0 : StrangerPose.Throw1;
            // He is on the floor, and does not move; then he shakes; then he draws himself in.
            case DareAct.Falters: return StrangerPose.Dazed0;
            case DareAct.Crowns: return t < 0.7 ? StrangerPose.Dazed0 : t < 1.3 ? (int)(t * 9) % 2 == 0 ? StrangerPose.Dazed0 : StrangerPose.Dazed1 : StrangerPose.Fold;
            case DareAct.Dazed or DareAct.Yields: return (int)(t * 2.4) % 2 == 0 ? StrangerPose.Dazed0 : StrangerPose.Dazed1;
            default: return hovers;
        }
    }

    static SpotWay WayOf(Heading heading) => heading switch { Heading.North => SpotWay.North, Heading.East => SpotWay.East, Heading.West => SpotWay.West, _ => SpotWay.South };

    void AddHim(DareState st, StrangerPictures own, double x, double y, double t, double clock, double passed)
    {
        bool crowned = Dare.IsCrowned(st);
        SpotWay way = st.Act is DareAct.Dazed or DareAct.Folds or DareAct.Yields or DareAct.Rises or DareAct.Falters or DareAct.Crowns or DareAct.Sinks or DareAct.Erupts or DareAct.Soars or DareAct.Plunges or DareAct.Reels ? SpotWay.South : WayOf(st.Him.Heading);
        FolkPictures.Look look = crowned ? st.Act is DareAct.Winds or DareAct.Whirls ? Whirled(st, own) : own.King(way, KingPoseOf(st, t, clock)) : own.Of(way, PoseOf(st, t, clock));
        AddGathering(st, x, y, t);
        double gone = GoneInto(st, t), under = UpUnder(st, t);
        if (gone >= 1 || under > 280) return;
        if (gone > 0) look = own.Sunk(look, (int)(gone * look.Colour.Height));
        // Over the floor he goes up and down with his wings; over a table he is held higher, and before all of it.
        bool floor = st.Act is DareAct.Dazed or DareAct.Yields or DareAct.Falters || st.Act == DareAct.Crowns && !crowned || gone > 0, over = !TavernMap.WalksAt(x - placeLeft, y - placeTop);
        dareOver += ((over ? 1 : 0) - dareOver) * (1 - Math.Exp(-9 * passed));
        double up = (st.Act == DareAct.Rises && t < Dare.WingsOpenAt || floor ? 0 : 3 + 1.6 * Math.Sin(clock * 7 * Math.PI / 2)) + 11 * dareOver, shakes = st.Act == DareAct.Folds ? Math.Round(1.2 * Math.Sin(t * 70)) : st.Act == DareAct.Draws && t > 0.3 ? Math.Round(0.7 * Math.Sin(t * 60)) : 0;
        if (st.Act == DareAct.Beats && t < 0.2) up += 8 * Math.Sin(Math.PI * t / 0.2);
        up += under;
        AddWhirl(st, x, y, y + 1 + 26 * dareOver, up, t, clock);
        if (st.Act == DareAct.Reels) shakes = Math.Round(3.4 * Math.Sin(t * 5.2) * Math.Clamp((Dare.ReelsFor - t) / 0.4, 0, 1));
        SeenBehind(x, y, crowned ? 58 : 38, up);
        double struck = st.Him.FlashFor;
        // So much of him in white would blind one: in his second form he only pales, and is a little red.
        PixelCanvas colour = struck <= 0 ? look.Colour : !crowned ? Struck(look.Colour, null, struck).Colour : 1 - struck / Fighting.FlashFor < WhiteFor ? art.Tinted(look.Colour, Rgba.White, 0.55) : art.Tinted(look.Colour, StruckRed, 0.42);
        Movers.Add(new Mover
        {
            Picture = colour, Glow = struck > 0 ? colour : crowned ? own.KingShine(look.Colour) : own.Shine(look.Colour), OriginX = look.OriginX, OriginY = look.OriginY, X = x + shakes, Y = y, H = up, Depth = y + 1 + 26 * dareOver, Order = 3, Id = -2, ShadowWidth = crowned ? floor ? 44 : 36 : floor ? 22 : 17,
        });
        // A little warmth stays with whoever fights him.
        if (crowned) Lights.Add(new MovingLight { X = placeLeft + placeX, Y = placeTop + placeY, Reach = 3, Colour = MugGlow, Strength = 0.42 });
        Lights.Add(new MovingLight { X = x, Y = y - 2, Reach = crowned ? 5.6 : 4.4, Colour = HisLight, Strength = (crowned ? 0.86 : 0.62) + 0.10 * Math.Sin(clock * 3.1) });
        if (st.Act is DareAct.Draws or DareAct.Aims or DareAct.Gathers) Temple.InAir.Add(new TempleView.Laid(art.Halo(16, HisLight), x, y - 26 - up, 0.5 * Math.Min(1, t / 0.4)));
        if (st.Act is DareAct.Sweeps or DareAct.Folds && plumeChance.Below(2) == 0) Plumes(x, y - 20, 1, 40, 30);
        if (st.Act is not (DareAct.Dazed or DareAct.Yields or DareAct.Reels)) return;
        // Whoever sits on the floor has stars about his head; and whoever is giddy.
        for (int k = 0; k < 4; k++)
        {
            double turn = clock * 4.6 + k * Math.Tau / 4;
            Temple.Lights.Add(new TempleView.Point(Math.Round(x + 13 * Math.Cos(turn)), Math.Round(y - look.OriginY + (st.Act == DareAct.Reels ? 20 - up : 8) + 4 * Math.Sin(turn)), CoinLights[k % 3], 1, 2, true));
        }
    }

    // Whoever stands behind him is seen through his feathers.
    void SeenBehind(double x, double y, double hides, double up)
    {
        if (placeTop + placeY >= y - 1 || placeTop + placeY <= y - hides - up || Math.Abs(placeLeft + placeX - x) >= hides) return;
        foreach (ref Mover mover in CollectionsMarshal.AsSpan(Movers))
            if (mover.Order == WorldRenderer.PlayerOrder) mover.Seen = 0.72;
    }

    void AddRavens(DareState st, double between, double clock)
    {
        StrangerPictures own = art.Stranger;
        bool shown = Dare.EyesShown(st) || st.Act != DareAct.Flocks;
        foreach (Raven r in st.Ravens)
        {
            double x = Num.Lerp(r.PreviousX, r.Body.X, between), y = Num.Lerp(r.PreviousY, r.Body.Y, between), vx = r.Body.X - r.PreviousX, vy = r.Body.Y - r.PreviousY;
            if (r.Act is RavenAct.Turns or RavenAct.Abreast) (vx, vy) = (r.WayX, r.WayY);
            bool aside = Math.Abs(vx) > 0.8 * Math.Abs(vy);
            SpotWay way = aside ? vx > 0 ? SpotWay.East : SpotWay.West : vy > 0 ? SpotWay.South : SpotWay.North;
            // One that hangs in the air beats twice as fast; one that dives holds its wings back.
            int beat = r.Act == RavenAct.Dives ? 3 : (int)(clock * (r.Act == RavenAct.Turns ? 17 : 9) + r.Number * 1.7) % StrangerDrawings.Flaps;
            FolkPictures.Look look = own.Raven(way, beat, r.Eyes);
            PixelCanvas picture = r.Eyes && !shown ? own.Blind(look.Colour) : look.Colour;
            double bob = 1.6 * Math.Sin(clock * 5 + r.Number), high = Dare.RavenHigh + 8 + bob;
            bool warns = r.Act is RavenAct.Turns or RavenAct.Abreast, abreast = r.Act is RavenAct.Abreast or RavenAct.Rushes;
            // A row of them has a cold light about it, so that one sees where it is open.
            if (abreast && r.Number % 2 == 0) Lights.Add(new MovingLight { X = x, Y = y, Reach = 2.2, Colour = HisLight, Strength = 0.5 });
            Movers.Add(new Mover { Picture = picture, Glow = abreast ? art.Tinted(picture, ColdSparks[warns && (int)(clock * 12) % 2 == 0 ? 1 : 0], 0.55) : warns && (int)(clock * 12) % 2 == 0 ? art.Tinted(picture, ColdSparks[1], 0.45) : r.Eyes && shown ? own.Shine(look.Colour) : null, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y + 8, H = high, Depth = y + 48, Order = 4, Id = -10 - r.Number, ShadowWidth = r.Eyes ? 13 : 10 });
            if (r.Eyes && shown)
            {
                Lights.Add(new MovingLight { X = x, Y = y + 4, Reach = 2.4, Colour = HisEyes, Strength = 0.55 });
                Temple.InAir.Add(new TempleView.Laid(art.Halo(8, HisEyes), x, y - bob - 9, 0.55));
            }
        }
        // The cold hangs over the middle of them.
        if (st.Act == DareAct.Flocks) Lights.Add(new MovingLight { X = placeLeft + 496, Y = placeTop + 226, Reach = 9, Colour = HisLight, Strength = 0.34 });
    }

    // Home to his chair, all of him, in a ribbon.
    void AddHomeward(GameSession session, DareState st, double t, double clock)
    {
        TavernSpot his = AmberhollowPlan.Spots[Tavern.HisSeat];
        double hx = placeLeft + his.X, hy = placeTop + his.Y;
        const int many = 11;
        for (int k = 0; k < many; k++)
        {
            double u = Math.Clamp((t - 0.045 * k) / (Dare.LeavesFor - 0.045 * many), 0, 1);
            if (u >= 1) continue;
            double e = u * u * (3 - 2 * u), side = Math.Sin(Math.PI * u) * (k % 2 == 0 ? 1 : -1) * (18 + 5 * (k % 4)), dx = hx - st.FromX, dy = hy - st.FromY, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), x = st.FromX + dx * e - dy / far * side, y = st.FromY + dy * e + dx / far * side;
            SpotWay way = Math.Abs(dx) > 0.8 * Math.Abs(dy) ? dx > 0 ? SpotWay.East : SpotWay.West : dy > 0 ? SpotWay.South : SpotWay.North;
            FolkPictures.Look look = art.Stranger.Raven(way, (int)(clock * 12 + k));
            Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y, H = 18 + 10 * Math.Sin(Math.PI * u), Depth = y + 48, Order = 4, Id = -10 - k, ShadowWidth = 10 });
        }
    }

    void AddQuills(DareState st, double between, double clock)
    {
        for (int k = 0; k < st.Quills.Count; k++)
        {
            Quill q = st.Quills[k];
            double x = Num.Lerp(q.PreviousX, q.X, between), y = Num.Lerp(q.PreviousY, q.Y, between), t = q.For + between * GameSession.Tick;
            if (q.Act == QuillAct.Stands)
            {
                // Its point in the boards, aslant the way it came; and it trembles, and shines, before it goes.
                bool trembles = t > Dare.QuillStands - Dare.QuillTrembles;
                double settles = t < 0.3 ? Math.Sin(t * 50) * (0.3 - t) * 4 : trembles ? Math.Sin(t * 85) : 0;
                int turn = q.WayX > 0.35 ? 6 : q.WayX < -0.35 ? 10 : 8;
                double a = turn * Math.Tau / QuillArt.Turns;
                PixelCanvas stands = art.Quill(turn);
                Movers.Add(new Mover
                {
                    Picture = stands, Glow = trembles ? art.Tinted(stands, ColdSparks[1], (int)(t * 20) % 2 == 0 ? 0.75 : 0.35) : null, OriginX = QuillArt.Side / 2 + (int)Math.Round(QuillArt.Reach * Math.Cos(a)), OriginY = QuillArt.Side / 2 + (int)Math.Round(QuillArt.Reach * Math.Sin(a)),
                    X = x + settles, Y = y + 1, Order = 4, Id = 4000 + k, ShadowWidth = 5,
                });
                if (trembles) Lights.Add(new MovingLight { X = x, Y = y, Reach = 1.5, Colour = HisLight, Strength = 0.5 });
                continue;
            }
            int way = (int)Math.Round(Math.Atan2(q.WayY, q.WayX) / Math.Tau * QuillArt.Turns) & QuillArt.Turns - 1;
            PixelCanvas flies = art.Quill(way);
            Movers.Add(new Mover { Picture = flies, Glow = art.Tinted(flies, ColdSparks[1], 0.3), OriginX = QuillArt.Side / 2, OriginY = QuillArt.Side / 2, X = x, Y = y + 2, H = 11, Depth = y + 14, Order = 5, Id = 4000 + k, ShadowWidth = 6 });
        }
    }

    // A mug on its way over the heads of the house; and then it stands there, and asks to be drunk.
    void AddMug(ThrownMug mug, double between, double clock)
    {
        double t = mug.For + between * GameSession.Tick, u = Math.Clamp(t / Dare.MugFlies, 0, 1), x = mug.FromX + (mug.X - mug.FromX) * u, y = mug.FromY + (mug.Y - mug.FromY) * u;
        Picture picture = TavernOf.Tabled[(int)TavernServed.Mug - 1];
        bool lies = u >= 1;
        if (lies && Dare.MugFlies + Dare.MugStands - t < 2.5 && (int)(t * 8) % 2 == 0) return;
        double high = lies ? Math.Max(0, 2 * Math.Sin((t - Dare.MugFlies) * 14) * Math.Exp(-6 * (t - Dare.MugFlies))) : 16 * (1 - u) + 34 * Math.Sin(Math.PI * u);
        if (lies)
        {
            PixelCanvas rim = art.Grove.Rim(picture.Colour);
            Movers.Add(new Mover { Picture = art.Grove.Blank, Glow = rim, OriginX = picture.OriginX + 1, OriginY = picture.OriginY + 1, X = x, Y = y, H = high, Depth = y + 0.4, Order = 2, Id = 901, Dims = 0.45 + 0.25 * Math.Sin(clock * 5) });
            Lights.Add(new MovingLight { X = x, Y = y, Reach = 2, Colour = MugGlow, Strength = 0.6 });
        }
        Movers.Add(new Mover { Picture = picture.Colour, Glow = lies ? picture.Glow : null, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = y, H = high, Depth = lies ? y : y + 30, Order = 2, Id = 900, ShadowWidth = 6 });
    }
}
