// The keepers' house as a frame shows it (decision 0126; Scene.cs is the hub): the stone flower in the floor of its hall and how much of it is alight, the light on its way there from each room, the daylight in the garden, the sand, the
// court's water, and what comes up out of the flower at the end. What is awake comes from the session (Game.Sim's Keepers) and its tiles; how far each light has got is here, by the clock. Nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba DayLight = new(255, 240, 190), GardenLight = new(150, 236, 130), SunLight = new(255, 206, 110), CourtLight = new(110, 190, 255), FlowerLight = new(236, 244, 220);
    static readonly Rgba[] GardenRun = Tones("#0e2f2e", "#15524a", "#1f7a5c", "#3fa568", "#7fcf6e", "#c9ee8c"), SunRun = Tones("#3b2016", "#6e4220", "#a86c28", "#d99a34", "#f4c652", "#ffe791"),
        CourtRun = Tones("#123048", "#1a4d66", "#247387", "#3a9da3", "#6fcab8", "#b5ebd2");
    static readonly Rgba[] PetalTones = Tones("#7fcf6e", "#c9ee8c", "#f4c652", "#ffe791", "#6fcab8", "#b5ebd2");

    static Rgba[] Tones(params string[] hex) => [.. hex.Select(Rgba.Hex)];

    // One house near the player, as it is drawn. How far the light of each room has got (0 to 1, then its petals from 1 to 2), and all three together.
    sealed class House(int homeX, int homeY)
    {
        public readonly int HomeX = homeX, HomeY = homeY;
        public required SandHeap Sand { get; init; }
        public readonly CourtWater Court = new();
        public readonly SunBeam Beam = new();
        public readonly double[] Reached = new double[3];
        public double Whole, Hatch, Level = 1, Turned = double.NaN;
        public readonly PixelCanvas Flower = HouseDrawings.Bloom.Colour(), Together = HouseDrawings.BloomWhole.Colour(), Sun = HouseDrawings.Sun.Colour(), SunLit = HouseDrawings.SunLit.Colour();
        public readonly PixelCanvas[] Petals = [HouseDrawings.BloomLeaf.Colour(), HouseDrawings.BloomSun.Colour(), HouseDrawings.BloomRoot.Colour()];
        public readonly PixelCanvas[] Hatches = [.. HouseDrawings.Hatch.Select(d => d.Colour())], HatchesLit = [.. HouseDrawings.Hatch.Select(d => d.Shining()!)];
    }

    House? house;
    double houseClock = double.NaN;
    PixelCanvas? breath;

    void AttachHouse(GameSession session) => session.Keepers.Told += (moment, x, y) =>
    {
        Dust dust = Temple.Dust;
        switch (moment)
        {
            case HouseMoment.Turns: for (int k = 0; k < 10; k++) Sparkle(x, y - 14, 9, 10, [DayLight, SunRun[4], SunRun[5]], 0.7); break;
            case HouseMoment.Grows: for (int k = 0; k < 9; k++) Sparkle(x, y + 4, 7, 4, GardenRun[3..6], 0.9); break;
            case HouseMoment.SandRuns: dust.Puff(x, y, 26, [Rgba.Hex("#b58557"), Rgba.Hex("#d5ab6d"), Rgba.Hex("#e9c88b")]); Shaking(1.5, 0.5); break;
            case HouseMoment.WaterSinks: dust.Burst(x, y, 26, 60, 90, 0.8, WaterSpecks, 2, 5, shines: true); Shaking(1.5, 0.4); break;
            case HouseMoment.Opens: Shaking(1, 1.2); break;
            case HouseMoment.Gives: for (int k = 0; k < 40; k++) Sparkle(x, y, 26, 10, PetalTones, 1.6); break;
        }
    };

    // A speck that drifts up from about a place.
    void Sparkle(double x, double y, double wide, double high, ReadOnlySpan<Rgba> tones, double lasts) => Temple.Dust.Add(new Dust.Speck
    {
        X = x + poolChance.Between(-wide, wide), Y = y + poolChance.Between(-wide, wide) * 0.5, H = poolChance.Between(0.0, high), VX = poolChance.Between(-9.0, 9.0), VY = poolChance.Between(-4.0, 4.0), VH = poolChance.Between(9.0, 30.0),
        Lasts = lasts * poolChance.Between(0.6, 1.1), Colour = tones[poolChance.Below(tones.Length)], Size = 1 + (poolChance.Below(4) == 0 ? 1 : 0), Weight = 0, Shines = true,
    });

    void AddHouse(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, dt = double.IsNaN(houseClock) ? 0 : Math.Clamp(clock - houseClock, 0, 0.1);
        houseClock = clock;
        HouseState? st = session.Keepers.State;
        if (st == null || house == null || house.HomeX != st.HomeX || house.HomeY != st.HomeY)
        {
            if (st == null)
            {
                // Kept until another is come to: what stood on the screen's edge does not vanish as it is left.
                if (house != null && session.World.ChunkAt(house.HomeX, house.HomeY) == null) house = null;
            }
            else house = Found(session, st);
        }
        Temple.Keepers = null;
        if (house is not { } h) return;
        (double hx, double hy) = ((h.HomeX + 0.5) * World.TS, (h.HomeY + 0.5) * World.TS);
        Keepers keepers = session.Keepers;
        ReadOnlySpan<double> awake = st == null ? [h.Reached[0] > 0 ? 1 : 0, h.Reached[1] > 0 ? 1 : 0, h.Reached[2] > 0 ? 1 : 0] : [keepers.GardenAwake(st) ? 1 : 0, keepers.SunAwake(st) ? 1 : 0, keepers.CourtAwake(st) ? 1 : 0];
        for (int k = 0; k < 3; k++) h.Reached[k] = awake[k] > 0 ? Math.Min(2, h.Reached[k] + dt / (h.Reached[k] < 1 ? 1.5 : 1.8)) : 0;
        bool all = h.Reached[0] >= 2 && h.Reached[1] >= 2 && h.Reached[2] >= 2;
        h.Whole = Math.Clamp(h.Whole + (all ? dt / 0.9 : 0), 0, 1);
        bool open = st != null && (st.Awake >= Keepers.OpensAfter || keepers.Given(st));
        h.Hatch = Math.Clamp(h.Hatch + (open ? dt / 1.5 : 0), 0, 1);

        // On the floor: the flower and what is alight of it, the sun and the sand over it, the court.
        double flowerX = hx, flowerY = hy, sunX = hx + 14 * World.TS, sunY = hy;
        Temple.OnGround.Add(new TempleView.Laid(h.Flower, flowerX, flowerY));
        for (int k = 0; k < 3; k++)
        {
            double lit = Math.Clamp(h.Reached[k] - 1, 0, 1);
            if (lit <= 0) continue;
            Temple.OnGround.Add(new TempleView.Laid(h.Petals[k], flowerX, flowerY, lit));
            Temple.Burning.Add(new TempleView.Laid(h.Petals[k], flowerX, flowerY, lit * (0.50 + 0.10 * Math.Sin(clock * 1.7 + k * 2))));
            Lights.Add(new MovingLight { X = flowerX + (k == 0 ? -36 : k == 1 ? 36 : 0), Y = flowerY + (k == 2 ? -40 : 4), Reach = 4, Colour = k == 0 ? GardenLight : k == 1 ? SunLight : CourtLight, Strength = 0.5 * lit });
        }
        if (h.Whole > 0)
        {
            Temple.OnGround.Add(new TempleView.Laid(h.Together, flowerX, flowerY, h.Whole));
            Temple.Burning.Add(new TempleView.Laid(h.Together, flowerX, flowerY, 0.7 * h.Whole));
        }
        if (h.Hatch > 0)
        {
            int f = Math.Min(3, (int)(h.Hatch * 4));
            Temple.OnGround.Add(new TempleView.Laid(h.Hatches[f], flowerX, flowerY));
            Temple.Burning.Add(new TempleView.Laid(h.HatchesLit[f], flowerX, flowerY));
            bool empty = st == null || keepers.Given(st);
            Lights.Add(new MovingLight { X = flowerX, Y = flowerY, Reach = empty ? 4 : 6.5, Colour = FlowerLight, Strength = (empty ? 0.5 : 0.95) * h.Hatch });
            // While what lies under it is on its way up, its light stands in the hall like a breath, with petals of light going round and up in it.
            if (!empty)
            {
                Temple.InAir.Add(new TempleView.Laid(breath ??= Breath(), flowerX, flowerY - breath.Height / 2 + 6, Ease(h.Hatch) * (0.9 + 0.1 * Math.Sin(clock * 3))));
                double a = clock * 2.6 + poolChance.Below(3) * 2.1, r = 12 + poolChance.Between(0.0, 20.0);
                Temple.Dust.Add(new Dust.Speck { X = flowerX + Math.Cos(a) * r, Y = flowerY + Math.Sin(a) * r * 0.5, H = 2, VX = -Math.Sin(a) * 26, VY = Math.Cos(a) * 13, VH = poolChance.Between(28.0, 52.0), Lasts = 1.7, Colour = PetalTones[poolChance.Below(PetalTones.Length)], Size = 2, Shines = true });
            }
        }

        // What little light there is of itself: in the hall, over the water, and where the wall of the far room fell.
        Lights.Add(new MovingLight { X = flowerX, Y = flowerY, Reach = 6, Colour = new Rgba(168, 224, 255), Strength = 0.34 });
        Lights.Add(new MovingLight { X = hx, Y = hy - 10.5 * World.TS, Reach = 6, Colour = CourtLight, Strength = 0.40 });
        Lights.Add(new MovingLight { X = hx + 14.5 * World.TS, Y = hy - 0.5 * World.TS, Reach = 7, Colour = new Rgba(220, 184, 158), Strength = 0.42 });

        double sun = Math.Clamp(h.Reached[1], 0, 1);
        Temple.OnGround.Add(new TempleView.Laid(h.Sun, sunX, sunY));
        if (sun > 0)
        {
            Temple.OnGround.Add(new TempleView.Laid(h.SunLit, sunX, sunY, sun));
            Temple.Burning.Add(new TempleView.Laid(h.SunLit, sunX, sunY, 0.55 * sun));
            Lights.Add(new MovingLight { X = sunX, Y = sunY, Reach = 6, Colour = SunLight, Strength = 0.75 * sun });
        }
        if (st is { Runs: > 0 }) h.Sand.Run(st.Runs);
        if (!h.Sand.Gone)
        {
            Temple.OnGround.Add(new TempleView.Laid(h.Sand.Picture, hx - 8 + (SandHeap.West + SandHeap.TilesWide / 2.0) * World.TS, hy - 8 + (SandHeap.North + SandHeap.TilesHigh / 2.0) * World.TS));
            // Dust stands over the funnel while it runs.
            if (st is { Runs: > 0.1 } && poolChance.Below(3) == 0) Temple.Dust.Add(new Dust.Speck { X = sunX + poolChance.Between(-18.0, 18.0), Y = sunY + poolChance.Between(-10.0, 10.0), H = 2, VH = 12, VX = poolChance.Between(-5.0, 5.0), Lasts = 0.9, Colour = Rgba.Hex("#e9c88b"), Size = 1 });
        }

        double level = st == null ? h.Level : keepers.CourtAwake(st) ? 0 : 1 - Ease(st.Sinks / Keepers.WaterFor);
        h.Level = level;
        h.Court.Run(clock, level);
        double courtX = hx - 8 + (CourtWater.West + CourtWater.TilesWide / 2.0) * World.TS, courtY = hy - 8 + (CourtWater.North + CourtWater.TilesHigh / 2.0) * World.TS;
        Temple.OnGround.Add(new TempleView.Laid(h.Court.Kerb, courtX, courtY));
        Temple.OnGround.Add(new TempleView.Laid(h.Court.Picture, courtX, courtY));

        // The garden: the daylight goes where the mirror sends it, and swings round as it is turned.
        double glassX = hx + Keepers.Glass.X * World.TS, glassY = hy + 6, want = st == null ? h.Turned : keepers.TurnsLeft(st);
        if (double.IsNaN(h.Turned)) h.Turned = want;
        h.Turned = want >= h.Turned ? want : Math.Max(want, h.Turned - dt / 0.8);
        double part = h.Turned - Math.Floor(h.Turned), way = -1.42 + (Math.Floor(h.Turned) + Ease(part)) * Math.PI / 4;
        h.Beam.Paint(session.World, glassX, glassY - 10, way, clock);
        Temple.InAir.Add(new TempleView.Laid(h.Beam.Picture, glassX, glassY - 10 - SunBeam.GlassHigh));
        for (double far = 22; far < h.Beam.Far; far += 26)
            Lights.Add(new MovingLight { X = glassX + Math.Cos(way) * far, Y = glassY - 8 + Math.Sin(way) * far, Reach = 3, Colour = DayLight, Strength = 0.55 });
        if (poolChance.Below(5) == 0)
        {
            double far = poolChance.Between(10.0, Math.Max(12, h.Beam.Far));
            Temple.Dust.Add(new Dust.Speck { X = glassX + Math.Cos(way) * far + poolChance.Between(-9.0, 9.0), Y = glassY - 6 + Math.Sin(way) * far, H = poolChance.Between(4.0, 16.0), VX = poolChance.Between(-3.0, 3.0), VH = 2, Lasts = 1.8, Colour = DayLight, Size = 1, Shines = true });
        }
        Temple.Keepers = this;
    }

    // How brightly a room's mural burns, and the light on its way from it along a channel: read by TempleView as the renderer asks for each tile.
    internal double MuralBurns(ushort kind) => house is not { } h ? 0 : kind switch
    {
        Tiles.MuralGarden => Math.Clamp(h.Reached[0] * 4, 0, 1),
        Tiles.MuralSun => Math.Clamp(h.Reached[1] * 4, 0, 1),
        _ => 0.25 + 0.75 * Math.Clamp(h.Reached[2] * 4, 0, 1),
    };

    internal (double Bright, Rgba[] Ramp) ChannelBurns(int x, int y)
    {
        if (house is not { } h) return (0, GardenRun);
        (int dx, int dy) = (x - h.HomeX, y - h.HomeY);
        (int room, double along, int tiles) = dy != 0 ? (2, dy + 8, 4) : dx < 0 ? (0, dx + 12, 8) : (1, 11 - dx, 7);
        return (Math.Clamp(Math.Min(1, h.Reached[room]) * tiles - along, 0, 1), room == 0 ? GardenRun : room == 1 ? SunRun : CourtRun);
    }

    static House Found(GameSession session, HouseState st)
    {
        Keepers keepers = session.Keepers;
        bool sun = keepers.SunAwake(st), garden = keepers.GardenAwake(st), court = keepers.CourtAwake(st), given = keepers.Given(st);
        var house = new House(st.HomeX, st.HomeY) { Sand = new SandHeap(session.World, st.HomeX, st.HomeY, sun) };
        // Come to as it was left: what was awake is alight already.
        (house.Reached[0], house.Reached[1], house.Reached[2]) = (garden ? 2 : 0, sun ? 2 : 0, court ? 2 : 0);
        (house.Whole, house.Hatch, house.Level) = (garden && sun && court ? 1 : 0, given ? 1 : 0, court ? 0 : 1);
        return house;
    }

    // The light that stands over the open flower: broader and fainter as it goes up, in flat steps.
    static PixelCanvas Breath()
    {
        const int wide = 60, high = 130;
        var canvas = new PixelCanvas(wide, high);
        Span<uint> pixels = canvas.Edit();
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                double up = high - 6 - y, q = (x + 0.5 - wide / 2) / (13 + Math.Max(0, up) * 0.11), f = Math.Clamp(1.08 - q * q, 0, 1) * Math.Pow(Math.Clamp(1 - up / 124, 0, 1), 0.8) * (up > -5 ? 1 : 0);
                f = Math.Floor(f * 6 + 0.3) / 6;
                pixels[y * wide + x] = (uint)(96 * f) | ((uint)(92 * f) << 8) | ((uint)(68 * f) << 16);
            }
        return canvas;
    }
}
