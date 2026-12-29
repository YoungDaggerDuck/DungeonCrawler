// The light thieves as a frame shows them (decision 0217; Scene.cs is the hub; Game.Sim's Wicks says where they are and what they are about): they hop, each with its flame on its head and its light round it; one with something on its head has put its flame out, so as not to burn it. What they set out lies there with its name over it once one
// stands by it; and now and then one thinks of something that shines, for whoever comes with empty hands.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Life;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba WickLight = new(255, 218, 160), WickTorch = new(255, 180, 98);
    static readonly Rgba[] WaxSparks = [Rgba.Hex("#fff2c8"), Rgba.Hex("#ffd86a"), Rgba.Hex("#ffa63c")], WickSmoke = [Rgba.Hex("#8c8288"), Rgba.Hex("#b4aab0"), Rgba.Hex("#6c646c")];

    // What one of them thinks of: a stone that shines, in a bubble.
    static readonly string[] WickWish = ["...iiiiiii...", "..iwwwwwwwi..", ".iwwwwcwwwwi.", ".iwwwcCcwwwi.", ".iwwcCWCcwwi.", ".iwwcCCCcwwi.", ".iwwwcCcwwwi.", ".iwwwwcwwwwi.", "..iwwwwwwwi..", "...iiiwiii...", "......iwi....", ".......i.....", ".....ii......", ".....ii......"];
    static readonly Rgba WishInk = Rgba.Hex("#5a3a30"), WishPaper = Rgba.Hex("#fff6de"), WishEdge = Rgba.Hex("#2f9aa0"), WishHeart = Rgba.Hex("#74e0d2");

    static readonly string[] AlongFor = ["It would like to come along, and light your way for a day", "It would like to come along, and light your way for two days", "It would like to come along, and light your way for three days"];

    double wickClock = double.NaN;

    // Something bright on its way from the player's hand to the heap.
    (ushort Item, double FromX, double FromY, double X, double Y, double Since) wickGift = (Items.None, 0, 0, 0, 0, -9);

    void AttachWicks(GameSession session)
    {
        session.Wicks.Told += (moment, x, y, number) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case WickMoment.Takes: dust.Burst(x, y - 12, 9, 34, 54, 0.5, WaxSparks, 1, 4, shines: true); break;
                case WickMoment.Sets:
                    dust.Burst(x, y - 8, 12, 40, 66, 0.6, WaxSparks, 1, 5, shines: true);
                    bursts.Add((x, y - 10, now, 3.4, 0.5, WickLight));
                    break;
                case WickMoment.Caught: dust.Burst(x, y - 16, 7, 40, 50, 0.4, WaxSparks, 1, 3, shines: true); break;
                case WickMoment.Given:
                    wickGift = ((ushort)number, PlayerX, PlayerY - 16, x, y - 34, now);
                    break;
                case WickMoment.GivesBack: dust.Burst(x, y - 14, 16, 60, 70, 0.6, WaxSparks, 1, 5, shines: true); break;
                case WickMoment.Chosen: for (int k = 0; k < 10; k++) Sparkle(x, y - 8, 9, 14, WaxSparks, 0.8); break;
                case WickMoment.Joins: for (int k = 0; k < 14; k++) Sparkle(x, y - 10, 10, 18, WaxSparks, 1.0); break;
                case WickMoment.CatchesUp: dust.Burst(x, y - 8, 10, 30, 46, 0.5, WaxSparks, 1, 4, shines: true); break;
                case WickMoment.Parts: dust.Burst(x, y - 16, 12, 16, 40, 1.0, WickSmoke, 1, 3); break;
            }
        };
    }

    void AddWicks(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, passed = double.IsNaN(wickClock) ? 0 : Math.Clamp(clock - wickClock, 0, 0.1);
        wickClock = clock;
        if (session.Wicks.Friend is { } f)
        {
            // At the end it stands and looks, and its flame grows small.
            int id = 7_500_900;
            bool parts = f.Leaves > 0;
            AddWick(f.Self, WickPictures.Free, id, clock, between, hop: parts && f.Leaves < 1.2 ? f.Leaves * 2.5 % 1 : null, shut: parts && f.Leaves > 1.5, reach: parts ? 6.4 * Math.Clamp(1 - f.Leaves / Wicks.Farewell, 0.2, 1) : 6.4, small: parts && f.Leaves > 1.3);
        }
        for (int n = 0; n < session.Wicks.Dens.Count; n++)
        {
            WickDen d = session.Wicks.Dens[n];
            if (!d.Here || d.Folk.Count == 0) continue;
            double left = d.X * World.TS, top = d.Y * World.TS;
            if (FarOff(left + WickPlan.Wide * World.TS / 2.0, top + WickPlan.High * World.TS / 2.0) && !d.Folk.Exists(static w => w.Act is WickAct.Out or WickAct.Grabs or WickAct.Home or WickAct.Flees)) continue;
            AddHeap(session, d, left + WickPlan.Foot.X, top + WickPlan.Foot.Y, clock, passed);
            for (int k = 0; k < d.Folk.Count; k++) AddWickOf(session, d, n, d.Folk[k], k, clock, between);
        }
    }

    // One at home, or out for a torch.
    void AddWickOf(GameSession session, WickDen d, int den, Wick w, int k, double clock, double between)
    {
        double x = Num.Lerp(w.Self.PreviousX, w.Self.X, between), y = Num.Lerp(w.Self.PreviousY, w.Self.Y, between);
        int id = 7_500_000 + den * 100 + k * 6;
        bool laden = w.Thing is >= 0 and not WickPlan.Along && w.Act is WickAct.Brings or WickAct.Returns;
        int holds = laden ? WickPictures.Laden : w.Torch ? WickPictures.Torch : WickPictures.Free;
        double? hop = w.Act switch
        {
            WickAct.Cheers => (clock * 2.7 + k * 0.37) % 1,
            // Whoever would like to come along cannot stand still.
            WickAct.Shows when w.Thing == WickPlan.Along => clock % 1.9 < 0.8 ? clock % 1.9 / 0.4 % 1 : null,
            WickAct.Grabs => w.For / Wicks.Lifts,
            _ => null,
        };
        AddWick(w.Self, holds, id, clock + k * 1.31, between, hop, w.Act == WickAct.Sorry, w.Torch ? 6.2 : laden ? 1.4 : 3.3);
        if (laden)
        {
            // Over its head, in both hands.
            (ushort item, _) = WickPlan.Offer(d.X, d.Y, d.Gifts, d.Gave, w.Thing);
            Movers.Add(new Mover { Picture = art.Item(item), OriginX = 8, OriginY = 15, X = x, Y = y, H = WickPictures.TopOf(WickPictures.Rest) - 1 + HopOf(w.Self, null), Order = 3, Id = id + 2 });
        }
        if (w.Act != WickAct.Shows) return;
        double thingX = d.X * World.TS + WickPlan.Shows[w.Thing].X, thingY = d.Y * World.TS + WickPlan.Shows[w.Thing].Y;
        bool chosen = session.Wild.Chosen is { Thing: WildThing.Wicks } use && use.Index == den * 4 + w.Thing;
        (ushort of, int count) = w.Thing == WickPlan.Along ? (Items.None, 0) : WickPlan.Offer(d.X, d.Y, d.Gifts, d.Gave, w.Thing);
        if (of != Items.None)
        {
            Movers.Add(new Mover { Picture = art.Item(of), OriginX = 8, OriginY = 15, X = thingX, Y = thingY, H = 1.5 + 1.2 * Math.Sin(clock * 2.4 + w.Thing), Order = 2, Id = id + 3, ShadowWidth = 11 });
            Lights.Add(new MovingLight { X = thingX, Y = thingY - 3, Reach = 2.4, Colour = WickLight, Strength = 0.5 });
            if ((clock * 60 + w.Thing * 17) % 38 < 1) Sparkle(thingX, thingY - 6, 7, 10, WaxSparks, 0.7);
        }
        if (!chosen) return;
        ItemKind? kind = of == Items.None ? null : Items.Of(of);
        string words = kind == null ? AlongFor[Math.Clamp(d.Gave, 1, 3) - 1] : (count > 1 ? count + " " + kind.TitleFor(count).ToLowerInvariant() : kind.Title) + (kind.Says.Length > 0 ? ". " + kind.Says : "");
        AddPlate(words, thingX, thingY, w.Thing == WickPlan.Along ? 27 : 20);
    }

    // Words over something that lies there, for as long as one stands by it.
    void AddPlate(string words, double x, double y, double top)
    {
        if (art.Letters is not { } letters) return;
        Picture bubble = art.Bubble.Of(letters, words, false, 0);
        Marks.Add(new Mark { Picture = bubble.Colour, X = Math.Round(x) - bubble.OriginX, Y = Math.Round(y - top) - bubble.OriginY, Strength = 1, Words = true });
    }

    // How high one is in its hop, from how far it has come.
    static double HopOf(Walker w, double? hop) => 4.4 * Math.Sin(Math.PI * (hop ?? (w.Walks ? w.Walked / 13 % 1 : 0)));

    void AddWick(Walker w, int holds, int id, double clock, double between, double? hop, bool shut, double reach, bool small = false)
    {
        double x = Num.Lerp(w.PreviousX, w.X, between), y = Num.Lerp(w.PreviousY, w.Y, between);
        if (NotSeen(x, y, 90)) return;
        bool moves = w.Walks && (w.X != w.PreviousX || w.Y != w.PreviousY);
        double part = hop ?? (moves ? w.Walked / 13 % 1 : 0), high = (hop != null ? 6 : holds == WickPictures.Free ? 4.2 : 3.2) * Math.Sin(Math.PI * part);
        int shape = part is > 0 and < 0.14 or > 0.90 ? WickPictures.Low : part is > 0.2 and < 0.62 ? WickPictures.Long : WickPictures.Rest;
        if (shut) shape = WickPictures.Rest;
        bool blinks = holds == WickPictures.Free && shape == WickPictures.Rest && clock % 3.7 < 0.11;
        WickPictures own = art.Wicks;
        Picture body = shut || blinks ? own.Shut(w.Way) : own.Of(w.Way, holds, shape);
        Movers.Add(new Mover { Picture = body.Colour, Glow = holds == WickPictures.Laden ? null : body.Glow, OriginX = body.OriginX, OriginY = body.OriginY, X = x, Y = y, H = high, Order = 3, Id = id, ShadowWidth = 11 });
        double flicker = 0.05 * Math.Sin(clock * 11.3) + 0.04 * Math.Sin(clock * 17.9);
        if (holds != WickPictures.Laden)
        {
            Picture flame = own.Flame((int)(clock * 9));
            Movers.Add(new Mover { Picture = flame.Colour, Glow = flame.Colour, OriginX = flame.OriginX, OriginY = flame.OriginY, X = x, Y = y, H = high + WickPictures.TopOf(shape) - (small ? 3 : 0), Order = 3, Id = id + 1 });
        }
        if (holds == WickPictures.Torch)
        {
            (int tx, int up) = WickPictures.TipOf(w.Way, shape);
            Picture fire = own.Flame((int)(clock * 11) + 3);
            Movers.Add(new Mover { Picture = fire.Colour, Glow = fire.Colour, OriginX = fire.OriginX, OriginY = fire.OriginY, X = x + tx, Y = y, H = high + up, Order = 3, Id = id + 4 });
            if ((int)(clock * 60) % 7 == 0) Temple.Dust.Burst(x + tx, y - high - up - 4, 1, 8, 26, 0.5, WaxSparks, 1, 2, shines: true);
        }
        Lights.Add(new MovingLight { X = x, Y = y - 7, Reach = reach, Colour = holds == WickPictures.Torch ? WickTorch : WickLight, Strength = (holds == WickPictures.Torch ? 0.92 : 0.74) + flicker, HaloRadius = holds == WickPictures.Torch ? 15 : 10, HaloHeight = 18 });
    }

    // Sparks that rise from the heap, a gift on its way to it, and a thought for whoever comes with empty hands.
    void AddHeap(GameSession session, WickDen d, double x, double y, double clock, double passed)
    {
        // Its light grows with what it is given.
        if (d.Gifts > 0) Lights.Add(new MovingLight { X = x, Y = y - 12, Reach = 8.5 + 1.2 * Math.Min(5, d.Gifts), Colour = WickLight, Strength = 0.35 });
        if (Hash.Bits((int)(clock * 60), d.X, 0x51D0) % 14 == 0) Temple.Dust.Burst(x + Hash.Bits((int)(clock * 60), 3, 0x51D1) % 45 - 22, y - 16 - Hash.Bits((int)(clock * 60), 5, 0x51D2) % 14, 1, 5, 30, 1.3, WaxSparks, 1, 2, shines: true);
        double t = clock - wickGift.Since;
        if (wickGift.Item != Items.None && t is >= 0 and < 1.0 && Math.Abs(wickGift.X - x) < 8)
        {
            double u = Math.Min(1, t / 0.55), gx = Num.Lerp(wickGift.FromX, wickGift.X, u), gy = Num.Lerp(wickGift.FromY, wickGift.Y, u);
            if (u < 1) Movers.Add(new Mover { Picture = art.Item(wickGift.Item), OriginX = 8, OriginY = 8, X = gx, Y = y + 2, H = y + 2 - gy + 22 * Math.Sin(Math.PI * u), Order = 6, Id = 7_500_990 });
            else if (t - passed < 0.55 + 1e-9 || t < 0.6)
            {
                for (int k = 0; k < 3; k++) Sparkle(x, y - 30, 22, 16, WaxSparks, 1.1);
                if (t - passed < 0.55) bursts.Add((x, y - 26, session.Clock, 9, 1.2, WickLight));
            }
        }
        if (d.Owes || d.Taken > 0 || WickPlan.Brightness(session.Player.Held.Item) > 0 || Math.Abs(PlayerX - x) + Math.Abs(PlayerY - y) > 7.5 * World.TS) return;
        double thinks = clock % 8.5;
        if (thinks > 2.4) return;
        Wick? who = null;
        foreach (Wick w in d.Folk)
            if (w.Act is WickAct.Rests or WickAct.Goes && (who == null || Math.Abs(w.Self.X - PlayerX) + Math.Abs(w.Self.Y - PlayerY) < Math.Abs(who.Self.X - PlayerX) + Math.Abs(who.Self.Y - PlayerY))) who = w;
        if (who == null) return;
        double sx = Math.Round(who.Self.X) + 1, sy = Math.Round(who.Self.Y) - 40, much = Math.Clamp(Math.Min(thinks / 0.15, (2.4 - thinks) / 0.25), 0, 1);
        for (int r = 0; r < WickWish.Length; r++)
            for (int c = 0; c < WickWish[r].Length; c++)
                if (WickWish[r][c] is var ch && ch != '.') Temple.Lights.Add(new TempleView.Point(sx + c - 6, sy + r, ch switch { 'i' => WishInk, 'w' => WishPaper, 'c' => WishEdge, 'C' => WishHeart, _ => Rgba.White }, much, 1, true));
    }
}
