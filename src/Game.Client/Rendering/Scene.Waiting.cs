// Whoever waits for the player out in the world, as a frame shows them (decision 0159; Scene.cs is the hub): sat on a stump at the water with a lantern beside them, saying a word now and then; the fish that was lost once, at the bank again, with the light of a thin moon along her edge; and the
// key and the line of light round whatever E would use out there, a flower, a bowl or somebody (Game.Sim's Wild). Who waits, where, and what is said is Game.Sim's Errands to say.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba LanternLight = new(255, 206, 128), MoonLight = new(206, 196, 255), MoonGold = Rgba.Hex("#ffe9a8"), MoonBlue = Rgba.Hex("#b4c4ff");

    // What they said last, since when, and to which side its bubble leans.
    string waitSays = "";
    double waitSaid = -99, waitShown = 1, waitClock = double.NaN;
    int waitLeans;

    void AttachWaiting(GameSession session) => session.Errands.Says += (who, words) => (waitSays, waitSaid, waitLeans, waitShown) = (TavernTalk.Plain(words), session.Clock, 9, 1);

    void AddWaiting(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, passed = double.IsNaN(waitClock) ? 0 : Math.Clamp(clock - waitClock, 0, 0.1);
        waitClock = clock;
        AddChosen(session, clock);
        if (session.Errands.Waiting is not { } w) return;
        FolkPictures own = art.Folk.Of(w.Who);
        double t = clock - waitSaid;
        int at = (int)(t / 0.06);
        bool says = at >= 0 && at < waitSays.Length, awake = !says && session.Angling.State is { Act: AngleAct.Lands } line && session.Errands.Again(line);
        // They sit and look at the water, blink, and talk; and get up for one thing only.
        FolkAct act = awake ? FolkAct.Stand : says && Vowel(waitSays[at]) ? FolkAct.SitSay : t < TavernTalk.Lasts(waitSays) && says ? FolkAct.SitTell : clock % 3.7 < 0.13 ? FolkAct.SitShut : FolkAct.Sit;
        FolkPictures.Look look = own.Of(w.Way, act);
        Picture stump = art.Object(Tiles.TreeStump, 0);
        Movers.Add(new Mover { Picture = stump.Colour, OriginX = stump.OriginX, OriginY = stump.OriginY, X = w.X, Y = w.Y, Depth = w.Y - 0.2, Order = 1, Id = 3_300_000, ShadowWidth = 15 });
        Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = w.X, Y = w.Y, H = awake ? 0 : 3, Order = 3, Id = 3_300_001, ShadowWidth = Math.Min(22, own.Wide + 2) });
        // Their lantern, on the side away from the player's line.
        double lx = Math.Round(w.X) + (w.Way == SpotWay.West ? 14 : -14), ly = w.Y + 2;
        PixelCanvas lamp = art.Item(Items.Lantern);
        Movers.Add(new Mover { Picture = lamp, OriginX = lamp.Width / 2, OriginY = lamp.Height, X = lx, Y = ly, Order = 1, Id = 3_300_002, ShadowWidth = 9 });
        Lights.Add(new MovingLight { X = lx, Y = ly - 5, Reach = 5.6, Colour = LanternLight, Strength = 0.9 + 0.04 * Math.Sin(clock * 9) * Math.Sin(clock * 3.1), HaloRadius = 13, HaloHeight = 6 });

        double left = TavernTalk.Lasts(waitSays) - t;
        if (waitSays.Length == 0 || t < 0 || left <= 0 || art.Letters is not { } letters) return;
        if (waitLeans == 9) waitLeans = Math.Abs(PlayerX - w.X) < 7 ? 0 : PlayerX > w.X ? -1 : 1;
        Picture bubble = art.Bubble.Of(letters, waitSays, false, waitLeans);
        double top = w.Y - Math.Min(own.Top, 40) - 2, bx = Math.Round(w.X) - bubble.OriginX, up = Math.Round(top + 3 * Math.Pow(Math.Clamp(1 - t / 0.12, 0, 1), 2)) - bubble.OriginY;
        // Over the head of a player who sits by them; and thinner before one who stands farther up.
        if (PlayerX + 9 > bx && PlayerX - 9 < bx + bubble.Width && up + bubble.Height - (Math.Round(PlayerY) - 33) is > 0 and <= 12 and var low) up -= low;
        bool under = PlayerX + 9 > bx && PlayerX - 9 < bx + bubble.Width && PlayerY + 4 > up && PlayerY - 32 < up + bubble.Height;
        waitShown = Math.Clamp(waitShown + (under ? -4 : 4) * passed, 0.35, 1);
        Marks.Add(new Mark { Picture = bubble.Colour, X = bx, Y = up, Strength = Math.Clamp(Math.Min(t / 0.08, left / 0.12), 0, 1) * waitShown, Words = true });
        int to = (int)(t / 0.06), from = t < passed ? -1 : (int)((t - passed) / 0.06);
        for (int k = Math.Max(0, from + 1); k <= to && k < waitSays.Length; k++)
            if (Vowel(waitSays[k]) && (k == 0 || !Vowel(waitSays[k - 1]))) Said.Add((Cues.TavernVoice, w.X, w.Y, 0.55, Folks.Of(w.Who).Voice));
    }

    // The key over whatever E would use, out in the world.
    void AddChosen(GameSession session, double clock)
    {
        if (session.Wild.Chosen is not { Thing: not WildThing.None } use || session.Giving.Now != null) return;
        if (use.Thing == WildThing.Chest && session.Chests.Open != null) return; // one stands at it, and it is open
        // (Not over somebody who is saying something, or who has eyes for something else.)
        if (use.Thing == WildThing.Folk && (clock - waitSaid is >= 0 and var t && t < TavernTalk.Lasts(waitSays) || session.Angling.State is { Act: AngleAct.Lands })) return;
        Picture key = art.Grove.KeyCap[0];
        Marks.Add(new Mark { Picture = key.Colour, X = Math.Round(use.X) - key.OriginX, Y = Math.Round(use.Y - use.High - 3 + Math.Sin(clock * 3.4)) - key.OriginY, Strength = 1 });
    }

    // She that got away, at the bank once more: the dark water grows light, she comes up out of it, slowly, lies there with half of her out, as round and black as he said, and the moon along her edge; and then she sinks, turns, and is gone.
    void MeetsHer(AnglingState st, double t, double clock)
    {
        beatAt = clock;
        const double comes = 1.5, goes = 9.2;
        double dx = st.ToX - st.BankX, dy = st.ToY - st.BankY, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), x = st.BankX + dx / far * 15, y = st.BankY + dy / far * 15;
        bool west = PlayerX < x;
        double up = Smooth(t / comes) * (1 - Smooth((t - goes + 0.5) / 0.7)), lit = Math.Min(1, t / 1.0) * (1 - Smooth((t - goes) / 1.1));
        Lights.Add(new MovingLight { X = x, Y = y, Reach = 7.4, Colour = MoonLight, Strength = (0.88 + 0.08 * Math.Sin(clock * 1.3)) * lit, HaloRadius = 26, HaloHeight = 10 });
        Lights.Add(new MovingLight { X = x + (west ? -12 : 12), Y = y - 6, Reach = 3.4, Colour = MoonGold, Strength = 0.7 * lit });
        if (clock - gleamed is < 0 or > 0.05) Gleam(x, y, 34, 20, fishChance.Below(3) == 0 ? MoonGold : MoonBlue);
        if (t < goes + 0.2)
        {
            int seen = (int)Math.Round(28 * up + (up > 0.99 ? Math.Sin((t - comes) * 1.9) : 0));
            if (seen > 2)
            {
                PixelCanvas her = art.Fish.Above(art.Fish.Whole(st.Fish!, west), seen, west);
                Movers.Add(new Mover { Picture = her, OriginX = her.Width / 2, OriginY = her.Height, X = x, Y = y + 6, Order = 2, Id = 4991 });
            }
            if (clock - pressed > (t < comes ? 0.12 : 0.8) || clock < pressed)
            {
                pressed = clock;
                Touch(clock, x, y + 3, t < comes ? 1.3 : 0.6, 10);
            }
            Hangs(x + (west ? -14 : 14), y - 6, 0.05, clock);
            return;
        }
        double away = Math.Clamp((t - goes - 0.2) / 1.1, 0, 1), way = Math.Atan2(dy, dx);
        Below(st, x + dx / far * 70 * away * away, y + dy / far * 70 * away * away, way, 1.2, 1 - away);
    }
}
