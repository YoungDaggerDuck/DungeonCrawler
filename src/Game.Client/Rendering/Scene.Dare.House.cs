// The house while the Stranger is up (decision 0149; Scene.Dare.cs is the fight; the owner: "Barkeeper hides behind bar - panic across the room!"): it falls silent as he looks up, stands with its mouth open, runs with both arms in the air, and then there are eyes under the tables, a candle over the edge of the bar, somebody in every corner with their hands
// before their face; and all of them give advice. Two finish their game. Where each is comes from the session (Game.Sim's Tavern.Panic.cs); what is called out is the client's own chance, as all their talk is.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // When somebody last whispered, one of the two last said something about their game, and somebody called from the kitchen; and what was called out lately, which nobody says again at once.
    double whispersNext, movesNext, kitchenNext;
    readonly string[] criedLately = new string[8];
    int cried;

    // Somebody who hides, or runs to it.
    void AddHiding(GameSession session, TavernState st, Guest g, FolkPictures own)
    {
        double now = placeNow + (int)g.Who * 2.37;
        TavernHide hide = TavernHides.All[g.Hide];
        if (!g.There)
        {
            // As fast as they can: two steps, both arms up.
            int step = (int)(g.Walked / 8.5) + (int)g.Who;
            Stands(own, g.Step == GuestStep.Settles && hide.Kind != TavernHideKind.Corner ? FolkAct.Cower : FolkAct.Flee + (step & 1), g.Way, g.X, g.Y - 2 * Math.Abs(Math.Sin(g.Walked / 8.5 * Math.PI)), g.Y, who: g.Who);
            return;
        }
        bool calm = !session.Dare.Scares, cheers = st.You.CheersFor > 0 && st.You.CheersFor < Tavern.CheersLast - (int)g.Who % 5 * 0.12;
        switch (hide.Kind)
        {
            case TavernHideKind.Under:
            {
                // Two eyes in the dark. They look about, and shut now and then.
                bool shut = now % 3.1 < 0.14 || now % 7.3 < 0.12;
                int looks = shut ? 3 : (int)(now / 1.3) % 5 is var at && at < 2 ? 1 : at < 4 ? 2 : 0;
                PixelCanvas eyes = art.Eyes(looks);
                Put(eyes, shut ? null : eyes, eyes.Width / 2, eyes.Height, hide.X, hide.Y, hide.Line + 0.4, 0.35, (int)g.Who);
                folkAt[(int)g.Who] = (hide.X, hide.Y + 18);
                return;
            }
            case TavernHideKind.Behind:
            {
                // Down behind the bar, so that only the top of them is over it; and up a little, now and then, to see. Whoever throws a mug is up for it.
                bool throws = session.Dare.State?.Mug is { } mug && mug.For < 0.35 && Math.Abs(mug.FromX - placeLeft - g.X) < 2;
                double peeks = throws || cheers ? 0 : now % 5.3 < 1.5 || calm ? 5 : 10;
                Stands(own, cheers ? (int)(now * 3) % 2 == 0 ? FolkAct.Flee : FolkAct.Flee1 : throws ? FolkAct.Flee : peeks < 10 ? Blinks(g.Who, FolkAct.Stand) : FolkAct.Cower, SpotWay.South, hide.X, hide.Y + peeks, hide.Line, false, g.Who);
                return;
            }
            default:
            {
                // In a corner: their hands before their face, and between two fingers a look at how it goes. They tremble.
                bool looks = calm || now % 6.1 < 1.7;
                SpotWay way = hide.Way;
                if (looks && session.Dare.State is { } fight) way = Faces(g.X, g.Y, fight.Him.Body.X - placeLeft, fight.Him.Body.Y - placeTop);
                FolkAct act = cheers ? (int)(now * 3) % 4 == 3 ? FolkAct.Laugh : FolkAct.Cheer : looks ? now % 6.1 < 0.9 && !calm ? FolkAct.Say : FolkAct.Stand : FolkAct.Cower;
                Stands(own, act, way, hide.X + (looks ? 0 : Math.Round(0.6 * Math.Sin(now * 34))), hide.Y, hide.Line, who: g.Who);
                return;
            }
        }
    }

    // The side from which one looks to a place.
    static SpotWay Faces(double x, double y, double toX, double toY) => Math.Abs(toX - x) > 0.9 * Math.Abs(toY - y) ? toX < x ? SpotWay.West : SpotWay.East : toY < y ? SpotWay.North : SpotWay.South;

    // Whether somebody stands and stares: as he looks up, and in the moment before the fright has reached them. Then this is what is seen of them.
    bool Gapes(GameSession session, Guest g, ref FolkAct act, ref SpotWay way, bool sits)
    {
        if (session.Dare.State is not { } fight || fight.Act is DareAct.Leaves or DareAct.Yields || g.Who == Folk.Stranger || Tavern.Unmoved(g) || !session.Tavern.InHall(placeLeft + g.X, placeTop + g.Y, 0)) return false;
        double t = fight.For + (int)g.Who * 0.07;
        if (fight.Act == DareAct.Stares && t < 0.9) return false;
        act = (fight.Act == DareAct.Stares ? Blinks(g.Who, FolkAct.Stand) : FolkAct.Say).Seated(sits);
        if (!sits) way = Faces(g.X, g.Y, fight.Him.Body.X - placeLeft, fight.Him.Body.Y - placeTop);
        return true;
    }

    // ---- what is called out ----

    // Something has happened: somebody, or several of them, have something to say about it.
    void Cries(GameSession session, DareMoment moment, double x, double y)
    {
        if (session.Tavern.State is not { } st) return;
        switch (moment)
        {
            case DareMoment.Looks:
                talks.Clear();
                break;
            case DareMoment.Decides: Cry(session, st, TavernTalk.Uneasy, 1); break;
            case DareMoment.Rises:
                talks.Clear();
                Cry(session, st, TavernTalk.Alarm, 4);
                Array.Clear(advised);
                (whispersNext, movesNext, kitchenNext) = (placeNow + 6, placeNow + 3.5, placeNow + 5 + 4 * talkChance.Next());
                break;
            case DareMoment.Calls when talkChance.Below(3) == 0: Cry(session, st, TavernTalk.Feathers, 1); break;
            case DareMoment.Looses when session.Dare.State is { Part: 0, Turn: < 3 }: Cry(session, st, TavernTalk.Feathers, 1); break;
            case DareMoment.Drops:
                talks.Clear();
                Cry(session, st, TavernTalk.Down, 2);
                break;
            case DareMoment.Caws when session.Dare.State is { For: < 3.2 }: Cry(session, st, TavernTalk.Birds, 1); break;
            case DareMoment.Scatters when talkChance.Below(2) == 0: Cry(session, st, TavernTalk.Wrong, 1); break;
            case DareMoment.Strikes when talkChance.Below(2) == 0: Cry(session, st, TavernTalk.Ouch, 1); break;
            case DareMoment.Throws:
                foreach (Guest g in st.People)
                    if (Math.Abs(placeLeft + g.X - x) < 2 && Math.Abs(placeTop + g.Y - y) < 2) Cries(g.Who, One(TavernTalk.Catch));
                break;
            case DareMoment.Falters:
                talks.Clear();
                Cry(session, st, TavernTalk.Over, 2);
                break;
            case DareMoment.Darkens:
                talks.Clear();
                Cry(session, st, TavernTalk.Dark, 1);
                break;
            case DareMoment.Crowned:
                talks.Clear();
                Cry(session, st, TavernTalk.More, 2);
                Array.Clear(advised);
                break;
            case DareMoment.Abreast: Advise(session, st, 0, TavernTalk.Abreast); break;
            case DareMoment.Sinks: Advise(session, st, 1, TavernTalk.Sinks); break;
            case DareMoment.Winds: Advise(session, st, 2, TavernTalk.Winds); break;
            case DareMoment.Reels: Advise(session, st, 8, TavernTalk.Reels); break;
            case DareMoment.Writes: Advise(session, st, 3, TavernTalk.Writes); break;
            case DareMoment.Soars: Advise(session, st, 4, TavernTalk.Soars); break;
            case DareMoment.Showers: Advise(session, st, 5, TavernTalk.Showers); break;
            case DareMoment.Plunges: Advise(session, st, 6, TavernTalk.Falls); break;
            case DareMoment.Splits: Advise(session, st, 7, TavernTalk.Three); break;
            case DareMoment.Won: talks.Clear(); wonAt = placeNow; break;
            case DareMoment.Lost: Cry(session, st, TavernTalk.Lost, 1); break;
        }
    }

    double wonAt = double.NegativeInfinity;

    // How often somebody has said what to do about each of his tricks: twice, and then they must know.
    readonly int[] advised = new int[9];

    void Advise(GameSession session, TavernState st, int about, string[] lines)
    {
        // One thing at a time: who is told three things at once hears none of them. What is not said now is said the next time.
        int loud = 0;
        foreach (Talking talk in talks) loud += talk.What.Mark(talk.Line) == '!' ? 1 : 0;
        if (loud < 2 && advised[about] < 2)
        {
            advised[about]++;
            Cry(session, st, lines, 1);
        }
    }

    // In between: whispers from under the tables, a word about a game, and at the end of it all of them at once.
    void Whispers(GameSession session, TavernState st)
    {
        if (wonAt > 0 && placeNow - wonAt > 1.75)
        {
            wonAt = double.NegativeInfinity;
            Cry(session, st, TavernTalk.Won, 3);
        }
        if (!session.Dare.Scares) return;
        if (placeNow > whispersNext)
        {
            whispersNext = placeNow + 4.5 + 3 * talkChance.Next();
            bool under = talkChance.Below(2) == 0;
            if (talks.Count < 2) Cry(session, st, under ? TavernTalk.Under : TavernTalk.Hidden_, 1, under);
        }
        if (placeNow > kitchenNext)
        {
            kitchenNext = placeNow + 14 + 8 * talkChance.Next();
            foreach (Guest g in st.People)
                if (g.Who == Folk.Berit && g.There && Heard(g)) Cries(g.Who, One(TavernTalk.Kitchen));
        }
        if (placeNow > movesNext)
        {
            movesNext = placeNow + 9 + 4 * talkChance.Next();
            foreach (Guest g in st.People)
                if (Tavern.Unmoved(g) && g.Who != Folk.Jonas && Heard(g) && talkChance.Below(2) == 0)
                {
                    Cries(g.Who, One(TavernTalk.Unmoved));
                    break;
                }
        }
    }

    // One of them, any that has not been called out lately, else the one that was longest ago: so no two ever call the same at once.
    string One(string[] of)
    {
        int from = talkChance.Below(of.Length), longest = -1;
        string best = of[from];
        for (int k = 0; k < of.Length; k++)
        {
            string line = of[(from + k) % of.Length];
            int ago = 0;
            while (ago < criedLately.Length && criedLately[(cried - 1 - ago + 8 * criedLately.Length) % criedLately.Length] != line) ago++;
            if (ago > longest) (longest, best) = (ago, line);
        }
        return best;
    }

    // Whether somebody is where a bubble over their head can be read: not so far up that it would be cut off.
    bool Heard(Guest g) => Math.Abs(g.X - placeX) <= ReadAcross && g.Y - placeY <= ReadDown && placeY - g.Y <= ReadUp;

    // So many of them (of those under the tables alone, or of the others alone, if that is asked), whoever is in sight and not too close to another who speaks.
    void Cry(GameSession session, TavernState st, string[] lines, int many, bool? under = null)
    {
        for (int k = 0; k < many; k++)
        {
            Folk who = Folk.None;
            int n = 0;
            foreach (Guest g in st.People)
            {
                if (under is { } below && (g.Hide < 0 || !g.There || TavernHides.All[g.Hide].Kind == TavernHideKind.Under != below)) continue;
                if (g.Who == Folk.Stranger || Tavern.Unmoved(g) || !Heard(g) || !session.Tavern.InHall(placeLeft + g.X, placeTop + g.Y, 30)) continue;
                bool near = false;
                foreach (Talking talk in talks) near |= talk.A == g.Who || Math.Abs(folkAt[(int)talk.A].X - g.X) < 70 && Math.Abs(folkAt[(int)talk.A].Y - g.Y) < 26;
                if (!near && talkChance.Below(++n) == 0) who = g.Who;
            }
            if (who != Folk.None) Cries(who, One(lines));
        }
    }

    void Cries(Folk who, string line)
    {
        criedLately[cried] = line;
        cried = (cried + 1) % criedLately.Length;
        talks.Add(new Talking { A = who, B = who, What = new TavernExchange(Folk.None, Folk.None, [line]), Since = placeNow, Cried = true });
    }
}
