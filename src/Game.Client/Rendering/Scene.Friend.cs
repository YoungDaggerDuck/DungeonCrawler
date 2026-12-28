// Whoever walks with the player, as a frame shows them (decision 0148; Scene.cs is the hub): the same person as at the tavern, walking, striking, sat down on the ground, waving as they go; what they say over their head, in the tavern's own bubbles; the light some of them bring; and what is to be seen of what they do: a heart given
// back, fists on the ground, a spell that was flowers. Nothing here decides anything.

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
    static readonly Rgba LampOnHat = new(255, 220, 150), StaffLight = new(176, 236, 220), CastLight = new(255, 232, 150);
    static readonly Rgba[] BlossomLights = [new(255, 214, 226), new(250, 170, 196), new(255, 240, 200)], DustTones = [new(206, 188, 160), new(170, 148, 126), new(130, 110, 100)];

    // What they are saying, since when, and where its bubble was put; and how they were a frame ago.
    string friendSays = "";
    double friendSaid = -99, friendShown = 1, friendClock = double.NaN;
    int friendLeans;
    bool friendPlaced, friendAloud;

    void AttachFriend(GameSession session)
    {
        session.Company.Said += word =>
        {
            double now = session.Clock;
            // One thing at a time: only what will not wait is said into something else.
            if (!word.Aloud && now - friendSaid < TavernTalk.Lasts(friendSays) + 0.6 && now >= friendSaid) return;
            (friendSays, friendSaid, friendPlaced, friendAloud) = (TavernTalk.Plain(word.Words), now, false, word.Aloud);
        };
        session.Company.Told += (moment, x, y) =>
        {
            switch (moment)
            {
                case FriendMoment.Appears or FriendMoment.Goes:
                    Temple.Dust.Puff(x, y - 6, 16, DustTones);
                    break;
                case FriendMoment.Heals:
                    for (int k = 0; k < 14; k++) Sparkle(x, y - 10, 12, 16, k % 3 == 0 ? BlossomLights : HeartReds, 1.1);
                    break;
                case FriendMoment.Slams:
                    Temple.Dust.Burst(x, y, 14, 80, 60, 0.45, DustTones, 1, 5);
                    Shaking(1.6, 0.16);
                    break;
                case FriendMoment.Flowers:
                    for (int k = 0; k < 26; k++) Sparkle(x, y - 6, 16, 14, BlossomLights, 1.4);
                    break;
            }
        };
    }

    void AddFriend(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, passed = double.IsNaN(friendClock) ? 0 : Math.Clamp(clock - friendClock, 0, 0.1);
        friendClock = clock;
        if (session.Company.With is not { } f)
        {
            friendSays = "";
            return;
        }
        FolkPictures own = art.Folk.Of(f.Kind.Who);
        // Whoever sits with the player is drawn with the guests of the house (Scene.Tavern.Folk.cs); only what they say and their lamp are still here.
        if (session.Tavern.Find(f.Kind.Who) != null)
        {
            LampOf(f, f.Body.X, f.Body.Y + f.Body.HalfH, clock);
            if (session.Tavern.State is not { } inn || inn.You.With != f.Kind.Who) Words(session, f, own, clock, passed, f.Body.X, f.Body.Y + f.Body.HalfH);
            return;
        }
        FriendPictures fights = art.Friend(f.Kind.Who);
        double x = Num.Lerp(f.PreviousX, f.Body.X, between), y = Num.Lerp(f.PreviousY, f.Body.Y, between) + f.Body.HalfH, up = 0;
        bool moves = Math.Abs(f.Body.X - f.PreviousX) + Math.Abs(f.Body.Y - f.PreviousY) > 0.12, talks = session.Tavern.State is { } st && st.You.With == f.Kind.Who;
        SpotWay way = f.Heading switch { Heading.North => SpotWay.North, Heading.East => SpotWay.East, Heading.West => SpotWay.West, _ => SpotWay.South };
        FolkPictures.Look look;
        switch (f.Act)
        {
            case FriendAct.Strikes:
                look = fights.Of(way, PoseOf(f, between));
                break;
            case FriendAct.Down:
                look = fights.Of(way, f.For < 2.2 || f.For % 3 < 0.2 ? FriendPose.Down : FriendPose.Down1);
                // Three small stars go round their head for a while.
                for (int k = 0; k < 3 && f.For < 3; k++)
                {
                    double turn = clock * 5 + k * Math.Tau / 3;
                    Temple.Lights.Add(new TempleView.Point(Math.Round(x + 9 * Math.Cos(turn)), Math.Round(y - own.Top * 0.86 + 3 * Math.Sin(turn)), CoinLights[k], 1, 2, true));
                }
                break;
            case FriendAct.Rises:
                up = 5 * Math.Sin(Math.PI * Math.Clamp(f.For / Company.RisesFor, 0, 1));
                look = own.Of(way, FolkAct.Glad);
                break;
            case FriendAct.Leaves when f.For < 1.5:
                look = own.Of(way, FolkAct.Wave + (int)(clock * 5) % 2);
                break;
            default:
                if (talks)
                {
                    // They speak in the window: their mouth goes with its letters, as at the tavern.
                    TavernVisit you = session.Tavern.State!.You;
                    int letter = (int)(you.TalksFor / Ui.TalkView.Letter);
                    way = Math.Abs(PlayerX - x) > Math.Abs(PlayerY - y) * 0.8 ? PlayerX < x ? SpotWay.West : SpotWay.East : PlayerY < y ? SpotWay.North : SpotWay.South;
                    look = own.Of(way, letter < you.Says.Length && Vowel(you.Says[letter]) ? FolkAct.Say : FolkAct.Stand);
                    Speaks(f, you.Says, you.TalksFor, Ui.TalkView.Letter, passed, x, y);
                }
                else if (moves) look = own.Of(way, FolkAct.Walk + 5 - (int)(f.Walked / FolkStride * 6) % 6);
                else if (f.After != 0 && f.Kind.Heals <= 0) look = fights.Of(way, FriendPose.Ready);
                else look = own.Of(way, SaysNow(clock, out char at) && Vowel(at) ? FolkAct.Say : Blinks(f.Kind.Who, FolkAct.Stand));
                break;
        }
        bool flash = f.FlashFor > 0;
        Movers.Add(new Mover
        {
            Picture = flash ? art.Flash(look.Colour) : look.Colour, Glow = flash ? art.Flash(look.Colour) : null, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y, H = up, Order = 3, Id = -1, ShadowWidth = Math.Min(22, own.Wide + 2),
        });
        FolkPictures.Look stands = own.Of(way, FolkAct.Stand);
        SettleOn(Settlings.Friend, session.World, new Seen(stands.Colour, stands.OriginX, stands.OriginY), new Seen(look.Colour, look.OriginX, look.OriginY), session.Clock, shows: !flash && f.Act != FriendAct.Down);
        // At the tavern they are one of those one can talk to: the line of light round them is laid there.
        if (session.Tavern.State is { } house)
        {
            folkAt[(int)f.Kind.Who] = (x - house.X * World.TS, y - house.Y * World.TS);
            folkSeen[(int)f.Kind.Who] = (look.Colour, look.OriginX, look.OriginY, x - house.X * World.TS, y - house.Y * World.TS, y - house.Y * World.TS);
        }
        if (!session.Tavern.Here && session.Tavern.Chosen.Thing == TavernThing.Person)
        {
            PixelCanvas rim = art.Grove.Rim(look.Colour);
            Movers.Add(new Mover { Picture = art.Grove.Blank, Glow = rim, OriginX = look.OriginX + 1, OriginY = look.OriginY + 1, X = x, Y = y, Depth = y + 0.15, Order = 3, Id = -1, Dims = 1 - (0.72 + 0.22 * Math.Sin(clock * 5)) });
            Picture key = art.Grove.KeyCap[0];
            Marks.Add(new Mark { Picture = key.Colour, X = Math.Round(x) - key.OriginX, Y = Math.Round(y - own.Top - 3 + Math.Sin(clock * 3.4)) - key.OriginY, Strength = 1 });
        }
        LampOf(f, x, y, clock);
        if (!talks) Words(session, f, own, clock, passed, x, y - up);
    }

    // The light some of them bring along: a lamp on a hat, a staff that glows.
    void LampOf(Friend f, double x, double y, double clock)
    {
        if (f.Kind.Light <= 0 || !f.Alive) return;
        bool miner = f.Kind.Digs != 1;
        Lights.Add(new MovingLight { X = x, Y = y - 4, Reach = f.Kind.Light, Colour = miner ? LampOnHat : StaffLight, Strength = miner ? 0.9 : 0.62 + 0.06 * Math.Sin(clock * 2.3) });
    }

    // Which of the four pictures of a blow it is: most of the time goes before it lands.
    static FriendPose PoseOf(Friend f, double between)
    {
        double t = f.For + (between - 1) * GameSession.Tick, lands = f.Kind.Lands;
        // One who draws a bow holds it drawn; one who strikes holds the blow back.
        return t < lands * (f.Kind.Who == Folk.Rune ? 0.3 : 0.62) ? FriendPose.Blow0 : t < lands * (f.Kind.Who == Folk.Rune ? 0.55 : 1) ? FriendPose.Blow1 : t < (f.Kind.Who == Folk.Rune ? lands : lands + 0.11) ? FriendPose.Blow2 : FriendPose.Blow3;
    }

    bool SaysNow(double clock, out char letter)
    {
        int at = (int)((clock - friendSaid) / 0.06);
        bool says = at >= 0 && at < friendSays.Length;
        letter = says ? friendSays[at] : ' ';
        return says;
    }

    // What they say, in a bubble over their head: to the side the player is not on, and seen through while the player stands under it.
    void Words(GameSession session, Friend f, FolkPictures own, double clock, double passed, double x, double y)
    {
        double t = clock - friendSaid, left = TavernTalk.Lasts(friendSays) - t;
        if (friendSays.Length == 0 || t < 0 || left <= 0 || art.Letters is not { } letters) return;
        if (!friendPlaced) (friendPlaced, friendLeans, friendShown) = (true, Math.Abs(PlayerX - x) < 7 ? 0 : PlayerX > x ? -1 : 1, 1);
        Picture bubble = art.Bubble.Of(letters, friendSays, false, friendLeans);
        double top = y - Math.Min(own.Top, 40) - 2, at = Math.Round(x) - bubble.OriginX, up = Math.Round(top + 3 * Math.Pow(Math.Clamp(1 - t / 0.12, 0, 1), 2)) - bubble.OriginY;
        bool under = PlayerX + 9 > at && PlayerX - 9 < at + bubble.Width && PlayerY + 4 > up && PlayerY - 32 < up + bubble.Height;
        friendShown = Math.Clamp(friendShown + (under ? -4 : 4) * passed, 0.35, 1);
        if (session.Tavern.Near) wordsAt.Add(new Rect(at - placeLeft, up - placeTop, bubble.Width, bubble.Height));
        Marks.Add(new Mark { Picture = bubble.Colour, X = at, Y = up, Strength = Math.Clamp(Math.Min(t / 0.08, left / 0.12), 0, 1) * friendShown, Words = true });
        Speaks(f, friendSays, t, 0.06, passed, x, y);
    }

    // Their voice: a syllable where a word begins a vowel, as its letters come.
    void Speaks(Friend f, string words, double t, double letter, double passed, double x, double y)
    {
        int to = (int)(t / letter), from = t < passed ? -1 : (int)((t - passed) / letter);
        for (int k = Math.Max(0, from + 1); k <= to && k < words.Length; k++)
            if (Vowel(words[k]) && (k == 0 || !Vowel(words[k - 1]))) Said.Add((Cues.TavernVoice, x, y, 0.55, Folks.Of(f.Kind.Who).Voice));
    }

    // A star out of Villads' staff, large or small: it turns as it flies, shines, and leaves a little of itself behind.
    bool AddStar(GameSession session, Shot shot, double between)
    {
        bool large = shot.Kind.Name == "stray-star";
        if (!large && shot.Kind.Name != "small-star") return false;
        PixelCanvas star = art.Star(large, (int)Math.Floor(session.Clock * 12) & 3);
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between);
        Movers.Add(new Mover { Picture = star, Glow = star, OriginX = star.Width / 2, OriginY = star.Height / 2, X = x, Y = y + 4, H = 11, Order = 5, Id = shot.Id, ShadowWidth = large ? 7 : 4 });
        Lights.Add(new MovingLight { X = x, Y = y, Reach = large ? 2.6 : 1.6, Colour = CastLight, Strength = 0.75 });
        if (session.TickNo % 3 == shot.Id % 3) Sparkle(x, y - 6, 3, 3, CoinLights, 0.5);
        return true;
    }
}
