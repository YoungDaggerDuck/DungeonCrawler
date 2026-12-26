// What the people of the tavern say to one another, as it is seen (decision 0143; Scene.Tavern.cs is the hub). Two who sit at one table, or stand together, fall to talking now and then: a few words of TavernTalk.Among that fit them, the hour and the place, turn by turn, in
// bubbles; whoever speaks moves their mouth with the letters, and the other laughs where there is something to laugh at. Never more than a few at once, and never close together, so that each can be read.
//
// It changes nothing and is never saved: the client's own chance picks the words.

using Engine;
using Engine.Text;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How many may talk at once; how far from one another; how near the player they must be to be read, less far up than down, since the words are over their heads; how long after a talk somebody is quiet, in seconds.
    const int MostTalks = 3;
    const double TalksApart = 84, ReadAcross = 180, ReadDown = 104, ReadUp = 72, QuietFor = 9;

    // Two who talk: what of, which of its lines, for how long; and who begins.
    sealed class Talking
    {
        public Folk A, B;
        public required TavernExchange What;
        public int Line;

        // Something called out by one alone, as the Stranger gets up: they need not stand still for it.
        public bool Cried;
        public double Since;

        // Where the bubble of its line is: which line that was worked out for, to which side it leans, how far over their head, all of it, and how much of it is seen.
        public int Placed = -1, Leans;
        public double Lift, Shown;
        public Rect Box;
        public Folk Speaks => Line % 2 == 0 ? A : B;
        public Folk Hears => Line % 2 == 0 ? B : A;
    }

    readonly Mulberry32 talkChance = new(0x7A1C);
    readonly List<Talking> talks = [];
    readonly double[] quietUntil = new double[Enum.GetValues<Folk>().Length];
    readonly Queue<TavernExchange> saidLately = new();
    double talksNext;

    void Talks(GameSession session, TavernState st)
    {
        if (tavern.New)
        {
            talks.Clear();
            Array.Clear(quietUntil);
            talksNext = placeNow + 1.5;
        }
        for (int k = talks.Count - 1; k >= 0; k--)
        {
            Talking talk = talks[k];
            Guest? a = session.Tavern.Find(talk.A), b = session.Tavern.Find(talk.B);
            bool over = talk.Cried ? a == null : a is not { There: true } || b is not { There: true } || Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y) > 130;
            if (!over && placeNow - talk.Since >= TavernTalk.Lasts(talk.What.Says(talk.Line)))
            {
                (talk.Line, talk.Since) = (talk.Line + 1, placeNow);
                over = talk.Line >= talk.What.Lines.Length;
            }
            if (!over) continue;
            quietUntil[(int)talk.A] = quietUntil[(int)talk.B] = placeNow + QuietFor * (0.7 + 0.6 * talkChance.Next());
            talks.RemoveAt(k);
        }
        // Whoever comes to ask the player what it is to be does so aloud.
        foreach (Guest g in st.People)
        {
            if (!g.ForYou || !g.There || st.You.Ordered != TavernServed.None || g.For > 1 || st.You.With != Folk.None) continue;
            bool said = false;
            foreach (Talking talk in talks) said |= talk.A == g.Who;
            if (!said) talks.Add(new Talking { A = g.Who, B = g.Who, What = TavernTalk.AskedAloud[(int)(st.You.SeatFor * 7) % TavernTalk.AskedAloud.Length], Since = placeNow });
        }
        Whispers(session, st);
        if (placeNow < talksNext || talks.Count >= MostTalks || session.Dare.State != null) return;
        talksNext = placeNow + 0.4 + 0.5 * talkChance.Next();
        Begins(session, st);
    }

    // Any two who could, by lot; and then what they say.
    void Begins(GameSession session, TavernState st)
    {
        Guest? one = null, other = null;
        int n = 0;
        for (int i = 0; i < st.People.Count; i++)
            for (int j = i + 1; j < st.People.Count; j++)
            {
                Guest a = st.People[i], b = st.People[j];
                if (Talks(a, b) && talkChance.Below(++n) == 0) (one, other) = (a, b);
            }
        if (one == null || other == null) return;
        double hour = session.Tavern.Hour;
        bool outside = AmberhollowPlan.Spots[one.Spot].Kind >= TavernSpotKind.TreeBench;
        TavernExchange? what = null;
        double sum = 0;
        bool turned = false;
        foreach (TavernExchange e in TavernTalk.Among)
            for (int k = 0; k < 2; k++)
            {
                (Folk a, Folk b) = k == 0 ? (one.Who, other.Who) : (other.Who, one.Who);
                if (e.A != Folk.None && e.A != a || e.B != Folk.None && e.B != b || hour < e.From || hour >= e.Until || e.Music == 1 && !st.Plays || e.Music == 2 && st.Plays || e.Where == 1 && !outside || e.Where == 2 && outside || saidLately.Contains(e)) continue;
                double much = e.B != Folk.None ? 12 : e.A != Folk.None ? 4 : 0.7;
                sum += much;
                if (talkChance.Next() * sum < much) (what, turned) = (e, k == 1);
            }
        if (what == null) return;
        saidLately.Enqueue(what);
        if (saidLately.Count > 44) saidLately.Dequeue();
        talks.Add(new Talking { A = turned ? other.Who : one.Who, B = turned ? one.Who : other.Who, What = what, Since = placeNow });
    }

    // Whether two could fall to talking now: they are together, awake, near enough to be read, and nobody else is talking close by.
    bool Talks(Guest a, Guest b)
    {
        if (!a.There || !b.There || a.Spot < 0 || b.Spot < 0 || a.Who == Folk.Stranger || b.Who == Folk.Stranger || placeNow < quietUntil[(int)a.Who] || placeNow < quietUntil[(int)b.Who] || a.For < 1.5 || b.For < 1.5) return false;
        TavernSpot at = AmberhollowPlan.Spots[a.Spot], bt = AmberhollowPlan.Spots[b.Spot];
        if (at.Kind == TavernSpotKind.Bed || bt.Kind == TavernSpotKind.Bed || at.Kind == TavernSpotKind.Bard || bt.Kind == TavernSpotKind.Bard) return false;
        double dx = Math.Abs(a.X - b.X), dy = Math.Abs(a.Y - b.Y);
        if (dx + dy > (at.Group.Length > 0 && at.Group == bt.Group ? 104 : 46)) return false;
        double mx = (a.X + b.X) / 2, my = (a.Y + b.Y) / 2;
        if (Math.Abs(mx - placeX) > ReadAcross || my - placeY > ReadDown || placeY - my > ReadUp) return false;
        foreach (Talking talk in talks)
        {
            if (talk.A == a.Who || talk.B == a.Who || talk.A == b.Who || talk.B == b.Who) return false;
            if (folkAt[(int)talk.A] is var (x, y) && Math.Abs(x - mx) < TalksApart * 1.35 && Math.Abs(y - my) < TalksApart * 0.7) return false;
        }
        return true;
    }

    // Where each of them was drawn last, and how high they are.
    readonly (double X, double Y)[] folkAt = new (double, double)[Enum.GetValues<Folk>().Length];

    // Whoever talks with the player: they turn to them if they stand, and move their mouth as the letters come in the window (Ui/TalkView.cs).
    void Answers(TavernState st, Guest g, bool sits, ref FolkAct act, ref SpotWay way)
    {
        string says = st.You.Says;
        char mark = says.Length > 0 ? says[0] : ' ';
        int letter = (int)(st.You.TalksFor / Ui.TalkView.Letter) + (mark is '~' or '*' or '!' ? 1 : 0);
        bool talks = letter < says.Length, open = talks && Vowel(says[letter]);
        act = (mark == '~' && !talks && st.You.TalksFor % 0.3 < 0.15 ? FolkAct.Laugh : open ? says.Length % 3 == 0 ? FolkAct.Say : FolkAct.Tell : talks && says.Length % 3 != 0 ? FolkAct.Point : mark is '~' or '*' ? FolkAct.Glad : FolkAct.Stand).Seated(sits);
        if (sits) return;
        double dx = placeX - g.X, dy = placeY - g.Y;
        way = Math.Abs(dx) > Math.Abs(dy) * 0.8 ? dx < 0 ? SpotWay.West : SpotWay.East : dy < 0 ? SpotWay.North : SpotWay.South;
    }

    // Whether somebody talks or is talked to, and what they are seen doing for it. False: nothing of the kind.
    bool Speaks(Guest g, FolkPictures own, in TavernSpot spot, ref FolkAct act, ref SpotWay way)
    {
        foreach (Talking talk in talks)
        {
            if (talk.A != g.Who && talk.B != g.Who) continue;
            double t = placeNow - talk.Since;
            string words = talk.What.Says(talk.Line);
            if (talk.Speaks == g.Who)
            {
                int letter = (int)(t / 0.06);
                bool open = letter < words.Length && Vowel(words[letter]);
                bool shows = (words.Length + talk.Line + (int)g.Who) % 3 != 0 && t > 0.25;
                act = shows ? open ? FolkAct.Tell : FolkAct.Point : open ? FolkAct.Say : FolkAct.Stand;
            }
            else
            {
                // How they took what was said just now, or what is being said.
                char mark = talk.Line > 0 && t < 1.1 ? ' ' : talk.What.Mark(talk.Line);
                double late = t - words.Length * 0.052 * 0.7;
                act = mark == '~' && late > 0 ? (int)(placeNow * 6) % 2 == 0 ? FolkAct.Laugh : FolkAct.Glad : mark == '*' && late > 0 ? FolkAct.Glad : FolkAct.Stand;
            }
            act = act.Seated(spot.Sits);
            // Whoever stands turns to the other.
            if (!spot.Sits && folkAt[(int)(talk.A == g.Who ? talk.B : talk.A)] is var (x, y) && x + y > 0) way = Math.Abs(x - g.X) > Math.Abs(y - g.Y) * 0.6 ? x < g.X ? SpotWay.West : SpotWay.East : y < g.Y ? SpotWay.North : SpotWay.South;
            return true;
        }
        return false;
    }

    /// <summary>What is to be heard of the people this frame, for whoever plays sounds: which sound, from where in the world, how loud, how high a voice.</summary>
    public readonly List<(string Name, double X, double Y, double Loudness, double Rate)> Said = [];

    double murmursNext;

    // Their voices: a syllable where a word of the line begins a vowel, laughter where it is laughed at; and under it the room, the fuller the louder.
    void Voices(GameSession session, TavernState st)
    {
        // Whoever talks with the player is heard as the letters come: a syllable to every other vowel, for they come fast.
        if (st.You is { With: not Folk.None } you)
        {
            int to = (int)(you.TalksFor / Ui.TalkView.Letter), from = you.TalksFor < placePassed ? -1 : (int)((you.TalksFor - placePassed) / Ui.TalkView.Letter);
            (double x, double y) = folkAt[(int)you.With];
            for (int k = Math.Max(1, from + 1); k <= to && k < you.Says.Length; k++)
                if (Vowel(you.Says[k]) && !Vowel(you.Says[k - 1]) && k % 5 != 0) Said.Add((Cues.TavernVoice, placeLeft + x, placeTop + y, 0.62, Folks.Of(you.With).Voice));
        }
        // And a round is cheered by everybody.
        if (st.You.CheersFor > Tavern.CheersLast - 1.1 && (int)((st.You.CheersFor + placePassed) * 6) != (int)(st.You.CheersFor * 6))
            foreach (Guest g in st.People)
                if (g.There && g.Who != Folk.Stranger && talkChance.Below(3) == 0) Said.Add((talkChance.Below(4) == 0 ? Cues.TavernLaugh : Cues.TavernVoice, placeLeft + g.X, placeTop + g.Y, 0.6, Folks.Of(g.Who).Voice * 1.12));
        foreach (Talking talk in talks)
        {
            string words = talk.What.Says(talk.Line);
            double t = placeNow - talk.Since, was = t - placePassed;
            int now = (int)(t / 0.06), before = was < 0 ? -1 : (int)(was / 0.06);
            (double x, double y) = folkAt[(int)talk.Speaks];
            for (int k = Math.Max(0, before + 1); k <= now && k < words.Length; k++)
                if (Vowel(words[k]) && (k == 0 || !Vowel(words[k - 1]))) Said.Add((Cues.TavernVoice, placeLeft + x, placeTop + y, 0.5, Folks.Of(talk.Speaks).Voice));
            double laughs = words.Length * 0.052 * 0.75;
            if (talk.What.Mark(talk.Line) == '~' && was < laughs && t >= laughs) Said.Add((Cues.TavernLaugh, placeLeft + folkAt[(int)talk.Hears].X, placeTop + folkAt[(int)talk.Hears].Y, 0.55, Folks.Of(talk.Hears).Voice));
        }
        if (placeNow < murmursNext && murmursNext < placeNow + 5) return;
        murmursNext = placeNow + 0.95 + 0.4 * talkChance.Next();
        int many = 0;
        double mx = 0, my = 0;
        (int x0, int y0, int x1, int y1) = AmberhollowPlan.Hall;
        foreach (Guest g in st.People)
            if (g.There && g.Who != Folk.Stranger && g.X >= x0 * 16 && g.X < (x1 + 1) * 16 && g.Y >= y0 * 16 && g.Y < (y1 + 1) * 16) (many, mx, my) = (many + 1, mx + g.X, my + g.Y);
        if (many >= 4 && session.Dare.State == null) Said.Add((Cues.TavernMurmur, placeLeft + mx / many + 60 * (talkChance.Next() - 0.5), placeTop + my / many, Math.Min(1, (many - 2) / 12.0), 1));
    }

    static bool Vowel(char letter) => letter is 'a' or 'e' or 'i' or 'o' or 'u' or 'y' or 'A' or 'E' or 'I' or 'O' or 'U' or 'Y';

    // The bubbles, over everything. Each is put, as its words begin, where it hides the fewest faces and no other's words, and stays there; the player is seen through one they walk under, and so is the Stranger while he is up: nothing that matters in a fight is ever hidden by a joke.
    void AddBubbles(GameSession session, TavernState st)
    {
        if (art.Letters is not { } letters) return;
        if (session.Dare.State is { } fight) him = new Rect(fight.Him.Body.X - placeLeft - 24, fight.Him.Body.Y - placeTop - 46, 48, 48);
        else him = default;
        foreach (Talking talk in talks)
        {
            double t = placeNow - talk.Since, left = TavernTalk.Lasts(talk.What.Says(talk.Line)) - t;
            (double x, double y) = folkAt[(int)talk.Speaks];
            y -= Math.Min(art.Folk.Of(talk.Speaks).Top, 40) + 2;
            string words = talk.What.Says(talk.Line);
            bool loud = talk.What.Mark(talk.Line) == '!';
            if (talk.Placed != talk.Line) Place(st, talk, letters, words, loud, x, y);
            Picture bubble = art.Bubble.Of(letters, words, loud, talk.Leans);
            double at = Math.Round(x) - bubble.OriginX, up = Math.Round(y - talk.Lift + 3 * Math.Pow(Math.Clamp(1 - t / 0.12, 0, 1), 2)) - bubble.OriginY;
            bool under = placeX + 9 > at && placeX - 9 < at + bubble.Width && placeY + 4 > up && placeY - 32 < up + bubble.Height;
            under |= him.W > 0 && Shared(new Rect(at, up, bubble.Width, bubble.Height), him) > 0;
            talk.Shown = Math.Clamp(talk.Shown + (under ? -0.07 : 0.07), 0.3, 1);
            wordsAt.Add(new Rect(at, up, bubble.Width, bubble.Height));
            Marks.Add(new Mark { Picture = bubble.Colour, X = placeLeft + at, Y = placeTop + up, Strength = Math.Clamp(Math.Min(t / 0.08, left / 0.12), 0, 1) * talk.Shown, Words = true });
        }
        AddSigns(session, st);
    }

    // Whoever has something to ask, or waits for what the player has done, has it over their head while they say nothing (decision 0156): it hops a little, each in a time of its own.
    void AddSigns(GameSession session, TavernState st)
    {
        if (session.Dare.State != null) return;
        foreach (Guest g in st.People)
        {
            ErrandMark mark = session.Errands.MarkOf(g.Who);
            if (mark == ErrandMark.None || st.You.With == g.Who || g.Hide >= 0 || Far(g.X, g.Y)) continue;
            if (g.There && g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot].Kind is TavernSpotKind.Bed or TavernSpotKind.Straw) continue;
            bool speaks = false;
            foreach (Talking talk in talks) speaks |= talk.Speaks == g.Who;
            if (speaks) continue;
            Picture sign = art.Bubble.Sign(mark == ErrandMark.Takes);
            (double x, double y) = folkAt[(int)g.Who];
            double hop = Math.Pow(Math.Abs(Math.Sin(placeNow * 2.1 + (int)g.Who)), 2) * 3;
            double left = Math.Round(x) - sign.OriginX, foot = y - Math.Min(art.Folk.Of(g.Who).Top, 40) - 1;
            // The key over them keeps clear of all the way it hops.
            wordsAt.Add(new Rect(left, Math.Round(foot) - 3 - sign.OriginY, sign.Width, sign.Height + 3));
            Marks.Add(new Mark { Picture = sign.Colour, X = placeLeft + left, Y = placeTop + Math.Round(foot - hop) - sign.OriginY, Strength = 1, Words = true });
        }
    }

    void Place(TavernState st, Talking talk, Font letters, string words, bool loud, double x, double y)
    {
        // Best to the side the other is not on, so that it does not hide them.
        double other = folkAt[(int)talk.Hears].X - x, least = double.MaxValue;
        int best = Math.Abs(other) < 7 ? 0 : other > 0 ? -1 : 1;
        (talk.Placed, talk.Shown) = (talk.Line, 1);
        for (int leans = -1; leans <= 1; leans++)
        {
            Picture bubble = art.Bubble.Of(letters, words, loud, leans);
            for (int lift = 0; lift <= 24; lift += 6)
            {
                var box = new Rect(x - bubble.OriginX, y - lift - bubble.OriginY, bubble.Width, bubble.Height);
                double hides = lift * 1.5 + (leans == best ? 0 : leans == 0 ? 6 : 14) + 1.2 * Shared(box, new Rect(placeX - 9, placeY - 32, 18, 26)) + Shared(box, him);
                foreach (Guest g in st.People)
                    if (g.Who != talk.Speaks && folkAt[(int)g.Who] is var (gx, gy) && gx + gy > 0) hides += Shared(box, new Rect(gx - 8, gy - art.Folk.Of(g.Who).Top, 16, 20));
                foreach (Talking said in talks)
                    if (said != talk && said.Placed == said.Line) hides += 6 * Shared(box, said.Box);
                if (hides >= least) continue;
                (least, talk.Leans, talk.Lift, talk.Box) = (hides, leans, lift, box);
            }
        }
    }

    // Where the Stranger is while he is up, as large as he is with his wings half open.
    Rect him;

    // Where something is being read this frame, counted from the hollow's corner: the key over whoever is chosen goes above it, and hides no word.
    readonly List<Rect> wordsAt = [];
    double AboveWords(double x, double y, int wide, int high)
    {
        for (int again = 0; again < 3; again++)
            foreach (Rect words in wordsAt)
                if (Shared(new Rect(x, y - 1, wide, high + 2), words) > 0) y = words.Y - high - 1;
        return y;
    }

    static double Shared(Rect a, Rect b) => Math.Max(0, Math.Min(a.X + a.W, b.X + b.W) - Math.Max(a.X, b.X)) * Math.Max(0, Math.Min(a.Y + a.H, b.Y + b.H) - Math.Max(a.Y, b.Y));
}
