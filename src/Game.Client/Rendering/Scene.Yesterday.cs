// The house of yesterday as a frame shows it (decision 0227; Scene.cs is the hub; Game.Sim's Yesterdays says where the lantern is and how far its light goes): what stands in the ruin; the lantern, on its stone or in the player's hand; and for the light, all that was there that evening: the same things whole, a fire on the hearth, and whoever was there, each at what they do (PastView.cs, which
// WorldRenderer.Past.cs draws).

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba YesterGold = Rgba.Hex("#ffd27a"), Candle = new(255, 206, 132), HearthLight = new(255, 164, 84), YesterLight = new(255, 214, 140), RuinLight = new(150, 170, 206);
    static readonly (double X, double Y)[] RuinLights = [(5, 4.5), (13, 5), (20.5, 5), (4, 11.5), (12.5, 11), (21, 11), (27, 7.5)];
    static readonly Rgba[] GoldBits = [Rgba.Hex("#ffe9a8"), Rgba.Hex("#f4c25e"), Rgba.Hex("#fffbe0")];

    /// <summary>The hall as it was, for whoever draws the world (WorldRenderer.Past).</summary>
    public PastView Past { get; } = new();

    // The first of what is of the ruin alone among the movers' numbers; since when they lift their cups; and when somebody was last heard.
    const int RuinIds = 7_660_000, RuinMost = 64;
    double feastCheers = -99, feastHeard, lanternOut = -99;
    int yesterVoice;

    void AttachYesterday(GameSession session)
    {
        session.Yesterdays.Told += (moment, x, y) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case YesterMoment.Taken:
                    dust.Burst(x, y, 40, 90, 40, 0.9, GoldBits, 1, 4, shines: true);
                    bursts.Add((x, y, now, 9, 1.2, YesterLight));
                    break;
                case YesterMoment.Back or YesterMoment.Burns: dust.Burst(x, y, 16, 40, 40, 0.8, GoldBits, 1, 3, shines: true); break;
                case YesterMoment.Eats or YesterMoment.Waves:
                    feastCheers = now;
                    for (int k = 0; k < 18; k++) Sparkle(x, y - 14, 44, 16, CoinLights, 1.2);
                    break;
                case YesterMoment.Out:
                    lanternOut = now;
                    dust.Burst(x, y - 8, 60, 70, 60, 1.6, GoldBits, 1, 6, shines: true);
                    break;
            }
        };
    }

    void AddYesterday(GameSession session, double clock)
    {
        YesterHouse? near = null;
        for (int k = 0; k < session.Yesterdays.All.Count; k++)
            if (session.Yesterdays.All[k] is { Here: true } h) near = h;
        Past.Of(near);
        Past.Reach = 0;
        if (near is not { } house) return;
        double left = house.X * World.TS, top = house.Y * World.TS;
        int n = 0;
        foreach ((int what, int x, int y) in YesterdayPlan.Things) AddThing(Movers, art.Yester.Are[what], what, left + x, top + y, RuinIds + n++, false);
        (double lx, double ly, double reach) = session.Yesterdays.Light(house);
        // The lantern: on its stone, or at the player's side, swinging a little as they walk.
        Picture lantern = art.Yester.Lantern;
        bool dark = house.Dark > 0;
        if (house.Carried)
        {
            Player player = session.Player;
            double swings = player.Striding ? 1.6 * Math.Sin(clock * 9) : 0.6 * Math.Sin(clock * 2.2);
            (double ox, bool behind) = player.Heading switch { Heading.South => (8.0, false), Heading.North => (-8.0, true), Heading.East => (4.0, false), _ => (-4.0, false) };
            Movers.Add(new Mover { Picture = lantern.Colour, Glow = lantern.Glow, OriginX = lantern.OriginX, OriginY = lantern.OriginY, X = PlayerX + ox + swings, Y = PlayerY + player.Body.HalfH + (behind ? -0.4 : 0.4), H = 3 + player.High, Order = WorldRenderer.PlayerOrder, Id = 7_669_000 });
            (lx, ly) = (PlayerX, PlayerY - 4);
        }
        else Movers.Add(new Mover { Picture = dark ? art.Yester.LanternDark : lantern.Colour, Glow = dark ? null : lantern.Glow, OriginX = lantern.OriginX, OriginY = lantern.OriginY, X = house.Stone.X, Y = house.Stone.Y + 12, H = 12, Order = 2, Id = 7_669_000 });
        double beats = 0.94 + 0.04 * Math.Sin(clock * 5.1) + 0.02 * Math.Sin(clock * 13);
        // As it is about to go out it gutters.
        if (house.Waves > Yesterdays.WavesFor - 1.6 && (int)(clock * 14) % 3 == 0) reach *= 0.86;
        (Past.X, Past.Y, Past.Reach) = (lx, ly, reach < 3 ? 0 : reach);
        if (Past.Reach > 0) AddEvening(session, house, clock, beats);
        // The ruin: a cold pale light lies in it, as if there were holes in its roof; the lantern's is warm in its own evening alone, and pale out here.
        foreach ((double ax, double ay) in RuinLights) Lights.Add(new MovingLight { X = left + ax * World.TS, Y = top + ay * World.TS, Reach = 8.5, Colour = RuinLight, Strength = 0.25 });
        if (!dark) Lights.Add(new MovingLight { X = lx, Y = ly, Reach = 4 + 6 * house.Open, Colour = Rgba.Lerp(YesterLight, RuinLight, (int)(200 * house.Open)), Strength = (0.60 - 0.12 * house.Open) * beats, HaloRadius = house.Open > 0.3 ? 0 : 14, HaloHeight = 14 });
        if (Past.Reach <= 0) return;
        // Sparks along its edge, that go off it.
        if (fishChance.Below(2) == 0)
        {
            (double sin, double cos) = Math.SinCos(fishChance.Between(0.0, Math.Tau));
            Temple.Dust.Burst(lx + cos * reach, ly + sin * reach * 0.94, 1, 18, 26, 0.9, GoldBits, 1, 2, shines: true);
        }
    }

    void AddThing(List<Mover> to, Picture of, int what, double x, double y, int id, bool then)
    {
        // What lies flat is under whoever walks on it, from its far edge on; what hangs on the wall is over the wall.
        bool flat = what == YesterdayPlan.Carpet;
        to.Add(new Mover { Picture = of.Colour, Glow = then ? of.Glow : null, OriginX = of.OriginX, OriginY = of.OriginY, X = x, Y = y, Depth = flat ? y - of.OriginY : 0, Order = flat ? 0 : 1, Id = id, ShadowWidth = 0 });
    }

    // All that is seen in the light: what moves in the world as it is, but not what stands in the ruin; the same things whole; and whoever was there.
    void AddEvening(GameSession session, YesterHouse house, double clock, double beats)
    {
        Past.Follow(session.World);
        List<Mover> movers = Past.Movers;
        List<MovingLight> lights = Past.Lights;
        movers.Clear();
        lights.Clear();
        for (int k = 0; k < Movers.Count; k++)
            if (Movers[k].Id is < RuinIds or >= RuinIds + RuinMost) movers.Add(Movers[k]);
        for (int k = 0; k < Lights.Count; k++) lights.Add(Lights[k]);
        lights.Add(new MovingLight { X = Past.X, Y = Past.Y, Reach = 6.6, Colour = YesterLight, Strength = 0.62 * beats });
        double left = house.X * World.TS, top = house.Y * World.TS;
        YesterPictures own = art.Yester;
        int n = 0;
        foreach ((int what, int x, int y) in YesterdayPlan.Things)
        {
            AddThing(movers, what == YesterdayPlan.Hearth ? own.Fires[(int)(clock * 9) % own.Fires.Length] : own.Were[what], what, left + x, top + y, 7_661_000 + n++, true);
            if (what == YesterdayPlan.Hearth) lights.Add(new MovingLight { X = left + x, Y = top + y - 6, Reach = 11, Colour = HearthLight, Strength = 0.95 + 0.05 * Math.Sin(clock * 7) });
            if (what == 4) lights.Add(new MovingLight { X = left + x, Y = top + y - 4, Reach = 6.5, Colour = Candle, Strength = 0.80 + 0.04 * Math.Sin(clock * 9 + n) });
            if (what is 5 or 7) lights.Add(new MovingLight { X = left + x, Y = top + y - 8, Reach = 6, Colour = Candle, Strength = 0.70 + 0.04 * Math.Sin(clock * 8 + n) });
        }
        lights.Add(new MovingLight { X = left + 12 * World.TS, Y = top + 8 * World.TS, Reach = 13, Colour = Candle, Strength = 0.60 });
        double cheers = clock - feastCheers;
        for (int k = 0; k < YesterdayPlan.Guests.Length; k++)
        {
            (Folk who, YesterDoing does, int gx, int gy, SpotWay way) = YesterdayPlan.Guests[k];
            double x = left + gx, y = top + gy, now = clock + k * 3.71, dx = 0, dy = 0;
            FolkPictures folk = art.Folk.Of(who);
            FolkAct act = Doing(folk, who, does, now, clock, ref dx, ref dy, ref way);
            if (house.Waves >= 0)
            {
                // All of them, toward whoever is going.
                (dx, dy) = (0, 0);
                act = does == YesterDoing.Sits ? FolkAct.SitCheer : (int)(now * 4) % 2 == 0 ? FolkAct.Wave : FolkAct.Waves;
                if (does != YesterDoing.Sits) way = SpotWay.South;
            }
            else if (does is YesterDoing.Talks or YesterDoing.Warms && Math.Abs(PlayerX - x) < 40 && Math.Abs(PlayerY - y) < 34 && now % 12 < 7)
            {
                // Whoever stands about looks round at a guest, and lifts a hand.
                way = Math.Abs(PlayerX - x) > Math.Abs(PlayerY - y) ? PlayerX > x ? SpotWay.East : SpotWay.West : PlayerY > y ? SpotWay.South : SpotWay.North;
                act = now % 12 < 1.6 ? (int)(now * 4) % 2 == 0 ? FolkAct.Wave : FolkAct.Waves : now % 12 < 3 ? FolkAct.Glad : FolkAct.Stand;
            }
            else if (cheers is >= 0 and < 2.6) act = does is YesterDoing.Sits or YesterDoing.Chair ? cheers < 1.6 ? FolkAct.SitCheer : FolkAct.SitLaugh : does == YesterDoing.Plays ? act : cheers < 1.6 ? FolkAct.Cheer : FolkAct.Laugh;
            FolkPictures.Look look = folk.Of(way, act);
            // Nobody is walked through: whoever stands makes room.
            if (does is not (YesterDoing.Sits or YesterDoing.Chair or YesterDoing.Plays) && x + dx - PlayerX is var ax && y + dy - PlayerY - 6 is var ay && ax * ax + ay * ay * 1.6 is < 19 * 19 and var near2)
            {
                double off = Math.Max(1, Math.Sqrt(near2)), aside = 19 - off;
                (dx, dy) = (dx + ax / off * aside, dy + ay / off * aside * 0.8);
            }
            bool sits = does is YesterDoing.Sits or YesterDoing.Chair;
            movers.Add(new Mover { Picture = art.Tinted(look.Colour, YesterGold, 0.08), OriginX = look.OriginX, OriginY = look.OriginY, X = x + dx, Y = y + dy, Depth = does == YesterDoing.Chair ? y + 9 : 0, Order = 3, Id = 7_662_000 + k, ShadowWidth = sits ? 0 : 15 });
        }
        Picture cat = art.Grove.CatSleeps[(int)(clock * 0.8) % 2];
        movers.Add(new Mover { Picture = art.Tinted(cat.Colour, YesterGold, 0.08), OriginX = cat.OriginX, OriginY = cat.OriginY, X = left + 9 * World.TS + 8, Y = top + 3 * World.TS + 13, Order = 3, Id = 7_662_900, ShadowWidth = 12 });
        Hears(house, clock, left, top);
    }

    static FolkAct Doing(FolkPictures folk, Folk who, YesterDoing does, double now, double clock, ref double dx, ref double dy, ref SpotWay way)
    {
        bool For(double seconds, double of, double from = 0) => (now + from) % of < seconds;
        switch (does)
        {
            case YesterDoing.Plays: return FolkAct.Own + (int)(now * 5) % FolkPictures.OwnCount;
            case YesterDoing.Sits:
                double sip = now % (7 + (int)who % 5);
                return sip < 1.1 ? FolkAct.SitDrink : sip < 1.7 ? FolkAct.SitHold : For(2.2, 9, 4) ? (int)(now * 5) % 2 == 0 ? FolkAct.SitSay : FolkAct.SitTell : For(1.4, 13, 7) ? FolkAct.SitLaugh : FolkAct.Sit;
            case YesterDoing.Dances:
                double beat = clock * 2.2;
                dx = 5 * Math.Sin(beat * Math.PI / 2) * (way == SpotWay.West ? -1 : 1);
                dy = -Math.Abs(Math.Sin(beat * Math.PI)) * 2;
                if ((int)(beat / 4) % 4 == 3) way = (SpotWay)(((int)beat + (int)way) % 4);
                return folk.HasOwn && who == Folk.Rosa ? FolkAct.Own + (int)(beat * 3) % 6 : FolkAct.Walk + (int)(beat * 3) % 6;
            case YesterDoing.Talks: return For(1.8, 5.2) ? (int)(now * 5) % 2 == 0 ? FolkAct.Say : FolkAct.Tell : For(1.2, 9, 3) ? FolkAct.Laugh : FolkAct.Stand;
            case YesterDoing.Chair: return For(7, 11) ? FolkAct.SitShut : FolkAct.Sit;
            case YesterDoing.Runs:
                // Round and round.
                double turn = clock * 1.7;
                (double sin, double cos) = Math.SinCos(turn);
                (dx, dy) = (30 * cos, 17 * sin);
                way = Math.Abs(sin) > Math.Abs(cos) ? sin > 0 ? SpotWay.West : SpotWay.East : cos > 0 ? SpotWay.South : SpotWay.North;
                return FolkAct.Walk + 5 - (int)(clock * 12) % 6;
            default: return FolkAct.Stand;
        }
    }

    // They are heard: talk, a laugh, the fire; louder the further the light has gone out.
    void Hears(YesterHouse house, double clock, double left, double top)
    {
        if (house.Open < 0.5 || clock < feastHeard && clock > feastHeard - 9) return;
        feastHeard = clock + 1.3 + fishChance.Between(0.0, 0.9);
        yesterVoice++;
        double x = left + (3 + 18 * fishChance.Between(0.0, 1.0)) * World.TS, y = top + (5 + 7 * fishChance.Between(0.0, 1.0)) * World.TS;
        Said.Add((yesterVoice % 5 == 3 ? Cues.TavernLaugh : yesterVoice % 3 == 1 ? Cues.FireCrackles : Cues.TavernMurmur, x, y, 0.75 * house.Open, 0.94 + fishChance.Between(0.0, 0.14)));
    }
}
