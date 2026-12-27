// The finds of the shore as a frame shows them (decision 0168; Scene.cs is the hub; what they are and do is Game.Sim's Shore): what lies there is tiles, painted as any (ObjectArt.Finds.cs); here is what comes of it. A pearl's light on the water and in its shell, with the sparks that go up from it; the light out of a chest while it stands open; sand, chips and
// feathers that fly; the horn's rings, and those who stand still for them; and what is worn: the needle that points to what nobody has found, the jelly that floats along, the moon that heals in water. The gulls a whistle calls are Scene.Finds.Gulls.cs, what is fired and thrown Scene.Finds.Shots.cs. All of it goes by the clock, and none of it decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba White = new(255, 255, 255), ChestGold = new(255, 206, 118), JellyLight = new(196, 150, 255), HornTone = new(255, 226, 176);
    static readonly Rgba[] GoldMotes = [Rgba.Hex("#ffe48a"), Rgba.Hex("#ffc64a"), Rgba.Hex("#fff8dc")], ChipTones = [Rgba.Hex("#7a4a30"), Rgba.Hex("#a0683e"), Rgba.Hex("#c99a62")], BleachTones = [Rgba.Hex("#8f8272"), Rgba.Hex("#beb09c"), Rgba.Hex("#e9dfc9")],
        RustTones = [Rgba.Hex("#7e3f2d"), Rgba.Hex("#c47844"), Rgba.Hex("#9298ae")], RopeTones = [Rgba.Hex("#937653"), Rgba.Hex("#cbb188"), Rgba.Hex("#7fdac6")], PaperMotes = [Rgba.Hex("#fff6dc"), Rgba.Hex("#f3dfae"), Rgba.Hex("#ffffff")],
        ShellMotes = [Rgba.Hex("#ffd9c4"), Rgba.Hex("#ffb3b8"), Rgba.Hex("#ffffff")], MoonMotes = [Rgba.Hex("#aecbf8"), Rgba.Hex("#dcecff"), Rgba.Hex("#ffffff")];

    double findClock = double.NaN, chestMoted = -9, hornAt = -99, moonMoted = -9, needleLooked = -99;
    (double X, double Y) hornFrom;
    (int X, int Y)? needleTo;
    (double X, double Y, bool Out) floats;

    void AttachShore(GameSession session)
    {
        session.Shore.Told += (moment, x, y, tile) =>
        {
            Dust dust = Temple.Dust;
            flowerClock = session.Clock;
            bool wet = tile is Tiles.SunkenChest;
            switch (moment)
            {
                case ShoreMoment.ChestCreaks:
                    if (wet) Touch(session.Clock, x, y - 6, 0.8, 12);
                    else dust.Burst(x, y - 8, 10, 26, 40, 0.6, SandMotes, 2, 6);
                    break;
                case ShoreMoment.ChestOpens:
                    Rings_(x, y - 5, 30, 0.7, ChestGold);
                    Motes(x, y - 12, 9, 10, 16, GoldMotes, 1.2);
                    break;
                case ShoreMoment.ChestGives:
                    dust.Burst(x, y - 10, 24, 44, 104, 0.9, GoldMotes, 2, 6, shines: true);
                    Rings_(x, y - 5, 44, 0.8, ChestGold);
                    break;
                case ShoreMoment.CaskBursts:
                    dust.Burst(x, y - 5, 26, 58, 96, 0.7, ChipTones, 3, 7);
                    dust.Puff(x, y - 2, 13, SandMotes);
                    break;
                case ShoreMoment.Digs: dust.Burst(x + 4, y - 3, 20, 44, 88, 0.6, SandMotes, 2, 5); break;
                case ShoreMoment.DugUp:
                    dust.Burst(x, y - 4, 34, 56, 100, 0.8, SandMotes, 3, 9);
                    Rings_(x, y - 5, 40, 0.9, ChestGold);
                    Motes(x, y - 10, 12, 14, 20, GoldMotes, 1.4);
                    break;
                case ShoreMoment.LetterTaken:
                    dust.Burst(x, y - 2, 8, 22, 34, 0.5, SandMotes, 2, 4);
                    Motes(x, y - 8, 10, 12, 16, PaperMotes, 1.2);
                    break;
                case ShoreMoment.ShellTaken:
                    dust.Burst(x, y - 2, 8, 22, 34, 0.5, SandMotes, 2, 4);
                    Motes(x, y - 8, 10, 12, 16, ShellMotes, 1.2);
                    break;
                case ShoreMoment.PearlTaken:
                    Touch(session.Clock, x, y - 4, 0.8, 14);
                    Rings_(x, y - 8, 34, 0.8, tile == Tiles.VioletClam ? FindArt.VioletLight : FindArt.CoralLight);
                    dust.Burst(x, y - 12, 20, 30, 70, 1.1, FindArt.Sparks, 2, 4, shines: true);
                    break;
                case ShoreMoment.TakenApart:
                    dust.Burst(x, y - 5, tile == Tiles.OldBoat ? 40 : 24, 50, 84, 0.7, tile switch { Tiles.OldAnchor => RustTones, Tiles.NetFloats => RopeTones, _ => BleachTones }, 3, tile == Tiles.OldBoat ? 30 : 12);
                    dust.Puff(x, y - 2, tile == Tiles.OldBoat ? 34 : 18, SandMotes);
                    break;
                case ShoreMoment.HornBlown:
                    (hornAt, hornFrom) = (session.Clock, (x, y));
                    break;
                case ShoreMoment.GullStrikes:
                    dust.Burst(x, y - 7, 11, 34, 56, 0.9, GullFeathers, 2, 4);
                    Touch(session.Clock, x, y, 0.9, 12);
                    break;
                case ShoreMoment.ChartUnrolled:
                    Motes(x, y - 14, 14, 12, 22, PaperMotes, 1.3);
                    Rings_(x, y, 34, 0.8, PaperMotes[1]);
                    break;
            }
        };
    }

    /// <summary>A little sand thrown up at a place: whoever comes out of it, or digs into it.</summary>
    public void ThrowSand(double x, double y) => Temple.Dust.Burst(x, y - 1, 5, 24, 38, 0.45, SandMotes, 2, 6);

    void AddFinds(GameSession session, double between, bool player)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, dt = double.IsNaN(findClock) ? 0 : Math.Clamp(clock - findClock, 0, 0.1);
        findClock = clock;
        AddPearls(session, clock);
        AddOpening(session, between, clock);
        AddDives(session, between);
        AddHorn(session, clock);
        if (player && session.Player.Alive) AddCharms(session, clock, dt);
    }

    // The clams about that stand open with their pearl in them: its light, a pool on the water and a ring that goes out over it, what it lights of its shell, a star on it, and sparks that go up in four colours.
    void AddPearls(GameSession session, double clock)
    {
        int x0 = Num.FloorToInt((PlayerX - seenX) / World.TS) - 2, x1 = Num.FloorToInt((PlayerX + seenX) / World.TS) + 2, y0 = Num.FloorToInt((PlayerY - seenY) / World.TS) - 2, y1 = Num.FloorToInt((PlayerY + seenY) / World.TS) + 3;
        for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                ushort tile = session.World.GetTile(TileLayer.Object, tx, ty);
                if (tile is not (Tiles.CoralClam or Tiles.VioletClam)) continue;
                double open = Finds.Openness(clock, tx, ty), much = Math.Clamp((open - 0.45) / 0.5, 0, 1);
                if (much <= 0) continue;
                bool violet = tile == Tiles.VioletClam;
                int frame = ObjectArt.FindFrame(tile, tx, ty, clock);
                Picture shell = art.Object(tile, frame);
                double x = (tx + 0.5) * World.TS, y = (ty + 1) * World.TS, px = x + FindDrawings.PearlX - 0.5, py = y + FindDrawings.PearlY, t = clock + 7 * Hash.Hash2(tx, ty, 0x9EA), beat = 0.5 + 0.5 * Math.Sin(t * 2.4);
                Temple.OnGround.Add(new TempleView.Laid(art.Finds.Pool(violet), px, py, (0.40 + 0.14 * beat) * much));
                double u = t * 0.42 - Math.Floor(t * 0.42);
                Temple.OnGround.Add(new TempleView.Laid(art.Herbal.Ring((int)(8 + 20 * u), White), px, py, 0.6 * Math.Pow(1 - u, 1.2) * much));
                PixelCanvas lit = art.Finds.InShell(violet, frame);
                Temple.InAir.Add(new TempleView.Laid(lit, x - shell.OriginX + lit.Width / 2, y - shell.OriginY + lit.Height / 2, (0.30 + 0.36 * beat) * much));
                Shines_(px, py, 2.6, violet ? FindArt.VioletLight : FindArt.CoralLight, 0.5 * much);
                Star(px - 1.4, py - 1.6, 2 + (beat > 0.72 ? 1 : 0) + (beat > 0.94 ? 1 : 0), White, (0.45 + 0.5 * beat) * much);
                for (int n = 0; n < 8; n++)
                {
                    double v = t * 0.26 + n * 0.125;
                    v -= Math.Floor(v);
                    double a = n * 2.4 + 0.7, m = Math.Min(1, 2.2 * Math.Sin(Math.PI * v)) * much;
                    if (m > 0.15) Star(px + Math.Sin(a + v * 2.4) * (7 + 11 * v), py - 3 - 24 * v, v is > 0.18 and < 0.75 ? n % 3 == 0 ? 2 : 1 : 0, FindArt.Sparks[n % 4], m);
                }
            }
    }

    // A spark: white in its middle, its arms so long and of a colour, fainter toward their ends.
    void Star(double x, double y, int arms, Rgba tone, double much)
    {
        for (int d = 1; d <= arms; d++)
        {
            double k = much * (1 - (d - 1) / (double)arms * 0.75);
            Temple.Lights.Add(new TempleView.Point(x + d, y, tone, k));
            Temple.Lights.Add(new TempleView.Point(x - d, y, tone, k));
            Temple.Lights.Add(new TempleView.Point(x, y + d, tone, k));
            Temple.Lights.Add(new TempleView.Point(x, y - d, tone, k));
        }
        Temple.Lights.Add(new TempleView.Point(x, y, White, much));
    }

    // A chest that stands open: gold light over it, and on the sand about it; it goes as the chest empties.
    void AddOpening(GameSession session, double between, double clock)
    {
        IReadOnlyList<ShoreChest> open = session.Shore.Opening;
        for (int k = 0; k < open.Count; k++)
        {
            ShoreChest c = open[k];
            double t = c.For + between, comes = Smooth(Math.Clamp((t - 4) / 20, 0, 1)) * (1 - Smooth(Math.Clamp((t - 84) / 40, 0, 1))), flick = 0.92 + 0.08 * Math.Sin(clock * 9), x = (c.X + 0.5) * World.TS, y = (c.Y + 1) * World.TS;
            if (comes <= 0.01) continue;
            PixelCanvas light = art.Finds.Chest();
            Temple.InAir.Add(new TempleView.Laid(light, x, y - 10 - light.Height / 2, comes * flick * 0.85));
            Shines_(x, y - 8, 3.4, ChestGold, 0.85 * comes * flick, 16);
            if (clock - chestMoted is > 0.07 or < 0)
            {
                chestMoted = clock;
                Sparkle(x, y - 12, 9, 14, GoldMotes, 1.1);
            }
        }
    }

    // The horn: three rings that go out over the ground as far as it is heard, and over whoever stands still for it small notes that go round.
    void AddHorn(GameSession session, double clock)
    {
        double t = clock - hornAt;
        if (t is < 0 or > Sim.Shore.HornHolds + 0.5) return;
        for (int k = 0; k < 3; k++)
        {
            double u = (t - 0.2 * k) / 0.95, reach = 8 + (Sim.Shore.HornReach * World.TS - 8) * (1 - (1 - u) * (1 - u));
            if (u is <= 0 or >= 1) continue;
            int many = 40 + (int)(reach * 0.9);
            for (int n = 0; n < many; n++)
            {
                double a = 2 * Math.PI * n / many;
                Temple.Lights.Add(new TempleView.Point(hornFrom.X + reach * Math.Cos(a), hornFrom.Y + reach * Math.Sin(a), n % 3 == 0 ? White : HornTone, 0.75 * (1 - u) * (1 - u), u < 0.5 ? 2 : 1));
            }
        }
        for (int m = 0; m < session.Mobs.All.Count; m++)
        {
            Mob mob = session.Mobs.All[m];
            if (mob.Held <= 0 || !mob.Alive || !Sides.Hostile(session.Player.Side, mob.Side)) continue;
            for (int k = 0; k < 2; k++)
            {
                double a = clock * 3.4 + k * Math.PI + mob.Id;
                PixelCanvas note = art.Herbal.Note(k + mob.Id, HornTone);
                Marks.Add(new Mark { Picture = note, X = Math.Round(mob.Body.X + 9 * Math.Cos(a)) - note.Width / 2, Y = Math.Round(mob.Body.Y - 24 + 3 * Math.Sin(a)) - note.Height, Strength = Math.Min(1, mob.Held / 0.4) });
            }
        }
    }

    // What is worn from the shore and is seen of itself.
    void AddCharms(GameSession session, double clock, double dt)
    {
        Player player = session.Player;
        // A needle floats before the player on the side where something lies that nobody has found (Shore.Seek), and is gone once they stand by it. It is looked for twice a second.
        if (player.Bag.Points)
        {
            if (clock - needleLooked is > 0.5 or < 0) (needleLooked, needleTo) = (clock, session.Shore.Seek(Num.FloorToInt(PlayerX / World.TS), Num.FloorToInt(PlayerY / World.TS)));
            if (needleTo is { } to)
            {
                double dx = (to.X + 0.5) * World.TS - PlayerX, dy = (to.Y + 0.5) * World.TS - PlayerY, far = Math.Sqrt(dx * dx + dy * dy), shows = Math.Clamp((far - 34) / 24, 0, 1);
                double swing = Math.Atan2(dy, dx) + 0.10 * Math.Sin(clock * 5.1) * Math.Sin(clock * 1.3);
                PixelCanvas needle = art.Finds.Needle((int)Math.Round(swing / (2 * Math.PI) * ToolArt.Ways));
                if (shows > 0 && far > 1) Marks.Add(new Mark { Picture = needle, X = Math.Round(PlayerX + 25 * dx / far) - needle.Width / 2, Y = Math.Round(PlayerY - 8 + 23 * dy / far + 1.2 * Math.Sin(clock * 2.6)) - needle.Height / 2, Strength = 0.95 * shows });
            }
        }
        else needleTo = null;
        // A jelly floats along at the player's shoulder, a little behind whichever way they go, its bell beating.
        if (player.Bag.Jelly)
        {
            double wantX = PlayerX + (player.Heading switch { Heading.East => -17, Heading.West => 17, Heading.North => 15, _ => -15 }), wantY = PlayerY + (player.Heading == Heading.North ? 8 : 2);
            if (!floats.Out || Math.Abs(floats.X - wantX) + Math.Abs(floats.Y - wantY) > 160) floats = (wantX, wantY, true);
            double k = 1 - Math.Exp(-dt * 3.2);
            floats = (floats.X + (wantX - floats.X) * k, floats.Y + (wantY - floats.Y) * k, true);
            double turn = clock * 0.95 - Math.Floor(clock * 0.95), up = 15 + 2.6 * Math.Sin(clock * 0.95 * 2 * Math.PI - 0.9);
            Picture jelly = art.Finds.Jelly((int)(turn * 8));
            Movers.Add(new Mover { Picture = jelly.Colour, Glow = jelly.Glow, OriginX = jelly.OriginX, OriginY = jelly.OriginY, X = floats.X, Y = floats.Y, H = Math.Round(up), Order = 4, Id = 3_500_001, ShadowWidth = 7 });
            Shines_(floats.X, floats.Y - 8, 3.6 + 0.25 * Math.Sin(clock * 6), JellyLight, 0.75, 15);
            if (fishChance.Below(40) == 0) Sparkle(floats.X, floats.Y - up, 6, 6, [JellyLight, White], 1.2);
        }
        else floats.Out = false;
        // The moon in the water: pale sparks about their legs while it mends them.
        if (player.Bag.Shore.Water > 0 && player.Health < player.MaxHealth && player.InWater && clock - moonMoted is > 0.11 or < 0)
        {
            moonMoted = clock;
            Sparkle(PlayerX, PlayerY + 4, 10, 16, MoonMotes, 1.1);
            if (fishChance.Below(9) == 0) Rings_(PlayerX, PlayerY + 5, 20, 0.9, MoonMotes[0]);
        }
    }
}
