// Draws the window for talking with somebody of the tavern (Layout.Talk.cs places it, Interface.Talk.cs works it; decision 0145), as the owner saw it on 24 December 2026: their portrait on a small warm stage, leaning out over the window, moving their mouth as the words come, a letter at a
// time; who they are, what they do, and for how many nights they stay; what they say; and what one can answer, each with a small picture before it and, if it costs something, its price behind.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed class TalkView
{
    /// <summary>How long a letter takes to come, in seconds; somebody talking opens their mouth on the vowels, by the same.</summary>
    public const double Letter = 0.033;

    static readonly Rgba stage = Rgba.Hex("#4a3038"), warmth = new(255, 160, 96, 20), stageRim = Palette.Stone[1], stageLight = Palette.Stone[3];

    /// <summary>What is said without the sign of how (TavernExchange.Mark).</summary>
    public string Plain(string says) => says.Length > 0 && says[0] is '~' or '*' or '!' ? kept.TryGetValue(says, out string? words) ? words : kept[says] = says[1..] : says;
    readonly Dictionary<string, string> kept = [];
    readonly List<double> pens = [];

    public void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Tavern tavern, int coins, double letters, double clock, int focus, bool lit)
    {
        if (tavern.State is not { } st || st.You.With == Folk.None) return;
        int s = layout.Scale;
        Rect panel = layout.TalkPanel;
        BagView.Panel(painter, panel, s);
        string says = st.You.Says;
        Stage(painter, layout.TalkFace, s);
        Portrait(painter, art, layout.TalkFace, st.You.With, Mood(says, letters, clock, st.You.With), s);
        Name(painter, lettering, art, layout.TalkName, tavern, st, st.You.With, s);
        Words(painter, lettering, layout.TalkWords, says, letters, s);

        IReadOnlyList<TavernChoice> choices = tavern.Choices;
        for (int i = 0; i < choices.Count && i < layout.TalkChoices.Length; i++) Choice(painter, lettering, art, layout.TalkChoices[i], choices[i], s, lit && i == focus);
        // Of what is on the slate, what it is good for.
        if (lit && focus < choices.Count && choices[focus].Answer == TavernAnswer.Dish && TavernDish.Of((TavernServed)choices[focus].Index, tavern.Soup) is { } dish)
        {
            Rect at = layout.TalkWords;
            IReadOnlyList<(string Text, double Width)> good = lettering.Wrap(dish.Says, at.W, s);
            for (int k = 0; k < good.Count; k++) lettering.Write(painter, good[k].Text, at.X, at.Bottom - ((good.Count - 1 - k) * Layout.Line + 2) * s, s, InterfaceArt.Answer);
        }
        // For what somebody asks for, what they give, once all of it is told.
        if (tavern.Offered is { } offer && letters >= Plain(says).Length) Gives(painter, lettering, art, layout, offer, s);
        // What they have to pay with, where something costs.
        bool costs = false;
        for (int i = 0; i < choices.Count; i++) costs |= choices[i].Price > 0;
        if (costs) Purse(painter, lettering, art, panel.Right - 5 * s, panel.Y - 4 * s, coins, s);
    }

    // What is given for an errand, in a row at the foot of the words: the coins, and each thing by its picture.
    static void Gives(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Errand offer, int s)
    {
        if (offer.Coins == 0 && offer.Gives.Length == 0) return;
        Rect at = layout.TalkWords;
        double x = at.X, foot = at.Bottom - 2 * s;
        lettering.Write(painter, "For it", x, foot, s, InterfaceArt.Answer);
        x += lettering.Measure("For it", s) + 5 * s;
        if (offer.Coins > 0)
        {
            Icon(painter, art, TalkIcon.Coin, x, foot - 8 * s, s);
            string many = Figures.Of(offer.Coins);
            lettering.Write(painter, many, x + 10 * s, foot, s, InterfaceArt.Gain);
            x += lettering.Measure(many, s) + 16 * s;
        }
        foreach ((string item, int count) in offer.Gives)
        {
            SlotView.Icon(painter, art, layout, Items.Named(item)!.Id, new Rect(x - 2 * s, foot - 14 * s, 20 * s, 20 * s));
            if (count > 1) lettering.Write(painter, Figures.Of(count), x + 14 * s, foot + 2 * s, s, InterfaceArt.Letters);
            x += 21 * s;
        }
    }

    /// <summary>Who it is: their name, what they do, and for how many nights they stay.</summary>
    public void Name(IPainter painter, Lettering lettering, ArtLibrary art, Rect name, Tavern tavern, TavernState st, Folk of, int s)
    {
        FolkKind who = Folks.Of(of);
        double x = name.X, baseline = name.Bottom - 2 * s;
        lettering.Write(painter, who.Name, x, baseline, s, InterfaceArt.Gain);
        x += lettering.Measure(who.Name, s) + 5 * s;
        lettering.Write(painter, who.Does, x, baseline, s, InterfaceArt.Dim);
        x += lettering.Measure(who.Does, s) + 6 * s;
        if (Stays(tavern, st, of) is { Length: > 0 } nights && x + (8 + 2) * s + lettering.Measure(nights, s) <= name.Right)
        {
            Icon(painter, art, TalkIcon.Moon, x, baseline - 6 * s, s);
            lettering.Write(painter, nights, x + 8 * s, baseline, s, InterfaceArt.Dim);
        }

    }

    /// <summary>What is said, as far as its letters have come: broken as the whole of it will be, so that no word jumps.</summary>
    public void Words(IPainter painter, Lettering lettering, Rect at, string says, double letters, int s)
    {
        string words = Plain(says);
        bool whole = letters >= words.Length;
        int left = whole ? int.MaxValue : (int)letters;
        IReadOnlyList<(string Text, double Width)> lines = lettering.Wrap(words, at.W, s);
        for (int k = 0; k < lines.Count && left > 0; k++)
        {
            string line = lines[k].Text;
            double foot = at.Y + ((k + 1) * Layout.Line - 1) * s;
            if (left >= line.Length) lettering.Write(painter, line, at.X, foot, s, InterfaceArt.Letters);
            else
            {
                // The line it will be, as far as its letters have come.
                lettering.Pens(line, s, pens);
                painter.Save();
                painter.ClipRect(at.X - s, foot - Layout.Line * s, pens[left] + s, (Layout.Line + 4) * s);
                lettering.Write(painter, line, at.X, foot, s, InterfaceArt.Letters);
                painter.Restore();
            }
            left -= Math.Min(left, line.Length + 1);
        }
    }

    /// <summary>A coin and how many of them, its right end and its foot at a place.</summary>
    public static void Purse(IPainter painter, Lettering lettering, ArtLibrary art, double right, double baseline, int coins, int s)
    {
        string many = Figures.Of(coins);
        double wide = lettering.Measure(many, s);
        lettering.Write(painter, many, right - wide, baseline, s, InterfaceArt.Gain);
        Icon(painter, art, TalkIcon.Coin, right - wide - 11 * s, baseline - 8 * s, s);
    }

    static void Choice(IPainter painter, Lettering lettering, ArtLibrary art, Rect at, in TavernChoice choice, int s, bool lit)
    {
        painter.FillRect(at.X, at.Y, at.W, at.H, lit ? InterfaceArt.ButtonHover : InterfaceArt.ButtonFace);
        painter.FillRect(at.X, at.Y, at.W, s, lit ? Palette.Stone[4] : InterfaceArt.PanelLight);
        painter.FillRect(at.X, at.Y, s, at.H, lit ? Palette.Stone[4] : InterfaceArt.PanelLight);
        painter.FillRect(at.X, at.Bottom - s, at.W, s, Palette.Stone[0]);
        painter.FillRect(at.Right - s, at.Y, s, at.H, Palette.Stone[0]);
        PixelCanvas icon = art.Talk(IconOf(choice));
        Icon(painter, art, IconOf(choice), at.X + 3 * s, at.Y + Math.Floor((11 - icon.Height) / 2.0) * s, s, choice.Can ? 1 : 0.4);
        Rgba colour = !choice.Can ? Palette.Stone[3] : lit ? InterfaceArt.Letters : Palette.Stone[5];
        lettering.Write(painter, choice.Words, at.X + 16 * s, at.Bottom - 3 * s, s, colour);
        if (choice.Price <= 0) return;
        string price = Figures.Of(choice.Price);
        double wide = lettering.Measure(price, s);
        lettering.Write(painter, price, at.Right - 4 * s - wide, at.Bottom - 3 * s, s, choice.Can ? InterfaceArt.Gain : InterfaceArt.Warning);
        Icon(painter, art, TalkIcon.Coin, at.Right - 15 * s - wide, at.Y + s, s, choice.Can ? 1 : 0.4);
    }

    static TalkIcon IconOf(in TavernChoice choice) => choice.Answer switch
    {
        TavernAnswer.Dish => (TavernServed)choice.Index switch { TavernServed.Tea => TalkIcon.Cup, TavernServed.Stew => TalkIcon.Bowl, TavernServed.Pie => TalkIcon.Slice, _ => TalkIcon.Mug },
        TavernAnswer.Menu => TalkIcon.Mug,
        TavernAnswer.Room => TalkIcon.Bed,
        TavernAnswer.Round => TalkIcon.Cheers,
        TavernAnswer.Trade => TalkIcon.Coin,
        TavernAnswer.Hire or TavernAnswer.Days => TalkIcon.Sword,
        TavernAnswer.Part => TalkIcon.Heart,
        TavernAnswer.Deliver or TavernAnswer.Hand or TavernAnswer.Yes => TalkIcon.Note,
        TavernAnswer.Errand or TavernAnswer.About => TalkIcon.Errand,
        TavernAnswer.Later => TalkIcon.Back,
        TavernAnswer.Play or TavernAnswer.Throw => TalkIcon.Die,
        TavernAnswer.Keep => TalkIcon.Pegs,
        TavernAnswer.Stake => choice.Price > 0 ? TalkIcon.Coin : TalkIcon.Die,
        TavernAnswer.Back => TalkIcon.Back,
        TavernAnswer.Bye => TalkIcon.Door,
        _ => TalkIcon.Say,
    };

    /// <summary>One of the small pictures, its upper left corner at a place of the window.</summary>
    public static void Icon(IPainter painter, ArtLibrary art, TalkIcon which, double x, double y, int s, double strength = 1)
    {
        PixelCanvas icon = art.Talk(which);
        painter.Alpha = strength;
        painter.DrawImage(icon, Math.Round(x / s) * s, Math.Round(y / s) * s, icon.Width * s, icon.Height * s);
        painter.Alpha = 1;
    }

    /// <summary>The small stage a portrait stands on: warm behind them, darker to its corners.</summary>
    public static void Stage(IPainter painter, Rect at, int s) => Stage(painter, at, s, stage, warmth);

    /// <summary>The same, of another colour and another light.</summary>
    public static void Stage(IPainter painter, Rect at, int s, Rgba stage, Rgba warm)
    {
        painter.FillRect(at.X, at.Y, at.W, at.H, stage);
        // Five rounds of light, one in the other, a line at a time.
        int wide = (int)(at.W / s), high = (int)(at.H / s);
        double mx = wide * 0.38, my = high * 0.44, reach = 0.78 * wide;
        for (int ring = 1; ring <= 5; ring++)
        {
            double r = reach * (1 - ring / 5.0);
            if (r <= 0) break;
            for (int y = 1; y < high - 1; y++)
            {
                double dy = (y + 0.5 - my) * 1.1;
                if (Math.Abs(dy) >= r) continue;
                double half = Math.Sqrt(r * r - dy * dy);
                int x0 = Math.Max(1, (int)Math.Round(mx - half)), x1 = Math.Min(wide - 1, (int)Math.Round(mx + half));
                if (x1 > x0) painter.FillRect(at.X + x0 * s, at.Y + y * s, (x1 - x0) * s, s, warm);
            }
        }
        painter.FillRect(at.X, at.Y, at.W, s, stageRim);
        painter.FillRect(at.X, at.Y, s, at.H, stageRim);
        painter.FillRect(at.X, at.Bottom - s, at.W, s, stageLight);
        painter.FillRect(at.Right - s, at.Y, s, at.H, stageLight);
    }

    /// <summary>Somebody's portrait on a stage: cut at its foot and its right side, leaning out over its top, though never further than so many art pixels: then more of its foot is cut.</summary>
    public static void Portrait(IPainter painter, ArtLibrary art, Rect at, Folk who, FaceMood mood, int s, int lean = 99)
    {
        FacePictures face = art.Face(who);
        PixelCanvas picture = face.Of(mood);
        double x = at.X + Math.Round((at.W / s - FaceDrawings.Wide) / 2 + face.Left) * s, y = Math.Max(at.Y - lean * s, at.Bottom - s - (FaceDrawings.High - face.Top) * s);
        // What of it would stand over the stage's sides is left out.
        int from = (int)Math.Max(0, Math.Ceiling((at.X + s - x) / s)), to = (int)Math.Min(picture.Width, Math.Floor((at.Right - s - x) / s)), rows = (int)Math.Min(picture.Height, (at.Bottom - s - y) / s);
        if (to > from) painter.DrawImage(picture, from, 0, to - from, rows, x + from * s, y, (to - from) * s, rows * s);
    }

    /// <summary>How somebody looks while they say something, and after: as it is meant; their mouth goes with the letters, and they shut their eyes now and then.</summary>
    public FaceMood Mood(string says, double letters, double clock, Folk who)
    {
        string words = Plain(says);
        char mark = says.Length > 0 ? says[0] : ' ';
        bool talks = letters < words.Length, open = talks && Vowel(words[(int)letters]);
        bool shut = (clock + (int)who * 0.7) % 3.7 < 0.13;
        return mark switch
        {
            '~' => talks ? open ? FaceMood.Laughs : FaceMood.Glad : (letters - words.Length) * Letter < 1.4 ? (int)(clock * 7) % 2 == 0 ? FaceMood.Laughs : FaceMood.Glad : FaceMood.Glad,
            '*' => open ? FaceMood.Laughs : FaceMood.Glad,
            '!' => open ? FaceMood.Startled : shut ? FaceMood.Shut : FaceMood.Plain,
            _ => open ? FaceMood.Says : shut ? FaceMood.Shut : FaceMood.Plain,
        };
    }

    /// <summary>True for a letter the mouth opens at.</summary>
    public static bool Vowel(char letter) => letter is 'a' or 'e' or 'i' or 'o' or 'u' or 'y' or 'A' or 'E' or 'I' or 'O' or 'U' or 'Y';

    // For how many more nights somebody stays who travels; of whoever walks with the player the panel under the hearts says it (FriendView.cs).
    static string Stays(Tavern tavern, TavernState st, Folk who)
    {
        if (tavern.Walks(who) || Folks.Of(who).Sort != FolkSort.Traveller || Tavern.Bed(st, who) is not { } stay) return "";
        int nights = Math.Clamp((int)Math.Floor(stay.Until / 24) - (tavern.DayNo - 1), 0, nightsLeft.Length - 1);
        return nightsLeft[nights];
    }

    static readonly string[] nightsLeft = ["leaves today", "1 more night", "2 more nights", "3 more nights", "4 more nights", "5 more nights"];
}
