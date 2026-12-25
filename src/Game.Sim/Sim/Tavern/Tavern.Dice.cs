// Hungry Mole, played with whoever sits at the table for dice (Tavern.cs is the hub; decision 0150; Content/TavernDice.cs has its numbers and its words). It is a page of the talk: what one can do is one of the answers, the box and the die are drawn over it (Ui/DiceView.cs).
// The die is thrown by the house's own luck as the throw begins, and is seen to roll for a while; the other thinks, throws, keeps, each by how much they dare. A game that is left is lost.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>How long the die rolls; how long it is looked at then; and how long when it is the mole.</summary>
    public const double RollsFor = 0.95, LiesFor = 0.55, MoleLiesFor = 1.7;

    /// <summary>For how long the player sits alone at the table for dice before somebody comes, in seconds.</summary>
    public const double LonelyFor = 3.5;

    static readonly string[] keeps = [.. Enumerable.Range(0, TavernDice.Wins + TavernDice.Most).Select(static n => "Keep " + n)],
        forCoins = [.. TavernDice.Stakes.Select(static n => n == 0 ? "For nothing" : $"For {n} coins")];

    /// <summary>The game under way; nothing while there is none.</summary>
    public DiceGame? Dice => State?.You.Dice;

    // The other seat at the table for dice; -1 for a place that is none of them.
    static int Across(int spot)
    {
        if (spot < 0 || AmberhollowPlan.Spots[spot].Kind != TavernSpotKind.Dice) return -1;
        for (int k = 0; k < AmberhollowPlan.Spots.Length; k++)
            if (k != spot && AmberhollowPlan.Spots[k].Kind == TavernSpotKind.Dice && AmberhollowPlan.Spots[k].Group == AmberhollowPlan.Spots[spot].Group) return k;
        return -1;
    }

    /// <summary>True for somebody who sits at the table for dice with nobody else across from them than the player.</summary>
    bool Plays(TavernState st, Folk who) => Find(who) is { There: true, Going: false } g && Across(g.Spot) is >= 0 and var other && At(other) == null;

    // Whoever sits down alone at the table for dice is not alone for long: somebody who likes a game gets up from what they are at and comes.
    void Joins(TavernState st)
    {
        TavernVisit you = st.You;
        if (you.Seat < 0 || Across(you.Seat) is not (>= 0 and var other) || At(other) != null || !Settled(st) || you.SeatFor < Way(st) + LonelyFor || s.Dare.On || s.Company.With is { Act: FriendAct.Follows }) return;
        double sum = 0;
        Guest? comes = null;
        foreach (Guest g in st.People)
        {
            // Not the house, which has its work, nor whoever sells just now, or sleeps, or bathes.
            if (!g.There || g.Going || g.For < 4 || g.Spot < 0 || Folks.Of(g.Who).Sort is FolkSort.House or FolkSort.Stranger || AmberhollowPlan.Spots[g.Spot].Kind is TavernSpotKind.Stall or TavernSpotKind.Bed or TavernSpotKind.Tub || you.With == g.Who) continue;
            double much = Folks.Of(g.Who).Liking(TavernSpotKind.Dice);
            sum += much;
            if (much > 0 && st.Chance.Next() * sum < much) comes = g;
        }
        if (comes != null) GoTo(comes, other, st.Chance.Between(90.0, 160.0));
    }

    // What one can say on that page: what to play for, and once they play, what to do.
    void ForDice(TavernState st, int coins)
    {
        if (st.You.Dice is not { } game)
        {
            bool empty = Broke(st, st.You.With);
            for (int k = 0; k < TavernDice.Stakes.Count; k++)
                if (TavernDice.Stakes[k] is var stake && (stake == 0 || !empty)) choices.Add(new(TavernAnswer.Stake, forCoins[k], stake, stake, coins >= stake));
            choices.Add(new(TavernAnswer.Back, "Another time"));
            return;
        }
        if (game.Step == DiceStep.Over)
        {
            bool can = game.Stake == 0 || !Broke(st, st.You.With) && coins >= game.Stake;
            choices.Add(new(TavernAnswer.Stake, "Once more", game.Stake, game.Stake, can));
            choices.Add(new(TavernAnswer.Back, "Enough for now"));
            return;
        }
        bool yours = game.Mine && game.Step == DiceStep.Waits;
        choices.Add(new(TavernAnswer.Throw, "Throw", Can: yours));
        choices.Add(new(TavernAnswer.Keep, keeps[game.Pot], Can: yours && game.Pot > 0));
        choices.Add(new(TavernAnswer.Back, "I give up"));
    }

    // Whether somebody has lost all the coins they mean to lose on a day.
    bool Broke(TavernState st, Folk who) => st.TieOf(who) is var tie && tie.LostOn == DayNo && tie.Lost >= TavernDice.Purse;

    // They want to play: the rules, before the first time.
    void OpenDice(TavernState st)
    {
        TavernVisit you = st.You;
        if (you.Seat < 0 || Find(you.With) is not { } other || Across(other.Spot) != you.Seat)
        {
            you.Says = TavernDice.Stand;
            return;
        }
        (you.Page, you.Dice) = (TavernPage.Dice, null);
        you.Says = Broke(st, you.With) ? TavernDice.NoMore : st.TieOf(you.With).Played == 0 ? TavernDice.Rules : TavernDice.Which;
    }

    void Begin(TavernState st, int stake)
    {
        st.You.Dice = new DiceGame { Stake = stake };
        st.TieOf(st.You.With).Played++;
        Say(st, DiceMoment.Begins);
    }

    void Throw(TavernState st, DiceGame game)
    {
        if (game.Face > TavernDice.Mole && game.Pot > 0) game.Before = game.Before << 3 | (uint)game.Face;
        // Six sides: a mole, two to five, and the other mole.
        int side = st.Chance.Between(1, 6);
        (game.Face, game.Step, game.For) = (side > TavernDice.Most ? TavernDice.Mole : side, DiceStep.Rolls, 0);
        s.Sounds.At(Cues.DieRolls, s.Player.Body.X, s.Player.Body.Y);
    }

    // One tick of a game: what the die does, and what the other does.
    void Playing(TavernState st, double dt)
    {
        if (st.You is not { Dice: { } game } || game.Step is DiceStep.Waits or DiceStep.Over) return;
        game.For += dt;
        switch (game.Step)
        {
            case DiceStep.Rolls when game.For >= RollsFor:
                (game.Step, game.For) = (DiceStep.Lies, 0);
                bool eaten = game.Face == TavernDice.Mole;
                s.Sounds.At(eaten ? Cues.MoleEats : Cues.PegsSet, s.Player.Body.X, s.Player.Body.Y);
                if (eaten) Say(st, game.Mine ? DiceMoment.EatsYours : DiceMoment.EatsTheirs);
                else game.Pot += game.Face;
                break;
            case DiceStep.Lies when game.For >= (game.Face == TavernDice.Mole ? MoleLiesFor : LiesFor):
                if (game.Face == TavernDice.Mole) Turns(st, game, 0);
                else if ((game.Mine ? game.Yours : game.Theirs) + game.Pot >= TavernDice.Wins) Wins(st, game);
                else if (game.Mine) game.Step = DiceStep.Waits;
                else if (Enough(st, game))
                {
                    Say(st, DiceMoment.TheyKeep);
                    s.Sounds.At(Cues.PegsSet, s.Player.Body.X, s.Player.Body.Y);
                    Turns(st, game, game.Pot);
                }
                else (game.Step, game.For, game.Thinks) = (DiceStep.Thinks, 0, st.Chance.Between(0.3, 0.7));
                break;
            case DiceStep.Thinks when game.For >= game.Thinks:
                Throw(st, game);
                break;
        }
    }

    // They stop when they have thrown as much as they dare: more if the player is nearly there.
    static bool Enough(TavernState st, DiceGame game) => game.Pot >= TavernDice.Dares(st.You.With) + (game.Yours >= TavernDice.Wins - 4 ? 5 : 0);

    // What was thrown is kept, or lost, and it is the other's turn.
    void Turns(TavernState st, DiceGame game, int kept)
    {
        if (game.Mine) game.Yours += kept;
        else game.Theirs += kept;
        (game.Mine, game.Pot, game.Before, game.Face) = (!game.Mine, 0, 0, 0);
        (game.Step, game.For, game.Thinks) = (game.Mine ? DiceStep.Waits : DiceStep.Thinks, 0, st.Chance.Between(0.9, 1.4));
    }

    void Wins(TavernState st, DiceGame game)
    {
        TavernVisit you = st.You;
        TavernTie tie = st.TieOf(you.With);
        if (game.Mine) game.Yours = TavernDice.Wins;
        else game.Theirs = TavernDice.Wins;
        (game.Pot, game.Step, game.For) = (0, DiceStep.Over, 0);
        Say(st, game.Won ? DiceMoment.YouWin : DiceMoment.TheyWin);
        if (!game.Won || game.Stake == 0) return;
        PaysYou(2 * game.Stake);
        (tie.Lost, tie.LostOn) = (tie.LostOn == DayNo ? tie.Lost + 1 : 1, DayNo);
        tie.Beaten++;
        // Whoever has beaten Gudrun so often may have the die itself.
        if (you.With != Folk.Gudrun || tie.Beaten != TavernDice.HerDie) return;
        (you.Gift, you.Gifts) = (Items.MoleDie, 1);
        you.Says = TavernDice.HersGiven;
    }

    // Coins into the player's hand.
    void PaysYou(int coins)
    {
        int over = s.Player.Bag.Add(Items.Coin, coins);
        if (over > 0) s.Drops.Burst(Items.Coin, over, s.Player.Body.X, s.Player.Body.Y);
        s.Sounds.At(Cues.CoinsPaid, s.Player.Body.X, s.Player.Body.Y);
        Tell(TavernMoment.Paid, s.Player.Body.X, s.Player.Body.Y, Math.Min(9, coins));
    }

    void Say(TavernState st, DiceMoment moment)
    {
        IReadOnlyList<string> words = TavernDice.Says(st.You.With, moment);
        (st.You.Says, st.You.TalksFor) = (words[st.Chance.Below(words.Count)], 0);
    }
}
