// The useful things out of the lands' chests as a frame shows them (decision 0236; Scene.cs is the hub; Game.Sim's Sim/Kit says what happens): what flies when it is thrown or blown; a bomb with its fuse burning, and what comes of it; the straw man, who takes it all; a wren; a bridge on its way over the water; ore that shines through
// rock for whoever has drunk of that; and the few signs there are of the other draughts. What goes off is drawn from soft rounds and dust by the clock, never a picture of an explosion.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // The ring where a bomb is about to go off.
    static readonly Rgba BombWarns = new(196, 206, 238);

    static readonly Rgba BlastWhite = new(255, 246, 214), BlastFire = new(255, 176, 74), FuseLight = new(255, 190, 96), BerryLight = new(118, 232, 214), SparkLight = new(255, 232, 130), StoneTone = new(190, 192, 206), RageTone = new(255, 92, 72), MapGold = new(255, 220, 120);
    static readonly Rgba[] StrawBits = [Rgba.Hex("#f6e08a"), Rgba.Hex("#d8b050"), Rgba.Hex("#a87a30")], ClayBits = [Rgba.Hex("#c07a50"), Rgba.Hex("#8c4e36"), Rgba.Hex("#e0a878")], BlastChips = [Rgba.Hex("#8a8698"), Rgba.Hex("#5c586c"), Rgba.Hex("#b4b0c0"), Rgba.Hex("#6c5a4c")],
        FlameBits = [new(255, 238, 170), new(255, 190, 90), new(240, 116, 48)], BerryBits = [Rgba.Hex("#a8f8e6"), Rgba.Hex("#5ce0cc")], WrenDown = [Rgba.Hex("#d6a878"), Rgba.Hex("#f0d4b0"), Rgba.Hex("#8a5a38")];

    // What has gone off, and when: a bomb (0) or a jar (1).
    readonly List<(double X, double Y, double At, int Kind)> blasts = [];

    void AttachKit(GameSession session)
    {
        session.Kit.Told += (moment, x, y, more) =>
        {
            Dust dust = Temple.Dust;
            double now = session.Clock, off = Math.Abs(x - PlayerX) + Math.Abs(y - PlayerY);
            switch (moment)
            {
                case KitMoment.BombLies: dust.Settle(x, y, 9, PaleDust, 0.3); break;
                case KitMoment.BombBursts:
                    blasts.Add((x, y, now, 0));
                    if (off < 320) (gulpShakes, gulpShakesBy) = (now, 4.6 * Math.Clamp(1.2 - off / 320, 0.2, 1));
                    dust.Puff(x, y, 46, PaleDust, 0.5);
                    dust.Burst(x, y, 34 + Math.Min(26, more * 3), 170, 170, 1.0, BlastChips, 3, 8);
                    dust.Burst(x, y - 4, 26, 190, 120, 0.55, FlameBits, 2, 6, shines: true);
                    bursts.Add((x, y - 6, now, 11, 0.5, BlastWhite));
                    bursts.Add((x, y - 6, now + 0.06, 7, 0.9, BlastFire));
                    break;
                case KitMoment.JarBursts:
                    blasts.Add((x, y, now, 1));
                    if (off < 200) (gulpShakes, gulpShakesBy) = (now, 0.9);
                    dust.Burst(x, y, 14, 90, 90, 0.6, ClayBits, 2, 3);
                    dust.Burst(x, y, 22, 110, 90, 0.6, FlameBits, 2, 4, shines: true);
                    bursts.Add((x, y - 4, now, 6, 0.5, BlastFire));
                    break;
                case KitMoment.StrawUp: dust.Burst(x, y, 12, 40, 40, 0.6, StrawBits, 1, 5); break;
                case KitMoment.StrawStruck: dust.Burst(x, y + 8, 9, 60, 60, 0.7, StrawBits, 2, 4); break;
                case KitMoment.StrawFalls:
                    dust.Burst(x, y - 2, 34, 70, 80, 1.1, StrawBits, 2, 7);
                    dust.Settle(x, y, 14, PaleDust, 0.4);
                    break;
                case KitMoment.WrenComes: for (int k = 0; k < 10; k++) Sparkle(x, y + 12, 9, 14, WrenDown, 0.8); break;
                case KitMoment.WrenPecks: dust.Burst(x, y, 6, 50, 40, 0.35, WrenDown, 1, 2); break;
                case KitMoment.WrenGoes: dust.Burst(x, y, 9, 34, 40, 0.8, WrenDown, 1, 4); break;
                case KitMoment.BridgeRolls:
                    foreach (OpenWater water in Waters)
                        if (water.Wet(x, y)) water.Surface?.Press(x, y, 2.4, 7);
                    dust.Burst(x, y + 6, 3, 30, 24, 0.35, WaterDrops, 1, 7);
                    break;
                case KitMoment.BridgeLies:
                    dust.Settle(x, y, 12, PaleDust, 0.35);
                    bridgesAt = -9; // the last of it is looked for at once
                    break;
                case KitMoment.MapRead:
                    bursts.Add((x, y - 8, now, 3.4, 0.8, MapGold));
                    for (int k = 0; k < 10; k++) Sparkle(x, y + 6, 10, 20, [MapGold, White], 1.0);
                    break;
                case KitMoment.BerrySticks:
                    dust.Burst(x, y, 8, 40, 40, 0.5, BerryBits, 1, 2, shines: true);
                    foreach (OpenWater water in Waters) if (water.Wet(x, y)) water.Surface?.Press(x, y, 3, 4);
                    break;
                case KitMoment.SparkJumps:
                    dust.Burst(x, y - 4, 5, 70, 40, 0.25, [SparkLight, White], 1, 2, shines: true);
                    bursts.Add((x, y - 5, now, 2.4, 0.22, SparkLight));
                    break;
                case KitMoment.Drunk:
                    Rgba tone = DraughtTone((Draught)more);
                    bursts.Add((x, y - 8, now, 3.6, 0.7, tone));
                    for (int k = 0; k < 16; k++) Sparkle(x, y + 7, 9, 24, [tone, White], 1.1);
                    if ((Draught)more == Draught.Berserk) (gulpShakes, gulpShakesBy) = (now, 0.9);
                    break;
                case KitMoment.WearsOff: for (int k = 0; k < 6; k++) Sparkle(x, y + 7, 8, 18, [DraughtTone((Draught)more)], 0.8); break;
                case KitMoment.WoreOff: dust.Burst(x, y, 9, 36, 30, 0.5, [DraughtTone((Draught)more)], 1, 5); break;
                case KitMoment.Sinks:
                    dust.Burst(x, y, 40, 100, 110, 0.8, WaterDrops, 1, 6);
                    foreach (OpenWater water in Waters) if (water.Wet(x, y)) water.Surface?.Press(x, y, 9, 9);
                    break;
            }
        };
    }

    static Rgba DraughtTone(Draught what) => what switch { Draught.Stoneskin => StoneTone, Draught.Miner => new Rgba(232, 190, 120), Draught.OreSight => new Rgba(255, 206, 92), Draught.WaterWalk => new Rgba(120, 208, 236), _ => RageTone };

    // ---- in the air ----

    // What was thrown or blown out of these; it says whether this was one.
    bool AddKitShot(GameSession session, Shot shot, double between)
    {
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between), clock = session.Clock + (between - 1) * GameSession.Tick;
        int way = (int)Math.Round((Math.Atan2(shot.DirY, shot.DirX) / (2 * Math.PI) + 1) * 16) & 15;
        Picture look;
        double h = 9;
        int wide = 5;
        switch (shot.Kind.Name)
        {
            case "throwing-stick": (look, wide) = (art.ThrownSticks[(int)(clock * 22) & 7], 10); break;
            case "pebble": look = art.Pebbles[(int)(clock * 16) & 1]; break;
            case "throwing-knife": look = art.ThrownKnives[way]; break;
            case "spark":
                look = art.Sparks[(int)(clock * 26 + shot.Id) & 3];
                wide = 0;
                for (int k = 1; k < 5; k++)
                    Temple.Lights.Add(new TempleView.Point(Math.Round(x - shot.DirX * 3.2 * k + 1.6 * Math.Sin(clock * 60 + k * 2.4 + shot.Id)), Math.Round(y - 9 - shot.DirY * 3.2 * k + 1.6 * Math.Cos(clock * 60 + k * 3.1)), k == 1 ? White : SparkLight, 0.95 - 0.2 * k));
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 1.8, Colour = SparkLight, Strength = 0.6 });
                break;
            case "bomb":
                (look, h, wide) = (art.Bombs[(int)(clock * 14) % 3], shot.HighAt((between - 1) * GameSession.Tick) + 2, 8);
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 1.6, Colour = FuseLight, Strength = 0.6 });
                if (session.TickNo % 3 == 0) Temple.Dust.Add(new Dust.Speck { X = x + 3, Y = y, H = h + 10, VH = 8, Lasts = 0.35, Colour = FuseLight, Size = 1, Shines = true });
                break;
            case "fire-jar":
                (look, h, wide) = (art.FireJars[(int)(clock * 11) & 1], shot.HighAt((between - 1) * GameSession.Tick) + 2, 7);
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 3, Colour = BlastFire, Strength = 0.75 });
                if (session.TickNo % 2 == 0) Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = h + 9, VH = 10, VX = -shot.DirX * 10, VY = -shot.DirY * 8, Lasts = 0.4, Colour = FlameBits[(int)(session.TickNo / 2 % 3)], Size = 1, Shines = true });
                break;
            case "glow-berry":
                (look, h, wide) = (art.ThrownBerries[0], shot.HighAt((between - 1) * GameSession.Tick) + 3, 4);
                Lights.Add(new MovingLight { X = x, Y = y, Reach = 2.8, Colour = BerryLight, Strength = 0.7 });
                break;
            default: return false;
        }
        Movers.Add(new Mover { Picture = look.Colour, Glow = look.Glow, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y, H = h, Order = 5, Id = shot.Id, ShadowWidth = wide });
        return true;
    }

    // What of these is held out in a hand while it is used; it says whether this was one.
    bool AddHeldUseful(GameSession session, ushort item, FigurePose pose, double y, double h)
    {
        Player player = session.Player;
        Picture look;
        if (item == Items.SparkStick) look = art.SparkSticks[WayTo(player, session.Input) & 15];
        else if (item == Items.Slingshot) look = art.Slings[0];
        else if (item == Items.WrenStaff || item == Items.TornMap)
        {
            PixelCanvas thing = art.Item(item);
            look = new Picture(thing, thing.Width / 2, thing.Height / 2 + 2);
        }
        // (What is itself thrown has left the hand; a draught is drunk, a bridge and a straw man are set down.)
        else return Items.Of(item) is { Throws: true } or { Draught: not Draught.None } or { Trick: Trick.Draws or Trick.Bridges } || item == Items.ThrowingStick;
        (int atX, int atY, bool behind) = art.Figures.Hand(player.Heading, pose);
        Movers.Add(new Mover { Picture = look.Colour, Glow = look.Glow, OriginX = look.OriginX, OriginY = look.OriginY, X = PlayerX + atX, Y = y, H = h - atY, Depth = behind ? y - 0.1 : y + 0.1, Order = WorldRenderer.PlayerOrder, Id = 1 });
        return true;
    }

    // ---- on the ground ----

    void AddKit(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        AddBridges(session, clock, between);
        AddBombs(session, clock);
        AddBlasts(clock);
        AddStraw(session, clock);
        AddWren(session, clock, between);
        AddDraughts(session, clock);
    }

    void AddBombs(GameSession session, double clock)
    {
        for (int k = 0; k < session.Kit.Bombs.Count; k++)
        {
            LitBomb bomb = session.Kit.Bombs[k];
            double near = 1 - Math.Clamp(bomb.Left / bomb.Kind.Fuse, 0, 1);
            Picture look = art.Bombs[(int)(clock * 14) % 3];
            // It swells and blinks, faster and faster.
            bool blinks = near > 0.35 && Math.Sin(clock * (10 + 34 * near)) > 0.35;
            PixelCanvas seen = blinks ? art.Flash(look.Colour) : look.Colour;
            Movers.Add(new Mover { Picture = seen, Glow = blinks ? seen : look.Glow, OriginX = look.OriginX, OriginY = look.OriginY, X = bomb.X, Y = bomb.Y + 3, Order = 1, Id = 7_681_000 + k, ShadowWidth = 9 });
            Lights.Add(new MovingLight { X = bomb.X + 3, Y = bomb.Y - 8, Reach = 1.8 + near, Colour = FuseLight, Strength = 0.7 + 0.2 * Math.Sin(clock * 31) });
            AddRound(bomb.X, bomb.Y, bomb.Kind.Blasts * World.TS, bomb.Kind.Blasts * World.TS * 0.9, near, 7_681_100 + k, BombWarns);
            if (session.TickNo % 2 == 0) Temple.Dust.Add(new Dust.Speck { X = bomb.X + 4, Y = bomb.Y + 3, H = 13, VX = fishChance.Between(-14.0, 14.0), VY = fishChance.Between(-8.0, 8.0), VH = 26, Weight = 140, Lasts = 0.4, Colour = FlameBits[fishChance.Below(3)], Size = 1, Shines = true });
        }
    }

    // Fire that opens, reddens and is smoke that goes up; a mark on the ground for a while.
    void AddBlasts(double clock)
    {
        for (int k = blasts.Count - 1; k >= 0; k--)
        {
            (double x, double y, double at, int kind) = blasts[k];
            double t = clock - at, large = kind == 0 ? 1 : 0.5;
            if (t is < -0.1 or > 7)
            {
                blasts.RemoveAt(k);
                continue;
            }
            // What it has left on the ground: soot in a ragged round, that the draught of the cave takes away again.
            double soot = 0.42 * Math.Clamp(t / 0.1, 0, 1) * Math.Clamp((7 - t) / 4, 0, 1);
            for (int n = 0; n < 5; n++) Temple.OnGround.Add(new TempleView.Laid(art.BlastSoot.Puff((n == 0 ? 14.5 : 9) * large, n + 3 * k), x + (n == 0 ? 0 : 15 * large * Math.Cos(n * 1.571 + 0.6)), y + 2 + (n == 0 ? 0 : 9 * large * Math.Sin(n * 1.571 + 0.6)), soot));
            if (t < 0.42)
            {
                double u = Math.Max(0, t) / 0.42, open = 1 - (1 - u) * (1 - u);
                AirArt hot = u < 0.28 ? art.BlastWhites : u < 0.62 ? art.BlastFires : art.BlastEmbers;
                for (int n = 0; n < 9; n++)
                {
                    double turn = n * 2.4 + k, out_ = n == 0 ? 0 : (10 + 16 * open) * (0.6 + 0.4 * (n % 3) / 2.0) * large;
                    Temple.InAir.Add(new TempleView.Laid(hot.Puff((n == 0 ? 15 : 10) * large * (0.55 + 0.6 * open) * (1 - 0.5 * Math.Max(0, u - 0.6)), n + k), x + Math.Cos(turn) * out_, y - 7 * large - 8 * open * large + Math.Sin(turn) * out_ * 0.7, 1 - 0.75 * Math.Max(0, u - 0.55) / 0.45));
                }
            }
            if (t is > 0.16 and < 1.7)
            {
                double u = (t - 0.16) / 1.54;
                for (int n = 0; n < 8; n++)
                {
                    double turn = n * 0.785 + 0.4 * k, out_ = (12 + 20 * Math.Sqrt(u)) * large * (0.7 + 0.3 * (n & 1));
                    Temple.Soft.Add(new TempleView.Laid(art.BlastSmokes.Puff((6 + 7 * Math.Sqrt(u)) * large, n + k), x + Math.Cos(turn) * out_, y - 8 - 26 * u + Math.Sin(turn) * out_ * 0.6, 0.72 * Math.Pow(1 - u, 1.2)));
                }
            }
        }
    }

    void AddStraw(GameSession session, double clock)
    {
        for (int k = 0; k < session.Kit.Straw.Count; k++)
        {
            StrawMan man = session.Kit.Straw[k];
            // Knocked over by a blow he swings back, and past it, and stands.
            double leans = man.From * Math.Cos(man.Since * 21) * Math.Exp(-man.Since * 4.5) + (man.Left < 3 ? 0.55 * Math.Sin(clock * 24) * (1 - man.Left / 3) : 0);
            Picture look = art.StrawMen[leans > 0.3 ? 2 : leans < -0.3 ? 1 : 0];
            bool flash = man.FlashFor > 0;
            PixelCanvas seen = flash ? art.Flash(look.Colour) : look.Colour;
            Movers.Add(new Mover { Picture = seen, Glow = flash ? seen : null, OriginX = look.OriginX, OriginY = look.OriginY, X = man.Body.X, Y = man.Body.Y + 3, H = man.Since < 0.08 ? 1 : 0, Order = 1, Id = 7_682_000 + k, ShadowWidth = 10 });
        }
    }

    void AddWren(GameSession session, double clock, double between)
    {
        if (session.Kit.Wren is not { } w) return;
        double x = Num.Lerp(w.PreviousX, w.X, between), y = Num.Lerp(w.PreviousY, w.Y, between), fast = Math.Abs(w.VX), down = Math.Abs(w.VY);
        // Its wings beat as fast as it goes; it looks the way it flies.
        int beat = (int)(clock * 24) % 6, view = down > fast * 1.6 ? w.VY > 0 ? BirdArt.FlyFront : BirdArt.FlyBack : BirdArt.FlySide;
        Picture look = BirdArt.Wren(view + beat, view == BirdArt.FlySide && w.VX < 0);
        const double high = 18;
        Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y + high, H = high, Depth = y + 60, Order = 6, Id = 7_683_000, ShadowWidth = 5 });
    }

    // Those near the player, by their tiles, looked for again now and then, as the stones in black water are.
    readonly List<(int X, int Y, byte State)> bridges = [];
    double bridgesAt = -9;

    void AddBridges(GameSession session, double clock, double between)
    {
        World world = session.World;
        if (clock > bridgesAt + 0.5 || clock < bridgesAt || session.Kit.Bridge != null)
        {
            bridgesAt = clock;
            bridges.Clear();
            int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS);
            for (int y = py - Rings.Seen; y <= py + Rings.Seen; y++)
                for (int x = px - Rings.Seen; x <= px + Rings.Seen; x++)
                    if (world.GetTile(TileLayer.Floor, x, y) == Tiles.RollBridge) bridges.Add((x, y, world.GetState(TileLayer.Floor, x, y)));
        }
        for (int k = 0; k < bridges.Count; k++)
        {
            (int x, int y, byte state) = bridges[k];
            if (world.GetTile(TileLayer.Floor, x, y) != Tiles.RollBridge) continue; // taken to pieces since
            bool near = (state & Tiles.BridgeNear) != 0, far = (state & Tiles.BridgeFar) != 0;
            Picture look = art.BridgeTiles[((state & Tiles.BridgeDown) != 0 ? 6 : 0) + (near && far ? 5 : near ? 0 : far ? 4 : 1 + Hash.Below(x, y, 0xB41D, 3))];
            // It is ground to whoever is on it: behind everything that stands on its tile, or south of it.
            Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = (x + 0.5) * World.TS, Y = y * World.TS + 15, Depth = y * World.TS + 0.5, Order = 0, Id = 7_684_000 + (k & 0x3FF) });
        }
        if (session.Kit.Bridge is not { } b) return;
        double u = Math.Clamp((b.Since + between * GameSession.Tick) / Kit.EachRolls, 0, 1), rx = (b.X + 0.5 - b.WayX * (1 - u)) * World.TS, ry = (b.Y + 1 - b.WayY * (1 - u)) * World.TS;
        Picture roll = (b.WayX != 0 ? art.BridgeRollsAcross : art.BridgeRollsDown)[(int)(clock * 18) & 1];
        Movers.Add(new Mover { Picture = roll.Colour, OriginX = roll.OriginX, OriginY = roll.OriginY, X = rx, Y = ry - 3, H = 1 + Math.Abs(Math.Sin(u * Math.PI)), Order = 1, Id = 7_684_999, ShadowWidth = 14 });
    }

    // ---- what somebody has drunk ----

    readonly List<(int X, int Y, Rgba Tone)> shining = [];
    double shiningAt = -9;

    void AddDraughts(GameSession session, double clock)
    {
        Player player = session.Player;
        if (!player.Alive) return;
        if (player.Drank(Draught.OreSight)) AddOreSight(session, clock, player.DraughtFor(Draught.OreSight));
        long tick = session.TickNo;
        if (player.Drank(Draught.Berserk) && tick % 4 == 0)
            Temple.Dust.Add(new Dust.Speck { X = PlayerX + fishChance.Between(-7.0, 7.0), Y = PlayerY + 7, H = fishChance.Between(4.0, 16.0), VX = fishChance.Between(-4.0, 4.0), VH = 20, Weight = 0, Lasts = 0.6, Colour = fishChance.Below(3) == 0 ? FlameBits[1] : RageTone, Size = 1 + fishChance.Below(2), Shines = true });
        if (player.Drank(Draught.Berserk)) Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = 2.6, Colour = RageTone, Strength = 0.35 + 0.1 * Math.Sin(clock * 9) });
        if (player.Drank(Draught.Stoneskin) && tick % 14 == 0)
            Temple.Dust.Add(new Dust.Speck { X = PlayerX + fishChance.Between(-6.0, 6.0), Y = PlayerY + 8, H = fishChance.Between(6.0, 18.0), Weight = 150, Lasts = 0.7, Colour = BlastChips[fishChance.Below(3)], Size = 1 + fishChance.Below(2) });
        if (player.OnWater && tick % (player.Walking ? 9 : 26) == 0)
        {
            double fx = PlayerX, fy = PlayerY + player.Body.HalfH;
            foreach (OpenWater water in Waters) if (water.Wet(fx, fy)) water.Surface?.Press(fx, fy, 1.8, 3.5);
            if (player.Walking) Temple.Dust.Burst(fx, fy, 3, 22, 26, 0.35, WaterDrops, 1, 3);
        }
    }

    // Ore and gems in the rock round about, each a small star in its own colour, seen through whatever lies between: nearer ones brighter. They come up as it is drunk, and go as it is over.
    void AddOreSight(GameSession session, double clock, double left)
    {
        World world = session.World;
        const int reach = (int)Draughts.SightReach;
        if (clock > shiningAt + 0.4 || clock < shiningAt)
        {
            shiningAt = clock;
            shining.Clear();
            int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS);
            for (int y = py - reach; y <= py + reach; y++)
                for (int x = px - reach; x <= px + reach; x++)
                    if ((x - px) * (x - px) + (y - py) * (y - py) <= reach * reach && world.GetTile(TileLayer.Wall, x, y) is var wall && wall != Tiles.None && Tiles.OreOf(wall) != OreOf.None) shining.Add((x, y, OreTone(wall)));
        }
        double much = Math.Min(1, left / 2);
        for (int k = 0; k < shining.Count; k++)
        {
            (int x, int y, Rgba tone) = shining[k];
            double sx = Math.Floor((x + 0.5) * World.TS) + 0.0, sy = Math.Floor((y + 0.35) * World.TS), dx = sx - PlayerX, dy = sy - PlayerY, off = Math.Sqrt(dx * dx + dy * dy) / World.TS, beat = 0.5 + 0.5 * Math.Sin(clock * 2.4 + x * 1.7 + y * 2.3), strength = much * Math.Clamp(1.5 - 1.1 * off / reach, 0, 1);
            if (strength < 0.03) continue;
            // A small star with a white heart, its arms longer as it twinkles, and a glow about it.
            Temple.Lights.Add(new TempleView.Point(sx - 1, sy - 1, tone, strength * (0.8 + 0.2 * beat), 3));
            Temple.Lights.Add(new TempleView.Point(sx, sy, White, strength * (0.55 + 0.45 * beat)));
            int arm = beat > 0.82 ? 5 : beat > 0.55 ? 4 : 3;
            for (int d = 2; d <= arm; d++)
            {
                double a = strength * (1 - d / (arm + 1.5)) * (0.75 + 0.25 * beat);
                Temple.Lights.Add(new TempleView.Point(sx + d, sy, tone, a));
                Temple.Lights.Add(new TempleView.Point(sx - d, sy, tone, a));
                Temple.Lights.Add(new TempleView.Point(sx, sy + d, tone, a));
                Temple.Lights.Add(new TempleView.Point(sx, sy - d, tone, a));
            }
            double glow = strength * (0.20 + 0.12 * beat);
            for (int n = 0; n < 4; n++)
            {
                (int gx, int gy) = ((n & 1) == 0 ? 2 : -2, n < 2 ? 2 : -2);
                Temple.Lights.Add(new TempleView.Point(sx + gx, sy + gy, tone, glow));
                Temple.Lights.Add(new TempleView.Point(sx + gx * 1.5, sy + (gy > 0 ? 1 : -1), tone, glow * 0.7));
                Temple.Lights.Add(new TempleView.Point(sx + (gx > 0 ? 1 : -1), sy + gy * 1.5, tone, glow * 0.7));
            }
        }
    }

    // What ore shines like where one sees it through the rock.
    static Rgba OreTone(ushort tile) => Tiles.OreOf(tile) switch
    {
        OreOf.Copper => new Rgba(255, 158, 92), OreOf.Tin => new Rgba(176, 214, 255), OreOf.Coal => new Rgba(206, 208, 228), OreOf.Iron => new Rgba(255, 196, 168), OreOf.Lodestone => new Rgba(134, 164, 255), _ => tile is >= Tiles.GemWallFirst and < Tiles.GemWallFirst + Gems.Count ? gemTones[tile - Tiles.GemWallFirst] : new Rgba(236, 156, 255),
    };

    // Of each gem, in the order of Gems: ruby, topaz, emerald, aquamarine, sapphire, amethyst, moonstone.
    static readonly Rgba[] gemTones = [new(255, 96, 104), new(255, 206, 92), new(104, 236, 128), new(112, 234, 226), new(108, 150, 255), new(206, 128, 255), new(226, 236, 255)];
}
