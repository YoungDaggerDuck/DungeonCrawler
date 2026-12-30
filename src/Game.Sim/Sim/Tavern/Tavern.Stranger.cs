// The Stranger at his table (Tavern.cs is the hub; decision 0149; the owner, 24 December 2026: he "should just sit alone at a table not talking or doing anything really!"). Nobody sees him come and nobody sees him go: he is there when one looks again. Whoever sits down across from him has a fight on their hands (Sim/Dare).
// Beaten, he sits there for the rest of that evening, and for the first time there is somebody he will talk to: he gives them his cloak, and each time he is back he has one sentence for them about a place in the world that they would not have found so soon.
//
// Whoever he beats is carried upstairs, and it is an hour later.

using Engine;
using Game.Content;
using Game.Gen;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>His place in AmberhollowPlan.Spots, and that of the chair across from him.</summary>
    public static readonly int HisSeat = First(TavernSpotKind.Alone), DareSeat = First(TavernSpotKind.Dare);

    /// <summary>The hour of the morning he goes at after a fight he has lost; and after how many hours more he is back.</summary>
    public const double GoesAt = 4, BackAfter = 62;

    /// <summary>What he leaves on the table for the glasses, in coins, and how much more for each time before, up to five.</summary>
    public const int ForTheGlasses = 18, MoreEachTime = 4;

    /// <summary>True for the rest of an evening on which he was beaten: the chair across from him is a chair like any other.</summary>
    public bool Calm() => State is { } st && Hours < st.StrangerStays;

    /// <summary>True while the player sits across from him, and he has not had enough of it already.</summary>
    internal bool Faces(TavernState st) => st.You.Seat == DareSeat && Settled(st) && !Calm() && Find(Folk.Stranger) is { There: true };

    // He gets up: he is no guest any more until he sits again.
    internal void LeavesHisTable(TavernState st) => st.People.RemoveAll(static g => g.Who == Folk.Stranger);

    // Off the chair with whoever sits there, back to where they came from and on across the floor.
    internal void ThrowOff(TavernState st)
    {
        TavernVisit you = st.You;
        if (you.Seat < 0) return;
        Player player = s.Player;
        double x = you.FromX, y = you.FromY;
        Empty(you);
        if (Talking) Part(st);
        player.StandAt(x, y);
        (player.Body.VX, player.Body.VY) = (330, 60);
        s.Sounds.At(Cues.GetsUp, x, y);
    }

    // And here he sits again, as if nothing had been. If he was beaten, he pays, and he will have had enough for some days.
    internal void SitsAgain(TavernState st, bool beaten)
    {
        LeavesHisTable(st);
        PutStranger(st);
        ComeOut(st);
        if (!beaten) return;
        double leaves = Math.Floor((Hours + 24 - GoesAt) / 24) * 24 + GoesAt;
        (st.StrangerStays, st.StrangerBack) = (leaves, leaves + BackAfter);
        TavernSpot chair = AmberhollowPlan.Spots[DareSeat], his = AmberhollowPlan.Spots[HisSeat];
        s.Drops.Burst(Items.Coin, ForTheGlasses + MoreEachTime * Math.Min(5, st.Dared), st.X * TS + (chair.FromX + 0.5) * TS, st.Y * TS + (chair.FromY + 0.5) * TS - 6);
        // The first time he leaves something else as well: he has more than one pen.
        if (s.Shore.First(Items.StrangersQuill)) s.Giving.Give(Items.StrangersQuill, st.X * TS + his.X, st.Y * TS + his.Y - 20);
        st.Dared++;
        // A moment of nothing at all; and then the whole house.
        st.You.CheersFor = CheersLast + 1.6;
    }

    void PutStranger(TavernState st)
    {
        TavernSpot his = AmberhollowPlan.Spots[HisSeat];
        st.People.Add(new Guest { Who = Folk.Stranger, X = his.X, Y = his.Y, Way = his.Way, Spot = HisSeat, GoalX = his.FromX, GoalY = his.FromY, ToX = his.X, ToY = his.Y, ToWay = his.Way, BackX = (his.FromX + 0.5) * TS, BackY = (his.FromY + 0.5) * TS, Step = GuestStep.There, Stays = 3600 });
    }

    // He comes and goes while nobody who could see it is in the hall or at its doors.
    void ComesOrGoes(TavernState st, bool due, bool fresh)
    {
        bool there = Find(Folk.Stranger) != null;
        if (due == there || s.Dare.State != null || !fresh && InHall(st, s.Player.Body.X - st.X * TS, s.Player.Body.Y - st.Y * TS, 60)) return;
        if (due) PutStranger(st);
        else LeavesHisTable(st);
    }

    // ---- whoever has lost ----

    /// <summary>The player has fallen in the hall: they will not wake where everybody wakes, but in the bed that is kept for them there.</summary>
    internal void CarriesUp()
    {
        if (State is { } st) st.Carried = true;
    }

    /// <summary>Where the player wakes if they fell to the Stranger, in art pixels of the world, an hour having gone by; nothing if they did not.</summary>
    internal (double X, double Y)? WakesUpstairs()
    {
        if (State is not { Carried: true } st) return null;
        st.Carried = false;
        st.Slept += Calendar.PlayedAt(Hours + 1) - Calendar.PlayedAt(Hours);
        st.People.Clear();
        TavernSpot bed = AmberhollowPlan.Spots[Bedside];
        s.Note(new Note(NoteKind.Reply, "Somebody has carried you upstairs."));
        return ((st.X + bed.FromX + 0.5) * TS, (st.Y + bed.FromY + 0.5) * TS);
    }

    // ---- his words ----

    /// <summary>True once there is somebody he will talk to.</summary>
    static bool HeTalks(TavernState st) => st.Dared > 0;

    // What he says as one comes to him: the first time he has something to give.
    string HeSays(TavernState st)
    {
        TavernVisit you = st.You;
        if (!st.Cloaked)
        {
            st.Cloaked = true;
            you.Gives.Add((Items.RavenCloak, 1));
            return TavernTalk.With(Folk.Stranger)!.Meets;
        }
        return One(st, TavernTalk.With(Folk.Stranger)!.Greets);
    }

    // And what he tells: once each time he is there about a place in the world that is hard to find, the nearest of a kind he has not spoken of; else of himself.
    string HeTells(TavernState st)
    {
        if (st.Hinted < st.Dared)
        {
            st.Hinted = st.Dared;
            for (int k = 0; k < TavernTalk.Hidden.Length; k++)
            {
                (string place, string says) = TavernTalk.Hidden[(st.HintedOf + k) % TavernTalk.Hidden.Length];
                if (Lies(st, place, out int far) is not { } laid || far < 20) continue;
                st.HintedOf = (st.HintedOf + k + 1) % TavernTalk.Hidden.Length;
                return says.Replace("{way}", WayTo(st, laid), StringComparison.Ordinal);
            }
        }
        return Tells(st, Folk.Stranger);
    }

    static readonly string[] ways = ["east", "south-east", "south", "south-west", "west", "north-west", "north", "north-east"];

    // Which way a place lies from the house, in words.
    static string WayTo(TavernState st, Laid laid)
    {
        double dx = laid.Go.X - (st.X + AmberhollowPlan.Wide / 2.0), dy = laid.Go.Y - (st.Y + AmberhollowPlan.High / 2.0), ax = Math.Abs(dx), ay = Math.Abs(dy);
        int k = ay < 0.414 * ax ? dx > 0 ? 0 : 4 : ax < 0.414 * ay ? dy > 0 ? 2 : 6 : dy > 0 ? dx > 0 ? 1 : 3 : dx > 0 ? 7 : 5;
        return ways[k];
    }
}
