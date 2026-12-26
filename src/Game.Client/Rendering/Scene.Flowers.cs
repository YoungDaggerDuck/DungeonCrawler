// The flowers of the green book out in the world, as a frame shows them (decision 0158; Scene.cs is the hub): each stands, opens, burns, drifts, runs, sings and beats as Game.Sim's Herbal says it does, with a light of its own and what flies about it; and the crab, once its garden is taken, goes home without it. What is
// heard in the rock is seen too, as a throb that comes from where it is: nobody has to have the sound on. What an errand has put somewhere to be found lies here as well (Errands.Lies.cs).

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] BellMotes = [FlowerArt.BellBlue, FlowerArt.Pollen, new(255, 255, 255)], NightMotes = [FlowerArt.NightBlue, Rgba.Hex("#dff4ff"), FlowerArt.Pollen], FireMotes = [Rgba.Hex("#ff8a2c"), Rgba.Hex("#ffc65a"), Rgba.Hex("#fff0b0")],
        RoseMotes = [FlowerArt.Rose, Rgba.Hex("#ffd0e0"), Rgba.Hex("#fff0b0")], SandMotes = [Rgba.Hex("#c99a5e"), Rgba.Hex("#e4bd80"), Rgba.Hex("#f4dca8")], RubyMotes = [FlowerArt.Ruby, Rgba.Hex("#ffb4a4"), Rgba.Hex("#ffe4d8")], RockMotes = [Rgba.Hex("#5a5468"), Rgba.Hex("#7a7488"), Rgba.Hex("#a09aac")];

    static readonly Rgba NightLight = new(120, 172, 255);

    // Rings of light that go out over the ground, and the notes that fly up from whoever sings: the newest take the places of the oldest.
    readonly (double X, double Y, double At, double Reach, double Lasts, Rgba Tone)[] flowerRings = new (double, double, double, double, double, Rgba)[24];
    readonly (double X, double Y, double At, int Kind, Rgba Tone)[] flownNotes = new (double, double, double, int, Rgba)[24];
    int nextFlowerRing, nextNote;
    double flowerClock = double.NaN, flowerMoted = -9, heartBeat = -9, crabOut = -9, padTouched = -9, thingGlinted = -9;
    (double X, double Y, int Way, double At) crabHome = (0, 0, 1, -99);

    void Rings_(double x, double y, double reach, double lasts, Rgba tone, double from = 0)
    {
        flowerRings[nextFlowerRing] = (x, y, flowerClock + from, reach, lasts, tone);
        nextFlowerRing = (nextFlowerRing + 1) % flowerRings.Length;
    }

    void Notes(double x, double y, Rgba tone)
    {
        flownNotes[nextNote] = (x, y, flowerClock, nextNote, tone);
        nextNote = (nextNote + 1) % flownNotes.Length;
    }

    void Motes(double x, double y, double wide, double high, int many, Rgba[] tones, double lasts)
    {
        for (int k = 0; k < many; k++) Sparkle(x, y, wide, high, tones, lasts);
    }

    void AttachFlowers(GameSession session)
    {
        session.Bowls.Sang += (voice, x, y) =>
        {
            flowerClock = session.Clock;
            Rings_(x, y - 4, 18, 0.7, FlowerArt.Voices[voice]);
            Notes(x, y - 28, FlowerArt.Voices[voice]);
        };
        session.Errands.Unearths += (_, x, y, dug) =>
        {
            Temple.Dust.Burst(x, y - 2, dug == 0 ? 10 : 16, 34, 84, 0.7, dug == 0 ? BellMotes : ground, 2, 4, shines: dug == 0);
        };
        session.Herbal.Told += (moment, f, x, y) =>
        {
            Dust dust = Temple.Dust;
            flowerClock = session.Clock;
            switch (moment)
            {
                case FlowerMoment.Taken:
                    Motes(x, y - 8, 12, 16, 26, f.Kind.Is switch { Flower.Shybell => BellMotes, Flower.Nightlamp or Flower.Skypad => NightMotes, Flower.Emberwort => FireMotes, Flower.Rockheart => RubyMotes, _ => RoseMotes }, 1.4);
                    if (f.Kind.Is == Flower.CrabThrift) crabHome = (x, y, f.Way, session.Clock);
                    break;
                case FlowerMoment.Shuts: Motes(x, y - 10, 8, 8, 5, f.Kind.Is == Flower.Shybell ? BellMotes : NightMotes, 0.5); break;
                case FlowerMoment.Opens:
                    Motes(x, y - 12, 12, 12, 14, f.Kind.Is == Flower.Shybell ? BellMotes : NightMotes, 1.5);
                    Rings_(x, y, f.Kind.Is == Flower.Shybell ? 26 : 44, 1.1, f.Kind.Is == Flower.Shybell ? FlowerArt.BellBlue : FlowerArt.NightBlue);
                    break;
                case FlowerMoment.Catches:
                    dust.Burst(x, y - 4, 26, 40, 90, 0.9, FireMotes, 2, 3, shines: true);
                    Rings_(x, y, 30, 0.6, FireMotes[0]);
                    break;
                case FlowerMoment.Comes:
                    dust.Puff(x, y, 16, RockMotes);
                    dust.Burst(x, y, 16, 44, 96, 0.8, FireMotes, 2, 3, shines: true);
                    break;
                case FlowerMoment.Flowers:
                    Rings_(x, y, 58, 1.0, FireMotes[1]);
                    dust.Burst(x, y - 8, 40, 46, 120, 1.3, FireMotes, 2, 3, shines: true);
                    break;
                case FlowerMoment.Falls:
                    Motes(x, y - 14, 20, 24, 34, RoseMotes, 1.7);
                    break;
                case FlowerMoment.Sees: dust.Burst(x, y, 10, 40, 34, 0.4, SandMotes, 2, 4); break;
                case FlowerMoment.Digs: dust.Burst(x, y, 34, 42, 70, 0.6, SandMotes, 2, 6); break;
                case FlowerMoment.Out:
                    crabOut = session.Clock;
                    dust.Burst(x, y, 34, 42, 84, 0.7, SandMotes, 2, 6);
                    break;
                case FlowerMoment.Sings:
                {
                    Rgba voice = FlowerArt.Voices[Math.Clamp(f.Last, 0, 3)];
                    Rings_(x, y - 2, 24, 0.7, voice);
                    Notes(x, y - 34, voice);
                    break;
                }
                case FlowerMoment.Right:
                    for (int k = 0; k < Herbal.Lilies; k++) Motes(x + Herbal.LilyAt(k).X, y + Herbal.LilyAt(k).Y - 26, 6, 6, 4, BellMotes, 0.9);
                    break;
                case FlowerMoment.Wrong: dust.Puff(x, y, 18, RockMotes, 0.6); break;
                case FlowerMoment.Chorus:
                    for (int k = 0; k < Herbal.Lilies; k++)
                    {
                        (double lx, double ly) = Herbal.LilyAt(k);
                        for (int j = 0; j < 3; j++) Rings_(x + lx, y + ly - 2, 34 + 16 * j, 1.3, FlowerArt.Voices[k], 0.22 * j + 0.12 * k);
                        Motes(x + lx, y + ly - 24, 10, 14, 12, BellMotes, 1.8);
                        Notes(x + lx, y + ly - 34, FlowerArt.Voices[k]);
                    }
                    break;
                case FlowerMoment.Beats: Throbs(session, f, x, y); break;
                case FlowerMoment.Bare:
                    dust.Burst(x, y - 6, 26, 46, 84, 0.8, RockMotes, 3, 4);
                    Rings_(x, y - 4, 52, 1.1, FlowerArt.Ruby);
                    Motes(x, y - 8, 12, 14, 18, RubyMotes, 1.5);
                    break;
            }
        };
    }

    static readonly Rgba[] ground = [Rgba.Hex("#6b4a34"), Rgba.Hex("#8a6242"), Rgba.Hex("#a97c54")];

    // The heart in the rock beats: with her horn one feels from where, as something red that comes from that side, the more of it the nearer; and near by, the rock itself.
    void Throbs(GameSession session, FlowerState f, double x, double y)
    {
        heartBeat = session.Clock;
        if (f.Act == FlowerAct.Ripe)
        {
            Rings_(x, y - 4, 26, 0.7, FlowerArt.Ruby);
            return;
        }
        double dx = x - PlayerX, dy = y - PlayerY, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), near = Math.Clamp(1 - far / (Herbal.Heard * World.TS), 0, 1);
        Rings_(PlayerX, PlayerY + 5, 8 + 14 * near, 0.5, FlowerArt.Ruby);
        if (session.Player.Bag.CountInSlots(Items.EarHorn) > 0)
        {
            double from = Math.Min(far, 78), ux = dx / far, uy = dy / far;
            for (int k = 0, many = 4 + (int)(12 * near); k < many; k++) Temple.Dust.Draw(PlayerX + ux * from, PlayerY + uy * from, 10, PlayerX + ux * 14, PlayerY + uy * 14, 12, 0.55 - 0.15 * near, RubyMotes[k % 2]);
        }
        if (far > 6.5 * World.TS) return;
        Rings_(x, y - 8, 14 + 10 * near, 0.8, FlowerArt.Ruby);
        Temple.Dust.Burst(x, y - 4, 5, 16, 26, 0.6, RockMotes);
    }

    void AddFlowers(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        flowerClock = clock;
        bool motes = clock - flowerMoted is > 0.09 or < 0;
        if (motes) flowerMoted = clock;
        IReadOnlyList<FlowerState> grows = session.Herbal.Grows;
        for (int k = 0; k < grows.Count; k++)
        {
            FlowerState f = grows[k];
            if (!f.Stands || Math.Abs(f.X - PlayerX) > seenX + 60 || Math.Abs(f.Y - PlayerY) > seenY + 60) continue;
            switch (f.Kind.Is)
            {
                case Flower.Shybell: AddShybell(f, clock, motes); break;
                case Flower.Nightlamp: AddNightlamp(f, clock, motes); break;
                case Flower.Emberwort: AddEmberwort(f, clock, motes); break;
                case Flower.Skypad: AddSkypad(session, f, clock); break;
                case Flower.QueensPetal when f.Act == FlowerAct.Ripe: AddPetal(f, clock, motes); break;
                case Flower.CrabThrift: AddCrab(session, f, clock); break;
                case Flower.EchoLily: AddLilies(f, clock, motes); break;
                case Flower.Rockheart when f.Act == FlowerAct.Ripe: AddHeart(f, clock, motes); break;
            }
        }
        // It has nothing on its back any more, and goes home.
        if (clock - crabHome.At is >= 0 and < 2.1 and var gone)
        {
            double runs = Math.Min(gone, 1.7), x = crabHome.X + crabHome.Way * 46 * Math.Max(0, runs - 0.5);
            Picture bare = art.Herbal.Crab((int)(clock * (gone < 0.5 ? 3 : 14)), false, true, crabHome.Way < 0);
            Sinks(bare, x, crabHome.Y, 1 - Math.Clamp((gone - 1.7) / 0.35, 0, 1), 3_400_090);
            if (motes && gone > 0.5) Temple.Dust.Burst(x, crabHome.Y, gone > 1.7 ? 6 : 2, 30, 40, 0.4, SandMotes, 2, 4);
        }
        AddRings(clock);
        AddFound(session, clock);
    }

    void Grows_(Picture of, double x, double y, int id, double h = 0, int order = 1, double depth = 0, bool shadow = true) =>
        Movers.Add(new Mover { Picture = of.Colour, Glow = of.Glow, OriginX = of.OriginX, OriginY = of.OriginY, X = x, Y = y, H = h, Depth = depth, Order = order, Id = 3_400_000 + id, ShadowWidth = shadow ? of.ShadowWidth : 0 });

    void Shines_(double x, double y, double reach, Rgba tone, double strength, int halo = 0) => Lights.Add(new MovingLight { X = x, Y = y, Reach = reach, Colour = tone, Strength = strength, HaloRadius = halo, HaloHeight = halo > 0 ? 10 : 0 });

    void AddShybell(FlowerState f, double clock, bool motes)
    {
        double sways = Math.Sin(clock * 1.2 + f.X);
        Grows_(art.Herbal.Shybell(f.Open, sways > 0.6 ? 1 : sways < -0.6 ? -1 : 0), f.X, f.Y, 1);
        Shines_(f.X, f.Y - 10, 1 + 2.6 * f.Open, FlowerArt.BellBlue, 0.2 + 0.45 * f.Open);
        if (motes && f.Open >= 1 && fishChance.Below(7) == 0) Sparkle(f.X, f.Y - 14, 10, 12, BellMotes, 1.4);
    }

    void AddNightlamp(FlowerState f, double clock, bool motes)
    {
        double beats = Math.Sin(clock * 1.7);
        // It shivers while something burns by it.
        double x = f.X + (f.Way < 0 && f.Open <= 0 && Math.Sin(clock * 2.3) > 0.86 ? Math.Round(Math.Sin(clock * 40)) : 0);
        Grows_(art.Herbal.Nightlamp(f.Open, beats > 0.1), x, f.Y, 2);
        if (f.Open > 0) Shines_(f.X, f.Y - 12, 1.4 + 6.8 * f.Open, NightLight, (1.3 + 0.14 * beats) * f.Open, 26);
        if (motes && f.Open >= 1 && fishChance.Below(4) == 0) Sparkle(f.X, f.Y - 12, 22, 16, NightMotes, 2.0);
    }

    void AddEmberwort(FlowerState f, double clock, bool motes)
    {
        bool cold = f.Act == FlowerAct.Rests, open = f.Act == FlowerAct.Ripe;
        double glows = Math.Sin(clock * 1.5), flick = Math.Sin(clock * 11) * Math.Sin(clock * 7.3);
        Grows_(art.Herbal.Emberwort(cold ? 0 : f.Open, !cold || glows > 0.35, (int)(clock * 8)), f.X, f.Y, 3);
        if (cold) Shines_(f.X, f.Y - 6, 1.7, FireMotes[0], 0.22 + 0.16 * Math.Max(0, glows));
        else Shines_(f.X, f.Y - 10, 3.0 + 3.8 * f.Open, FireMotes[1], 0.86 + 0.10 * flick, 16);
        if (cold || !motes) return;
        Temple.Dust.Add(new Dust.Speck { X = f.X + fishChance.Between(-6.0, 6.0), Y = f.Y, H = fishChance.Between(6.0, 16.0), VX = fishChance.Between(-7.0, 7.0), VH = fishChance.Between(22.0, open ? 52.0 : 34.0), Lasts = fishChance.Between(0.5, 1.1), Colour = FireMotes[fishChance.Below(3)], Size = 1, Shines = true });
    }

    void AddSkypad(GameSession session, FlowerState f, double clock)
    {
        // As it comes in it is in the fisher's hand already (Scene.Angling.cs).
        if (session.Angling.State is { Act: AngleAct.Lands } line && line.Thing == Items.FirstFlower + (int)Flower.Skypad - 1) return;
        double rocks = Math.Sin(clock * 0.9 + f.HomeX);
        Grows_(art.Herbal.Skypad(rocks > 0.5 ? 1 : rocks < -0.5 ? -1 : 0), f.X, f.Y + 6 + Math.Round(0.6 * Math.Sin(clock * 1.4)), 4, order: 0, depth: f.Y - 8, shadow: false);
        Shines_(f.X, f.Y, 2.6, FlowerArt.BellBlue, 0.4);
        if (clock - padTouched is > 1.3 or < 0)
        {
            padTouched = clock;
            Touch(clock, f.X, f.Y + 2, 0.5, 10);
            Gleam(f.X, f.Y, 16, 9, FlowerArt.BellBlue);
        }
    }

    void AddPetal(FlowerState f, double clock, bool motes)
    {
        double u = Math.Min(1, f.For / 0.95), swings = Math.Sin(u * 8.5);
        Grows_(art.Herbal.Petal(u < 1 ? swings > 0.3 ? 1 : swings < -0.3 ? -1 : 0 : 0), f.X + 10 * swings * (1 - u), f.Y, 5, 34 * (1 - u) + (u >= 1 ? 1 + Math.Sin(clock * 2.4) : 0));
        Shines_(f.X, f.Y - 8, 3.6, FlowerArt.Rose, 0.6, 14);
        if (motes && fishChance.Below(3) == 0) Sparkle(f.X, f.Y - 8, 10, 12, RoseMotes, 1.2);
    }

    // Something that stands in sand, so much of it out of it, from 0 to 1.
    void Sinks(Picture of, double x, double y, double up, int id)
    {
        int rows = (int)Math.Round(of.OriginY * up);
        if (rows < 2) return;
        PixelCanvas seen = up >= 1 ? of.Colour : art.Fish.Above(of.Colour, rows, false);
        Movers.Add(new Mover { Picture = seen, OriginX = of.OriginX, OriginY = up >= 1 ? of.OriginY : seen.Height, X = x, Y = y, Order = 1, Id = id, ShadowWidth = up > 0.5 ? 20 : 0 });
    }

    void AddCrab(GameSession session, FlowerState f, double clock)
    {
        double up = f.Act == FlowerAct.Digs ? 1 - Math.Clamp(f.For / 0.32, 0, 1) : Math.Clamp((clock - crabOut) / 0.34, 0, 1), far = Math.Sqrt((f.X - PlayerX) * (f.X - PlayerX) + (f.Y - PlayerY) * (f.Y - PlayerY));
        if (clock < crabOut) up = 1;
        bool looks = f.Act == FlowerAct.Rests && f.Fast < 6 && far < Herbal.CrabSees;
        Sinks(art.Herbal.Crab((int)(clock * (f.Fast > 70 ? 19 : looks ? 3.4 : 7) * (f.Fast < 2 && !looks ? 0 : 1)), looks, false, f.Way < 0), f.X, f.Y, up, 3_400_006);
        if (f.Act == FlowerAct.Runs && fishChance.Below(3) == 0) Temple.Dust.Burst(f.X - f.Way * 8, f.Y, 2, 26, 30, 0.4, SandMotes, 2, 3);
        // Under the sand it goes to the other end of its walk, and one sees where.
        if (f.Act != FlowerAct.Digs || f.For < 0.35 || fishChance.Below(2) != 0) return;
        double u = Math.Clamp((f.For - 0.35) / (Herbal.CrabUnder - 0.35), 0, 1), to = f.X - f.HomeX < f.HomeY - f.X ? f.HomeY - 6 : f.HomeX + 6;
        Temple.Dust.Burst(f.X + (to - f.X) * u, f.Y, 3, 16, 24, 0.5, SandMotes, 2, 3);
    }

    void AddLilies(FlowerState f, double clock, bool motes)
    {
        (int sings, double since) = Herbal.Singing(f);
        for (int k = 0; k < Herbal.Lilies; k++)
        {
            (double dx, double dy) = Herbal.LilyAt(k);
            bool heard = f.Act is FlowerAct.Listens && f.Last == k && f.Since < Herbal.NoteLasts, now = f.Act == FlowerAct.Ripe || sings == k && since < Herbal.NoteLasts * 0.86 || heard;
            Grows_(art.Herbal.Echo(k, now ? 3 : f.Act switch { FlowerAct.Wrong => 0, FlowerAct.Listens => 2, _ => 1 }), f.X + dx, f.Y + dy, 7 + k);
            Shines_(f.X + dx, f.Y + dy - 26, now ? 4.4 : 1.7, FlowerArt.Voices[k], now ? 0.9 - 0.4 * (f.Act == FlowerAct.Ripe ? 0.5 + 0.5 * Math.Sin(clock * 3 + k) : Math.Min(1, (heard ? f.Since : since) / Herbal.NoteLasts)) : 0.34, now ? 12 : 0);
            if (motes && f.Act == FlowerAct.Ripe && fishChance.Below(5) == 0) Sparkle(f.X + dx, f.Y + dy - 24, 8, 10, BellMotes, 1.5);
        }
        // How far the song has come, a dot for a note: they show it as they sing, and it fills again as it is sung back.
        if (f.Act is not (FlowerAct.Wakes or FlowerAct.Listens)) return;
        int notes = Herbal.NotesOf(f), at = f.Act == FlowerAct.Listens ? f.Heard : f.For < Herbal.Breath ? 0 : 1 + (int)((f.For - Herbal.Breath) / Herbal.NoteLasts);
        double x = Math.Round(f.X - (notes * 8 - 2) / 2.0), y = Math.Round(f.Y + Herbal.LilyAt(1).Y - 48);
        for (int k = 0; k < notes; k++) Marks.Add(new Mark { Picture = art.Herbal.Dot(k < at, FlowerArt.Voices[f.Song >> (2 * k) & 3]), X = x + 8 * k, Y = y + (k == at - 1 ? -1 : 0), Strength = 1 });
    }

    void AddHeart(FlowerState f, double clock, bool motes)
    {
        double t = clock - heartBeat, beat = Math.Max(Throb(t), 0.8 * Throb(t - 0.21));
        Grows_(art.Herbal.Rockheart(beat), f.X, f.Y, 12);
        Shines_(f.X, f.Y - 6, 3.6 + 2.2 * beat, FlowerArt.Ruby, 0.62 + 0.3 * beat, 16);
        if (motes && fishChance.Below(4) == 0) Sparkle(f.X, f.Y - 6, 10, 10, RubyMotes, 1.3);

        static double Throb(double t) => t < 0 ? 0 : t < 0.07 ? t / 0.07 : Math.Max(0, 1 - (t - 0.07) / 0.42);
    }

    void AddRings(double clock)
    {
        for (int k = 0; k < flowerRings.Length; k++)
        {
            (double x, double y, double at, double reach, double lasts, Rgba tone) = flowerRings[k];
            double u = lasts > 0 ? (clock - at) / lasts : 1;
            if (u is < 0 or >= 1) continue;
            PixelCanvas ring = art.Herbal.Ring((int)Math.Round(4 + (reach - 4) * (1 - (1 - u) * (1 - u))), tone);
            Temple.InAir.Add(new TempleView.Laid(ring, x, y, 0.85 * (1 - u) * Math.Min(1, u / 0.08 + 0.3)));
        }
        for (int k = 0; k < flownNotes.Length; k++)
        {
            (double x, double y, double at, int kind, Rgba tone) = flownNotes[k];
            double t = clock - at;
            if (at == 0 || t is < 0 or > 1.5) continue;
            PixelCanvas note = art.Herbal.Note(kind, tone);
            Marks.Add(new Mark { Picture = note, X = Math.Round(x + 5 * Math.Sin(t * 4 + kind)) - note.Width / 2, Y = Math.Round(y - 18 * t) - note.Height, Strength = Math.Min(1, (1.5 - t) / 0.5) });
        }
    }

    // What an errand has put somewhere: small on the ground, with a glint now and then; or under a mark, with what has been dug out beside it.
    void AddFound(GameSession session, double clock)
    {
        int at = 0;
        bool glints = clock - thingGlinted is > 0.7 or < 0;
        while (session.Errands.Lies(ref at, out Errands.Lying lies))
        {
            if (Math.Abs(lies.X - PlayerX) > seenX + 20 || Math.Abs(lies.Y - PlayerY) > seenY + 20) continue;
            if (glints)
            {
                thingGlinted = clock;
                Sparkle(lies.X, lies.Y - 5, 6, 6, BellMotes, 0.9);
            }
            if (lies.How == LeadLies.Buried) continue;
            PixelCanvas picture = art.Item(lies.Item);
            Movers.Add(new Mover { Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height - 1, X = lies.X, Y = lies.Y, Order = 2, Id = 3_400_100 + at, ShadowWidth = 11 });
            Shines_(lies.X, lies.Y - 5, 1.6, FlowerArt.Pollen, 0.36);
        }
    }
}
